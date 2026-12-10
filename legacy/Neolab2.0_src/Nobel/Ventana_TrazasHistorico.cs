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
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace Nobel;

[DesignerGenerated]
public class Ventana_TrazasHistorico : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("DGVTrazas")]
	private DataGridView _DGVTrazas;

	[AccessedThroughProperty("LTabla")]
	private Label _LTabla;

	[AccessedThroughProperty("LUnico")]
	private Label _LUnico;

	[AccessedThroughProperty("LLinea")]
	private Label _LLinea;

	[AccessedThroughProperty("BImprimir")]
	private Button _BImprimir;

	[AccessedThroughProperty("GBConcepto")]
	private GroupBox _GBConcepto;

	[AccessedThroughProperty("BAgregar")]
	private Button _BAgregar;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBNota")]
	private TextBox _TBNota;

	[AccessedThroughProperty("LUsuario")]
	private Label _LUsuario;

	[AccessedThroughProperty("LEstacion")]
	private Label _LEstacion;

	[AccessedThroughProperty("LExamen")]
	private Label _LExamen;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("DGVHistorico")]
	private DataGridView _DGVHistorico;

	[AccessedThroughProperty("LCodigo")]
	private Label _LCodigo;

	[AccessedThroughProperty("LPaciente")]
	private Label _LPaciente;

	[AccessedThroughProperty("LHistorico")]
	private Label _LHistorico;

	[AccessedThroughProperty("LHis")]
	private Label _LHis;

	[AccessedThroughProperty("LCom")]
	private Label _LCom;

	[AccessedThroughProperty("CBNota")]
	private ComboBox _CBNota;

	[AccessedThroughProperty("GBCondicion")]
	private GroupBox _GBCondicion;

	[AccessedThroughProperty("BCambiarC")]
	private Button _BCambiarC;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("LVol")]
	private Label _LVol;

	[AccessedThroughProperty("LIni")]
	private Label _LIni;

	[AccessedThroughProperty("BEliminar")]
	private Button _BEliminar;

	[AccessedThroughProperty("BModificar")]
	private Button _BModificar;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("CBMotivo")]
	private ComboBox _CBMotivo;

	[AccessedThroughProperty("GBModificacion")]
	private GroupBox _GBModificacion;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TBFecha")]
	private TextBox _TBFecha;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("TBAccion")]
	private TextBox _TBAccion;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TBDetalle")]
	private TextBox _TBDetalle;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("TBEstacion")]
	private TextBox _TBEstacion;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("TBUsuario")]
	private TextBox _TBUsuario;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("TBHora")]
	private TextBox _TBHora;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("TBSecuencia")]
	private TextBox _TBSecuencia;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("CBCondicion")]
	private ComboBox _CBCondicion;

	[AccessedThroughProperty("GBEstado")]
	private GroupBox _GBEstado;

	[AccessedThroughProperty("CBEstado")]
	private ComboBox _CBEstado;

	[AccessedThroughProperty("BCambiarE")]
	private Button _BCambiarE;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	private string servidorlab;

	private string version;

	private string perfil;

	private string numeracion;

	private string ncorrel;

	private string actual;

	private bool volumen;

	private bool dual;

	private bool admin;

	private bool soporte;

	private DateTime finicio;

	private string[] parametros;

	private const int indice = 16;

	internal virtual DataGridView DGVTrazas
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVTrazas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVTrazas = value;
		}
	}

	internal virtual Label LTabla
	{
		[DebuggerNonUserCode]
		get
		{
			return _LTabla;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LTabla = value;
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

	internal virtual Label LLinea
	{
		[DebuggerNonUserCode]
		get
		{
			return _LLinea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LLinea = value;
		}
	}

	internal virtual Button BImprimir
	{
		[DebuggerNonUserCode]
		get
		{
			return _BImprimir;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BImprimir != null)
			{
				_BImprimir.Click -= BImprimir_Click;
			}
			_BImprimir = value;
			if (_BImprimir != null)
			{
				_BImprimir.Click += BImprimir_Click;
			}
		}
	}

	internal virtual GroupBox GBConcepto
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBConcepto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBConcepto = value;
		}
	}

	internal virtual Button BAgregar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAgregar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAgregar != null)
			{
				_BAgregar.Click -= BAgregar_Click;
			}
			_BAgregar = value;
			if (_BAgregar != null)
			{
				_BAgregar.Click += BAgregar_Click;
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

	internal virtual TextBox TBNota
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNota;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNota = value;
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

	internal virtual Label LEstacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEstacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEstacion = value;
		}
	}

	internal virtual Label LExamen
	{
		[DebuggerNonUserCode]
		get
		{
			return _LExamen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LExamen = value;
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
			if (_TabControl1 != null)
			{
				_TabControl1.Selected -= TabControl1_Selected;
			}
			_TabControl1 = value;
			if (_TabControl1 != null)
			{
				_TabControl1.Selected += TabControl1_Selected;
			}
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

	internal virtual DataGridView DGVHistorico
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVHistorico;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVHistorico = value;
		}
	}

	internal virtual Label LCodigo
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCodigo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LCodigo = value;
		}
	}

	internal virtual Label LPaciente
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPaciente;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPaciente = value;
		}
	}

	internal virtual Label LHistorico
	{
		[DebuggerNonUserCode]
		get
		{
			return _LHistorico;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LHistorico = value;
		}
	}

	internal virtual Label LHis
	{
		[DebuggerNonUserCode]
		get
		{
			return _LHis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LHis = value;
		}
	}

	internal virtual Label LCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LCom = value;
		}
	}

	internal virtual ComboBox CBNota
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBNota;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBNota = value;
		}
	}

	internal virtual GroupBox GBCondicion
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBCondicion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBCondicion = value;
		}
	}

	internal virtual Button BCambiarC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarC != null)
			{
				_BCambiarC.Click -= BCambiarC_Click;
			}
			_BCambiarC = value;
			if (_BCambiarC != null)
			{
				_BCambiarC.Click += BCambiarC_Click;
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

	internal virtual Label LVol
	{
		[DebuggerNonUserCode]
		get
		{
			return _LVol;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LVol = value;
		}
	}

	internal virtual Label LIni
	{
		[DebuggerNonUserCode]
		get
		{
			return _LIni;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LIni = value;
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
			}
			_BEliminar = value;
			if (_BEliminar != null)
			{
				_BEliminar.Click += BEliminar_Click;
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

	internal virtual ComboBox CBMotivo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBMotivo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBMotivo = value;
		}
	}

	internal virtual GroupBox GBModificacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBModificacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBModificacion = value;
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

	internal virtual TextBox TBFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFecha = value;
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

	internal virtual TextBox TBAccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAccion = value;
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

	internal virtual TextBox TBDetalle
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDetalle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDetalle = value;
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

	internal virtual TextBox TBEstacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEstacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEstacion = value;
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

	internal virtual TextBox TBHora
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBHora;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBHora = value;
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

	internal virtual TextBox TBSecuencia
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSecuencia;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSecuencia = value;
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

	internal virtual ComboBox CBCondicion
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBCondicion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBCondicion = value;
		}
	}

	internal virtual GroupBox GBEstado
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBEstado;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBEstado = value;
		}
	}

	internal virtual ComboBox CBEstado
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEstado;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBEstado = value;
		}
	}

	internal virtual Button BCambiarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarE != null)
			{
				_BCambiarE.Click -= BCambiarE_Click;
			}
			_BCambiarE = value;
			if (_BCambiarE != null)
			{
				_BCambiarE.Click += BCambiarE_Click;
			}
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

	public Ventana_TrazasHistorico()
	{
		Load += OperacionOrd_Load;
		__ENCList.Add(new WeakReference(this));
		parametros = new string[51];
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
		this.DGVTrazas = new System.Windows.Forms.DataGridView();
		this.LTabla = new System.Windows.Forms.Label();
		this.LUnico = new System.Windows.Forms.Label();
		this.LLinea = new System.Windows.Forms.Label();
		this._BImprimir = new System.Windows.Forms.Button();
		this._BImprimir.Click += new System.EventHandler(this.BImprimir_Click);
		this.GBConcepto = new System.Windows.Forms.GroupBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.CBNota = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.TBNota = new System.Windows.Forms.TextBox();
		this._BAgregar = new System.Windows.Forms.Button();
		this._BAgregar.Click += new System.EventHandler(this.BAgregar_Click);
		this.LUsuario = new System.Windows.Forms.Label();
		this.LEstacion = new System.Windows.Forms.Label();
		this.LExamen = new System.Windows.Forms.Label();
		this._TabControl1 = new System.Windows.Forms.TabControl();
		this._TabControl1.Selected += new System.Windows.Forms.TabControlEventHandler(this.TabControl1_Selected);
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this._BEliminar = new System.Windows.Forms.Button();
		this._BEliminar.Click += new System.EventHandler(this.BEliminar_Click);
		this._BModificar = new System.Windows.Forms.Button();
		this._BModificar.Click += new System.EventHandler(this.BModificar_Click);
		this.GBModificacion = new System.Windows.Forms.GroupBox();
		this.TBSecuencia = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.TBEstacion = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.TBUsuario = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.TBHora = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.TBFecha = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.TBAccion = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBDetalle = new System.Windows.Forms.TextBox();
		this.GBEstado = new System.Windows.Forms.GroupBox();
		this.CBEstado = new System.Windows.Forms.ComboBox();
		this._BCambiarE = new System.Windows.Forms.Button();
		this._BCambiarE.Click += new System.EventHandler(this.BCambiarE_Click);
		this.Label12 = new System.Windows.Forms.Label();
		this.GBCondicion = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.CBCondicion = new System.Windows.Forms.ComboBox();
		this.CBMotivo = new System.Windows.Forms.ComboBox();
		this._BCambiarC = new System.Windows.Forms.Button();
		this._BCambiarC.Click += new System.EventHandler(this.BCambiarC_Click);
		this.Label2 = new System.Windows.Forms.Label();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.LHistorico = new System.Windows.Forms.Label();
		this.DGVHistorico = new System.Windows.Forms.DataGridView();
		this.LCodigo = new System.Windows.Forms.Label();
		this.LPaciente = new System.Windows.Forms.Label();
		this.LHis = new System.Windows.Forms.Label();
		this.LCom = new System.Windows.Forms.Label();
		this.LVol = new System.Windows.Forms.Label();
		this.LIni = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DGVTrazas).BeginInit();
		this.GBConcepto.SuspendLayout();
		this._TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GBModificacion.SuspendLayout();
		this.GBEstado.SuspendLayout();
		this.GBCondicion.SuspendLayout();
		this.TabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVHistorico).BeginInit();
		this.SuspendLayout();
		this.DGVTrazas.AllowUserToAddRows = false;
		this.DGVTrazas.AllowUserToDeleteRows = false;
		this.DGVTrazas.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVTrazas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVTrazas = this.DGVTrazas;
		System.Drawing.Point location = new System.Drawing.Point(6, 27);
		dGVTrazas.Location = location;
		this.DGVTrazas.Name = "DGVTrazas";
		this.DGVTrazas.ReadOnly = true;
		this.DGVTrazas.RowHeadersVisible = false;
		this.DGVTrazas.RowHeadersWidth = 24;
		this.DGVTrazas.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVTrazas2 = this.DGVTrazas;
		System.Drawing.Size size = new System.Drawing.Size(925, 397);
		dGVTrazas2.Size = size;
		this.DGVTrazas.TabIndex = 92;
		this.LTabla.AutoSize = true;
		System.Windows.Forms.Label lTabla = this.LTabla;
		location = new System.Drawing.Point(618, 0);
		lTabla.Location = location;
		this.LTabla.Name = "LTabla";
		System.Windows.Forms.Label lTabla2 = this.LTabla;
		size = new System.Drawing.Size(13, 13);
		lTabla2.Size = size;
		this.LTabla.TabIndex = 93;
		this.LTabla.Text = "?";
		this.LTabla.Visible = false;
		this.LUnico.AutoSize = true;
		System.Windows.Forms.Label lUnico = this.LUnico;
		location = new System.Drawing.Point(681, 0);
		lUnico.Location = location;
		this.LUnico.Name = "LUnico";
		System.Windows.Forms.Label lUnico2 = this.LUnico;
		size = new System.Drawing.Size(13, 13);
		lUnico2.Size = size;
		this.LUnico.TabIndex = 94;
		this.LUnico.Text = "?";
		this.LUnico.Visible = false;
		this.LLinea.AutoSize = true;
		System.Windows.Forms.Label lLinea = this.LLinea;
		location = new System.Drawing.Point(810, 0);
		lLinea.Location = location;
		this.LLinea.Name = "LLinea";
		System.Windows.Forms.Label lLinea2 = this.LLinea;
		size = new System.Drawing.Size(13, 13);
		lLinea2.Size = size;
		this.LLinea.TabIndex = 95;
		this.LLinea.Text = "?";
		this.LLinea.Visible = false;
		System.Windows.Forms.Button bImprimir = this._BImprimir;
		location = new System.Drawing.Point(408, 427);
		bImprimir.Location = location;
		this._BImprimir.Name = "BImprimir";
		System.Windows.Forms.Button bImprimir2 = this._BImprimir;
		size = new System.Drawing.Size(78, 24);
		bImprimir2.Size = size;
		this._BImprimir.TabIndex = 96;
		this._BImprimir.Text = "Imprimir";
		this._BImprimir.UseVisualStyleBackColor = true;
		this.GBConcepto.BackColor = System.Drawing.Color.Transparent;
		this.GBConcepto.Controls.Add(this.Label4);
		this.GBConcepto.Controls.Add(this.CBNota);
		this.GBConcepto.Controls.Add(this.Label1);
		this.GBConcepto.Controls.Add(this.TBNota);
		this.GBConcepto.Controls.Add(this._BAgregar);
		System.Windows.Forms.GroupBox gBConcepto = this.GBConcepto;
		location = new System.Drawing.Point(7, 450);
		gBConcepto.Location = location;
		this.GBConcepto.Name = "GBConcepto";
		System.Windows.Forms.GroupBox gBConcepto2 = this.GBConcepto;
		size = new System.Drawing.Size(416, 72);
		gBConcepto2.Size = size;
		this.GBConcepto.TabIndex = 97;
		this.GBConcepto.TabStop = false;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(6, 18);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(61, 13);
		label2.Size = size;
		this.Label4.TabIndex = 100;
		this.Label4.Text = "Concepto";
		this.CBNota.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBNota.FormattingEnabled = true;
		this.CBNota.Items.AddRange(new object[3] { "", "Registro de Aviso", "Comentario" });
		System.Windows.Forms.ComboBox cBNota = this.CBNota;
		location = new System.Drawing.Point(73, 14);
		cBNota.Location = location;
		this.CBNota.Name = "CBNota";
		System.Windows.Forms.ComboBox cBNota2 = this.CBNota;
		size = new System.Drawing.Size(140, 21);
		cBNota2.Size = size;
		this.CBNota.TabIndex = 99;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(6, 46);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(65, 13);
		label4.Size = size;
		this.Label1.TabIndex = 98;
		this.Label1.Text = "Contenido";
		this.TBNota.BackColor = System.Drawing.SystemColors.Control;
		this.TBNota.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNota.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNota = this.TBNota;
		location = new System.Drawing.Point(73, 41);
		tBNota.Location = location;
		this.TBNota.MaxLength = 50;
		this.TBNota.Name = "TBNota";
		System.Windows.Forms.TextBox tBNota2 = this.TBNota;
		size = new System.Drawing.Size(328, 23);
		tBNota2.Size = size;
		this.TBNota.TabIndex = 98;
		System.Windows.Forms.Button bAgregar = this._BAgregar;
		location = new System.Drawing.Point(324, 12);
		bAgregar.Location = location;
		this._BAgregar.Name = "BAgregar";
		System.Windows.Forms.Button bAgregar2 = this._BAgregar;
		size = new System.Drawing.Size(78, 24);
		bAgregar2.Size = size;
		this._BAgregar.TabIndex = 97;
		this._BAgregar.Text = "Agregar";
		this._BAgregar.UseVisualStyleBackColor = true;
		this.LUsuario.AutoSize = true;
		System.Windows.Forms.Label lUsuario = this.LUsuario;
		location = new System.Drawing.Point(738, 0);
		lUsuario.Location = location;
		this.LUsuario.Name = "LUsuario";
		System.Windows.Forms.Label lUsuario2 = this.LUsuario;
		size = new System.Drawing.Size(13, 13);
		lUsuario2.Size = size;
		this.LUsuario.TabIndex = 98;
		this.LUsuario.Text = "?";
		this.LUsuario.Visible = false;
		this.LEstacion.AutoSize = true;
		System.Windows.Forms.Label lEstacion = this.LEstacion;
		location = new System.Drawing.Point(878, 0);
		lEstacion.Location = location;
		this.LEstacion.Name = "LEstacion";
		System.Windows.Forms.Label lEstacion2 = this.LEstacion;
		size = new System.Drawing.Size(13, 13);
		lEstacion2.Size = size;
		this.LEstacion.TabIndex = 99;
		this.LEstacion.Text = "?";
		this.LEstacion.Visible = false;
		this.LExamen.AutoSize = true;
		this.LExamen.BackColor = System.Drawing.Color.Transparent;
		this.LExamen.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lExamen = this.LExamen;
		location = new System.Drawing.Point(244, 5);
		lExamen.Location = location;
		this.LExamen.Name = "LExamen";
		System.Windows.Forms.Label lExamen2 = this.LExamen;
		size = new System.Drawing.Size(15, 16);
		lExamen2.Size = size;
		this.LExamen.TabIndex = 100;
		this.LExamen.Text = "?";
		this._TabControl1.Controls.Add(this.TabPage1);
		this._TabControl1.Controls.Add(this.TabPage2);
		this._TabControl1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TabControl tabControl = this._TabControl1;
		location = new System.Drawing.Point(31, 23);
		tabControl.Location = location;
		this._TabControl1.Name = "TabControl1";
		this._TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this._TabControl1;
		size = new System.Drawing.Size(946, 557);
		tabControl2.Size = size;
		this._TabControl1.TabIndex = 101;
		this.TabPage1.Controls.Add(this._BCancelar);
		this.TabPage1.Controls.Add(this._BAceptar);
		this.TabPage1.Controls.Add(this._BEliminar);
		this.TabPage1.Controls.Add(this._BModificar);
		this.TabPage1.Controls.Add(this._BImprimir);
		this.TabPage1.Controls.Add(this.DGVTrazas);
		this.TabPage1.Controls.Add(this.LExamen);
		this.TabPage1.Controls.Add(this.GBEstado);
		this.TabPage1.Controls.Add(this.GBCondicion);
		this.TabPage1.Controls.Add(this.GBConcepto);
		this.TabPage1.Controls.Add(this.GBModificacion);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(938, 531);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Trazabilidad";
		this.TabPage1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(822, 427);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(78, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 106;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		this._BCancelar.Visible = false;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(731, 427);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(78, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 105;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._BAceptar.Visible = false;
		System.Windows.Forms.Button bEliminar = this._BEliminar;
		location = new System.Drawing.Point(497, 427);
		bEliminar.Location = location;
		this._BEliminar.Name = "BEliminar";
		System.Windows.Forms.Button bEliminar2 = this._BEliminar;
		size = new System.Drawing.Size(78, 24);
		bEliminar2.Size = size;
		this._BEliminar.TabIndex = 103;
		this._BEliminar.Text = "Eliminar";
		this._BEliminar.UseVisualStyleBackColor = true;
		this._BEliminar.Visible = false;
		System.Windows.Forms.Button bModificar = this._BModificar;
		location = new System.Drawing.Point(319, 427);
		bModificar.Location = location;
		this._BModificar.Name = "BModificar";
		System.Windows.Forms.Button bModificar2 = this._BModificar;
		size = new System.Drawing.Size(78, 24);
		bModificar2.Size = size;
		this._BModificar.TabIndex = 102;
		this._BModificar.Text = "Modificar";
		this._BModificar.UseVisualStyleBackColor = true;
		this._BModificar.Visible = false;
		this.GBModificacion.Controls.Add(this.TBSecuencia);
		this.GBModificacion.Controls.Add(this.Label10);
		this.GBModificacion.Controls.Add(this.TBEstacion);
		this.GBModificacion.Controls.Add(this.Label9);
		this.GBModificacion.Controls.Add(this.TBUsuario);
		this.GBModificacion.Controls.Add(this.Label8);
		this.GBModificacion.Controls.Add(this.TBHora);
		this.GBModificacion.Controls.Add(this.Label7);
		this.GBModificacion.Controls.Add(this.TBFecha);
		this.GBModificacion.Controls.Add(this.Label6);
		this.GBModificacion.Controls.Add(this.TBAccion);
		this.GBModificacion.Controls.Add(this.Label5);
		this.GBModificacion.Controls.Add(this.TBDetalle);
		System.Windows.Forms.GroupBox gBModificacion = this.GBModificacion;
		location = new System.Drawing.Point(33, 450);
		gBModificacion.Location = location;
		this.GBModificacion.Name = "GBModificacion";
		System.Windows.Forms.GroupBox gBModificacion2 = this.GBModificacion;
		size = new System.Drawing.Size(866, 72);
		gBModificacion2.Size = size;
		this.GBModificacion.TabIndex = 104;
		this.GBModificacion.TabStop = false;
		this.GBModificacion.Visible = false;
		this.TBSecuencia.BackColor = System.Drawing.SystemColors.Control;
		this.TBSecuencia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSecuencia.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSecuencia = this.TBSecuencia;
		location = new System.Drawing.Point(673, 13);
		tBSecuencia.Location = location;
		this.TBSecuencia.MaxLength = 50;
		this.TBSecuencia.Name = "TBSecuencia";
		this.TBSecuencia.ReadOnly = true;
		System.Windows.Forms.TextBox tBSecuencia2 = this.TBSecuencia;
		size = new System.Drawing.Size(47, 23);
		tBSecuencia2.Size = size;
		this.TBSecuencia.TabIndex = 111;
		this.TBSecuencia.Visible = false;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label10;
		location = new System.Drawing.Point(739, 19);
		label5.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label6 = this.Label10;
		size = new System.Drawing.Size(54, 13);
		label6.Size = size;
		this.Label10.TabIndex = 110;
		this.Label10.Text = "Estación";
		this.TBEstacion.BackColor = System.Drawing.SystemColors.Control;
		this.TBEstacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEstacion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEstacion = this.TBEstacion;
		location = new System.Drawing.Point(799, 14);
		tBEstacion.Location = location;
		this.TBEstacion.MaxLength = 50;
		this.TBEstacion.Name = "TBEstacion";
		this.TBEstacion.ReadOnly = true;
		System.Windows.Forms.TextBox tBEstacion2 = this.TBEstacion;
		size = new System.Drawing.Size(47, 23);
		tBEstacion2.Size = size;
		this.TBEstacion.TabIndex = 109;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label9;
		location = new System.Drawing.Point(414, 18);
		label7.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label8 = this.Label9;
		size = new System.Drawing.Size(50, 13);
		label8.Size = size;
		this.Label9.TabIndex = 108;
		this.Label9.Text = "Usuario";
		this.TBUsuario.BackColor = System.Drawing.SystemColors.Control;
		this.TBUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUsuario.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUsuario = this.TBUsuario;
		location = new System.Drawing.Point(470, 13);
		tBUsuario.Location = location;
		this.TBUsuario.MaxLength = 50;
		this.TBUsuario.Name = "TBUsuario";
		this.TBUsuario.ReadOnly = true;
		System.Windows.Forms.TextBox tBUsuario2 = this.TBUsuario;
		size = new System.Drawing.Size(162, 23);
		tBUsuario2.Size = size;
		this.TBUsuario.TabIndex = 107;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label8;
		location = new System.Drawing.Point(224, 19);
		label9.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label10 = this.Label8;
		size = new System.Drawing.Size(34, 13);
		label10.Size = size;
		this.Label8.TabIndex = 106;
		this.Label8.Text = "Hora";
		this.TBHora.BackColor = System.Drawing.SystemColors.Control;
		this.TBHora.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBHora.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBHora = this.TBHora;
		location = new System.Drawing.Point(266, 14);
		tBHora.Location = location;
		this.TBHora.MaxLength = 50;
		this.TBHora.Name = "TBHora";
		System.Windows.Forms.TextBox tBHora2 = this.TBHora;
		size = new System.Drawing.Size(59, 23);
		tBHora2.Size = size;
		this.TBHora.TabIndex = 105;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label7;
		location = new System.Drawing.Point(18, 19);
		label11.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label12 = this.Label7;
		size = new System.Drawing.Size(40, 13);
		label12.Size = size;
		this.Label7.TabIndex = 104;
		this.Label7.Text = "Fecha";
		this.TBFecha.BackColor = System.Drawing.SystemColors.Control;
		this.TBFecha.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBFecha.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBFecha = this.TBFecha;
		location = new System.Drawing.Point(69, 14);
		tBFecha.Location = location;
		this.TBFecha.MaxLength = 50;
		this.TBFecha.Name = "TBFecha";
		System.Windows.Forms.TextBox tBFecha2 = this.TBFecha;
		size = new System.Drawing.Size(98, 23);
		tBFecha2.Size = size;
		this.TBFecha.TabIndex = 103;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label6;
		location = new System.Drawing.Point(18, 47);
		label13.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label14 = this.Label6;
		size = new System.Drawing.Size(44, 13);
		label14.Size = size;
		this.Label6.TabIndex = 102;
		this.Label6.Text = "Acción";
		this.TBAccion.BackColor = System.Drawing.SystemColors.Control;
		this.TBAccion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAccion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAccion = this.TBAccion;
		location = new System.Drawing.Point(69, 42);
		tBAccion.Location = location;
		this.TBAccion.MaxLength = 50;
		this.TBAccion.Name = "TBAccion";
		this.TBAccion.ReadOnly = true;
		System.Windows.Forms.TextBox tBAccion2 = this.TBAccion;
		size = new System.Drawing.Size(200, 23);
		tBAccion2.Size = size;
		this.TBAccion.TabIndex = 101;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label5;
		location = new System.Drawing.Point(304, 46);
		label15.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label16 = this.Label5;
		size = new System.Drawing.Size(47, 13);
		label16.Size = size;
		this.Label5.TabIndex = 100;
		this.Label5.Text = "Detalle";
		this.TBDetalle.BackColor = System.Drawing.SystemColors.Control;
		this.TBDetalle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBDetalle.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDetalle = this.TBDetalle;
		location = new System.Drawing.Point(357, 42);
		tBDetalle.Location = location;
		this.TBDetalle.MaxLength = 500;
		this.TBDetalle.Name = "TBDetalle";
		System.Windows.Forms.TextBox tBDetalle2 = this.TBDetalle;
		size = new System.Drawing.Size(489, 23);
		tBDetalle2.Size = size;
		this.TBDetalle.TabIndex = 99;
		this.GBEstado.Controls.Add(this.CBEstado);
		this.GBEstado.Controls.Add(this._BCambiarE);
		this.GBEstado.Controls.Add(this.Label12);
		System.Windows.Forms.GroupBox gBEstado = this.GBEstado;
		location = new System.Drawing.Point(741, 450);
		gBEstado.Location = location;
		this.GBEstado.Name = "GBEstado";
		System.Windows.Forms.GroupBox gBEstado2 = this.GBEstado;
		size = new System.Drawing.Size(189, 72);
		gBEstado2.Size = size;
		this.GBEstado.TabIndex = 107;
		this.GBEstado.TabStop = false;
		this.CBEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBEstado.FormattingEnabled = true;
		this.CBEstado.Items.AddRange(new object[5] { "", "Ingresado", "Solicitado", "Digitado", "Rechazado" });
		System.Windows.Forms.ComboBox cBEstado = this.CBEstado;
		location = new System.Drawing.Point(54, 14);
		cBEstado.Location = location;
		this.CBEstado.Name = "CBEstado";
		System.Windows.Forms.ComboBox cBEstado2 = this.CBEstado;
		size = new System.Drawing.Size(125, 21);
		cBEstado2.Size = size;
		this.CBEstado.TabIndex = 105;
		System.Windows.Forms.Button bCambiarE = this._BCambiarE;
		location = new System.Drawing.Point(53, 40);
		bCambiarE.Location = location;
		this._BCambiarE.Name = "BCambiarE";
		System.Windows.Forms.Button bCambiarE2 = this._BCambiarE;
		size = new System.Drawing.Size(78, 24);
		bCambiarE2.Size = size;
		this._BCambiarE.TabIndex = 102;
		this._BCambiarE.Text = "Cambiar";
		this._BCambiarE.UseVisualStyleBackColor = true;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label12;
		location = new System.Drawing.Point(6, 18);
		label17.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label18 = this.Label12;
		size = new System.Drawing.Size(45, 13);
		label18.Size = size;
		this.Label12.TabIndex = 100;
		this.Label12.Text = "Estado";
		this.GBCondicion.Controls.Add(this.Label3);
		this.GBCondicion.Controls.Add(this.CBCondicion);
		this.GBCondicion.Controls.Add(this.CBMotivo);
		this.GBCondicion.Controls.Add(this._BCambiarC);
		this.GBCondicion.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox gBCondicion = this.GBCondicion;
		location = new System.Drawing.Point(422, 450);
		gBCondicion.Location = location;
		this.GBCondicion.Name = "GBCondicion";
		System.Windows.Forms.GroupBox gBCondicion2 = this.GBCondicion;
		size = new System.Drawing.Size(320, 72);
		gBCondicion2.Size = size;
		this.GBCondicion.TabIndex = 101;
		this.GBCondicion.TabStop = false;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label3;
		location = new System.Drawing.Point(8, 46);
		label19.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label20 = this.Label3;
		size = new System.Drawing.Size(46, 13);
		label20.Size = size;
		this.Label3.TabIndex = 106;
		this.Label3.Text = "Causal";
		this.CBCondicion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBCondicion.FormattingEnabled = true;
		this.CBCondicion.Items.AddRange(new object[4] { "", "Recepcionado", "Intermedio", "Rechazado" });
		System.Windows.Forms.ComboBox cBCondicion = this.CBCondicion;
		location = new System.Drawing.Point(76, 14);
		cBCondicion.Location = location;
		this.CBCondicion.Name = "CBCondicion";
		System.Windows.Forms.ComboBox cBCondicion2 = this.CBCondicion;
		size = new System.Drawing.Size(125, 21);
		cBCondicion2.Size = size;
		this.CBCondicion.TabIndex = 105;
		this.CBMotivo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBMotivo.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBMotivo = this.CBMotivo;
		location = new System.Drawing.Point(76, 42);
		cBMotivo.Location = location;
		this.CBMotivo.Name = "CBMotivo";
		System.Windows.Forms.ComboBox cBMotivo2 = this.CBMotivo;
		size = new System.Drawing.Size(233, 21);
		cBMotivo2.Size = size;
		this.CBMotivo.TabIndex = 104;
		System.Windows.Forms.Button bCambiarC = this._BCambiarC;
		location = new System.Drawing.Point(232, 13);
		bCambiarC.Location = location;
		this._BCambiarC.Name = "BCambiarC";
		System.Windows.Forms.Button bCambiarC2 = this._BCambiarC;
		size = new System.Drawing.Size(78, 24);
		bCambiarC2.Size = size;
		this._BCambiarC.TabIndex = 102;
		this._BCambiarC.Text = "Cambiar";
		this._BCambiarC.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label2;
		location = new System.Drawing.Point(8, 18);
		label21.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label22 = this.Label2;
		size = new System.Drawing.Size(63, 13);
		label22.Size = size;
		this.Label2.TabIndex = 100;
		this.Label2.Text = "Condición";
		this.TabPage2.Controls.Add(this.LHistorico);
		this.TabPage2.Controls.Add(this.DGVHistorico);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(938, 531);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Histórico";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.LHistorico.AutoSize = true;
		this.LHistorico.BackColor = System.Drawing.Color.Transparent;
		this.LHistorico.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lHistorico = this.LHistorico;
		location = new System.Drawing.Point(244, 9);
		lHistorico.Location = location;
		this.LHistorico.Name = "LHistorico";
		System.Windows.Forms.Label lHistorico2 = this.LHistorico;
		size = new System.Drawing.Size(15, 16);
		lHistorico2.Size = size;
		this.LHistorico.TabIndex = 101;
		this.LHistorico.Text = "?";
		this.DGVHistorico.AllowUserToAddRows = false;
		this.DGVHistorico.AllowUserToDeleteRows = false;
		this.DGVHistorico.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVHistorico.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVHistorico = this.DGVHistorico;
		location = new System.Drawing.Point(25, 37);
		dGVHistorico.Location = location;
		this.DGVHistorico.Name = "DGVHistorico";
		this.DGVHistorico.ReadOnly = true;
		this.DGVHistorico.RowHeadersVisible = false;
		this.DGVHistorico.RowHeadersWidth = 24;
		this.DGVHistorico.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVHistorico2 = this.DGVHistorico;
		size = new System.Drawing.Size(885, 462);
		dGVHistorico2.Size = size;
		this.DGVHistorico.TabIndex = 93;
		this.LCodigo.AutoSize = true;
		System.Windows.Forms.Label lCodigo = this.LCodigo;
		location = new System.Drawing.Point(32, 0);
		lCodigo.Location = location;
		this.LCodigo.Name = "LCodigo";
		System.Windows.Forms.Label lCodigo2 = this.LCodigo;
		size = new System.Drawing.Size(13, 13);
		lCodigo2.Size = size;
		this.LCodigo.TabIndex = 102;
		this.LCodigo.Text = "?";
		this.LCodigo.Visible = false;
		this.LPaciente.AutoSize = true;
		System.Windows.Forms.Label lPaciente = this.LPaciente;
		location = new System.Drawing.Point(933, 0);
		lPaciente.Location = location;
		this.LPaciente.Name = "LPaciente";
		System.Windows.Forms.Label lPaciente2 = this.LPaciente;
		size = new System.Drawing.Size(13, 13);
		lPaciente2.Size = size;
		this.LPaciente.TabIndex = 103;
		this.LPaciente.Text = "?";
		this.LPaciente.Visible = false;
		this.LHis.AutoSize = true;
		System.Windows.Forms.Label lHis = this.LHis;
		location = new System.Drawing.Point(121, 0);
		lHis.Location = location;
		this.LHis.Name = "LHis";
		System.Windows.Forms.Label lHis2 = this.LHis;
		size = new System.Drawing.Size(13, 13);
		lHis2.Size = size;
		this.LHis.TabIndex = 104;
		this.LHis.Text = "?";
		this.LHis.Visible = false;
		this.LCom.AutoSize = true;
		System.Windows.Forms.Label lCom = this.LCom;
		location = new System.Drawing.Point(140, 0);
		lCom.Location = location;
		this.LCom.Name = "LCom";
		System.Windows.Forms.Label lCom2 = this.LCom;
		size = new System.Drawing.Size(13, 13);
		lCom2.Size = size;
		this.LCom.TabIndex = 105;
		this.LCom.Text = "?";
		this.LCom.Visible = false;
		this.LVol.AutoSize = true;
		System.Windows.Forms.Label lVol = this.LVol;
		location = new System.Drawing.Point(358, 9);
		lVol.Location = location;
		this.LVol.Name = "LVol";
		System.Windows.Forms.Label lVol2 = this.LVol;
		size = new System.Drawing.Size(13, 13);
		lVol2.Size = size;
		this.LVol.TabIndex = 106;
		this.LVol.Text = "?";
		this.LVol.Visible = false;
		this.LIni.AutoSize = true;
		System.Windows.Forms.Label lIni = this.LIni;
		location = new System.Drawing.Point(422, 9);
		lIni.Location = location;
		this.LIni.Name = "LIni";
		System.Windows.Forms.Label lIni2 = this.LIni;
		size = new System.Drawing.Size(13, 13);
		lIni2.Size = size;
		this.LIni.TabIndex = 107;
		this.LIni.Text = "?";
		this.LIni.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 596);
		this.ClientSize = size;
		this.Controls.Add(this.LIni);
		this.Controls.Add(this.LVol);
		this.Controls.Add(this.LCom);
		this.Controls.Add(this.LHis);
		this.Controls.Add(this.LPaciente);
		this.Controls.Add(this.LCodigo);
		this.Controls.Add(this._TabControl1);
		this.Controls.Add(this.LEstacion);
		this.Controls.Add(this.LUsuario);
		this.Controls.Add(this.LLinea);
		this.Controls.Add(this.LUnico);
		this.Controls.Add(this.LTabla);
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "Ventana_TrazasHistorico";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "[Trazabilidad de Atenciones e Histórico del Examen]";
		((System.ComponentModel.ISupportInitialize)this.DGVTrazas).EndInit();
		this.GBConcepto.ResumeLayout(false);
		this.GBConcepto.PerformLayout();
		this._TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.GBModificacion.ResumeLayout(false);
		this.GBModificacion.PerformLayout();
		this.GBEstado.ResumeLayout(false);
		this.GBEstado.PerformLayout();
		this.GBCondicion.ResumeLayout(false);
		this.GBCondicion.PerformLayout();
		this.TabPage2.ResumeLayout(false);
		this.TabPage2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVHistorico).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void OperacionOrd_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			version = MyProject.Forms.Menu00_Base.LVersion.Text;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			version = MyProject.Forms.Menu00_Base.LVersionNeo.Text;
		}
		admin = Class4.EsAdmin(MyProject.Forms.Menu00_Base.TSSLUsuario.Text);
		soporte = Class4.EsSoporte(MyProject.Forms.Menu00_Base.TSSLUsuario.Text);
		if (Operators.CompareString(LVol.Text, "0", TextCompare: false) == 0)
		{
			volumen = false;
		}
		else
		{
			volumen = true;
		}
		if (Operators.CompareString(LVol.Text, "2", TextCompare: false) == 0)
		{
			dual = true;
		}
		else
		{
			dual = false;
		}
		finicio = Conversions.ToDate(LIni.Text);
		FijarColumnas();
		if (Operators.CompareString(LLinea.Text, "0", TextCompare: false) == 0)
		{
			TabControl1.Visible = false;
		}
		if (Operators.CompareString(LCom.Text, "1", TextCompare: false) == 0)
		{
			BAgregar.Enabled = true;
		}
		else
		{
			BAgregar.Enabled = false;
		}
		if ((Operators.CompareString(LCom.Text, "1", TextCompare: false) == 0) & (admin | soporte))
		{
			BModificar.Visible = true;
		}
		else
		{
			BModificar.Visible = false;
		}
		if ((Operators.CompareString(LCom.Text, "1", TextCompare: false) == 0) & (admin | soporte))
		{
			BEliminar.Visible = true;
		}
		else
		{
			BEliminar.Visible = false;
		}
		LeerCondiciones();
		LeerTrazas();
		LeerCondicion();
		LeerEstado();
		if (Operators.CompareString(LHis.Text, "1", TextCompare: false) == 0)
		{
			BuscarHistorico();
		}
	}

	public void FijarColumnas()
	{
		DataGridView dGVTrazas = DGVTrazas;
		dGVTrazas.Columns.Clear();
		dGVTrazas.Columns.Add("Fecha", "Fecha");
		dGVTrazas.Columns[0].Width = 75;
		dGVTrazas.Columns.Add("Hora", "Hora");
		dGVTrazas.Columns[1].Width = 45;
		dGVTrazas.Columns.Add("Accion", "Accion");
		dGVTrazas.Columns[2].Width = 200;
		dGVTrazas.Columns.Add("Detalle", "Detalle");
		dGVTrazas.Columns[3].Width = 480;
		dGVTrazas.Columns.Add("Usuario", "Usuario");
		dGVTrazas.Columns[4].Width = 95;
		dGVTrazas.Columns.Add("Estacion", "PC");
		dGVTrazas.Columns[5].Width = 30;
		dGVTrazas.Columns.Add("version", "version");
		dGVTrazas.Columns[6].Width = 75;
		dGVTrazas.Columns.Add("secuencia", "secuencia");
		dGVTrazas.Columns[7].Visible = false;
		dGVTrazas.Columns.Add("", "");
		dGVTrazas.Columns[8].Width = 20;
		dGVTrazas.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVTrazas = null;
	}

	public void FijarColumnasHistorico(string examen)
	{
		DataGridView dGVHistorico = DGVHistorico;
		dGVHistorico.Columns.Clear();
		dGVHistorico.Columns.Add("Fecha", "Fecha");
		dGVHistorico.Columns[0].Width = 80;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + examen + "' AND (tipo= 'Prestación' OR tipo= 'Característica' OR tipo= 'Antibiótico') ORDER BY ingresoy", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				int num = 1;
				string text = default;
				while (oleDbDataReader.Read())
				{
					parametros[num] = oleDbDataReader["texto1"].ToString();
					if (Operators.ConditionalCompareObjectEqual(oleDbDataReader["tipo"], "Prestación", TextCompare: false))
					{
						text = Class4.NombreDe("P", oleDbDataReader["texto1"].ToString(), "compacto");
					}
					if (Operators.ConditionalCompareObjectEqual(oleDbDataReader["tipo"], "Característica", TextCompare: false))
					{
						text = Class4.NombreDe("C", oleDbDataReader["texto1"].ToString(), "compacto");
					}
					if (Operators.ConditionalCompareObjectEqual(oleDbDataReader["tipo"], "Antibiótico", TextCompare: false))
					{
						text = Class4.NombreDe("A", oleDbDataReader["texto1"].ToString(), "compacto");
					}
					dGVHistorico.Columns.Add(text, text);
					dGVHistorico.Columns[num].Width = 100;
					num = checked(num + 1);
				}
			}
		}
		dGVHistorico.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVHistorico = null;
	}

	public void LeerCondiciones()
	{
		CBMotivo.Items.Clear();
		CBMotivo.Items.Add("");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM condicionesL ORDER BY descripcion", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBMotivo.Items.Add(oleDbDataReader["descripcion"].ToString());
				}
			}
		}
	}

	public void LeerTrazas()
	{
		DGVTrazas.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM logsL" + LTabla.Text + " WHERE unico= " + LUnico.Text + " AND linea= " + LLinea.Text + " ORDER BY fecha, secuencia", oleDbConnection);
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
				string text = oleDbDataReader["fecha"].ToString();
				string text2 = "";
				if (text.Length > 10)
				{
					text2 = Strings.Mid(text, 9, 2) + ":" + Strings.Mid(text, 11, 2);
					text = Strings.Mid(text, 7, 2) + "." + Strings.Mid(text, 5, 2) + "." + Strings.Mid(text, 1, 4);
				}
				string text3 = oleDbDataReader["detalle"].ToString();
				if (Operators.CompareString(text3, "", TextCompare: false) == 0)
				{
					DGVTrazas.Rows.Add(text, text2, oleDbDataReader["accion"].ToString(), "", Class4.NombreDeUsuario(oleDbDataReader["usuario"].ToString()), oleDbDataReader["estacion"].ToString(), oleDbDataReader["version"].ToString(), oleDbDataReader["secuencia"].ToString());
					continue;
				}
				int length = text3.Length;
				int num = 1;
				while (true)
				{
					int num2 = num;
					int num3 = length;
					if (num2 > num3)
					{
						break;
					}
					if (num == 1)
					{
						DGVTrazas.Rows.Add(text, text2, oleDbDataReader["accion"].ToString(), Strings.Mid(text3, num, 70), Class4.NombreDeUsuario(oleDbDataReader["usuario"].ToString()), oleDbDataReader["estacion"].ToString(), oleDbDataReader["version"].ToString(), oleDbDataReader["secuencia"].ToString());
					}
					else
					{
						DGVTrazas.Rows.Add("", "", "", Strings.Mid(text3, num, 70), "", "", "", "");
					}
					num = checked(num + 70);
				}
			}
		}
	}

	public void LeerCondicion()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT condicion FROM peticionesL" + LTabla.Text + " WHERE unico= " + LUnico.Text + " AND linea= " + LLinea.Text, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				CBCondicion.Text = oleDbDataReader["condicion"].ToString();
				CBMotivo.Text = "";
			}
		}
	}

	public void LeerEstado()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT estado FROM peticionesL" + LTabla.Text + " WHERE unico= " + LUnico.Text + " AND linea= " + LLinea.Text, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				if ((Operators.CompareString(oleDbDataReader["estado"].ToString(), "Ingresado", TextCompare: false) == 0) | (Operators.CompareString(oleDbDataReader["estado"].ToString(), "Solicitado", TextCompare: false) == 0) | (Operators.CompareString(oleDbDataReader["estado"].ToString(), "Digitado", TextCompare: false) == 0))
				{
					CBEstado.Text = oleDbDataReader["estado"].ToString();
					BCambiarE.Enabled = true;
				}
				else
				{
					CBEstado.Text = "";
					BCambiarE.Enabled = false;
				}
			}
		}
	}

	private void BuscarHistorico()
	{
		FijarColumnasHistorico(LCodigo.Text);
		checked
		{
			if (!volumen)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE idpaciente= " + Conversions.ToString(Conversions.ToInteger(LPaciente.Text)) + " ORDER BY fabsoluta DESC", oleDbConnection);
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
						string text = Strings.Format(Conversions.ToInteger(oleDbDataReader["dd"]), "00") + "." + Strings.Format(Conversions.ToInteger(oleDbDataReader["mm"]), "00") + "." + oleDbDataReader["aa"].ToString();
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM peticionesL" + oleDbDataReader["tabla"].ToString() + " WHERE examen= '" + LCodigo.Text + "' AND unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND estado= 'Validado'", oleDbConnection);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (!oleDbDataReader2.HasRows)
							{
								continue;
							}
							DGVHistorico.Rows.Add(text);
							int index = DGVHistorico.Rows.Count - 1;
							while (oleDbDataReader2.Read())
							{
								int num = 1;
								int num3;
								int num4;
								do
								{
									string text2 = oleDbDataReader2[num + 16].ToString();
									if (Operators.CompareString(text2, "", TextCompare: false) == 0)
									{
										break;
									}
									string value = Strings.Mid(text2, 5, 15).Trim();
									string value2 = "";
									int i;
									for (i = 21; (Operators.CompareString(Strings.Mid(text2, i, 1), "|", TextCompare: false) != 0) & (i < text2.Length); i++)
									{
									}
									if (i > 21)
									{
										value2 = Strings.Mid(Strings.Mid(text2, 21, i - 21), 1, 37);
									}
									int num2 = Array.IndexOf(parametros, value);
									if (num2 != -1)
									{
										DGVHistorico.Rows[index].Cells[num2].Value = value2;
									}
									num++;
									num3 = num;
									num4 = 50;
								}
								while (num3 <= num4);
							}
						}
					}
					return;
				}
			}
			int year = finicio.Year;
			int year2 = DateTime.Now.Year;
			for (int num5 = year2; num5 <= year; num5--)
			{
				string text3 = num5.ToString();
				if (dual & (Operators.CompareString(text3, DateAndTime.Now.Year.ToString(), TextCompare: false) == 0))
				{
					text3 = "";
				}
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM ordenesL" + text3 + " WHERE idpaciente= " + Conversions.ToString(Conversions.ToInteger(LPaciente.Text)) + " ORDER BY fabsoluta DESC", oleDbConnection3);
				using (oleDbConnection3)
				{
					oleDbConnection3.Open();
					OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
					if (oleDbDataReader3.HasRows)
					{
						while (oleDbDataReader3.Read())
						{
							string text4 = Strings.Format(Conversions.ToInteger(oleDbDataReader3["dd"]), "00") + "." + Strings.Format(Conversions.ToInteger(oleDbDataReader3["mm"]), "00") + "." + oleDbDataReader3["aa"].ToString();
							OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM peticionesL" + oleDbDataReader3["tabla"].ToString() + " WHERE examen= '" + LCodigo.Text + "' AND unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["unico"])) + " AND estado= 'Validado'", oleDbConnection3);
							using (oleDbConnection4)
							{
								oleDbConnection4.Open();
								OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
								if (!oleDbDataReader4.HasRows)
								{
									continue;
								}
								DGVHistorico.Rows.Add(text4);
								int index2 = DGVHistorico.Rows.Count - 1;
								while (oleDbDataReader4.Read())
								{
									int num6 = 1;
									int num8;
									int num4;
									do
									{
										string text5 = oleDbDataReader4[num6 + 16].ToString();
										if (Operators.CompareString(text5, "", TextCompare: false) == 0)
										{
											break;
										}
										string value3 = Strings.Mid(text5, 5, 15).Trim();
										string value4 = "";
										int j;
										for (j = 21; (Operators.CompareString(Strings.Mid(text5, j, 1), "|", TextCompare: false) != 0) & (j < text5.Length); j++)
										{
										}
										if (j > 21)
										{
											value4 = Strings.Mid(Strings.Mid(text5, 21, j - 21), 1, 37);
										}
										int num7 = Array.IndexOf(parametros, value3);
										if (num7 != -1)
										{
											DGVHistorico.Rows[index2].Cells[num7].Value = value4;
										}
										num6++;
										num8 = num6;
										num4 = 50;
									}
									while (num8 <= num4);
								}
							}
						}
					}
				}
			}
		}
	}

	private void BAgregar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBNota.Text, "", TextCompare: false) != 0)
		{
			string text = CBNota.Text;
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				text = "Nota agregada";
			}
			string text2 = "INSERT INTO logsL" + LTabla.Text + " (fecha, hora, accion, detalle, unico, linea, usuario, estacion, version, secuencia) ";
			text2 = text2 + "VALUES ('" + Strings.Format(DateTime.Now.Year) + Strings.Format(DateTime.Now.Month, "00") + Strings.Format(DateTime.Now.Day, "00") + Strings.Format(DateTime.Now.Hour, "00") + Strings.Format(DateTime.Now.Minute, "00") + "' ,'', '";
			text2 = text2 + text + "', '" + TBNota.Text + "', " + Conversions.ToString(Conversions.ToInteger(LUnico.Text)) + ", " + Conversions.ToString(Conversions.ToInteger(LLinea.Text)) + ", '" + Class4.CodigoDeUsuario(LUsuario.Text) + "', '" + LEstacion.Text + "', '" + version + "', 1)";
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(text2, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			TBNota.Text = "";
			LeerTrazas();
		}
	}

	private void BCambiarC_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBCondicion.Text, "", TextCompare: false) != 0 && MessageBox.Show("cambiar examen a condición de " + CBMotivo.Text + "?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			string text = "";
			if (Operators.CompareString(CBCondicion.Text, "Rechazado", TextCompare: false) == 0)
			{
				text = "estado= 'Rechazado', ";
			}
			text = "estado= '" + CBCondicion.Text + "', ";
			string cmdText = "UPDATE peticionesL" + LTabla.Text + " SET " + text + "condicion= '" + CBCondicion.Text + "' WHERE unico= " + Conversions.ToString(Conversions.ToInteger(LUnico.Text)) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(LLinea.Text));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			string text2 = "";
			string text3 = "";
			text2 = "Recepción de Muestra";
			text3 = CBMotivo.Text;
			cmdText = "INSERT INTO logsL" + LTabla.Text + " (fecha, hora, accion, detalle, unico, linea, usuario, estacion, version, secuencia) ";
			cmdText = cmdText + "VALUES ('" + DateTime.Now.Year + DateTime.Now.Month.ToString("00") + DateTime.Now.Day.ToString("00") + DateTime.Now.Hour.ToString("00") + DateTime.Now.Minute.ToString("00") + "' ,'', '";
			cmdText = cmdText + text2 + "', '" + text3 + "', " + Conversions.ToString(Conversions.ToInteger(LUnico.Text)) + ", " + Conversions.ToString(Conversions.ToInteger(LLinea.Text)) + ", '" + Class4.CodigoDeUsuario(LUsuario.Text) + "', '" + LEstacion.Text + "', '" + version + "', 1)";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			string sInsert = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00");
			string sDest = Fh3dDe(LTabla.Text, Conversions.ToInteger(LUnico.Text));
			StringType.MidStmtStr(ref sDest, 17, 12, sInsert);
			cmdText = "UPDATE ordenesL" + LTabla.Text + " SET fh3d= '" + sDest + "' WHERE unico= " + Conversions.ToString(Conversions.ToInteger(LUnico.Text));
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerTrazas();
		}
	}

	private void BCambiarE_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBEstado.Text, "", TextCompare: false) != 0 && MessageBox.Show("cambiar examen a estado de " + CBEstado.Text + "?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			string cmdText = "UPDATE peticionesL" + LTabla.Text + " SET estado= '" + CBEstado.Text + "' WHERE unico= " + Conversions.ToString(Conversions.ToInteger(LUnico.Text)) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(LLinea.Text));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			string text = "Cambio de Estado";
			string text2 = CBEstado.Text;
			cmdText = "INSERT INTO logsL" + LTabla.Text + " (fecha, hora, accion, detalle, unico, linea, usuario, estacion, version, secuencia) ";
			cmdText = cmdText + "VALUES ('" + DateTime.Now.Year + DateTime.Now.Month.ToString("00") + DateTime.Now.Day.ToString("00") + DateTime.Now.Hour.ToString("00") + DateTime.Now.Minute.ToString("00") + "' ,'', '";
			cmdText = cmdText + text + "', '" + text2 + "', " + Conversions.ToString(Conversions.ToInteger(LUnico.Text)) + ", " + Conversions.ToString(Conversions.ToInteger(LLinea.Text)) + ", '" + Class4.CodigoDeUsuario(LUsuario.Text) + "', '" + LEstacion.Text + "', '" + version + "', 1)";
			oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerTrazas();
		}
	}

	private void BImprimir_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				int num = 55;
				PdfDocument pdfDocument = new PdfDocument();
				PdfPage page = pdfDocument.AddPage();
				XGraphics xGraphics = XGraphics.FromPdfPage(page);
				XFontStyle style = XFontStyle.Regular;
				XFontStyle style2 = XFontStyle.Bold;
				XFontStyle style3 = XFontStyle.Italic;
				XFont font = new XFont("Verdana", 10.0, style);
				XFont xFont = new XFont("Verdana", 8.0, style);
				XFont font2 = new XFont("Verdana", 8.0, style3);
				XFont font3 = new XFont("Verdana", 9.0, style);
				XFont xFont2 = new XFont("Verdana", 9.0, style2);
				XFont xFont3 = new XFont("Verdana", 9.0, style3);
				XPen pen = new XPen(XColors.Black, 0.5);
				int num2 = 10;
				int num3 = 20;
				XGraphics xGraphics2 = xGraphics;
				string s = "Historial de " + LExamen.Text;
				XSolidBrush black = XBrushes.Black;
				XPoint point = new XPoint(num2 + 270, num3);
				xGraphics2.DrawString(s, font, black, point, XStringFormat.TopCenter);
				xGraphics.DrawLine(pen, num2, num3 + 15, num2 + 570, num3 + 15);
				num3 += 25;
				XGraphics xGraphics3 = xGraphics;
				XSolidBrush black2 = XBrushes.Black;
				point = new XPoint(num2 + 10, num3);
				xGraphics3.DrawString("Fecha", font2, black2, point, XStringFormat.TopLeft);
				XGraphics xGraphics4 = xGraphics;
				XSolidBrush black3 = XBrushes.Black;
				point = new XPoint(num2 + 75, num3);
				xGraphics4.DrawString("Hora", font2, black3, point, XStringFormat.TopLeft);
				XGraphics xGraphics5 = xGraphics;
				XSolidBrush black4 = XBrushes.Black;
				point = new XPoint(num2 + 120, num3);
				xGraphics5.DrawString("Acción", font2, black4, point, XStringFormat.TopLeft);
				XGraphics xGraphics6 = xGraphics;
				XSolidBrush black5 = XBrushes.Black;
				point = new XPoint(num2 + 400, num3);
				xGraphics6.DrawString("Usuario", font2, black5, point, XStringFormat.TopLeft);
				XGraphics xGraphics7 = xGraphics;
				XSolidBrush black6 = XBrushes.Black;
				point = new XPoint(num2 + 525, num3);
				xGraphics7.DrawString("Estación", font2, black6, point, XStringFormat.TopLeft);
				xGraphics.DrawLine(pen, num2, num3 + 15, num2 + 570, num3 + 15);
				num3 += 15;
				int num4 = DGVTrazas.Rows.Count - 1;
				int num5 = 0;
				while (true)
				{
					int num6 = num5;
					int num7 = num4;
					if (num6 > num7)
					{
						break;
					}
					XGraphics xGraphics8 = xGraphics;
					string s2 = Conversions.ToString(DGVTrazas.Rows[num5].Cells[0].Value);
					XSolidBrush black7 = XBrushes.Black;
					point = new XPoint(num2 + 10, num3);
					xGraphics8.DrawString(s2, font3, black7, point, XStringFormat.TopLeft);
					XGraphics xGraphics9 = xGraphics;
					string s3 = Conversions.ToString(DGVTrazas.Rows[num5].Cells[1].Value);
					XSolidBrush black8 = XBrushes.Black;
					point = new XPoint(num2 + 75, num3);
					xGraphics9.DrawString(s3, font3, black8, point, XStringFormat.TopLeft);
					XGraphics xGraphics10 = xGraphics;
					string s4 = Conversions.ToString(DGVTrazas.Rows[num5].Cells[2].Value);
					XSolidBrush black9 = XBrushes.Black;
					point = new XPoint(num2 + 120, num3);
					xGraphics10.DrawString(s4, font3, black9, point, XStringFormat.TopLeft);
					XGraphics xGraphics11 = xGraphics;
					string s5 = Conversions.ToString(DGVTrazas.Rows[num5].Cells[4].Value);
					XSolidBrush black10 = XBrushes.Black;
					point = new XPoint(num2 + 400, num3);
					xGraphics11.DrawString(s5, font3, black10, point, XStringFormat.TopLeft);
					XGraphics xGraphics12 = xGraphics;
					string s6 = Conversions.ToString(DGVTrazas.Rows[num5].Cells[5].Value);
					XSolidBrush black11 = XBrushes.Black;
					point = new XPoint(num2 + 550, num3);
					xGraphics12.DrawString(s6, font3, black11, point, XStringFormat.TopLeft);
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectNotEqual(DGVTrazas.Rows[num5].Cells[0].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVTrazas.Rows[num5].Cells[3].Value, "", TextCompare: false))))
					{
						XGraphics xGraphics13 = xGraphics;
						XSolidBrush black12 = XBrushes.Black;
						point = new XPoint(num2 + 75, num3 + 15);
						xGraphics13.DrawString("Detalle:", font3, black12, point, XStringFormat.TopLeft);
					}
					num3 += 15;
					XGraphics xGraphics14 = xGraphics;
					string s7 = Conversions.ToString(DGVTrazas.Rows[num5].Cells[3].Value);
					XSolidBrush black13 = XBrushes.Black;
					point = new XPoint(num2 + 120, num3);
					xGraphics14.DrawString(s7, font3, black13, point, XStringFormat.TopLeft);
					xGraphics.DrawLine(pen, num2, num3 + 15, num2 + 570, num3 + 15);
					num3 += 15;
					if (num3 > 800)
					{
						page = pdfDocument.AddPage();
						xGraphics = XGraphics.FromPdfPage(page);
						num3 = 25;
						XGraphics xGraphics15 = xGraphics;
						XSolidBrush black14 = XBrushes.Black;
						point = new XPoint(num2 + 10, num3);
						xGraphics15.DrawString("Fecha", font2, black14, point, XStringFormat.TopLeft);
						XGraphics xGraphics16 = xGraphics;
						XSolidBrush black15 = XBrushes.Black;
						point = new XPoint(num2 + 75, num3);
						xGraphics16.DrawString("Hora", font2, black15, point, XStringFormat.TopLeft);
						XGraphics xGraphics17 = xGraphics;
						XSolidBrush black16 = XBrushes.Black;
						point = new XPoint(num2 + 120, num3);
						xGraphics17.DrawString("Acción", font2, black16, point, XStringFormat.TopLeft);
						XGraphics xGraphics18 = xGraphics;
						XSolidBrush black17 = XBrushes.Black;
						point = new XPoint(num2 + 400, num3);
						xGraphics18.DrawString("Usuario", font2, black17, point, XStringFormat.TopLeft);
						XGraphics xGraphics19 = xGraphics;
						XSolidBrush black18 = XBrushes.Black;
						point = new XPoint(num2 + 525, num3);
						xGraphics19.DrawString("Estación", font2, black18, point, XStringFormat.TopLeft);
						xGraphics.DrawLine(pen, num2, num3 + 15, num2 + 570, num3 + 15);
						num3 += 15;
					}
					num5++;
				}
				string text = "reporte.pdf";
				pdfDocument.Save(text);
				Process.Start(text);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Imprimir Reporte", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BModificar_Click(object sender, EventArgs e)
	{
		TBFecha.Text = Conversions.ToString(DGVTrazas.Rows[DGVTrazas.CurrentRow.Index].Cells[0].Value);
		TBHora.Text = Conversions.ToString(DGVTrazas.Rows[DGVTrazas.CurrentRow.Index].Cells[1].Value);
		TBAccion.Text = Conversions.ToString(DGVTrazas.Rows[DGVTrazas.CurrentRow.Index].Cells[2].Value);
		TBDetalle.Text = Conversions.ToString(DGVTrazas.Rows[DGVTrazas.CurrentRow.Index].Cells[3].Value);
		TBUsuario.Text = Conversions.ToString(DGVTrazas.Rows[DGVTrazas.CurrentRow.Index].Cells[4].Value);
		TBEstacion.Text = Conversions.ToString(DGVTrazas.Rows[DGVTrazas.CurrentRow.Index].Cells[5].Value);
		TBSecuencia.Text = Conversions.ToString(DGVTrazas.Rows[DGVTrazas.CurrentRow.Index].Cells[7].Value);
		actual = Strings.Mid(TBFecha.Text, 7, 4) + Strings.Mid(TBFecha.Text, 4, 2) + Strings.Mid(TBFecha.Text, 1, 2) + Strings.Mid(TBHora.Text, 1, 2) + Strings.Mid(TBHora.Text, 4, 2);
		BModificar.Visible = false;
		BEliminar.Visible = false;
		BImprimir.Visible = false;
		BAceptar.Visible = true;
		BCancelar.Visible = true;
		GBConcepto.Visible = false;
		GBCondicion.Visible = false;
		GBEstado.Visible = false;
		GBModificacion.Visible = true;
		TBDetalle.Focus();
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		string text = Strings.Mid(TBFecha.Text, 7, 4) + Strings.Mid(TBFecha.Text, 4, 2) + Strings.Mid(TBFecha.Text, 1, 2) + Strings.Mid(TBHora.Text, 1, 2) + Strings.Mid(TBHora.Text, 4, 2);
		string cmdText = "UPDATE logsL" + LTabla.Text + " SET fecha= '" + text + "', detalle= '" + TBDetalle.Text + "' WHERE fecha= '" + actual + "' AND unico= " + LUnico.Text + " AND linea= " + LLinea.Text + " AND secuencia= " + TBSecuencia.Text;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		LeerTrazas();
		BModificar.Visible = true;
		BEliminar.Visible = true;
		BImprimir.Visible = true;
		BAceptar.Visible = false;
		BCancelar.Visible = false;
		GBConcepto.Visible = true;
		GBCondicion.Visible = true;
		GBEstado.Visible = true;
		GBModificacion.Visible = false;
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		BModificar.Visible = true;
		BEliminar.Visible = true;
		BImprimir.Visible = true;
		BAceptar.Visible = false;
		BCancelar.Visible = false;
		GBConcepto.Visible = true;
		GBCondicion.Visible = true;
		GBEstado.Visible = true;
		GBModificacion.Visible = false;
	}

	private void BEliminar_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("eliminar registro de esta acción?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show("está realmente seguro?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			string text = Strings.Mid(DGVTrazas.Rows[DGVTrazas.CurrentRow.Index].Cells[0].Value.ToString(), 7, 4) + Strings.Mid(DGVTrazas.Rows[DGVTrazas.CurrentRow.Index].Cells[0].Value.ToString(), 4, 2) + Strings.Mid(DGVTrazas.Rows[DGVTrazas.CurrentRow.Index].Cells[0].Value.ToString(), 1, 2) + Strings.Mid(DGVTrazas.Rows[DGVTrazas.CurrentRow.Index].Cells[1].Value.ToString(), 1, 2) + Strings.Mid(DGVTrazas.Rows[DGVTrazas.CurrentRow.Index].Cells[1].Value.ToString(), 4, 2);
			string text2 = Conversions.ToString(DGVTrazas.Rows[DGVTrazas.CurrentRow.Index].Cells[7].Value);
			string cmdText = "DELETE FROM logsL" + LTabla.Text + " WHERE fecha= '" + text + "' AND unico= " + LUnico.Text + " AND linea= " + LLinea.Text + " AND secuencia= " + text2;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerTrazas();
		}
	}

	private void TabControl1_Selected(object sender, TabControlEventArgs e)
	{
	}

	public string Fh3dDe(string tabla, int unico)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT fh3d FROM ordenesL" + tabla + " WHERE unico= " + Conversions.ToString(unico), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["fh3d"].ToString();
			}
			return string.Empty;
		}
	}
}
