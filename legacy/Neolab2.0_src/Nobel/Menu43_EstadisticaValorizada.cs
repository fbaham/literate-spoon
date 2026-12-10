using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Menu43_EstadisticaValorizada : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("PanelDPA")]
	private Panel _PanelDPA;

	[AccessedThroughProperty("BPrepararDPA")]
	private System.Windows.Forms.Button _BPrepararDPA;

	[AccessedThroughProperty("CBFecha")]
	private ComboBox _CBFecha;

	[AccessedThroughProperty("Label18")]
	private System.Windows.Forms.Label _Label18;

	[AccessedThroughProperty("Label16")]
	private System.Windows.Forms.Label _Label16;

	[AccessedThroughProperty("DTPHastaDPA")]
	private DateTimePicker _DTPHastaDPA;

	[AccessedThroughProperty("DTPDesdeDPA")]
	private DateTimePicker _DTPDesdeDPA;

	[AccessedThroughProperty("Label17")]
	private System.Windows.Forms.Label _Label17;

	[AccessedThroughProperty("TBNumero")]
	private System.Windows.Forms.TextBox _TBNumero;

	[AccessedThroughProperty("LPorc")]
	private System.Windows.Forms.Label _LPorc;

	[AccessedThroughProperty("CBLista")]
	private ComboBox _CBLista;

	[AccessedThroughProperty("LLista")]
	private System.Windows.Forms.Label _LLista;

	[AccessedThroughProperty("CBValoriz")]
	private ComboBox _CBValoriz;

	[AccessedThroughProperty("Label11")]
	private System.Windows.Forms.Label _Label11;

	[AccessedThroughProperty("CBAtendidos")]
	private ComboBox _CBAtendidos;

	[AccessedThroughProperty("Label10")]
	private System.Windows.Forms.Label _Label10;

	[AccessedThroughProperty("ComboBox2")]
	private ComboBox _ComboBox2;

	[AccessedThroughProperty("PanelFdP")]
	private Panel _PanelFdP;

	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[AccessedThroughProperty("Label2")]
	private System.Windows.Forms.Label _Label2;

	[AccessedThroughProperty("ComboBox3")]
	private ComboBox _ComboBox3;

	[AccessedThroughProperty("Label3")]
	private System.Windows.Forms.Label _Label3;

	[AccessedThroughProperty("Label4")]
	private System.Windows.Forms.Label _Label4;

	[AccessedThroughProperty("DateTimePicker1")]
	private DateTimePicker _DateTimePicker1;

	[AccessedThroughProperty("DateTimePicker2")]
	private DateTimePicker _DateTimePicker2;

	[AccessedThroughProperty("Label5")]
	private System.Windows.Forms.Label _Label5;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("Label19")]
	private System.Windows.Forms.Label _Label19;

	[AccessedThroughProperty("Label8")]
	private System.Windows.Forms.Label _Label8;

	[AccessedThroughProperty("Label9")]
	private System.Windows.Forms.Label _Label9;

	[AccessedThroughProperty("ComboBox8")]
	private ComboBox _ComboBox8;

	[AccessedThroughProperty("ComboBox9")]
	private ComboBox _ComboBox9;

	[AccessedThroughProperty("ComboBox10")]
	private ComboBox _ComboBox10;

	[AccessedThroughProperty("ComboBox11")]
	private ComboBox _ComboBox11;

	[AccessedThroughProperty("ComboBox12")]
	private ComboBox _ComboBox12;

	[AccessedThroughProperty("ComboBox13")]
	private ComboBox _ComboBox13;

	[AccessedThroughProperty("ComboBox14")]
	private ComboBox _ComboBox14;

	[AccessedThroughProperty("Button3")]
	private System.Windows.Forms.Button _Button3;

	[AccessedThroughProperty("Button4")]
	private System.Windows.Forms.Button _Button4;

	[AccessedThroughProperty("Button5")]
	private System.Windows.Forms.Button _Button5;

	[AccessedThroughProperty("Button6")]
	private System.Windows.Forms.Button _Button6;

	[AccessedThroughProperty("BPrepararFdP")]
	private System.Windows.Forms.Button _BPrepararFdP;

	[AccessedThroughProperty("PanelEPO")]
	private Panel _PanelEPO;

	[AccessedThroughProperty("Button14")]
	private System.Windows.Forms.Button _Button14;

	[AccessedThroughProperty("Button16")]
	private System.Windows.Forms.Button _Button16;

	[AccessedThroughProperty("BPrepararEPO")]
	private System.Windows.Forms.Button _BPrepararEPO;

	[AccessedThroughProperty("Label20")]
	private System.Windows.Forms.Label _Label20;

	[AccessedThroughProperty("LP3")]
	private System.Windows.Forms.Label _LP3;

	[AccessedThroughProperty("LP2")]
	private System.Windows.Forms.Label _LP2;

	[AccessedThroughProperty("CBPContenido3")]
	private ComboBox _CBPContenido3;

	[AccessedThroughProperty("CBPContenido2")]
	private ComboBox _CBPContenido2;

	[AccessedThroughProperty("CBPContenido1")]
	private ComboBox _CBPContenido1;

	[AccessedThroughProperty("CBPElemento3")]
	private ComboBox _CBPElemento3;

	[AccessedThroughProperty("CBPElemento2")]
	private ComboBox _CBPElemento2;

	[AccessedThroughProperty("CBPElemento1")]
	private ComboBox _CBPElemento1;

	[AccessedThroughProperty("CBAlcanceEPO")]
	private ComboBox _CBAlcanceEPO;

	[AccessedThroughProperty("CBFechaEPO")]
	private ComboBox _CBFechaEPO;

	[AccessedThroughProperty("Label23")]
	private System.Windows.Forms.Label _Label23;

	[AccessedThroughProperty("Label24")]
	private System.Windows.Forms.Label _Label24;

	[AccessedThroughProperty("DTPHastaEPO")]
	private DateTimePicker _DTPHastaEPO;

	[AccessedThroughProperty("DTPDesdeEPO")]
	private DateTimePicker _DTPDesdeEPO;

	[AccessedThroughProperty("Label25")]
	private System.Windows.Forms.Label _Label25;

	[AccessedThroughProperty("CBValorizEPO")]
	private ComboBox _CBValorizEPO;

	[AccessedThroughProperty("Label26")]
	private System.Windows.Forms.Label _Label26;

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

	[AccessedThroughProperty("CBEContenido5")]
	private ComboBox _CBEContenido5;

	[AccessedThroughProperty("CBEContenido4")]
	private ComboBox _CBEContenido4;

	[AccessedThroughProperty("CBEContenido3")]
	private ComboBox _CBEContenido3;

	[AccessedThroughProperty("CBEContenido2")]
	private ComboBox _CBEContenido2;

	[AccessedThroughProperty("CBEContenido1")]
	private ComboBox _CBEContenido1;

	[AccessedThroughProperty("CBEElemento5")]
	private ComboBox _CBEElemento5;

	[AccessedThroughProperty("CBEElemento4")]
	private ComboBox _CBEElemento4;

	[AccessedThroughProperty("CBEElemento3")]
	private ComboBox _CBEElemento3;

	[AccessedThroughProperty("CBEElemento2")]
	private ComboBox _CBEElemento2;

	[AccessedThroughProperty("CBEElemento1")]
	private ComboBox _CBEElemento1;

	[AccessedThroughProperty("BPrepararD")]
	private System.Windows.Forms.Button _BPrepararD;

	[AccessedThroughProperty("DGVSeleccionDPA")]
	private DataGridView _DGVSeleccionDPA;

	[AccessedThroughProperty("TSMIEspecifica")]
	private ToolStripMenuItem _TSMIEspecifica;

	[AccessedThroughProperty("BGenerarDPA")]
	private System.Windows.Forms.Button _BGenerarDPA;

	[AccessedThroughProperty("Button2")]
	private System.Windows.Forms.Button _Button2;

	[AccessedThroughProperty("BGenerarEPO")]
	private System.Windows.Forms.Button _BGenerarEPO;

	[AccessedThroughProperty("CBAlcance")]
	private ComboBox _CBAlcance;

	[AccessedThroughProperty("TSMIConfiguracion")]
	private ToolStripMenuItem _TSMIConfiguracion;

	[AccessedThroughProperty("TSMIRegistro")]
	private ToolStripMenuItem _TSMIRegistro;

	[AccessedThroughProperty("Label13")]
	private System.Windows.Forms.Label _Label13;

	[AccessedThroughProperty("LFdP")]
	private System.Windows.Forms.Label _LFdP;

	[AccessedThroughProperty("LEpo")]
	private System.Windows.Forms.Label _LEpo;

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
	private System.Windows.Forms.Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("CHComp")]
	private System.Windows.Forms.CheckBox _CHComp;

	[AccessedThroughProperty("LE5")]
	private System.Windows.Forms.Label _LE5;

	[AccessedThroughProperty("LE4")]
	private System.Windows.Forms.Label _LE4;

	[AccessedThroughProperty("LE3")]
	private System.Windows.Forms.Label _LE3;

	[AccessedThroughProperty("LE2")]
	private System.Windows.Forms.Label _LE2;

	[AccessedThroughProperty("BMesSE")]
	private System.Windows.Forms.Button _BMesSE;

	[AccessedThroughProperty("BMesAE")]
	private System.Windows.Forms.Button _BMesAE;

	[AccessedThroughProperty("BMesE")]
	private System.Windows.Forms.Button _BMesE;

	[AccessedThroughProperty("BModificarDPA")]
	private System.Windows.Forms.Button _BModificarDPA;

	[AccessedThroughProperty("BAceptarDPA")]
	private System.Windows.Forms.Button _BAceptarDPA;

	[AccessedThroughProperty("BCancelarDPA")]
	private System.Windows.Forms.Button _BCancelarDPA;

	[AccessedThroughProperty("CBFormatoR")]
	private ComboBox _CBFormatoR;

	[AccessedThroughProperty("Label6")]
	private System.Windows.Forms.Label _Label6;

	[AccessedThroughProperty("BConfigurar")]
	private System.Windows.Forms.Button _BConfigurar;

	[AccessedThroughProperty("DGVSeleccionEPO")]
	private DataGridView _DGVSeleccionEPO;

	[AccessedThroughProperty("CBFormatoEPO")]
	private ComboBox _CBFormatoEPO;

	[AccessedThroughProperty("Label7")]
	private System.Windows.Forms.Label _Label7;

	[AccessedThroughProperty("BMesSP")]
	private System.Windows.Forms.Button _BMesSP;

	[AccessedThroughProperty("BMesAP")]
	private System.Windows.Forms.Button _BMesAP;

	[AccessedThroughProperty("BMesP")]
	private System.Windows.Forms.Button _BMesP;

	[AccessedThroughProperty("Label12")]
	private System.Windows.Forms.Label _Label12;

	[AccessedThroughProperty("DGVPrefijados1")]
	private DataGridView _DGVPrefijados1;

	[AccessedThroughProperty("TBCriterio1")]
	private System.Windows.Forms.TextBox _TBCriterio1;

	[AccessedThroughProperty("Label14")]
	private System.Windows.Forms.Label _Label14;

	private string servidorlab;

	private string perfil;

	private string numeracion;

	private string ncorrel;

	private string desde;

	private string hasta;

	private string alcance;

	private int reg;

	private bool proceso;

	private bool admin;

	private bool preparado;

	private BindingSource BindingSourceSel;

	private string[] col;

	internal virtual Panel PanelDPA
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelDPA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelDPA = value;
		}
	}

	internal virtual System.Windows.Forms.Button BPrepararDPA
	{
		[DebuggerNonUserCode]
		get
		{
			return _BPrepararDPA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BPrepararDPA != null)
			{
				_BPrepararDPA.Click -= BPrepararDPA_Click;
			}
			_BPrepararDPA = value;
			if (_BPrepararDPA != null)
			{
				_BPrepararDPA.Click += BPrepararDPA_Click;
			}
		}
	}

	internal virtual ComboBox CBFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBFecha = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label18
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

	internal virtual System.Windows.Forms.Label Label16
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

	internal virtual DateTimePicker DTPHastaDPA
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPHastaDPA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPHastaDPA = value;
		}
	}

	internal virtual DateTimePicker DTPDesdeDPA
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPDesdeDPA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPDesdeDPA = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label17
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

	internal virtual System.Windows.Forms.TextBox TBNumero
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

	internal virtual System.Windows.Forms.Label LPorc
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPorc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPorc = value;
		}
	}

	internal virtual ComboBox CBLista
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBLista;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBLista = value;
		}
	}

	internal virtual System.Windows.Forms.Label LLista
	{
		[DebuggerNonUserCode]
		get
		{
			return _LLista;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LLista = value;
		}
	}

	internal virtual ComboBox CBValoriz
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBValoriz;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBValoriz != null)
			{
				_CBValoriz.SelectedValueChanged -= CBValoriz_SelectedValueChanged;
			}
			_CBValoriz = value;
			if (_CBValoriz != null)
			{
				_CBValoriz.SelectedValueChanged += CBValoriz_SelectedValueChanged;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label11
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

	internal virtual ComboBox CBAtendidos
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBAtendidos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBAtendidos != null)
			{
				_CBAtendidos.SelectedValueChanged -= CBAtendidos_SelectedValueChanged;
			}
			_CBAtendidos = value;
			if (_CBAtendidos != null)
			{
				_CBAtendidos.SelectedValueChanged += CBAtendidos_SelectedValueChanged;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label10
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

	internal virtual ComboBox ComboBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox2 = value;
		}
	}

	internal virtual Panel PanelFdP
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelFdP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelFdP = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label1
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

	internal virtual System.Windows.Forms.Label Label2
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

	internal virtual ComboBox ComboBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox3 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label3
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

	internal virtual System.Windows.Forms.Label Label4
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

	internal virtual DateTimePicker DateTimePicker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker1 = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker2 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label5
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

	internal virtual ComboBox ComboBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox1 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label19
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

	internal virtual System.Windows.Forms.Label Label8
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

	internal virtual System.Windows.Forms.Label Label9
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

	internal virtual ComboBox ComboBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox8 = value;
		}
	}

	internal virtual ComboBox ComboBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox9 = value;
		}
	}

	internal virtual ComboBox ComboBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox10 = value;
		}
	}

	internal virtual ComboBox ComboBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox11 = value;
		}
	}

	internal virtual ComboBox ComboBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox12 = value;
		}
	}

	internal virtual ComboBox ComboBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox13 = value;
		}
	}

	internal virtual ComboBox ComboBox14
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox14 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button3 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button4 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button5 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button6 = value;
		}
	}

	internal virtual System.Windows.Forms.Button BPrepararFdP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BPrepararFdP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BPrepararFdP = value;
		}
	}

	internal virtual Panel PanelEPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelEPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PanelEPO = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button14 = value;
		}
	}

	internal virtual System.Windows.Forms.Button Button16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button16 = value;
		}
	}

	internal virtual System.Windows.Forms.Button BPrepararEPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _BPrepararEPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BPrepararEPO != null)
			{
				_BPrepararEPO.Click -= BPrepararEPO_Click;
			}
			_BPrepararEPO = value;
			if (_BPrepararEPO != null)
			{
				_BPrepararEPO.Click += BPrepararEPO_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label20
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

	internal virtual System.Windows.Forms.Label LP3
	{
		[DebuggerNonUserCode]
		get
		{
			return _LP3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LP3 = value;
		}
	}

	internal virtual System.Windows.Forms.Label LP2
	{
		[DebuggerNonUserCode]
		get
		{
			return _LP2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LP2 = value;
		}
	}

	internal virtual ComboBox CBPContenido3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPContenido3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPContenido3 = value;
		}
	}

	internal virtual ComboBox CBPContenido2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPContenido2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPContenido2 = value;
		}
	}

	internal virtual ComboBox CBPContenido1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPContenido1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPContenido1 = value;
		}
	}

	internal virtual ComboBox CBPElemento3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPElemento3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBPElemento3 != null)
			{
				_CBPElemento3.SelectedValueChanged -= CBEElemento1_SelectedValueChanged;
			}
			_CBPElemento3 = value;
			if (_CBPElemento3 != null)
			{
				_CBPElemento3.SelectedValueChanged += CBEElemento1_SelectedValueChanged;
			}
		}
	}

	internal virtual ComboBox CBPElemento2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPElemento2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBPElemento2 != null)
			{
				_CBPElemento2.SelectedValueChanged -= CBEElemento1_SelectedValueChanged;
			}
			_CBPElemento2 = value;
			if (_CBPElemento2 != null)
			{
				_CBPElemento2.SelectedValueChanged += CBEElemento1_SelectedValueChanged;
			}
		}
	}

	internal virtual ComboBox CBPElemento1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPElemento1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBPElemento1 != null)
			{
				_CBPElemento1.SelectedValueChanged -= CBEElemento1_SelectedValueChanged;
			}
			_CBPElemento1 = value;
			if (_CBPElemento1 != null)
			{
				_CBPElemento1.SelectedValueChanged += CBEElemento1_SelectedValueChanged;
			}
		}
	}

	internal virtual ComboBox CBAlcanceEPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBAlcanceEPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBAlcanceEPO != null)
			{
				_CBAlcanceEPO.SelectedValueChanged -= CBAlcanceEPO_SelectedValueChanged;
			}
			_CBAlcanceEPO = value;
			if (_CBAlcanceEPO != null)
			{
				_CBAlcanceEPO.SelectedValueChanged += CBAlcanceEPO_SelectedValueChanged;
			}
		}
	}

	internal virtual ComboBox CBFechaEPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFechaEPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBFechaEPO = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label23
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

	internal virtual System.Windows.Forms.Label Label24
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

	internal virtual DateTimePicker DTPHastaEPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPHastaEPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPHastaEPO = value;
		}
	}

	internal virtual DateTimePicker DTPDesdeEPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPDesdeEPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPDesdeEPO = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label25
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

	internal virtual ComboBox CBValorizEPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBValorizEPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBValorizEPO = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label26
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

	internal virtual ComboBox CBEContenido5
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEContenido5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBEContenido5 = value;
		}
	}

	internal virtual ComboBox CBEContenido4
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEContenido4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBEContenido4 = value;
		}
	}

	internal virtual ComboBox CBEContenido3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEContenido3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBEContenido3 = value;
		}
	}

	internal virtual ComboBox CBEContenido2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEContenido2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBEContenido2 = value;
		}
	}

	internal virtual ComboBox CBEContenido1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEContenido1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBEContenido1 = value;
		}
	}

	internal virtual ComboBox CBEElemento5
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEElemento5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBEElemento5 != null)
			{
				_CBEElemento5.SelectedValueChanged -= CBEElemento1_SelectedValueChanged;
			}
			_CBEElemento5 = value;
			if (_CBEElemento5 != null)
			{
				_CBEElemento5.SelectedValueChanged += CBEElemento1_SelectedValueChanged;
			}
		}
	}

	internal virtual ComboBox CBEElemento4
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEElemento4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBEElemento4 != null)
			{
				_CBEElemento4.SelectedValueChanged -= CBEElemento1_SelectedValueChanged;
			}
			_CBEElemento4 = value;
			if (_CBEElemento4 != null)
			{
				_CBEElemento4.SelectedValueChanged += CBEElemento1_SelectedValueChanged;
			}
		}
	}

	internal virtual ComboBox CBEElemento3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEElemento3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBEElemento3 != null)
			{
				_CBEElemento3.SelectedValueChanged -= CBEElemento1_SelectedValueChanged;
			}
			_CBEElemento3 = value;
			if (_CBEElemento3 != null)
			{
				_CBEElemento3.SelectedValueChanged += CBEElemento1_SelectedValueChanged;
			}
		}
	}

	internal virtual ComboBox CBEElemento2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEElemento2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBEElemento2 != null)
			{
				_CBEElemento2.SelectedValueChanged -= CBEElemento1_SelectedValueChanged;
			}
			_CBEElemento2 = value;
			if (_CBEElemento2 != null)
			{
				_CBEElemento2.SelectedValueChanged += CBEElemento1_SelectedValueChanged;
			}
		}
	}

	internal virtual ComboBox CBEElemento1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEElemento1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBEElemento1 != null)
			{
				_CBEElemento1.SelectedValueChanged -= CBEElemento1_SelectedValueChanged;
			}
			_CBEElemento1 = value;
			if (_CBEElemento1 != null)
			{
				_CBEElemento1.SelectedValueChanged += CBEElemento1_SelectedValueChanged;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BPrepararD
	{
		[DebuggerNonUserCode]
		get
		{
			return _BPrepararD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BPrepararD != null)
			{
				_BPrepararD.Click -= BPrepararD_Click;
			}
			_BPrepararD = value;
			if (_BPrepararD != null)
			{
				_BPrepararD.Click += BPrepararD_Click;
			}
		}
	}

	internal virtual DataGridView DGVSeleccionDPA
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVSeleccionDPA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVSeleccionDPA != null)
			{
				_DGVSeleccionDPA.CellBeginEdit -= DGVSeleccionDPA_CellBeginEdit;
			}
			_DGVSeleccionDPA = value;
			if (_DGVSeleccionDPA != null)
			{
				_DGVSeleccionDPA.CellBeginEdit += DGVSeleccionDPA_CellBeginEdit;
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

	internal virtual System.Windows.Forms.Button BGenerarDPA
	{
		[DebuggerNonUserCode]
		get
		{
			return _BGenerarDPA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BGenerarDPA != null)
			{
				_BGenerarDPA.Click -= BGenerarDPA_Click;
			}
			_BGenerarDPA = value;
			if (_BGenerarDPA != null)
			{
				_BGenerarDPA.Click += BGenerarDPA_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button Button2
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
			_Button2 = value;
		}
	}

	internal virtual System.Windows.Forms.Button BGenerarEPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _BGenerarEPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BGenerarEPO != null)
			{
				_BGenerarEPO.Click -= BGenerarEPO_Click;
			}
			_BGenerarEPO = value;
			if (_BGenerarEPO != null)
			{
				_BGenerarEPO.Click += BGenerarEPO_Click;
			}
		}
	}

	internal virtual ComboBox CBAlcance
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBAlcance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBAlcance != null)
			{
				_CBAlcance.SelectedIndexChanged -= CBAlcance_SelectedIndexChanged;
			}
			_CBAlcance = value;
			if (_CBAlcance != null)
			{
				_CBAlcance.SelectedIndexChanged += CBAlcance_SelectedIndexChanged;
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

	internal virtual System.Windows.Forms.Label Label13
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

	internal virtual System.Windows.Forms.Label LFdP
	{
		[DebuggerNonUserCode]
		get
		{
			return _LFdP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LFdP = value;
		}
	}

	internal virtual System.Windows.Forms.Label LEpo
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEpo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEpo = value;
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

	internal virtual System.Windows.Forms.Button BMenuP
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

	internal virtual System.Windows.Forms.CheckBox CHComp
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHComp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHComp = value;
		}
	}

	internal virtual System.Windows.Forms.Label LE5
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

	internal virtual System.Windows.Forms.Label LE4
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE4 = value;
		}
	}

	internal virtual System.Windows.Forms.Label LE3
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE3 = value;
		}
	}

	internal virtual System.Windows.Forms.Label LE2
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE2 = value;
		}
	}

	internal virtual System.Windows.Forms.Button BMesSE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMesSE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMesSE != null)
			{
				_BMesSE.Click -= BMesSE_Click;
			}
			_BMesSE = value;
			if (_BMesSE != null)
			{
				_BMesSE.Click += BMesSE_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BMesAE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMesAE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMesAE != null)
			{
				_BMesAE.Click -= BMesAE_Click;
			}
			_BMesAE = value;
			if (_BMesAE != null)
			{
				_BMesAE.Click += BMesAE_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BMesE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMesE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMesE != null)
			{
				_BMesE.Click -= BMesE_Click;
			}
			_BMesE = value;
			if (_BMesE != null)
			{
				_BMesE.Click += BMesE_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BModificarDPA
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarDPA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarDPA != null)
			{
				_BModificarDPA.Click -= BModificarDPA_Click;
			}
			_BModificarDPA = value;
			if (_BModificarDPA != null)
			{
				_BModificarDPA.Click += BModificarDPA_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BAceptarDPA
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarDPA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarDPA != null)
			{
				_BAceptarDPA.Click -= BAceptarDPA_Click;
			}
			_BAceptarDPA = value;
			if (_BAceptarDPA != null)
			{
				_BAceptarDPA.Click += BAceptarDPA_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BCancelarDPA
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarDPA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarDPA != null)
			{
				_BCancelarDPA.Click -= BCancelarDPA_Click;
			}
			_BCancelarDPA = value;
			if (_BCancelarDPA != null)
			{
				_BCancelarDPA.Click += BCancelarDPA_Click;
			}
		}
	}

	internal virtual ComboBox CBFormatoR
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFormatoR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBFormatoR = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label6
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

	internal virtual System.Windows.Forms.Button BConfigurar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BConfigurar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BConfigurar != null)
			{
				_BConfigurar.Click -= BConfigurar_Click;
			}
			_BConfigurar = value;
			if (_BConfigurar != null)
			{
				_BConfigurar.Click += BConfigurar_Click;
			}
		}
	}

	internal virtual DataGridView DGVSeleccionEPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVSeleccionEPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVSeleccionEPO = value;
		}
	}

	internal virtual ComboBox CBFormatoEPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFormatoEPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBFormatoEPO = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label7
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

	internal virtual System.Windows.Forms.Button BMesSP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMesSP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMesSP != null)
			{
				_BMesSP.Click -= BMesSP_Click;
			}
			_BMesSP = value;
			if (_BMesSP != null)
			{
				_BMesSP.Click += BMesSP_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BMesAP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMesAP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMesAP != null)
			{
				_BMesAP.Click -= BMesAP_Click;
			}
			_BMesAP = value;
			if (_BMesAP != null)
			{
				_BMesAP.Click += BMesAP_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BMesP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMesP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMesP != null)
			{
				_BMesP.Click -= BMesP_Click;
			}
			_BMesP = value;
			if (_BMesP != null)
			{
				_BMesP.Click += BMesP_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label12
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

	internal virtual DataGridView DGVPrefijados1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVPrefijados1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVPrefijados1 != null)
			{
				_DGVPrefijados1.CellContentClick -= DGVPrefijados1_CellContentClick;
			}
			_DGVPrefijados1 = value;
			if (_DGVPrefijados1 != null)
			{
				_DGVPrefijados1.CellContentClick += DGVPrefijados1_CellContentClick;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCriterio1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCriterio1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCriterio1 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label14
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

	public Menu43_EstadisticaValorizada()
	{
		Load += EstadisticaVal_Load;
		Activated += EstadisticaVal_Activated;
		FormClosing += Me_FormClosing;
		__ENCList.Add(new WeakReference(this));
		BindingSourceSel = new BindingSource();
		col = new string[37]
		{
			"", "A", "B", "C", "D", "E", "F", "G", "H", "I",
			"J", "K", "L", "M", "N", "O", "P", "Q", "R", "S",
			"T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC",
			"AD", "AE", "AF", "AG", "AH", "AI", "AJ"
		};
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu43_EstadisticaValorizada));
		this.PanelDPA = new System.Windows.Forms.Panel();
		this.TBCriterio1 = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this._DGVPrefijados1 = new System.Windows.Forms.DataGridView();
		this._DGVPrefijados1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVPrefijados1_CellContentClick);
		this._BConfigurar = new System.Windows.Forms.Button();
		this._BConfigurar.Click += new System.EventHandler(this.BConfigurar_Click);
		this.CBFormatoR = new System.Windows.Forms.ComboBox();
		this.Label6 = new System.Windows.Forms.Label();
		this._BAceptarDPA = new System.Windows.Forms.Button();
		this._BAceptarDPA.Click += new System.EventHandler(this.BAceptarDPA_Click);
		this._BCancelarDPA = new System.Windows.Forms.Button();
		this._BCancelarDPA.Click += new System.EventHandler(this.BCancelarDPA_Click);
		this._BModificarDPA = new System.Windows.Forms.Button();
		this._BModificarDPA.Click += new System.EventHandler(this.BModificarDPA_Click);
		this._BMesSE = new System.Windows.Forms.Button();
		this._BMesSE.Click += new System.EventHandler(this.BMesSE_Click);
		this._BMesAE = new System.Windows.Forms.Button();
		this._BMesAE.Click += new System.EventHandler(this.BMesAE_Click);
		this._BMesE = new System.Windows.Forms.Button();
		this._BMesE.Click += new System.EventHandler(this.BMesE_Click);
		this.LE5 = new System.Windows.Forms.Label();
		this.LE4 = new System.Windows.Forms.Label();
		this.LE3 = new System.Windows.Forms.Label();
		this.LE2 = new System.Windows.Forms.Label();
		this.CHComp = new System.Windows.Forms.CheckBox();
		this._CBAlcance = new System.Windows.Forms.ComboBox();
		this._CBAlcance.SelectedIndexChanged += new System.EventHandler(this.CBAlcance_SelectedIndexChanged);
		this._BGenerarDPA = new System.Windows.Forms.Button();
		this._BGenerarDPA.Click += new System.EventHandler(this.BGenerarDPA_Click);
		this._DGVSeleccionDPA = new System.Windows.Forms.DataGridView();
		this._DGVSeleccionDPA.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVSeleccionDPA_CellBeginEdit);
		this._BPrepararD = new System.Windows.Forms.Button();
		this._BPrepararD.Click += new System.EventHandler(this.BPrepararD_Click);
		this.CBEContenido5 = new System.Windows.Forms.ComboBox();
		this.CBEContenido4 = new System.Windows.Forms.ComboBox();
		this.CBEContenido3 = new System.Windows.Forms.ComboBox();
		this.CBEContenido2 = new System.Windows.Forms.ComboBox();
		this.CBEContenido1 = new System.Windows.Forms.ComboBox();
		this._CBEElemento5 = new System.Windows.Forms.ComboBox();
		this._CBEElemento5.SelectedValueChanged += new System.EventHandler(this.CBEElemento1_SelectedValueChanged);
		this._CBEElemento4 = new System.Windows.Forms.ComboBox();
		this._CBEElemento4.SelectedValueChanged += new System.EventHandler(this.CBEElemento1_SelectedValueChanged);
		this._CBEElemento3 = new System.Windows.Forms.ComboBox();
		this._CBEElemento3.SelectedValueChanged += new System.EventHandler(this.CBEElemento1_SelectedValueChanged);
		this._CBEElemento2 = new System.Windows.Forms.ComboBox();
		this._CBEElemento2.SelectedValueChanged += new System.EventHandler(this.CBEElemento1_SelectedValueChanged);
		this._CBEElemento1 = new System.Windows.Forms.ComboBox();
		this._CBEElemento1.SelectedValueChanged += new System.EventHandler(this.CBEElemento1_SelectedValueChanged);
		this._BPrepararDPA = new System.Windows.Forms.Button();
		this._BPrepararDPA.Click += new System.EventHandler(this.BPrepararDPA_Click);
		this.CBFecha = new System.Windows.Forms.ComboBox();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.DTPHastaDPA = new System.Windows.Forms.DateTimePicker();
		this.DTPDesdeDPA = new System.Windows.Forms.DateTimePicker();
		this.Label17 = new System.Windows.Forms.Label();
		this.TBNumero = new System.Windows.Forms.TextBox();
		this.LPorc = new System.Windows.Forms.Label();
		this.CBLista = new System.Windows.Forms.ComboBox();
		this.LLista = new System.Windows.Forms.Label();
		this._CBValoriz = new System.Windows.Forms.ComboBox();
		this._CBValoriz.SelectedValueChanged += new System.EventHandler(this.CBValoriz_SelectedValueChanged);
		this.Label11 = new System.Windows.Forms.Label();
		this._CBAtendidos = new System.Windows.Forms.ComboBox();
		this._CBAtendidos.SelectedValueChanged += new System.EventHandler(this.CBAtendidos_SelectedValueChanged);
		this.Label10 = new System.Windows.Forms.Label();
		this.ComboBox2 = new System.Windows.Forms.ComboBox();
		this.PanelFdP = new System.Windows.Forms.Panel();
		this.Button2 = new System.Windows.Forms.Button();
		this.Button3 = new System.Windows.Forms.Button();
		this.Button4 = new System.Windows.Forms.Button();
		this.Button5 = new System.Windows.Forms.Button();
		this.Button6 = new System.Windows.Forms.Button();
		this.BPrepararFdP = new System.Windows.Forms.Button();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.ComboBox8 = new System.Windows.Forms.ComboBox();
		this.ComboBox9 = new System.Windows.Forms.ComboBox();
		this.ComboBox10 = new System.Windows.Forms.ComboBox();
		this.ComboBox11 = new System.Windows.Forms.ComboBox();
		this.ComboBox12 = new System.Windows.Forms.ComboBox();
		this.ComboBox13 = new System.Windows.Forms.ComboBox();
		this.ComboBox14 = new System.Windows.Forms.ComboBox();
		this.ComboBox3 = new System.Windows.Forms.ComboBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.DateTimePicker1 = new System.Windows.Forms.DateTimePicker();
		this.DateTimePicker2 = new System.Windows.Forms.DateTimePicker();
		this.Label5 = new System.Windows.Forms.Label();
		this.ComboBox1 = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.PanelEPO = new System.Windows.Forms.Panel();
		this._BMesSP = new System.Windows.Forms.Button();
		this._BMesSP.Click += new System.EventHandler(this.BMesSP_Click);
		this._BMesAP = new System.Windows.Forms.Button();
		this._BMesAP.Click += new System.EventHandler(this.BMesAP_Click);
		this._BMesP = new System.Windows.Forms.Button();
		this._BMesP.Click += new System.EventHandler(this.BMesP_Click);
		this.CBFormatoEPO = new System.Windows.Forms.ComboBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.DGVSeleccionEPO = new System.Windows.Forms.DataGridView();
		this._BGenerarEPO = new System.Windows.Forms.Button();
		this._BGenerarEPO.Click += new System.EventHandler(this.BGenerarEPO_Click);
		this.Button14 = new System.Windows.Forms.Button();
		this.Button16 = new System.Windows.Forms.Button();
		this._BPrepararEPO = new System.Windows.Forms.Button();
		this._BPrepararEPO.Click += new System.EventHandler(this.BPrepararEPO_Click);
		this.Label20 = new System.Windows.Forms.Label();
		this.LP3 = new System.Windows.Forms.Label();
		this.LP2 = new System.Windows.Forms.Label();
		this.CBPContenido3 = new System.Windows.Forms.ComboBox();
		this.CBPContenido2 = new System.Windows.Forms.ComboBox();
		this.CBPContenido1 = new System.Windows.Forms.ComboBox();
		this._CBPElemento3 = new System.Windows.Forms.ComboBox();
		this._CBPElemento3.SelectedValueChanged += new System.EventHandler(this.CBEElemento1_SelectedValueChanged);
		this._CBPElemento2 = new System.Windows.Forms.ComboBox();
		this._CBPElemento2.SelectedValueChanged += new System.EventHandler(this.CBEElemento1_SelectedValueChanged);
		this._CBPElemento1 = new System.Windows.Forms.ComboBox();
		this._CBPElemento1.SelectedValueChanged += new System.EventHandler(this.CBEElemento1_SelectedValueChanged);
		this._CBAlcanceEPO = new System.Windows.Forms.ComboBox();
		this._CBAlcanceEPO.SelectedValueChanged += new System.EventHandler(this.CBAlcanceEPO_SelectedValueChanged);
		this.CBFechaEPO = new System.Windows.Forms.ComboBox();
		this.Label23 = new System.Windows.Forms.Label();
		this.Label24 = new System.Windows.Forms.Label();
		this.DTPHastaEPO = new System.Windows.Forms.DateTimePicker();
		this.DTPDesdeEPO = new System.Windows.Forms.DateTimePicker();
		this.Label25 = new System.Windows.Forms.Label();
		this.CBValorizEPO = new System.Windows.Forms.ComboBox();
		this.Label26 = new System.Windows.Forms.Label();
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
		this.Label13 = new System.Windows.Forms.Label();
		this.LFdP = new System.Windows.Forms.Label();
		this.LEpo = new System.Windows.Forms.Label();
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
		this.PanelDPA.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVPrefijados1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._DGVSeleccionDPA).BeginInit();
		this.PanelFdP.SuspendLayout();
		this.PanelEPO.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVSeleccionEPO).BeginInit();
		this.MSPrincipal.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.SuspendLayout();
		this.PanelDPA.BackColor = System.Drawing.Color.Transparent;
		this.PanelDPA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PanelDPA.Controls.Add(this.TBCriterio1);
		this.PanelDPA.Controls.Add(this.Label14);
		this.PanelDPA.Controls.Add(this.Label12);
		this.PanelDPA.Controls.Add(this._DGVPrefijados1);
		this.PanelDPA.Controls.Add(this._BConfigurar);
		this.PanelDPA.Controls.Add(this.CBFormatoR);
		this.PanelDPA.Controls.Add(this.Label6);
		this.PanelDPA.Controls.Add(this._BAceptarDPA);
		this.PanelDPA.Controls.Add(this._BCancelarDPA);
		this.PanelDPA.Controls.Add(this._BModificarDPA);
		this.PanelDPA.Controls.Add(this._BMesSE);
		this.PanelDPA.Controls.Add(this._BMesAE);
		this.PanelDPA.Controls.Add(this._BMesE);
		this.PanelDPA.Controls.Add(this.LE5);
		this.PanelDPA.Controls.Add(this.LE4);
		this.PanelDPA.Controls.Add(this.LE3);
		this.PanelDPA.Controls.Add(this.LE2);
		this.PanelDPA.Controls.Add(this.CHComp);
		this.PanelDPA.Controls.Add(this._CBAlcance);
		this.PanelDPA.Controls.Add(this._BGenerarDPA);
		this.PanelDPA.Controls.Add(this._DGVSeleccionDPA);
		this.PanelDPA.Controls.Add(this._BPrepararD);
		this.PanelDPA.Controls.Add(this.CBEContenido5);
		this.PanelDPA.Controls.Add(this.CBEContenido4);
		this.PanelDPA.Controls.Add(this.CBEContenido3);
		this.PanelDPA.Controls.Add(this.CBEContenido2);
		this.PanelDPA.Controls.Add(this.CBEContenido1);
		this.PanelDPA.Controls.Add(this._CBEElemento5);
		this.PanelDPA.Controls.Add(this._CBEElemento4);
		this.PanelDPA.Controls.Add(this._CBEElemento3);
		this.PanelDPA.Controls.Add(this._CBEElemento2);
		this.PanelDPA.Controls.Add(this._CBEElemento1);
		this.PanelDPA.Controls.Add(this._BPrepararDPA);
		this.PanelDPA.Controls.Add(this.CBFecha);
		this.PanelDPA.Controls.Add(this.Label18);
		this.PanelDPA.Controls.Add(this.Label16);
		this.PanelDPA.Controls.Add(this.DTPHastaDPA);
		this.PanelDPA.Controls.Add(this.DTPDesdeDPA);
		this.PanelDPA.Controls.Add(this.Label17);
		this.PanelDPA.Controls.Add(this.TBNumero);
		this.PanelDPA.Controls.Add(this.LPorc);
		this.PanelDPA.Controls.Add(this.CBLista);
		this.PanelDPA.Controls.Add(this.LLista);
		this.PanelDPA.Controls.Add(this._CBValoriz);
		this.PanelDPA.Controls.Add(this.Label11);
		this.PanelDPA.Controls.Add(this._CBAtendidos);
		this.PanelDPA.Controls.Add(this.Label10);
		System.Windows.Forms.Panel panelDPA = this.PanelDPA;
		System.Drawing.Point location = new System.Drawing.Point(18, 43);
		panelDPA.Location = location;
		this.PanelDPA.Name = "PanelDPA";
		System.Windows.Forms.Panel panelDPA2 = this.PanelDPA;
		System.Drawing.Size size = new System.Drawing.Size(968, 226);
		panelDPA2.Size = size;
		this.PanelDPA.TabIndex = 48;
		System.Windows.Forms.TextBox tBCriterio = this.TBCriterio1;
		location = new System.Drawing.Point(421, 130);
		tBCriterio.Location = location;
		this.TBCriterio1.MaxLength = 50;
		this.TBCriterio1.Name = "TBCriterio1";
		System.Windows.Forms.TextBox tBCriterio2 = this.TBCriterio1;
		size = new System.Drawing.Size(200, 21);
		tBCriterio2.Size = size;
		this.TBCriterio1.TabIndex = 289;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label = this.Label14;
		location = new System.Drawing.Point(369, 133);
		label.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label2 = this.Label14;
		size = new System.Drawing.Size(50, 13);
		label2.Size = size;
		this.Label14.TabIndex = 288;
		this.Label14.Text = "Criterio";
		this.Label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label3 = this.Label12;
		location = new System.Drawing.Point(644, 64);
		label3.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label4 = this.Label12;
		size = new System.Drawing.Size(306, 15);
		label4.Size = size;
		this.Label12.TabIndex = 287;
		this.Label12.Text = "Criterios definidos";
		this.Label12.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._DGVPrefijados1.AllowUserToAddRows = false;
		this._DGVPrefijados1.AllowUserToDeleteRows = false;
		this._DGVPrefijados1.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVPrefijados1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._DGVPrefijados1.ColumnHeadersVisible = false;
		System.Windows.Forms.DataGridView dGVPrefijados = this._DGVPrefijados1;
		location = new System.Drawing.Point(644, 78);
		dGVPrefijados.Location = location;
		this._DGVPrefijados1.Name = "DGVPrefijados1";
		this._DGVPrefijados1.ReadOnly = true;
		this._DGVPrefijados1.RowHeadersVisible = false;
		this._DGVPrefijados1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVPrefijados1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVPrefijados2 = this._DGVPrefijados1;
		size = new System.Drawing.Size(306, 133);
		dGVPrefijados2.Size = size;
		this._DGVPrefijados1.TabIndex = 286;
		this._BConfigurar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bConfigurar = this._BConfigurar;
		location = new System.Drawing.Point(547, 161);
		bConfigurar.Location = location;
		this._BConfigurar.Name = "BConfigurar";
		System.Windows.Forms.Button bConfigurar2 = this._BConfigurar;
		size = new System.Drawing.Size(76, 24);
		bConfigurar2.Size = size;
		this._BConfigurar.TabIndex = 285;
		this._BConfigurar.Text = "Configurar";
		this._BConfigurar.UseVisualStyleBackColor = true;
		this.CBFormatoR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBFormatoR.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBFormatoR.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBFormatoR = this.CBFormatoR;
		location = new System.Drawing.Point(570, 83);
		cBFormatoR.Location = location;
		this.CBFormatoR.Name = "CBFormatoR";
		System.Windows.Forms.ComboBox cBFormatoR2 = this.CBFormatoR;
		size = new System.Drawing.Size(51, 21);
		cBFormatoR2.Size = size;
		this.CBFormatoR.TabIndex = 284;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label6;
		location = new System.Drawing.Point(418, 87);
		label5.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label6 = this.Label6;
		size = new System.Drawing.Size(149, 13);
		label6.Size = size;
		this.Label6.TabIndex = 283;
		this.Label6.Text = "Formato de Presentación";
		this._BAceptarDPA.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bAceptarDPA = this._BAceptarDPA;
		location = new System.Drawing.Point(350, 161);
		bAceptarDPA.Location = location;
		this._BAceptarDPA.Name = "BAceptarDPA";
		System.Windows.Forms.Button bAceptarDPA2 = this._BAceptarDPA;
		size = new System.Drawing.Size(76, 24);
		bAceptarDPA2.Size = size;
		this._BAceptarDPA.TabIndex = 282;
		this._BAceptarDPA.Text = "Aceptar";
		this._BAceptarDPA.UseVisualStyleBackColor = true;
		this._BAceptarDPA.Visible = false;
		this._BCancelarDPA.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bCancelarDPA = this._BCancelarDPA;
		location = new System.Drawing.Point(437, 161);
		bCancelarDPA.Location = location;
		this._BCancelarDPA.Name = "BCancelarDPA";
		System.Windows.Forms.Button bCancelarDPA2 = this._BCancelarDPA;
		size = new System.Drawing.Size(76, 24);
		bCancelarDPA2.Size = size;
		this._BCancelarDPA.TabIndex = 281;
		this._BCancelarDPA.Text = "Cancelar";
		this._BCancelarDPA.UseVisualStyleBackColor = true;
		this._BCancelarDPA.Visible = false;
		this._BModificarDPA.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bModificarDPA = this._BModificarDPA;
		location = new System.Drawing.Point(350, 161);
		bModificarDPA.Location = location;
		this._BModificarDPA.Name = "BModificarDPA";
		System.Windows.Forms.Button bModificarDPA2 = this._BModificarDPA;
		size = new System.Drawing.Size(76, 24);
		bModificarDPA2.Size = size;
		this._BModificarDPA.TabIndex = 280;
		this._BModificarDPA.Text = "Modificar";
		this._BModificarDPA.UseVisualStyleBackColor = true;
		this._BModificarDPA.Visible = false;
		this._BMesSE.BackColor = System.Drawing.Color.LightYellow;
		this._BMesSE.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMesSE = this._BMesSE;
		location = new System.Drawing.Point(837, 34);
		bMesSE.Location = location;
		this._BMesSE.Name = "BMesSE";
		System.Windows.Forms.Button bMesSE2 = this._BMesSE;
		size = new System.Drawing.Size(25, 23);
		bMesSE2.Size = size;
		this._BMesSE.TabIndex = 204;
		this._BMesSE.Text = ">";
		this._BMesSE.UseVisualStyleBackColor = false;
		this._BMesAE.BackColor = System.Drawing.Color.LightYellow;
		this._BMesAE.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMesAE = this._BMesAE;
		location = new System.Drawing.Point(751, 34);
		bMesAE.Location = location;
		this._BMesAE.Name = "BMesAE";
		System.Windows.Forms.Button bMesAE2 = this._BMesAE;
		size = new System.Drawing.Size(25, 23);
		bMesAE2.Size = size;
		this._BMesAE.TabIndex = 203;
		this._BMesAE.Text = "<";
		this._BMesAE.UseVisualStyleBackColor = false;
		this._BMesE.BackColor = System.Drawing.Color.LightYellow;
		this._BMesE.Font = new System.Drawing.Font("Arial Narrow", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMesE = this._BMesE;
		location = new System.Drawing.Point(777, 34);
		bMesE.Location = location;
		this._BMesE.Name = "BMesE";
		System.Windows.Forms.Button bMesE2 = this._BMesE;
		size = new System.Drawing.Size(59, 23);
		bMesE2.Size = size;
		this._BMesE.TabIndex = 202;
		this._BMesE.Text = "este mes";
		this._BMesE.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BMesE.UseVisualStyleBackColor = false;
		System.Windows.Forms.Label lE = this.LE5;
		location = new System.Drawing.Point(2, 132);
		lE.Location = location;
		this.LE5.Name = "LE5";
		System.Windows.Forms.Label lE2 = this.LE5;
		size = new System.Drawing.Size(41, 18);
		lE2.Size = size;
		this.LE5.TabIndex = 201;
		this.LE5.Text = "y";
		this.LE5.TextAlign = System.Drawing.ContentAlignment.TopRight;
		System.Windows.Forms.Label lE3 = this.LE4;
		location = new System.Drawing.Point(2, 108);
		lE3.Location = location;
		this.LE4.Name = "LE4";
		System.Windows.Forms.Label lE4 = this.LE4;
		size = new System.Drawing.Size(41, 18);
		lE4.Size = size;
		this.LE4.TabIndex = 200;
		this.LE4.Text = "y";
		this.LE4.TextAlign = System.Drawing.ContentAlignment.TopRight;
		System.Windows.Forms.Label lE5 = this.LE3;
		location = new System.Drawing.Point(2, 84);
		lE5.Location = location;
		this.LE3.Name = "LE3";
		System.Windows.Forms.Label lE6 = this.LE3;
		size = new System.Drawing.Size(41, 18);
		lE6.Size = size;
		this.LE3.TabIndex = 199;
		this.LE3.Text = "y";
		this.LE3.TextAlign = System.Drawing.ContentAlignment.TopRight;
		System.Windows.Forms.Label lE7 = this.LE2;
		location = new System.Drawing.Point(3, 60);
		lE7.Location = location;
		this.LE2.Name = "LE2";
		System.Windows.Forms.Label lE8 = this.LE2;
		size = new System.Drawing.Size(41, 18);
		lE8.Size = size;
		this.LE2.TabIndex = 198;
		this.LE2.Text = "y";
		this.LE2.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.CHComp.AutoSize = true;
		System.Windows.Forms.CheckBox cHComp = this.CHComp;
		location = new System.Drawing.Point(401, 109);
		cHComp.Location = location;
		this.CHComp.Name = "CHComp";
		System.Windows.Forms.CheckBox cHComp2 = this.CHComp;
		size = new System.Drawing.Size(232, 17);
		cHComp2.Size = size;
		this.CHComp.TabIndex = 197;
		this.CHComp.Text = "compatibilizar con Tablas Dinámicas";
		this.CHComp.UseVisualStyleBackColor = true;
		this._CBAlcance.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBAlcance.FormattingEnabled = true;
		this._CBAlcance.Items.AddRange(new object[2] { "Pacientes atendidos", "Exámenes efectuados" });
		System.Windows.Forms.ComboBox cBAlcance = this._CBAlcance;
		location = new System.Drawing.Point(82, 10);
		cBAlcance.Location = location;
		this._CBAlcance.Name = "CBAlcance";
		System.Windows.Forms.ComboBox cBAlcance2 = this._CBAlcance;
		size = new System.Drawing.Size(148, 21);
		cBAlcance2.Size = size;
		this._CBAlcance.TabIndex = 118;
		this._BGenerarDPA.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bGenerarDPA = this._BGenerarDPA;
		location = new System.Drawing.Point(437, 188);
		bGenerarDPA.Location = location;
		this._BGenerarDPA.Name = "BGenerarDPA";
		System.Windows.Forms.Button bGenerarDPA2 = this._BGenerarDPA;
		size = new System.Drawing.Size(76, 24);
		bGenerarDPA2.Size = size;
		this._BGenerarDPA.TabIndex = 113;
		this._BGenerarDPA.Text = "Generar";
		this._BGenerarDPA.UseVisualStyleBackColor = true;
		this._DGVSeleccionDPA.AllowUserToAddRows = false;
		this._DGVSeleccionDPA.AllowUserToDeleteRows = false;
		this._DGVSeleccionDPA.AllowUserToResizeRows = false;
		this._DGVSeleccionDPA.BackgroundColor = System.Drawing.Color.AliceBlue;
		this._DGVSeleccionDPA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVSeleccionDPA = this._DGVSeleccionDPA;
		location = new System.Drawing.Point(14, 225);
		dGVSeleccionDPA.Location = location;
		this._DGVSeleccionDPA.Name = "DGVSeleccionDPA";
		this._DGVSeleccionDPA.ReadOnly = true;
		this._DGVSeleccionDPA.RowHeadersWidth = 24;
		this._DGVSeleccionDPA.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVSeleccionDPA2 = this._DGVSeleccionDPA;
		size = new System.Drawing.Size(936, 377);
		dGVSeleccionDPA2.Size = size;
		this._DGVSeleccionDPA.TabIndex = 92;
		this._BPrepararD.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bPrepararD = this._BPrepararD;
		location = new System.Drawing.Point(547, 188);
		bPrepararD.Location = location;
		this._BPrepararD.Name = "BPrepararD";
		System.Windows.Forms.Button bPrepararD2 = this._BPrepararD;
		size = new System.Drawing.Size(76, 24);
		bPrepararD2.Size = size;
		this._BPrepararD.TabIndex = 112;
		this._BPrepararD.Text = "Preparar";
		this._BPrepararD.UseVisualStyleBackColor = true;
		this._BPrepararD.Visible = false;
		this.CBEContenido5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBEContenido5.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEContenido = this.CBEContenido5;
		location = new System.Drawing.Point(159, 130);
		cBEContenido.Location = location;
		this.CBEContenido5.Name = "CBEContenido5";
		System.Windows.Forms.ComboBox cBEContenido2 = this.CBEContenido5;
		size = new System.Drawing.Size(180, 21);
		cBEContenido2.Size = size;
		this.CBEContenido5.TabIndex = 111;
		this.CBEContenido4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBEContenido4.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEContenido3 = this.CBEContenido4;
		location = new System.Drawing.Point(159, 106);
		cBEContenido3.Location = location;
		this.CBEContenido4.Name = "CBEContenido4";
		System.Windows.Forms.ComboBox cBEContenido4 = this.CBEContenido4;
		size = new System.Drawing.Size(180, 21);
		cBEContenido4.Size = size;
		this.CBEContenido4.TabIndex = 110;
		this.CBEContenido3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBEContenido3.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEContenido5 = this.CBEContenido3;
		location = new System.Drawing.Point(159, 82);
		cBEContenido5.Location = location;
		this.CBEContenido3.Name = "CBEContenido3";
		System.Windows.Forms.ComboBox cBEContenido6 = this.CBEContenido3;
		size = new System.Drawing.Size(180, 21);
		cBEContenido6.Size = size;
		this.CBEContenido3.TabIndex = 109;
		this.CBEContenido2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBEContenido2.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEContenido7 = this.CBEContenido2;
		location = new System.Drawing.Point(159, 58);
		cBEContenido7.Location = location;
		this.CBEContenido2.Name = "CBEContenido2";
		System.Windows.Forms.ComboBox cBEContenido8 = this.CBEContenido2;
		size = new System.Drawing.Size(180, 21);
		cBEContenido8.Size = size;
		this.CBEContenido2.TabIndex = 108;
		this.CBEContenido1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBEContenido1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEContenido9 = this.CBEContenido1;
		location = new System.Drawing.Point(159, 34);
		cBEContenido9.Location = location;
		this.CBEContenido1.Name = "CBEContenido1";
		System.Windows.Forms.ComboBox cBEContenido10 = this.CBEContenido1;
		size = new System.Drawing.Size(180, 21);
		cBEContenido10.Size = size;
		this.CBEContenido1.TabIndex = 107;
		this._CBEElemento5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBEElemento5.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEElemento = this._CBEElemento5;
		location = new System.Drawing.Point(50, 130);
		cBEElemento.Location = location;
		this._CBEElemento5.Name = "CBEElemento5";
		System.Windows.Forms.ComboBox cBEElemento2 = this._CBEElemento5;
		size = new System.Drawing.Size(103, 21);
		cBEElemento2.Size = size;
		this._CBEElemento5.TabIndex = 106;
		this._CBEElemento4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBEElemento4.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEElemento3 = this._CBEElemento4;
		location = new System.Drawing.Point(50, 106);
		cBEElemento3.Location = location;
		this._CBEElemento4.Name = "CBEElemento4";
		System.Windows.Forms.ComboBox cBEElemento4 = this._CBEElemento4;
		size = new System.Drawing.Size(103, 21);
		cBEElemento4.Size = size;
		this._CBEElemento4.TabIndex = 105;
		this._CBEElemento3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBEElemento3.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEElemento5 = this._CBEElemento3;
		location = new System.Drawing.Point(50, 82);
		cBEElemento5.Location = location;
		this._CBEElemento3.Name = "CBEElemento3";
		System.Windows.Forms.ComboBox cBEElemento6 = this._CBEElemento3;
		size = new System.Drawing.Size(103, 21);
		cBEElemento6.Size = size;
		this._CBEElemento3.TabIndex = 104;
		this._CBEElemento2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBEElemento2.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEElemento7 = this._CBEElemento2;
		location = new System.Drawing.Point(50, 58);
		cBEElemento7.Location = location;
		this._CBEElemento2.Name = "CBEElemento2";
		System.Windows.Forms.ComboBox cBEElemento8 = this._CBEElemento2;
		size = new System.Drawing.Size(103, 21);
		cBEElemento8.Size = size;
		this._CBEElemento2.TabIndex = 103;
		this._CBEElemento1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBEElemento1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEElemento9 = this._CBEElemento1;
		location = new System.Drawing.Point(50, 34);
		cBEElemento9.Location = location;
		this._CBEElemento1.Name = "CBEElemento1";
		System.Windows.Forms.ComboBox cBEElemento10 = this._CBEElemento1;
		size = new System.Drawing.Size(103, 21);
		cBEElemento10.Size = size;
		this._CBEElemento1.TabIndex = 102;
		this._BPrepararDPA.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bPrepararDPA = this._BPrepararDPA;
		location = new System.Drawing.Point(350, 188);
		bPrepararDPA.Location = location;
		this._BPrepararDPA.Name = "BPrepararDPA";
		System.Windows.Forms.Button bPrepararDPA2 = this._BPrepararDPA;
		size = new System.Drawing.Size(76, 24);
		bPrepararDPA2.Size = size;
		this._BPrepararDPA.TabIndex = 89;
		this._BPrepararDPA.Text = "Preparar";
		this._BPrepararDPA.UseVisualStyleBackColor = true;
		this.CBFecha.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBFecha.FormattingEnabled = true;
		this.CBFecha.Items.AddRange(new object[2] { "Fecha de Atención", "Fecha de Pago" });
		System.Windows.Forms.ComboBox cBFecha = this.CBFecha;
		location = new System.Drawing.Point(491, 59);
		cBFecha.Location = location;
		this.CBFecha.Name = "CBFecha";
		System.Windows.Forms.ComboBox cBFecha2 = this.CBFecha;
		size = new System.Drawing.Size(130, 21);
		cBFecha2.Size = size;
		this.CBFecha.TabIndex = 62;
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label18;
		location = new System.Drawing.Point(440, 62);
		label7.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label8 = this.Label18;
		size = new System.Drawing.Size(49, 13);
		label8.Size = size;
		this.Label18.TabIndex = 61;
		this.Label18.Text = ", según";
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label16;
		location = new System.Drawing.Point(792, 13);
		label9.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label10 = this.Label16;
		size = new System.Drawing.Size(28, 13);
		label10.Size = size;
		this.Label16.TabIndex = 60;
		this.Label16.Text = "y el";
		this.DTPHastaDPA.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPHastaDPA = this.DTPHastaDPA;
		location = new System.Drawing.Point(822, 10);
		dTPHastaDPA.Location = location;
		this.DTPHastaDPA.Name = "DTPHastaDPA";
		System.Windows.Forms.DateTimePicker dTPHastaDPA2 = this.DTPHastaDPA;
		size = new System.Drawing.Size(105, 21);
		dTPHastaDPA2.Size = size;
		this.DTPHastaDPA.TabIndex = 59;
		this.DTPDesdeDPA.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPDesdeDPA = this.DTPDesdeDPA;
		location = new System.Drawing.Point(685, 10);
		dTPDesdeDPA.Location = location;
		this.DTPDesdeDPA.Name = "DTPDesdeDPA";
		System.Windows.Forms.DateTimePicker dTPDesdeDPA2 = this.DTPDesdeDPA;
		size = new System.Drawing.Size(105, 21);
		dTPDesdeDPA2.Size = size;
		this.DTPDesdeDPA.TabIndex = 58;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label17;
		location = new System.Drawing.Point(540, 13);
		label11.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label12 = this.Label17;
		size = new System.Drawing.Size(143, 13);
		label12.Size = size;
		this.Label17.TabIndex = 57;
		this.Label17.Text = ", comprendidos entre el";
		this.TBNumero.BackColor = System.Drawing.SystemColors.Window;
		this.TBNumero.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNumero.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNumero = this.TBNumero;
		location = new System.Drawing.Point(570, 33);
		tBNumero.Location = location;
		this.TBNumero.MaxLength = 3;
		this.TBNumero.Name = "TBNumero";
		System.Windows.Forms.TextBox tBNumero2 = this.TBNumero;
		size = new System.Drawing.Size(46, 23);
		tBNumero2.Size = size;
		this.TBNumero.TabIndex = 56;
		this.TBNumero.Visible = false;
		this.LPorc.AutoSize = true;
		System.Windows.Forms.Label lPorc = this.LPorc;
		location = new System.Drawing.Point(545, 38);
		lPorc.Location = location;
		this.LPorc.Name = "LPorc";
		System.Windows.Forms.Label lPorc2 = this.LPorc;
		size = new System.Drawing.Size(19, 13);
		lPorc2.Size = size;
		this.LPorc.TabIndex = 55;
		this.LPorc.Text = "%";
		this.LPorc.Visible = false;
		this.CBLista.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBLista.FormattingEnabled = true;
		this.CBLista.Items.AddRange(new object[20]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "10",
			"11", "12", "13", "14", "15", "16", "17", "18", "19", "20"
		});
		System.Windows.Forms.ComboBox cBLista = this.CBLista;
		location = new System.Drawing.Point(491, 34);
		cBLista.Location = location;
		this.CBLista.Name = "CBLista";
		System.Windows.Forms.ComboBox cBLista2 = this.CBLista;
		size = new System.Drawing.Size(46, 21);
		cBLista2.Size = size;
		this.CBLista.TabIndex = 54;
		this.CBLista.Visible = false;
		this.LLista.AutoSize = true;
		System.Windows.Forms.Label lLista = this.LLista;
		location = new System.Drawing.Point(452, 37);
		lLista.Location = location;
		this.LLista.Name = "LLista";
		System.Windows.Forms.Label lLista2 = this.LLista;
		size = new System.Drawing.Size(33, 13);
		lLista2.Size = size;
		this.LLista.TabIndex = 53;
		this.LLista.Text = "Lista";
		this.LLista.Visible = false;
		this._CBValoriz.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBValoriz.FormattingEnabled = true;
		this._CBValoriz.Items.AddRange(new object[7] { "sin valorización", "valorizado por costo", "valorizado por pago", "valorizado por lista", "valorizado por costo y pago", "valorizado por lista y pago", "valorizado por lista de prev." });
		System.Windows.Forms.ComboBox cBValoriz = this._CBValoriz;
		location = new System.Drawing.Point(350, 10);
		cBValoriz.Location = location;
		this._CBValoriz.Name = "CBValoriz";
		System.Windows.Forms.ComboBox cBValoriz2 = this._CBValoriz;
		size = new System.Drawing.Size(187, 21);
		cBValoriz2.Size = size;
		this._CBValoriz.TabIndex = 52;
		this.Label11.AutoSize = true;
		this.Label11.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label11;
		location = new System.Drawing.Point(340, 13);
		label13.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label14 = this.Label11;
		size = new System.Drawing.Size(11, 13);
		label14.Size = size;
		this.Label11.TabIndex = 51;
		this.Label11.Text = ";";
		this._CBAtendidos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBAtendidos.FormattingEnabled = true;
		this._CBAtendidos.Items.AddRange(new object[3] { "sin distinción", "agrupado por", "solamente de" });
		System.Windows.Forms.ComboBox cBAtendidos = this._CBAtendidos;
		location = new System.Drawing.Point(236, 10);
		cBAtendidos.Location = location;
		this._CBAtendidos.Name = "CBAtendidos";
		System.Windows.Forms.ComboBox cBAtendidos2 = this._CBAtendidos;
		size = new System.Drawing.Size(103, 21);
		cBAtendidos2.Size = size;
		this._CBAtendidos.TabIndex = 26;
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label10;
		location = new System.Drawing.Point(8, 14);
		label15.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label16 = this.Label10;
		size = new System.Drawing.Size(73, 13);
		label16.Size = size;
		this.Label10.TabIndex = 0;
		this.Label10.Text = "Detalle de";
		this.ComboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox2.FormattingEnabled = true;
		this.ComboBox2.Items.AddRange(new object[2] { "Resumen", "Detalle" });
		System.Windows.Forms.ComboBox comboBox = this.ComboBox2;
		location = new System.Drawing.Point(14, 11);
		comboBox.Location = location;
		this.ComboBox2.Name = "ComboBox2";
		System.Windows.Forms.ComboBox comboBox2 = this.ComboBox2;
		size = new System.Drawing.Size(103, 21);
		comboBox2.Size = size;
		this.ComboBox2.TabIndex = 49;
		this.PanelFdP.BackColor = System.Drawing.Color.Transparent;
		this.PanelFdP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PanelFdP.Controls.Add(this.Button2);
		this.PanelFdP.Controls.Add(this.Button3);
		this.PanelFdP.Controls.Add(this.Button4);
		this.PanelFdP.Controls.Add(this.Button5);
		this.PanelFdP.Controls.Add(this.Button6);
		this.PanelFdP.Controls.Add(this.BPrepararFdP);
		this.PanelFdP.Controls.Add(this.Label19);
		this.PanelFdP.Controls.Add(this.Label8);
		this.PanelFdP.Controls.Add(this.Label9);
		this.PanelFdP.Controls.Add(this.ComboBox8);
		this.PanelFdP.Controls.Add(this.ComboBox9);
		this.PanelFdP.Controls.Add(this.ComboBox10);
		this.PanelFdP.Controls.Add(this.ComboBox11);
		this.PanelFdP.Controls.Add(this.ComboBox12);
		this.PanelFdP.Controls.Add(this.ComboBox13);
		this.PanelFdP.Controls.Add(this.ComboBox14);
		this.PanelFdP.Controls.Add(this.ComboBox3);
		this.PanelFdP.Controls.Add(this.Label3);
		this.PanelFdP.Controls.Add(this.Label4);
		this.PanelFdP.Controls.Add(this.DateTimePicker1);
		this.PanelFdP.Controls.Add(this.DateTimePicker2);
		this.PanelFdP.Controls.Add(this.Label5);
		this.PanelFdP.Controls.Add(this.ComboBox1);
		this.PanelFdP.Controls.Add(this.Label2);
		this.PanelFdP.Controls.Add(this.Label1);
		this.PanelFdP.Controls.Add(this.ComboBox2);
		System.Windows.Forms.Panel panelFdP = this.PanelFdP;
		location = new System.Drawing.Point(18, 331);
		panelFdP.Location = location;
		this.PanelFdP.Name = "PanelFdP";
		System.Windows.Forms.Panel panelFdP2 = this.PanelFdP;
		size = new System.Drawing.Size(968, 128);
		panelFdP2.Size = size;
		this.PanelFdP.TabIndex = 50;
		this.Button2.Enabled = false;
		this.Button2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.Button2;
		location = new System.Drawing.Point(870, 92);
		button.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button2 = this.Button2;
		size = new System.Drawing.Size(76, 24);
		button2.Size = size;
		this.Button2.TabIndex = 99;
		this.Button2.Text = "Generar";
		this.Button2.UseVisualStyleBackColor = true;
		this.Button3.Enabled = false;
		this.Button3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.Button3;
		location = new System.Drawing.Point(635, 92);
		button3.Location = location;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button4 = this.Button3;
		size = new System.Drawing.Size(76, 24);
		button4.Size = size;
		this.Button3.TabIndex = 98;
		this.Button3.Text = "Utilizar 2";
		this.Button3.UseVisualStyleBackColor = true;
		this.Button4.Enabled = false;
		this.Button4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this.Button4;
		location = new System.Drawing.Point(635, 66);
		button5.Location = location;
		this.Button4.Name = "Button4";
		System.Windows.Forms.Button button6 = this.Button4;
		size = new System.Drawing.Size(76, 24);
		button6.Size = size;
		this.Button4.TabIndex = 97;
		this.Button4.Text = "Utilizar 1";
		this.Button4.UseVisualStyleBackColor = true;
		this.Button5.Enabled = false;
		this.Button5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.Button5;
		location = new System.Drawing.Point(553, 92);
		button7.Location = location;
		this.Button5.Name = "Button5";
		System.Windows.Forms.Button button8 = this.Button5;
		size = new System.Drawing.Size(76, 24);
		button8.Size = size;
		this.Button5.TabIndex = 96;
		this.Button5.Text = "PreFijar 2";
		this.Button5.UseVisualStyleBackColor = true;
		this.Button6.Enabled = false;
		this.Button6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this.Button6;
		location = new System.Drawing.Point(553, 66);
		button9.Location = location;
		this.Button6.Name = "Button6";
		System.Windows.Forms.Button button10 = this.Button6;
		size = new System.Drawing.Size(76, 24);
		button10.Size = size;
		this.Button6.TabIndex = 95;
		this.Button6.Text = "PreFijar 1";
		this.Button6.UseVisualStyleBackColor = true;
		this.BPrepararFdP.Enabled = false;
		this.BPrepararFdP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bPrepararFdP = this.BPrepararFdP;
		location = new System.Drawing.Point(783, 92);
		bPrepararFdP.Location = location;
		this.BPrepararFdP.Name = "BPrepararFdP";
		System.Windows.Forms.Button bPrepararFdP2 = this.BPrepararFdP;
		size = new System.Drawing.Size(76, 24);
		bPrepararFdP2.Size = size;
		this.BPrepararFdP.TabIndex = 94;
		this.BPrepararFdP.Text = "Preparar";
		this.BPrepararFdP.UseVisualStyleBackColor = true;
		this.Label19.AutoSize = true;
		this.Label19.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label19;
		location = new System.Drawing.Point(360, 14);
		label17.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label18 = this.Label19;
		size = new System.Drawing.Size(11, 13);
		label18.Size = size;
		this.Label19.TabIndex = 78;
		this.Label19.Text = ";";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label8;
		location = new System.Drawing.Point(64, 86);
		label19.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label20 = this.Label8;
		size = new System.Drawing.Size(14, 13);
		label20.Size = size;
		this.Label8.TabIndex = 77;
		this.Label8.Text = "y";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label9;
		location = new System.Drawing.Point(64, 62);
		label21.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label22 = this.Label9;
		size = new System.Drawing.Size(14, 13);
		label22.Size = size;
		this.Label9.TabIndex = 76;
		this.Label9.Text = "y";
		this.ComboBox8.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox8.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.ComboBox8;
		location = new System.Drawing.Point(193, 83);
		comboBox3.Location = location;
		this.ComboBox8.Name = "ComboBox8";
		System.Windows.Forms.ComboBox comboBox4 = this.ComboBox8;
		size = new System.Drawing.Size(166, 21);
		comboBox4.Size = size;
		this.ComboBox8.TabIndex = 75;
		this.ComboBox9.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox9.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.ComboBox9;
		location = new System.Drawing.Point(193, 59);
		comboBox5.Location = location;
		this.ComboBox9.Name = "ComboBox9";
		System.Windows.Forms.ComboBox comboBox6 = this.ComboBox9;
		size = new System.Drawing.Size(166, 21);
		comboBox6.Size = size;
		this.ComboBox9.TabIndex = 74;
		this.ComboBox10.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox10.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.ComboBox10;
		location = new System.Drawing.Point(193, 35);
		comboBox7.Location = location;
		this.ComboBox10.Name = "ComboBox10";
		System.Windows.Forms.ComboBox comboBox8 = this.ComboBox10;
		size = new System.Drawing.Size(166, 21);
		comboBox8.Size = size;
		this.ComboBox10.TabIndex = 73;
		this.ComboBox11.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox11.FormattingEnabled = true;
		this.ComboBox11.Items.AddRange(new object[8] { "Centro", "Programa", "Previsión", "Médico", "Servicio", "Sección", "SubSección", "Categoría" });
		System.Windows.Forms.ComboBox comboBox9 = this.ComboBox11;
		location = new System.Drawing.Point(84, 83);
		comboBox9.Location = location;
		this.ComboBox11.Name = "ComboBox11";
		System.Windows.Forms.ComboBox comboBox10 = this.ComboBox11;
		size = new System.Drawing.Size(103, 21);
		comboBox10.Size = size;
		this.ComboBox11.TabIndex = 72;
		this.ComboBox12.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox12.FormattingEnabled = true;
		this.ComboBox12.Items.AddRange(new object[8] { "Centro", "Programa", "Previsión", "Médico", "Servicio", "Sección", "SubSección", "Categoría" });
		System.Windows.Forms.ComboBox comboBox11 = this.ComboBox12;
		location = new System.Drawing.Point(84, 59);
		comboBox11.Location = location;
		this.ComboBox12.Name = "ComboBox12";
		System.Windows.Forms.ComboBox comboBox12 = this.ComboBox12;
		size = new System.Drawing.Size(103, 21);
		comboBox12.Size = size;
		this.ComboBox12.TabIndex = 71;
		this.ComboBox13.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox13.FormattingEnabled = true;
		this.ComboBox13.Items.AddRange(new object[8] { "Centro", "Programa", "Previsión", "Médico", "Servicio", "Sección", "SubSección", "Categoría" });
		System.Windows.Forms.ComboBox comboBox13 = this.ComboBox13;
		location = new System.Drawing.Point(84, 35);
		comboBox13.Location = location;
		this.ComboBox13.Name = "ComboBox13";
		System.Windows.Forms.ComboBox comboBox14 = this.ComboBox13;
		size = new System.Drawing.Size(103, 21);
		comboBox14.Size = size;
		this.ComboBox13.TabIndex = 70;
		this.ComboBox14.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox14.FormattingEnabled = true;
		this.ComboBox14.Items.AddRange(new object[2] { "sin distinción", "solamente de" });
		System.Windows.Forms.ComboBox comboBox15 = this.ComboBox14;
		location = new System.Drawing.Point(256, 11);
		comboBox15.Location = location;
		this.ComboBox14.Name = "ComboBox14";
		System.Windows.Forms.ComboBox comboBox16 = this.ComboBox14;
		size = new System.Drawing.Size(103, 21);
		comboBox16.Size = size;
		this.ComboBox14.TabIndex = 69;
		this.ComboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox3.FormattingEnabled = true;
		this.ComboBox3.Items.AddRange(new object[2] { "Fecha de Atención", "Fecha de Pago" });
		System.Windows.Forms.ComboBox comboBox17 = this.ComboBox3;
		location = new System.Drawing.Point(824, 11);
		comboBox17.Location = location;
		this.ComboBox3.Name = "ComboBox3";
		System.Windows.Forms.ComboBox comboBox18 = this.ComboBox3;
		size = new System.Drawing.Size(126, 21);
		comboBox18.Size = size;
		this.ComboBox3.TabIndex = 68;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label3;
		location = new System.Drawing.Point(769, 14);
		label23.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label24 = this.Label3;
		size = new System.Drawing.Size(49, 13);
		label24.Size = size;
		this.Label3.TabIndex = 67;
		this.Label3.Text = ", según";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label4;
		location = new System.Drawing.Point(625, 39);
		label25.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label26 = this.Label4;
		size = new System.Drawing.Size(28, 13);
		label26.Size = size;
		this.Label4.TabIndex = 66;
		this.Label4.Text = "y el";
		this.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.DateTimePicker1;
		location = new System.Drawing.Point(659, 36);
		dateTimePicker.Location = location;
		this.DateTimePicker1.Name = "DateTimePicker1";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.DateTimePicker1;
		size = new System.Drawing.Size(105, 21);
		dateTimePicker2.Size = size;
		this.DateTimePicker1.TabIndex = 65;
		this.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.DateTimePicker2;
		location = new System.Drawing.Point(659, 11);
		dateTimePicker3.Location = location;
		this.DateTimePicker2.Name = "DateTimePicker2";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.DateTimePicker2;
		size = new System.Drawing.Size(105, 21);
		dateTimePicker4.Size = size;
		this.DateTimePicker2.TabIndex = 64;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label5;
		location = new System.Drawing.Point(539, 14);
		label27.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label28 = this.Label5;
		size = new System.Drawing.Size(114, 13);
		label28.Size = size;
		this.Label5.TabIndex = 63;
		this.Label5.Text = ", recibidas entre el";
		this.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox1.FormattingEnabled = true;
		this.ComboBox1.Items.AddRange(new object[4] { "todas agrupadas", "sólo Bonos", "sólo Boletas", "sólo Garantías" });
		System.Windows.Forms.ComboBox comboBox19 = this.ComboBox1;
		location = new System.Drawing.Point(371, 11);
		comboBox19.Location = location;
		this.ComboBox1.Name = "ComboBox1";
		System.Windows.Forms.ComboBox comboBox20 = this.ComboBox1;
		size = new System.Drawing.Size(166, 21);
		comboBox20.Size = size;
		this.ComboBox1.TabIndex = 53;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label29 = this.Label2;
		location = new System.Drawing.Point(139, 14);
		label29.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label30 = this.Label2;
		size = new System.Drawing.Size(112, 13);
		label30.Size = size;
		this.Label2.TabIndex = 51;
		this.Label2.Text = "Formas de Pago";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label1;
		location = new System.Drawing.Point(121, 14);
		label31.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label32 = this.Label1;
		size = new System.Drawing.Size(21, 13);
		label32.Size = size;
		this.Label1.TabIndex = 50;
		this.Label1.Text = "de";
		this.PanelEPO.BackColor = System.Drawing.Color.Transparent;
		this.PanelEPO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PanelEPO.Controls.Add(this._BMesSP);
		this.PanelEPO.Controls.Add(this._BMesAP);
		this.PanelEPO.Controls.Add(this._BMesP);
		this.PanelEPO.Controls.Add(this.CBFormatoEPO);
		this.PanelEPO.Controls.Add(this.Label7);
		this.PanelEPO.Controls.Add(this.DGVSeleccionEPO);
		this.PanelEPO.Controls.Add(this._BGenerarEPO);
		this.PanelEPO.Controls.Add(this.Button14);
		this.PanelEPO.Controls.Add(this.Button16);
		this.PanelEPO.Controls.Add(this._BPrepararEPO);
		this.PanelEPO.Controls.Add(this.Label20);
		this.PanelEPO.Controls.Add(this.LP3);
		this.PanelEPO.Controls.Add(this.LP2);
		this.PanelEPO.Controls.Add(this.CBPContenido3);
		this.PanelEPO.Controls.Add(this.CBPContenido2);
		this.PanelEPO.Controls.Add(this.CBPContenido1);
		this.PanelEPO.Controls.Add(this._CBPElemento3);
		this.PanelEPO.Controls.Add(this._CBPElemento2);
		this.PanelEPO.Controls.Add(this._CBPElemento1);
		this.PanelEPO.Controls.Add(this._CBAlcanceEPO);
		this.PanelEPO.Controls.Add(this.CBFechaEPO);
		this.PanelEPO.Controls.Add(this.Label23);
		this.PanelEPO.Controls.Add(this.Label24);
		this.PanelEPO.Controls.Add(this.DTPHastaEPO);
		this.PanelEPO.Controls.Add(this.DTPDesdeEPO);
		this.PanelEPO.Controls.Add(this.Label25);
		this.PanelEPO.Controls.Add(this.CBValorizEPO);
		this.PanelEPO.Controls.Add(this.Label26);
		System.Windows.Forms.Panel panelEPO = this.PanelEPO;
		location = new System.Drawing.Point(18, 518);
		panelEPO.Location = location;
		this.PanelEPO.Name = "PanelEPO";
		System.Windows.Forms.Panel panelEPO2 = this.PanelEPO;
		size = new System.Drawing.Size(968, 128);
		panelEPO2.Size = size;
		this.PanelEPO.TabIndex = 51;
		this._BMesSP.BackColor = System.Drawing.Color.LightYellow;
		this._BMesSP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMesSP = this._BMesSP;
		location = new System.Drawing.Point(815, 35);
		bMesSP.Location = location;
		this._BMesSP.Name = "BMesSP";
		System.Windows.Forms.Button bMesSP2 = this._BMesSP;
		size = new System.Drawing.Size(25, 23);
		bMesSP2.Size = size;
		this._BMesSP.TabIndex = 289;
		this._BMesSP.Text = ">";
		this._BMesSP.UseVisualStyleBackColor = false;
		this._BMesAP.BackColor = System.Drawing.Color.LightYellow;
		this._BMesAP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMesAP = this._BMesAP;
		location = new System.Drawing.Point(729, 35);
		bMesAP.Location = location;
		this._BMesAP.Name = "BMesAP";
		System.Windows.Forms.Button bMesAP2 = this._BMesAP;
		size = new System.Drawing.Size(25, 23);
		bMesAP2.Size = size;
		this._BMesAP.TabIndex = 288;
		this._BMesAP.Text = "<";
		this._BMesAP.UseVisualStyleBackColor = false;
		this._BMesP.BackColor = System.Drawing.Color.LightYellow;
		this._BMesP.Font = new System.Drawing.Font("Arial Narrow", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMesP = this._BMesP;
		location = new System.Drawing.Point(755, 35);
		bMesP.Location = location;
		this._BMesP.Name = "BMesP";
		System.Windows.Forms.Button bMesP2 = this._BMesP;
		size = new System.Drawing.Size(59, 23);
		bMesP2.Size = size;
		this._BMesP.TabIndex = 287;
		this._BMesP.Text = "este mes";
		this._BMesP.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BMesP.UseVisualStyleBackColor = false;
		this.CBFormatoEPO.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBFormatoEPO.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBFormatoEPO.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBFormatoEPO = this.CBFormatoEPO;
		location = new System.Drawing.Point(894, 65);
		cBFormatoEPO.Location = location;
		this.CBFormatoEPO.Name = "CBFormatoEPO";
		System.Windows.Forms.ComboBox cBFormatoEPO2 = this.CBFormatoEPO;
		size = new System.Drawing.Size(51, 21);
		cBFormatoEPO2.Size = size;
		this.CBFormatoEPO.TabIndex = 286;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label7;
		location = new System.Drawing.Point(742, 69);
		label33.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label34 = this.Label7;
		size = new System.Drawing.Size(149, 13);
		label34.Size = size;
		this.Label7.TabIndex = 285;
		this.Label7.Text = "Formato de Presentación";
		this.DGVSeleccionEPO.AllowUserToAddRows = false;
		this.DGVSeleccionEPO.AllowUserToDeleteRows = false;
		this.DGVSeleccionEPO.AllowUserToResizeRows = false;
		this.DGVSeleccionEPO.BackgroundColor = System.Drawing.Color.AliceBlue;
		this.DGVSeleccionEPO.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVSeleccionEPO = this.DGVSeleccionEPO;
		location = new System.Drawing.Point(14, 128);
		dGVSeleccionEPO.Location = location;
		this.DGVSeleccionEPO.Name = "DGVSeleccionEPO";
		this.DGVSeleccionEPO.ReadOnly = true;
		this.DGVSeleccionEPO.RowHeadersWidth = 24;
		this.DGVSeleccionEPO.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVSeleccionEPO2 = this.DGVSeleccionEPO;
		size = new System.Drawing.Size(936, 155);
		dGVSeleccionEPO2.Size = size;
		this.DGVSeleccionEPO.TabIndex = 100;
		this._BGenerarEPO.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bGenerarEPO = this._BGenerarEPO;
		location = new System.Drawing.Point(870, 92);
		bGenerarEPO.Location = location;
		this._BGenerarEPO.Name = "BGenerarEPO";
		System.Windows.Forms.Button bGenerarEPO2 = this._BGenerarEPO;
		size = new System.Drawing.Size(76, 24);
		bGenerarEPO2.Size = size;
		this._BGenerarEPO.TabIndex = 99;
		this._BGenerarEPO.Text = "Generar";
		this._BGenerarEPO.UseVisualStyleBackColor = true;
		this.Button14.Enabled = false;
		this.Button14.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.Button14;
		location = new System.Drawing.Point(635, 92);
		button11.Location = location;
		this.Button14.Name = "Button14";
		System.Windows.Forms.Button button12 = this.Button14;
		size = new System.Drawing.Size(76, 24);
		button12.Size = size;
		this.Button14.TabIndex = 97;
		this.Button14.Text = "Utilizar 1";
		this.Button14.UseVisualStyleBackColor = true;
		this.Button16.Enabled = false;
		this.Button16.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.Button16;
		location = new System.Drawing.Point(553, 92);
		button13.Location = location;
		this.Button16.Name = "Button16";
		System.Windows.Forms.Button button14 = this.Button16;
		size = new System.Drawing.Size(76, 24);
		button14.Size = size;
		this.Button16.TabIndex = 95;
		this.Button16.Text = "PreFijar 1";
		this.Button16.UseVisualStyleBackColor = true;
		this._BPrepararEPO.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bPrepararEPO = this._BPrepararEPO;
		location = new System.Drawing.Point(783, 92);
		bPrepararEPO.Location = location;
		this._BPrepararEPO.Name = "BPrepararEPO";
		System.Windows.Forms.Button bPrepararEPO2 = this._BPrepararEPO;
		size = new System.Drawing.Size(76, 24);
		bPrepararEPO2.Size = size;
		this._BPrepararEPO.TabIndex = 94;
		this._BPrepararEPO.Text = "Preparar";
		this._BPrepararEPO.UseVisualStyleBackColor = true;
		this.Label20.AutoSize = true;
		this.Label20.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label35 = this.Label20;
		location = new System.Drawing.Point(306, 14);
		label35.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label36 = this.Label20;
		size = new System.Drawing.Size(11, 13);
		label36.Size = size;
		this.Label20.TabIndex = 78;
		this.Label20.Text = ";";
		this.LP3.AutoSize = true;
		System.Windows.Forms.Label lP = this.LP3;
		location = new System.Drawing.Point(10, 86);
		lP.Location = location;
		this.LP3.Name = "LP3";
		System.Windows.Forms.Label lP2 = this.LP3;
		size = new System.Drawing.Size(14, 13);
		lP2.Size = size;
		this.LP3.TabIndex = 77;
		this.LP3.Text = "y";
		this.LP2.AutoSize = true;
		System.Windows.Forms.Label lP3 = this.LP2;
		location = new System.Drawing.Point(10, 62);
		lP3.Location = location;
		this.LP2.Name = "LP2";
		System.Windows.Forms.Label lP4 = this.LP2;
		size = new System.Drawing.Size(14, 13);
		lP4.Size = size;
		this.LP2.TabIndex = 76;
		this.LP2.Text = "y";
		this.CBPContenido3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPContenido3.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBPContenido = this.CBPContenido3;
		location = new System.Drawing.Point(139, 83);
		cBPContenido.Location = location;
		this.CBPContenido3.Name = "CBPContenido3";
		System.Windows.Forms.ComboBox cBPContenido2 = this.CBPContenido3;
		size = new System.Drawing.Size(166, 21);
		cBPContenido2.Size = size;
		this.CBPContenido3.TabIndex = 75;
		this.CBPContenido2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPContenido2.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBPContenido3 = this.CBPContenido2;
		location = new System.Drawing.Point(139, 59);
		cBPContenido3.Location = location;
		this.CBPContenido2.Name = "CBPContenido2";
		System.Windows.Forms.ComboBox cBPContenido4 = this.CBPContenido2;
		size = new System.Drawing.Size(166, 21);
		cBPContenido4.Size = size;
		this.CBPContenido2.TabIndex = 74;
		this.CBPContenido1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPContenido1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBPContenido5 = this.CBPContenido1;
		location = new System.Drawing.Point(139, 35);
		cBPContenido5.Location = location;
		this.CBPContenido1.Name = "CBPContenido1";
		System.Windows.Forms.ComboBox cBPContenido6 = this.CBPContenido1;
		size = new System.Drawing.Size(166, 21);
		cBPContenido6.Size = size;
		this.CBPContenido1.TabIndex = 73;
		this._CBPElemento3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBPElemento3.FormattingEnabled = true;
		this._CBPElemento3.Items.AddRange(new object[8] { "Centro", "Programa", "Previsión", "Médico", "Servicio", "Sección", "SubSección", "Categoría" });
		System.Windows.Forms.ComboBox cBPElemento = this._CBPElemento3;
		location = new System.Drawing.Point(30, 83);
		cBPElemento.Location = location;
		this._CBPElemento3.Name = "CBPElemento3";
		System.Windows.Forms.ComboBox cBPElemento2 = this._CBPElemento3;
		size = new System.Drawing.Size(103, 21);
		cBPElemento2.Size = size;
		this._CBPElemento3.TabIndex = 72;
		this._CBPElemento2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBPElemento2.FormattingEnabled = true;
		this._CBPElemento2.Items.AddRange(new object[8] { "Centro", "Programa", "Previsión", "Médico", "Servicio", "Sección", "SubSección", "Categoría" });
		System.Windows.Forms.ComboBox cBPElemento3 = this._CBPElemento2;
		location = new System.Drawing.Point(30, 59);
		cBPElemento3.Location = location;
		this._CBPElemento2.Name = "CBPElemento2";
		System.Windows.Forms.ComboBox cBPElemento4 = this._CBPElemento2;
		size = new System.Drawing.Size(103, 21);
		cBPElemento4.Size = size;
		this._CBPElemento2.TabIndex = 71;
		this._CBPElemento1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBPElemento1.FormattingEnabled = true;
		this._CBPElemento1.Items.AddRange(new object[8] { "Centro", "Programa", "Previsión", "Médico", "Servicio", "Sección", "SubSección", "Categoría" });
		System.Windows.Forms.ComboBox cBPElemento5 = this._CBPElemento1;
		location = new System.Drawing.Point(30, 35);
		cBPElemento5.Location = location;
		this._CBPElemento1.Name = "CBPElemento1";
		System.Windows.Forms.ComboBox cBPElemento6 = this._CBPElemento1;
		size = new System.Drawing.Size(103, 21);
		cBPElemento6.Size = size;
		this._CBPElemento1.TabIndex = 70;
		this._CBAlcanceEPO.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBAlcanceEPO.FormattingEnabled = true;
		this._CBAlcanceEPO.Items.AddRange(new object[2] { "sin distinción", "solamente de" });
		System.Windows.Forms.ComboBox cBAlcanceEPO = this._CBAlcanceEPO;
		location = new System.Drawing.Point(202, 11);
		cBAlcanceEPO.Location = location;
		this._CBAlcanceEPO.Name = "CBAlcanceEPO";
		System.Windows.Forms.ComboBox cBAlcanceEPO2 = this._CBAlcanceEPO;
		size = new System.Drawing.Size(103, 21);
		cBAlcanceEPO2.Size = size;
		this._CBAlcanceEPO.TabIndex = 69;
		this.CBFechaEPO.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBFechaEPO.FormattingEnabled = true;
		this.CBFechaEPO.Items.AddRange(new object[2] { "Fecha de Atención", "Fecha de Pago" });
		System.Windows.Forms.ComboBox cBFechaEPO = this.CBFechaEPO;
		location = new System.Drawing.Point(566, 65);
		cBFechaEPO.Location = location;
		this.CBFechaEPO.Name = "CBFechaEPO";
		System.Windows.Forms.ComboBox cBFechaEPO2 = this.CBFechaEPO;
		size = new System.Drawing.Size(126, 21);
		cBFechaEPO2.Size = size;
		this.CBFechaEPO.TabIndex = 68;
		this.Label23.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label23;
		location = new System.Drawing.Point(511, 68);
		label37.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label38 = this.Label23;
		size = new System.Drawing.Size(49, 13);
		label38.Size = size;
		this.Label23.TabIndex = 67;
		this.Label23.Text = ", según";
		this.Label24.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label24;
		location = new System.Drawing.Point(770, 14);
		label39.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label40 = this.Label24;
		size = new System.Drawing.Size(28, 13);
		label40.Size = size;
		this.Label24.TabIndex = 66;
		this.Label24.Text = "y el";
		this.DTPHastaEPO.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPHastaEPO = this.DTPHastaEPO;
		location = new System.Drawing.Point(804, 11);
		dTPHastaEPO.Location = location;
		this.DTPHastaEPO.Name = "DTPHastaEPO";
		System.Windows.Forms.DateTimePicker dTPHastaEPO2 = this.DTPHastaEPO;
		size = new System.Drawing.Size(105, 21);
		dTPHastaEPO2.Size = size;
		this.DTPHastaEPO.TabIndex = 65;
		this.DTPDesdeEPO.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPDesdeEPO = this.DTPDesdeEPO;
		location = new System.Drawing.Point(659, 11);
		dTPDesdeEPO.Location = location;
		this.DTPDesdeEPO.Name = "DTPDesdeEPO";
		System.Windows.Forms.DateTimePicker dTPDesdeEPO2 = this.DTPDesdeEPO;
		size = new System.Drawing.Size(105, 21);
		dTPDesdeEPO2.Size = size;
		this.DTPDesdeEPO.TabIndex = 64;
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label25;
		location = new System.Drawing.Point(510, 14);
		label41.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label42 = this.Label25;
		size = new System.Drawing.Size(143, 13);
		label42.Size = size;
		this.Label25.TabIndex = 63;
		this.Label25.Text = ", comprendidas entre el";
		this.CBValorizEPO.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBValorizEPO.FormattingEnabled = true;
		this.CBValorizEPO.Items.AddRange(new object[5] { "con estado actual de pago", "con saldo pendiente", "con pago recibido", "con garantía recibida", "con garantía y devolución" });
		System.Windows.Forms.ComboBox cBValorizEPO = this.CBValorizEPO;
		location = new System.Drawing.Point(318, 11);
		cBValorizEPO.Location = location;
		this.CBValorizEPO.Name = "CBValorizEPO";
		System.Windows.Forms.ComboBox cBValorizEPO2 = this.CBValorizEPO;
		size = new System.Drawing.Size(186, 21);
		cBValorizEPO2.Size = size;
		this.CBValorizEPO.TabIndex = 53;
		this.Label26.AutoSize = true;
		this.Label26.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label43 = this.Label26;
		location = new System.Drawing.Point(11, 14);
		label43.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label44 = this.Label26;
		size = new System.Drawing.Size(185, 13);
		label44.Size = size;
		this.Label26.TabIndex = 51;
		this.Label26.Text = "Estado de Pago de Ordenes";
		this.MSPrincipal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MSPrincipal.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
		this.MSPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.TSMISesion, this.TSMIPre, this.TSMIRutina, this.TSMIFlujo, this.TSMIEstadistica, this.TSMIParametrizacion, this.TSMIDefiniciones, this.TSMIPrestaciones, this.TSMIConexion, this._TSMIAyuda });
		this.MSPrincipal.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
		System.Windows.Forms.MenuStrip mSPrincipal = this.MSPrincipal;
		location = new System.Drawing.Point(0, 0);
		mSPrincipal.Location = location;
		this.MSPrincipal.Name = "MSPrincipal";
		this.MSPrincipal.ShowItemToolTips = true;
		System.Windows.Forms.MenuStrip mSPrincipal2 = this.MSPrincipal;
		size = new System.Drawing.Size(1008, 24);
		mSPrincipal2.Size = size;
		this.MSPrincipal.TabIndex = 52;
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
		this._TSMIValorizada.Enabled = false;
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
		this._TSMIListados.Text = "TSMIListados";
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
		this.Label13.AutoSize = true;
		this.Label13.BackColor = System.Drawing.Color.Transparent;
		this.Label13.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label45 = this.Label13;
		location = new System.Drawing.Point(45, 36);
		label45.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label46 = this.Label13;
		size = new System.Drawing.Size(74, 13);
		label46.Size = size;
		this.Label13.TabIndex = 115;
		this.Label13.Text = "Formato 1";
		this.LFdP.AutoSize = true;
		this.LFdP.BackColor = System.Drawing.Color.Transparent;
		this.LFdP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lFdP = this.LFdP;
		location = new System.Drawing.Point(45, 323);
		lFdP.Location = location;
		this.LFdP.Name = "LFdP";
		System.Windows.Forms.Label lFdP2 = this.LFdP;
		size = new System.Drawing.Size(74, 13);
		lFdP2.Size = size;
		this.LFdP.TabIndex = 116;
		this.LFdP.Text = "Formato 2";
		this.LEpo.AutoSize = true;
		this.LEpo.BackColor = System.Drawing.Color.Transparent;
		this.LEpo.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lEpo = this.LEpo;
		location = new System.Drawing.Point(45, 510);
		lEpo.Location = location;
		this.LEpo.Name = "LEpo";
		System.Windows.Forms.Label lEpo2 = this.LEpo;
		size = new System.Drawing.Size(74, 13);
		lEpo2.Size = size;
		this.LEpo.TabIndex = 117;
		this.LEpo.Text = "Formato 3";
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
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this.Label13);
		this.Controls.Add(this.PanelDPA);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.LEpo);
		this.Controls.Add(this.LFdP);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.PanelEPO);
		this.Controls.Add(this.PanelFdP);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu43_EstadisticaValorizada";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Estadistica Valorizada]";
		this.PanelDPA.ResumeLayout(false);
		this.PanelDPA.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVPrefijados1).EndInit();
		((System.ComponentModel.ISupportInitialize)this._DGVSeleccionDPA).EndInit();
		this.PanelFdP.ResumeLayout(false);
		this.PanelFdP.PerformLayout();
		this.PanelEPO.ResumeLayout(false);
		this.PanelEPO.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVSeleccionEPO).EndInit();
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void EstadisticaVal_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Estadística Valorizada]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Estadística Valorizada]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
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
		LeerElementos();
		LeerParametrizacion();
		LeerFormatos();
		FijarColumnasPre();
		LeerPrefijados();
		LE2.Text = "y";
		LE3.Text = "y";
		LE4.Text = "y";
		LE5.Text = "y";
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

	private void EstadisticaVal_Activated(object sender, EventArgs e)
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
			TSMIValorizada.Enabled = false;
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

	private void LeerFormatos()
	{
		CBFormatoR.Items.Clear();
		CBFormatoEPO.Items.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM formatosL WHERE tipo= 'estadisticas' ORDER BY numero", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBFormatoR.Items.Add(oleDbDataReader["numero"].ToString());
					CBFormatoEPO.Items.Add(oleDbDataReader["numero"].ToString());
				}
			}
		}
	}

	private void BPrepararD_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				BPrepararD.Enabled = false;
				int num = 0;
				DateTime value = DTPDesdeDPA.Value;
				DateTime value2 = DTPHastaDPA.Value;
				string text = Strings.Format(DTPDesdeDPA.Value.Day, "00") + "." + Strings.Format(DTPDesdeDPA.Value.Month, "00") + "." + DTPDesdeDPA.Value.Year;
				string text2 = Strings.Format(DTPHastaDPA.Value.Day, "00") + "." + Strings.Format(DTPHastaDPA.Value.Month, "00") + "." + DTPHastaDPA.Value.Year;
				string text3 = "(" + Strings.Format(DateAndTime.Now.Day, "00") + Strings.Format(DateAndTime.Now.Month, "00") + DateAndTime.Now.Year + Strings.Format(DateAndTime.Now.Hour, "00") + Strings.Format(DateAndTime.Now.Minute, "00") + Strings.Format(DateAndTime.Now.Second, "00") + ")";
				if ((value.Year == value2.Year) & (value.Month == value2.Month))
				{
					string text4 = Strings.Format(value.Year) + Strings.Format(value.Month, "00");
					string text5 = "";
					string text6 = "";
					string text7 = "";
					text5 = "fatencion >= " + Conversions.ToString(Class4.FAbsoluta(Conversions.ToString(value))) + " AND fatencion <= " + Conversions.ToString(Class4.FAbsoluta(Conversions.ToString(value2)));
					if (Operators.CompareString(CBAtendidos.Text, "sin distinción", TextCompare: false) == 0)
					{
						Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
						Workbook workbook = application.Workbooks.Add(Missing.Value);
						Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
						worksheet.Cells[1, "A"] = "Detalle de Atenciones efectuadas";
						worksheet.Cells[2, "A"] = "entre el " + text + " y el " + text2;
						worksheet.Cells[5, "B"] = "Fecha";
						((_Worksheet)worksheet).get_Range((object)"B5", (object)Missing.Value).Font.Italic = true;
						worksheet.Cells[5, "C"] = "Orden";
						((_Worksheet)worksheet).get_Range((object)"C5", (object)Missing.Value).Font.Italic = true;
						worksheet.Cells[5, "D"] = "Rut";
						((_Worksheet)worksheet).get_Range((object)"D5", (object)Missing.Value).Font.Italic = true;
						worksheet.Cells[5, "E"] = "Paciente";
						((_Worksheet)worksheet).get_Range((object)"E5", (object)Missing.Value).Font.Italic = true;
						worksheet.Cells[5, "F"] = "Sexo";
						((_Worksheet)worksheet).get_Range((object)"F5", (object)Missing.Value).Font.Italic = true;
						worksheet.Cells[5, "G"] = "Edad";
						((_Worksheet)worksheet).get_Range((object)"G5", (object)Missing.Value).Font.Italic = true;
						worksheet.Cells[5, "H"] = "Procedencia";
						((_Worksheet)worksheet).get_Range((object)"H5", (object)Missing.Value).Font.Italic = true;
						worksheet.Cells[5, "I"] = "Médico";
						((_Worksheet)worksheet).get_Range((object)"I5", (object)Missing.Value).Font.Italic = true;
						worksheet.Cells[5, "J"] = "Prestación";
						((_Worksheet)worksheet).get_Range((object)"J5", (object)Missing.Value).Font.Italic = true;
						worksheet.Cells[5, "K"] = "Monto";
						((_Worksheet)worksheet).get_Range((object)"K5", (object)Missing.Value).Font.Italic = true;
						worksheet.Cells[5, "L"] = "Forma";
						((_Worksheet)worksheet).get_Range((object)"L5", (object)Missing.Value).Font.Italic = true;
						worksheet.Cells[5, "M"] = "Prestador";
						((_Worksheet)worksheet).get_Range((object)"M5", (object)Missing.Value).Font.Italic = true;
						worksheet.Cells[5, "N"] = "Documento";
						((_Worksheet)worksheet).get_Range((object)"N5", (object)Missing.Value).Font.Italic = true;
						worksheet.Cells[5, "O"] = "F. Pago";
						((_Worksheet)worksheet).get_Range((object)"O5", (object)Missing.Value).Font.Italic = true;
						int num2 = 0;
						OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL" + text4 + " WHERE " + text5 + " AND estado<> 'Eliminado' ORDER BY unico", oleDbConnection);
						using (oleDbConnection)
						{
							oleDbConnection.Open();
							OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
							if (oleDbDataReader.HasRows)
							{
								while (oleDbDataReader.Read())
								{
									int num3 = Conversions.ToInteger(oleDbDataReader["unico"]);
									int num4 = Class4.OrdenDe(ncorrel, num3);
									OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
									OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM peticionesL" + text4 + " WHERE unico= " + Conversions.ToString(num3) + " AND estado<> 'Eliminado'", oleDbConnection2);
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
											worksheet.Cells[6 + num2, "B"] = Class4.FechaLegible(oleDbDataReader["fatencion"].ToString());
											worksheet.Cells[6 + num2, "C"] = num4;
											OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM pacientesL WHERE id= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["idpaciente"])), oleDbConnection3);
											using (oleDbConnection3)
											{
												oleDbConnection3.Open();
												OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
												if (oleDbDataReader3.HasRows)
												{
													oleDbDataReader3.Read();
													worksheet.Cells[6 + num2, "D"] = oleDbDataReader3["cedula"].ToString();
													worksheet.Cells[6 + num2, "E"] = oleDbDataReader3["nombre"].ToString();
													worksheet.Cells[6 + num2, "F"] = oleDbDataReader3["sexo"].ToString();
													if (Information.IsDate(oleDbDataReader3["fnacimiento"].ToString()))
													{
														worksheet.Cells[6 + num2, "G"] = Class4.EdadActual(oleDbDataReader3["fnacimiento"].ToString());
													}
													else
													{
														worksheet.Cells[6 + num2, "G"] = oleDbDataReader3["edad"].ToString();
													}
												}
											}
											worksheet.Cells[6 + num2, "H"] = Class4.NombreDe("E1", oleDbDataReader["elemento1"].ToString());
											worksheet.Cells[6 + num2, "I"] = Class4.NombreDe("medico", oleDbDataReader["elemento7"].ToString());
											string codigo = oleDbDataReader2["examen"].ToString();
											if (ExisteCodigo("examenesdefL", codigo))
											{
												worksheet.Cells[6 + num2, "J"] = Class4.NombreDe("P", codigo, "compacto");
											}
											if (ExisteCodigo("insumosL", codigo))
											{
												worksheet.Cells[6 + num2, "J"] = Class4.NombreDe("I", codigo, "compacto");
											}
											if (Operators.CompareString(CBValoriz.Text, "valorizado por costo", TextCompare: false) == 0)
											{
												worksheet.Cells[6 + num2, "K"] = oleDbDataReader2["costo"].ToString();
											}
											if (Operators.CompareString(CBValoriz.Text, "valorizado por pago", TextCompare: false) == 0)
											{
												worksheet.Cells[6 + num2, "K"] = oleDbDataReader2["pago"].ToString();
											}
											worksheet.Cells[6 + num2, "L"] = Class4.NombreDe("forma", oleDbDataReader2["forma"].ToString());
											worksheet.Cells[6 + num2, "M"] = Class4.NombreDe("prestador", oleDbDataReader2["prestador"].ToString());
											worksheet.Cells[6 + num2, "N"] = oleDbDataReader2["documento"].ToString();
											worksheet.Cells[6 + num2, "O"] = Class4.FechaLegible(oleDbDataReader2["fpago"].ToString());
											num2++;
											num += 10;
											if (num == 110)
											{
												num = 10;
											}
											TSPB.Value = num;
										}
									}
								}
							}
						}
						worksheet.Cells[num2 + 7, "H"] = "Total";
						((_Worksheet)worksheet).get_Range((object)("H" + (num2 + 7)), (object)Missing.Value).Font.Italic = true;
						((_Worksheet)worksheet).get_Range((object)("I" + (num2 + 7)), (object)Missing.Value).Formula = "=suma(I6:I" + (num2 + 5) + ")";
						((_Worksheet)worksheet).get_Range((object)("I" + (num2 + 7)), (object)Missing.Value).Font.Bold = true;
						worksheet.Application.Visible = true;
						if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
						{
							worksheet.SaveAs("c:\\nobel1.0\\informes\\resumen" + text3 + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
						}
						if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
						{
							worksheet.SaveAs("c:\\neolab2.0\\informes\\resumen" + text3 + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
						}
					}
					if (Operators.CompareString(CBAtendidos.Text, "solamente de", TextCompare: false) == 0)
					{
						string text8 = "solamente de ";
						if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) != 0)
						{
							int num5 = NumeroDe(CBEElemento1.Text);
							if ((num5 == 1) | ((num5 >= 5) & (num5 <= 10)))
							{
								text6 = text6 + " elemento" + Conversions.ToString(num5) + "= '" + CodigoDe(num5, CBEContenido1.Text) + "' AND ";
							}
							else
							{
								if (num5 == 2)
								{
									text7 = text7 + " seccion= '" + CodigoDe(num5, CBEContenido1.Text) + "' AND ";
								}
								if (num5 == 3)
								{
									text7 = text7 + " subseccion= '" + CodigoDe(num5, CBEContenido1.Text) + "' AND ";
								}
							}
							text8 = text8 + CBEElemento1.Text + " " + CBEContenido1.Text;
						}
						if (Operators.CompareString(CBEElemento2.Text, "", TextCompare: false) != 0)
						{
							int num5 = NumeroDe(CBEElemento2.Text);
							if ((num5 == 1) | ((num5 >= 5) & (num5 <= 10)))
							{
								text6 = text6 + " elemento" + Conversions.ToString(num5) + "= '" + CodigoDe(num5, CBEContenido2.Text) + "' AND ";
							}
							else
							{
								if (num5 == 2)
								{
									text7 = text7 + " seccion= '" + CodigoDe(num5, CBEContenido2.Text) + "' AND ";
								}
								if (num5 == 3)
								{
									text7 = text7 + " subseccion= '" + CodigoDe(num5, CBEContenido2.Text) + "' AND ";
								}
							}
							if (text8.Length > 13)
							{
								text8 += " y ";
							}
							text8 = text8 + CBEElemento2.Text + " " + CBEContenido2.Text;
						}
						if (Operators.CompareString(CBEElemento3.Text, "", TextCompare: false) != 0)
						{
							int num5 = NumeroDe(CBEElemento3.Text);
							if ((num5 == 1) | ((num5 >= 5) & (num5 <= 10)))
							{
								text6 = text6 + " elemento" + Conversions.ToString(num5) + "= '" + CodigoDe(num5, CBEContenido3.Text) + "' AND ";
							}
							else
							{
								if (num5 == 2)
								{
									text7 = text7 + " seccion= '" + CodigoDe(num5, CBEContenido3.Text) + "' AND ";
								}
								if (num5 == 3)
								{
									text7 = text7 + " subseccion= '" + CodigoDe(num5, CBEContenido3.Text) + "' AND ";
								}
							}
							if (text8.Length > 13)
							{
								text8 += " y ";
							}
							text8 = text8 + CBEElemento3.Text + " " + CBEContenido3.Text;
						}
						if (Operators.CompareString(CBEElemento4.Text, "", TextCompare: false) != 0)
						{
							int num5 = NumeroDe(CBEElemento4.Text);
							if ((num5 == 1) | ((num5 >= 5) & (num5 <= 10)))
							{
								text6 = text6 + " elemento" + Conversions.ToString(num5) + "= '" + CodigoDe(num5, CBEContenido4.Text) + "' AND ";
							}
							else
							{
								if (num5 == 2)
								{
									text7 = text7 + " seccion= '" + CodigoDe(num5, CBEContenido4.Text) + "' AND ";
								}
								if (num5 == 3)
								{
									text7 = text7 + " subseccion= '" + CodigoDe(num5, CBEContenido4.Text) + "' AND ";
								}
							}
							if (text8.Length > 13)
							{
								text8 += " y ";
							}
							text8 = text8 + CBEElemento4.Text + " " + CBEContenido4.Text;
						}
						if (Operators.CompareString(CBEElemento5.Text, "", TextCompare: false) != 0)
						{
							int num5 = NumeroDe(CBEElemento5.Text);
							if ((num5 == 1) | ((num5 >= 5) & (num5 <= 10)))
							{
								text6 = text6 + " elemento" + Conversions.ToString(num5) + "= '" + CodigoDe(num5, CBEContenido5.Text) + "' AND ";
							}
							else
							{
								if (num5 == 2)
								{
									text7 = text7 + " seccion= '" + CodigoDe(num5, CBEContenido5.Text) + "' AND ";
								}
								if (num5 == 3)
								{
									text7 = text7 + " subseccion= '" + CodigoDe(num5, CBEContenido5.Text) + "' AND ";
								}
							}
							if (text8.Length > 13)
							{
								text8 += " y ";
							}
							text8 = text8 + CBEElemento5.Text + " " + CBEContenido5.Text;
						}
						Microsoft.Office.Interop.Excel.Application application2 = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
						Workbook workbook2 = application2.Workbooks.Add(Missing.Value);
						Worksheet worksheet2 = (Worksheet)workbook2.Worksheets[1];
						worksheet2.Cells[1, "A"] = "Detalle de Atenciones efectuadas";
						worksheet2.Cells[2, "A"] = "entre el " + text + " y el " + text2;
						worksheet2.Cells[3, "A"] = text8;
						worksheet2.Cells[5, "B"] = "Fecha";
						((_Worksheet)worksheet2).get_Range((object)"B5", (object)Missing.Value).Font.Italic = true;
						worksheet2.Cells[5, "C"] = "Orden";
						((_Worksheet)worksheet2).get_Range((object)"C5", (object)Missing.Value).Font.Italic = true;
						worksheet2.Cells[5, "D"] = "Rut";
						((_Worksheet)worksheet2).get_Range((object)"D5", (object)Missing.Value).Font.Italic = true;
						worksheet2.Cells[5, "E"] = "Paciente";
						((_Worksheet)worksheet2).get_Range((object)"E5", (object)Missing.Value).Font.Italic = true;
						((_Worksheet)worksheet2).get_Range((object)"E1", (object)Missing.Value).Columns.AutoFit();
						worksheet2.Cells[5, "F"] = "Sexo";
						((_Worksheet)worksheet2).get_Range((object)"F5", (object)Missing.Value).Font.Italic = true;
						worksheet2.Cells[5, "G"] = "Edad";
						((_Worksheet)worksheet2).get_Range((object)"G5", (object)Missing.Value).Font.Italic = true;
						worksheet2.Cells[5, "H"] = "Procedencia";
						((_Worksheet)worksheet2).get_Range((object)"H5", (object)Missing.Value).Font.Italic = true;
						worksheet2.Cells[5, "I"] = "Médico";
						((_Worksheet)worksheet2).get_Range((object)"I5", (object)Missing.Value).Font.Italic = true;
						worksheet2.Cells[5, "J"] = "Prestación";
						((_Worksheet)worksheet2).get_Range((object)"J5", (object)Missing.Value).Font.Italic = true;
						worksheet2.Cells[5, "K"] = "Parámetro";
						((_Worksheet)worksheet2).get_Range((object)"K5", (object)Missing.Value).Font.Italic = true;
						worksheet2.Cells[5, "L"] = "Resultado";
						((_Worksheet)worksheet2).get_Range((object)"L5", (object)Missing.Value).Font.Italic = true;
						worksheet2.Cells[5, "M"] = "Unidad";
						((_Worksheet)worksheet2).get_Range((object)"M5", (object)Missing.Value).Font.Italic = true;
						int num6 = 0;
						OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM ordenesL" + text4 + " WHERE " + text6 + text5 + " AND estado<> 'Eliminado'", oleDbConnection4);
						using (oleDbConnection4)
						{
							oleDbConnection4.Open();
							OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
							if (oleDbDataReader4.HasRows)
							{
								while (oleDbDataReader4.Read())
								{
									int num7 = Conversions.ToInteger(oleDbDataReader4["unico"]);
									int num8 = Class4.OrdenDe(ncorrel, num7);
									OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
									OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM peticionesL" + text4 + " WHERE unico= " + Conversions.ToString(num7) + " AND estado<> 'Eliminado'", oleDbConnection5);
									using (oleDbConnection5)
									{
										oleDbConnection5.Open();
										OleDbDataReader oleDbDataReader5 = oleDbCommand5.ExecuteReader();
										if (!oleDbDataReader5.HasRows)
										{
											continue;
										}
										while (oleDbDataReader5.Read())
										{
											bool flag = false;
											if (Operators.CompareString(text7, "", TextCompare: false) == 0)
											{
												flag = true;
											}
											else
											{
												OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
												OleDbCommand oleDbCommand6 = new OleDbCommand(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("SELECT codigo FROM examenesdefL WHERE " + text7, "codigo= '"), oleDbDataReader5["examen"]), "'")), oleDbConnection6);
												using (oleDbConnection6)
												{
													oleDbConnection6.Open();
													OleDbDataReader oleDbDataReader6 = oleDbCommand6.ExecuteReader();
													if (oleDbDataReader6.HasRows)
													{
														flag = true;
													}
												}
											}
											if (!flag)
											{
												continue;
											}
											worksheet2.Cells[6 + num6, "B"] = Class4.FechaLegible(oleDbDataReader4["fatencion"].ToString());
											worksheet2.Cells[6 + num6, "C"] = num8;
											OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand7 = new OleDbCommand("SELECT * FROM pacientesL WHERE id= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["idpaciente"])), oleDbConnection7);
											using (oleDbConnection7)
											{
												oleDbConnection7.Open();
												OleDbDataReader oleDbDataReader7 = oleDbCommand7.ExecuteReader();
												if (oleDbDataReader7.HasRows)
												{
													oleDbDataReader7.Read();
													worksheet2.Cells[6 + num6, "D"] = oleDbDataReader7["cedula"].ToString();
													worksheet2.Cells[6 + num6, "E"] = oleDbDataReader7["nombre"].ToString();
													worksheet2.Cells[6 + num6, "F"] = oleDbDataReader7["sexo"].ToString();
													if (Information.IsDate(oleDbDataReader7["fnacimiento"].ToString()))
													{
														worksheet2.Cells[6 + num6, "G"] = Class4.EdadActual(oleDbDataReader7["fnacimiento"].ToString());
													}
													else
													{
														worksheet2.Cells[6 + num6, "G"] = oleDbDataReader7["edad"].ToString();
													}
												}
											}
											worksheet2.Cells[6 + num6, "H"] = Class4.NombreDe("E1", oleDbDataReader4["elemento1"].ToString());
											worksheet2.Cells[6 + num6, "I"] = Class4.NombreDe("medico", oleDbDataReader4["elemento7"].ToString());
											string codigo2 = oleDbDataReader5["examen"].ToString();
											if (ExisteCodigo("examenesdefL", codigo2))
											{
												worksheet2.Cells[6 + num6, "J"] = Class4.NombreDe("P", codigo2, "compacto");
											}
											if (ExisteCodigo("insumosL", codigo2))
											{
												worksheet2.Cells[6 + num6, "J"] = Class4.NombreDe("I", codigo2, "compacto");
											}
											int num9 = Conversions.ToInteger(oleDbDataReader5["lineas"]);
											int num10 = 1;
											while (true)
											{
												int num11 = num10;
												int num12 = num9;
												if (num11 > num12)
												{
													break;
												}
												string text9 = Conversions.ToString(oleDbDataReader5[num10 + 16]);
												if (Operators.CompareString(Strings.Mid(text9, 1, 1), "1", TextCompare: false) == 0)
												{
													string text10 = NombreDe(Strings.Mid(text9, 3, 1), Strings.Mid(text9, 5, 15).Trim());
													string text11 = "";
													string text12 = "";
													int i;
													for (i = 17; (Operators.CompareString(Strings.Mid(text9, i, 1), "|", TextCompare: false) != 0) & (i < text9.Length); i++)
													{
														text11 += Strings.Mid(text9, i, 1);
													}
													for (i++; (Operators.CompareString(Strings.Mid(text9, i, 1), "|", TextCompare: false) != 0) & (i < text9.Length); i++)
													{
														text12 += Strings.Mid(text9, i, 1);
													}
													worksheet2.Cells[6 + num6, "K"] = text10;
													worksheet2.Cells[6 + num6, "L"] = text11;
													worksheet2.Cells[6 + num6, "M"] = text12;
													num6++;
												}
												num10++;
											}
											num += 10;
											if (num == 110)
											{
												num = 10;
											}
											TSPB.Value = num;
										}
									}
								}
							}
						}
						worksheet2.Cells[num6 + 7, "H"] = "Total";
						((_Worksheet)worksheet2).get_Range((object)("H" + (num6 + 7)), (object)Missing.Value).Font.Italic = true;
						((_Worksheet)worksheet2).get_Range((object)("I" + (num6 + 7)), (object)Missing.Value).Formula = "=suma(I6:I" + (num6 + 5) + ")";
						((_Worksheet)worksheet2).get_Range((object)("I" + (num6 + 7)), (object)Missing.Value).Font.Bold = true;
						worksheet2.Application.Visible = true;
						if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
						{
							worksheet2.SaveAs("c:\\nobel1.0\\informes\\resumen" + text3 + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
						}
						if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
						{
							worksheet2.SaveAs("c:\\neolab2.0\\informes\\resumen" + text3 + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
						}
					}
					if (Operators.CompareString(CBAtendidos.Text, "agrupado por", TextCompare: false) == 0)
					{
					}
					TSPB.Value = 0;
					BPrepararD.Enabled = true;
				}
				else
				{
					MessageBox.Show("el rango de fechas debe pertenecer al mismo mes", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					DTPDesdeDPA.Focus();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Preparar Resumen", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				BPrepararDPA.Enabled = true;
				TSPB.Value = 0;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BPrepararDPA_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBAlcance.Text, "Pacientes atendidos", TextCompare: false) == 0)
		{
			PrepararPacientesAtendidos();
		}
		if (Operators.CompareString(CBAlcance.Text, "Exámenes efectuados", TextCompare: false) == 0)
		{
			PrepararExamenesEfectuados();
		}
	}

	private void BGenerarDPA_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBAlcance.Text, "Pacientes atendidos", TextCompare: false) == 0)
		{
			GenerarPacientesAtendidos();
		}
		if (Operators.CompareString(CBAlcance.Text, "Exámenes efectuados", TextCompare: false) == 0)
		{
			GenerarExamenesEfectuados();
		}
	}

	private void BPrepararEPO_Click(object sender, EventArgs e)
	{
		PrepararPagosRecibidos();
	}

	private void BGenerarEPO_Click(object sender, EventArgs e)
	{
		GenerarPagosRecibidos();
	}

	private void BMesE_Click(object sender, EventArgs e)
	{
		DateTime value = Conversions.ToDate("01." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year));
		string text = default;
		if (DateAndTime.Now.Month == 2)
		{
			text = "28";
		}
		if ((DateAndTime.Now.Month == 4) | (DateAndTime.Now.Month == 6) | (DateAndTime.Now.Month == 9) | (DateAndTime.Now.Month == 11))
		{
			text = "30";
		}
		if ((DateAndTime.Now.Month == 1) | (DateAndTime.Now.Month == 3) | (DateAndTime.Now.Month == 5) | (DateAndTime.Now.Month == 7) | (DateAndTime.Now.Month == 8) | (DateAndTime.Now.Month == 10) | (DateAndTime.Now.Month == 12))
		{
			text = "31";
		}
		DateTime value2 = Conversions.ToDate(text + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year));
		DTPDesdeDPA.Value = value;
		DTPHastaDPA.Value = value2;
	}

	private void BMesP_Click(object sender, EventArgs e)
	{
		DateTime value = Conversions.ToDate("01." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year));
		string text = default;
		if (DateAndTime.Now.Month == 2)
		{
			text = "28";
		}
		if ((DateAndTime.Now.Month == 4) | (DateAndTime.Now.Month == 6) | (DateAndTime.Now.Month == 9) | (DateAndTime.Now.Month == 11))
		{
			text = "30";
		}
		if ((DateAndTime.Now.Month == 1) | (DateAndTime.Now.Month == 3) | (DateAndTime.Now.Month == 5) | (DateAndTime.Now.Month == 7) | (DateAndTime.Now.Month == 8) | (DateAndTime.Now.Month == 10) | (DateAndTime.Now.Month == 12))
		{
			text = "31";
		}
		DateTime value2 = Conversions.ToDate(text + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year));
		DTPDesdeEPO.Value = value;
		DTPHastaEPO.Value = value2;
	}

	private void BMesAE_Click(object sender, EventArgs e)
	{
		int num = DTPDesdeDPA.Value.Year;
		checked
		{
			int num2 = DTPDesdeDPA.Value.Month - 1;
			if (num2 == 0)
			{
				num2 = 12;
				num--;
			}
			DateTime value = Conversions.ToDate("01." + Strings.Format(num2, "00") + "." + Strings.Format(num));
			string text = default;
			if (num2 == 2)
			{
				text = "28";
			}
			if ((num2 == 4) | (num2 == 6) | (num2 == 9) | (num2 == 11))
			{
				text = "30";
			}
			if ((num2 == 1) | (num2 == 3) | (num2 == 5) | (num2 == 7) | (num2 == 8) | (num2 == 10) | (num2 == 12))
			{
				text = "31";
			}
			DateTime value2 = Conversions.ToDate(text + "." + Strings.Format(num2, "00") + "." + Strings.Format(num));
			DTPDesdeDPA.Value = value;
			DTPHastaDPA.Value = value2;
		}
	}

	private void BMesAP_Click(object sender, EventArgs e)
	{
		int num = DTPDesdeEPO.Value.Year;
		checked
		{
			int num2 = DTPDesdeEPO.Value.Month - 1;
			if (num2 == 0)
			{
				num2 = 12;
				num--;
			}
			DateTime value = Conversions.ToDate("01." + Strings.Format(num2, "00") + "." + Strings.Format(num));
			string text = default;
			if (num2 == 2)
			{
				text = "28";
			}
			if ((num2 == 4) | (num2 == 6) | (num2 == 9) | (num2 == 11))
			{
				text = "30";
			}
			if ((num2 == 1) | (num2 == 3) | (num2 == 5) | (num2 == 7) | (num2 == 8) | (num2 == 10) | (num2 == 12))
			{
				text = "31";
			}
			DateTime value2 = Conversions.ToDate(text + "." + Strings.Format(num2, "00") + "." + Strings.Format(num));
			DTPDesdeEPO.Value = value;
			DTPHastaEPO.Value = value2;
		}
	}

	private void BMesSE_Click(object sender, EventArgs e)
	{
		int num = DTPDesdeDPA.Value.Year;
		checked
		{
			int num2 = DTPDesdeDPA.Value.Month + 1;
			if (num2 == 13)
			{
				num2 = 1;
				num++;
			}
			DateTime value = Conversions.ToDate("01." + Strings.Format(num2, "00") + "." + Strings.Format(num));
			string text = default;
			if (num2 == 2)
			{
				text = "28";
			}
			if ((num2 == 4) | (num2 == 6) | (num2 == 9) | (num2 == 11))
			{
				text = "30";
			}
			if ((num2 == 1) | (num2 == 3) | (num2 == 5) | (num2 == 7) | (num2 == 8) | (num2 == 10) | (num2 == 12))
			{
				text = "31";
			}
			DateTime value2 = Conversions.ToDate(text + "." + Strings.Format(num2, "00") + "." + Strings.Format(num));
			DTPDesdeDPA.Value = value;
			DTPHastaDPA.Value = value2;
		}
	}

	private void BMesSP_Click(object sender, EventArgs e)
	{
		int num = DTPDesdeEPO.Value.Year;
		checked
		{
			int num2 = DTPDesdeEPO.Value.Month + 1;
			if (num2 == 13)
			{
				num2 = 1;
				num++;
			}
			DateTime value = Conversions.ToDate("01." + Strings.Format(num2, "00") + "." + Strings.Format(num));
			string text = default;
			if (num2 == 2)
			{
				text = "28";
			}
			if ((num2 == 4) | (num2 == 6) | (num2 == 9) | (num2 == 11))
			{
				text = "30";
			}
			if ((num2 == 1) | (num2 == 3) | (num2 == 5) | (num2 == 7) | (num2 == 8) | (num2 == 10) | (num2 == 12))
			{
				text = "31";
			}
			DateTime value2 = Conversions.ToDate(text + "." + Strings.Format(num2, "00") + "." + Strings.Format(num));
			DTPDesdeEPO.Value = value;
			DTPHastaEPO.Value = value2;
		}
	}

	private void BModificarDPA_Click(object sender, EventArgs e)
	{
		if (preparado)
		{
			BModificarDPA.Visible = false;
			BAceptarDPA.Visible = true;
			BCancelarDPA.Visible = true;
			BMesE.Enabled = false;
			BMesAE.Enabled = false;
			BMesSE.Enabled = false;
			BPrepararDPA.Enabled = false;
			BGenerarDPA.Enabled = false;
			DGVPrefijados1.Enabled = false;
			DGVSeleccionDPA.ReadOnly = false;
			DGVSeleccionDPA.SelectionMode = DataGridViewSelectionMode.CellSelect;
		}
	}

	private void BAceptarDPA_Click(object sender, EventArgs e)
	{
		int num = 0;
		checked
		{
			int num2 = DGVSeleccionDPA.Rows.Count - 1;
			int num3 = 0;
			string[] array = default;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				int num6 = Conversions.ToInteger(DGVSeleccionDPA.Rows[num3].Cells[18].Value);
				string text = Conversions.ToString(DGVSeleccionDPA.Rows[num3].Cells[19].Value);
				int num7 = 0;
				int num8 = 0;
				if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num3].Cells[12].Value)))
				{
					num7 = Conversions.ToInteger(DGVSeleccionDPA.Rows[num3].Cells[12].Value);
				}
				if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num3].Cells[13].Value)))
				{
					num8 = Conversions.ToInteger(DGVSeleccionDPA.Rows[num3].Cells[13].Value);
				}
				string str = FormaDe(Conversions.ToString(DGVSeleccionDPA.Rows[num3].Cells[14].Value));
				str = Strings.Mid(str, 1, 5);
				string str2 = PrestadorDe(Conversions.ToString(DGVSeleccionDPA.Rows[num3].Cells[15].Value));
				str2 = Strings.Mid(str2, 1, 5);
				string text2 = Conversions.ToString(DGVSeleccionDPA.Rows[num3].Cells[16].Value);
				int num9 = 0;
				if (Information.IsDate(RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num3].Cells[17].Value)))
				{
					num9 = Conversions.ToInteger(Strings.Mid(DGVSeleccionDPA.Rows[num3].Cells[17].Value.ToString(), 7, 4)) * 10000 + Conversions.ToInteger(Strings.Mid(DGVSeleccionDPA.Rows[num3].Cells[17].Value.ToString(), 4, 2)) * 100 + Conversions.ToInteger(Strings.Mid(DGVSeleccionDPA.Rows[num3].Cells[17].Value.ToString(), 1, 2));
				}
				int num10 = Conversions.ToInteger(DGVSeleccionDPA.Rows[num3].Cells[20].Value);
				array = (string[])Utils.CopyArray(array, new string[num + 1]);
				array[num] = "UPDATE peticionesL" + text + " SET costo= " + Conversions.ToString(num7) + ", pago= " + Conversions.ToString(num8) + ", forma= '" + str + "', prestador= '" + str2 + "', documento= '" + text2 + "', fpago= " + Conversions.ToString(num9) + " WHERE unico= " + Conversions.ToString(num6) + " AND linea= " + Conversions.ToString(num10);
				num++;
				num3++;
			}
			if (num > 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				oleDbConnection.Open();
				int num11 = num - 1;
				int num12 = 0;
				while (true)
				{
					int num13 = num12;
					int num5 = num11;
					if (num13 > num5)
					{
						break;
					}
					OleDbCommand oleDbCommand = new OleDbCommand(array[num12], oleDbConnection);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					num12++;
				}
				oleDbConnection.Close();
			}
			BModificarDPA.Visible = true;
			BAceptarDPA.Visible = false;
			BCancelarDPA.Visible = false;
			BMesE.Enabled = true;
			BMesAE.Enabled = true;
			BMesSE.Enabled = true;
			BPrepararDPA.Enabled = true;
			BGenerarDPA.Enabled = true;
			DGVPrefijados1.Enabled = true;
			DGVSeleccionDPA.ReadOnly = true;
			DGVSeleccionDPA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		}
	}

	private void BCancelarDPA_Click(object sender, EventArgs e)
	{
		BModificarDPA.Visible = true;
		BAceptarDPA.Visible = false;
		BCancelarDPA.Visible = false;
		BMesE.Enabled = true;
		BMesAE.Enabled = true;
		BMesSE.Enabled = true;
		BPrepararDPA.Enabled = true;
		BGenerarDPA.Enabled = true;
		DGVPrefijados1.Enabled = true;
		DGVSeleccionDPA.ReadOnly = true;
		PrepararPacientesAtendidos();
	}

	private void BConfigurar_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_FormatoEG2.ShowDialog();
	}

	public void LeerElementos()
	{
		proceso = true;
		CBEElemento1.Items.Clear();
		CBEElemento1.Items.Add("");
		CBEElemento2.Items.Clear();
		CBEElemento2.Items.Add("");
		CBEElemento3.Items.Clear();
		CBEElemento3.Items.Add("");
		CBEElemento4.Items.Clear();
		CBEElemento4.Items.Add("");
		CBEElemento5.Items.Clear();
		CBEElemento5.Items.Add("");
		CBPElemento1.Items.Clear();
		CBPElemento1.Items.Add("");
		CBPElemento2.Items.Clear();
		CBPElemento2.Items.Add("");
		CBPElemento3.Items.Clear();
		CBPElemento3.Items.Add("");
		CBEElemento1.Items.Add("Agrupación");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero=1 OR numero=2 OR numero=3 OR numero=5 OR numero=6 OR numero=7 OR numero=8 OR numero=9 OR numero=10 ORDER BY numero", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBEElemento1.Items.Add(oleDbDataReader["nombre"].ToString());
					CBEElemento2.Items.Add(oleDbDataReader["nombre"].ToString());
					CBEElemento3.Items.Add(oleDbDataReader["nombre"].ToString());
					CBEElemento4.Items.Add(oleDbDataReader["nombre"].ToString());
					CBEElemento5.Items.Add(oleDbDataReader["nombre"].ToString());
					CBPElemento1.Items.Add(oleDbDataReader["nombre"].ToString());
					CBPElemento2.Items.Add(oleDbDataReader["nombre"].ToString());
					CBPElemento3.Items.Add(oleDbDataReader["nombre"].ToString());
				}
			}
		}
		CBEElemento1.Items.Add("Prestación");
		proceso = false;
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
			}
		}
	}

	public void LeerPrefijados()
	{
		DGVPrefijados1.Rows.Clear();
		int num = 1;
		int num2;
		int num3;
		do
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM programacionesL WHERE codigo= 'VD" + num + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					DGVPrefijados1.Rows.Add(num.ToString(), oleDbDataReader["item50"].ToString(), "Actualizar", "-");
				}
				else
				{
					DGVPrefijados1.Rows.Add(num.ToString(), "", "Actualizar", "-");
				}
			}
			num = checked(num + 1);
			num2 = num;
			num3 = 25;
		}
		while (num2 <= num3);
	}

	public void FijarColumnasPre()
	{
		DataGridView dGVPrefijados = DGVPrefijados1;
		dGVPrefijados.Columns.Clear();
		dGVPrefijados.Columns.Add("#", "#");
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "=";
		dataGridViewButtonColumn.HeaderText = "";
		dGVPrefijados.Columns.Add(dataGridViewButtonColumn);
		DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn2.Name = "+";
		dataGridViewButtonColumn2.HeaderText = "";
		dGVPrefijados.Columns.Add(dataGridViewButtonColumn2);
		DataGridViewButtonColumn dataGridViewButtonColumn3 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn3.Name = "-";
		dataGridViewButtonColumn3.HeaderText = "-";
		dGVPrefijados.Columns.Add(dataGridViewButtonColumn3);
		dGVPrefijados.Columns.Add("", "");
		dGVPrefijados.Columns[0].ReadOnly = true;
		dGVPrefijados.Columns[0].Width = 25;
		dGVPrefijados.Columns[1].Width = 155;
		dGVPrefijados.Columns[2].Width = 80;
		dGVPrefijados.Columns[3].Width = 25;
		dGVPrefijados.Columns[4].Width = 18;
		dGVPrefijados.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVPrefijados = null;
	}

	public void FijarColumnas(int col)
	{
		DataGridView dGVSeleccionDPA = DGVSeleccionDPA;
		dGVSeleccionDPA.Columns.Clear();
		dGVSeleccionDPA.Columns.Add("examen", "examen");
		dGVSeleccionDPA.Columns.Add("nombre", "nombre");
		if (col == 3)
		{
			dGVSeleccionDPA.Columns.Add("cantidad", "cantidad");
		}
		if (col == 4)
		{
			dGVSeleccionDPA.Columns.Add(CBEElemento1.Text, CBEElemento1.Text);
			dGVSeleccionDPA.Columns.Add("cantidad", "cantidad");
		}
		dGVSeleccionDPA = null;
	}

	public void CompletarColumnas(int grilla)
	{
		if (grilla == 1)
		{
			DataGridView dGVSeleccionDPA = DGVSeleccionDPA;
			dGVSeleccionDPA.Columns[0].Width = 80;
			dGVSeleccionDPA.Columns[1].Width = 70;
			dGVSeleccionDPA.Columns[2].Width = 90;
			dGVSeleccionDPA.Columns[3].Width = 170;
			dGVSeleccionDPA.Columns[4].Visible = false;
			dGVSeleccionDPA.Columns[5].Visible = false;
			dGVSeleccionDPA.Columns[6].Visible = false;
			dGVSeleccionDPA.Columns[7].Width = 70;
			dGVSeleccionDPA.Columns[8].Visible = false;
			dGVSeleccionDPA.Columns[9].Visible = false;
			dGVSeleccionDPA.Columns[10].Visible = false;
			dGVSeleccionDPA.Columns[11].Width = 60;
			dGVSeleccionDPA.Columns[12].Width = 60;
			dGVSeleccionDPA.Columns[13].Width = 60;
			dGVSeleccionDPA.Columns[14].Width = 70;
			dGVSeleccionDPA.Columns[15].Width = 80;
			dGVSeleccionDPA.Columns[16].Width = 82;
			dGVSeleccionDPA.Columns[17].Visible = false;
			dGVSeleccionDPA.Columns[18].Visible = false;
			dGVSeleccionDPA.Columns[19].Visible = false;
			dGVSeleccionDPA.Columns[20].Visible = false;
			dGVSeleccionDPA.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
			dGVSeleccionDPA = null;
		}
		if (grilla == 3)
		{
			DataGridView dGVSeleccionEPO = DGVSeleccionEPO;
			dGVSeleccionEPO.Columns[0].Width = 80;
			dGVSeleccionEPO.Columns[1].Width = 70;
			dGVSeleccionEPO.Columns[2].Width = 90;
			dGVSeleccionEPO.Columns[3].Width = 170;
			dGVSeleccionEPO.Columns[4].Visible = false;
			dGVSeleccionEPO.Columns[5].Visible = false;
			dGVSeleccionEPO.Columns[6].Visible = false;
			dGVSeleccionEPO.Columns[7].Width = 70;
			dGVSeleccionEPO.Columns[8].Visible = false;
			dGVSeleccionEPO.Columns[9].Visible = false;
			dGVSeleccionEPO.Columns[10].Visible = false;
			dGVSeleccionEPO.Columns[11].Width = 60;
			dGVSeleccionEPO.Columns[12].Width = 60;
			dGVSeleccionEPO.Columns[13].Width = 60;
			dGVSeleccionEPO.Columns[14].Width = 70;
			dGVSeleccionEPO.Columns[15].Width = 80;
			dGVSeleccionEPO.Columns[16].Width = 82;
			dGVSeleccionEPO.Columns[17].Visible = false;
			dGVSeleccionEPO.Columns[18].Visible = false;
			dGVSeleccionEPO.Columns[19].Visible = false;
			dGVSeleccionEPO.Columns[20].Visible = false;
			dGVSeleccionEPO.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
			dGVSeleccionEPO = null;
		}
	}

	public void PrepararPacientesAtendidos()
	{
		try
		{
			BPrepararDPA.Enabled = false;
			Panel panelDPA = PanelDPA;
			Size size = new Size(968, 620);
			panelDPA.Size = size;
			Panel panelDPA2 = PanelDPA;
			System.Drawing.Point location = new System.Drawing.Point(18, 43);
			panelDPA2.Location = location;
			PanelFdP.Visible = false;
			LFdP.Visible = false;
			PanelEPO.Visible = false;
			LEpo.Visible = false;
			CBFecha.Text = "Fecha de Atención";
			int num = 0;
			if (Operators.CompareString(CBEElemento1.Text, CBEElemento2.Text, TextCompare: false) == 0)
			{
				LE2.Text = "o";
			}
			else
			{
				LE2.Text = "y";
			}
			if (Operators.CompareString(CBEElemento2.Text, CBEElemento3.Text, TextCompare: false) == 0)
			{
				LE3.Text = "o";
			}
			else
			{
				LE3.Text = "y";
			}
			if (Operators.CompareString(CBEElemento3.Text, CBEElemento4.Text, TextCompare: false) == 0)
			{
				LE4.Text = "o";
			}
			else
			{
				LE4.Text = "y";
			}
			if (Operators.CompareString(CBEElemento4.Text, CBEElemento5.Text, TextCompare: false) == 0)
			{
				LE5.Text = "o";
			}
			else
			{
				LE5.Text = "y";
			}
			if (Operators.CompareString(CBEElemento2.Text, "", TextCompare: false) == 0)
			{
				LE2.Text = "";
			}
			if (Operators.CompareString(CBEElemento3.Text, "", TextCompare: false) == 0)
			{
				LE3.Text = "";
			}
			if (Operators.CompareString(CBEElemento4.Text, "", TextCompare: false) == 0)
			{
				LE4.Text = "";
			}
			if (Operators.CompareString(CBEElemento5.Text, "", TextCompare: false) == 0)
			{
				LE5.Text = "";
			}
			string text = "";
			if (Operators.CompareString(CBEElemento1.Text, "Agrupación", TextCompare: false) == 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT contenido FROM agrupacionesL WHERE nombre= '" + CBEContenido1.Text + "'", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						oleDbDataReader.Read();
						text = oleDbDataReader["contenido"].ToString();
					}
				}
			}
			DateTime value = DTPDesdeDPA.Value;
			DateTime value2 = DTPHastaDPA.Value;
			desde = Strings.Format(DTPDesdeDPA.Value.Day, "00") + "." + Strings.Format(DTPDesdeDPA.Value.Month, "00") + "." + DTPDesdeDPA.Value.Year;
			hasta = Strings.Format(DTPHastaDPA.Value.Day, "00") + "." + Strings.Format(DTPHastaDPA.Value.Month, "00") + "." + DTPHastaDPA.Value.Year;
			reg = 0;
			alcance = "";
			string text2 = "ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
			string text3 = "";
			string text4 = "";
			string text5 = ((Operators.CompareString(ncorrel, "unico", TextCompare: false) != 0) ? ncorrel : "interno");
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text2 + " GROUP BY tabla ORDER BY tabla", oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					string text6 = "";
					while (oleDbDataReader2.Read())
					{
						if (Operators.CompareString(text6, "", TextCompare: false) != 0)
						{
							text6 += " UNION ";
						}
						text3 = "";
						text4 = "";
						string text7 = oleDbDataReader2["tabla"].ToString();
						if (Operators.CompareString(CBAtendidos.Text, "sin distinción", TextCompare: false) == 0)
						{
							alcance = "";
						}
						if (Operators.CompareString(CBAtendidos.Text, "agrupado por", TextCompare: false) == 0)
						{
						}
						if (Operators.CompareString(CBAtendidos.Text, "solamente de", TextCompare: false) == 0)
						{
							alcance = "solamente de ";
							if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) != 0)
							{
								if (Operators.CompareString(CBEElemento1.Text, "Agrupación", TextCompare: false) == 0)
								{
									text4 = " AND (";
									int length = text.Length;
									int num2 = 1;
									while (true)
									{
										int num3 = num2;
										int num4 = length;
										if (num3 > num4)
										{
											break;
										}
										if (num2 > 1)
										{
											text4 += " OR ";
										}
										text4 = text4 + "ordenesL" + text7 + ".elemento1= '" + Strings.Mid(text, num2, 5).Trim() + "'";
										num2 = checked(num2 + 5);
									}
									text4 += ") ";
								}
								else
								{
									string text8 = ((Operators.CompareString(LE2.Text, "o", TextCompare: false) != 0) ? "" : "(");
									int num5 = NumeroDe(CBEElemento1.Text);
									if ((num5 == 1) | ((num5 >= 5) & (num5 <= 10)))
									{
										text4 = text4 + " AND " + text8 + "ordenesL" + text7 + ".elemento" + Conversions.ToString(num5) + "= '" + CodigoDe(num5, CBEContenido1.Text) + "' ";
									}
									else
									{
										if (num5 == 2)
										{
											text3 = text3 + " AND " + text8 + "examenesdefL.seccion= '" + CodigoDe(num5, CBEContenido1.Text) + "' ";
										}
										if (num5 == 3)
										{
											text3 = text3 + " AND " + text8 + "examenesdefL.subseccion= '" + CodigoDe(num5, CBEContenido1.Text) + "' ";
										}
										if (num5 == 39)
										{
											text3 = text3 + " AND " + text8 + "peticionesL" + text7 + ".examen= '" + CodigoDe(num5, CBEContenido1.Text) + "' ";
										}
									}
								}
								alcance = alcance + CBEElemento1.Text + " " + CBEContenido1.Text;
							}
							if (Operators.CompareString(CBEElemento2.Text, "", TextCompare: false) != 0)
							{
								string text8 = ((!((Operators.CompareString(LE3.Text, "o", TextCompare: false) == 0) & (Operators.CompareString(LE2.Text, "y", TextCompare: false) == 0))) ? "" : "(");
								string text9 = ((Operators.CompareString(LE2.Text, "y", TextCompare: false) != 0) ? " OR " : " AND ");
								int num5 = NumeroDe(CBEElemento2.Text);
								if ((num5 == 1) | ((num5 >= 5) & (num5 <= 10)))
								{
									text4 = text4 + text9 + text8 + "ordenesL" + text7 + ".elemento" + Conversions.ToString(num5) + "= '" + CodigoDe(num5, CBEContenido2.Text) + "' ";
								}
								else
								{
									if (num5 == 2)
									{
										text3 = text3 + text9 + text8 + "examenesdefL.seccion= '" + CodigoDe(num5, CBEContenido2.Text) + "' ";
									}
									if (num5 == 3)
									{
										text3 = text3 + text9 + text8 + "examenesdefL.subseccion= '" + CodigoDe(num5, CBEContenido2.Text) + "' ";
									}
								}
								if ((Operators.CompareString(LE2.Text, "o", TextCompare: false) == 0) & ((Operators.CompareString(LE3.Text, "y", TextCompare: false) == 0) | (Operators.CompareString(LE3.Text, "", TextCompare: false) == 0)))
								{
									text4 += ") ";
								}
								if (alcance.Length > 13)
								{
									alcance = alcance + " " + LE2.Text + " ";
								}
								alcance = alcance + CBEElemento2.Text + " " + CBEContenido2.Text;
							}
							if (Operators.CompareString(CBEElemento3.Text, "", TextCompare: false) != 0)
							{
								string text8 = ((!((Operators.CompareString(LE4.Text, "o", TextCompare: false) == 0) & (Operators.CompareString(LE3.Text, "y", TextCompare: false) == 0))) ? "" : "(");
								string text9 = ((Operators.CompareString(LE3.Text, "y", TextCompare: false) != 0) ? " OR " : " AND ");
								int num5 = NumeroDe(CBEElemento3.Text);
								if ((num5 == 1) | ((num5 >= 5) & (num5 <= 10)))
								{
									text4 = text4 + text9 + text8 + "ordenesL" + text7 + ".elemento" + Conversions.ToString(num5) + "= '" + CodigoDe(num5, CBEContenido3.Text) + "' ";
								}
								else
								{
									if (num5 == 2)
									{
										text3 = text3 + text9 + text8 + "examenesdefL.seccion= '" + CodigoDe(num5, CBEContenido3.Text) + "' ";
									}
									if (num5 == 3)
									{
										text3 = text3 + text9 + text8 + "examenesdefL.subseccion= '" + CodigoDe(num5, CBEContenido3.Text) + "' ";
									}
								}
								if ((Operators.CompareString(LE3.Text, "o", TextCompare: false) == 0) & ((Operators.CompareString(LE4.Text, "y", TextCompare: false) == 0) | (Operators.CompareString(LE4.Text, "", TextCompare: false) == 0)))
								{
									text4 += ") ";
								}
								if (alcance.Length > 13)
								{
									alcance = alcance + " " + LE3.Text + " ";
								}
								alcance = alcance + CBEElemento3.Text + " " + CBEContenido3.Text;
							}
							if (Operators.CompareString(CBEElemento4.Text, "", TextCompare: false) != 0)
							{
								string text8 = ((!((Operators.CompareString(LE5.Text, "o", TextCompare: false) == 0) & (Operators.CompareString(LE4.Text, "y", TextCompare: false) == 0))) ? "" : "(");
								string text9 = ((Operators.CompareString(LE4.Text, "y", TextCompare: false) != 0) ? " OR " : " AND ");
								int num5 = NumeroDe(CBEElemento4.Text);
								if ((num5 == 1) | ((num5 >= 5) & (num5 <= 10)))
								{
									text4 = text4 + text9 + text8 + "ordenesL" + text7 + ".elemento" + Conversions.ToString(num5) + "= '" + CodigoDe(num5, CBEContenido4.Text) + "' ";
								}
								else
								{
									if (num5 == 2)
									{
										text3 = text3 + text9 + text8 + "examenesdefL.seccion= '" + CodigoDe(num5, CBEContenido4.Text) + "' ";
									}
									if (num5 == 3)
									{
										text3 = text3 + text9 + text8 + "examenesdefL.subseccion= '" + CodigoDe(num5, CBEContenido4.Text) + "' ";
									}
								}
								if ((Operators.CompareString(LE4.Text, "o", TextCompare: false) == 0) & ((Operators.CompareString(LE5.Text, "y", TextCompare: false) == 0) | (Operators.CompareString(LE5.Text, "", TextCompare: false) == 0)))
								{
									text5 += ") ";
								}
								if (alcance.Length > 13)
								{
									alcance = alcance + " " + LE4.Text + " ";
								}
								alcance = alcance + CBEElemento4.Text + " " + CBEContenido4.Text;
							}
							if (Operators.CompareString(CBEElemento5.Text, "", TextCompare: false) != 0)
							{
								string text9 = ((Operators.CompareString(LE5.Text, "y", TextCompare: false) != 0) ? " OR " : " AND ");
								int num5 = NumeroDe(CBEElemento5.Text);
								if ((num5 == 1) | ((num5 >= 5) & (num5 <= 10)))
								{
									text4 = text4 + text9 + "ordenesL" + text7 + ".elemento" + Conversions.ToString(num5) + "= '" + CodigoDe(num5, CBEContenido5.Text) + "' ";
								}
								else
								{
									if (num5 == 2)
									{
										text3 = text3 + text9 + "examenesdefL.seccion= '" + CodigoDe(num5, CBEContenido5.Text) + "' ";
									}
									if (num5 == 3)
									{
										text3 = text3 + text9 + "examenesdefL.subseccion= '" + CodigoDe(num5, CBEContenido5.Text) + "' ";
									}
								}
								if (Operators.CompareString(LE5.Text, "o", TextCompare: false) == 0)
								{
									text4 += ") ";
								}
								if (alcance.Length > 13)
								{
									alcance = alcance + " " + LE5.Text + " ";
								}
								alcance = alcance + CBEElemento5.Text + " " + CBEContenido5.Text;
							}
						}
						string text10 = " AND peticionesL" + text7 + ".estado<> 'Eliminado'";
						text6 = text6 + "SELECT ordenesL" + text7 + ".fecha AS Fecha, ordenesL." + text5 + " AS Orden, pacientesL.cedula AS cedula, pacientesL.nombre AS Paciente, pacientesL.sexo AS sexo, pacientesL.fnacimiento AS FNac, pacientesL.edad AS edad, ordenesL" + text7 + ".cuenta AS Id, ";
						text6 = text6 + "ordenesL" + text7 + ".elemento1 AS procedencia, ordenesL" + text7 + ".elemento6 AS prevision, ordenesL" + text7 + ".elemento7 AS medico, ";
						text6 = text6 + "peticionesL" + text7 + ".examen AS Examen, ";
						text6 = text6 + "peticionesL" + text7 + ".costo AS Costo, peticionesL" + text7 + ".pago AS Pago, ";
						text6 = text6 + "peticionesL" + text7 + ".forma AS Forma, peticionesL" + text7 + ".prestador AS Prestador, ";
						text6 = text6 + "peticionesL" + text7 + ".documento AS Documento, peticionesL" + text7 + ".fpago AS FPago, ordenesL.unico, ordenesL.tabla, peticionesL" + text7 + ".linea, ordenesL" + text7 + ".elemento10 AS diagnostico FROM peticionesL" + text7 + " ";
						text6 = text6 + "INNER JOIN ordenesL ON peticionesL" + text7 + ".unico= ordenesL.unico ";
						text6 = text6 + "INNER JOIN ordenesL" + text7 + " ON peticionesL" + text7 + ".unico= ordenesL" + text7 + ".unico ";
						text6 = text6 + "INNER JOIN examenesdefL ON peticionesL" + text7 + ".examen= examenesdefL.codigo ";
						text6 = text6 + "INNER JOIN pacientesL ON ordenesL" + text7 + ".idpaciente= pacientesL.id ";
						text6 = text6 + "WHERE " + text2 + text3 + text4 + text10;
					}
					text6 = ((!((Operators.CompareString(ncorrel, "gdiario", TextCompare: false) == 0) | (Operators.CompareString(ncorrel, "diario", TextCompare: false) == 0))) ? (text6 + " ORDER BY ordenesL." + text5) : (text6 + " ORDER BY ordenesL.unico, ordenesL." + text5));
					using (OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab))
					{
						oleDbConnection3.Open();
						OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text6, oleDbConnection3);
						System.Data.DataTable dataTable = new System.Data.DataTable();
						oleDbDataAdapter.Fill(dataTable);
						BindingSourceSel.DataSource = dataTable;
						DGVSeleccionDPA.Columns.Clear();
						DGVSeleccionDPA.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
						reg = BindingSourceSel.Count;
						CompletarColumnas(1);
					}
					preparado = true;
				}
				else
				{
					System.Data.DataTable dataSource = new System.Data.DataTable();
					BindingSourceSel.DataSource = dataSource;
					DGVSeleccionDPA.Columns.Clear();
					DGVSeleccionDPA.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
					reg = BindingSourceSel.Count;
				}
			}
			BPrepararDPA.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Preparar Resumen", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			BPrepararDPA.Enabled = true;
			TSPB.Value = 0;
			ProjectData.ClearProjectError();
		}
	}

	public void PrepararExamenesEfectuados()
	{
		try
		{
			int num = 3;
			if (Operators.CompareString(CBAtendidos.Text, "agrupado por", TextCompare: false) == 0)
			{
				if (Operators.CompareString(CBEElemento1.Text, CBEElemento2.Text, TextCompare: false) == 0)
				{
					CBEElemento2.Text = "";
				}
				if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) == 0)
				{
					CBEElemento1.Text = CBEElemento2.Text;
					CBEElemento2.Text = "";
				}
				if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) == 0)
				{
					return;
				}
				num = 4;
			}
			BPrepararDPA.Enabled = false;
			Panel panelDPA = PanelDPA;
			Size size = new Size(968, 620);
			panelDPA.Size = size;
			Panel panelDPA2 = PanelDPA;
			System.Drawing.Point location = new System.Drawing.Point(18, 43);
			panelDPA2.Location = location;
			Panel panelFdP = PanelFdP;
			size = new Size(968, 128);
			panelFdP.Size = size;
			Panel panelFdP2 = PanelFdP;
			location = new System.Drawing.Point(18, 378);
			panelFdP2.Location = location;
			System.Windows.Forms.Label lFdP = LFdP;
			location = new System.Drawing.Point(45, 370);
			lFdP.Location = location;
			Panel panelEPO = PanelEPO;
			size = new Size(968, 128);
			panelEPO.Size = size;
			Panel panelEPO2 = PanelEPO;
			location = new System.Drawing.Point(18, 529);
			panelEPO2.Location = location;
			if (Operators.CompareString(CBEElemento1.Text, CBEElemento2.Text, TextCompare: false) == 0)
			{
				LE2.Text = "o";
			}
			else
			{
				LE2.Text = "y";
			}
			if (Operators.CompareString(CBEElemento2.Text, CBEElemento3.Text, TextCompare: false) == 0)
			{
				LE3.Text = "o";
			}
			else
			{
				LE3.Text = "y";
			}
			if (Operators.CompareString(CBEElemento3.Text, CBEElemento4.Text, TextCompare: false) == 0)
			{
				LE4.Text = "o";
			}
			else
			{
				LE4.Text = "y";
			}
			if (Operators.CompareString(CBEElemento4.Text, CBEElemento5.Text, TextCompare: false) == 0)
			{
				LE5.Text = "o";
			}
			else
			{
				LE5.Text = "y";
			}
			if (Operators.CompareString(CBEElemento2.Text, "", TextCompare: false) == 0)
			{
				LE2.Text = "";
			}
			if (Operators.CompareString(CBEElemento3.Text, "", TextCompare: false) == 0)
			{
				LE3.Text = "";
			}
			if (Operators.CompareString(CBEElemento4.Text, "", TextCompare: false) == 0)
			{
				LE4.Text = "";
			}
			if (Operators.CompareString(CBEElemento5.Text, "", TextCompare: false) == 0)
			{
				LE5.Text = "";
			}
			DateTime value = DTPDesdeDPA.Value;
			DateTime value2 = DTPHastaDPA.Value;
			desde = Strings.Format(DTPDesdeDPA.Value.Day, "00") + "." + Strings.Format(DTPDesdeDPA.Value.Month, "00") + "." + DTPDesdeDPA.Value.Year;
			hasta = Strings.Format(DTPHastaDPA.Value.Day, "00") + "." + Strings.Format(DTPHastaDPA.Value.Month, "00") + "." + DTPHastaDPA.Value.Year;
			string text = "ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
			reg = 0;
			alcance = "";
			string text11 = default;
			if ((value.Month == value2.Month) & (value.Year == value2.Year))
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text + " GROUP BY tabla ORDER BY tabla", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						string text2 = "";
						string text3 = "";
						while (oleDbDataReader.Read())
						{
							if (Operators.CompareString(text2, "", TextCompare: false) != 0)
							{
								text2 += " UNION ";
							}
							if (Operators.CompareString(text3, "", TextCompare: false) != 0)
							{
								text3 += " UNION ";
							}
							string text4 = "";
							string text5 = "";
							string text6 = "";
							string text7 = "";
							string text8 = oleDbDataReader["tabla"].ToString();
							if (Operators.CompareString(CBAtendidos.Text, "sin distinción", TextCompare: false) == 0)
							{
								alcance = "";
							}
							if (Operators.CompareString(CBAtendidos.Text, "solamente de", TextCompare: false) == 0)
							{
								alcance = "solamente de ";
								if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) != 0)
								{
									string text9 = ((Operators.CompareString(LE2.Text, "o", TextCompare: false) != 0) ? "" : "(");
									int num2 = NumeroDe(CBEElemento1.Text);
									if ((num2 == 1) | ((num2 >= 5) & (num2 <= 10)))
									{
										text4 = text4 + " AND " + text9 + "ordenesL" + text8 + ".elemento" + Conversions.ToString(num2) + "= '" + CodigoDe(num2, CBEContenido1.Text) + "' ";
									}
									else
									{
										if (num2 == 2)
										{
											text5 = text5 + " AND " + text9 + "examenesdefL.seccion= '" + CodigoDe(num2, CBEContenido1.Text) + "' ";
										}
										if (num2 == 3)
										{
											text5 = text5 + " AND " + text9 + "examenesdefL.subseccion= '" + CodigoDe(num2, CBEContenido1.Text) + "' ";
										}
										if (num2 == 39)
										{
											text5 = text5 + " AND " + text9 + "peticionesL" + text8 + ".examen= '" + CodigoDe(num2, CBEContenido1.Text) + "' ";
										}
									}
									alcance = alcance + CBEElemento1.Text + " " + CBEContenido1.Text;
								}
								if (Operators.CompareString(CBEElemento2.Text, "", TextCompare: false) != 0)
								{
									string text9 = ((!((Operators.CompareString(LE3.Text, "o", TextCompare: false) == 0) & (Operators.CompareString(LE2.Text, "y", TextCompare: false) == 0))) ? "" : "(");
									string text10 = ((Operators.CompareString(LE2.Text, "y", TextCompare: false) != 0) ? " OR " : " AND ");
									int num2 = NumeroDe(CBEElemento2.Text);
									if ((num2 == 1) | ((num2 >= 5) & (num2 <= 10)))
									{
										text4 = text4 + text10 + text9 + "ordenesL" + text8 + ".elemento" + Conversions.ToString(num2) + "= '" + CodigoDe(num2, CBEContenido2.Text) + "' ";
									}
									else
									{
										if (num2 == 2)
										{
											text5 = text5 + text10 + text9 + "examenesdefL.seccion= '" + CodigoDe(num2, CBEContenido2.Text) + "' ";
										}
										if (num2 == 3)
										{
											text5 = text5 + text10 + text9 + "examenesdefL.subseccion= '" + CodigoDe(num2, CBEContenido2.Text) + "' ";
										}
									}
									if ((Operators.CompareString(LE2.Text, "o", TextCompare: false) == 0) & ((Operators.CompareString(LE3.Text, "y", TextCompare: false) == 0) | (Operators.CompareString(LE3.Text, "", TextCompare: false) == 0)))
									{
										text4 += ") ";
									}
									if (alcance.Length > 13)
									{
										alcance += " y ";
									}
									alcance = alcance + CBEElemento2.Text + " " + CBEContenido2.Text;
								}
								if (Operators.CompareString(CBEElemento3.Text, "", TextCompare: false) != 0)
								{
									string text9 = ((!((Operators.CompareString(LE4.Text, "o", TextCompare: false) == 0) & (Operators.CompareString(LE3.Text, "y", TextCompare: false) == 0))) ? "" : "(");
									string text10 = ((Operators.CompareString(LE3.Text, "y", TextCompare: false) != 0) ? " OR " : " AND ");
									int num2 = NumeroDe(CBEElemento3.Text);
									if ((num2 == 1) | ((num2 >= 5) & (num2 <= 10)))
									{
										text4 = text4 + text10 + text9 + "ordenesL" + text8 + ".elemento" + Conversions.ToString(num2) + "= '" + CodigoDe(num2, CBEContenido3.Text) + "' ";
									}
									else
									{
										if (num2 == 2)
										{
											text5 = text5 + text10 + text9 + "examenesdefL.seccion= '" + CodigoDe(num2, CBEContenido3.Text) + "' ";
										}
										if (num2 == 3)
										{
											text5 = text5 + text10 + text9 + "examenesdefL.subseccion= '" + CodigoDe(num2, CBEContenido3.Text) + "' ";
										}
									}
									if ((Operators.CompareString(LE3.Text, "o", TextCompare: false) == 0) & ((Operators.CompareString(LE4.Text, "y", TextCompare: false) == 0) | (Operators.CompareString(LE4.Text, "", TextCompare: false) == 0)))
									{
										text4 += ") ";
									}
									if (alcance.Length > 13)
									{
										alcance += " y ";
									}
									alcance = alcance + CBEElemento3.Text + " " + CBEContenido3.Text;
								}
								if (Operators.CompareString(CBEElemento4.Text, "", TextCompare: false) != 0)
								{
									string text9 = ((!((Operators.CompareString(LE5.Text, "o", TextCompare: false) == 0) & (Operators.CompareString(LE4.Text, "y", TextCompare: false) == 0))) ? "" : "(");
									string text10 = ((Operators.CompareString(LE4.Text, "y", TextCompare: false) != 0) ? " OR " : " AND ");
									int num2 = NumeroDe(CBEElemento4.Text);
									if ((num2 == 1) | ((num2 >= 5) & (num2 <= 10)))
									{
										text4 = text4 + text10 + text9 + "ordenesL" + text8 + ".elemento" + Conversions.ToString(num2) + "= '" + CodigoDe(num2, CBEContenido4.Text) + "' ";
									}
									else
									{
										if (num2 == 2)
										{
											text5 = text5 + text10 + text9 + "examenesdefL.seccion= '" + CodigoDe(num2, CBEContenido4.Text) + "' ";
										}
										if (num2 == 3)
										{
											text5 = text5 + text10 + text9 + "examenesdefL.subseccion= '" + CodigoDe(num2, CBEContenido4.Text) + "' ";
										}
									}
									if ((Operators.CompareString(LE4.Text, "o", TextCompare: false) == 0) & ((Operators.CompareString(LE5.Text, "y", TextCompare: false) == 0) | (Operators.CompareString(LE5.Text, "", TextCompare: false) == 0)))
									{
										text4 += ") ";
									}
									if (alcance.Length > 13)
									{
										alcance += " y ";
									}
									alcance = alcance + CBEElemento4.Text + " " + CBEContenido4.Text;
								}
								if (Operators.CompareString(CBEElemento5.Text, "", TextCompare: false) != 0)
								{
									string text10 = ((Operators.CompareString(LE5.Text, "y", TextCompare: false) != 0) ? " OR " : " AND ");
									int num2 = NumeroDe(CBEElemento5.Text);
									if ((num2 == 1) | ((num2 >= 5) & (num2 <= 10)))
									{
										text4 = text4 + text10 + "ordenesL" + text8 + ".elemento" + Conversions.ToString(num2) + "= '" + CodigoDe(num2, CBEContenido5.Text) + "' ";
									}
									else
									{
										if (num2 == 2)
										{
											text5 = text5 + text10 + "examenesdefL.seccion= '" + CodigoDe(num2, CBEContenido5.Text) + "' ";
										}
										if (num2 == 3)
										{
											text5 = text5 + text10 + "examenesdefL.subseccion= '" + CodigoDe(num2, CBEContenido5.Text) + "' ";
										}
									}
									if (Operators.CompareString(LE5.Text, "o", TextCompare: false) == 0)
									{
										text4 += ") ";
									}
									if (alcance.Length > 13)
									{
										alcance += " y ";
									}
									alcance = alcance + CBEElemento5.Text + " " + CBEContenido5.Text;
								}
							}
							if (Operators.CompareString(CBAtendidos.Text, "agrupado por", TextCompare: false) == 0)
							{
								alcance = "agrupado por " + CBEElemento1.Text;
								int num2 = NumeroDe(CBEElemento1.Text);
								if ((num2 == 1) | ((num2 >= 5) & (num2 <= 10)))
								{
									text6 = ", ordenesL" + text8 + ".elemento" + num2;
									text7 = text6 + " AS " + CBEElemento1.Text;
									text11 = "ordenesL" + text8 + ".elemento" + num2 + ", ";
								}
								else
								{
									if (num2 == 2)
									{
										text6 = ", examenesdefL.seccion";
										text11 = "examenesdefL.seccion, ";
									}
									if (num2 == 3)
									{
										text6 = ", examenesdefL.subseccion";
										text11 = "examenesdefL.subseccion, ";
									}
									if (num2 == 2)
									{
										text7 = text6 + " AS seccion";
									}
									if (num2 == 3)
									{
										text7 = text6 + " AS subseccion";
									}
								}
							}
							string text12 = " AND ordenesL" + text8 + ".estado<> 'Eliminado'";
							string text13 = " AND peticionesL" + text8 + ".estado<> 'Eliminado'";
							text2 = text2 + "SELECT peticionesL" + text8 + ".examen, examenesdefL.nombre" + text7 + ", COUNT(peticionesL" + text8 + ".examen) AS cantidad ";
							text2 = text2 + "FROM peticionesL" + text8 + " ";
							text2 = text2 + "INNER JOIN ordenesL ON peticionesL" + text8 + ".unico= ordenesL.unico ";
							text2 = text2 + "INNER JOIN ordenesL" + text8 + " ON peticionesL" + text8 + ".unico= ordenesL" + text8 + ".unico ";
							text2 = text2 + "INNER JOIN examenesdefL ON peticionesL" + text8 + ".examen= examenesdefL.codigo ";
							text2 = text2 + "WHERE " + text + text4 + text5 + text12 + text13;
							text2 = text2 + " GROUP BY peticionesL" + text8 + ".examen, examenesdefL.nombre" + text6;
							text3 = text3 + "SELECT peticionesL" + text8 + ".unico, COUNT(peticionesL" + text8 + ".unico) AS pacientes ";
							text3 = text3 + "FROM peticionesL" + text8 + " ";
							text3 = text3 + "INNER JOIN ordenesL ON peticionesL" + text8 + ".unico= ordenesL.unico ";
							text3 = text3 + "INNER JOIN ordenesL" + text8 + " ON peticionesL" + text8 + ".unico= ordenesL" + text8 + ".unico ";
							text3 = text3 + "WHERE " + text + text4 + text5 + text12 + text13;
							text3 = text3 + " GROUP BY peticionesL" + text8 + ".unico";
						}
						text2 = text2 + " ORDER BY " + text11 + "examenesdefL.nombre";
						using OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						oleDbConnection2.Open();
						OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text2, oleDbConnection2);
						System.Data.DataTable dataTable = new System.Data.DataTable();
						oleDbDataAdapter.Fill(dataTable);
						BindingSourceSel.DataSource = dataTable;
						DGVSeleccionDPA.Columns.Clear();
						DGVSeleccionDPA.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
						reg = BindingSourceSel.Count;
					}
					else
					{
						System.Data.DataTable dataSource = new System.Data.DataTable();
						BindingSourceSel.DataSource = dataSource;
						DGVSeleccionDPA.Columns.Clear();
						DGVSeleccionDPA.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
						reg = BindingSourceSel.Count;
					}
				}
			}
			else
			{
				DGVSeleccionDPA.Rows.Clear();
				FijarColumnas(num);
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text + " GROUP BY tabla ORDER BY tabla", oleDbConnection3);
				using (oleDbConnection3)
				{
					oleDbConnection3.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						while (oleDbDataReader2.Read())
						{
							string text4 = "";
							string text5 = "";
							string text6 = "";
							string text7 = "";
							string text8 = oleDbDataReader2["tabla"].ToString();
							if (Operators.CompareString(CBAtendidos.Text, "sin distinción", TextCompare: false) == 0)
							{
								alcance = "";
							}
							if (Operators.CompareString(CBAtendidos.Text, "solamente de", TextCompare: false) == 0)
							{
								alcance = "solamente de ";
								if (Operators.CompareString(CBEElemento1.Text, "", TextCompare: false) != 0)
								{
									string text9 = ((Operators.CompareString(LE2.Text, "o", TextCompare: false) != 0) ? "" : "(");
									int num3 = NumeroDe(CBEElemento1.Text);
									if ((num3 == 1) | ((num3 >= 5) & (num3 <= 10)))
									{
										text4 = text4 + " AND " + text9 + "ordenesL" + text8 + ".elemento" + Conversions.ToString(num3) + "= '" + CodigoDe(num3, CBEContenido1.Text) + "' ";
									}
									else
									{
										if (num3 == 2)
										{
											text5 = text5 + " AND " + text9 + "examenesdefL.seccion= '" + CodigoDe(num3, CBEContenido1.Text) + "' ";
										}
										if (num3 == 3)
										{
											text5 = text5 + " AND " + text9 + "examenesdefL.subseccion= '" + CodigoDe(num3, CBEContenido1.Text) + "' ";
										}
										if (num3 == 39)
										{
											text5 = text5 + " AND " + text9 + "peticionesL" + text8 + ".examen= '" + CodigoDe(num3, CBEContenido1.Text) + "' ";
										}
									}
									alcance = alcance + CBEElemento1.Text + " " + CBEContenido1.Text;
								}
								if (Operators.CompareString(CBEElemento2.Text, "", TextCompare: false) != 0)
								{
									string text9 = ((!((Operators.CompareString(LE3.Text, "o", TextCompare: false) == 0) & (Operators.CompareString(LE2.Text, "y", TextCompare: false) == 0))) ? "" : "(");
									string text10 = ((Operators.CompareString(LE2.Text, "y", TextCompare: false) != 0) ? " OR " : " AND ");
									int num3 = NumeroDe(CBEElemento2.Text);
									if ((num3 == 1) | ((num3 >= 5) & (num3 <= 10)))
									{
										text4 = text4 + text10 + text9 + "ordenesL" + text8 + ".elemento" + Conversions.ToString(num3) + "= '" + CodigoDe(num3, CBEContenido2.Text) + "' ";
									}
									else
									{
										if (num3 == 2)
										{
											text5 = text5 + text10 + text9 + "examenesdefL.seccion= '" + CodigoDe(num3, CBEContenido2.Text) + "' ";
										}
										if (num3 == 3)
										{
											text5 = text5 + text10 + text9 + "examenesdefL.subseccion= '" + CodigoDe(num3, CBEContenido2.Text) + "' ";
										}
									}
									if ((Operators.CompareString(LE2.Text, "o", TextCompare: false) == 0) & ((Operators.CompareString(LE3.Text, "y", TextCompare: false) == 0) | (Operators.CompareString(LE3.Text, "", TextCompare: false) == 0)))
									{
										text4 += ") ";
									}
									if (alcance.Length > 13)
									{
										alcance += " y ";
									}
									alcance = alcance + CBEElemento2.Text + " " + CBEContenido2.Text;
								}
								if (Operators.CompareString(CBEElemento3.Text, "", TextCompare: false) != 0)
								{
									string text9 = ((!((Operators.CompareString(LE4.Text, "o", TextCompare: false) == 0) & (Operators.CompareString(LE3.Text, "y", TextCompare: false) == 0))) ? "" : "(");
									string text10 = ((Operators.CompareString(LE3.Text, "y", TextCompare: false) != 0) ? " OR " : " AND ");
									int num3 = NumeroDe(CBEElemento3.Text);
									if ((num3 == 1) | ((num3 >= 5) & (num3 <= 10)))
									{
										text4 = text4 + text10 + text9 + "ordenesL" + text8 + ".elemento" + Conversions.ToString(num3) + "= '" + CodigoDe(num3, CBEContenido3.Text) + "' ";
									}
									else
									{
										if (num3 == 2)
										{
											text5 = text5 + text10 + text9 + "examenesdefL.seccion= '" + CodigoDe(num3, CBEContenido3.Text) + "' ";
										}
										if (num3 == 3)
										{
											text5 = text5 + text10 + text9 + "examenesdefL.subseccion= '" + CodigoDe(num3, CBEContenido3.Text) + "' ";
										}
									}
									if ((Operators.CompareString(LE3.Text, "o", TextCompare: false) == 0) & ((Operators.CompareString(LE4.Text, "y", TextCompare: false) == 0) | (Operators.CompareString(LE4.Text, "", TextCompare: false) == 0)))
									{
										text4 += ") ";
									}
									if (alcance.Length > 13)
									{
										alcance += " y ";
									}
									alcance = alcance + CBEElemento3.Text + " " + CBEContenido3.Text;
								}
								if (Operators.CompareString(CBEElemento4.Text, "", TextCompare: false) != 0)
								{
									string text9 = ((!((Operators.CompareString(LE5.Text, "o", TextCompare: false) == 0) & (Operators.CompareString(LE4.Text, "y", TextCompare: false) == 0))) ? "" : "(");
									string text10 = ((Operators.CompareString(LE4.Text, "y", TextCompare: false) != 0) ? " OR " : " AND ");
									int num3 = NumeroDe(CBEElemento4.Text);
									if ((num3 == 1) | ((num3 >= 5) & (num3 <= 10)))
									{
										text4 = text4 + text10 + text9 + "ordenesL" + text8 + ".elemento" + Conversions.ToString(num3) + "= '" + CodigoDe(num3, CBEContenido4.Text) + "' ";
									}
									else
									{
										if (num3 == 2)
										{
											text5 = text5 + text10 + text9 + "examenesdefL.seccion= '" + CodigoDe(num3, CBEContenido4.Text) + "' ";
										}
										if (num3 == 3)
										{
											text5 = text5 + text10 + text9 + "examenesdefL.subseccion= '" + CodigoDe(num3, CBEContenido4.Text) + "' ";
										}
									}
									if ((Operators.CompareString(LE4.Text, "o", TextCompare: false) == 0) & ((Operators.CompareString(LE5.Text, "y", TextCompare: false) == 0) | (Operators.CompareString(LE5.Text, "", TextCompare: false) == 0)))
									{
										text4 += ") ";
									}
									if (alcance.Length > 13)
									{
										alcance += " y ";
									}
									alcance = alcance + CBEElemento4.Text + " " + CBEContenido4.Text;
								}
								if (Operators.CompareString(CBEElemento5.Text, "", TextCompare: false) != 0)
								{
									string text10 = ((Operators.CompareString(LE5.Text, "y", TextCompare: false) != 0) ? " OR " : " AND ");
									int num3 = NumeroDe(CBEElemento5.Text);
									if ((num3 == 1) | ((num3 >= 5) & (num3 <= 10)))
									{
										text4 = text4 + text10 + "ordenesL" + text8 + ".elemento" + Conversions.ToString(num3) + "= '" + CodigoDe(num3, CBEContenido5.Text) + "' ";
									}
									else
									{
										if (num3 == 2)
										{
											text5 = text5 + text10 + "examenesdefL.seccion= '" + CodigoDe(num3, CBEContenido5.Text) + "' ";
										}
										if (num3 == 3)
										{
											text5 = text5 + text10 + "examenesdefL.subseccion= '" + CodigoDe(num3, CBEContenido5.Text) + "' ";
										}
									}
									if (Operators.CompareString(LE5.Text, "o", TextCompare: false) == 0)
									{
										text4 += ") ";
									}
									if (alcance.Length > 13)
									{
										alcance += " y ";
									}
									alcance = alcance + CBEElemento5.Text + " " + CBEContenido5.Text;
								}
							}
							if (Operators.CompareString(CBAtendidos.Text, "agrupado por", TextCompare: false) == 0)
							{
								alcance = "agrupado por " + CBEElemento1.Text;
								int num3 = NumeroDe(CBEElemento1.Text);
								if ((num3 == 1) | ((num3 >= 5) & (num3 <= 10)))
								{
									text6 = ", ordenesL" + text8 + ".elemento" + num3;
									text7 = text6 + " AS " + CBEElemento1.Text;
									text11 = "ordenesL" + text8 + ".elemento" + num3 + ", ";
								}
								else
								{
									if (num3 == 2)
									{
										text6 = ", examenesdefL.seccion";
										text11 = "examenesdefL.seccion, ";
									}
									if (num3 == 3)
									{
										text6 = ", examenesdefL.subseccion";
										text11 = "examenesdefL.subseccion, ";
									}
									if (num3 == 2)
									{
										text7 = text6 + " AS seccion";
									}
									if (num3 == 3)
									{
										text7 = text6 + " AS subseccion";
									}
								}
							}
							string text12 = " AND ordenesL" + text8 + ".estado<> 'Eliminado'";
							string text13 = " AND peticionesL" + text8 + ".estado<> 'Eliminado'";
							string text2 = "SELECT peticionesL" + text8 + ".examen, examenesdefL.nombre" + text7 + ", COUNT(peticionesL" + text8 + ".examen) AS cantidad ";
							text2 = text2 + "FROM peticionesL" + text8 + " ";
							text2 = text2 + "INNER JOIN ordenesL ON peticionesL" + text8 + ".unico= ordenesL.unico ";
							text2 = text2 + "INNER JOIN ordenesL" + text8 + " ON peticionesL" + text8 + ".unico= ordenesL" + text8 + ".unico ";
							text2 = text2 + "INNER JOIN examenesdefL ON peticionesL" + text8 + ".examen= examenesdefL.codigo ";
							text2 = text2 + "WHERE " + text + text4 + text5 + text12 + text13;
							text2 = text2 + " GROUP BY peticionesL" + text8 + ".examen, examenesdefL.nombre" + text6;
							string text3 = "SELECT peticionesL" + text8 + ".unico, COUNT(peticionesL" + text8 + ".unico) AS pacientes ";
							text3 = text3 + "FROM peticionesL" + text8 + " ";
							text3 = text3 + "INNER JOIN ordenesL ON peticionesL" + text8 + ".unico= ordenesL.unico ";
							text3 = text3 + "INNER JOIN ordenesL" + text8 + " ON peticionesL" + text8 + ".unico= ordenesL" + text8 + ".unico ";
							text3 = text3 + "WHERE " + text + text4 + text5 + text12 + text13;
							text3 = text3 + " GROUP BY peticionesL" + text8 + ".unico";
							text2 = text2 + " ORDER BY " + text11 + "examenesdefL.nombre";
							OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand3 = new OleDbCommand(text2, oleDbConnection4);
							using (oleDbConnection4)
							{
								oleDbConnection4.Open();
								OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
								if (!oleDbDataReader3.HasRows)
								{
									continue;
								}
								while (oleDbDataReader3.Read())
								{
									if (num == 3)
									{
										DGVSeleccionDPA.Rows.Add(oleDbDataReader3[0].ToString(), oleDbDataReader3[1].ToString(), oleDbDataReader3[2].ToString());
									}
									if (num == 4)
									{
										DGVSeleccionDPA.Rows.Add(oleDbDataReader3[0].ToString(), oleDbDataReader3[1].ToString(), oleDbDataReader3[2].ToString(), oleDbDataReader3[3].ToString());
									}
								}
							}
						}
					}
				}
				reg = DGVSeleccionDPA.Rows.Count;
			}
			if (Operators.CompareString(CBValoriz.Text, "valorizado por lista", TextCompare: false) == 0)
			{
				alcance = alcance + " valorizado por lista " + CBLista.Text;
			}
			if (Operators.CompareString(CBValoriz.Text, "valorizado por lista y pago", TextCompare: false) == 0)
			{
				alcance = alcance + " valorizado por lista " + CBLista.Text;
			}
			BPrepararDPA.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Preparar Resumen", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			BPrepararDPA.Enabled = true;
			ProjectData.ClearProjectError();
		}
	}

	public void PrepararPagosRecibidos()
	{
		try
		{
			BPrepararEPO.Enabled = false;
			Panel panelDPA = PanelDPA;
			Size size = new Size(968, 226);
			panelDPA.Size = size;
			Panel panelDPA2 = PanelDPA;
			System.Drawing.Point location = new System.Drawing.Point(18, 43);
			panelDPA2.Location = location;
			PanelFdP.Visible = false;
			LFdP.Visible = false;
			Panel panelEPO = PanelEPO;
			size = new Size(968, 292);
			panelEPO.Size = size;
			Panel panelEPO2 = PanelEPO;
			location = new System.Drawing.Point(18, 376);
			panelEPO2.Location = location;
			CBFechaEPO.Text = "Fecha de Atención";
			if ((Operators.CompareString(CBValorizEPO.Text, "con garantía recibida", TextCompare: false) == 0) | (Operators.CompareString(CBValorizEPO.Text, "con garantía y devolución", TextCompare: false) == 0))
			{
				CBValorizEPO.Text = "con estado actual de pago";
			}
			int num = 0;
			if (Operators.CompareString(CBPElemento1.Text, CBPElemento2.Text, TextCompare: false) == 0)
			{
				LP2.Text = "o";
			}
			else
			{
				LP2.Text = "y";
			}
			if (Operators.CompareString(CBPElemento2.Text, CBPElemento3.Text, TextCompare: false) == 0)
			{
				LP3.Text = "o";
			}
			else
			{
				LP3.Text = "y";
			}
			if (Operators.CompareString(CBPElemento2.Text, "", TextCompare: false) == 0)
			{
				LP2.Text = "";
			}
			if (Operators.CompareString(CBPElemento3.Text, "", TextCompare: false) == 0)
			{
				LP3.Text = "";
			}
			DateTime value = DTPDesdeEPO.Value;
			DateTime value2 = DTPHastaEPO.Value;
			desde = Strings.Format(DTPDesdeEPO.Value.Day, "00") + "." + Strings.Format(DTPDesdeEPO.Value.Month, "00") + "." + DTPDesdeEPO.Value.Year;
			hasta = Strings.Format(DTPHastaEPO.Value.Day, "00") + "." + Strings.Format(DTPHastaEPO.Value.Month, "00") + "." + DTPHastaEPO.Value.Year;
			reg = 0;
			alcance = "";
			string text = "ordenesL.fabsoluta>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND ordenesL.fabsoluta<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
			string text2 = "";
			string text3 = "";
			string text4 = ((Operators.CompareString(ncorrel, "unico", TextCompare: false) != 0) ? ncorrel : "interno");
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT tabla FROM ordenesL WHERE " + text + " GROUP BY tabla ORDER BY tabla", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					string text5 = "";
					string text9 = default;
					while (oleDbDataReader.Read())
					{
						if (Operators.CompareString(text5, "", TextCompare: false) != 0)
						{
							text5 += " UNION ";
						}
						text2 = "";
						text3 = "";
						string text6 = oleDbDataReader["tabla"].ToString();
						if (Operators.CompareString(CBAlcanceEPO.Text, "sin distinción", TextCompare: false) == 0)
						{
							alcance = "";
						}
						if (Operators.CompareString(CBAlcanceEPO.Text, "solamente de", TextCompare: false) == 0)
						{
							alcance = "solamente de ";
							if (Operators.CompareString(CBPElemento1.Text, "", TextCompare: false) != 0)
							{
								int num2 = NumeroDe(CBPElemento1.Text);
								if ((num2 == 1) | ((num2 >= 5) & (num2 <= 10)))
								{
									text3 = text3 + " AND ordenesL" + text6 + ".elemento" + Conversions.ToString(num2) + "= '" + CodigoDe(num2, CBPContenido1.Text) + "' ";
								}
								else
								{
									if (num2 == 2)
									{
										text2 = text2 + " AND examenesdefL.seccion= '" + CodigoDe(num2, CBPContenido1.Text) + "' ";
									}
									if (num2 == 3)
									{
										text2 = text2 + " AND examenesdefL.subseccion= '" + CodigoDe(num2, CBPContenido1.Text) + "' ";
									}
									if (num2 == 39)
									{
										text2 = text2 + " AND peticionesL" + text6 + ".examen= '" + CodigoDe(num2, CBPContenido1.Text) + "' ";
									}
								}
								alcance = alcance + CBPElemento1.Text + " " + CBPContenido1.Text;
							}
							if (Operators.CompareString(CBPElemento2.Text, "", TextCompare: false) != 0)
							{
								string text7 = ((Operators.CompareString(LP2.Text, "y", TextCompare: false) != 0) ? " OR " : " AND ");
								int num2 = NumeroDe(CBPElemento2.Text);
								if ((num2 == 1) | ((num2 >= 5) & (num2 <= 10)))
								{
									text3 = text3 + text7 + "ordenesL" + text6 + ".elemento" + Conversions.ToString(num2) + "= '" + CodigoDe(num2, CBPContenido2.Text) + "' ";
								}
								else
								{
									if (num2 == 2)
									{
										text2 = text2 + text7 + "examenesdefL.seccion= '" + CodigoDe(num2, CBPContenido2.Text) + "' ";
									}
									if (num2 == 3)
									{
										text2 = text2 + text7 + "examenesdefL.subseccion= '" + CodigoDe(num2, CBPContenido2.Text) + "' ";
									}
								}
								if (alcance.Length > 13)
								{
									alcance = alcance + " " + LP2.Text + " ";
								}
								alcance = alcance + CBPElemento2.Text + " " + CBPContenido2.Text;
							}
							if (Operators.CompareString(CBPElemento3.Text, "", TextCompare: false) != 0)
							{
								string text7 = ((Operators.CompareString(LP3.Text, "y", TextCompare: false) != 0) ? " OR " : " AND ");
								int num2 = NumeroDe(CBPElemento3.Text);
								if ((num2 == 1) | ((num2 >= 5) & (num2 <= 10)))
								{
									text3 = text3 + text7 + "ordenesL" + text6 + ".elemento" + Conversions.ToString(num2) + "= '" + CodigoDe(num2, CBPContenido3.Text) + "' ";
								}
								else
								{
									if (num2 == 2)
									{
										text2 = text2 + text7 + "examenesdefL.seccion= '" + CodigoDe(num2, CBPContenido3.Text) + "' ";
									}
									if (num2 == 3)
									{
										text2 = text2 + text7 + "examenesdefL.subseccion= '" + CodigoDe(num2, CBPContenido3.Text) + "' ";
									}
								}
								if (alcance.Length > 13)
								{
									alcance = alcance + " " + LP3.Text + " ";
								}
								alcance = alcance + CBPElemento3.Text + " " + CBPContenido3.Text;
							}
						}
						string text8 = " AND peticionesL" + text6 + ".estado<> 'Eliminado'";
						if (Operators.CompareString(CBValorizEPO.Text, "con estado actual de pago", TextCompare: false) == 0)
						{
							text9 = "";
						}
						if (Operators.CompareString(CBValorizEPO.Text, "con saldo pendiente", TextCompare: false) == 0)
						{
							text9 = " AND peticionesL" + text6 + ".pago= 0";
						}
						if (Operators.CompareString(CBValorizEPO.Text, "con pago recibido", TextCompare: false) == 0)
						{
							text9 = " AND peticionesL" + text6 + ".pago<> 0";
						}
						text5 = text5 + "SELECT ordenesL" + text6 + ".fecha AS Fecha, ordenesL." + text4 + " AS Orden, pacientesL.cedula AS cedula, pacientesL.nombre AS Paciente, pacientesL.sexo AS sexo, pacientesL.fnacimiento AS FNac, pacientesL.edad AS edad, ordenesL" + text6 + ".cuenta AS Id, ";
						text5 = text5 + "ordenesL" + text6 + ".elemento1 AS procedencia, ordenesL" + text6 + ".elemento7 AS medico, ordenesL" + text6 + ".elemento10 AS diagnostico, ";
						text5 = text5 + "peticionesL" + text6 + ".examen AS Examen, ";
						text5 = text5 + "peticionesL" + text6 + ".costo AS Costo, peticionesL" + text6 + ".pago AS Pago, ";
						text5 = text5 + "peticionesL" + text6 + ".forma AS Forma, peticionesL" + text6 + ".prestador AS Prestador, ";
						text5 = text5 + "peticionesL" + text6 + ".documento AS Documento, peticionesL" + text6 + ".fpago AS FPago, ordenesL.unico, ordenesL.tabla, peticionesL" + text6 + ".linea FROM peticionesL" + text6 + " ";
						text5 = text5 + "INNER JOIN ordenesL ON peticionesL" + text6 + ".unico= ordenesL.unico ";
						text5 = text5 + "INNER JOIN ordenesL" + text6 + " ON peticionesL" + text6 + ".unico= ordenesL" + text6 + ".unico ";
						text5 = text5 + "INNER JOIN examenesdefL ON peticionesL" + text6 + ".examen= examenesdefL.codigo ";
						text5 = text5 + "INNER JOIN pacientesL ON ordenesL" + text6 + ".idpaciente= pacientesL.id ";
						text5 = text5 + "WHERE " + text + text2 + text3 + text8 + text9;
					}
					text5 = ((!((Operators.CompareString(ncorrel, "gdiario", TextCompare: false) == 0) | (Operators.CompareString(ncorrel, "diario", TextCompare: false) == 0))) ? (text5 + " ORDER BY ordenesL." + text4) : (text5 + " ORDER BY ordenesL.unico, ordenesL." + text4));
					using (OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab))
					{
						oleDbConnection2.Open();
						OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text5, oleDbConnection2);
						System.Data.DataTable dataTable = new System.Data.DataTable();
						oleDbDataAdapter.Fill(dataTable);
						BindingSourceSel.DataSource = dataTable;
						DGVSeleccionEPO.Columns.Clear();
						DGVSeleccionEPO.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
						reg = BindingSourceSel.Count;
						CompletarColumnas(3);
					}
					preparado = true;
				}
				else
				{
					System.Data.DataTable dataSource = new System.Data.DataTable();
					BindingSourceSel.DataSource = dataSource;
					DGVSeleccionEPO.Columns.Clear();
					DGVSeleccionEPO.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
					reg = BindingSourceSel.Count;
				}
			}
			BPrepararEPO.Enabled = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Preparar Resumen", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			BPrepararEPO.Enabled = true;
			TSPB.Value = 0;
			ProjectData.ClearProjectError();
		}
	}

	public void GenerarExamenesEfectuados()
	{
		checked
		{
			try
			{
				BGenerarDPA.Enabled = false;
				int num = ExsHab();
				string text = "(" + Strings.Format(DateAndTime.Now.Day, "00") + Strings.Format(DateAndTime.Now.Month, "00") + DateAndTime.Now.Year + Strings.Format(DateAndTime.Now.Hour, "00") + Strings.Format(DateAndTime.Now.Minute, "00") + Strings.Format(DateAndTime.Now.Second, "00") + ")";
				int num2 = 0;
				int num3 = 0;
				string text2 = "0";
				int index = 2;
				int num4 = 0;
				Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
				Workbook workbook = application.Workbooks.Add(Missing.Value);
				Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
				worksheet.Cells[1, 1] = "Resumen de Prestaciones efectuadas";
				worksheet.Cells[2, 1] = "entre el " + desde + " y el " + hasta;
				worksheet.Cells[3, 1] = alcance;
				int num5 = default;
				if (Operators.CompareString(CBAtendidos.Text, "agrupado por", TextCompare: false) == 0)
				{
					num5 = NumeroDe(CBEElemento1.Text);
					index = 3;
				}
				worksheet.Cells[5, 2] = "Código";
				((_Worksheet)worksheet).get_Range((object)"b5", (object)Missing.Value).Font.Italic = true;
				worksheet.Cells[5, 3] = "Prestación";
				((_Worksheet)worksheet).get_Range((object)"c5", (object)Missing.Value).Font.Italic = true;
				if (TBNumero.Visible && !Versioned.IsNumeric(TBNumero.Text))
				{
					TBNumero.Text = "100";
				}
				int num6 = reg - 1;
				int num7 = 0;
				string[] array2 = default;
				int[,] array3 = default;
				string[,] array = default;
				while (true)
				{
					int num8 = num7;
					int num9 = num6;
					if (num8 > num9)
					{
						break;
					}
					if (Operators.CompareString(CBAtendidos.Text, "agrupado por", TextCompare: false) == 0 && Operators.ConditionalCompareObjectNotEqual(text2, DGVSeleccionDPA.Rows[num7].Cells[2].Value, TextCompare: false))
					{
						if (num7 > 0)
						{
							array = (string[,])Utils.CopyArray(array, new string[2, num3 + 1]);
							array[0, num3] = CBEElemento1.Text;
							if ((num5 == 1) | ((num5 >= 5) & (num5 <= 10)))
							{
								array[1, num3] = Class4.NombreDe("E" + Conversions.ToString(num5), text2);
							}
							num3++;
						}
						text2 = Conversions.ToString(DGVSeleccionDPA.Rows[num7].Cells[2].Value);
					}
					if (num4 == 0)
					{
						array2 = (string[])Utils.CopyArray(array2, new string[num4 + 1]);
						array3 = (int[,])Utils.CopyArray(array3, new int[num + 1, num3 + 1]);
						array2[num4] = Conversions.ToString(DGVSeleccionDPA.Rows[num7].Cells[0].Value);
						array3[num4, num3] = Conversions.ToInteger(DGVSeleccionDPA.Rows[num7].Cells[index].Value);
						num4++;
					}
					else
					{
						int num10 = Array.IndexOf((Array)array2, RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num7].Cells[0].Value));
						if (num10 == -1)
						{
							array2 = (string[])Utils.CopyArray(array2, new string[num4 + 1]);
							array3 = (int[,])Utils.CopyArray(array3, new int[num + 1, num3 + 1]);
							array2[num4] = Conversions.ToString(DGVSeleccionDPA.Rows[num7].Cells[0].Value);
							array3[num4, num3] = Conversions.ToInteger(DGVSeleccionDPA.Rows[num7].Cells[index].Value);
							num4++;
						}
						else
						{
							array3 = (int[,])Utils.CopyArray(array3, new int[num + 1, num3 + 1]);
							int[,] array4 = array3;
							int num11 = num10;
							int num12 = num11;
							int num13 = num3;
							array4[num12, num13] = Conversions.ToInteger(Operators.AddObject(array3[num11, num13], DGVSeleccionDPA.Rows[num7].Cells[index].Value));
						}
					}
					TSPB.Value = (int)Math.Round((double)num7 / (double)reg * 100.0);
					num7++;
				}
				if (Operators.CompareString(CBAtendidos.Text, "agrupado por", TextCompare: false) == 0)
				{
					array = (string[,])Utils.CopyArray(array, new string[2, num3 + 1]);
					array[0, num3] = CBEElemento1.Text;
					if ((num5 == 1) | ((num5 >= 5) & (num5 <= 10)))
					{
						array[1, num3] = Class4.NombreDe("E" + Conversions.ToString(num5), text2);
					}
					num3++;
				}
				array = (string[,])Utils.CopyArray(array, new string[2, num3 + 1]);
				array[0, num3] = "Cantidad";
				num3++;
				array = (string[,])Utils.CopyArray(array, new string[2, num3 + 1]);
				array[1, num3] = "Únitario";
				array[0, num3] = "Valor";
				num3++;
				array = (string[,])Utils.CopyArray(array, new string[2, num3 + 1]);
				array[0, num3] = "Total";
				num3++;
				num2 = 8;
				worksheet.Cells[num2 + num4 + 1, 3] = "Total";
				int num14 = num3 - 1;
				int num15 = 0;
				while (true)
				{
					int num16 = num15;
					int num9 = num14;
					if (num16 > num9)
					{
						break;
					}
					worksheet.Cells[num2 - 3, 6 + num15] = array[0, num15];
					worksheet.Cells[num2 - 2, 6 + num15] = array[1, num15];
					int num17 = num4 - 1;
					int num18 = 0;
					while (true)
					{
						int num19 = num18;
						num9 = num17;
						if (num19 > num9)
						{
							break;
						}
						if (num15 == 0)
						{
							worksheet.Cells[num2 + num18, 2] = "'" + array2[num18];
							worksheet.Cells[num2 + num18, 3] = Class4.NombreDe("P", array2[num18], "compacto");
						}
						if ((Operators.CompareString(array[0, num15], "Cantidad", TextCompare: false) == 0) & (Operators.CompareString(CBAtendidos.Text, "agrupado por", TextCompare: false) == 0))
						{
							((_Worksheet)worksheet).get_Range((object)(Strings.Chr(num15 + 70).ToString() + (num2 + num18)), (object)Missing.Value).Formula = "=suma(" + 'F' + (num2 + num18) + ":" + Strings.Chr(num15 - 1 + 70) + (num2 + num18) + ")";
						}
						else if (Operators.CompareString(array[0, num15], "Valor", TextCompare: false) == 0)
						{
							if (Operators.CompareString(CBValoriz.Text, "valorizado por lista", TextCompare: false) == 0)
							{
								worksheet.Cells[num2 + num18, 6 + num15] = ValorDe(array2[num18], CBLista.Text, TBNumero.Text);
							}
						}
						else if (Operators.CompareString(array[0, num15], "Total", TextCompare: false) == 0)
						{
							((_Worksheet)worksheet).get_Range((object)(Strings.Chr(num15 + 70).ToString() + (num2 + num18)), (object)Missing.Value).Formula = "=" + Strings.Chr(num15 - 2 + 70) + (num2 + num18) + "*" + Strings.Chr(num15 - 1 + 70) + (num2 + num18);
						}
						else
						{
							worksheet.Cells[num2 + num18, 6 + num15] = array3[num18, num15];
						}
						num18++;
					}
					if (Operators.CompareString(array[0, num15], "Valor", TextCompare: false) != 0)
					{
						((_Worksheet)worksheet).get_Range((object)(Strings.Chr(num15 + 70).ToString() + (num2 + num4 + 1)), (object)Missing.Value).Formula = "=suma(" + Strings.Chr(num15 + 70) + num2 + ":" + Strings.Chr(num15 + 70) + (num2 + num4) + ")";
					}
					num15++;
				}
				worksheet.Application.Visible = true;
				if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
				{
					worksheet.SaveAs("c:\\nobel1.0\\informes\\resumen" + text + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
				}
				if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
				{
					worksheet.SaveAs("c:\\neolab2.0\\informes\\resumen" + text + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
				}
				TSPB.Value = 0;
				BGenerarDPA.Enabled = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al generar informe", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TSPB.Value = 0;
				BGenerarDPA.Enabled = true;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void GenerarPacientesAtendidos()
	{
		checked
		{
			try
			{
				BGenerarDPA.Enabled = false;
				bool flag = true;
				if (Operators.CompareString(MyProject.Forms.Menu00_Base.LTipo.Text, "H", TextCompare: false) == 0)
				{
					flag = false;
				}
				if (Operators.CompareString(MyProject.Forms.Menu00_Base.LTipo.Text, "H", TextCompare: false) == 0)
				{
					CHComp.Checked = true;
				}
				if (Operators.CompareString(CBFormatoR.Text, "", TextCompare: false) == 0)
				{
					CBFormatoR.Text = "1";
				}
				int[] array = new int[27];
				int[] array2 = new int[27];
				int[] array3 = new int[27];
				string[] array4 = new string[27];
				int num = 1;
				int num2 = default;
				if (Versioned.IsNumeric(CBFormatoR.Text))
				{
					num2 = Conversions.ToInteger(CBFormatoR.Text);
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT numero, columna, estadistica, ancho FROM elementosestL WHERE conjunto= " + Conversions.ToString(num2) + " AND numero<> 99 AND estadistica> 0 ORDER BY columna", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						while (oleDbDataReader.Read())
						{
							int num3 = Conversions.ToInteger(oleDbDataReader["columna"]);
							array[num3] = Conversions.ToInteger(oleDbDataReader["numero"]);
							array2[num3] = Conversions.ToInteger(oleDbDataReader["estadistica"]);
							array3[num3] = Conversions.ToInteger(oleDbDataReader["ancho"]);
						}
					}
				}
				string text = "";
				string text2 = "";
				string text3 = "";
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT columna, contenido FROM elementosestL WHERE conjunto= " + Conversions.ToString(num2) + " AND numero= 99 ORDER BY columna", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						while (oleDbDataReader2.Read())
						{
							if (Conversions.ToInteger(oleDbDataReader2["columna"]) == 1)
							{
								text = oleDbDataReader2["contenido"].ToString();
							}
							if (Conversions.ToInteger(oleDbDataReader2["columna"]) == 2)
							{
								text2 = oleDbDataReader2["contenido"].ToString();
							}
							if (Conversions.ToInteger(oleDbDataReader2["columna"]) == 3)
							{
								text3 = oleDbDataReader2["contenido"].ToString();
							}
						}
					}
				}
				string text4 = "(" + Strings.Format(DateAndTime.Now.Day, "00") + Strings.Format(DateAndTime.Now.Month, "00") + DateAndTime.Now.Year + Strings.Format(DateAndTime.Now.Hour, "00") + Strings.Format(DateAndTime.Now.Minute, "00") + Strings.Format(DateAndTime.Now.Second, "00") + ")";
				if (TBNumero.Visible && !Versioned.IsNumeric(TBNumero.Text))
				{
					TBNumero.Text = "100";
				}
				int num4 = 0;
				int num5 = 6;
				int num6 = 0;
				Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
				Workbook workbook = application.Workbooks.Add(Missing.Value);
				Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
				if ((Operators.CompareString(text, "", TextCompare: false) == 0) & (Operators.CompareString(text2, "", TextCompare: false) == 0) & (Operators.CompareString(text3, "", TextCompare: false) == 0))
				{
					worksheet.Cells[1, "A"] = "Detalle de Atenciones efectuadas";
					worksheet.Cells[2, "A"] = "entre el " + desde + " y el " + hasta;
					worksheet.Cells[3, "A"] = alcance;
				}
				else
				{
					worksheet.Cells[1, "A"] = text;
					worksheet.Cells[2, "A"] = text2;
					worksheet.Cells[3, "A"] = text3;
					if ((Operators.CompareString(Strings.Left(alcance, 12), "solamente de", TextCompare: false) == 0) & (alcance.Length > 13))
					{
						alcance = Strings.Right(alcance, alcance.Length - 13);
					}
					worksheet.Cells[4, "A"] = alcance;
				}
				if (array2[1] > 0)
				{
					worksheet.Cells[num5, "A"] = Class4.NombreDe(array[1]);
					((_Worksheet)worksheet).get_Range((object)("A" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 1;
				}
				if (array2[2] > 0)
				{
					worksheet.Cells[num5, "B"] = Class4.NombreDe(array[2]);
					((_Worksheet)worksheet).get_Range((object)("B" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 2;
				}
				if (array2[3] > 0)
				{
					worksheet.Cells[num5, "C"] = Class4.NombreDe(array[3]);
					((_Worksheet)worksheet).get_Range((object)("C" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 3;
				}
				if (array2[4] > 0)
				{
					worksheet.Cells[num5, "D"] = Class4.NombreDe(array[4]);
					((_Worksheet)worksheet).get_Range((object)("D" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 4;
				}
				if (array2[5] > 0)
				{
					worksheet.Cells[num5, "E"] = Class4.NombreDe(array[5]);
					((_Worksheet)worksheet).get_Range((object)("E" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 5;
				}
				if (array2[6] > 0)
				{
					worksheet.Cells[num5, "F"] = Class4.NombreDe(array[6]);
					((_Worksheet)worksheet).get_Range((object)("F" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 6;
				}
				if (array2[7] > 0)
				{
					worksheet.Cells[num5, "G"] = Class4.NombreDe(array[7]);
					((_Worksheet)worksheet).get_Range((object)("G" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 7;
				}
				if (array2[8] > 0)
				{
					worksheet.Cells[num5, "H"] = Class4.NombreDe(array[8]);
					((_Worksheet)worksheet).get_Range((object)("H" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 8;
				}
				if (array2[9] > 0)
				{
					worksheet.Cells[num5, "I"] = Class4.NombreDe(array[9]);
					((_Worksheet)worksheet).get_Range((object)("I" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 9;
				}
				if (array2[10] > 0)
				{
					worksheet.Cells[num5, "J"] = Class4.NombreDe(array[10]);
					((_Worksheet)worksheet).get_Range((object)("J" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 10;
				}
				if (array2[11] > 0)
				{
					worksheet.Cells[num5, "K"] = Class4.NombreDe(array[11]);
					((_Worksheet)worksheet).get_Range((object)("K" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 11;
				}
				if (array2[12] > 0)
				{
					worksheet.Cells[num5, "L"] = Class4.NombreDe(array[12]);
					((_Worksheet)worksheet).get_Range((object)("L" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 12;
				}
				if (array2[13] > 0)
				{
					worksheet.Cells[num5, "M"] = Class4.NombreDe(array[13]);
					((_Worksheet)worksheet).get_Range((object)("M" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 13;
				}
				if (array2[14] > 0)
				{
					worksheet.Cells[num5, "N"] = Class4.NombreDe(array[14]);
					((_Worksheet)worksheet).get_Range((object)("N" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 14;
				}
				if (array2[15] > 0)
				{
					worksheet.Cells[num5, "O"] = Class4.NombreDe(array[15]);
					((_Worksheet)worksheet).get_Range((object)("O" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 15;
				}
				if (array2[16] > 0)
				{
					worksheet.Cells[num5, "P"] = Class4.NombreDe(array[16]);
					((_Worksheet)worksheet).get_Range((object)("P" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 16;
				}
				if (array2[17] > 0)
				{
					worksheet.Cells[num5, "Q"] = Class4.NombreDe(array[17]);
					((_Worksheet)worksheet).get_Range((object)("Q" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 17;
				}
				if (array2[18] > 0)
				{
					worksheet.Cells[num5, "R"] = Class4.NombreDe(array[18]);
					((_Worksheet)worksheet).get_Range((object)("R" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 18;
				}
				if (array2[19] > 0)
				{
					worksheet.Cells[num5, "S"] = Class4.NombreDe(array[19]);
					((_Worksheet)worksheet).get_Range((object)("S" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 19;
				}
				if (array2[20] > 0)
				{
					worksheet.Cells[num5, "T"] = Class4.NombreDe(array[20]);
					((_Worksheet)worksheet).get_Range((object)("T" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 20;
				}
				if (array2[21] > 0)
				{
					worksheet.Cells[num5, "U"] = Class4.NombreDe(array[21]);
					((_Worksheet)worksheet).get_Range((object)("U" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 21;
				}
				if (array2[22] > 0)
				{
					worksheet.Cells[num5, "V"] = Class4.NombreDe(array[22]);
					((_Worksheet)worksheet).get_Range((object)("V" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 22;
				}
				if (array2[23] > 0)
				{
					worksheet.Cells[num5, "W"] = Class4.NombreDe(array[23]);
					((_Worksheet)worksheet).get_Range((object)("W" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 23;
				}
				if (array2[24] > 0)
				{
					worksheet.Cells[num5, "X"] = Class4.NombreDe(array[24]);
					((_Worksheet)worksheet).get_Range((object)("X" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 24;
				}
				if (array2[25] > 0)
				{
					worksheet.Cells[num5, "Y"] = Class4.NombreDe(array[25]);
					((_Worksheet)worksheet).get_Range((object)("Y" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 25;
				}
				if (array2[26] > 0)
				{
					worksheet.Cells[num5, "Z"] = Class4.NombreDe(array[26]);
					((_Worksheet)worksheet).get_Range((object)("Z" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 26;
				}
				int num7 = num6 + 2;
				worksheet.Cells[num5, col[num7]] = "Código";
				((_Worksheet)worksheet).get_Range((object)(col[num7] + num5), (object)Missing.Value).Font.Italic = true;
				worksheet.Cells[num5, col[num7 + 1]] = "Prestación";
				((_Worksheet)worksheet).get_Range((object)(col[num7 + 1] + num5), (object)Missing.Value).Font.Italic = true;
				if ((Operators.CompareString(CBValoriz.Text, "valorizado por costo", TextCompare: false) == 0) | (Operators.CompareString(CBValoriz.Text, "valorizado por lista", TextCompare: false) == 0))
				{
					worksheet.Cells[num5, col[num7 + 2]] = "Monto";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + num5), (object)Missing.Value).Font.Italic = true;
				}
				if (Operators.CompareString(CBValoriz.Text, "valorizado por pago", TextCompare: false) == 0)
				{
					worksheet.Cells[num5, col[num7 + 2]] = "Monto";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + num5), (object)Missing.Value).Font.Italic = true;
					worksheet.Cells[num5, col[num7 + 3]] = "Forma";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + num5), (object)Missing.Value).Font.Italic = true;
					worksheet.Cells[num5, col[num7 + 4]] = "Prestador";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 4] + num5), (object)Missing.Value).Font.Italic = true;
					worksheet.Cells[num5, col[num7 + 5]] = "Documento";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 5] + num5), (object)Missing.Value).Font.Italic = true;
					worksheet.Cells[num5, col[num7 + 6]] = "F. Pago";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 6] + num5), (object)Missing.Value).Font.Italic = true;
				}
				if (Operators.CompareString(CBValoriz.Text, "valorizado por costo y pago", TextCompare: false) == 0)
				{
					worksheet.Cells[num5, col[num7 + 2]] = "Costo";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + num5), (object)Missing.Value).Font.Italic = true;
					worksheet.Cells[num5, col[num7 + 3]] = "Pago";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + num5), (object)Missing.Value).Font.Italic = true;
					worksheet.Cells[num5, col[num7 + 4]] = "Forma";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 4] + num5), (object)Missing.Value).Font.Italic = true;
					worksheet.Cells[num5, col[num7 + 5]] = "Prestador";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 5] + num5), (object)Missing.Value).Font.Italic = true;
					worksheet.Cells[num5, col[num7 + 6]] = "Documento";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 6] + num5), (object)Missing.Value).Font.Italic = true;
					worksheet.Cells[num5, col[num7 + 7]] = "F. Pago";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 7] + num5), (object)Missing.Value).Font.Italic = true;
				}
				if (Operators.CompareString(CBValoriz.Text, "valorizado por lista y pago", TextCompare: false) == 0)
				{
					worksheet.Cells[num5, col[num7 + 2]] = "Valor";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + num5), (object)Missing.Value).Font.Italic = true;
					worksheet.Cells[num5, col[num7 + 3]] = "Pago";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + num5), (object)Missing.Value).Font.Italic = true;
					worksheet.Cells[num5, col[num7 + 4]] = "Forma";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 4] + num5), (object)Missing.Value).Font.Italic = true;
					worksheet.Cells[num5, col[num7 + 5]] = "Prestador";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 5] + num5), (object)Missing.Value).Font.Italic = true;
					worksheet.Cells[num5, col[num7 + 6]] = "Documento";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 6] + num5), (object)Missing.Value).Font.Italic = true;
					worksheet.Cells[num5, col[num7 + 7]] = "F. Pago";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 7] + num5), (object)Missing.Value).Font.Italic = true;
				}
				if (Operators.CompareString(CBValoriz.Text, "valorizado por lista de prev.", TextCompare: false) == 0)
				{
					worksheet.Cells[num5, col[num7 + 2]] = "Total";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + num5), (object)Missing.Value).Font.Italic = true;
					worksheet.Cells[num5, col[num7 + 3]] = "Copago";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + num5), (object)Missing.Value).Font.Italic = true;
				}
				string left = "";
				int num8 = 0;
				int num9 = 0;
				string text5 = "=";
				string text6 = "=";
				int num10 = 0;
				int num11 = 0;
				num5++;
				int num12 = reg;
				int num13 = 0;
				while (true)
				{
					int num14 = num13;
					int num15 = num12;
					if (num14 > num15)
					{
						break;
					}
					if (num13 != reg)
					{
						int num16 = Array.IndexOf(array, 27);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[0].Value)))
						{
							array4[num16] = Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[0].Value);
							if (array2[num16] > 1 && ((array2[num16] == 2) | (array2[num16] == 4)))
							{
								StringType.MidStmtStr(ref array4[num16], 3, 1, "-");
								StringType.MidStmtStr(ref array4[num16], 6, 1, "-");
							}
						}
						num16 = Array.IndexOf(array, 30);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[1].Value)))
						{
							array4[num16] = Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[1].Value);
						}
						num16 = Array.IndexOf(array, 32);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[2].Value)))
						{
							if (array2[num16] > 1)
							{
								array4[num16] = Strings.Left(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[2].Value), 10);
								array4[num16] = Strings.Mid(array4[num16], 1, 2) + Strings.Mid(array4[num16], 4, 3) + Strings.Mid(array4[num16], 8, 3);
							}
							else
							{
								array4[num16] = Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[2].Value);
							}
						}
						num16 = Array.IndexOf(array, 31);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[3].Value)))
						{
							array4[num16] = Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[3].Value);
						}
						num16 = Array.IndexOf(array, 24);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[4].Value)))
						{
							array4[num16] = Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[4].Value);
						}
						num16 = Array.IndexOf(array, 25);
						if (num16 != -1)
						{
							if (Information.IsDate(RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[5].Value)))
							{
								if (array2[num16] > 1)
								{
									array4[num16] = Class4.EdadActualAA(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[5].Value), Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[6].Value));
								}
								else
								{
									array4[num16] = Class4.EdadActual(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[5].Value));
								}
							}
							else if (array2[num16] > 1)
							{
								array4[num16] = Strings.Mid(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[6].Value), 1, 3);
							}
							else
							{
								array4[num16] = Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[6].Value);
							}
						}
						num16 = Array.IndexOf(array, 61);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[7].Value)))
						{
							array4[num16] = Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[7].Value);
						}
						num16 = Array.IndexOf(array, 1);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[8].Value)))
						{
							array4[num16] = Class4.NombreDe("E1", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[8].Value));
						}
						num16 = Array.IndexOf(array, 6);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[9].Value)))
						{
							array4[num16] = Class4.NombreDe("E6", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[9].Value));
						}
						num16 = Array.IndexOf(array, 7);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[10].Value)))
						{
							array4[num16] = Class4.NombreDe("E7", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[10].Value));
						}
						num16 = Array.IndexOf(array, 10);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[21].Value)))
						{
							array4[num16] = Class4.NombreDe("E10", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[21].Value));
						}
					}
					if (CHComp.Checked)
					{
						if (num13 == reg)
						{
							break;
						}
						worksheet.Cells[num5 + num4, "A"] = array4[1];
						if (array3[1] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("A" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[1];
						}
						worksheet.Cells[num5 + num4, "B"] = array4[2];
						if (array3[2] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("B" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[2];
						}
						worksheet.Cells[num5 + num4, "C"] = array4[3];
						if (array3[3] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("C" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[3];
						}
						worksheet.Cells[num5 + num4, "D"] = array4[4];
						if (array3[4] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("D" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[4];
						}
						worksheet.Cells[num5 + num4, "E"] = array4[5];
						if (array3[5] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("E" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[5];
						}
						worksheet.Cells[num5 + num4, "F"] = array4[6];
						if (array3[6] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("F" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[6];
						}
						worksheet.Cells[num5 + num4, "G"] = array4[7];
						if (array3[7] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("G" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[7];
						}
						worksheet.Cells[num5 + num4, "H"] = array4[8];
						if (array3[8] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("H" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[8];
						}
						worksheet.Cells[num5 + num4, "I"] = array4[9];
						if (array3[9] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("I" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[9];
						}
						worksheet.Cells[num5 + num4, "J"] = array4[10];
						if (array3[10] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("J" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[10];
						}
						worksheet.Cells[num5 + num4, "K"] = array4[11];
						if (array3[11] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("K" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[11];
						}
						worksheet.Cells[num5 + num4, "L"] = array4[12];
						if (array3[12] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("L" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[12];
						}
						worksheet.Cells[num5 + num4, "M"] = array4[13];
						if (array3[13] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("M" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[13];
						}
						worksheet.Cells[num5 + num4, "N"] = array4[14];
						if (array3[14] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("N" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[14];
						}
						worksheet.Cells[num5 + num4, "O"] = array4[15];
						if (array3[15] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("O" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[15];
						}
						worksheet.Cells[num5 + num4, "P"] = array4[16];
						if (array3[16] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("P" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[16];
						}
						worksheet.Cells[num5 + num4, "Q"] = array4[17];
						if (array3[17] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("Q" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[17];
						}
						worksheet.Cells[num5 + num4, "R"] = array4[18];
						if (array3[18] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("R" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[18];
						}
						worksheet.Cells[num5 + num4, "S"] = array4[19];
						if (array3[19] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("S" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[19];
						}
						worksheet.Cells[num5 + num4, "T"] = array4[20];
						if (array3[20] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("T" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[20];
						}
						worksheet.Cells[num5 + num4, "U"] = array4[21];
						if (array3[21] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("U" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[21];
						}
						worksheet.Cells[num5 + num4, "V"] = array4[22];
						if (array3[22] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("V" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[22];
						}
						worksheet.Cells[num5 + num4, "W"] = array4[23];
						if (array3[23] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("W" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[23];
						}
						worksheet.Cells[num5 + num4, "X"] = array4[24];
						if (array3[24] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("X" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[24];
						}
						worksheet.Cells[num5 + num4, "Y"] = array4[25];
						if (array3[25] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("Y" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[25];
						}
						worksheet.Cells[num5 + num4, "Z"] = array4[26];
						if (array3[26] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("Z" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[26];
						}
						if (ExisteCodigo("examenesdefL", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value)))
						{
							worksheet.Cells[num5 + num4, col[num7]] = "'" + FonasaDe(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value));
							worksheet.Cells[num5 + num4, col[num7 + 1]] = Class4.NombreDe("P", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value), "compacto");
						}
						else if (ExisteCodigo("insumosL", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value)))
						{
							worksheet.Cells[num5 + num4, col[num7]] = "'" + FonasaDe(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value));
							worksheet.Cells[num5 + num4, col[num7 + 1]] = Class4.NombreDe("I", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value), "compacto");
						}
						if (Operators.CompareString(CBValoriz.Text, "valorizado por costo", TextCompare: false) == 0)
						{
							worksheet.Cells[num5 + num4, col[num7 + 2]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[12].Value);
						}
						if (Operators.CompareString(CBValoriz.Text, "valorizado por lista", TextCompare: false) == 0)
						{
							worksheet.Cells[num5 + num4, col[num7 + 2]] = ValorDe(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value), CBLista.Text, TBNumero.Text);
						}
						if (Operators.CompareString(CBValoriz.Text, "valorizado por pago", TextCompare: false) == 0)
						{
							worksheet.Cells[num5 + num4, col[num7 + 2]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[13].Value);
							worksheet.Cells[num5 + num4, col[num7 + 3]] = Class4.NombreDe("forma", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[14].Value));
							worksheet.Cells[num5 + num4, col[num7 + 4]] = Class4.NombreDe("prestador", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[15].Value));
							worksheet.Cells[num5 + num4, col[num7 + 5]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[16].Value);
							worksheet.Cells[num5 + num4, col[num7 + 6]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[17].Value);
						}
						if (Operators.CompareString(CBValoriz.Text, "valorizado por costo y pago", TextCompare: false) == 0)
						{
							worksheet.Cells[num5 + num4, col[num7 + 2]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[12].Value);
							worksheet.Cells[num5 + num4, col[num7 + 3]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[13].Value);
							worksheet.Cells[num5 + num4, col[num7 + 4]] = Class4.NombreDe("forma", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[14].Value));
							worksheet.Cells[num5 + num4, col[num7 + 5]] = Class4.NombreDe("prestador", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[15].Value));
							worksheet.Cells[num5 + num4, col[num7 + 6]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[16].Value);
							worksheet.Cells[num5 + num4, col[num7 + 7]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[17].Value);
						}
						if (Operators.CompareString(CBValoriz.Text, "valorizado por lista y pago", TextCompare: false) == 0)
						{
							worksheet.Cells[num5 + num4, col[num7 + 2]] = ValorDe(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value), CBLista.Text, TBNumero.Text);
							worksheet.Cells[num5 + num4, col[num7 + 3]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[13].Value);
							worksheet.Cells[num5 + num4, col[num7 + 4]] = Class4.NombreDe("forma", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[14].Value));
							worksheet.Cells[num5 + num4, col[num7 + 5]] = Class4.NombreDe("prestador", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[15].Value));
							worksheet.Cells[num5 + num4, col[num7 + 6]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[16].Value);
							worksheet.Cells[num5 + num4, col[num7 + 7]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[17].Value);
						}
						if (Operators.CompareString(CBValoriz.Text, "valorizado por lista de prev.", TextCompare: false) == 0)
						{
							int num17 = ListaDe(6, Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[9].Value));
							if (num17 > 0)
							{
								worksheet.Cells[num5 + num4, col[num7 + 2]] = ValorDe(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value), Conversions.ToString(num17), "");
								if (EsDual(num17))
								{
									worksheet.Cells[num5 + num4, col[num7 + 3]] = ValorDe(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value), Conversions.ToString(num17 + 1), "");
								}
								else
								{
									worksheet.Cells[num5 + num4, col[num7 + 3]] = ValorDe(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value), Conversions.ToString(num17), "");
								}
							}
						}
						num4++;
					}
					else if (num13 == reg)
					{
						if (flag)
						{
							worksheet.Cells[num5 + num4, col[num7 + 1]] = "SubTotal";
							((_Worksheet)worksheet).get_Range((object)(col[num7 + 1] + (num5 + num4)), (object)Missing.Value).Font.Italic = true;
							((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + (num5 + num4)), (object)Missing.Value).Formula = "=suma(" + col[num7 + 2] + (num5 + num9) + ":" + col[num7 + 2] + (num5 + num4 - 1) + ")";
							((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + (num5 + num4)), (object)Missing.Value).Font.Bold = true;
							text5 = text5 + col[num7 + 2] + (num5 + num4);
							if ((Operators.CompareString(CBValoriz.Text, "valorizado por costo o pago", TextCompare: false) == 0) | (Operators.CompareString(CBValoriz.Text, "valorizado por lista y pago", TextCompare: false) == 0) | (Operators.CompareString(CBValoriz.Text, "valorizado por lista de prev.", TextCompare: false) == 0))
							{
								((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + (num5 + num4)), (object)Missing.Value).Formula = "=suma(" + col[num7 + 3] + (num5 + num9) + ":" + col[num7 + 3] + (num5 + num4 - 1) + ")";
								((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + (num5 + num4)), (object)Missing.Value).Font.Bold = true;
								text6 = text6 + col[num7 + 3] + (num5 + num4);
							}
							num4++;
						}
						num10++;
					}
					else
					{
						if ((Operators.CompareString(left, "", TextCompare: false) == 0) | (Operators.CompareString(left, DGVSeleccionDPA.Rows[num13].Cells[0].Value.ToString(), TextCompare: false) != 0) | ((num8 == 0) | ((double)num8 != Conversions.ToDouble(DGVSeleccionDPA.Rows[num13].Cells[1].Value.ToString()))))
						{
							if ((Operators.CompareString(left, "", TextCompare: false) == 0) | (num8 == 0))
							{
								num9 = num4;
							}
							else
							{
								if (flag)
								{
									worksheet.Cells[num5 + num4, col[num7 + 1]] = "SubTotal";
									((_Worksheet)worksheet).get_Range((object)(col[num7 + 1] + (num5 + num4)), (object)Missing.Value).Font.Italic = true;
									((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + (num5 + num4)), (object)Missing.Value).Formula = "=suma(" + col[num7 + 2] + (num5 + num9) + ":" + col[num7 + 2] + (num5 + num4 - 1) + ")";
									((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + (num5 + num4)), (object)Missing.Value).Font.Bold = true;
									text5 = text5 + col[num7 + 2] + (num5 + num4) + "+";
									if ((Operators.CompareString(CBValoriz.Text, "valorizado por costo o pago", TextCompare: false) == 0) | (Operators.CompareString(CBValoriz.Text, "valorizado por lista y pago", TextCompare: false) == 0) | (Operators.CompareString(CBValoriz.Text, "valorizado por lista de prev.", TextCompare: false) == 0))
									{
										((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + (num5 + num4)), (object)Missing.Value).Formula = "=suma(" + col[num7 + 3] + (num5 + num9) + ":" + col[num7 + 3] + (num5 + num4 - 1) + ")";
										((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + (num5 + num4)), (object)Missing.Value).Font.Bold = true;
										text6 = text6 + col[num7 + 3] + (num5 + num4) + "+";
									}
									num4++;
								}
								num10++;
								num9 = num4;
							}
							worksheet.Cells[num5 + num4, "A"] = array4[1];
							if (array3[1] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("A" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[1];
							}
							worksheet.Cells[num5 + num4, "B"] = array4[2];
							if (array3[2] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("B" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[2];
							}
							worksheet.Cells[num5 + num4, "C"] = array4[3];
							if (array3[3] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("C" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[3];
							}
							worksheet.Cells[num5 + num4, "D"] = array4[4];
							if (array3[4] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("D" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[4];
							}
							worksheet.Cells[num5 + num4, "E"] = array4[5];
							if (array3[5] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("E" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[5];
							}
							worksheet.Cells[num5 + num4, "F"] = array4[6];
							if (array3[6] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("F" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[6];
							}
							worksheet.Cells[num5 + num4, "G"] = array4[7];
							if (array3[7] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("G" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[7];
							}
							worksheet.Cells[num5 + num4, "H"] = array4[8];
							if (array3[8] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("H" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[8];
							}
							worksheet.Cells[num5 + num4, "I"] = array4[9];
							if (array3[9] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("I" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[9];
							}
							worksheet.Cells[num5 + num4, "J"] = array4[10];
							if (array3[10] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("J" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[10];
							}
							worksheet.Cells[num5 + num4, "K"] = array4[11];
							if (array3[11] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("K" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[11];
							}
							worksheet.Cells[num5 + num4, "L"] = array4[12];
							if (array3[12] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("L" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[12];
							}
							worksheet.Cells[num5 + num4, "M"] = array4[13];
							if (array3[13] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("M" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[13];
							}
							worksheet.Cells[num5 + num4, "N"] = array4[14];
							if (array3[14] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("N" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[14];
							}
							worksheet.Cells[num5 + num4, "O"] = array4[15];
							if (array3[15] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("O" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[15];
							}
							worksheet.Cells[num5 + num4, "P"] = array4[16];
							if (array3[16] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("P" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[16];
							}
							worksheet.Cells[num5 + num4, "Q"] = array4[17];
							if (array3[17] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("Q" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[17];
							}
							worksheet.Cells[num5 + num4, "R"] = array4[18];
							if (array3[18] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("R" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[18];
							}
							worksheet.Cells[num5 + num4, "S"] = array4[19];
							if (array3[19] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("S" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[19];
							}
							worksheet.Cells[num5 + num4, "T"] = array4[20];
							if (array3[20] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("T" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[20];
							}
							worksheet.Cells[num5 + num4, "U"] = array4[21];
							if (array3[21] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("U" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[21];
							}
							worksheet.Cells[num5 + num4, "V"] = array4[22];
							if (array3[22] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("V" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[22];
							}
							worksheet.Cells[num5 + num4, "W"] = array4[23];
							if (array3[23] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("W" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[23];
							}
							worksheet.Cells[num5 + num4, "X"] = array4[24];
							if (array3[24] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("X" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[24];
							}
							worksheet.Cells[num5 + num4, "Y"] = array4[25];
							if (array3[25] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("Y" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[25];
							}
							worksheet.Cells[num5 + num4, "Z"] = array4[26];
							if (array3[26] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("Z" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[26];
							}
							left = Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[0].Value);
							num8 = Conversions.ToInteger(DGVSeleccionDPA.Rows[num13].Cells[1].Value);
						}
						if (ExisteCodigo("examenesdefL", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value)))
						{
							worksheet.Cells[num5 + num4, col[num7]] = "'" + FonasaDe(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value));
							worksheet.Cells[num5 + num4, col[num7 + 1]] = Class4.NombreDe("P", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value), "compacto");
						}
						else if (ExisteCodigo("insumosL", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value)))
						{
							worksheet.Cells[num5 + num4, col[num7]] = "'" + FonasaDe(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value));
							worksheet.Cells[num5 + num4, col[num7 + 1]] = Class4.NombreDe("I", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value), "compacto");
						}
						if (Operators.CompareString(CBValoriz.Text, "valorizado por costo", TextCompare: false) == 0)
						{
							worksheet.Cells[num5 + num4, col[num7 + 2]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[12].Value);
						}
						if (Operators.CompareString(CBValoriz.Text, "valorizado por lista", TextCompare: false) == 0)
						{
							worksheet.Cells[num5 + num4, col[num7 + 2]] = ValorDe(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value), CBLista.Text, TBNumero.Text);
						}
						if (Operators.CompareString(CBValoriz.Text, "valorizado por pago", TextCompare: false) == 0)
						{
							worksheet.Cells[num5 + num4, col[num7 + 2]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[13].Value);
							worksheet.Cells[num5 + num4, col[num7 + 3]] = Class4.NombreDe("forma", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[14].Value));
							worksheet.Cells[num5 + num4, col[num7 + 4]] = Class4.NombreDe("prestador", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[15].Value));
							worksheet.Cells[num5 + num4, col[num7 + 5]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[16].Value);
							worksheet.Cells[num5 + num4, col[num7 + 6]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[17].Value);
						}
						if (Operators.CompareString(CBValoriz.Text, "valorizado por costo y pago", TextCompare: false) == 0)
						{
							worksheet.Cells[num5 + num4, col[num7 + 2]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[12].Value);
							worksheet.Cells[num5 + num4, col[num7 + 3]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[13].Value);
							worksheet.Cells[num5 + num4, col[num7 + 4]] = Class4.NombreDe("forma", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[14].Value));
							worksheet.Cells[num5 + num4, col[num7 + 5]] = Class4.NombreDe("prestador", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[15].Value));
							worksheet.Cells[num5 + num4, col[num7 + 6]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[16].Value);
							worksheet.Cells[num5 + num4, col[num7 + 7]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[17].Value);
						}
						if (Operators.CompareString(CBValoriz.Text, "valorizado por lista y pago", TextCompare: false) == 0)
						{
							worksheet.Cells[num5 + num4, col[num7 + 2]] = ValorDe(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value), CBLista.Text, TBNumero.Text);
							worksheet.Cells[num5 + num4, col[num7 + 3]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[13].Value);
							worksheet.Cells[num5 + num4, col[num7 + 4]] = Class4.NombreDe("forma", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[14].Value));
							worksheet.Cells[num5 + num4, col[num7 + 5]] = Class4.NombreDe("prestador", Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[15].Value));
							worksheet.Cells[num5 + num4, col[num7 + 6]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[16].Value);
							worksheet.Cells[num5 + num4, col[num7 + 7]] = RuntimeHelpers.GetObjectValue(DGVSeleccionDPA.Rows[num13].Cells[17].Value);
						}
						if (Operators.CompareString(CBValoriz.Text, "valorizado por lista de prev.", TextCompare: false) == 0)
						{
							int num17 = ListaDe(6, Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[9].Value));
							if (num17 > 0)
							{
								worksheet.Cells[num5 + num4, col[num7 + 2]] = ValorDe(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value), Conversions.ToString(num17), "");
								if (EsDual(num17))
								{
									worksheet.Cells[num5 + num4, col[num7 + 3]] = ValorDe(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value), Conversions.ToString(num17 + 1), "");
								}
								else
								{
									worksheet.Cells[num5 + num4, col[num7 + 3]] = ValorDe(Conversions.ToString(DGVSeleccionDPA.Rows[num13].Cells[11].Value), Conversions.ToString(num17), "");
								}
							}
						}
						num11++;
						num4++;
					}
					TSPB.Value = (int)Math.Round((double)num13 / (double)reg * 100.0);
					num13++;
				}
				num5++;
				worksheet.Cells[num4 + num5, col[num7 + 1]] = "Total";
				((_Worksheet)worksheet).get_Range((object)(col[num7 + 1] + (num4 + num5)), (object)Missing.Value).Font.Italic = true;
				if (CHComp.Checked)
				{
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + (num4 + num5)), (object)Missing.Value).Formula = "=suma(" + col[num7 + 2] + (num5 - 1) + ":" + col[num7 + 2] + (num4 + 6) + ")";
					if ((Operators.CompareString(CBValoriz.Text, "valorizado por costo y pago", TextCompare: false) == 0) | (Operators.CompareString(CBValoriz.Text, "valorizado por lista y pago", TextCompare: false) == 0) | (Operators.CompareString(CBValoriz.Text, "valorizado por lista de prev.", TextCompare: false) == 0))
					{
						((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + (num4 + num5)), (object)Missing.Value).Formula = "=suma(" + col[num7 + 3] + (num5 - 1) + ":" + col[num7 + 3] + (num4 + 6) + ")";
					}
					num11 = num4;
					num10 = 0;
				}
				else if (flag)
				{
					if ((Operators.CompareString(Strings.Right(text5, 1), "+", TextCompare: false) == 0) & (text5.Length > 1))
					{
						text5 = Strings.Left(text5, text5.Length - 1);
					}
					if ((Operators.CompareString(Strings.Right(text6, 1), "+", TextCompare: false) == 0) & (text6.Length > 1))
					{
						text6 = Strings.Left(text6, text6.Length - 1);
					}
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + (num4 + num5)), (object)Missing.Value).Formula = text5;
					if ((Operators.CompareString(CBValoriz.Text, "valorizado por costo y pago", TextCompare: false) == 0) | (Operators.CompareString(CBValoriz.Text, "valorizado por lista y pago", TextCompare: false) == 0) | (Operators.CompareString(CBValoriz.Text, "valorizado por lista de prev.", TextCompare: false) == 0))
					{
						((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + (num4 + num5)), (object)Missing.Value).Formula = text6;
					}
				}
				else
				{
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + (num4 + num5)), (object)Missing.Value).Formula = "=suma(" + col[num7 + 2] + (num5 - 1) + ":" + col[num7 + 2] + (num4 + 6) + ")";
					if ((Operators.CompareString(CBValoriz.Text, "valorizado por costo y pago", TextCompare: false) == 0) | (Operators.CompareString(CBValoriz.Text, "valorizado por lista y pago", TextCompare: false) == 0) | (Operators.CompareString(CBValoriz.Text, "valorizado por lista de prev.", TextCompare: false) == 0))
					{
						((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + (num4 + num5)), (object)Missing.Value).Formula = "=suma(" + col[num7 + 3] + (num5 - 1) + ":" + col[num7 + 3] + (num4 + 6) + ")";
					}
				}
				((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + (num4 + num5)), (object)Missing.Value).Font.Bold = true;
				if ((Operators.CompareString(CBValoriz.Text, "valorizado por costo y pago", TextCompare: false) == 0) | (Operators.CompareString(CBValoriz.Text, "valorizado por lista y pago", TextCompare: false) == 0) | (Operators.CompareString(CBValoriz.Text, "valorizado por lista de prev.", TextCompare: false) == 0))
				{
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + (num4 + num5)), (object)Missing.Value).Font.Bold = true;
				}
				num5++;
				worksheet.Cells[num4 + num5, "A"] = "Exámenes= " + num11;
				num5++;
				if (num10 > 0)
				{
					worksheet.Cells[num4 + num5, "A"] = "Pacientes= " + num10;
				}
				worksheet.Application.Visible = true;
				if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
				{
					worksheet.SaveAs("c:\\nobel1.0\\informes\\resumen" + text4 + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
				}
				if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
				{
					worksheet.SaveAs("c:\\neolab2.0\\informes\\resumen" + text4 + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
				}
				TSPB.Value = 0;
				BGenerarDPA.Enabled = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al generar informe", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TSPB.Value = 0;
				BGenerarDPA.Enabled = true;
				ProjectData.ClearProjectError();
			}
		}
	}

	public void GenerarPagosRecibidos()
	{
		checked
		{
			try
			{
				BGenerarEPO.Enabled = false;
				bool flag = true;
				bool flag2 = false;
				int[] array = new int[27];
				int[] array2 = new int[27];
				int[] array3 = new int[27];
				string[] array4 = new string[27];
				int num = 1;
				if (Operators.CompareString(CBFormatoEPO.Text, "", TextCompare: false) == 0)
				{
					CBFormatoEPO.Text = "1";
				}
				int num2 = default;
				if (Versioned.IsNumeric(CBFormatoEPO.Text))
				{
					num2 = Conversions.ToInteger(CBFormatoEPO.Text);
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT numero, columna, estadistica FROM elementosestL WHERE conjunto= " + Conversions.ToString(num2) + " AND numero<> 99 AND estadistica> 0 ORDER BY columna", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						while (oleDbDataReader.Read())
						{
							int num3 = Conversions.ToInteger(oleDbDataReader["columna"]);
							array[num3] = Conversions.ToInteger(oleDbDataReader["numero"]);
							array2[num3] = Conversions.ToInteger(oleDbDataReader["estadistica"]);
							array3[num3] = 10;
						}
					}
				}
				string text = "";
				string text2 = "";
				string text3 = "";
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT columna, contenido FROM elementosestL WHERE conjunto= " + Conversions.ToString(num2) + " AND numero= 99 ORDER BY columna", oleDbConnection2);
				using (oleDbConnection2)
				{
					oleDbConnection2.Open();
					OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
					if (oleDbDataReader2.HasRows)
					{
						while (oleDbDataReader2.Read())
						{
							if (Conversions.ToInteger(oleDbDataReader2["columna"]) == 1)
							{
								text = oleDbDataReader2["contenido"].ToString();
							}
							if (Conversions.ToInteger(oleDbDataReader2["columna"]) == 2)
							{
								text2 = oleDbDataReader2["contenido"].ToString();
							}
							if (Conversions.ToInteger(oleDbDataReader2["columna"]) == 3)
							{
								text3 = oleDbDataReader2["contenido"].ToString();
							}
						}
					}
				}
				string text4 = "(" + Strings.Format(DateAndTime.Now.Day, "00") + Strings.Format(DateAndTime.Now.Month, "00") + DateAndTime.Now.Year + Strings.Format(DateAndTime.Now.Hour, "00") + Strings.Format(DateAndTime.Now.Minute, "00") + Strings.Format(DateAndTime.Now.Second, "00") + ")";
				if (TBNumero.Visible && !Versioned.IsNumeric(TBNumero.Text))
				{
					TBNumero.Text = "100";
				}
				int num4 = 0;
				int num5 = 6;
				int num6 = 0;
				Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
				Workbook workbook = application.Workbooks.Add(Missing.Value);
				Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
				if ((Operators.CompareString(text, "", TextCompare: false) == 0) & (Operators.CompareString(text2, "", TextCompare: false) == 0) & (Operators.CompareString(text3, "", TextCompare: false) == 0))
				{
					worksheet.Cells[1, "A"] = "Detalle de Atenciones efectuadas";
					worksheet.Cells[2, "A"] = "entre el " + desde + " y el " + hasta;
					worksheet.Cells[3, "A"] = alcance + " " + CBValorizEPO.Text;
				}
				else
				{
					worksheet.Cells[1, "A"] = text;
					worksheet.Cells[2, "A"] = text2;
					worksheet.Cells[3, "A"] = text3;
					if ((Operators.CompareString(Strings.Left(alcance, 12), "solamente de", TextCompare: false) == 0) & (alcance.Length > 13))
					{
						alcance = Strings.Right(alcance, alcance.Length - 13);
					}
					worksheet.Cells[4, "A"] = alcance + " " + CBValorizEPO.Text;
				}
				if (array2[1] > 0)
				{
					worksheet.Cells[num5, "A"] = Class4.NombreDe(array[1]);
					((_Worksheet)worksheet).get_Range((object)("A" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 1;
				}
				if (array2[2] > 0)
				{
					worksheet.Cells[num5, "B"] = Class4.NombreDe(array[2]);
					((_Worksheet)worksheet).get_Range((object)("B" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 2;
				}
				if (array2[3] > 0)
				{
					worksheet.Cells[num5, "C"] = Class4.NombreDe(array[3]);
					((_Worksheet)worksheet).get_Range((object)("C" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 3;
				}
				if (array2[4] > 0)
				{
					worksheet.Cells[num5, "D"] = Class4.NombreDe(array[4]);
					((_Worksheet)worksheet).get_Range((object)("D" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 4;
				}
				if (array2[5] > 0)
				{
					worksheet.Cells[num5, "E"] = Class4.NombreDe(array[5]);
					((_Worksheet)worksheet).get_Range((object)("E" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 5;
				}
				if (array2[6] > 0)
				{
					worksheet.Cells[num5, "F"] = Class4.NombreDe(array[6]);
					((_Worksheet)worksheet).get_Range((object)("F" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 6;
				}
				if (array2[7] > 0)
				{
					worksheet.Cells[num5, "G"] = Class4.NombreDe(array[7]);
					((_Worksheet)worksheet).get_Range((object)("G" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 7;
				}
				if (array2[8] > 0)
				{
					worksheet.Cells[num5, "H"] = Class4.NombreDe(array[8]);
					((_Worksheet)worksheet).get_Range((object)("H" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 8;
				}
				if (array2[9] > 0)
				{
					worksheet.Cells[num5, "I"] = Class4.NombreDe(array[9]);
					((_Worksheet)worksheet).get_Range((object)("I" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 9;
				}
				if (array2[10] > 0)
				{
					worksheet.Cells[num5, "J"] = Class4.NombreDe(array[10]);
					((_Worksheet)worksheet).get_Range((object)("J" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 10;
				}
				if (array2[11] > 0)
				{
					worksheet.Cells[num5, "K"] = Class4.NombreDe(array[11]);
					((_Worksheet)worksheet).get_Range((object)("K" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 11;
				}
				if (array2[12] > 0)
				{
					worksheet.Cells[num5, "L"] = Class4.NombreDe(array[12]);
					((_Worksheet)worksheet).get_Range((object)("L" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 12;
				}
				if (array2[13] > 0)
				{
					worksheet.Cells[num5, "M"] = Class4.NombreDe(array[13]);
					((_Worksheet)worksheet).get_Range((object)("M" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 13;
				}
				if (array2[14] > 0)
				{
					worksheet.Cells[num5, "N"] = Class4.NombreDe(array[14]);
					((_Worksheet)worksheet).get_Range((object)("N" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 14;
				}
				if (array2[15] > 0)
				{
					worksheet.Cells[num5, "O"] = Class4.NombreDe(array[15]);
					((_Worksheet)worksheet).get_Range((object)("O" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 15;
				}
				if (array2[16] > 0)
				{
					worksheet.Cells[num5, "P"] = Class4.NombreDe(array[16]);
					((_Worksheet)worksheet).get_Range((object)("P" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 16;
				}
				if (array2[17] > 0)
				{
					worksheet.Cells[num5, "Q"] = Class4.NombreDe(array[17]);
					((_Worksheet)worksheet).get_Range((object)("Q" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 17;
				}
				if (array2[18] > 0)
				{
					worksheet.Cells[num5, "R"] = Class4.NombreDe(array[18]);
					((_Worksheet)worksheet).get_Range((object)("R" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 18;
				}
				if (array2[19] > 0)
				{
					worksheet.Cells[num5, "S"] = Class4.NombreDe(array[19]);
					((_Worksheet)worksheet).get_Range((object)("S" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 19;
				}
				if (array2[20] > 0)
				{
					worksheet.Cells[num5, "T"] = Class4.NombreDe(array[20]);
					((_Worksheet)worksheet).get_Range((object)("T" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 20;
				}
				if (array2[21] > 0)
				{
					worksheet.Cells[num5, "U"] = Class4.NombreDe(array[21]);
					((_Worksheet)worksheet).get_Range((object)("U" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 21;
				}
				if (array2[22] > 0)
				{
					worksheet.Cells[num5, "V"] = Class4.NombreDe(array[22]);
					((_Worksheet)worksheet).get_Range((object)("V" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 22;
				}
				if (array2[23] > 0)
				{
					worksheet.Cells[num5, "W"] = Class4.NombreDe(array[23]);
					((_Worksheet)worksheet).get_Range((object)("W" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 23;
				}
				if (array2[24] > 0)
				{
					worksheet.Cells[num5, "X"] = Class4.NombreDe(array[24]);
					((_Worksheet)worksheet).get_Range((object)("X" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 24;
				}
				if (array2[25] > 0)
				{
					worksheet.Cells[num5, "Y"] = Class4.NombreDe(array[25]);
					((_Worksheet)worksheet).get_Range((object)("Y" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 25;
				}
				if (array2[26] > 0)
				{
					worksheet.Cells[num5, "Z"] = Class4.NombreDe(array[26]);
					((_Worksheet)worksheet).get_Range((object)("Z" + num5), (object)Missing.Value).Font.Italic = true;
					num6 = 26;
				}
				int num7 = num6 + 2;
				worksheet.Cells[num5, col[num7]] = "Código";
				((_Worksheet)worksheet).get_Range((object)(col[num7] + num5), (object)Missing.Value).Font.Italic = true;
				worksheet.Cells[num5, col[num7 + 1]] = "Prestación";
				((_Worksheet)worksheet).get_Range((object)(col[num7 + 1] + num5), (object)Missing.Value).Font.Italic = true;
				worksheet.Cells[num5, col[num7 + 2]] = "Costo";
				((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + num5), (object)Missing.Value).Font.Italic = true;
				worksheet.Cells[num5, col[num7 + 3]] = "Pago";
				((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + num5), (object)Missing.Value).Font.Italic = true;
				worksheet.Cells[num5, col[num7 + 4]] = "Forma";
				((_Worksheet)worksheet).get_Range((object)(col[num7 + 4] + num5), (object)Missing.Value).Font.Italic = true;
				worksheet.Cells[num5, col[num7 + 5]] = "Prestador";
				((_Worksheet)worksheet).get_Range((object)(col[num7 + 5] + num5), (object)Missing.Value).Font.Italic = true;
				worksheet.Cells[num5, col[num7 + 6]] = "Documento";
				((_Worksheet)worksheet).get_Range((object)(col[num7 + 6] + num5), (object)Missing.Value).Font.Italic = true;
				worksheet.Cells[num5, col[num7 + 7]] = "F. Pago";
				((_Worksheet)worksheet).get_Range((object)(col[num7 + 7] + num5), (object)Missing.Value).Font.Italic = true;
				string left = "";
				int num8 = 0;
				int num9 = 0;
				string text5 = "=";
				string text6 = "=";
				int num10 = 0;
				int num11 = 0;
				num5++;
				int num12 = reg;
				int num13 = 0;
				while (true)
				{
					int num14 = num13;
					int num15 = num12;
					if (num14 > num15)
					{
						break;
					}
					if (num13 != reg)
					{
						int num16 = Array.IndexOf(array, 27);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[0].Value)))
						{
							array4[num16] = Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[0].Value);
							if (array2[num16] > 1 && ((array2[num16] == 2) | (array2[num16] == 4)))
							{
								StringType.MidStmtStr(ref array4[num16], 3, 1, "-");
								StringType.MidStmtStr(ref array4[num16], 6, 1, "-");
							}
						}
						num16 = Array.IndexOf(array, 30);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[1].Value)))
						{
							array4[num16] = Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[1].Value);
						}
						num16 = Array.IndexOf(array, 32);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[2].Value)))
						{
							if (array2[num16] > 1)
							{
								array4[num16] = Strings.Left(Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[2].Value), 10);
								array4[num16] = Strings.Mid(array4[num16], 1, 2) + Strings.Mid(array4[num16], 4, 3) + Strings.Mid(array4[num16], 8, 3);
							}
							else
							{
								array4[num16] = Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[2].Value);
							}
							array3[num16] = 12;
						}
						num16 = Array.IndexOf(array, 31);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[3].Value)))
						{
							array4[num16] = Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[3].Value);
							array3[num16] = 30;
						}
						num16 = Array.IndexOf(array, 24);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[4].Value)))
						{
							array4[num16] = Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[4].Value);
						}
						num16 = Array.IndexOf(array, 25);
						if (num16 != -1)
						{
							if (Information.IsDate(RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[5].Value)))
							{
								if (array2[num16] > 1)
								{
									array4[num16] = Class4.EdadActualAA(Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[5].Value), Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[6].Value));
								}
								else
								{
									array4[num16] = Class4.EdadActual(Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[5].Value));
								}
							}
							else if (array2[num16] > 1)
							{
								array4[num16] = Strings.Mid(Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[6].Value), 1, 3);
							}
							else
							{
								array4[num16] = Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[6].Value);
							}
						}
						num16 = Array.IndexOf(array, 61);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[7].Value)))
						{
							array4[num16] = Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[7].Value);
						}
						num16 = Array.IndexOf(array, 1);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[8].Value)))
						{
							array4[num16] = Class4.NombreDe("E1", Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[8].Value));
						}
						num16 = Array.IndexOf(array, 7);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[9].Value)))
						{
							array4[num16] = Class4.NombreDe("E7", Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[9].Value));
						}
						num16 = Array.IndexOf(array, 10);
						if ((num16 != -1) & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[10].Value)))
						{
							array4[num16] = Class4.NombreDe("E10", Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[10].Value));
						}
					}
					if (flag2)
					{
						if (num13 == reg)
						{
							break;
						}
						worksheet.Cells[num5 + num4, "A"] = array4[1];
						if (array3[1] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("A" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[1];
						}
						worksheet.Cells[num5 + num4, "B"] = array4[2];
						if (array3[2] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("B" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[2];
						}
						worksheet.Cells[num5 + num4, "C"] = array4[3];
						if (array3[3] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("C" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[3];
						}
						worksheet.Cells[num5 + num4, "D"] = array4[4];
						if (array3[4] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("D" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[4];
						}
						worksheet.Cells[num5 + num4, "E"] = array4[5];
						if (array3[5] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("E" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[5];
						}
						worksheet.Cells[num5 + num4, "F"] = array4[6];
						if (array3[6] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("F" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[6];
						}
						worksheet.Cells[num5 + num4, "G"] = array4[7];
						if (array3[7] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("G" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[7];
						}
						worksheet.Cells[num5 + num4, "H"] = array4[8];
						if (array3[8] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("H" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[8];
						}
						worksheet.Cells[num5 + num4, "I"] = array4[9];
						if (array3[9] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("I" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[9];
						}
						worksheet.Cells[num5 + num4, "J"] = array4[10];
						if (array3[10] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("J" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[10];
						}
						worksheet.Cells[num5 + num4, "K"] = array4[11];
						if (array3[11] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("K" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[11];
						}
						worksheet.Cells[num5 + num4, "L"] = array4[12];
						if (array3[12] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("L" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[12];
						}
						worksheet.Cells[num5 + num4, "M"] = array4[13];
						if (array3[13] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("M" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[13];
						}
						worksheet.Cells[num5 + num4, "N"] = array4[14];
						if (array3[14] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("N" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[14];
						}
						worksheet.Cells[num5 + num4, "O"] = array4[15];
						if (array3[15] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("O" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[15];
						}
						worksheet.Cells[num5 + num4, "P"] = array4[16];
						if (array3[16] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("P" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[16];
						}
						worksheet.Cells[num5 + num4, "Q"] = array4[17];
						if (array3[17] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("Q" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[17];
						}
						worksheet.Cells[num5 + num4, "R"] = array4[18];
						if (array3[18] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("R" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[18];
						}
						worksheet.Cells[num5 + num4, "S"] = array4[19];
						if (array3[19] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("S" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[19];
						}
						worksheet.Cells[num5 + num4, "T"] = array4[20];
						if (array3[20] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("T" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[20];
						}
						worksheet.Cells[num5 + num4, "U"] = array4[21];
						if (array3[21] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("U" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[21];
						}
						worksheet.Cells[num5 + num4, "V"] = array4[22];
						if (array3[22] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("V" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[22];
						}
						worksheet.Cells[num5 + num4, "W"] = array4[23];
						if (array3[23] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("W" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[23];
						}
						worksheet.Cells[num5 + num4, "X"] = array4[24];
						if (array3[24] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("X" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[24];
						}
						worksheet.Cells[num5 + num4, "Y"] = array4[25];
						if (array3[25] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("Y" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[25];
						}
						worksheet.Cells[num5 + num4, "Z"] = array4[26];
						if (array3[26] > 0)
						{
							((_Worksheet)worksheet).get_Range((object)("Z" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[26];
						}
						if (ExisteCodigo("examenesdefL", Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[11].Value)))
						{
							worksheet.Cells[num5 + num4, col[num7]] = "'" + FonasaDe(Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[11].Value));
							worksheet.Cells[num5 + num4, col[num7 + 1]] = Class4.NombreDe("P", Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[11].Value), "compacto");
						}
						else if (ExisteCodigo("insumosL", Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[11].Value)))
						{
							worksheet.Cells[num5 + num4, col[num7]] = "'" + FonasaDe(Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[11].Value));
							worksheet.Cells[num5 + num4, col[num7 + 1]] = Class4.NombreDe("I", Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[11].Value), "compacto");
						}
						worksheet.Cells[num5 + num4, col[num7 + 2]] = RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[12].Value);
						worksheet.Cells[num5 + num4, col[num7 + 3]] = RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[13].Value);
						worksheet.Cells[num5 + num4, col[num7 + 4]] = Class4.NombreDe("forma", Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[14].Value));
						worksheet.Cells[num5 + num4, col[num7 + 5]] = Class4.NombreDe("prestador", Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[15].Value));
						worksheet.Cells[num5 + num4, col[num7 + 6]] = RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[16].Value);
						worksheet.Cells[num5 + num4, col[num7 + 7]] = RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[17].Value);
						num4++;
					}
					else if (num13 == reg)
					{
						if (flag)
						{
							worksheet.Cells[num5 + num4, col[num7 + 1]] = "SubTotal";
							((_Worksheet)worksheet).get_Range((object)(col[num7 + 1] + (num5 + num4)), (object)Missing.Value).Font.Italic = true;
							((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + (num5 + num4)), (object)Missing.Value).Formula = "=suma(" + col[num7 + 2] + (num5 + num9) + ":" + col[num7 + 2] + (num5 + num4 - 1) + ")";
							((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + (num5 + num4)), (object)Missing.Value).Font.Bold = true;
							text5 = text5 + col[num7 + 2] + (num5 + num4);
							((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + (num5 + num4)), (object)Missing.Value).Formula = "=suma(" + col[num7 + 3] + (num5 + num9) + ":" + col[num7 + 3] + (num5 + num4 - 1) + ")";
							((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + (num5 + num4)), (object)Missing.Value).Font.Bold = true;
							text6 = text6 + col[num7 + 3] + (num5 + num4);
							num4++;
						}
						num10++;
					}
					else
					{
						if ((Operators.CompareString(left, "", TextCompare: false) == 0) | (Operators.CompareString(left, DGVSeleccionEPO.Rows[num13].Cells[0].Value.ToString(), TextCompare: false) != 0) | ((num8 == 0) | ((double)num8 != Conversions.ToDouble(DGVSeleccionEPO.Rows[num13].Cells[1].Value.ToString()))))
						{
							if ((Operators.CompareString(left, "", TextCompare: false) == 0) | (num8 == 0))
							{
								num9 = num4;
							}
							else
							{
								if (flag)
								{
									worksheet.Cells[num5 + num4, col[num7 + 1]] = "SubTotal";
									((_Worksheet)worksheet).get_Range((object)(col[num7 + 1] + (num5 + num4)), (object)Missing.Value).Font.Italic = true;
									((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + (num5 + num4)), (object)Missing.Value).Formula = "=suma(" + col[num7 + 2] + (num5 + num9) + ":" + col[num7 + 2] + (num5 + num4 - 1) + ")";
									((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + (num5 + num4)), (object)Missing.Value).Font.Bold = true;
									text5 = text5 + col[num7 + 2] + (num5 + num4) + "+";
									((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + (num5 + num4)), (object)Missing.Value).Formula = "=suma(" + col[num7 + 3] + (num5 + num9) + ":" + col[num7 + 3] + (num5 + num4 - 1) + ")";
									((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + (num5 + num4)), (object)Missing.Value).Font.Bold = true;
									text6 = text6 + col[num7 + 3] + (num5 + num4) + "+";
									num4++;
								}
								num10++;
								num9 = num4;
							}
							worksheet.Cells[num5 + num4, "A"] = array4[1];
							if (array3[1] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("A" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[1];
							}
							worksheet.Cells[num5 + num4, "B"] = array4[2];
							if (array3[2] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("B" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[2];
							}
							worksheet.Cells[num5 + num4, "C"] = array4[3];
							if (array3[3] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("C" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[3];
							}
							worksheet.Cells[num5 + num4, "D"] = array4[4];
							if (array3[4] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("D" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[4];
							}
							worksheet.Cells[num5 + num4, "E"] = array4[5];
							if (array3[5] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("E" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[5];
							}
							worksheet.Cells[num5 + num4, "F"] = array4[6];
							if (array3[6] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("F" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[6];
							}
							worksheet.Cells[num5 + num4, "G"] = array4[7];
							if (array3[7] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("G" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[7];
							}
							worksheet.Cells[num5 + num4, "H"] = array4[8];
							if (array3[8] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("H" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[8];
							}
							worksheet.Cells[num5 + num4, "I"] = array4[9];
							if (array3[9] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("I" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[9];
							}
							worksheet.Cells[num5 + num4, "J"] = array4[10];
							if (array3[10] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("J" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[10];
							}
							worksheet.Cells[num5 + num4, "K"] = array4[11];
							if (array3[11] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("K" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[11];
							}
							worksheet.Cells[num5 + num4, "L"] = array4[12];
							if (array3[12] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("L" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[12];
							}
							worksheet.Cells[num5 + num4, "M"] = array4[13];
							if (array3[13] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("M" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[13];
							}
							worksheet.Cells[num5 + num4, "N"] = array4[14];
							if (array3[14] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("N" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[14];
							}
							worksheet.Cells[num5 + num4, "O"] = array4[15];
							if (array3[15] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("O" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[15];
							}
							worksheet.Cells[num5 + num4, "P"] = array4[16];
							if (array3[16] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("P" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[16];
							}
							worksheet.Cells[num5 + num4, "Q"] = array4[17];
							if (array3[17] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("Q" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[17];
							}
							worksheet.Cells[num5 + num4, "R"] = array4[18];
							if (array3[18] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("R" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[18];
							}
							worksheet.Cells[num5 + num4, "S"] = array4[19];
							if (array3[19] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("S" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[19];
							}
							worksheet.Cells[num5 + num4, "T"] = array4[20];
							if (array3[20] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("T" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[20];
							}
							worksheet.Cells[num5 + num4, "U"] = array4[21];
							if (array3[21] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("U" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[21];
							}
							worksheet.Cells[num5 + num4, "V"] = array4[22];
							if (array3[22] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("V" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[22];
							}
							worksheet.Cells[num5 + num4, "W"] = array4[23];
							if (array3[23] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("W" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[23];
							}
							worksheet.Cells[num5 + num4, "X"] = array4[24];
							if (array3[24] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("X" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[24];
							}
							worksheet.Cells[num5 + num4, "Y"] = array4[25];
							if (array3[25] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("Y" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[25];
							}
							worksheet.Cells[num5 + num4, "Z"] = array4[26];
							if (array3[26] > 0)
							{
								((_Worksheet)worksheet).get_Range((object)("Z" + (num4 + num5)), (object)Missing.Value).ColumnWidth = array3[26];
							}
							left = Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[0].Value);
							num8 = Conversions.ToInteger(DGVSeleccionEPO.Rows[num13].Cells[1].Value);
						}
						if (ExisteCodigo("examenesdefL", Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[11].Value)))
						{
							worksheet.Cells[num5 + num4, col[num7]] = "'" + FonasaDe(Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[11].Value));
							worksheet.Cells[num5 + num4, col[num7 + 1]] = Class4.NombreDe("P", Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[11].Value), "compacto");
						}
						else if (ExisteCodigo("insumosL", Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[11].Value)))
						{
							worksheet.Cells[num5 + num4, col[num7]] = "'" + FonasaDe(Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[11].Value));
							worksheet.Cells[num5 + num4, col[num7 + 1]] = Class4.NombreDe("I", Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[11].Value), "compacto");
						}
						worksheet.Cells[num5 + num4, col[num7 + 2]] = RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[12].Value);
						worksheet.Cells[num5 + num4, col[num7 + 3]] = RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[13].Value);
						worksheet.Cells[num5 + num4, col[num7 + 4]] = Class4.NombreDe("forma", Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[14].Value));
						worksheet.Cells[num5 + num4, col[num7 + 5]] = Class4.NombreDe("prestador", Conversions.ToString(DGVSeleccionEPO.Rows[num13].Cells[15].Value));
						worksheet.Cells[num5 + num4, col[num7 + 6]] = RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[16].Value);
						worksheet.Cells[num5 + num4, col[num7 + 7]] = RuntimeHelpers.GetObjectValue(DGVSeleccionEPO.Rows[num13].Cells[17].Value);
						num11++;
						num4++;
					}
					TSPB.Value = (int)Math.Round((double)num13 / (double)reg * 100.0);
					num13++;
				}
				num5++;
				worksheet.Cells[num4 + num5, col[num7 + 1]] = "Total";
				((_Worksheet)worksheet).get_Range((object)(col[num7 + 1] + (num4 + num5)), (object)Missing.Value).Font.Italic = true;
				if (flag2)
				{
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + (num4 + num5)), (object)Missing.Value).Formula = "=suma(" + col[num7 + 2] + (num5 - 1) + ":" + col[num7 + 2] + (num4 + 6) + ")";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + (num4 + num5)), (object)Missing.Value).Formula = "=suma(" + col[num7 + 3] + (num5 - 1) + ":" + col[num7 + 3] + (num4 + 6) + ")";
					num11 = num4;
					num10 = 0;
				}
				else if (flag)
				{
					if ((Operators.CompareString(Strings.Right(text5, 1), "+", TextCompare: false) == 0) & (text5.Length > 1))
					{
						text5 = Strings.Left(text5, text5.Length - 1);
					}
					if ((Operators.CompareString(Strings.Right(text6, 1), "+", TextCompare: false) == 0) & (text6.Length > 1))
					{
						text6 = Strings.Left(text6, text6.Length - 1);
					}
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + (num4 + num5)), (object)Missing.Value).Formula = text5;
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + (num4 + num5)), (object)Missing.Value).Formula = text6;
				}
				else
				{
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + (num4 + num5)), (object)Missing.Value).Formula = "=suma(" + col[num7 + 2] + (num5 - 1) + ":" + col[num7 + 2] + (num4 + 6) + ")";
					((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + (num4 + num5)), (object)Missing.Value).Formula = "=suma(" + col[num7 + 3] + (num5 - 1) + ":" + col[num7 + 3] + (num4 + 6) + ")";
				}
				((_Worksheet)worksheet).get_Range((object)(col[num7 + 2] + (num4 + num5)), (object)Missing.Value).Font.Bold = true;
				((_Worksheet)worksheet).get_Range((object)(col[num7 + 3] + (num4 + num5)), (object)Missing.Value).Font.Bold = true;
				num5++;
				worksheet.Cells[num4 + num5, "A"] = "Exámenes= " + num11;
				num5++;
				if (num10 > 0)
				{
					worksheet.Cells[num4 + num5, "A"] = "Pacientes= " + num10;
				}
				worksheet.Application.Visible = true;
				if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
				{
					worksheet.SaveAs("c:\\nobel1.0\\informes\\resumen" + text4 + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
				}
				if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
				{
					worksheet.SaveAs("c:\\neolab2.0\\informes\\resumen" + text4 + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
				}
				TSPB.Value = 0;
				BGenerarEPO.Enabled = true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al generar informe", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TSPB.Value = 0;
				BGenerarEPO.Enabled = true;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void CBEElemento1_SelectedValueChanged(object sender, EventArgs e)
	{
		if (proceso)
		{
			return;
		}
		string left = NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null).ToString();
		int num = default;
		if (Operators.CompareString(left, "CBEElemento1", TextCompare: false) == 0)
		{
			CBEContenido1.Items.Clear();
			CBEContenido1.Items.Add("");
			num = NumeroDe(CBEElemento1.Text);
		}
		if (Operators.CompareString(left, "CBEElemento2", TextCompare: false) == 0)
		{
			CBEContenido2.Items.Clear();
			CBEContenido2.Items.Add("");
			num = NumeroDe(CBEElemento2.Text);
		}
		if (Operators.CompareString(left, "CBEElemento3", TextCompare: false) == 0)
		{
			CBEContenido3.Items.Clear();
			CBEContenido3.Items.Add("");
			num = NumeroDe(CBEElemento3.Text);
		}
		if (Operators.CompareString(left, "CBEElemento4", TextCompare: false) == 0)
		{
			CBEContenido4.Items.Clear();
			CBEContenido4.Items.Add("");
			num = NumeroDe(CBEElemento4.Text);
		}
		if (Operators.CompareString(left, "CBEElemento5", TextCompare: false) == 0)
		{
			CBEContenido5.Items.Clear();
			CBEContenido5.Items.Add("");
			num = NumeroDe(CBEElemento5.Text);
		}
		if (Operators.CompareString(left, "CBPElemento1", TextCompare: false) == 0)
		{
			CBPContenido1.Items.Clear();
			CBPContenido1.Items.Add("");
			num = NumeroDe(CBPElemento1.Text);
		}
		if (Operators.CompareString(left, "CBPElemento2", TextCompare: false) == 0)
		{
			CBPContenido2.Items.Clear();
			CBPContenido2.Items.Add("");
			num = NumeroDe(CBPElemento2.Text);
		}
		if (Operators.CompareString(left, "CBPElemento3", TextCompare: false) == 0)
		{
			CBPContenido3.Items.Clear();
			CBPContenido3.Items.Add("");
			num = NumeroDe(CBPElemento3.Text);
		}
		string cmdText;
		switch (num)
		{
		case 1:
		{
			cmdText = "SELECT nombre FROM elementos1L ORDER BY nombre";
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText, oleDbConnection3);
			using (oleDbConnection3)
			{
				oleDbConnection3.Open();
				OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
				if (!oleDbDataReader3.HasRows)
				{
					return;
				}
				while (oleDbDataReader3.Read())
				{
					if (Operators.CompareString(left, "CBEElemento1", TextCompare: false) == 0)
					{
						CBEContenido1.Items.Add(oleDbDataReader3["nombre"].ToString());
					}
					if (Operators.CompareString(left, "CBEElemento2", TextCompare: false) == 0)
					{
						CBEContenido2.Items.Add(oleDbDataReader3["nombre"].ToString());
					}
					if (Operators.CompareString(left, "CBEElemento3", TextCompare: false) == 0)
					{
						CBEContenido3.Items.Add(oleDbDataReader3["nombre"].ToString());
					}
					if (Operators.CompareString(left, "CBEElemento4", TextCompare: false) == 0)
					{
						CBEContenido4.Items.Add(oleDbDataReader3["nombre"].ToString());
					}
					if (Operators.CompareString(left, "CBEElemento5", TextCompare: false) == 0)
					{
						CBEContenido5.Items.Add(oleDbDataReader3["nombre"].ToString());
					}
					if (Operators.CompareString(left, "CBPElemento1", TextCompare: false) == 0)
					{
						CBPContenido1.Items.Add(oleDbDataReader3["nombre"].ToString());
					}
					if (Operators.CompareString(left, "CBPElemento2", TextCompare: false) == 0)
					{
						CBPContenido2.Items.Add(oleDbDataReader3["nombre"].ToString());
					}
					if (Operators.CompareString(left, "CBPElemento3", TextCompare: false) == 0)
					{
						CBPContenido3.Items.Add(oleDbDataReader3["nombre"].ToString());
					}
				}
				return;
			}
		}
		case 39:
		{
			cmdText = "SELECT nombre FROM examenesdefL WHERE habilitado= 1 ORDER BY nombre";
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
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
					if (Operators.CompareString(left, "CBEElemento1", TextCompare: false) == 0)
					{
						CBEContenido1.Items.Add(oleDbDataReader2["nombre"].ToString());
					}
					if (Operators.CompareString(left, "CBEElemento2", TextCompare: false) == 0)
					{
						CBEContenido2.Items.Add(oleDbDataReader2["nombre"].ToString());
					}
					if (Operators.CompareString(left, "CBEElemento3", TextCompare: false) == 0)
					{
						CBEContenido3.Items.Add(oleDbDataReader2["nombre"].ToString());
					}
					if (Operators.CompareString(left, "CBEElemento4", TextCompare: false) == 0)
					{
						CBEContenido4.Items.Add(oleDbDataReader2["nombre"].ToString());
					}
					if (Operators.CompareString(left, "CBEElemento5", TextCompare: false) == 0)
					{
						CBEContenido5.Items.Add(oleDbDataReader2["nombre"].ToString());
					}
					if (Operators.CompareString(left, "CBPElemento1", TextCompare: false) == 0)
					{
						CBPContenido1.Items.Add(oleDbDataReader2["nombre"].ToString());
					}
					if (Operators.CompareString(left, "CBPElemento2", TextCompare: false) == 0)
					{
						CBPContenido2.Items.Add(oleDbDataReader2["nombre"].ToString());
					}
					if (Operators.CompareString(left, "CBPElemento3", TextCompare: false) == 0)
					{
						CBPContenido3.Items.Add(oleDbDataReader2["nombre"].ToString());
					}
				}
				return;
			}
		}
		case 46:
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM agrupacionesL ORDER BY nombre", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						CBEContenido1.Items.Add(oleDbDataReader["nombre"].ToString());
					}
				}
				return;
			}
		}
		}
		cmdText = "SELECT nombre FROM elementosdetL WHERE numero= " + Conversions.ToString(num) + " ORDER BY nombre";
		OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText, oleDbConnection4);
		using (oleDbConnection4)
		{
			oleDbConnection4.Open();
			OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
			if (!oleDbDataReader4.HasRows)
			{
				return;
			}
			while (oleDbDataReader4.Read())
			{
				if (Operators.CompareString(left, "CBEElemento1", TextCompare: false) == 0)
				{
					CBEContenido1.Items.Add(oleDbDataReader4["nombre"].ToString());
				}
				if (Operators.CompareString(left, "CBEElemento2", TextCompare: false) == 0)
				{
					CBEContenido2.Items.Add(oleDbDataReader4["nombre"].ToString());
				}
				if (Operators.CompareString(left, "CBEElemento3", TextCompare: false) == 0)
				{
					CBEContenido3.Items.Add(oleDbDataReader4["nombre"].ToString());
				}
				if (Operators.CompareString(left, "CBEElemento4", TextCompare: false) == 0)
				{
					CBEContenido4.Items.Add(oleDbDataReader4["nombre"].ToString());
				}
				if (Operators.CompareString(left, "CBEElemento5", TextCompare: false) == 0)
				{
					CBEContenido5.Items.Add(oleDbDataReader4["nombre"].ToString());
				}
				if (Operators.CompareString(left, "CBPElemento1", TextCompare: false) == 0)
				{
					CBPContenido1.Items.Add(oleDbDataReader4["nombre"].ToString());
				}
				if (Operators.CompareString(left, "CBPElemento2", TextCompare: false) == 0)
				{
					CBPContenido2.Items.Add(oleDbDataReader4["nombre"].ToString());
				}
				if (Operators.CompareString(left, "CBPElemento3", TextCompare: false) == 0)
				{
					CBPContenido3.Items.Add(oleDbDataReader4["nombre"].ToString());
				}
			}
		}
	}

	private void CBAtendidos_SelectedValueChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBAtendidos.Text, "sin distinción", TextCompare: false) == 0)
		{
			CBEElemento1.Visible = false;
			CBEContenido1.Visible = false;
			CBEElemento2.Visible = false;
			CBEContenido2.Visible = false;
			LE2.Visible = false;
			CBEElemento3.Visible = false;
			CBEContenido3.Visible = false;
			LE3.Visible = false;
			CBEElemento4.Visible = false;
			CBEContenido4.Visible = false;
			LE4.Visible = false;
			CBEElemento5.Visible = false;
			CBEContenido5.Visible = false;
			LE5.Visible = false;
		}
		if (Operators.CompareString(CBAtendidos.Text, "agrupado por", TextCompare: false) == 0)
		{
			CBEElemento1.Visible = true;
			CBEContenido1.Visible = false;
			CBEElemento2.Visible = false;
			CBEContenido2.Visible = false;
			LE2.Visible = false;
			CBEElemento3.Visible = false;
			CBEContenido3.Visible = false;
			LE3.Visible = false;
			CBEElemento4.Visible = false;
			CBEContenido4.Visible = false;
			LE4.Visible = false;
			CBEElemento5.Visible = false;
			CBEContenido5.Visible = false;
			LE5.Visible = false;
		}
		if (Operators.CompareString(CBAtendidos.Text, "solamente de", TextCompare: false) == 0)
		{
			CBEElemento1.Visible = true;
			CBEContenido1.Visible = true;
			CBEElemento2.Visible = true;
			CBEContenido2.Visible = true;
			LE2.Visible = true;
			CBEElemento3.Visible = true;
			CBEContenido3.Visible = true;
			LE3.Visible = true;
			CBEElemento4.Visible = true;
			CBEContenido4.Visible = true;
			LE4.Visible = true;
			CBEElemento5.Visible = true;
			CBEContenido5.Visible = true;
			LE5.Visible = true;
		}
	}

	private void CBAlcanceEPO_SelectedValueChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBAlcanceEPO.Text, "sin distinción", TextCompare: false) == 0)
		{
			CBPElemento1.Visible = false;
			CBPContenido1.Visible = false;
			CBPElemento2.Visible = false;
			CBPContenido2.Visible = false;
			LP2.Visible = false;
			CBPElemento3.Visible = false;
			CBPContenido3.Visible = false;
			LP3.Visible = false;
		}
		if (Operators.CompareString(CBAlcanceEPO.Text, "solamente de", TextCompare: false) == 0)
		{
			CBPElemento1.Visible = true;
			CBPContenido1.Visible = true;
			CBPElemento2.Visible = true;
			CBPContenido2.Visible = true;
			LP2.Visible = true;
			CBPElemento3.Visible = true;
			CBPContenido3.Visible = true;
			LP3.Visible = true;
		}
	}

	private void CBValoriz_SelectedValueChanged(object sender, EventArgs e)
	{
		if ((Operators.CompareString(CBValoriz.Text, "valorizado por lista", TextCompare: false) == 0) | (Operators.CompareString(CBValoriz.Text, "valorizado por lista y pago", TextCompare: false) == 0))
		{
			LLista.Visible = true;
			CBLista.Visible = true;
			LPorc.Visible = true;
			TBNumero.Visible = true;
		}
		else
		{
			LLista.Visible = false;
			CBLista.Visible = false;
			LPorc.Visible = false;
			TBNumero.Visible = false;
		}
	}

	private void CBAlcance_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBAlcance.Text, "Pacientes atendidos", TextCompare: false) == 0)
		{
			BModificarDPA.Visible = true;
		}
		else
		{
			BModificarDPA.Visible = false;
		}
	}

	private void DGVSeleccionDPA_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex < 11)
		{
			e.Cancel = true;
		}
	}

	private void DGVPrefijados1_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex == -1)
		{
			return;
		}
		if (e.ColumnIndex == 1)
		{
			string text = "VD" + DGVPrefijados1.Rows[DGVPrefijados1.CurrentRow.Index].Cells[0].Value.ToString();
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM programacionesL WHERE codigo= '" + text + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					CBAtendidos.Text = oleDbDataReader["item1"].ToString();
					CBValoriz.Text = oleDbDataReader["item2"].ToString();
					CBEElemento1.Text = oleDbDataReader["item3"].ToString();
					CBEContenido1.Text = oleDbDataReader["item4"].ToString();
					LE2.Text = oleDbDataReader["item5"].ToString();
					CBEElemento2.Text = oleDbDataReader["item6"].ToString();
					CBEContenido2.Text = oleDbDataReader["item7"].ToString();
					LE3.Text = oleDbDataReader["item8"].ToString();
					CBEElemento3.Text = oleDbDataReader["item9"].ToString();
					CBEContenido3.Text = oleDbDataReader["item10"].ToString();
					LE4.Text = oleDbDataReader["item11"].ToString();
					CBEElemento4.Text = oleDbDataReader["item12"].ToString();
					CBEContenido4.Text = oleDbDataReader["item13"].ToString();
					LE5.Text = oleDbDataReader["item14"].ToString();
					CBEElemento5.Text = oleDbDataReader["item15"].ToString();
					CBEContenido5.Text = oleDbDataReader["item16"].ToString();
					CBLista.Text = oleDbDataReader["item17"].ToString();
					TBNumero.Text = oleDbDataReader["item18"].ToString();
					CBFecha.Text = oleDbDataReader["item19"].ToString();
					CBAlcance.Text = oleDbDataReader["item20"].ToString();
					if (Operators.ConditionalCompareObjectEqual(oleDbDataReader["item21"], "C", TextCompare: false))
					{
						CHComp.Checked = true;
					}
					else
					{
						CHComp.Checked = false;
					}
					TBCriterio1.Text = oleDbDataReader["item50"].ToString();
				}
				else
				{
					CBAtendidos.Text = "";
					CBValoriz.Text = "";
					CBEElemento1.Text = "";
					CBEContenido1.Text = "";
					LE2.Text = "";
					CBEElemento2.Text = "";
					CBEContenido2.Text = "";
					LE3.Text = "";
					CBEElemento3.Text = "";
					CBEContenido3.Text = "";
					LE4.Text = "";
					CBEElemento4.Text = "";
					CBEContenido4.Text = "";
					LE5.Text = "";
					CBEElemento5.Text = "";
					CBEContenido5.Text = "";
					CBLista.Text = "";
					TBNumero.Text = "";
					CBFecha.Text = "";
					CBAlcance.Text = "";
					CHComp.Checked = false;
					TBCriterio1.Text = "";
				}
			}
		}
		if (e.ColumnIndex == 2)
		{
			if (Operators.CompareString(Strings.Mid(perfil, 65, 1), "0", TextCompare: false) == 0)
			{
				return;
			}
			if (MessageBox.Show("actualizar criterio con esta configuración?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				string text2 = "VD" + DGVPrefijados1.Rows[e.RowIndex].Cells[0].Value.ToString();
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("DELETE FROM programacionesL WHERE codigo= '" + text2 + "'", oleDbConnection2);
				oleDbConnection2.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
				oleDbConnection2.Close();
				if (Operators.CompareString(TBCriterio1.Text, "", TextCompare: false) == 0)
				{
					TBCriterio1.Text = "Criterio " + DGVPrefijados1.Rows[e.RowIndex].Cells[0].Value.ToString();
				}
				string text3 = ((!CHComp.Checked) ? "" : "C");
				string text4 = "INSERT INTO programacionesL (codigo, item1, item2, item3, item4, item5, item6, item7, item8, item9, item10, item11, item12, item13, item14, item15, item16, item17, item18, item19, item20, item21, item50) VALUES ('";
				text4 = text4 + text2 + "', '" + CBAtendidos.Text + "', '" + CBValoriz.Text + "', '" + CBEElemento1.Text + "', '" + CBEContenido1.Text + "', '";
				text4 = text4 + LE2.Text + "', '" + CBEElemento2.Text + "', '" + CBEContenido2.Text + "', '";
				text4 = text4 + LE3.Text + "', '" + CBEElemento3.Text + "', '" + CBEContenido3.Text + "', '";
				text4 = text4 + LE4.Text + "', '" + CBEElemento4.Text + "', '" + CBEContenido4.Text + "', '";
				text4 = text4 + LE5.Text + "', '" + CBEElemento5.Text + "', '" + CBEContenido5.Text + "', '";
				text4 = text4 + CBLista.Text + "', '" + TBNumero.Text + "', '" + CBFecha.Text + "', '" + CBAlcance.Text + "', '" + text3 + "', '" + TBCriterio1.Text + "')";
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand3 = new OleDbCommand(text4, oleDbConnection3);
				oleDbConnection3.Open();
				object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				oleDbConnection3.Close();
				DGVPrefijados1.Rows[e.RowIndex].Cells[1].Value = TBCriterio1.Text;
			}
		}
		if (e.ColumnIndex == 3 && Operators.CompareString(Strings.Mid(perfil, 65, 1), "0", TextCompare: false) != 0 && MessageBox.Show("eliminar criterio prefijado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			string text5 = "VD" + DGVPrefijados1.Rows[e.RowIndex].Cells[0].Value.ToString();
			OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand4 = new OleDbCommand("DELETE FROM programacionesL WHERE codigo= '" + text5 + "'", oleDbConnection4);
			oleDbConnection4.Open();
			object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
			oleDbConnection4.Close();
			DGVPrefijados1.Rows[e.RowIndex].Cells[1].Value = "";
		}
	}

	public int NumeroDe(string nombre)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT numero FROM elementosdefL WHERE nombre= '" + nombre + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["numero"]);
			}
			return 0;
		}
	}

	public string CodigoDe(int numero, string nombre)
	{
		string cmdText = numero switch
		{
			1 => "SELECT codigo FROM elementos1L WHERE nombre= '" + nombre + "'", 
			39 => "SELECT codigo FROM examenesdefL WHERE nombre= '" + nombre + "'", 
			_ => "SELECT codigo FROM elementosdetL WHERE numero= " + Conversions.ToString(numero) + " AND nombre= '" + nombre + "'", 
		};
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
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

	public bool ExisteCodigo(string tabla, string codigo)
	{
		string cmdText = ((Operators.CompareString(tabla, "insumosL", TextCompare: false) != 0) ? ("SELECT codigo FROM " + tabla + " WHERE codigo= '" + codigo + "'") : ("SELECT codigo FROM elementosdetL WHERE numero= 18 AND codigo= '" + codigo + "'"));
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public string NombreDe(string tipo, string codigo)
	{
		if (Operators.CompareString(tipo, "P", TextCompare: false) == 0)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT compacto FROM examenesdefL WHERE codigo= '" + codigo + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					return Conversions.ToString(oleDbDataReader["compacto"]);
				}
				return string.Empty;
			}
		}
		if (Operators.CompareString(tipo, "C", TextCompare: false) == 0)
		{
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT compacto FROM elementosdetL WHERE numero= 16 AND codigo= '" + codigo + "'", oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					oleDbDataReader2.Read();
					return Conversions.ToString(oleDbDataReader2["compacto"]);
				}
				return string.Empty;
			}
		}
		string result = default;
		return result;
	}

	public string FonasaDe(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT generico FROM examenesdefL WHERE codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["generico"].ToString();
			}
			return string.Empty;
		}
	}

	public string FormaDe(string texto)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM elementosdetL WHERE numero= 22 AND nombre= '" + texto + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["codigo"].ToString();
			}
			return texto;
		}
	}

	public string PrestadorDe(string texto)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM elementosdetL WHERE numero= 21 AND nombre= '" + texto + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["codigo"].ToString();
			}
			return texto;
		}
	}

	public int ValorDe(string codigo, string lista, string factor)
	{
		if (!Versioned.IsNumeric(lista))
		{
			lista = Conversions.ToString(0);
		}
		if (!Versioned.IsNumeric(factor))
		{
			factor = "100";
		}
		float num = (float)(Conversions.ToDouble(factor) / 100.0);
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenescosL WHERE codigo= '" + codigo + "' AND lista= " + Conversions.ToString(Conversions.ToInteger(lista)), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return checked((int)Math.Round((float)Conversions.ToInteger(oleDbDataReader["valor"]) * num));
			}
			return 0;
		}
	}

	public int ExsHab()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT COUNT(codigo) AS cantidad FROM examenesdefL WHERE habilitado= 1", oleDbConnection);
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

	public string UltimoDe(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT numero FROM programacionesL WHERE codigo= '" + codigo + "' ORDER BY numero DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToString(Conversions.ToInteger(oleDbDataReader["numero"]));
			}
			return Conversions.ToString(0);
		}
	}

	public int ListaDe(int condicion, string valor)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM relacionesL WHERE tipo= 'R'", oleDbConnection);
		int result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					string value = oleDbDataReader["condicion1"].ToString();
					string left = oleDbDataReader["valor1"].ToString();
					if ((Conversions.ToDouble(value) == (double)condicion) & (Operators.CompareString(left, valor, TextCompare: false) == 0))
					{
						result = Conversions.ToInteger(oleDbDataReader["lista"]);
						return result;
					}
				}
			}
		}
		return result;
	}

	public bool EsDual(int lista)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT dual FROM listasL WHERE numero= " + Conversions.ToString(lista), oleDbConnection);
		bool result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				if (Conversions.ToInteger(oleDbDataReader["dual"]) == 1)
				{
					result = true;
					return result;
				}
				result = false;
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
