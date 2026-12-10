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
public class Menu63_DefinicionesConstituyentes : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("PEleM")]
	private Panel _PEleM;

	[AccessedThroughProperty("BModificarM")]
	private Button _BModificarM;

	[AccessedThroughProperty("DGVMuestras")]
	private DataGridView _DGVMuestras;

	[AccessedThroughProperty("BCrearM")]
	private Button _BCrearM;

	[AccessedThroughProperty("BListarM")]
	private Button _BListarM;

	[AccessedThroughProperty("BEliminarM")]
	private Button _BEliminarM;

	[AccessedThroughProperty("BCancelarM")]
	private Button _BCancelarM;

	[AccessedThroughProperty("BAceptarM")]
	private Button _BAceptarM;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("TBSiglaM")]
	private TextBox _TBSiglaM;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TBNombreM")]
	private TextBox _TBNombreM;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TBCodigoM")]
	private TextBox _TBCodigoM;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("TBCompactoM")]
	private TextBox _TBCompactoM;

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

	[AccessedThroughProperty("PEle4")]
	private Panel _PEle4;

	[AccessedThroughProperty("L4")]
	private Label _L4;

	[AccessedThroughProperty("TBCodigo4")]
	private TextBox _TBCodigo4;

	[AccessedThroughProperty("BModificarE4")]
	private Button _BModificarE4;

	[AccessedThroughProperty("BCambiarE4")]
	private Button _BCambiarE4;

	[AccessedThroughProperty("DGVElemento4")]
	private DataGridView _DGVElemento4;

	[AccessedThroughProperty("BCrearE4")]
	private Button _BCrearE4;

	[AccessedThroughProperty("GBElemento4")]
	private GroupBox _GBElemento4;

	[AccessedThroughProperty("CBTipo4")]
	private ComboBox _CBTipo4;

	[AccessedThroughProperty("Label35")]
	private Label _Label35;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("CBForm4")]
	private ComboBox _CBForm4;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("TBCant4")]
	private TextBox _TBCant4;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("CHBSE4")]
	private CheckBox _CHBSE4;

	[AccessedThroughProperty("CHBE4")]
	private CheckBox _CHBE4;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("TBIdE4")]
	private TextBox _TBIdE4;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("TBNombreE4")]
	private TextBox _TBNombreE4;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("TBCodigoE4")]
	private TextBox _TBCodigoE4;

	[AccessedThroughProperty("TBForm4")]
	private TextBox _TBForm4;

	[AccessedThroughProperty("CBTam4")]
	private ComboBox _CBTam4;

	[AccessedThroughProperty("TBTam4")]
	private TextBox _TBTam4;

	[AccessedThroughProperty("CBEsp4")]
	private ComboBox _CBEsp4;

	[AccessedThroughProperty("TBEsp4")]
	private TextBox _TBEsp4;

	[AccessedThroughProperty("TBTipo4")]
	private TextBox _TBTipo4;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("TBElemento4")]
	private TextBox _TBElemento4;

	[AccessedThroughProperty("BListarE4")]
	private Button _BListarE4;

	[AccessedThroughProperty("BEliminarE4")]
	private Button _BEliminarE4;

	[AccessedThroughProperty("BCancelarE4")]
	private Button _BCancelarE4;

	[AccessedThroughProperty("BAceptarE4")]
	private Button _BAceptarE4;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("PEle2")]
	private Panel _PEle2;

	[AccessedThroughProperty("L2")]
	private Label _L2;

	[AccessedThroughProperty("TBCodigo2")]
	private TextBox _TBCodigo2;

	[AccessedThroughProperty("BModificarE2")]
	private Button _BModificarE2;

	[AccessedThroughProperty("BCambiarE2")]
	private Button _BCambiarE2;

	[AccessedThroughProperty("DGVElemento2")]
	private DataGridView _DGVElemento2;

	[AccessedThroughProperty("BCrearE2")]
	private Button _BCrearE2;

	[AccessedThroughProperty("GBElemento2")]
	private GroupBox _GBElemento2;

	[AccessedThroughProperty("CBFormato2")]
	private ComboBox _CBFormato2;

	[AccessedThroughProperty("RBFPro2")]
	private RadioButton _RBFPro2;

	[AccessedThroughProperty("CHBSE2")]
	private CheckBox _CHBSE2;

	[AccessedThroughProperty("RBFGlo2")]
	private RadioButton _RBFGlo2;

	[AccessedThroughProperty("CHBE2")]
	private CheckBox _CHBE2;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TBIdE2")]
	private TextBox _TBIdE2;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TBNombreE2")]
	private TextBox _TBNombreE2;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("TBCodigoE2")]
	private TextBox _TBCodigoE2;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("TBElemento2")]
	private TextBox _TBElemento2;

	[AccessedThroughProperty("BListarE2")]
	private Button _BListarE2;

	[AccessedThroughProperty("BEliminarE2")]
	private Button _BEliminarE2;

	[AccessedThroughProperty("BCancelarE2")]
	private Button _BCancelarE2;

	[AccessedThroughProperty("BAceptarE2")]
	private Button _BAceptarE2;

	[AccessedThroughProperty("PEle3")]
	private Panel _PEle3;

	[AccessedThroughProperty("L3")]
	private Label _L3;

	[AccessedThroughProperty("TBCodigo3")]
	private TextBox _TBCodigo3;

	[AccessedThroughProperty("BModificarE3")]
	private Button _BModificarE3;

	[AccessedThroughProperty("BCambiarE3")]
	private Button _BCambiarE3;

	[AccessedThroughProperty("DGVElemento3")]
	private DataGridView _DGVElemento3;

	[AccessedThroughProperty("BCrearE3")]
	private Button _BCrearE3;

	[AccessedThroughProperty("GBElemento3")]
	private GroupBox _GBElemento3;

	[AccessedThroughProperty("CHBSE3")]
	private CheckBox _CHBSE3;

	[AccessedThroughProperty("CHBE3")]
	private CheckBox _CHBE3;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("TBIdE3")]
	private TextBox _TBIdE3;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("TBNombreE3")]
	private TextBox _TBNombreE3;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("TBCodigoE3")]
	private TextBox _TBCodigoE3;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("TBElemento3")]
	private TextBox _TBElemento3;

	[AccessedThroughProperty("BListarE3")]
	private Button _BListarE3;

	[AccessedThroughProperty("BEliminarE3")]
	private Button _BEliminarE3;

	[AccessedThroughProperty("BCancelarE3")]
	private Button _BCancelarE3;

	[AccessedThroughProperty("BAceptarE3")]
	private Button _BAceptarE3;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("TBPlural4")]
	private TextBox _TBPlural4;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("TBPlural3")]
	private TextBox _TBPlural3;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("TBPlural2")]
	private TextBox _TBPlural2;

	[AccessedThroughProperty("CBPosicion4")]
	private ComboBox _CBPosicion4;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("TBPosicion4")]
	private TextBox _TBPosicion4;

	[AccessedThroughProperty("BRefresco")]
	private Button _BRefresco;

	[AccessedThroughProperty("CBDig")]
	private ComboBox _CBDig;

	[AccessedThroughProperty("TBDig")]
	private TextBox _TBDig;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("BRecop")]
	private Button _BRecop;

	private string servidorlab;

	private string perfil;

	private bool nuevoM;

	private bool nuevo2;

	private bool nuevo3;

	private bool nuevo4;

	private bool procesoM;

	private bool proceso2;

	private bool proceso3;

	private bool proceso4;

	private bool renombrar2;

	private bool renombrar3;

	private bool renombrar4;

	private bool admin;

	private bool soporte;

	internal virtual Panel PEleM
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEleM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEleM = value;
		}
	}

	internal virtual Button BModificarM
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarM != null)
			{
				_BModificarM.Click -= BModificarM_Click;
			}
			_BModificarM = value;
			if (_BModificarM != null)
			{
				_BModificarM.Click += BModificarM_Click;
			}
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
			if (_DGVMuestras != null)
			{
				_DGVMuestras.CurrentCellChanged -= DGVMuestras_CurrentCellChanged;
			}
			_DGVMuestras = value;
			if (_DGVMuestras != null)
			{
				_DGVMuestras.CurrentCellChanged += DGVMuestras_CurrentCellChanged;
			}
		}
	}

	internal virtual Button BCrearM
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearM != null)
			{
				_BCrearM.Click -= BCrearM_Click;
			}
			_BCrearM = value;
			if (_BCrearM != null)
			{
				_BCrearM.Click += BCrearM_Click;
			}
		}
	}

	internal virtual Button BListarM
	{
		[DebuggerNonUserCode]
		get
		{
			return _BListarM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BListarM != null)
			{
				_BListarM.Click -= BListarM_Click;
			}
			_BListarM = value;
			if (_BListarM != null)
			{
				_BListarM.Click += BListarM_Click;
			}
		}
	}

	internal virtual Button BEliminarM
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarM != null)
			{
				_BEliminarM.Click -= BEliminarM_Click;
			}
			_BEliminarM = value;
			if (_BEliminarM != null)
			{
				_BEliminarM.Click += BEliminarM_Click;
			}
		}
	}

	internal virtual Button BCancelarM
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarM != null)
			{
				_BCancelarM.Click -= BCancelarM_Click;
			}
			_BCancelarM = value;
			if (_BCancelarM != null)
			{
				_BCancelarM.Click += BCancelarM_Click;
			}
		}
	}

	internal virtual Button BAceptarM
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarM != null)
			{
				_BAceptarM.Click -= BAceptarM_Click;
			}
			_BAceptarM = value;
			if (_BAceptarM != null)
			{
				_BAceptarM.Click += BAceptarM_Click;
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

	internal virtual TextBox TBSiglaM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSiglaM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSiglaM = value;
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

	internal virtual TextBox TBNombreM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreM = value;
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

	internal virtual TextBox TBCodigoM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoM = value;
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

	internal virtual TextBox TBCompactoM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCompactoM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCompactoM = value;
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

	internal virtual Panel PEle4
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEle4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEle4 = value;
		}
	}

	internal virtual Label L4
	{
		[DebuggerNonUserCode]
		get
		{
			return _L4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_L4 = value;
		}
	}

	internal virtual TextBox TBCodigo4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigo4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigo4 = value;
		}
	}

	internal virtual Button BModificarE4
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE4 != null)
			{
				_BModificarE4.Click -= BModificarE4_Click;
			}
			_BModificarE4 = value;
			if (_BModificarE4 != null)
			{
				_BModificarE4.Click += BModificarE4_Click;
			}
		}
	}

	internal virtual Button BCambiarE4
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarE4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarE4 != null)
			{
				_BCambiarE4.Click -= BCambiarE4_Click;
			}
			_BCambiarE4 = value;
			if (_BCambiarE4 != null)
			{
				_BCambiarE4.Click += BCambiarE4_Click;
			}
		}
	}

	internal virtual DataGridView DGVElemento4
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVElemento4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVElemento4 != null)
			{
				_DGVElemento4.CurrentCellChanged -= DGVElemento4_CurrentCellChanged;
			}
			_DGVElemento4 = value;
			if (_DGVElemento4 != null)
			{
				_DGVElemento4.CurrentCellChanged += DGVElemento4_CurrentCellChanged;
			}
		}
	}

	internal virtual Button BCrearE4
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE4 != null)
			{
				_BCrearE4.Click -= BCrearE4_Click;
			}
			_BCrearE4 = value;
			if (_BCrearE4 != null)
			{
				_BCrearE4.Click += BCrearE4_Click;
			}
		}
	}

	internal virtual GroupBox GBElemento4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBElemento4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBElemento4 = value;
		}
	}

	internal virtual ComboBox CBTipo4
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipo4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBTipo4 = value;
		}
	}

	internal virtual Label Label35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label35 = value;
		}
	}

	internal virtual Label Label32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label32 = value;
		}
	}

	internal virtual ComboBox CBForm4
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBForm4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBForm4 = value;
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

	internal virtual TextBox TBCant4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCant4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCant4 = value;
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

	internal virtual CheckBox CHBSE4
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBSE4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBSE4 = value;
		}
	}

	internal virtual CheckBox CHBE4
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBE4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBE4 = value;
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

	internal virtual TextBox TBIdE4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIdE4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIdE4 = value;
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

	internal virtual TextBox TBNombreE4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreE4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreE4 = value;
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

	internal virtual TextBox TBCodigoE4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoE4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoE4 = value;
		}
	}

	internal virtual TextBox TBForm4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBForm4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBForm4 = value;
		}
	}

	internal virtual ComboBox CBTam4
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTam4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBTam4 = value;
		}
	}

	internal virtual TextBox TBTam4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBTam4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBTam4 = value;
		}
	}

	internal virtual ComboBox CBEsp4
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEsp4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBEsp4 = value;
		}
	}

	internal virtual TextBox TBEsp4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEsp4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEsp4 = value;
		}
	}

	internal virtual TextBox TBTipo4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBTipo4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBTipo4 = value;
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

	internal virtual TextBox TBElemento4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBElemento4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBElemento4 = value;
		}
	}

	internal virtual Button BListarE4
	{
		[DebuggerNonUserCode]
		get
		{
			return _BListarE4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BListarE4 != null)
			{
				_BListarE4.Click -= BListarM_Click;
			}
			_BListarE4 = value;
			if (_BListarE4 != null)
			{
				_BListarE4.Click += BListarM_Click;
			}
		}
	}

	internal virtual Button BEliminarE4
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarE4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarE4 != null)
			{
				_BEliminarE4.MouseDown -= BEliminarE4_MouseDown;
				_BEliminarE4.Click -= BEliminarE4_Click;
			}
			_BEliminarE4 = value;
			if (_BEliminarE4 != null)
			{
				_BEliminarE4.MouseDown += BEliminarE4_MouseDown;
				_BEliminarE4.Click += BEliminarE4_Click;
			}
		}
	}

	internal virtual Button BCancelarE4
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE4 != null)
			{
				_BCancelarE4.Click -= BCancelarE4_Click;
			}
			_BCancelarE4 = value;
			if (_BCancelarE4 != null)
			{
				_BCancelarE4.Click += BCancelarE4_Click;
			}
		}
	}

	internal virtual Button BAceptarE4
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE4 != null)
			{
				_BAceptarE4.Click -= BAceptarE4_Click;
			}
			_BAceptarE4 = value;
			if (_BAceptarE4 != null)
			{
				_BAceptarE4.Click += BAceptarE4_Click;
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

	internal virtual Panel PEle2
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEle2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEle2 = value;
		}
	}

	internal virtual Label L2
	{
		[DebuggerNonUserCode]
		get
		{
			return _L2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_L2 = value;
		}
	}

	internal virtual TextBox TBCodigo2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigo2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigo2 = value;
		}
	}

	internal virtual Button BModificarE2
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE2 != null)
			{
				_BModificarE2.Click -= BModificarE2_Click;
			}
			_BModificarE2 = value;
			if (_BModificarE2 != null)
			{
				_BModificarE2.Click += BModificarE2_Click;
			}
		}
	}

	internal virtual Button BCambiarE2
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarE2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarE2 != null)
			{
				_BCambiarE2.Click -= BCambiarE2_Click;
			}
			_BCambiarE2 = value;
			if (_BCambiarE2 != null)
			{
				_BCambiarE2.Click += BCambiarE2_Click;
			}
		}
	}

	internal virtual DataGridView DGVElemento2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVElemento2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVElemento2 != null)
			{
				_DGVElemento2.CurrentCellChanged -= DGVElemento2_CurrentCellChanged;
			}
			_DGVElemento2 = value;
			if (_DGVElemento2 != null)
			{
				_DGVElemento2.CurrentCellChanged += DGVElemento2_CurrentCellChanged;
			}
		}
	}

	internal virtual Button BCrearE2
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE2 != null)
			{
				_BCrearE2.Click -= BCrearE2_Click;
			}
			_BCrearE2 = value;
			if (_BCrearE2 != null)
			{
				_BCrearE2.Click += BCrearE2_Click;
			}
		}
	}

	internal virtual GroupBox GBElemento2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBElemento2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBElemento2 = value;
		}
	}

	internal virtual ComboBox CBFormato2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFormato2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBFormato2 = value;
		}
	}

	internal virtual RadioButton RBFPro2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBFPro2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBFPro2 = value;
		}
	}

	internal virtual CheckBox CHBSE2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBSE2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBSE2 = value;
		}
	}

	internal virtual RadioButton RBFGlo2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBFGlo2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBFGlo2 = value;
		}
	}

	internal virtual CheckBox CHBE2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBE2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBE2 = value;
		}
	}

	internal virtual Label Label34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label34 = value;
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

	internal virtual TextBox TBIdE2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIdE2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIdE2 = value;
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

	internal virtual TextBox TBNombreE2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreE2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreE2 = value;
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

	internal virtual TextBox TBCodigoE2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoE2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoE2 = value;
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

	internal virtual TextBox TBElemento2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBElemento2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBElemento2 = value;
		}
	}

	internal virtual Button BListarE2
	{
		[DebuggerNonUserCode]
		get
		{
			return _BListarE2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BListarE2 != null)
			{
				_BListarE2.Click -= BListarM_Click;
			}
			_BListarE2 = value;
			if (_BListarE2 != null)
			{
				_BListarE2.Click += BListarM_Click;
			}
		}
	}

	internal virtual Button BEliminarE2
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarE2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarE2 != null)
			{
				_BEliminarE2.MouseDown -= BEliminarE2_MouseDown;
				_BEliminarE2.Click -= BEliminarE2_Click;
			}
			_BEliminarE2 = value;
			if (_BEliminarE2 != null)
			{
				_BEliminarE2.MouseDown += BEliminarE2_MouseDown;
				_BEliminarE2.Click += BEliminarE2_Click;
			}
		}
	}

	internal virtual Button BCancelarE2
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE2 != null)
			{
				_BCancelarE2.Click -= BCancelarE2_Click;
			}
			_BCancelarE2 = value;
			if (_BCancelarE2 != null)
			{
				_BCancelarE2.Click += BCancelarE2_Click;
			}
		}
	}

	internal virtual Button BAceptarE2
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE2 != null)
			{
				_BAceptarE2.Click -= BAceptarE2_Click;
			}
			_BAceptarE2 = value;
			if (_BAceptarE2 != null)
			{
				_BAceptarE2.Click += BAceptarE2_Click;
			}
		}
	}

	internal virtual Panel PEle3
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEle3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEle3 = value;
		}
	}

	internal virtual Label L3
	{
		[DebuggerNonUserCode]
		get
		{
			return _L3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_L3 = value;
		}
	}

	internal virtual TextBox TBCodigo3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigo3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigo3 = value;
		}
	}

	internal virtual Button BModificarE3
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE3 != null)
			{
				_BModificarE3.Click -= BModificarE3_Click;
			}
			_BModificarE3 = value;
			if (_BModificarE3 != null)
			{
				_BModificarE3.Click += BModificarE3_Click;
			}
		}
	}

	internal virtual Button BCambiarE3
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarE3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarE3 != null)
			{
				_BCambiarE3.Click -= BCambiarE3_Click;
			}
			_BCambiarE3 = value;
			if (_BCambiarE3 != null)
			{
				_BCambiarE3.Click += BCambiarE3_Click;
			}
		}
	}

	internal virtual DataGridView DGVElemento3
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVElemento3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVElemento3 != null)
			{
				_DGVElemento3.CurrentCellChanged -= DGVElemento3_CurrentCellChanged;
			}
			_DGVElemento3 = value;
			if (_DGVElemento3 != null)
			{
				_DGVElemento3.CurrentCellChanged += DGVElemento3_CurrentCellChanged;
			}
		}
	}

	internal virtual Button BCrearE3
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE3 != null)
			{
				_BCrearE3.Click -= BCrearE3_Click;
			}
			_BCrearE3 = value;
			if (_BCrearE3 != null)
			{
				_BCrearE3.Click += BCrearE3_Click;
			}
		}
	}

	internal virtual GroupBox GBElemento3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBElemento3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBElemento3 = value;
		}
	}

	internal virtual CheckBox CHBSE3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBSE3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBSE3 = value;
		}
	}

	internal virtual CheckBox CHBE3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBE3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBE3 = value;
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

	internal virtual TextBox TBIdE3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIdE3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIdE3 = value;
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

	internal virtual TextBox TBNombreE3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreE3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreE3 = value;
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

	internal virtual TextBox TBCodigoE3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoE3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoE3 = value;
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

	internal virtual TextBox TBElemento3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBElemento3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBElemento3 = value;
		}
	}

	internal virtual Button BListarE3
	{
		[DebuggerNonUserCode]
		get
		{
			return _BListarE3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BListarE3 != null)
			{
				_BListarE3.Click -= BListarM_Click;
			}
			_BListarE3 = value;
			if (_BListarE3 != null)
			{
				_BListarE3.Click += BListarM_Click;
			}
		}
	}

	internal virtual Button BEliminarE3
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarE3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarE3 != null)
			{
				_BEliminarE3.MouseDown -= BEliminarE3_MouseDown;
				_BEliminarE3.Click -= BEliminarE3_Click;
			}
			_BEliminarE3 = value;
			if (_BEliminarE3 != null)
			{
				_BEliminarE3.MouseDown += BEliminarE3_MouseDown;
				_BEliminarE3.Click += BEliminarE3_Click;
			}
		}
	}

	internal virtual Button BCancelarE3
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE3 != null)
			{
				_BCancelarE3.Click -= BCancelarE3_Click;
			}
			_BCancelarE3 = value;
			if (_BCancelarE3 != null)
			{
				_BCancelarE3.Click += BCancelarE3_Click;
			}
		}
	}

	internal virtual Button BAceptarE3
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE3 != null)
			{
				_BAceptarE3.Click -= BAceptarE3_Click;
			}
			_BAceptarE3 = value;
			if (_BAceptarE3 != null)
			{
				_BAceptarE3.Click += BAceptarE3_Click;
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

	internal virtual TextBox TBPlural4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPlural4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPlural4 = value;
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

	internal virtual TextBox TBPlural3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPlural3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPlural3 = value;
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

	internal virtual TextBox TBPlural2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPlural2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPlural2 = value;
		}
	}

	internal virtual ComboBox CBPosicion4
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPosicion4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPosicion4 = value;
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

	internal virtual TextBox TBPosicion4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPosicion4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPosicion4 = value;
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

	internal virtual ComboBox CBDig
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBDig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBDig = value;
		}
	}

	internal virtual TextBox TBDig
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDig = value;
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

	internal virtual Button BRecop
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRecop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRecop != null)
			{
				_BRecop.Click -= BRecop_Click;
			}
			_BRecop = value;
			if (_BRecop != null)
			{
				_BRecop.Click += BRecop_Click;
			}
		}
	}

	[DebuggerNonUserCode]
	public Menu63_DefinicionesConstituyentes()
	{
		FormClosing += Me_FormClosing;
		Load += DefinicionesCon_Load;
		Activated += DefinCon_Activated;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu63_DefinicionesConstituyentes));
		this.PEleM = new System.Windows.Forms.Panel();
		this.Label22 = new System.Windows.Forms.Label();
		this.TBCompactoM = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.TBSiglaM = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBNombreM = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.TBCodigoM = new System.Windows.Forms.TextBox();
		this._BModificarM = new System.Windows.Forms.Button();
		this._BModificarM.Click += new System.EventHandler(this.BModificarM_Click);
		this._DGVMuestras = new System.Windows.Forms.DataGridView();
		this._DGVMuestras.CurrentCellChanged += new System.EventHandler(this.DGVMuestras_CurrentCellChanged);
		this._BCrearM = new System.Windows.Forms.Button();
		this._BCrearM.Click += new System.EventHandler(this.BCrearM_Click);
		this._BListarM = new System.Windows.Forms.Button();
		this._BListarM.Click += new System.EventHandler(this.BListarM_Click);
		this._BEliminarM = new System.Windows.Forms.Button();
		this._BEliminarM.Click += new System.EventHandler(this.BEliminarM_Click);
		this._BCancelarM = new System.Windows.Forms.Button();
		this._BCancelarM.Click += new System.EventHandler(this.BCancelarM_Click);
		this._BAceptarM = new System.Windows.Forms.Button();
		this._BAceptarM.Click += new System.EventHandler(this.BAceptarM_Click);
		this.Label18 = new System.Windows.Forms.Label();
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
		this.PEle4 = new System.Windows.Forms.Panel();
		this._BRecop = new System.Windows.Forms.Button();
		this._BRecop.Click += new System.EventHandler(this.BRecop_Click);
		this.Label17 = new System.Windows.Forms.Label();
		this.TBPlural4 = new System.Windows.Forms.TextBox();
		this.L4 = new System.Windows.Forms.Label();
		this.TBCodigo4 = new System.Windows.Forms.TextBox();
		this._BModificarE4 = new System.Windows.Forms.Button();
		this._BModificarE4.Click += new System.EventHandler(this.BModificarE4_Click);
		this._BCambiarE4 = new System.Windows.Forms.Button();
		this._BCambiarE4.Click += new System.EventHandler(this.BCambiarE4_Click);
		this._DGVElemento4 = new System.Windows.Forms.DataGridView();
		this._DGVElemento4.CurrentCellChanged += new System.EventHandler(this.DGVElemento4_CurrentCellChanged);
		this._BCrearE4 = new System.Windows.Forms.Button();
		this._BCrearE4.Click += new System.EventHandler(this.BCrearE4_Click);
		this.GBElemento4 = new System.Windows.Forms.GroupBox();
		this.CBDig = new System.Windows.Forms.ComboBox();
		this.TBDig = new System.Windows.Forms.TextBox();
		this.Label23 = new System.Windows.Forms.Label();
		this.CBPosicion4 = new System.Windows.Forms.ComboBox();
		this.Label21 = new System.Windows.Forms.Label();
		this.TBPosicion4 = new System.Windows.Forms.TextBox();
		this.CBTipo4 = new System.Windows.Forms.ComboBox();
		this.Label35 = new System.Windows.Forms.Label();
		this.Label32 = new System.Windows.Forms.Label();
		this.CBForm4 = new System.Windows.Forms.ComboBox();
		this.Label31 = new System.Windows.Forms.Label();
		this.TBCant4 = new System.Windows.Forms.TextBox();
		this.Label28 = new System.Windows.Forms.Label();
		this.Label27 = new System.Windows.Forms.Label();
		this.CHBSE4 = new System.Windows.Forms.CheckBox();
		this.CHBE4 = new System.Windows.Forms.CheckBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.TBIdE4 = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.TBNombreE4 = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.TBCodigoE4 = new System.Windows.Forms.TextBox();
		this.TBForm4 = new System.Windows.Forms.TextBox();
		this.CBTam4 = new System.Windows.Forms.ComboBox();
		this.TBTam4 = new System.Windows.Forms.TextBox();
		this.CBEsp4 = new System.Windows.Forms.ComboBox();
		this.TBEsp4 = new System.Windows.Forms.TextBox();
		this.TBTipo4 = new System.Windows.Forms.TextBox();
		this.Label12 = new System.Windows.Forms.Label();
		this.TBElemento4 = new System.Windows.Forms.TextBox();
		this._BListarE4 = new System.Windows.Forms.Button();
		this._BListarE4.Click += new System.EventHandler(this.BListarM_Click);
		this._BEliminarE4 = new System.Windows.Forms.Button();
		this._BEliminarE4.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BEliminarE4_MouseDown);
		this._BEliminarE4.Click += new System.EventHandler(this.BEliminarE4_Click);
		this._BCancelarE4 = new System.Windows.Forms.Button();
		this._BCancelarE4.Click += new System.EventHandler(this.BCancelarE4_Click);
		this._BAceptarE4 = new System.Windows.Forms.Button();
		this._BAceptarE4.Click += new System.EventHandler(this.BAceptarE4_Click);
		this.Label1 = new System.Windows.Forms.Label();
		this.PEle2 = new System.Windows.Forms.Panel();
		this.Label20 = new System.Windows.Forms.Label();
		this.TBPlural2 = new System.Windows.Forms.TextBox();
		this.L2 = new System.Windows.Forms.Label();
		this.TBCodigo2 = new System.Windows.Forms.TextBox();
		this._BModificarE2 = new System.Windows.Forms.Button();
		this._BModificarE2.Click += new System.EventHandler(this.BModificarE2_Click);
		this._BCambiarE2 = new System.Windows.Forms.Button();
		this._BCambiarE2.Click += new System.EventHandler(this.BCambiarE2_Click);
		this._DGVElemento2 = new System.Windows.Forms.DataGridView();
		this._DGVElemento2.CurrentCellChanged += new System.EventHandler(this.DGVElemento2_CurrentCellChanged);
		this._BCrearE2 = new System.Windows.Forms.Button();
		this._BCrearE2.Click += new System.EventHandler(this.BCrearE2_Click);
		this.GBElemento2 = new System.Windows.Forms.GroupBox();
		this.CBFormato2 = new System.Windows.Forms.ComboBox();
		this.RBFPro2 = new System.Windows.Forms.RadioButton();
		this.CHBSE2 = new System.Windows.Forms.CheckBox();
		this.RBFGlo2 = new System.Windows.Forms.RadioButton();
		this.CHBE2 = new System.Windows.Forms.CheckBox();
		this.Label34 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.TBIdE2 = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.TBNombreE2 = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.TBCodigoE2 = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.TBElemento2 = new System.Windows.Forms.TextBox();
		this._BListarE2 = new System.Windows.Forms.Button();
		this._BListarE2.Click += new System.EventHandler(this.BListarM_Click);
		this._BEliminarE2 = new System.Windows.Forms.Button();
		this._BEliminarE2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BEliminarE2_MouseDown);
		this._BEliminarE2.Click += new System.EventHandler(this.BEliminarE2_Click);
		this._BCancelarE2 = new System.Windows.Forms.Button();
		this._BCancelarE2.Click += new System.EventHandler(this.BCancelarE2_Click);
		this._BAceptarE2 = new System.Windows.Forms.Button();
		this._BAceptarE2.Click += new System.EventHandler(this.BAceptarE2_Click);
		this.PEle3 = new System.Windows.Forms.Panel();
		this.Label19 = new System.Windows.Forms.Label();
		this.TBPlural3 = new System.Windows.Forms.TextBox();
		this.L3 = new System.Windows.Forms.Label();
		this.TBCodigo3 = new System.Windows.Forms.TextBox();
		this._BModificarE3 = new System.Windows.Forms.Button();
		this._BModificarE3.Click += new System.EventHandler(this.BModificarE3_Click);
		this._BCambiarE3 = new System.Windows.Forms.Button();
		this._BCambiarE3.Click += new System.EventHandler(this.BCambiarE3_Click);
		this._DGVElemento3 = new System.Windows.Forms.DataGridView();
		this._DGVElemento3.CurrentCellChanged += new System.EventHandler(this.DGVElemento3_CurrentCellChanged);
		this._BCrearE3 = new System.Windows.Forms.Button();
		this._BCrearE3.Click += new System.EventHandler(this.BCrearE3_Click);
		this.GBElemento3 = new System.Windows.Forms.GroupBox();
		this.CHBSE3 = new System.Windows.Forms.CheckBox();
		this.CHBE3 = new System.Windows.Forms.CheckBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.TBIdE3 = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.TBNombreE3 = new System.Windows.Forms.TextBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.TBCodigoE3 = new System.Windows.Forms.TextBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.TBElemento3 = new System.Windows.Forms.TextBox();
		this._BListarE3 = new System.Windows.Forms.Button();
		this._BListarE3.Click += new System.EventHandler(this.BListarM_Click);
		this._BEliminarE3 = new System.Windows.Forms.Button();
		this._BEliminarE3.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BEliminarE3_MouseDown);
		this._BEliminarE3.Click += new System.EventHandler(this.BEliminarE3_Click);
		this._BCancelarE3 = new System.Windows.Forms.Button();
		this._BCancelarE3.Click += new System.EventHandler(this.BCancelarE3_Click);
		this._BAceptarE3 = new System.Windows.Forms.Button();
		this._BAceptarE3.Click += new System.EventHandler(this.BAceptarE3_Click);
		this._BRefresco = new System.Windows.Forms.Button();
		this._BRefresco.Click += new System.EventHandler(this.BRefresco_Click);
		this.PEleM.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVMuestras).BeginInit();
		this.MSPrincipal.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.PEle4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento4).BeginInit();
		this.GBElemento4.SuspendLayout();
		this.PEle2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento2).BeginInit();
		this.GBElemento2.SuspendLayout();
		this.PEle3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento3).BeginInit();
		this.GBElemento3.SuspendLayout();
		this.SuspendLayout();
		this.PEleM.BackColor = System.Drawing.Color.Transparent;
		this.PEleM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEleM.Controls.Add(this.Label22);
		this.PEleM.Controls.Add(this.TBCompactoM);
		this.PEleM.Controls.Add(this.Label4);
		this.PEleM.Controls.Add(this.TBSiglaM);
		this.PEleM.Controls.Add(this.Label5);
		this.PEleM.Controls.Add(this.TBNombreM);
		this.PEleM.Controls.Add(this.Label7);
		this.PEleM.Controls.Add(this.TBCodigoM);
		this.PEleM.Controls.Add(this._BModificarM);
		this.PEleM.Controls.Add(this._DGVMuestras);
		this.PEleM.Controls.Add(this._BCrearM);
		this.PEleM.Controls.Add(this._BListarM);
		this.PEleM.Controls.Add(this._BEliminarM);
		this.PEleM.Controls.Add(this._BCancelarM);
		this.PEleM.Controls.Add(this._BAceptarM);
		System.Windows.Forms.Panel pEleM = this.PEleM;
		System.Drawing.Point location = new System.Drawing.Point(342, 151);
		pEleM.Location = location;
		this.PEleM.Name = "PEleM";
		System.Windows.Forms.Panel pEleM2 = this.PEleM;
		System.Drawing.Size size = new System.Drawing.Size(309, 311);
		pEleM2.Size = size;
		this.PEleM.TabIndex = 48;
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label = this.Label22;
		location = new System.Drawing.Point(18, 67);
		label.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label2 = this.Label22;
		size = new System.Drawing.Size(65, 13);
		label2.Size = size;
		this.Label22.TabIndex = 75;
		this.Label22.Text = "Compacto";
		this.TBCompactoM.BackColor = System.Drawing.SystemColors.Control;
		this.TBCompactoM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCompactoM.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCompactoM = this.TBCompactoM;
		location = new System.Drawing.Point(91, 63);
		tBCompactoM.Location = location;
		this.TBCompactoM.MaxLength = 50;
		this.TBCompactoM.Name = "TBCompactoM";
		this.TBCompactoM.ReadOnly = true;
		System.Windows.Forms.TextBox tBCompactoM2 = this.TBCompactoM;
		size = new System.Drawing.Size(125, 23);
		tBCompactoM2.Size = size;
		this.TBCompactoM.TabIndex = 74;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(174, 17);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(35, 13);
		label4.Size = size;
		this.Label4.TabIndex = 71;
		this.Label4.Text = "Sigla";
		this.TBSiglaM.BackColor = System.Drawing.SystemColors.Control;
		this.TBSiglaM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSiglaM.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSiglaM = this.TBSiglaM;
		location = new System.Drawing.Point(213, 13);
		tBSiglaM.Location = location;
		this.TBSiglaM.MaxLength = 25;
		this.TBSiglaM.Name = "TBSiglaM";
		this.TBSiglaM.ReadOnly = true;
		System.Windows.Forms.TextBox tBSiglaM2 = this.TBSiglaM;
		size = new System.Drawing.Size(75, 23);
		tBSiglaM2.Size = size;
		this.TBSiglaM.TabIndex = 70;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(18, 42);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(52, 13);
		label6.Size = size;
		this.Label5.TabIndex = 67;
		this.Label5.Text = "Nombre";
		this.TBNombreM.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreM.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreM = this.TBNombreM;
		location = new System.Drawing.Point(91, 38);
		tBNombreM.Location = location;
		this.TBNombreM.MaxLength = 50;
		this.TBNombreM.Name = "TBNombreM";
		this.TBNombreM.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreM2 = this.TBNombreM;
		size = new System.Drawing.Size(197, 23);
		tBNombreM2.Size = size;
		this.TBNombreM.TabIndex = 66;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label7;
		location = new System.Drawing.Point(18, 17);
		label7.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label8 = this.Label7;
		size = new System.Drawing.Size(47, 13);
		label8.Size = size;
		this.Label7.TabIndex = 65;
		this.Label7.Text = "Código";
		this.TBCodigoM.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoM.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoM = this.TBCodigoM;
		location = new System.Drawing.Point(91, 13);
		tBCodigoM.Location = location;
		this.TBCodigoM.MaxLength = 5;
		this.TBCodigoM.Name = "TBCodigoM";
		this.TBCodigoM.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoM2 = this.TBCodigoM;
		size = new System.Drawing.Size(75, 23);
		tBCodigoM2.Size = size;
		this.TBCodigoM.TabIndex = 64;
		System.Windows.Forms.Button bModificarM = this._BModificarM;
		location = new System.Drawing.Point(83, 280);
		bModificarM.Location = location;
		this._BModificarM.Name = "BModificarM";
		System.Windows.Forms.Button bModificarM2 = this._BModificarM;
		size = new System.Drawing.Size(67, 24);
		bModificarM2.Size = size;
		this._BModificarM.TabIndex = 61;
		this._BModificarM.Text = "Modificar";
		this._BModificarM.UseVisualStyleBackColor = true;
		this._DGVMuestras.AllowUserToAddRows = false;
		this._DGVMuestras.AllowUserToDeleteRows = false;
		this._DGVMuestras.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVMuestras.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVMuestras = this._DGVMuestras;
		location = new System.Drawing.Point(11, 92);
		dGVMuestras.Location = location;
		this._DGVMuestras.Name = "DGVMuestras";
		this._DGVMuestras.RowHeadersWidth = 24;
		this._DGVMuestras.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVMuestras2 = this._DGVMuestras;
		size = new System.Drawing.Size(285, 182);
		dGVMuestras2.Size = size;
		this._DGVMuestras.TabIndex = 59;
		System.Windows.Forms.Button bCrearM = this._BCrearM;
		location = new System.Drawing.Point(10, 280);
		bCrearM.Location = location;
		this._BCrearM.Name = "BCrearM";
		System.Windows.Forms.Button bCrearM2 = this._BCrearM;
		size = new System.Drawing.Size(67, 24);
		bCrearM2.Size = size;
		this._BCrearM.TabIndex = 58;
		this._BCrearM.Text = "Crear";
		this._BCrearM.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bListarM = this._BListarM;
		location = new System.Drawing.Point(229, 280);
		bListarM.Location = location;
		this._BListarM.Name = "BListarM";
		System.Windows.Forms.Button bListarM2 = this._BListarM;
		size = new System.Drawing.Size(67, 24);
		bListarM2.Size = size;
		this._BListarM.TabIndex = 63;
		this._BListarM.Text = "Listar";
		this._BListarM.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarM = this._BEliminarM;
		location = new System.Drawing.Point(156, 280);
		bEliminarM.Location = location;
		this._BEliminarM.Name = "BEliminarM";
		System.Windows.Forms.Button bEliminarM2 = this._BEliminarM;
		size = new System.Drawing.Size(67, 24);
		bEliminarM2.Size = size;
		this._BEliminarM.TabIndex = 62;
		this._BEliminarM.Text = "Eliminar";
		this._BEliminarM.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarM = this._BCancelarM;
		location = new System.Drawing.Point(229, 280);
		bCancelarM.Location = location;
		this._BCancelarM.Name = "BCancelarM";
		System.Windows.Forms.Button bCancelarM2 = this._BCancelarM;
		size = new System.Drawing.Size(67, 24);
		bCancelarM2.Size = size;
		this._BCancelarM.TabIndex = 57;
		this._BCancelarM.Text = "Cancelar";
		this._BCancelarM.UseVisualStyleBackColor = true;
		this._BCancelarM.Visible = false;
		System.Windows.Forms.Button bAceptarM = this._BAceptarM;
		location = new System.Drawing.Point(156, 280);
		bAceptarM.Location = location;
		this._BAceptarM.Name = "BAceptarM";
		System.Windows.Forms.Button bAceptarM2 = this._BAceptarM;
		size = new System.Drawing.Size(67, 24);
		bAceptarM2.Size = size;
		this._BAceptarM.TabIndex = 56;
		this._BAceptarM.Text = "Aceptar";
		this._BAceptarM.UseVisualStyleBackColor = true;
		this._BAceptarM.Visible = false;
		this.Label18.AutoSize = true;
		this.Label18.BackColor = System.Drawing.Color.Transparent;
		this.Label18.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label18;
		location = new System.Drawing.Point(356, 144);
		label9.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label10 = this.Label18;
		size = new System.Drawing.Size(118, 13);
		label10.Size = size;
		this.Label18.TabIndex = 53;
		this.Label18.Text = "Tipos de Muestra";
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
		this.MSPrincipal.TabIndex = 59;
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
		this._TSMIConstituyentes.Enabled = false;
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
		this.PEle4.BackColor = System.Drawing.Color.Transparent;
		this.PEle4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEle4.Controls.Add(this._BRecop);
		this.PEle4.Controls.Add(this.Label17);
		this.PEle4.Controls.Add(this.TBPlural4);
		this.PEle4.Controls.Add(this.L4);
		this.PEle4.Controls.Add(this.TBCodigo4);
		this.PEle4.Controls.Add(this._BModificarE4);
		this.PEle4.Controls.Add(this._BCambiarE4);
		this.PEle4.Controls.Add(this._DGVElemento4);
		this.PEle4.Controls.Add(this._BCrearE4);
		this.PEle4.Controls.Add(this.GBElemento4);
		this.PEle4.Controls.Add(this.Label12);
		this.PEle4.Controls.Add(this.TBElemento4);
		this.PEle4.Controls.Add(this._BListarE4);
		this.PEle4.Controls.Add(this._BEliminarE4);
		this.PEle4.Controls.Add(this._BCancelarE4);
		this.PEle4.Controls.Add(this._BAceptarE4);
		System.Windows.Forms.Panel pEle = this.PEle4;
		location = new System.Drawing.Point(671, 47);
		pEle.Location = location;
		this.PEle4.Name = "PEle4";
		System.Windows.Forms.Panel pEle2 = this.PEle4;
		size = new System.Drawing.Size(323, 621);
		pEle2.Size = size;
		this.PEle4.TabIndex = 221;
		System.Windows.Forms.Button bRecop = this._BRecop;
		location = new System.Drawing.Point(237, 292);
		bRecop.Location = location;
		this._BRecop.Name = "BRecop";
		System.Windows.Forms.Button bRecop2 = this._BRecop;
		size = new System.Drawing.Size(68, 24);
		bRecop2.Size = size;
		this._BRecop.TabIndex = 159;
		this._BRecop.Text = "Recopilar";
		this._BRecop.UseVisualStyleBackColor = true;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label17;
		location = new System.Drawing.Point(34, 39);
		label11.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label12 = this.Label17;
		size = new System.Drawing.Size(39, 13);
		label12.Size = size;
		this.Label17.TabIndex = 158;
		this.Label17.Text = "Plural";
		this.TBPlural4.BackColor = System.Drawing.SystemColors.Control;
		this.TBPlural4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPlural4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPlural = this.TBPlural4;
		location = new System.Drawing.Point(77, 35);
		tBPlural.Location = location;
		this.TBPlural4.MaxLength = 50;
		this.TBPlural4.Name = "TBPlural4";
		this.TBPlural4.ReadOnly = true;
		System.Windows.Forms.TextBox tBPlural2 = this.TBPlural4;
		size = new System.Drawing.Size(151, 23);
		tBPlural2.Size = size;
		this.TBPlural4.TabIndex = 157;
		this.L4.AutoSize = true;
		this.L4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label l = this.L4;
		location = new System.Drawing.Point(20, 305);
		l.Location = location;
		this.L4.Name = "L4";
		System.Windows.Forms.Label l2 = this.L4;
		size = new System.Drawing.Size(16, 13);
		l2.Size = size;
		this.L4.TabIndex = 147;
		this.L4.Text = "#";
		this.TBCodigo4.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigo4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigo4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigo = this.TBCodigo4;
		location = new System.Drawing.Point(200, 10);
		tBCodigo.Location = location;
		this.TBCodigo4.MaxLength = 5;
		this.TBCodigo4.Name = "TBCodigo4";
		this.TBCodigo4.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigo2 = this.TBCodigo4;
		size = new System.Drawing.Size(28, 23);
		tBCodigo2.Size = size;
		this.TBCodigo4.TabIndex = 68;
		this.TBCodigo4.Visible = false;
		System.Windows.Forms.Button bModificarE = this._BModificarE4;
		location = new System.Drawing.Point(92, 591);
		bModificarE.Location = location;
		this._BModificarE4.Name = "BModificarE4";
		System.Windows.Forms.Button bModificarE2 = this._BModificarE4;
		size = new System.Drawing.Size(67, 24);
		bModificarE2.Size = size;
		this._BModificarE4.TabIndex = 61;
		this._BModificarE4.Text = "Modificar";
		this._BModificarE4.UseVisualStyleBackColor = true;
		this._BCambiarE4.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bCambiarE = this._BCambiarE4;
		location = new System.Drawing.Point(237, 10);
		bCambiarE.Location = location;
		this._BCambiarE4.Name = "BCambiarE4";
		System.Windows.Forms.Button bCambiarE2 = this._BCambiarE4;
		size = new System.Drawing.Size(68, 24);
		bCambiarE2.Size = size;
		this._BCambiarE4.TabIndex = 60;
		this._BCambiarE4.Text = "Renombrar";
		this._BCambiarE4.UseVisualStyleBackColor = true;
		this._DGVElemento4.AllowUserToAddRows = false;
		this._DGVElemento4.AllowUserToDeleteRows = false;
		this._DGVElemento4.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVElemento4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVElemento = this._DGVElemento4;
		location = new System.Drawing.Point(17, 320);
		dGVElemento.Location = location;
		this._DGVElemento4.Name = "DGVElemento4";
		this._DGVElemento4.ReadOnly = true;
		this._DGVElemento4.RowHeadersWidth = 24;
		this._DGVElemento4.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVElemento4.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVElemento2 = this._DGVElemento4;
		size = new System.Drawing.Size(287, 265);
		dGVElemento2.Size = size;
		this._DGVElemento4.TabIndex = 59;
		System.Windows.Forms.Button bCrearE = this._BCrearE4;
		location = new System.Drawing.Point(19, 591);
		bCrearE.Location = location;
		this._BCrearE4.Name = "BCrearE4";
		System.Windows.Forms.Button bCrearE2 = this._BCrearE4;
		size = new System.Drawing.Size(67, 24);
		bCrearE2.Size = size;
		this._BCrearE4.TabIndex = 58;
		this._BCrearE4.Text = "Crear";
		this._BCrearE4.UseVisualStyleBackColor = true;
		this.GBElemento4.Controls.Add(this.CBDig);
		this.GBElemento4.Controls.Add(this.TBDig);
		this.GBElemento4.Controls.Add(this.Label23);
		this.GBElemento4.Controls.Add(this.CBPosicion4);
		this.GBElemento4.Controls.Add(this.Label21);
		this.GBElemento4.Controls.Add(this.TBPosicion4);
		this.GBElemento4.Controls.Add(this.CBTipo4);
		this.GBElemento4.Controls.Add(this.Label35);
		this.GBElemento4.Controls.Add(this.Label32);
		this.GBElemento4.Controls.Add(this.CBForm4);
		this.GBElemento4.Controls.Add(this.Label31);
		this.GBElemento4.Controls.Add(this.TBCant4);
		this.GBElemento4.Controls.Add(this.Label28);
		this.GBElemento4.Controls.Add(this.Label27);
		this.GBElemento4.Controls.Add(this.CHBSE4);
		this.GBElemento4.Controls.Add(this.CHBE4);
		this.GBElemento4.Controls.Add(this.Label9);
		this.GBElemento4.Controls.Add(this.TBIdE4);
		this.GBElemento4.Controls.Add(this.Label10);
		this.GBElemento4.Controls.Add(this.TBNombreE4);
		this.GBElemento4.Controls.Add(this.Label11);
		this.GBElemento4.Controls.Add(this.TBCodigoE4);
		this.GBElemento4.Controls.Add(this.TBForm4);
		this.GBElemento4.Controls.Add(this.CBTam4);
		this.GBElemento4.Controls.Add(this.TBTam4);
		this.GBElemento4.Controls.Add(this.CBEsp4);
		this.GBElemento4.Controls.Add(this.TBEsp4);
		this.GBElemento4.Controls.Add(this.TBTipo4);
		System.Windows.Forms.GroupBox gBElemento = this.GBElemento4;
		location = new System.Drawing.Point(10, 55);
		gBElemento.Location = location;
		this.GBElemento4.Name = "GBElemento4";
		System.Windows.Forms.GroupBox gBElemento2 = this.GBElemento4;
		size = new System.Drawing.Size(302, 234);
		gBElemento2.Size = size;
		this.GBElemento4.TabIndex = 55;
		this.GBElemento4.TabStop = false;
		this.CBDig.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBDig.FormattingEnabled = true;
		this.CBDig.Items.AddRange(new object[6] { "", "6", "7", "8", "9", "10" });
		System.Windows.Forms.ComboBox cBDig = this.CBDig;
		location = new System.Drawing.Point(254, 101);
		cBDig.Location = location;
		this.CBDig.Name = "CBDig";
		System.Windows.Forms.ComboBox cBDig2 = this.CBDig;
		size = new System.Drawing.Size(37, 21);
		cBDig2.Size = size;
		this.CBDig.TabIndex = 86;
		this.CBDig.Visible = false;
		this.TBDig.BackColor = System.Drawing.SystemColors.Control;
		this.TBDig.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBDig.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDig = this.TBDig;
		location = new System.Drawing.Point(254, 100);
		tBDig.Location = location;
		this.TBDig.MaxLength = 5;
		this.TBDig.Name = "TBDig";
		this.TBDig.ReadOnly = true;
		System.Windows.Forms.TextBox tBDig2 = this.TBDig;
		size = new System.Drawing.Size(37, 23);
		tBDig2.Size = size;
		this.TBDig.TabIndex = 85;
		this.TBDig.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label23.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label23;
		location = new System.Drawing.Point(203, 104);
		label13.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label14 = this.Label23;
		size = new System.Drawing.Size(46, 13);
		label14.Size = size;
		this.Label23.TabIndex = 84;
		this.Label23.Text = "Dígitos";
		this.CBPosicion4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPosicion4.FormattingEnabled = true;
		this.CBPosicion4.Items.AddRange(new object[2] { "Prefijo", "Sufijo" });
		System.Windows.Forms.ComboBox cBPosicion = this.CBPosicion4;
		location = new System.Drawing.Point(103, 127);
		cBPosicion.Location = location;
		this.CBPosicion4.Name = "CBPosicion4";
		System.Windows.Forms.ComboBox cBPosicion2 = this.CBPosicion4;
		size = new System.Drawing.Size(81, 21);
		cBPosicion2.Size = size;
		this.CBPosicion4.TabIndex = 82;
		this.CBPosicion4.Visible = false;
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label21;
		location = new System.Drawing.Point(45, 130);
		label15.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label16 = this.Label21;
		size = new System.Drawing.Size(53, 13);
		label16.Size = size;
		this.Label21.TabIndex = 81;
		this.Label21.Text = "Posición";
		this.TBPosicion4.BackColor = System.Drawing.SystemColors.Control;
		this.TBPosicion4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPosicion4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPosicion = this.TBPosicion4;
		location = new System.Drawing.Point(103, 126);
		tBPosicion.Location = location;
		this.TBPosicion4.MaxLength = 0;
		this.TBPosicion4.Name = "TBPosicion4";
		this.TBPosicion4.ReadOnly = true;
		System.Windows.Forms.TextBox tBPosicion2 = this.TBPosicion4;
		size = new System.Drawing.Size(79, 23);
		tBPosicion2.Size = size;
		this.TBPosicion4.TabIndex = 83;
		this.CBTipo4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBTipo4.FormattingEnabled = true;
		this.CBTipo4.Items.AddRange(new object[3] { "Suero", "Orina", "Otro" });
		System.Windows.Forms.ComboBox cBTipo = this.CBTipo4;
		location = new System.Drawing.Point(103, 153);
		cBTipo.Location = location;
		this.CBTipo4.Name = "CBTipo4";
		System.Windows.Forms.ComboBox cBTipo2 = this.CBTipo4;
		size = new System.Drawing.Size(81, 21);
		cBTipo2.Size = size;
		this.CBTipo4.TabIndex = 79;
		this.CBTipo4.Visible = false;
		this.Label35.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label35;
		location = new System.Drawing.Point(67, 156);
		label17.Location = location;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label18 = this.Label35;
		size = new System.Drawing.Size(31, 13);
		label18.Size = size;
		this.Label35.TabIndex = 78;
		this.Label35.Text = "Tipo";
		this.Label32.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label32;
		location = new System.Drawing.Point(35, 207);
		label19.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label20 = this.Label32;
		size = new System.Drawing.Size(63, 13);
		label20.Size = size;
		this.Label32.TabIndex = 75;
		this.Label32.Text = "Específico";
		this.CBForm4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBForm4.FormattingEnabled = true;
		this.CBForm4.Items.AddRange(new object[3] { "Code 128", "Code 39", "Sin C.B." });
		System.Windows.Forms.ComboBox cBForm = this.CBForm4;
		location = new System.Drawing.Point(103, 101);
		cBForm.Location = location;
		this.CBForm4.Name = "CBForm4";
		System.Windows.Forms.ComboBox cBForm2 = this.CBForm4;
		size = new System.Drawing.Size(81, 21);
		cBForm2.Size = size;
		this.CBForm4.TabIndex = 71;
		this.CBForm4.Visible = false;
		this.Label31.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label31;
		location = new System.Drawing.Point(22, 104);
		label21.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label22 = this.Label31;
		size = new System.Drawing.Size(76, 13);
		label22.Size = size;
		this.Label31.TabIndex = 70;
		this.Label31.Text = "Codificación";
		this.TBCant4.BackColor = System.Drawing.SystemColors.Control;
		this.TBCant4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCant4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCant = this.TBCant4;
		location = new System.Drawing.Point(254, 16);
		tBCant.Location = location;
		this.TBCant4.MaxLength = 2;
		this.TBCant4.Name = "TBCant4";
		this.TBCant4.ReadOnly = true;
		System.Windows.Forms.TextBox tBCant2 = this.TBCant4;
		size = new System.Drawing.Size(37, 23);
		tBCant2.Size = size;
		this.TBCant4.TabIndex = 68;
		this.TBCant4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label28.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label28;
		location = new System.Drawing.Point(46, 182);
		label23.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label24 = this.Label28;
		size = new System.Drawing.Size(52, 13);
		label24.Size = size;
		this.Label28.TabIndex = 66;
		this.Label28.Text = "Tamaño";
		this.Label27.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label27;
		location = new System.Drawing.Point(191, 19);
		label25.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label26 = this.Label27;
		size = new System.Drawing.Size(59, 13);
		label26.Size = size;
		this.Label27.TabIndex = 65;
		this.Label27.Text = "Etiquetas";
		this.CHBSE4.AutoSize = true;
		this.CHBSE4.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CHBSE4.Enabled = false;
		System.Windows.Forms.CheckBox cHBSE = this.CHBSE4;
		location = new System.Drawing.Point(103, 29);
		cHBSE.Location = location;
		this.CHBSE4.Name = "CHBSE4";
		System.Windows.Forms.CheckBox cHBSE2 = this.CHBSE4;
		size = new System.Drawing.Size(78, 17);
		cHBSE2.Size = size;
		this.CHBSE4.TabIndex = 63;
		this.CHBSE4.Text = "NoVisible";
		this.CHBSE4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CHBSE4.UseVisualStyleBackColor = true;
		this.CHBE4.AutoSize = true;
		this.CHBE4.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CHBE4.Enabled = false;
		System.Windows.Forms.CheckBox cHBE = this.CHBE4;
		location = new System.Drawing.Point(99, 11);
		cHBE.Location = location;
		this.CHBE4.Name = "CHBE4";
		System.Windows.Forms.CheckBox cHBE2 = this.CHBE4;
		size = new System.Drawing.Size(82, 17);
		cHBE2.Size = size;
		this.CHBE4.TabIndex = 62;
		this.CHBE4.Text = "Habilitado";
		this.CHBE4.UseVisualStyleBackColor = true;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label9;
		location = new System.Drawing.Point(3, 78);
		label27.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label28 = this.Label9;
		size = new System.Drawing.Size(95, 13);
		label28.Size = size;
		this.Label9.TabIndex = 60;
		this.Label9.Text = "SubDescripción";
		this.TBIdE4.BackColor = System.Drawing.SystemColors.Control;
		this.TBIdE4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIdE4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIdE = this.TBIdE4;
		location = new System.Drawing.Point(103, 74);
		tBIdE.Location = location;
		this.TBIdE4.MaxLength = 25;
		this.TBIdE4.Name = "TBIdE4";
		this.TBIdE4.ReadOnly = true;
		System.Windows.Forms.TextBox tBIdE2 = this.TBIdE4;
		size = new System.Drawing.Size(188, 23);
		tBIdE2.Size = size;
		this.TBIdE4.TabIndex = 59;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label10;
		location = new System.Drawing.Point(24, 53);
		label29.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label30 = this.Label10;
		size = new System.Drawing.Size(73, 13);
		label30.Size = size;
		this.Label10.TabIndex = 58;
		this.Label10.Text = "Descripción";
		this.TBNombreE4.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreE4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreE4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreE = this.TBNombreE4;
		location = new System.Drawing.Point(103, 49);
		tBNombreE.Location = location;
		this.TBNombreE4.MaxLength = 50;
		this.TBNombreE4.Name = "TBNombreE4";
		this.TBNombreE4.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreE2 = this.TBNombreE4;
		size = new System.Drawing.Size(188, 23);
		tBNombreE2.Size = size;
		this.TBNombreE4.TabIndex = 57;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label11;
		location = new System.Drawing.Point(4, 19);
		label31.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label32 = this.Label11;
		size = new System.Drawing.Size(52, 13);
		label32.Size = size;
		this.Label11.TabIndex = 56;
		this.Label11.Text = "Valor Id";
		this.TBCodigoE4.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoE4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoE4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoE = this.TBCodigoE4;
		location = new System.Drawing.Point(58, 16);
		tBCodigoE.Location = location;
		this.TBCodigoE4.MaxLength = 2;
		this.TBCodigoE4.Name = "TBCodigoE4";
		this.TBCodigoE4.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoE2 = this.TBCodigoE4;
		size = new System.Drawing.Size(37, 23);
		tBCodigoE2.Size = size;
		this.TBCodigoE4.TabIndex = 55;
		this.TBForm4.BackColor = System.Drawing.SystemColors.Control;
		this.TBForm4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBForm4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBForm = this.TBForm4;
		location = new System.Drawing.Point(103, 100);
		tBForm.Location = location;
		this.TBForm4.MaxLength = 0;
		this.TBForm4.Name = "TBForm4";
		this.TBForm4.ReadOnly = true;
		System.Windows.Forms.TextBox tBForm2 = this.TBForm4;
		size = new System.Drawing.Size(79, 23);
		tBForm2.Size = size;
		this.TBForm4.TabIndex = 73;
		this.CBTam4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBTam4.FormattingEnabled = true;
		this.CBTam4.Items.AddRange(new object[2] { "Compacto", "Extendido" });
		System.Windows.Forms.ComboBox cBTam = this.CBTam4;
		location = new System.Drawing.Point(103, 179);
		cBTam.Location = location;
		this.CBTam4.Name = "CBTam4";
		System.Windows.Forms.ComboBox cBTam2 = this.CBTam4;
		size = new System.Drawing.Size(95, 21);
		cBTam2.Size = size;
		this.CBTam4.TabIndex = 69;
		this.CBTam4.Visible = false;
		this.TBTam4.BackColor = System.Drawing.SystemColors.Control;
		this.TBTam4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBTam4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBTam = this.TBTam4;
		location = new System.Drawing.Point(103, 178);
		tBTam.Location = location;
		this.TBTam4.MaxLength = 0;
		this.TBTam4.Name = "TBTam4";
		this.TBTam4.ReadOnly = true;
		System.Windows.Forms.TextBox tBTam2 = this.TBTam4;
		size = new System.Drawing.Size(95, 23);
		tBTam2.Size = size;
		this.TBTam4.TabIndex = 74;
		this.CBEsp4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBEsp4.FormattingEnabled = true;
		this.CBEsp4.Items.AddRange(new object[3] { "", "Mostrar Siglas Exs.", "Codificar Nombre" });
		System.Windows.Forms.ComboBox cBEsp = this.CBEsp4;
		location = new System.Drawing.Point(103, 205);
		cBEsp.Location = location;
		this.CBEsp4.Name = "CBEsp4";
		System.Windows.Forms.ComboBox cBEsp2 = this.CBEsp4;
		size = new System.Drawing.Size(129, 21);
		cBEsp2.Size = size;
		this.CBEsp4.TabIndex = 76;
		this.CBEsp4.Visible = false;
		this.TBEsp4.BackColor = System.Drawing.SystemColors.Control;
		this.TBEsp4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEsp4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEsp = this.TBEsp4;
		location = new System.Drawing.Point(103, 204);
		tBEsp.Location = location;
		this.TBEsp4.MaxLength = 0;
		this.TBEsp4.Name = "TBEsp4";
		this.TBEsp4.ReadOnly = true;
		System.Windows.Forms.TextBox tBEsp2 = this.TBEsp4;
		size = new System.Drawing.Size(130, 23);
		tBEsp2.Size = size;
		this.TBEsp4.TabIndex = 77;
		this.TBTipo4.BackColor = System.Drawing.SystemColors.Control;
		this.TBTipo4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBTipo4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBTipo = this.TBTipo4;
		location = new System.Drawing.Point(103, 152);
		tBTipo.Location = location;
		this.TBTipo4.MaxLength = 0;
		this.TBTipo4.Name = "TBTipo4";
		this.TBTipo4.ReadOnly = true;
		System.Windows.Forms.TextBox tBTipo2 = this.TBTipo4;
		size = new System.Drawing.Size(79, 23);
		tBTipo2.Size = size;
		this.TBTipo4.TabIndex = 80;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label12;
		location = new System.Drawing.Point(13, 14);
		label33.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label34 = this.Label12;
		size = new System.Drawing.Size(60, 13);
		label34.Size = size;
		this.Label12.TabIndex = 54;
		this.Label12.Text = "Elemento";
		this.TBElemento4.BackColor = System.Drawing.SystemColors.Control;
		this.TBElemento4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBElemento4.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBElemento = this.TBElemento4;
		location = new System.Drawing.Point(77, 10);
		tBElemento.Location = location;
		this.TBElemento4.MaxLength = 50;
		this.TBElemento4.Name = "TBElemento4";
		this.TBElemento4.ReadOnly = true;
		System.Windows.Forms.TextBox tBElemento2 = this.TBElemento4;
		size = new System.Drawing.Size(151, 23);
		tBElemento2.Size = size;
		this.TBElemento4.TabIndex = 53;
		System.Windows.Forms.Button bListarE = this._BListarE4;
		location = new System.Drawing.Point(238, 591);
		bListarE.Location = location;
		this._BListarE4.Name = "BListarE4";
		System.Windows.Forms.Button bListarE2 = this._BListarE4;
		size = new System.Drawing.Size(67, 24);
		bListarE2.Size = size;
		this._BListarE4.TabIndex = 63;
		this._BListarE4.Text = "Listar";
		this._BListarE4.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarE = this._BEliminarE4;
		location = new System.Drawing.Point(165, 591);
		bEliminarE.Location = location;
		this._BEliminarE4.Name = "BEliminarE4";
		System.Windows.Forms.Button bEliminarE2 = this._BEliminarE4;
		size = new System.Drawing.Size(67, 24);
		bEliminarE2.Size = size;
		this._BEliminarE4.TabIndex = 62;
		this._BEliminarE4.Text = "Eliminar";
		this._BEliminarE4.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarE = this._BCancelarE4;
		location = new System.Drawing.Point(238, 591);
		bCancelarE.Location = location;
		this._BCancelarE4.Name = "BCancelarE4";
		System.Windows.Forms.Button bCancelarE2 = this._BCancelarE4;
		size = new System.Drawing.Size(67, 24);
		bCancelarE2.Size = size;
		this._BCancelarE4.TabIndex = 57;
		this._BCancelarE4.Text = "Cancelar";
		this._BCancelarE4.UseVisualStyleBackColor = true;
		this._BCancelarE4.Visible = false;
		System.Windows.Forms.Button bAceptarE = this._BAceptarE4;
		location = new System.Drawing.Point(165, 591);
		bAceptarE.Location = location;
		this._BAceptarE4.Name = "BAceptarE4";
		System.Windows.Forms.Button bAceptarE2 = this._BAceptarE4;
		size = new System.Drawing.Size(67, 24);
		bAceptarE2.Size = size;
		this._BAceptarE4.TabIndex = 56;
		this._BAceptarE4.Text = "Aceptar";
		this._BAceptarE4.UseVisualStyleBackColor = true;
		this._BAceptarE4.Visible = false;
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		this.Label1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label35 = this.Label1;
		location = new System.Drawing.Point(680, 39);
		label35.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label36 = this.Label1;
		size = new System.Drawing.Size(138, 13);
		label36.Size = size;
		this.Label1.TabIndex = 222;
		this.Label1.Text = "Rotulación de Tubos";
		this.PEle2.BackColor = System.Drawing.Color.Transparent;
		this.PEle2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEle2.Controls.Add(this.Label20);
		this.PEle2.Controls.Add(this.TBPlural2);
		this.PEle2.Controls.Add(this.L2);
		this.PEle2.Controls.Add(this.TBCodigo2);
		this.PEle2.Controls.Add(this._BModificarE2);
		this.PEle2.Controls.Add(this._BCambiarE2);
		this.PEle2.Controls.Add(this._DGVElemento2);
		this.PEle2.Controls.Add(this._BCrearE2);
		this.PEle2.Controls.Add(this.GBElemento2);
		this.PEle2.Controls.Add(this.Label8);
		this.PEle2.Controls.Add(this.TBElemento2);
		this.PEle2.Controls.Add(this._BListarE2);
		this.PEle2.Controls.Add(this._BEliminarE2);
		this.PEle2.Controls.Add(this._BCancelarE2);
		this.PEle2.Controls.Add(this._BAceptarE2);
		System.Windows.Forms.Panel pEle3 = this.PEle2;
		location = new System.Drawing.Point(14, 34);
		pEle3.Location = location;
		this.PEle2.Name = "PEle2";
		System.Windows.Forms.Panel pEle4 = this.PEle2;
		size = new System.Drawing.Size(309, 345);
		pEle4.Size = size;
		this.PEle2.TabIndex = 223;
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label20;
		location = new System.Drawing.Point(27, 35);
		label37.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label38 = this.Label20;
		size = new System.Drawing.Size(39, 13);
		label38.Size = size;
		this.Label20.TabIndex = 158;
		this.Label20.Text = "Plural";
		this.TBPlural2.BackColor = System.Drawing.SystemColors.Control;
		this.TBPlural2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPlural2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPlural3 = this.TBPlural2;
		location = new System.Drawing.Point(70, 31);
		tBPlural3.Location = location;
		this.TBPlural2.MaxLength = 50;
		this.TBPlural2.Name = "TBPlural2";
		this.TBPlural2.ReadOnly = true;
		System.Windows.Forms.TextBox tBPlural4 = this.TBPlural2;
		size = new System.Drawing.Size(151, 23);
		tBPlural4.Size = size;
		this.TBPlural2.TabIndex = 157;
		this.L2.AutoSize = true;
		this.L2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label l3 = this.L2;
		location = new System.Drawing.Point(16, 163);
		l3.Location = location;
		this.L2.Name = "L2";
		System.Windows.Forms.Label l4 = this.L2;
		size = new System.Drawing.Size(16, 13);
		l4.Size = size;
		this.L2.TabIndex = 147;
		this.L2.Text = "#";
		this.TBCodigo2.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigo2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigo2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigo3 = this.TBCodigo2;
		location = new System.Drawing.Point(193, 6);
		tBCodigo3.Location = location;
		this.TBCodigo2.MaxLength = 5;
		this.TBCodigo2.Name = "TBCodigo2";
		this.TBCodigo2.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigo4 = this.TBCodigo2;
		size = new System.Drawing.Size(28, 23);
		tBCodigo4.Size = size;
		this.TBCodigo2.TabIndex = 68;
		this.TBCodigo2.Visible = false;
		System.Windows.Forms.Button bModificarE3 = this._BModificarE2;
		location = new System.Drawing.Point(86, 314);
		bModificarE3.Location = location;
		this._BModificarE2.Name = "BModificarE2";
		System.Windows.Forms.Button bModificarE4 = this._BModificarE2;
		size = new System.Drawing.Size(67, 24);
		bModificarE4.Size = size;
		this._BModificarE2.TabIndex = 61;
		this._BModificarE2.Text = "Modificar";
		this._BModificarE2.UseVisualStyleBackColor = true;
		this._BCambiarE2.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bCambiarE3 = this._BCambiarE2;
		location = new System.Drawing.Point(230, 6);
		bCambiarE3.Location = location;
		this._BCambiarE2.Name = "BCambiarE2";
		System.Windows.Forms.Button bCambiarE4 = this._BCambiarE2;
		size = new System.Drawing.Size(68, 24);
		bCambiarE4.Size = size;
		this._BCambiarE2.TabIndex = 60;
		this._BCambiarE2.Text = "Renombrar";
		this._BCambiarE2.UseVisualStyleBackColor = true;
		this._DGVElemento2.AllowUserToAddRows = false;
		this._DGVElemento2.AllowUserToDeleteRows = false;
		this._DGVElemento2.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVElemento2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVElemento3 = this._DGVElemento2;
		location = new System.Drawing.Point(13, 178);
		dGVElemento3.Location = location;
		this._DGVElemento2.Name = "DGVElemento2";
		this._DGVElemento2.ReadOnly = true;
		this._DGVElemento2.RowHeadersWidth = 24;
		this._DGVElemento2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVElemento2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVElemento4 = this._DGVElemento2;
		size = new System.Drawing.Size(285, 132);
		dGVElemento4.Size = size;
		this._DGVElemento2.TabIndex = 59;
		System.Windows.Forms.Button bCrearE3 = this._BCrearE2;
		location = new System.Drawing.Point(13, 314);
		bCrearE3.Location = location;
		this._BCrearE2.Name = "BCrearE2";
		System.Windows.Forms.Button bCrearE4 = this._BCrearE2;
		size = new System.Drawing.Size(67, 24);
		bCrearE4.Size = size;
		this._BCrearE2.TabIndex = 58;
		this._BCrearE2.Text = "Crear";
		this._BCrearE2.UseVisualStyleBackColor = true;
		this.GBElemento2.Controls.Add(this.CBFormato2);
		this.GBElemento2.Controls.Add(this.RBFPro2);
		this.GBElemento2.Controls.Add(this.CHBSE2);
		this.GBElemento2.Controls.Add(this.RBFGlo2);
		this.GBElemento2.Controls.Add(this.CHBE2);
		this.GBElemento2.Controls.Add(this.Label34);
		this.GBElemento2.Controls.Add(this.Label3);
		this.GBElemento2.Controls.Add(this.TBIdE2);
		this.GBElemento2.Controls.Add(this.Label2);
		this.GBElemento2.Controls.Add(this.TBNombreE2);
		this.GBElemento2.Controls.Add(this.Label6);
		this.GBElemento2.Controls.Add(this.TBCodigoE2);
		System.Windows.Forms.GroupBox gBElemento3 = this.GBElemento2;
		location = new System.Drawing.Point(11, 51);
		gBElemento3.Location = location;
		this.GBElemento2.Name = "GBElemento2";
		System.Windows.Forms.GroupBox gBElemento4 = this.GBElemento2;
		size = new System.Drawing.Size(285, 118);
		gBElemento4.Size = size;
		this.GBElemento2.TabIndex = 55;
		this.GBElemento2.TabStop = false;
		this.CBFormato2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBFormato2.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBFormato = this.CBFormato2;
		location = new System.Drawing.Point(226, 91);
		cBFormato.Location = location;
		this.CBFormato2.Name = "CBFormato2";
		System.Windows.Forms.ComboBox cBFormato2 = this.CBFormato2;
		size = new System.Drawing.Size(46, 21);
		cBFormato2.Size = size;
		this.CBFormato2.TabIndex = 62;
		this.RBFPro2.AutoSize = true;
		System.Windows.Forms.RadioButton rBFPro = this.RBFPro2;
		location = new System.Drawing.Point(159, 94);
		rBFPro.Location = location;
		this.RBFPro2.Name = "RBFPro2";
		System.Windows.Forms.RadioButton rBFPro2 = this.RBFPro2;
		size = new System.Drawing.Size(61, 17);
		rBFPro2.Size = size;
		this.RBFPro2.TabIndex = 59;
		this.RBFPro2.Text = "propio";
		this.RBFPro2.UseVisualStyleBackColor = true;
		this.CHBSE2.AutoSize = true;
		this.CHBSE2.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBSE3 = this.CHBSE2;
		location = new System.Drawing.Point(184, 68);
		cHBSE3.Location = location;
		this.CHBSE2.Name = "CHBSE2";
		System.Windows.Forms.CheckBox cHBSE4 = this.CHBSE2;
		size = new System.Drawing.Size(89, 17);
		cHBSE4.Size = size;
		this.CHBSE2.TabIndex = 63;
		this.CHBSE2.Text = "controlable";
		this.CHBSE2.UseVisualStyleBackColor = true;
		this.RBFGlo2.AutoSize = true;
		this.RBFGlo2.Checked = true;
		System.Windows.Forms.RadioButton rBFGlo = this.RBFGlo2;
		location = new System.Drawing.Point(91, 94);
		rBFGlo.Location = location;
		this.RBFGlo2.Name = "RBFGlo2";
		System.Windows.Forms.RadioButton rBFGlo2 = this.RBFGlo2;
		size = new System.Drawing.Size(59, 17);
		rBFGlo2.Size = size;
		this.RBFGlo2.TabIndex = 61;
		this.RBFGlo2.TabStop = true;
		this.RBFGlo2.Text = "global";
		this.RBFGlo2.UseVisualStyleBackColor = true;
		this.CHBE2.AutoSize = true;
		this.CHBE2.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBE3 = this.CHBE2;
		location = new System.Drawing.Point(190, 18);
		cHBE3.Location = location;
		this.CHBE2.Name = "CHBE2";
		System.Windows.Forms.CheckBox cHBE4 = this.CHBE2;
		size = new System.Drawing.Size(82, 17);
		cHBE4.Size = size;
		this.CHBE2.TabIndex = 62;
		this.CHBE2.Text = "Habilitado";
		this.CHBE2.UseVisualStyleBackColor = true;
		this.Label34.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label34;
		location = new System.Drawing.Point(11, 96);
		label39.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label40 = this.Label34;
		size = new System.Drawing.Size(54, 13);
		label40.Size = size;
		this.Label34.TabIndex = 60;
		this.Label34.Text = "Formato";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label3;
		location = new System.Drawing.Point(11, 69);
		label41.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label42 = this.Label3;
		size = new System.Drawing.Size(56, 13);
		label42.Size = size;
		this.Label3.TabIndex = 60;
		this.Label3.Text = "Id/Desc.";
		this.TBIdE2.BackColor = System.Drawing.SystemColors.Control;
		this.TBIdE2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIdE2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIdE3 = this.TBIdE2;
		location = new System.Drawing.Point(75, 65);
		tBIdE3.Location = location;
		this.TBIdE2.MaxLength = 25;
		this.TBIdE2.Name = "TBIdE2";
		this.TBIdE2.ReadOnly = true;
		System.Windows.Forms.TextBox tBIdE4 = this.TBIdE2;
		size = new System.Drawing.Size(107, 23);
		tBIdE4.Size = size;
		this.TBIdE2.TabIndex = 59;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label2;
		location = new System.Drawing.Point(11, 44);
		label43.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label44 = this.Label2;
		size = new System.Drawing.Size(52, 13);
		label44.Size = size;
		this.Label2.TabIndex = 58;
		this.Label2.Text = "Nombre";
		this.TBNombreE2.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreE2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreE2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreE3 = this.TBNombreE2;
		location = new System.Drawing.Point(75, 40);
		tBNombreE3.Location = location;
		this.TBNombreE2.MaxLength = 50;
		this.TBNombreE2.Name = "TBNombreE2";
		this.TBNombreE2.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreE4 = this.TBNombreE2;
		size = new System.Drawing.Size(197, 23);
		tBNombreE4.Size = size;
		this.TBNombreE2.TabIndex = 57;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label6;
		location = new System.Drawing.Point(11, 19);
		label45.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label46 = this.Label6;
		size = new System.Drawing.Size(47, 13);
		label46.Size = size;
		this.Label6.TabIndex = 56;
		this.Label6.Text = "Código";
		this.TBCodigoE2.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoE2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoE2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoE3 = this.TBCodigoE2;
		location = new System.Drawing.Point(75, 15);
		tBCodigoE3.Location = location;
		this.TBCodigoE2.MaxLength = 5;
		this.TBCodigoE2.Name = "TBCodigoE2";
		this.TBCodigoE2.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoE4 = this.TBCodigoE2;
		size = new System.Drawing.Size(75, 23);
		tBCodigoE4.Size = size;
		this.TBCodigoE2.TabIndex = 55;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label8;
		location = new System.Drawing.Point(6, 10);
		label47.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label48 = this.Label8;
		size = new System.Drawing.Size(60, 13);
		label48.Size = size;
		this.Label8.TabIndex = 54;
		this.Label8.Text = "Elemento";
		this.TBElemento2.BackColor = System.Drawing.SystemColors.Control;
		this.TBElemento2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBElemento2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBElemento3 = this.TBElemento2;
		location = new System.Drawing.Point(70, 6);
		tBElemento3.Location = location;
		this.TBElemento2.MaxLength = 50;
		this.TBElemento2.Name = "TBElemento2";
		this.TBElemento2.ReadOnly = true;
		System.Windows.Forms.TextBox tBElemento4 = this.TBElemento2;
		size = new System.Drawing.Size(151, 23);
		tBElemento4.Size = size;
		this.TBElemento2.TabIndex = 53;
		System.Windows.Forms.Button bListarE3 = this._BListarE2;
		location = new System.Drawing.Point(232, 314);
		bListarE3.Location = location;
		this._BListarE2.Name = "BListarE2";
		System.Windows.Forms.Button bListarE4 = this._BListarE2;
		size = new System.Drawing.Size(67, 24);
		bListarE4.Size = size;
		this._BListarE2.TabIndex = 63;
		this._BListarE2.Text = "Listar";
		this._BListarE2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarE3 = this._BEliminarE2;
		location = new System.Drawing.Point(159, 314);
		bEliminarE3.Location = location;
		this._BEliminarE2.Name = "BEliminarE2";
		System.Windows.Forms.Button bEliminarE4 = this._BEliminarE2;
		size = new System.Drawing.Size(67, 24);
		bEliminarE4.Size = size;
		this._BEliminarE2.TabIndex = 62;
		this._BEliminarE2.Text = "Eliminar";
		this._BEliminarE2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarE3 = this._BCancelarE2;
		location = new System.Drawing.Point(232, 314);
		bCancelarE3.Location = location;
		this._BCancelarE2.Name = "BCancelarE2";
		System.Windows.Forms.Button bCancelarE4 = this._BCancelarE2;
		size = new System.Drawing.Size(67, 24);
		bCancelarE4.Size = size;
		this._BCancelarE2.TabIndex = 57;
		this._BCancelarE2.Text = "Cancelar";
		this._BCancelarE2.UseVisualStyleBackColor = true;
		this._BCancelarE2.Visible = false;
		System.Windows.Forms.Button bAceptarE3 = this._BAceptarE2;
		location = new System.Drawing.Point(159, 314);
		bAceptarE3.Location = location;
		this._BAceptarE2.Name = "BAceptarE2";
		System.Windows.Forms.Button bAceptarE4 = this._BAceptarE2;
		size = new System.Drawing.Size(67, 24);
		bAceptarE4.Size = size;
		this._BAceptarE2.TabIndex = 56;
		this._BAceptarE2.Text = "Aceptar";
		this._BAceptarE2.UseVisualStyleBackColor = true;
		this._BAceptarE2.Visible = false;
		this.PEle3.BackColor = System.Drawing.Color.Transparent;
		this.PEle3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEle3.Controls.Add(this.Label19);
		this.PEle3.Controls.Add(this.TBPlural3);
		this.PEle3.Controls.Add(this.L3);
		this.PEle3.Controls.Add(this.TBCodigo3);
		this.PEle3.Controls.Add(this._BModificarE3);
		this.PEle3.Controls.Add(this._BCambiarE3);
		this.PEle3.Controls.Add(this._DGVElemento3);
		this.PEle3.Controls.Add(this._BCrearE3);
		this.PEle3.Controls.Add(this.GBElemento3);
		this.PEle3.Controls.Add(this.Label16);
		this.PEle3.Controls.Add(this.TBElemento3);
		this.PEle3.Controls.Add(this._BListarE3);
		this.PEle3.Controls.Add(this._BEliminarE3);
		this.PEle3.Controls.Add(this._BCancelarE3);
		this.PEle3.Controls.Add(this._BAceptarE3);
		System.Windows.Forms.Panel pEle5 = this.PEle3;
		location = new System.Drawing.Point(14, 385);
		pEle5.Location = location;
		this.PEle3.Name = "PEle3";
		System.Windows.Forms.Panel pEle6 = this.PEle3;
		size = new System.Drawing.Size(309, 289);
		pEle6.Size = size;
		this.PEle3.TabIndex = 224;
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label19;
		location = new System.Drawing.Point(27, 35);
		label49.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label50 = this.Label19;
		size = new System.Drawing.Size(39, 13);
		label50.Size = size;
		this.Label19.TabIndex = 158;
		this.Label19.Text = "Plural";
		this.TBPlural3.BackColor = System.Drawing.SystemColors.Control;
		this.TBPlural3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPlural3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPlural5 = this.TBPlural3;
		location = new System.Drawing.Point(70, 31);
		tBPlural5.Location = location;
		this.TBPlural3.MaxLength = 50;
		this.TBPlural3.Name = "TBPlural3";
		this.TBPlural3.ReadOnly = true;
		System.Windows.Forms.TextBox tBPlural6 = this.TBPlural3;
		size = new System.Drawing.Size(151, 23);
		tBPlural6.Size = size;
		this.TBPlural3.TabIndex = 157;
		this.L3.AutoSize = true;
		this.L3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label l5 = this.L3;
		location = new System.Drawing.Point(14, 137);
		l5.Location = location;
		this.L3.Name = "L3";
		System.Windows.Forms.Label l6 = this.L3;
		size = new System.Drawing.Size(16, 13);
		l6.Size = size;
		this.L3.TabIndex = 147;
		this.L3.Text = "#";
		this.TBCodigo3.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigo3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigo3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigo5 = this.TBCodigo3;
		location = new System.Drawing.Point(193, 6);
		tBCodigo5.Location = location;
		this.TBCodigo3.MaxLength = 5;
		this.TBCodigo3.Name = "TBCodigo3";
		this.TBCodigo3.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigo6 = this.TBCodigo3;
		size = new System.Drawing.Size(28, 23);
		tBCodigo6.Size = size;
		this.TBCodigo3.TabIndex = 68;
		this.TBCodigo3.Visible = false;
		System.Windows.Forms.Button bModificarE5 = this._BModificarE3;
		location = new System.Drawing.Point(84, 258);
		bModificarE5.Location = location;
		this._BModificarE3.Name = "BModificarE3";
		System.Windows.Forms.Button bModificarE6 = this._BModificarE3;
		size = new System.Drawing.Size(67, 24);
		bModificarE6.Size = size;
		this._BModificarE3.TabIndex = 61;
		this._BModificarE3.Text = "Modificar";
		this._BModificarE3.UseVisualStyleBackColor = true;
		this._BCambiarE3.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bCambiarE5 = this._BCambiarE3;
		location = new System.Drawing.Point(230, 6);
		bCambiarE5.Location = location;
		this._BCambiarE3.Name = "BCambiarE3";
		System.Windows.Forms.Button bCambiarE6 = this._BCambiarE3;
		size = new System.Drawing.Size(68, 24);
		bCambiarE6.Size = size;
		this._BCambiarE3.TabIndex = 60;
		this._BCambiarE3.Text = "Renombrar";
		this._BCambiarE3.UseVisualStyleBackColor = true;
		this._DGVElemento3.AllowUserToAddRows = false;
		this._DGVElemento3.AllowUserToDeleteRows = false;
		this._DGVElemento3.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVElemento3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVElemento5 = this._DGVElemento3;
		location = new System.Drawing.Point(11, 152);
		dGVElemento5.Location = location;
		this._DGVElemento3.Name = "DGVElemento3";
		this._DGVElemento3.ReadOnly = true;
		this._DGVElemento3.RowHeadersWidth = 24;
		this._DGVElemento3.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVElemento3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVElemento6 = this._DGVElemento3;
		size = new System.Drawing.Size(285, 102);
		dGVElemento6.Size = size;
		this._DGVElemento3.TabIndex = 59;
		System.Windows.Forms.Button bCrearE5 = this._BCrearE3;
		location = new System.Drawing.Point(11, 258);
		bCrearE5.Location = location;
		this._BCrearE3.Name = "BCrearE3";
		System.Windows.Forms.Button bCrearE6 = this._BCrearE3;
		size = new System.Drawing.Size(67, 24);
		bCrearE6.Size = size;
		this._BCrearE3.TabIndex = 58;
		this._BCrearE3.Text = "Crear";
		this._BCrearE3.UseVisualStyleBackColor = true;
		this.GBElemento3.Controls.Add(this.CHBSE3);
		this.GBElemento3.Controls.Add(this.CHBE3);
		this.GBElemento3.Controls.Add(this.Label13);
		this.GBElemento3.Controls.Add(this.TBIdE3);
		this.GBElemento3.Controls.Add(this.Label14);
		this.GBElemento3.Controls.Add(this.TBNombreE3);
		this.GBElemento3.Controls.Add(this.Label15);
		this.GBElemento3.Controls.Add(this.TBCodigoE3);
		System.Windows.Forms.GroupBox gBElemento5 = this.GBElemento3;
		location = new System.Drawing.Point(11, 50);
		gBElemento5.Location = location;
		this.GBElemento3.Name = "GBElemento3";
		System.Windows.Forms.GroupBox gBElemento6 = this.GBElemento3;
		size = new System.Drawing.Size(285, 94);
		gBElemento6.Size = size;
		this.GBElemento3.TabIndex = 55;
		this.GBElemento3.TabStop = false;
		this.CHBSE3.AutoSize = true;
		this.CHBSE3.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBSE5 = this.CHBSE3;
		location = new System.Drawing.Point(207, 68);
		cHBSE5.Location = location;
		this.CHBSE3.Name = "CHBSE3";
		System.Windows.Forms.CheckBox cHBSE6 = this.CHBSE3;
		size = new System.Drawing.Size(66, 17);
		cHBSE6.Size = size;
		this.CHBSE3.TabIndex = 63;
		this.CHBSE3.Text = "selecto";
		this.CHBSE3.UseVisualStyleBackColor = true;
		this.CHBE3.AutoSize = true;
		this.CHBE3.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBE5 = this.CHBE3;
		location = new System.Drawing.Point(190, 18);
		cHBE5.Location = location;
		this.CHBE3.Name = "CHBE3";
		System.Windows.Forms.CheckBox cHBE6 = this.CHBE3;
		size = new System.Drawing.Size(82, 17);
		cHBE6.Size = size;
		this.CHBE3.TabIndex = 62;
		this.CHBE3.Text = "Habilitado";
		this.CHBE3.UseVisualStyleBackColor = true;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label51 = this.Label13;
		location = new System.Drawing.Point(11, 69);
		label51.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label52 = this.Label13;
		size = new System.Drawing.Size(56, 13);
		label52.Size = size;
		this.Label13.TabIndex = 60;
		this.Label13.Text = "Id/Desc.";
		this.TBIdE3.BackColor = System.Drawing.SystemColors.Control;
		this.TBIdE3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIdE3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIdE5 = this.TBIdE3;
		location = new System.Drawing.Point(75, 65);
		tBIdE5.Location = location;
		this.TBIdE3.MaxLength = 25;
		this.TBIdE3.Name = "TBIdE3";
		this.TBIdE3.ReadOnly = true;
		System.Windows.Forms.TextBox tBIdE6 = this.TBIdE3;
		size = new System.Drawing.Size(123, 23);
		tBIdE6.Size = size;
		this.TBIdE3.TabIndex = 59;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label53 = this.Label14;
		location = new System.Drawing.Point(11, 44);
		label53.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label54 = this.Label14;
		size = new System.Drawing.Size(52, 13);
		label54.Size = size;
		this.Label14.TabIndex = 58;
		this.Label14.Text = "Nombre";
		this.TBNombreE3.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreE3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreE3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreE5 = this.TBNombreE3;
		location = new System.Drawing.Point(75, 40);
		tBNombreE5.Location = location;
		this.TBNombreE3.MaxLength = 50;
		this.TBNombreE3.Name = "TBNombreE3";
		this.TBNombreE3.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreE6 = this.TBNombreE3;
		size = new System.Drawing.Size(197, 23);
		tBNombreE6.Size = size;
		this.TBNombreE3.TabIndex = 57;
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label55 = this.Label15;
		location = new System.Drawing.Point(11, 19);
		label55.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label56 = this.Label15;
		size = new System.Drawing.Size(47, 13);
		label56.Size = size;
		this.Label15.TabIndex = 56;
		this.Label15.Text = "Código";
		this.TBCodigoE3.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoE3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoE3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoE5 = this.TBCodigoE3;
		location = new System.Drawing.Point(75, 15);
		tBCodigoE5.Location = location;
		this.TBCodigoE3.MaxLength = 5;
		this.TBCodigoE3.Name = "TBCodigoE3";
		this.TBCodigoE3.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoE6 = this.TBCodigoE3;
		size = new System.Drawing.Size(75, 23);
		tBCodigoE6.Size = size;
		this.TBCodigoE3.TabIndex = 55;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label57 = this.Label16;
		location = new System.Drawing.Point(6, 10);
		label57.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label58 = this.Label16;
		size = new System.Drawing.Size(60, 13);
		label58.Size = size;
		this.Label16.TabIndex = 54;
		this.Label16.Text = "Elemento";
		this.TBElemento3.BackColor = System.Drawing.SystemColors.Control;
		this.TBElemento3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBElemento3.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBElemento5 = this.TBElemento3;
		location = new System.Drawing.Point(70, 6);
		tBElemento5.Location = location;
		this.TBElemento3.MaxLength = 50;
		this.TBElemento3.Name = "TBElemento3";
		this.TBElemento3.ReadOnly = true;
		System.Windows.Forms.TextBox tBElemento6 = this.TBElemento3;
		size = new System.Drawing.Size(151, 23);
		tBElemento6.Size = size;
		this.TBElemento3.TabIndex = 53;
		System.Windows.Forms.Button bListarE5 = this._BListarE3;
		location = new System.Drawing.Point(229, 258);
		bListarE5.Location = location;
		this._BListarE3.Name = "BListarE3";
		System.Windows.Forms.Button bListarE6 = this._BListarE3;
		size = new System.Drawing.Size(67, 24);
		bListarE6.Size = size;
		this._BListarE3.TabIndex = 63;
		this._BListarE3.Text = "Listar";
		this._BListarE3.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarE5 = this._BEliminarE3;
		location = new System.Drawing.Point(158, 258);
		bEliminarE5.Location = location;
		this._BEliminarE3.Name = "BEliminarE3";
		System.Windows.Forms.Button bEliminarE6 = this._BEliminarE3;
		size = new System.Drawing.Size(67, 24);
		bEliminarE6.Size = size;
		this._BEliminarE3.TabIndex = 62;
		this._BEliminarE3.Text = "Eliminar";
		this._BEliminarE3.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarE5 = this._BCancelarE3;
		location = new System.Drawing.Point(230, 258);
		bCancelarE5.Location = location;
		this._BCancelarE3.Name = "BCancelarE3";
		System.Windows.Forms.Button bCancelarE6 = this._BCancelarE3;
		size = new System.Drawing.Size(67, 24);
		bCancelarE6.Size = size;
		this._BCancelarE3.TabIndex = 57;
		this._BCancelarE3.Text = "Cancelar";
		this._BCancelarE3.UseVisualStyleBackColor = true;
		this._BCancelarE3.Visible = false;
		System.Windows.Forms.Button bAceptarE5 = this._BAceptarE3;
		location = new System.Drawing.Point(157, 258);
		bAceptarE5.Location = location;
		this._BAceptarE3.Name = "BAceptarE3";
		System.Windows.Forms.Button bAceptarE6 = this._BAceptarE3;
		size = new System.Drawing.Size(67, 24);
		bAceptarE6.Size = size;
		this._BAceptarE3.TabIndex = 56;
		this._BAceptarE3.Text = "Aceptar";
		this._BAceptarE3.UseVisualStyleBackColor = true;
		this._BAceptarE3.Visible = false;
		this._BRefresco.BackColor = System.Drawing.Color.WhiteSmoke;
		this._BRefresco.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRefresco = this._BRefresco;
		location = new System.Drawing.Point(941, 1);
		bRefresco.Location = location;
		this._BRefresco.Name = "BRefresco";
		System.Windows.Forms.Button bRefresco2 = this._BRefresco;
		size = new System.Drawing.Size(37, 24);
		bRefresco2.Size = size;
		this._BRefresco.TabIndex = 225;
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
		this.Controls.Add(this.PEle3);
		this.Controls.Add(this.PEle2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.PEle4);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.Label18);
		this.Controls.Add(this.PEleM);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu63_DefinicionesConstituyentes";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Definición de Elementos Constituyentes]";
		this.PEleM.ResumeLayout(false);
		this.PEleM.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVMuestras).EndInit();
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.PEle4.ResumeLayout(false);
		this.PEle4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento4).EndInit();
		this.GBElemento4.ResumeLayout(false);
		this.GBElemento4.PerformLayout();
		this.PEle2.ResumeLayout(false);
		this.PEle2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento2).EndInit();
		this.GBElemento2.ResumeLayout(false);
		this.GBElemento2.PerformLayout();
		this.PEle3.ResumeLayout(false);
		this.PEle3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVElemento3).EndInit();
		this.GBElemento3.ResumeLayout(false);
		this.GBElemento3.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void DefinicionesCon_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Definición de Elementos Constituyentes]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
			BRefresco.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Definición de Elementos Constituyentes]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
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
		soporte = Class4.EsSoporte(TSSLUsuario.Text);
		LeerAtributos(perfil);
		FijarColumnas();
		LeerNombres();
		LeerFormatos();
		LeerMuestras();
		LeerElemento2();
		LeerElemento3();
		LeerElemento4();
		if (Operators.CompareString(Strings.Mid(perfil, 47, 1), "1", TextCompare: false) == 0)
		{
			PEleM.Enabled = true;
		}
		else
		{
			PEleM.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 37, 1), "1", TextCompare: false) == 0)
		{
			PEle2.Enabled = true;
		}
		else
		{
			PEle2.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 38, 1), "1", TextCompare: false) == 0)
		{
			PEle3.Enabled = true;
		}
		else
		{
			PEle3.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 39, 1), "1", TextCompare: false) == 0)
		{
			PEle4.Enabled = true;
		}
		else
		{
			PEle4.Enabled = false;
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

	private void DefinCon_Activated(object sender, EventArgs e)
	{
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
	}

	public void Refrescar()
	{
		procesoM = true;
		proceso2 = true;
		proceso3 = true;
		proceso4 = true;
		LeerMuestras();
		HabilitarBotonesM();
		DesHabilitarTextosM();
		LeerElemento2();
		HabilitarBotones2();
		DesHabilitarTextos2();
		LeerElemento3();
		HabilitarBotones3();
		DesHabilitarTextos3();
		LeerElemento4();
		HabilitarBotones4();
		DesHabilitarTextos4();
		procesoM = false;
		proceso2 = true;
		proceso3 = true;
		proceso4 = false;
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
			TSMIConstituyentes.Enabled = false;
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

	private void BCrearM_Click(object sender, EventArgs e)
	{
		DesHabilitarBotonesM();
		procesoM = true;
		nuevoM = true;
		LimpiarTextosMuestras();
		HabilitarTextosM();
		TBCodigoM.Focus();
	}

	private void BCrearE2_Click(object sender, EventArgs e)
	{
		DesHabilitarBotones2();
		proceso2 = true;
		renombrar2 = false;
		nuevo2 = true;
		LimpiarTextos2();
		HabilitarTextos2();
		TBCodigoE2.Focus();
	}

	private void BCrearE3_Click(object sender, EventArgs e)
	{
		DesHabilitarBotones3();
		proceso3 = true;
		renombrar3 = false;
		nuevo3 = true;
		LimpiarTextos3();
		HabilitarTextos3();
		TBCodigoE3.Focus();
	}

	private void BCrearE4_Click(object sender, EventArgs e)
	{
		DesHabilitarBotones4();
		proceso4 = true;
		renombrar4 = false;
		nuevo4 = true;
		LimpiarTextos4();
		HabilitarTextos4();
		TBCodigoE4.Focus();
	}

	private void BModificarM_Click(object sender, EventArgs e)
	{
		DesHabilitarBotonesM();
		nuevoM = false;
		procesoM = true;
		HabilitarTextosM();
		LeerContenidoM();
		TBNombreM.Focus();
	}

	private void BModificarE2_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(DGVElemento2.Rows[DGVElemento2.CurrentRow.Index].Cells[0].Value, "", TextCompare: false))
			{
				DesHabilitarBotones2();
				nuevo2 = false;
				HabilitarTextos2();
				proceso2 = true;
				LeerContenidoElemento2();
				TBNombreE2.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BModificarE3_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(DGVElemento3.Rows[DGVElemento3.CurrentRow.Index].Cells[0].Value, "", TextCompare: false))
			{
				DesHabilitarBotones3();
				nuevo3 = false;
				HabilitarTextos3();
				proceso3 = true;
				LeerContenidoElemento3();
				TBNombreE3.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BModificarE4_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[0].Value, "", TextCompare: false))
			{
				DesHabilitarBotones4();
				nuevo4 = false;
				HabilitarTextos4();
				proceso4 = true;
				LeerContenidoElemento4();
				TBNombreE4.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BAceptarM_Click(object sender, EventArgs e)
	{
		if (nuevoM & (Operators.CompareString(TBCodigoM.Text, "", TextCompare: false) == 0))
		{
			MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCodigoM.Focus();
			return;
		}
		if (Operators.CompareString(TBNombreM.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBNombreM.Focus();
			return;
		}
		if (nuevoM & ExisteElemento(17, TBCodigoM.Text))
		{
			MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCodigoM.Focus();
			return;
		}
		if (nuevoM & ExisteNombre(17, TBNombreM.Text))
		{
			MessageBox.Show("este Nombre ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBNombreM.Focus();
			return;
		}
		if (Operators.CompareString(TBCompactoM.Text, "", TextCompare: false) == 0)
		{
			TBCompactoM.Text = TBNombreM.Text;
		}
		string cmdText = ((!nuevoM) ? ("UPDATE elementosdetL SET nombre= '" + TBNombreM.Text + "', sigla= '" + TBSiglaM.Text + "', compacto= '" + TBCompactoM.Text + "' WHERE numero= 17 AND codigo= '" + TBCodigoM.Text + "'") : ("INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto) VALUES (17, '" + TBCodigoM.Text + "', '" + TBNombreM.Text + "', '" + TBSiglaM.Text + "', '" + TBCompactoM.Text + "')"));
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		LeerMuestras();
		HabilitarBotonesM();
		DesHabilitarTextosM();
		Class4.ActivarCambio();
		procesoM = false;
	}

	private void BAceptarE2_Click(object sender, EventArgs e)
	{
		if (renombrar2)
		{
			if (Operators.CompareString(TBElemento2.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBElemento2.Focus();
				return;
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string cmdText = "UPDATE elementosdefL SET nombre= '" + TBElemento2.Text + "', plural= '" + TBPlural2.Text + "' WHERE numero= '" + TBCodigo2.Text + "'";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		else
		{
			if (nuevo2 & (Operators.CompareString(TBCodigoE2.Text, "", TextCompare: false) == 0))
			{
				MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBCodigoE2.Focus();
				return;
			}
			if (Operators.CompareString(TBNombreE2.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBNombreE2.Focus();
				return;
			}
			if (nuevo2 & ExisteElemento(2, TBCodigoE2.Text))
			{
				MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBCodigoE2.Focus();
				return;
			}
			if (nuevo2 & ExisteNombre(2, TBNombreE2.Text))
			{
				MessageBox.Show("este Nombre ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBNombreE2.Focus();
				return;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (CHBE2.Checked)
			{
				num = 1;
			}
			if (CHBSE2.Checked)
			{
				num2 = 1;
			}
			if (RBFPro2.Checked)
			{
				num3 = Conversions.ToInteger(CBFormato2.Text);
			}
			string cmdText2 = ((!nuevo2) ? ("UPDATE elementosdetL SET nombre= '" + TBNombreE2.Text + "', compacto= '" + TBIdE2.Text + "', habilitado= " + Conversions.ToString(num) + ", selecto= " + Conversions.ToString(num2) + ", formato= " + Conversions.ToString(num3) + " WHERE numero= 2 AND codigo= '" + TBCodigoE2.Text + "'") : ("INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto, formato) VALUES (2, '" + TBCodigoE2.Text + "', '" + TBNombreE2.Text + "', '', '" + TBIdE2.Text + "', " + Conversions.ToString(num) + ", " + Conversions.ToString(num2) + ", " + Conversions.ToString(num3) + ")"));
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
			oleDbConnection2.Open();
			object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
			LeerElemento2();
			DesHabilitarTextos2();
		}
		GBElemento2.Enabled = true;
		DGVElemento2.Enabled = true;
		TBElemento2.ReadOnly = true;
		TBPlural2.ReadOnly = true;
		HabilitarBotones2();
		Class4.ActivarCambio();
		renombrar2 = false;
		proceso2 = false;
	}

	private void BAceptarE3_Click(object sender, EventArgs e)
	{
		if (renombrar3)
		{
			if (Operators.CompareString(TBElemento3.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBElemento3.Focus();
				return;
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string cmdText = "UPDATE elementosdefL SET nombre= '" + TBElemento3.Text + "', plural= '" + TBPlural3.Text + "' WHERE numero= '" + TBCodigo3.Text + "'";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		else
		{
			if (nuevo3 & (Operators.CompareString(TBCodigoE3.Text, "", TextCompare: false) == 0))
			{
				MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBCodigoE3.Focus();
				return;
			}
			if (Operators.CompareString(TBNombreE3.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBNombreE3.Focus();
				return;
			}
			if (nuevo3 & ExisteElemento(3, TBCodigoE3.Text))
			{
				MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBCodigoE3.Focus();
				return;
			}
			if (nuevo3 & ExisteNombre(3, TBNombreE3.Text))
			{
				MessageBox.Show("este Nombre ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBNombreE3.Focus();
				return;
			}
			int num = 0;
			int num2 = 0;
			if (CHBE3.Checked)
			{
				num = 1;
			}
			if (CHBSE3.Checked)
			{
				num2 = 1;
			}
			string cmdText2 = ((!nuevo3) ? ("UPDATE elementosdetL SET nombre= '" + TBNombreE3.Text + "', compacto= '" + TBIdE3.Text + "', habilitado= " + Conversions.ToString(num) + ", selecto= " + Conversions.ToString(num2) + " WHERE numero= 3 AND codigo= '" + TBCodigoE3.Text + "'") : ("INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto) VALUES (3, '" + TBCodigoE3.Text + "', '" + TBNombreE3.Text + "', '', '" + TBIdE3.Text + "', " + Conversions.ToString(num) + ", " + Conversions.ToString(num2) + ")"));
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
			oleDbConnection2.Open();
			object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
			LeerElemento3();
			DesHabilitarTextos3();
		}
		GBElemento3.Enabled = true;
		DGVElemento3.Enabled = true;
		TBElemento3.ReadOnly = true;
		TBPlural3.ReadOnly = true;
		HabilitarBotones3();
		Class4.ActivarCambio();
		renombrar3 = false;
		proceso3 = false;
	}

	private void BAceptarE4_Click(object sender, EventArgs e)
	{
		if (renombrar4)
		{
			if (Operators.CompareString(TBElemento4.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBElemento4.Focus();
				return;
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string cmdText = "UPDATE elementosdefL SET nombre= '" + TBElemento4.Text + "', plural= '" + TBPlural4.Text + "' WHERE numero= '" + TBCodigo4.Text + "'";
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		else
		{
			if (nuevo4 & (Operators.CompareString(TBCodigoE4.Text, "", TextCompare: false) == 0))
			{
				MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBCodigoE4.Focus();
				return;
			}
			if (Operators.CompareString(TBNombreE4.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBNombreE4.Focus();
				return;
			}
			if (nuevo4 & ExisteElemento(4, TBCodigoE4.Text))
			{
				MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBCodigoE4.Focus();
				return;
			}
			if (nuevo4 & ExisteNombre(4, TBNombreE4.Text))
			{
				MessageBox.Show("este Nombre ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBNombreE4.Focus();
				return;
			}
			if (!Versioned.IsNumeric(CBDig.Text))
			{
				CBDig.Text = "8";
			}
			int num = (CHBE4.Checked ? 1 : 0);
			int num2 = (CHBSE4.Checked ? 1 : 0);
			if (Operators.CompareString(TBCant4.Text, "", TextCompare: false) == 0)
			{
				TBCant4.Text = "1";
			}
			int num3 = ((Operators.CompareString(CBTam4.Text, "Compacto", TextCompare: false) != 0) ? 3 : 2);
			int num4 = default;
			if (Operators.CompareString(CBForm4.Text, "Sin C.B.", TextCompare: false) == 0)
			{
				num4 = 0;
			}
			if (Operators.CompareString(CBForm4.Text, "Code 128", TextCompare: false) == 0)
			{
				num4 = 1;
			}
			if (Operators.CompareString(CBForm4.Text, "Code 39", TextCompare: false) == 0)
			{
				num4 = 3;
			}
			int num5 = Conversions.ToInteger(CBDig.Text);
			int num6 = default;
			if (Operators.CompareString(CBEsp4.Text, "", TextCompare: false) == 0)
			{
				num6 = 0;
			}
			if (Operators.CompareString(CBEsp4.Text, "Mostrar Siglas Exs.", TextCompare: false) == 0)
			{
				num6 = 2;
			}
			if (Operators.CompareString(CBEsp4.Text, "Codificar Nombre", TextCompare: false) == 0)
			{
				num6 = 3;
			}
			int num7 = default;
			if (Operators.CompareString(CBTipo4.Text, "Suero", TextCompare: false) == 0)
			{
				num7 = 0;
			}
			if (Operators.CompareString(CBTipo4.Text, "Orina", TextCompare: false) == 0)
			{
				num7 = 1;
			}
			if (Operators.CompareString(CBTipo4.Text, "Otro", TextCompare: false) == 0)
			{
				num7 = 9;
			}
			int num8 = default;
			if (Operators.CompareString(CBPosicion4.Text, "Prefijo", TextCompare: false) == 0)
			{
				num8 = 0;
			}
			if (Operators.CompareString(CBPosicion4.Text, "Sufijo", TextCompare: false) == 0)
			{
				num8 = 1;
			}
			string text;
			if (nuevo4)
			{
				text = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto, inicial, cupo, formato, alternativa, base, grupo) VALUES (";
				text = text + "4, '" + TBCodigoE4.Text + "', '" + TBNombreE4.Text + "', '" + num7 + "', '" + TBIdE4.Text + "', " + Conversions.ToString(num) + ", " + Conversions.ToString(num2) + ", " + Conversions.ToString(num3) + ", " + Conversions.ToString(Conversions.ToInteger(TBCant4.Text)) + ", " + Conversions.ToString(num8) + ", " + Conversions.ToString(num4) + ", '" + Conversions.ToString(num6) + "', '" + Conversions.ToString(num5) + "')";
			}
			else
			{
				text = "UPDATE elementosdetL SET nombre= '" + TBNombreE4.Text + "', compacto= '" + TBIdE4.Text + "', habilitado= " + Conversions.ToString(num) + ", selecto= " + Conversions.ToString(num2) + ", ";
				text = text + "cupo= " + Conversions.ToString(Conversions.ToInteger(TBCant4.Text)) + ", inicial= " + Conversions.ToString(num3) + ", alternativa= " + Conversions.ToString(num4) + ", base= '" + Conversions.ToString(num6) + "', sigla= '" + num7 + "', formato= " + Conversions.ToString(num8) + ", grupo= '" + Conversions.ToString(num5) + "'";
				text = text + " WHERE numero= 4 AND codigo= '" + TBCodigoE4.Text + "'";
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand(text, oleDbConnection2);
			oleDbConnection2.Open();
			object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
			LeerElemento4();
			DesHabilitarTextos4();
		}
		GBElemento4.Enabled = true;
		DGVElemento4.Enabled = true;
		TBElemento4.ReadOnly = true;
		TBPlural4.ReadOnly = true;
		HabilitarBotones4();
		Class4.ActivarCambio();
		renombrar4 = false;
		proceso4 = false;
	}

	private void BCancelarM_Click(object sender, EventArgs e)
	{
		HabilitarBotonesM();
		DesHabilitarTextosM();
		procesoM = false;
	}

	private void BCancelarE2_Click(object sender, EventArgs e)
	{
		LeerContenidoElemento2();
		DesHabilitarTextos2();
		DGVElemento2.Enabled = true;
		TBElemento2.ReadOnly = true;
		TBPlural2.ReadOnly = true;
		HabilitarBotones2();
		renombrar2 = false;
		proceso2 = false;
	}

	private void BCancelarE3_Click(object sender, EventArgs e)
	{
		LeerContenidoElemento3();
		DesHabilitarTextos3();
		DGVElemento3.Enabled = true;
		TBElemento3.ReadOnly = true;
		TBPlural3.ReadOnly = true;
		HabilitarBotones3();
		renombrar3 = false;
		proceso3 = false;
	}

	private void BCancelarE4_Click(object sender, EventArgs e)
	{
		LeerContenidoElemento4();
		DesHabilitarTextos4();
		DGVElemento4.Enabled = true;
		TBElemento4.ReadOnly = true;
		TBPlural4.ReadOnly = true;
		HabilitarBotones4();
		renombrar4 = false;
		proceso4 = false;
	}

	private void BEliminarM_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVMuestras.Rows[DGVMuestras.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			procesoM = true;
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM elementosdetL WHERE numero= 17 AND codigo= '", DGVMuestras.Rows[DGVMuestras.CurrentRow.Index].Cells[0].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerMuestras();
			procesoM = false;
		}
	}

	private void BEliminarE2_Click(object sender, EventArgs e)
	{
		try
		{
			if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVElemento2.Rows[DGVElemento2.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				proceso2 = true;
				string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM elementosdetL WHERE numero= 2 AND codigo= '", DGVElemento2.Rows[DGVElemento2.CurrentRow.Index].Cells[0].Value), "'"));
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				LimpiarTextos2();
				LeerElemento2();
				proceso2 = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BEliminarE2_MouseDown(object sender, MouseEventArgs e)
	{
		if (soporte && e.Button == MouseButtons.Right && MessageBox.Show("borrar todos los registros de " + TBElemento2.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show("está absolutamente seguro de borrar todos los registros de " + TBElemento2.Text + "?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM elementosdetL WHERE numero= 2", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			proceso2 = true;
			LimpiarTextos2();
			LeerElemento2();
			proceso2 = false;
		}
	}

	private void BEliminarE3_Click(object sender, EventArgs e)
	{
		try
		{
			if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVElemento3.Rows[DGVElemento3.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				proceso3 = true;
				string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM elementosdetL WHERE numero= 3 AND codigo= '", DGVElemento3.Rows[DGVElemento3.CurrentRow.Index].Cells[0].Value), "'"));
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				LimpiarTextos3();
				LeerElemento3();
				proceso3 = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BEliminarE3_MouseDown(object sender, MouseEventArgs e)
	{
		if (soporte && e.Button == MouseButtons.Right && MessageBox.Show("borrar todos los registros de " + TBElemento3.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show("está absolutamente seguro de borrar todos los registros de " + TBElemento3.Text + "?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM elementosdetL WHERE numero= 3", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			proceso3 = true;
			LimpiarTextos3();
			LeerElemento3();
			proceso3 = false;
		}
	}

	private void BEliminarE4_Click(object sender, EventArgs e)
	{
		try
		{
			if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				proceso4 = true;
				string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM elementosdetL WHERE numero= 4 AND codigo= '", DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[0].Value), "'"));
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				LimpiarTextos4();
				LeerElemento4();
				proceso4 = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BEliminarE4_MouseDown(object sender, MouseEventArgs e)
	{
		if (soporte && e.Button == MouseButtons.Right && MessageBox.Show("borrar todos los registros de " + TBElemento4.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show("está absolutamente seguro de borrar todos los registros de " + TBElemento4.Text + "?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM elementosdetL WHERE numero= 4", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			proceso4 = true;
			LimpiarTextos4();
			LeerElemento4();
			proceso4 = false;
		}
	}

	private void BRecop_Click(object sender, EventArgs e)
	{
		try
		{
			string text = Conversions.ToString(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[0].Value);
			string text2 = "";
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT compacto FROM examenesdefL WHERE categoria= '" + text + "' ORDER BY compacto", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						text2 = text2 + oleDbDataReader["compacto"].ToString() + "; ";
					}
				}
			}
			if (Operators.CompareString(text2, "", TextCompare: false) == 0)
			{
				MessageBox.Show(text + "no está asociado con ningún examen!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				MessageBox.Show(text + " está asociado con " + text2, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BListarM_Click(object sender, EventArgs e)
	{
		MessageBox.Show("Opción en preparación", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void BCambiarE2_Click(object sender, EventArgs e)
	{
		GBElemento2.Enabled = false;
		DGVElemento2.Enabled = false;
		TBElemento2.ReadOnly = false;
		TBPlural2.ReadOnly = false;
		DesHabilitarBotones2();
		renombrar2 = true;
		TBElemento2.Focus();
	}

	private void BCambiarE3_Click(object sender, EventArgs e)
	{
		GBElemento3.Enabled = false;
		DGVElemento3.Enabled = false;
		TBElemento3.ReadOnly = false;
		TBPlural3.ReadOnly = false;
		DesHabilitarBotones3();
		renombrar3 = true;
		TBElemento3.Focus();
	}

	private void BCambiarE4_Click(object sender, EventArgs e)
	{
		GBElemento4.Enabled = false;
		DGVElemento4.Enabled = false;
		TBElemento4.ReadOnly = false;
		TBPlural4.ReadOnly = false;
		DesHabilitarBotones4();
		renombrar4 = true;
		TBElemento4.Focus();
	}

	private void DGVMuestras_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!procesoM)
		{
			LeerContenidoM();
		}
	}

	private void DGVElemento2_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!proceso2)
		{
			LeerContenidoElemento2();
		}
	}

	private void DGVElemento3_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!proceso3)
		{
			LeerContenidoElemento3();
		}
	}

	private void DGVElemento4_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!proceso4)
		{
			LeerContenidoElemento4();
		}
	}

	private void DesHabilitarTextosM()
	{
		TBCodigoM.ReadOnly = true;
		TBNombreM.ReadOnly = true;
		TBSiglaM.ReadOnly = true;
		TBCompactoM.ReadOnly = true;
		DGVMuestras.Enabled = true;
	}

	private void DesHabilitarTextos2()
	{
		TBCodigoE2.ReadOnly = true;
		TBNombreE2.ReadOnly = true;
		TBIdE2.ReadOnly = true;
		CHBE2.Enabled = false;
		CHBSE2.Enabled = false;
		RBFGlo2.Enabled = false;
		RBFPro2.Enabled = false;
		CBFormato2.Enabled = false;
		DGVElemento2.Enabled = true;
	}

	private void DesHabilitarTextos3()
	{
		TBCodigoE3.ReadOnly = true;
		TBNombreE3.ReadOnly = true;
		TBIdE3.ReadOnly = true;
		CHBE3.Enabled = false;
		CHBSE3.Enabled = false;
		DGVElemento3.Enabled = true;
	}

	private void DesHabilitarTextos4()
	{
		TBCodigoE4.ReadOnly = true;
		TBNombreE4.ReadOnly = true;
		TBIdE4.ReadOnly = true;
		CHBE4.Enabled = false;
		CHBSE4.Enabled = false;
		TBCant4.ReadOnly = true;
		CBTam4.Enabled = false;
		CBForm4.Visible = false;
		TBForm4.Visible = true;
		CBDig.Visible = false;
		TBDig.Visible = true;
		CBTam4.Visible = false;
		TBTam4.Visible = true;
		CBEsp4.Visible = false;
		TBEsp4.Visible = true;
		CBTipo4.Visible = false;
		TBTipo4.Visible = true;
		CBPosicion4.Visible = false;
		TBPosicion4.Visible = true;
		DGVElemento4.Enabled = true;
	}

	private void HabilitarTextosM()
	{
		if (nuevoM)
		{
			TBCodigoM.ReadOnly = false;
		}
		else
		{
			TBCodigoM.ReadOnly = true;
		}
		TBNombreM.ReadOnly = false;
		TBSiglaM.ReadOnly = false;
		TBCompactoM.ReadOnly = false;
		DGVMuestras.Enabled = false;
	}

	private void HabilitarTextos2()
	{
		if (nuevo2)
		{
			TBCodigoE2.ReadOnly = false;
		}
		else
		{
			TBCodigoE2.ReadOnly = true;
		}
		TBNombreE2.ReadOnly = false;
		TBIdE2.ReadOnly = false;
		CHBE2.Enabled = true;
		CHBSE2.Enabled = true;
		RBFGlo2.Enabled = true;
		RBFPro2.Enabled = true;
		CBFormato2.Enabled = true;
		DGVElemento2.Enabled = false;
	}

	private void HabilitarTextos3()
	{
		if (nuevo3)
		{
			TBCodigoE3.ReadOnly = false;
		}
		else
		{
			TBCodigoE3.ReadOnly = true;
		}
		TBNombreE3.ReadOnly = false;
		TBIdE3.ReadOnly = false;
		CHBE3.Enabled = true;
		CHBSE3.Enabled = true;
		DGVElemento3.Enabled = false;
	}

	private void HabilitarTextos4()
	{
		if (nuevo4)
		{
			TBCodigoE4.ReadOnly = false;
		}
		else
		{
			TBCodigoE4.ReadOnly = true;
		}
		TBNombreE4.ReadOnly = false;
		TBIdE4.ReadOnly = false;
		CHBE4.Enabled = true;
		CHBSE4.Enabled = true;
		TBCant4.ReadOnly = false;
		CBTam4.Enabled = true;
		CBForm4.Visible = true;
		TBForm4.Visible = false;
		CBDig.Visible = true;
		TBDig.Visible = false;
		CBTam4.Visible = true;
		TBTam4.Visible = false;
		CBEsp4.Visible = true;
		TBEsp4.Visible = false;
		CBTipo4.Visible = true;
		TBTipo4.Visible = false;
		CBPosicion4.Visible = true;
		TBPosicion4.Visible = false;
		DGVElemento4.Enabled = false;
	}

	private void DesHabilitarBotonesM()
	{
		BCrearM.Visible = false;
		BModificarM.Visible = false;
		BEliminarM.Visible = false;
		BListarM.Visible = false;
		BAceptarM.Visible = true;
		BCancelarM.Visible = true;
	}

	private void DesHabilitarBotones2()
	{
		BCambiarE2.Visible = false;
		BCrearE2.Visible = false;
		BModificarE2.Visible = false;
		BEliminarE2.Visible = false;
		BListarE2.Visible = false;
		BAceptarE2.Visible = true;
		BCancelarE2.Visible = true;
	}

	private void DesHabilitarBotones3()
	{
		BCambiarE3.Visible = false;
		BCrearE3.Visible = false;
		BModificarE3.Visible = false;
		BEliminarE3.Visible = false;
		BListarE3.Visible = false;
		BAceptarE3.Visible = true;
		BCancelarE3.Visible = true;
	}

	private void DesHabilitarBotones4()
	{
		BCambiarE4.Visible = false;
		BCrearE4.Visible = false;
		BModificarE4.Visible = false;
		BEliminarE4.Visible = false;
		BListarE4.Visible = false;
		BRecop.Visible = false;
		BAceptarE4.Visible = true;
		BCancelarE4.Visible = true;
	}

	private void HabilitarBotonesM()
	{
		BCrearM.Visible = true;
		BModificarM.Visible = true;
		BEliminarM.Visible = true;
		BListarM.Visible = true;
		BAceptarM.Visible = false;
		BCancelarM.Visible = false;
	}

	private void HabilitarBotones2()
	{
		BCambiarE2.Visible = true;
		BCrearE2.Visible = true;
		BModificarE2.Visible = true;
		BEliminarE2.Visible = true;
		BListarE2.Visible = true;
		BAceptarE2.Visible = false;
		BCancelarE2.Visible = false;
	}

	private void HabilitarBotones3()
	{
		BCambiarE3.Visible = true;
		BCrearE3.Visible = true;
		BModificarE3.Visible = true;
		BEliminarE3.Visible = true;
		BListarE3.Visible = true;
		BAceptarE3.Visible = false;
		BCancelarE3.Visible = false;
	}

	private void HabilitarBotones4()
	{
		BCambiarE4.Visible = true;
		BCrearE4.Visible = true;
		BModificarE4.Visible = true;
		BEliminarE4.Visible = true;
		BListarE4.Visible = true;
		BRecop.Visible = true;
		BAceptarE4.Visible = false;
		BCancelarE4.Visible = false;
	}

	public void LimpiarTextosMuestras()
	{
		TBCodigoM.Text = "";
		TBNombreM.Text = "";
		TBSiglaM.Text = "";
		TBCompactoM.Text = "";
	}

	public void LimpiarTextos2()
	{
		TBCodigoE2.Text = "";
		TBNombreE2.Text = "";
		TBIdE2.Text = "";
		CHBE2.Checked = false;
		CHBSE2.Checked = false;
		RBFGlo2.Checked = true;
		CBFormato2.Text = "";
	}

	public void LimpiarTextos3()
	{
		TBCodigoE3.Text = "";
		TBNombreE3.Text = "";
		TBIdE3.Text = "";
		CHBE3.Checked = false;
		CHBSE3.Checked = false;
	}

	public void LimpiarTextos4()
	{
		TBCodigoE4.Text = "";
		TBNombreE4.Text = "";
		TBIdE4.Text = "";
		CHBE4.Checked = false;
		CHBSE4.Checked = false;
		TBCant4.Text = "";
		CBTam4.Text = "";
		TBForm4.Text = "";
		TBTam4.Text = "";
		TBEsp4.Text = "";
		TBTipo4.Text = "";
		TBPosicion4.Text = "";
	}

	public void FijarColumnas()
	{
		DataGridView dGVMuestras = DGVMuestras;
		dGVMuestras.Columns.Clear();
		dGVMuestras.Columns.Add("Codigo", "Codigo");
		dGVMuestras.Columns.Add("Nombre", "Nombre");
		dGVMuestras.Columns.Add("Sigla", "Sigla");
		dGVMuestras.Columns.Add("compacto", "compacto");
		dGVMuestras.Columns[0].Width = 50;
		dGVMuestras.Columns[1].Width = 150;
		dGVMuestras.Columns[2].Width = 50;
		dGVMuestras.Columns[3].Visible = false;
		dGVMuestras = null;
		DataGridView dGVElemento = DGVElemento2;
		dGVElemento.Columns.Clear();
		dGVElemento.Columns.Add("Codigo", "Codigo");
		dGVElemento.Columns.Add("Nombre", "Nombre");
		dGVElemento.Columns.Add("I/D", "I/D");
		dGVElemento.Columns.Add("hab", "hab");
		dGVElemento.Columns.Add("sel", "sel");
		dGVElemento.Columns.Add("formato", "formato");
		dGVElemento.Columns[0].Width = 50;
		dGVElemento.Columns[1].Width = 145;
		dGVElemento.Columns[2].Width = 50;
		dGVElemento.Columns[3].Visible = false;
		dGVElemento.Columns[4].Visible = false;
		dGVElemento.Columns[5].Visible = false;
		dGVElemento.Columns.Add("", "");
		dGVElemento.Columns[6].Width = 15;
		dGVElemento = null;
		DataGridView dGVElemento2 = DGVElemento3;
		dGVElemento2.Columns.Clear();
		dGVElemento2.Columns.Add("Codigo", "Codigo");
		dGVElemento2.Columns.Add("Nombre", "Nombre");
		dGVElemento2.Columns.Add("I/D", "I/D");
		dGVElemento2.Columns.Add("hab", "hab");
		dGVElemento2.Columns.Add("sel", "sel");
		dGVElemento2.Columns[0].Width = 50;
		dGVElemento2.Columns[1].Width = 145;
		dGVElemento2.Columns[2].Width = 50;
		dGVElemento2.Columns[3].Visible = false;
		dGVElemento2.Columns[4].Visible = false;
		dGVElemento2.Columns.Add("", "");
		dGVElemento2.Columns[5].Width = 15;
		dGVElemento2 = null;
		DataGridView dGVElemento3 = DGVElemento4;
		dGVElemento3.Columns.Clear();
		dGVElemento3.Columns.Add("Valor", "Valor");
		dGVElemento3.Columns.Add("Descripcion", "Descripcion");
		dGVElemento3.Columns.Add("SubD.", "SubD.");
		dGVElemento3.Columns.Add("hab", "hab");
		dGVElemento3.Columns.Add("sel", "sel");
		dGVElemento3.Columns[0].Width = 50;
		dGVElemento3.Columns[1].Width = 142;
		dGVElemento3.Columns[2].Width = 50;
		dGVElemento3.Columns[3].Visible = false;
		dGVElemento3.Columns[4].Visible = false;
		dGVElemento3.Columns.Add("inicial", "inicial");
		dGVElemento3.Columns.Add("cupo", "cupo");
		dGVElemento3.Columns.Add("formato", "formato");
		dGVElemento3.Columns[5].Visible = false;
		dGVElemento3.Columns[6].Visible = false;
		dGVElemento3.Columns[7].Visible = false;
		dGVElemento3.Columns.Add("alternativa", "alternativa");
		dGVElemento3.Columns.Add("base", "base");
		dGVElemento3.Columns.Add("sigla", "sigla");
		dGVElemento3.Columns[8].Visible = false;
		dGVElemento3.Columns[9].Visible = false;
		dGVElemento3.Columns[10].Visible = false;
		dGVElemento3.Columns.Add("digitos", "digitos");
		dGVElemento3.Columns[11].Visible = false;
		dGVElemento3.Columns.Add("", "");
		dGVElemento3.Columns[12].Width = 15;
		dGVElemento3 = null;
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
			CBFormato2.Items.Clear();
			while (oleDbDataReader.Read())
			{
				if (Operators.CompareString(oleDbDataReader["numero"].ToString(), "0", TextCompare: false) != 0)
				{
					CBFormato2.Items.Add(oleDbDataReader["numero"].ToString());
				}
			}
			CBFormato2.Items.Add("");
		}
	}

	private void LeerNombres()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdefL WHERE tipo= 'E' ORDER BY numero", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			int num = 1;
			if (!oleDbDataReader.HasRows)
			{
				return;
			}
			while (oleDbDataReader.Read())
			{
				if (num == 2)
				{
					TBElemento2.Text = oleDbDataReader["nombre"].ToString();
					TBPlural2.Text = oleDbDataReader["plural"].ToString();
					TBCodigo2.Text = oleDbDataReader["numero"].ToString();
				}
				if (num == 3)
				{
					TBElemento3.Text = oleDbDataReader["nombre"].ToString();
					TBPlural3.Text = oleDbDataReader["plural"].ToString();
					TBCodigo3.Text = oleDbDataReader["numero"].ToString();
				}
				if (num == 4)
				{
					TBElemento4.Text = oleDbDataReader["nombre"].ToString();
					TBPlural4.Text = oleDbDataReader["plural"].ToString();
					TBCodigo4.Text = oleDbDataReader["numero"].ToString();
				}
				num = checked(num + 1);
			}
		}
	}

	public void LeerMuestras()
	{
		DGVMuestras.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 17 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVMuestras.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["sigla"].ToString(), oleDbDataReader["compacto"].ToString());
				}
			}
		}
	}

	public void LeerElemento2()
	{
		DGVElemento2.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 2 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVElemento2.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["compacto"].ToString(), oleDbDataReader["habilitado"].ToString(), oleDbDataReader["selecto"].ToString(), oleDbDataReader["formato"].ToString());
				}
			}
		}
		L2.Text = checked(DGVElemento2.Rows.Count - 1).ToString();
	}

	public void LeerElemento3()
	{
		DGVElemento3.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 3 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVElemento3.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["compacto"].ToString(), oleDbDataReader["habilitado"].ToString(), oleDbDataReader["selecto"].ToString());
				}
			}
		}
		L3.Text = checked(DGVElemento3.Rows.Count - 1).ToString();
	}

	public void LeerElemento4()
	{
		DGVElemento4.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 4 ORDER BY codigo", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVElemento4.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["compacto"].ToString(), oleDbDataReader["habilitado"].ToString(), oleDbDataReader["selecto"].ToString(), oleDbDataReader["inicial"].ToString(), oleDbDataReader["cupo"].ToString(), oleDbDataReader["formato"].ToString(), oleDbDataReader["alternativa"].ToString(), oleDbDataReader["base"].ToString(), oleDbDataReader["sigla"].ToString(), oleDbDataReader["grupo"].ToString());
				}
			}
		}
		L4.Text = checked(DGVElemento4.Rows.Count - 1).ToString();
	}

	public void LeerContenidoM()
	{
		TBCodigoM.Text = Conversions.ToString(DGVMuestras.Rows[DGVMuestras.CurrentRow.Index].Cells[0].Value);
		TBNombreM.Text = Conversions.ToString(DGVMuestras.Rows[DGVMuestras.CurrentRow.Index].Cells[1].Value);
		TBSiglaM.Text = Conversions.ToString(DGVMuestras.Rows[DGVMuestras.CurrentRow.Index].Cells[2].Value);
		TBCompactoM.Text = Conversions.ToString(DGVMuestras.Rows[DGVMuestras.CurrentRow.Index].Cells[3].Value);
	}

	public void LeerContenidoElemento2()
	{
		TBCodigoE2.Text = Conversions.ToString(DGVElemento2.Rows[DGVElemento2.CurrentRow.Index].Cells[0].Value);
		TBNombreE2.Text = Conversions.ToString(DGVElemento2.Rows[DGVElemento2.CurrentRow.Index].Cells[1].Value);
		TBIdE2.Text = Conversions.ToString(DGVElemento2.Rows[DGVElemento2.CurrentRow.Index].Cells[2].Value);
		if (Operators.ConditionalCompareObjectEqual(DGVElemento2.Rows[DGVElemento2.CurrentRow.Index].Cells[3].Value, "1", TextCompare: false))
		{
			CHBE2.Checked = true;
		}
		else
		{
			CHBE2.Checked = false;
		}
		if (Operators.ConditionalCompareObjectEqual(DGVElemento2.Rows[DGVElemento2.CurrentRow.Index].Cells[4].Value, "1", TextCompare: false))
		{
			CHBSE2.Checked = true;
		}
		else
		{
			CHBSE2.Checked = false;
		}
		int num = Conversions.ToInteger(DGVElemento2.Rows[DGVElemento2.CurrentRow.Index].Cells[5].Value);
		if (num == 0)
		{
			RBFGlo2.Checked = true;
			CBFormato2.Text = "";
		}
		else
		{
			RBFPro2.Checked = true;
			CBFormato2.Text = Conversions.ToString(num);
		}
	}

	public void LeerContenidoElemento3()
	{
		TBCodigoE3.Text = Conversions.ToString(DGVElemento3.Rows[DGVElemento3.CurrentRow.Index].Cells[0].Value);
		TBNombreE3.Text = Conversions.ToString(DGVElemento3.Rows[DGVElemento3.CurrentRow.Index].Cells[1].Value);
		TBIdE3.Text = Conversions.ToString(DGVElemento3.Rows[DGVElemento3.CurrentRow.Index].Cells[2].Value);
		if (Operators.ConditionalCompareObjectEqual(DGVElemento3.Rows[DGVElemento3.CurrentRow.Index].Cells[3].Value, "1", TextCompare: false))
		{
			CHBE3.Checked = true;
		}
		else
		{
			CHBE3.Checked = false;
		}
		if (Operators.ConditionalCompareObjectEqual(DGVElemento3.Rows[DGVElemento3.CurrentRow.Index].Cells[4].Value, "1", TextCompare: false))
		{
			CHBSE3.Checked = true;
		}
		else
		{
			CHBSE3.Checked = false;
		}
	}

	public void LeerContenidoElemento4()
	{
		TBCodigoE4.Text = Conversions.ToString(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[0].Value);
		TBNombreE4.Text = Conversions.ToString(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[1].Value);
		TBIdE4.Text = Conversions.ToString(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[2].Value);
		if (Operators.ConditionalCompareObjectEqual(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[3].Value, "1", TextCompare: false))
		{
			CHBE4.Checked = true;
		}
		else
		{
			CHBE4.Checked = false;
		}
		if (Operators.ConditionalCompareObjectEqual(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[4].Value, "1", TextCompare: false))
		{
			CHBSE4.Checked = true;
		}
		else
		{
			CHBSE4.Checked = false;
		}
		TBCant4.Text = Conversions.ToString(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[6].Value);
		if (Operators.ConditionalCompareObjectEqual(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[5].Value, "2", TextCompare: false))
		{
			CBTam4.Text = "Compacto";
		}
		else
		{
			CBTam4.Text = "Extendido";
		}
		TBTam4.Text = CBTam4.Text;
		if (Operators.ConditionalCompareObjectEqual(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[7].Value, "0", TextCompare: false))
		{
			CBPosicion4.Text = "Prefijo";
		}
		if (Operators.ConditionalCompareObjectEqual(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[7].Value, "1", TextCompare: false))
		{
			CBPosicion4.Text = "Sufijo";
		}
		TBPosicion4.Text = CBPosicion4.Text;
		if (Operators.ConditionalCompareObjectEqual(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[8].Value, "3", TextCompare: false))
		{
			CBForm4.Text = "Code 39";
		}
		if (Operators.ConditionalCompareObjectEqual(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[8].Value, "1", TextCompare: false))
		{
			CBForm4.Text = "Code 128";
		}
		if (Operators.ConditionalCompareObjectEqual(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[8].Value, "0", TextCompare: false))
		{
			CBForm4.Text = "Sin C.B.";
		}
		TBForm4.Text = CBForm4.Text;
		if (Operators.ConditionalCompareObjectEqual(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[9].Value, "0", TextCompare: false))
		{
			CBEsp4.Text = "";
		}
		if (Operators.ConditionalCompareObjectEqual(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[9].Value, "2", TextCompare: false))
		{
			CBEsp4.Text = "Mostrar Siglas Exs.";
		}
		if (Operators.ConditionalCompareObjectEqual(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[9].Value, "3", TextCompare: false))
		{
			CBEsp4.Text = "Codificar Nombre";
		}
		TBEsp4.Text = CBEsp4.Text;
		if (Operators.ConditionalCompareObjectEqual(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[10].Value, "0", TextCompare: false))
		{
			CBTipo4.Text = "Suero";
		}
		if (Operators.ConditionalCompareObjectEqual(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[10].Value, "1", TextCompare: false))
		{
			CBTipo4.Text = "Orina";
		}
		if (Operators.ConditionalCompareObjectEqual(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[10].Value, "9", TextCompare: false))
		{
			CBTipo4.Text = "Otro";
		}
		TBTipo4.Text = CBTipo4.Text;
		CBDig.Text = Conversions.ToString(DGVElemento4.Rows[DGVElemento4.CurrentRow.Index].Cells[11].Value);
		TBDig.Text = CBDig.Text;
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

	public bool ExisteElementoUnico(string tipo, string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdefL WHERE codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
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
			if ((Operators.CompareString(TSSLFecha.Text, right, TextCompare: false) != 0) | Class4.CierrePara(TSSLEstacion.Text, Conversions.ToInteger(MyProject.Forms.Menu00_Base.LSesion.Text)))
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
