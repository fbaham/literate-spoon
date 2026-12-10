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
public class Ventana_Sesgos : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("BAplicar")]
	private Button _BAplicar;

	[AccessedThroughProperty("GBSeleccion")]
	private GroupBox _GBSeleccion;

	[AccessedThroughProperty("RBTodS")]
	private RadioButton _RBTodS;

	[AccessedThroughProperty("CBExamenesS")]
	private ComboBox _CBExamenesS;

	[AccessedThroughProperty("RBExaS")]
	private RadioButton _RBExaS;

	[AccessedThroughProperty("GBIngresoS")]
	private GroupBox _GBIngresoS;

	[AccessedThroughProperty("DTPFechaI")]
	private DateTimePicker _DTPFechaI;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("CHExamenS")]
	private CheckBox _CHExamenS;

	[AccessedThroughProperty("DTPFechaT")]
	private DateTimePicker _DTPFechaT;

	[AccessedThroughProperty("CBExamenS")]
	private ComboBox _CBExamenS;

	[AccessedThroughProperty("TBExaS")]
	private TextBox _TBExaS;

	[AccessedThroughProperty("TBCom")]
	private TextBox _TBCom;

	[AccessedThroughProperty("lblLis")]
	private Label _lblLis;

	[AccessedThroughProperty("TBVal")]
	private TextBox _TBVal;

	[AccessedThroughProperty("lblObs")]
	private Label _lblObs;

	[AccessedThroughProperty("lblPvs")]
	private Label _lblPvs;

	[AccessedThroughProperty("lblProc")]
	private Label _lblProc;

	[AccessedThroughProperty("DGVSesgos")]
	private DataGridView _DGVSesgos;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BModificar")]
	private Button _BModificar;

	[AccessedThroughProperty("BCrear")]
	private Button _BCrear;

	[AccessedThroughProperty("RBTodR")]
	private RadioButton _RBTodR;

	[AccessedThroughProperty("CBExamenesR")]
	private ComboBox _CBExamenesR;

	[AccessedThroughProperty("RBExaR")]
	private RadioButton _RBExaR;

	[AccessedThroughProperty("GBIngresoR")]
	private GroupBox _GBIngresoR;

	[AccessedThroughProperty("TBEmax")]
	private TextBox _TBEmax;

	[AccessedThroughProperty("TBCVAmax")]
	private TextBox _TBCVAmax;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("CHExamenR")]
	private CheckBox _CHExamenR;

	[AccessedThroughProperty("CBExamenR")]
	private ComboBox _CBExamenR;

	[AccessedThroughProperty("TBExaR")]
	private TextBox _TBExaR;

	[AccessedThroughProperty("TBCVBmin")]
	private TextBox _TBCVBmin;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TBCVBmax")]
	private TextBox _TBCVBmax;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("CBNivelS")]
	private ComboBox _CBNivelS;

	[AccessedThroughProperty("CBNivelR")]
	private ComboBox _CBNivelR;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("TBFInicio")]
	private TextBox _TBFInicio;

	private string servidorlab;

	private string sel;

	private string msg;

	private bool proceso;

	private bool nuevo;

	private bool admin;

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

	internal virtual RadioButton RBTodS
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBTodS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBTodS = value;
		}
	}

	internal virtual ComboBox CBExamenesS
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBExamenesS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBExamenesS != null)
			{
				_CBExamenesS.SelectedValueChanged -= CBExamenesS_SelectedValueChanged;
			}
			_CBExamenesS = value;
			if (_CBExamenesS != null)
			{
				_CBExamenesS.SelectedValueChanged += CBExamenesS_SelectedValueChanged;
			}
		}
	}

	internal virtual RadioButton RBExaS
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBExaS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBExaS = value;
		}
	}

	internal virtual GroupBox GBIngresoS
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBIngresoS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBIngresoS = value;
		}
	}

	internal virtual DateTimePicker DTPFechaI
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFechaI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFechaI = value;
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

	internal virtual CheckBox CHExamenS
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHExamenS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHExamenS = value;
		}
	}

	internal virtual DateTimePicker DTPFechaT
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFechaT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFechaT = value;
		}
	}

	internal virtual ComboBox CBExamenS
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBExamenS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBExamenS = value;
		}
	}

	internal virtual TextBox TBExaS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBExaS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBExaS = value;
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

	internal virtual Label lblLis
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLis = value;
		}
	}

	internal virtual TextBox TBVal
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBVal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBVal != null)
			{
				_TBVal.KeyPress -= TBTxt_KeyPress;
			}
			_TBVal = value;
			if (_TBVal != null)
			{
				_TBVal.KeyPress += TBTxt_KeyPress;
			}
		}
	}

	internal virtual Label lblObs
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblObs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblObs = value;
		}
	}

	internal virtual Label lblPvs
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPvs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPvs = value;
		}
	}

	internal virtual Label lblProc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProc = value;
		}
	}

	internal virtual DataGridView DGVSesgos
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVSesgos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVSesgos != null)
			{
				_DGVSesgos.CellContentClick -= DGVSesgos_CellContentClick;
				_DGVSesgos.CurrentCellChanged -= DGVSesgos_CurrentCellChanged;
			}
			_DGVSesgos = value;
			if (_DGVSesgos != null)
			{
				_DGVSesgos.CellContentClick += DGVSesgos_CellContentClick;
				_DGVSesgos.CurrentCellChanged += DGVSesgos_CurrentCellChanged;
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

	internal virtual RadioButton RBTodR
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBTodR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBTodR = value;
		}
	}

	internal virtual ComboBox CBExamenesR
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBExamenesR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBExamenesR != null)
			{
				_CBExamenesR.SelectedValueChanged -= CBExamenesR_SelectedValueChanged;
			}
			_CBExamenesR = value;
			if (_CBExamenesR != null)
			{
				_CBExamenesR.SelectedValueChanged += CBExamenesR_SelectedValueChanged;
			}
		}
	}

	internal virtual RadioButton RBExaR
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBExaR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBExaR = value;
		}
	}

	internal virtual GroupBox GBIngresoR
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBIngresoR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBIngresoR = value;
		}
	}

	internal virtual TextBox TBEmax
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEmax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBEmax != null)
			{
				_TBEmax.KeyPress -= TBTxt_KeyPress;
			}
			_TBEmax = value;
			if (_TBEmax != null)
			{
				_TBEmax.KeyPress += TBTxt_KeyPress;
			}
		}
	}

	internal virtual TextBox TBCVAmax
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCVAmax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBCVAmax != null)
			{
				_TBCVAmax.KeyPress -= TBTxt_KeyPress;
			}
			_TBCVAmax = value;
			if (_TBCVAmax != null)
			{
				_TBCVAmax.KeyPress += TBTxt_KeyPress;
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

	internal virtual CheckBox CHExamenR
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHExamenR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHExamenR = value;
		}
	}

	internal virtual ComboBox CBExamenR
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBExamenR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBExamenR = value;
		}
	}

	internal virtual TextBox TBExaR
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBExaR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBExaR = value;
		}
	}

	internal virtual TextBox TBCVBmin
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCVBmin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBCVBmin != null)
			{
				_TBCVBmin.KeyPress -= TBTxt_KeyPress;
			}
			_TBCVBmin = value;
			if (_TBCVBmin != null)
			{
				_TBCVBmin.KeyPress += TBTxt_KeyPress;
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

	internal virtual TextBox TBCVBmax
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCVBmax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBCVBmax != null)
			{
				_TBCVBmax.KeyPress -= TBTxt_KeyPress;
			}
			_TBCVBmax = value;
			if (_TBCVBmax != null)
			{
				_TBCVBmax.KeyPress += TBTxt_KeyPress;
			}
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

	internal virtual ComboBox CBNivelS
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBNivelS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBNivelS = value;
		}
	}

	internal virtual ComboBox CBNivelR
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBNivelR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBNivelR = value;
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

	internal virtual TextBox TBFInicio
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFInicio;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFInicio = value;
		}
	}

	public Ventana_Sesgos()
	{
		Load += Controles_Load;
		__ENCList.Add(new WeakReference(this));
		proceso = true;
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
		this._BAplicar = new System.Windows.Forms.Button();
		this._BAplicar.Click += new System.EventHandler(this.BAplicar_Click);
		this.GBSeleccion = new System.Windows.Forms.GroupBox();
		this.RBTodR = new System.Windows.Forms.RadioButton();
		this._CBExamenesR = new System.Windows.Forms.ComboBox();
		this._CBExamenesR.SelectedValueChanged += new System.EventHandler(this.CBExamenesR_SelectedValueChanged);
		this.RBExaR = new System.Windows.Forms.RadioButton();
		this.RBTodS = new System.Windows.Forms.RadioButton();
		this._CBExamenesS = new System.Windows.Forms.ComboBox();
		this._CBExamenesS.SelectedValueChanged += new System.EventHandler(this.CBExamenesS_SelectedValueChanged);
		this.RBExaS = new System.Windows.Forms.RadioButton();
		this.GBIngresoS = new System.Windows.Forms.GroupBox();
		this.TBFInicio = new System.Windows.Forms.TextBox();
		this.CBNivelS = new System.Windows.Forms.ComboBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.DTPFechaI = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.CHExamenS = new System.Windows.Forms.CheckBox();
		this.DTPFechaT = new System.Windows.Forms.DateTimePicker();
		this.TBCom = new System.Windows.Forms.TextBox();
		this.lblLis = new System.Windows.Forms.Label();
		this._TBVal = new System.Windows.Forms.TextBox();
		this._TBVal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBTxt_KeyPress);
		this.lblObs = new System.Windows.Forms.Label();
		this.lblPvs = new System.Windows.Forms.Label();
		this.lblProc = new System.Windows.Forms.Label();
		this.CBExamenS = new System.Windows.Forms.ComboBox();
		this.TBExaS = new System.Windows.Forms.TextBox();
		this._DGVSesgos = new System.Windows.Forms.DataGridView();
		this._DGVSesgos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVSesgos_CellContentClick);
		this._DGVSesgos.CurrentCellChanged += new System.EventHandler(this.DGVSesgos_CurrentCellChanged);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BModificar = new System.Windows.Forms.Button();
		this._BModificar.Click += new System.EventHandler(this.BModificar_Click);
		this._BCrear = new System.Windows.Forms.Button();
		this._BCrear.Click += new System.EventHandler(this.BCrear_Click);
		this.GBIngresoR = new System.Windows.Forms.GroupBox();
		this.CBNivelR = new System.Windows.Forms.ComboBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this._TBCVBmax = new System.Windows.Forms.TextBox();
		this._TBCVBmax.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBTxt_KeyPress);
		this._TBEmax = new System.Windows.Forms.TextBox();
		this._TBEmax.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBTxt_KeyPress);
		this._TBCVAmax = new System.Windows.Forms.TextBox();
		this._TBCVAmax.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBTxt_KeyPress);
		this.Label2 = new System.Windows.Forms.Label();
		this.CHExamenR = new System.Windows.Forms.CheckBox();
		this._TBCVBmin = new System.Windows.Forms.TextBox();
		this._TBCVBmin.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBTxt_KeyPress);
		this.Label4 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.CBExamenR = new System.Windows.Forms.ComboBox();
		this.TBExaR = new System.Windows.Forms.TextBox();
		this.GBSeleccion.SuspendLayout();
		this.GBIngresoS.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVSesgos).BeginInit();
		this.GBIngresoR.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button bAplicar = this._BAplicar;
		System.Drawing.Point location = new System.Drawing.Point(189, 178);
		bAplicar.Location = location;
		this._BAplicar.Name = "BAplicar";
		System.Windows.Forms.Button bAplicar2 = this._BAplicar;
		System.Drawing.Size size = new System.Drawing.Size(67, 24);
		bAplicar2.Size = size;
		this._BAplicar.TabIndex = 90;
		this._BAplicar.Text = "Aplicar";
		this._BAplicar.UseVisualStyleBackColor = true;
		this.GBSeleccion.BackColor = System.Drawing.Color.Transparent;
		this.GBSeleccion.Controls.Add(this.RBTodR);
		this.GBSeleccion.Controls.Add(this._CBExamenesR);
		this.GBSeleccion.Controls.Add(this.RBExaR);
		this.GBSeleccion.Controls.Add(this.RBTodS);
		this.GBSeleccion.Controls.Add(this._CBExamenesS);
		this.GBSeleccion.Controls.Add(this.RBExaS);
		System.Windows.Forms.GroupBox gBSeleccion = this.GBSeleccion;
		location = new System.Drawing.Point(21, 17);
		gBSeleccion.Location = location;
		this.GBSeleccion.Name = "GBSeleccion";
		System.Windows.Forms.GroupBox gBSeleccion2 = this.GBSeleccion;
		size = new System.Drawing.Size(250, 155);
		gBSeleccion2.Size = size;
		this.GBSeleccion.TabIndex = 89;
		this.GBSeleccion.TabStop = false;
		this.GBSeleccion.Text = "Selección";
		this.RBTodR.AutoSize = true;
		System.Windows.Forms.RadioButton rBTodR = this.RBTodR;
		location = new System.Drawing.Point(16, 84);
		rBTodR.Location = location;
		this.RBTodR.Name = "RBTodR";
		System.Windows.Forms.RadioButton rBTodR2 = this.RBTodR;
		size = new System.Drawing.Size(129, 17);
		rBTodR2.Size = size;
		this.RBTodR.TabIndex = 182;
		this.RBTodR.Text = "Todos Referencias";
		this.RBTodR.UseVisualStyleBackColor = true;
		this._CBExamenesR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBExamenesR.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBExamenesR = this._CBExamenesR;
		location = new System.Drawing.Point(35, 121);
		cBExamenesR.Location = location;
		this._CBExamenesR.Name = "CBExamenesR";
		System.Windows.Forms.ComboBox cBExamenesR2 = this._CBExamenesR;
		size = new System.Drawing.Size(200, 21);
		cBExamenesR2.Size = size;
		this._CBExamenesR.TabIndex = 181;
		this.RBExaR.AutoSize = true;
		System.Windows.Forms.RadioButton rBExaR = this.RBExaR;
		location = new System.Drawing.Point(16, 103);
		rBExaR.Location = location;
		this.RBExaR.Name = "RBExaR";
		System.Windows.Forms.RadioButton rBExaR2 = this.RBExaR;
		size = new System.Drawing.Size(172, 17);
		rBExaR2.Size = size;
		this.RBExaR.TabIndex = 180;
		this.RBExaR.Text = "Examen para Referencias";
		this.RBExaR.UseVisualStyleBackColor = true;
		this.RBTodS.AutoSize = true;
		this.RBTodS.Checked = true;
		System.Windows.Forms.RadioButton rBTodS = this.RBTodS;
		location = new System.Drawing.Point(16, 20);
		rBTodS.Location = location;
		this.RBTodS.Name = "RBTodS";
		System.Windows.Forms.RadioButton rBTodS2 = this.RBTodS;
		size = new System.Drawing.Size(103, 17);
		rBTodS2.Size = size;
		this.RBTodS.TabIndex = 179;
		this.RBTodS.TabStop = true;
		this.RBTodS.Text = "Todos Sesgos";
		this.RBTodS.UseVisualStyleBackColor = true;
		this._CBExamenesS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBExamenesS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBExamenesS = this._CBExamenesS;
		location = new System.Drawing.Point(35, 57);
		cBExamenesS.Location = location;
		this._CBExamenesS.Name = "CBExamenesS";
		System.Windows.Forms.ComboBox cBExamenesS2 = this._CBExamenesS;
		size = new System.Drawing.Size(200, 21);
		cBExamenesS2.Size = size;
		this._CBExamenesS.TabIndex = 172;
		this.RBExaS.AutoSize = true;
		System.Windows.Forms.RadioButton rBExaS = this.RBExaS;
		location = new System.Drawing.Point(16, 39);
		rBExaS.Location = location;
		this.RBExaS.Name = "RBExaS";
		System.Windows.Forms.RadioButton rBExaS2 = this.RBExaS;
		size = new System.Drawing.Size(146, 17);
		rBExaS2.Size = size;
		this.RBExaS.TabIndex = 2;
		this.RBExaS.Text = "Examen para Sesgos";
		this.RBExaS.UseVisualStyleBackColor = true;
		this.GBIngresoS.BackColor = System.Drawing.Color.Transparent;
		this.GBIngresoS.Controls.Add(this.TBFInicio);
		this.GBIngresoS.Controls.Add(this.CBNivelS);
		this.GBIngresoS.Controls.Add(this.Label8);
		this.GBIngresoS.Controls.Add(this.DTPFechaI);
		this.GBIngresoS.Controls.Add(this.Label1);
		this.GBIngresoS.Controls.Add(this.CHExamenS);
		this.GBIngresoS.Controls.Add(this.DTPFechaT);
		this.GBIngresoS.Controls.Add(this.TBCom);
		this.GBIngresoS.Controls.Add(this.lblLis);
		this.GBIngresoS.Controls.Add(this._TBVal);
		this.GBIngresoS.Controls.Add(this.lblObs);
		this.GBIngresoS.Controls.Add(this.lblPvs);
		this.GBIngresoS.Controls.Add(this.lblProc);
		this.GBIngresoS.Controls.Add(this.CBExamenS);
		this.GBIngresoS.Controls.Add(this.TBExaS);
		this.GBIngresoS.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox gBIngresoS = this.GBIngresoS;
		location = new System.Drawing.Point(323, 17);
		gBIngresoS.Location = location;
		this.GBIngresoS.Name = "GBIngresoS";
		System.Windows.Forms.GroupBox gBIngresoS2 = this.GBIngresoS;
		size = new System.Drawing.Size(359, 185);
		gBIngresoS2.Size = size;
		this.GBIngresoS.TabIndex = 91;
		this.GBIngresoS.TabStop = false;
		this.GBIngresoS.Text = "Ingreso";
		this.TBFInicio.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBFInicio = this.TBFInicio;
		location = new System.Drawing.Point(239, 67);
		tBFInicio.Location = location;
		this.TBFInicio.MaxLength = 10;
		this.TBFInicio.Name = "TBFInicio";
		this.TBFInicio.ReadOnly = true;
		System.Windows.Forms.TextBox tBFInicio2 = this.TBFInicio;
		size = new System.Drawing.Size(85, 23);
		tBFInicio2.Size = size;
		this.TBFInicio.TabIndex = 181;
		this.TBFInicio.Visible = false;
		this.CBNivelS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBNivelS.Enabled = false;
		this.CBNivelS.FormattingEnabled = true;
		this.CBNivelS.Items.AddRange(new object[5] { "", "Normal", "Patológico", "Patológico Alto", "Patológico Bajo" });
		System.Windows.Forms.ComboBox cBNivelS = this.CBNivelS;
		location = new System.Drawing.Point(128, 44);
		cBNivelS.Location = location;
		this.CBNivelS.Name = "CBNivelS";
		System.Windows.Forms.ComboBox cBNivelS2 = this.CBNivelS;
		size = new System.Drawing.Size(133, 21);
		cBNivelS2.Size = size;
		this.CBNivelS.TabIndex = 180;
		this.CBNivelS.Visible = false;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label = this.Label8;
		location = new System.Drawing.Point(13, 47);
		label.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label2 = this.Label8;
		size = new System.Drawing.Size(35, 13);
		label2.Size = size;
		this.Label8.TabIndex = 179;
		this.Label8.Text = "Nivel";
		this.Label8.Visible = false;
		this.DTPFechaI.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaI = this.DTPFechaI;
		location = new System.Drawing.Point(128, 67);
		dTPFechaI.Location = location;
		this.DTPFechaI.Name = "DTPFechaI";
		System.Windows.Forms.DateTimePicker dTPFechaI2 = this.DTPFechaI;
		size = new System.Drawing.Size(105, 21);
		dTPFechaI2.Size = size;
		this.DTPFechaI.TabIndex = 178;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(12, 71);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(75, 13);
		label4.Size = size;
		this.Label1.TabIndex = 177;
		this.Label1.Text = "Fecha Inicio";
		this.CHExamenS.AutoSize = true;
		System.Windows.Forms.CheckBox cHExamenS = this.CHExamenS;
		location = new System.Drawing.Point(109, 24);
		cHExamenS.Location = location;
		this.CHExamenS.Name = "CHExamenS";
		System.Windows.Forms.CheckBox cHExamenS2 = this.CHExamenS;
		size = new System.Drawing.Size(15, 14);
		cHExamenS2.Size = size;
		this.CHExamenS.TabIndex = 175;
		this.CHExamenS.UseVisualStyleBackColor = true;
		this.DTPFechaT.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaT = this.DTPFechaT;
		location = new System.Drawing.Point(128, 91);
		dTPFechaT.Location = location;
		this.DTPFechaT.Name = "DTPFechaT";
		System.Windows.Forms.DateTimePicker dTPFechaT2 = this.DTPFechaT;
		size = new System.Drawing.Size(105, 21);
		dTPFechaT2.Size = size;
		this.DTPFechaT.TabIndex = 171;
		this.DTPFechaT.Visible = false;
		this.TBCom.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCom = this.TBCom;
		location = new System.Drawing.Point(128, 141);
		tBCom.Location = location;
		this.TBCom.MaxLength = 50;
		this.TBCom.Name = "TBCom";
		this.TBCom.ReadOnly = true;
		System.Windows.Forms.TextBox tBCom2 = this.TBCom;
		size = new System.Drawing.Size(216, 23);
		tBCom2.Size = size;
		this.TBCom.TabIndex = 54;
		this.lblLis.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblLis;
		location = new System.Drawing.Point(12, 146);
		label5.Location = location;
		this.lblLis.Name = "lblLis";
		System.Windows.Forms.Label label6 = this.lblLis;
		size = new System.Drawing.Size(74, 13);
		label6.Size = size;
		this.lblLis.TabIndex = 53;
		this.lblLis.Text = "Comentario";
		this._TBVal.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBVal = this._TBVal;
		location = new System.Drawing.Point(128, 115);
		tBVal.Location = location;
		this._TBVal.MaxLength = 10;
		this._TBVal.Name = "TBVal";
		this._TBVal.ReadOnly = true;
		System.Windows.Forms.TextBox tBVal2 = this._TBVal;
		size = new System.Drawing.Size(85, 23);
		tBVal2.Size = size;
		this._TBVal.TabIndex = 29;
		this.lblObs.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblObs;
		location = new System.Drawing.Point(12, 120);
		label7.Location = location;
		this.lblObs.Name = "lblObs";
		System.Windows.Forms.Label label8 = this.lblObs;
		size = new System.Drawing.Size(36, 13);
		label8.Size = size;
		this.lblObs.TabIndex = 24;
		this.lblObs.Text = "Valor";
		this.lblPvs.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblPvs;
		location = new System.Drawing.Point(12, 95);
		label9.Location = location;
		this.lblPvs.Name = "lblPvs";
		System.Windows.Forms.Label label10 = this.lblPvs;
		size = new System.Drawing.Size(91, 13);
		label10.Size = size;
		this.lblPvs.TabIndex = 22;
		this.lblPvs.Text = "Fecha Término";
		this.lblPvs.Visible = false;
		this.lblProc.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblProc;
		location = new System.Drawing.Point(13, 24);
		label11.Location = location;
		this.lblProc.Name = "lblProc";
		System.Windows.Forms.Label label12 = this.lblProc;
		size = new System.Drawing.Size(53, 13);
		label12.Size = size;
		this.lblProc.TabIndex = 20;
		this.lblProc.Text = "Examen";
		this.CBExamenS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBExamenS.Enabled = false;
		this.CBExamenS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBExamenS = this.CBExamenS;
		location = new System.Drawing.Point(128, 20);
		cBExamenS.Location = location;
		this.CBExamenS.Name = "CBExamenS";
		System.Windows.Forms.ComboBox cBExamenS2 = this.CBExamenS;
		size = new System.Drawing.Size(216, 21);
		cBExamenS2.Size = size;
		this.CBExamenS.TabIndex = 95;
		this.TBExaS.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBExaS = this.TBExaS;
		location = new System.Drawing.Point(127, 19);
		tBExaS.Location = location;
		this.TBExaS.MaxLength = 50;
		this.TBExaS.Name = "TBExaS";
		this.TBExaS.ReadOnly = true;
		System.Windows.Forms.TextBox tBExaS2 = this.TBExaS;
		size = new System.Drawing.Size(216, 23);
		tBExaS2.Size = size;
		this.TBExaS.TabIndex = 57;
		this._DGVSesgos.AllowUserToAddRows = false;
		this._DGVSesgos.AllowUserToDeleteRows = false;
		this._DGVSesgos.BackgroundColor = System.Drawing.SystemColors.InactiveBorder;
		this._DGVSesgos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVSesgos = this._DGVSesgos;
		location = new System.Drawing.Point(21, 208);
		dGVSesgos.Location = location;
		this._DGVSesgos.MultiSelect = false;
		this._DGVSesgos.Name = "DGVSesgos";
		this._DGVSesgos.ReadOnly = true;
		this._DGVSesgos.RowHeadersWidth = 24;
		this._DGVSesgos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVSesgos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVSesgos2 = this._DGVSesgos;
		size = new System.Drawing.Size(688, 195);
		dGVSesgos2.Size = size;
		this._DGVSesgos.TabIndex = 92;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(493, 414);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(67, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 93;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._BAceptar.Visible = false;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(570, 414);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(67, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 94;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		this._BCancelar.Visible = false;
		System.Windows.Forms.Button bModificar = this._BModificar;
		location = new System.Drawing.Point(114, 413);
		bModificar.Location = location;
		this._BModificar.Name = "BModificar";
		System.Windows.Forms.Button bModificar2 = this._BModificar;
		size = new System.Drawing.Size(67, 24);
		bModificar2.Size = size;
		this._BModificar.TabIndex = 96;
		this._BModificar.Text = "Modificar";
		this._BModificar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCrear = this._BCrear;
		location = new System.Drawing.Point(41, 413);
		bCrear.Location = location;
		this._BCrear.Name = "BCrear";
		System.Windows.Forms.Button bCrear2 = this._BCrear;
		size = new System.Drawing.Size(67, 24);
		bCrear2.Size = size;
		this._BCrear.TabIndex = 95;
		this._BCrear.Text = "Crear";
		this._BCrear.UseVisualStyleBackColor = true;
		this.GBIngresoR.BackColor = System.Drawing.Color.Transparent;
		this.GBIngresoR.Controls.Add(this.CBNivelR);
		this.GBIngresoR.Controls.Add(this.Label9);
		this.GBIngresoR.Controls.Add(this.Label7);
		this.GBIngresoR.Controls.Add(this.Label3);
		this.GBIngresoR.Controls.Add(this._TBCVBmax);
		this.GBIngresoR.Controls.Add(this._TBEmax);
		this.GBIngresoR.Controls.Add(this._TBCVAmax);
		this.GBIngresoR.Controls.Add(this.Label2);
		this.GBIngresoR.Controls.Add(this.CHExamenR);
		this.GBIngresoR.Controls.Add(this._TBCVBmin);
		this.GBIngresoR.Controls.Add(this.Label4);
		this.GBIngresoR.Controls.Add(this.Label5);
		this.GBIngresoR.Controls.Add(this.Label6);
		this.GBIngresoR.Controls.Add(this.CBExamenR);
		this.GBIngresoR.Controls.Add(this.TBExaR);
		this.GBIngresoR.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox gBIngresoR = this.GBIngresoR;
		location = new System.Drawing.Point(323, 17);
		gBIngresoR.Location = location;
		this.GBIngresoR.Name = "GBIngresoR";
		System.Windows.Forms.GroupBox gBIngresoR2 = this.GBIngresoR;
		size = new System.Drawing.Size(359, 185);
		gBIngresoR2.Size = size;
		this.GBIngresoR.TabIndex = 97;
		this.GBIngresoR.TabStop = false;
		this.GBIngresoR.Text = "Ingreso";
		this.GBIngresoR.Visible = false;
		this.CBNivelR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBNivelR.Enabled = false;
		this.CBNivelR.FormattingEnabled = true;
		this.CBNivelR.Items.AddRange(new object[5] { "", "Normal", "Patológico", "Patológico Alto", "Patológico Bajo" });
		System.Windows.Forms.ComboBox cBNivelR = this.CBNivelR;
		location = new System.Drawing.Point(127, 45);
		cBNivelR.Location = location;
		this.CBNivelR.Name = "CBNivelR";
		System.Windows.Forms.ComboBox cBNivelR2 = this.CBNivelR;
		size = new System.Drawing.Size(133, 21);
		cBNivelR2.Size = size;
		this.CBNivelR.TabIndex = 184;
		this.CBNivelR.Visible = false;
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label9;
		location = new System.Drawing.Point(12, 48);
		label13.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label14 = this.Label9;
		size = new System.Drawing.Size(35, 13);
		label14.Size = size;
		this.Label9.TabIndex = 183;
		this.Label9.Text = "Nivel";
		this.Label9.Visible = false;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label7;
		location = new System.Drawing.Point(221, 126);
		label15.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label16 = this.Label7;
		size = new System.Drawing.Size(36, 13);
		label16.Size = size;
		this.Label7.TabIndex = 182;
		this.Label7.Text = "máx.";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label3;
		location = new System.Drawing.Point(92, 126);
		label17.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label18 = this.Label3;
		size = new System.Drawing.Size(32, 13);
		label18.Size = size;
		this.Label3.TabIndex = 181;
		this.Label3.Text = "mín.";
		this._TBCVBmax.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCVBmax = this._TBCVBmax;
		location = new System.Drawing.Point(258, 121);
		tBCVBmax.Location = location;
		this._TBCVBmax.MaxLength = 5;
		this._TBCVBmax.Name = "TBCVBmax";
		this._TBCVBmax.ReadOnly = true;
		System.Windows.Forms.TextBox tBCVBmax2 = this._TBCVBmax;
		size = new System.Drawing.Size(85, 23);
		tBCVBmax2.Size = size;
		this._TBCVBmax.TabIndex = 180;
		this._TBEmax.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEmax = this._TBEmax;
		location = new System.Drawing.Point(127, 95);
		tBEmax.Location = location;
		this._TBEmax.MaxLength = 5;
		this._TBEmax.Name = "TBEmax";
		this._TBEmax.ReadOnly = true;
		System.Windows.Forms.TextBox tBEmax2 = this._TBEmax;
		size = new System.Drawing.Size(85, 23);
		tBEmax2.Size = size;
		this._TBEmax.TabIndex = 179;
		this._TBCVAmax.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCVAmax = this._TBCVAmax;
		location = new System.Drawing.Point(127, 69);
		tBCVAmax.Location = location;
		this._TBCVAmax.MaxLength = 5;
		this._TBCVAmax.Name = "TBCVAmax";
		this._TBCVAmax.ReadOnly = true;
		System.Windows.Forms.TextBox tBCVAmax2 = this._TBCVAmax;
		size = new System.Drawing.Size(85, 23);
		tBCVAmax2.Size = size;
		this._TBCVAmax.TabIndex = 178;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label2;
		location = new System.Drawing.Point(13, 74);
		label19.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label20 = this.Label2;
		size = new System.Drawing.Size(82, 13);
		label20.Size = size;
		this.Label2.TabIndex = 177;
		this.Label2.Text = "Coef. V. A. a.";
		this.CHExamenR.AutoSize = true;
		System.Windows.Forms.CheckBox cHExamenR = this.CHExamenR;
		location = new System.Drawing.Point(109, 24);
		cHExamenR.Location = location;
		this.CHExamenR.Name = "CHExamenR";
		System.Windows.Forms.CheckBox cHExamenR2 = this.CHExamenR;
		size = new System.Drawing.Size(15, 14);
		cHExamenR2.Size = size;
		this.CHExamenR.TabIndex = 175;
		this.CHExamenR.UseVisualStyleBackColor = true;
		this._TBCVBmin.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCVBmin = this._TBCVBmin;
		location = new System.Drawing.Point(127, 121);
		tBCVBmin.Location = location;
		this._TBCVBmin.MaxLength = 5;
		this._TBCVBmin.Name = "TBCVBmin";
		this._TBCVBmin.ReadOnly = true;
		System.Windows.Forms.TextBox tBCVBmin2 = this._TBCVBmin;
		size = new System.Drawing.Size(85, 23);
		tBCVBmin2.Size = size;
		this._TBCVBmin.TabIndex = 29;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label4;
		location = new System.Drawing.Point(13, 126);
		label21.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label22 = this.Label4;
		size = new System.Drawing.Size(67, 13);
		label22.Size = size;
		this.Label4.TabIndex = 24;
		this.Label4.Text = "Coef. V. B.";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label5;
		location = new System.Drawing.Point(13, 100);
		label23.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label24 = this.Label5;
		size = new System.Drawing.Size(46, 13);
		label24.Size = size;
		this.Label5.TabIndex = 22;
		this.Label5.Text = "E. T. a.";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label6;
		location = new System.Drawing.Point(13, 24);
		label25.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label26 = this.Label6;
		size = new System.Drawing.Size(53, 13);
		label26.Size = size;
		this.Label6.TabIndex = 20;
		this.Label6.Text = "Examen";
		this.CBExamenR.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBExamenR.Enabled = false;
		this.CBExamenR.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBExamenR = this.CBExamenR;
		location = new System.Drawing.Point(128, 20);
		cBExamenR.Location = location;
		this.CBExamenR.Name = "CBExamenR";
		System.Windows.Forms.ComboBox cBExamenR2 = this.CBExamenR;
		size = new System.Drawing.Size(216, 21);
		cBExamenR2.Size = size;
		this.CBExamenR.TabIndex = 95;
		this.TBExaR.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBExaR = this.TBExaR;
		location = new System.Drawing.Point(127, 19);
		tBExaR.Location = location;
		this.TBExaR.MaxLength = 50;
		this.TBExaR.Name = "TBExaR";
		this.TBExaR.ReadOnly = true;
		System.Windows.Forms.TextBox tBExaR2 = this.TBExaR;
		size = new System.Drawing.Size(216, 23);
		tBExaR2.Size = size;
		this.TBExaR.TabIndex = 57;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(730, 454);
		this.ClientSize = size;
		this.Controls.Add(this._DGVSesgos);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BModificar);
		this.Controls.Add(this._BCrear);
		this.Controls.Add(this._BAplicar);
		this.Controls.Add(this.GBSeleccion);
		this.Controls.Add(this.GBIngresoR);
		this.Controls.Add(this.GBIngresoS);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Sesgos";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Sesgos y Referencias";
		this.GBSeleccion.ResumeLayout(false);
		this.GBSeleccion.PerformLayout();
		this.GBIngresoS.ResumeLayout(false);
		this.GBIngresoS.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVSesgos).EndInit();
		this.GBIngresoR.ResumeLayout(false);
		this.GBIngresoR.PerformLayout();
		this.ResumeLayout(false);
	}

	private void Controles_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		admin = Class4.EsAdmin(MyProject.Forms.Menu44_ControldeCalidad.TSSLUsuario.Text);
		proceso = true;
		LeerExamenes();
		LeerSesgos();
		HabilitarBotones();
		proceso = false;
	}

	public void FijarColumnas(string tipo)
	{
		DataGridView dGVSesgos = DGVSesgos;
		dGVSesgos.Columns.Clear();
		dGVSesgos.Columns.Add("Parametro", "Parametro");
		dGVSesgos.Columns[0].Width = 150;
		dGVSesgos.Columns.Add(" ", " ");
		dGVSesgos.Columns[1].Width = 85;
		if (Operators.CompareString(tipo, "S", TextCompare: false) == 0)
		{
			dGVSesgos.Columns.Add("Valor", "Valor");
			dGVSesgos.Columns.Add("Fecha Inicio", "Fecha Inicio");
			dGVSesgos.Columns.Add(" ", " ");
			dGVSesgos.Columns.Add("Comentario", "Comentario");
			dGVSesgos.Columns[2].Width = 75;
			dGVSesgos.Columns[3].Width = 80;
			dGVSesgos.Columns[4].Width = 80;
			dGVSesgos.Columns[5].Width = 150;
		}
		if (Operators.CompareString(tipo, "R", TextCompare: false) == 0)
		{
			dGVSesgos.Columns.Add("CVA max", "CVA max");
			dGVSesgos.Columns.Add("Error max", "Error max");
			dGVSesgos.Columns.Add("CVB min", "CVB min");
			dGVSesgos.Columns.Add("CVB max", "CVB max");
			dGVSesgos.Columns[2].Width = 95;
			dGVSesgos.Columns[3].Width = 100;
			dGVSesgos.Columns[4].Width = 95;
			dGVSesgos.Columns[5].Width = 95;
		}
		dGVSesgos.RowsDefaultCellStyle.BackColor = Color.White;
		dGVSesgos.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "-";
		dataGridViewButtonColumn.HeaderText = "-";
		dGVSesgos.Columns.Add(dataGridViewButtonColumn);
		dGVSesgos.Columns[6].Width = 30;
		dGVSesgos.Columns.Add("", "");
		dGVSesgos.Columns[7].Width = 20;
		dGVSesgos = null;
	}

	public void LeerExamenes()
	{
		CBExamenS.Items.Clear();
		CBExamenR.Items.Clear();
		CBExamenesS.Items.Clear();
		CBExamenesR.Items.Clear();
		CBExamenS.Items.Add("");
		CBExamenR.Items.Add("");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT compacto FROM examenesdefL WHERE controlable= 1 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBExamenS.Items.Add(oleDbDataReader["compacto"].ToString());
					CBExamenR.Items.Add(oleDbDataReader["compacto"].ToString());
					CBExamenesS.Items.Add(oleDbDataReader["compacto"].ToString());
					CBExamenesR.Items.Add(oleDbDataReader["compacto"].ToString());
				}
			}
		}
	}

	public void LeerSesgos()
	{
		DGVSesgos.Rows.Clear();
		if (RBTodS.Checked)
		{
			sel = "SELECT * FROM controlesrefL WHERE tipo= 'S' ORDER BY finicio, examen";
		}
		if (RBExaS.Checked)
		{
			sel = "SELECT * FROM controlesrefL WHERE tipo= 'S' AND examen= '" + Class4.CodigoDe("P", CBExamenesS.Text, "compacto") + "' ORDER BY finicio";
		}
		if (RBTodR.Checked)
		{
			sel = "SELECT * FROM controlesrefL WHERE tipo= 'R' ORDER BY examen";
		}
		if (RBExaR.Checked)
		{
			sel = "SELECT * FROM controlesrefL WHERE tipo= 'R' AND examen= '" + Class4.CodigoDe("P", CBExamenesR.Text, "compacto") + "'";
		}
		if (RBTodS.Checked | RBExaS.Checked)
		{
			FijarColumnas("S");
			GBIngresoS.Visible = true;
			GBIngresoR.Visible = false;
		}
		else
		{
			FijarColumnas("R");
			GBIngresoS.Visible = false;
			GBIngresoR.Visible = true;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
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
				if (RBTodS.Checked | RBExaS.Checked)
				{
					DGVSesgos.Rows.Add(Class4.NombreDe("P", oleDbDataReader["examen"].ToString(), "compacto"), "", oleDbDataReader["valor"].ToString(), Class4.FechaLegible(oleDbDataReader["finicio"].ToString()), "", oleDbDataReader["obs"].ToString(), "-");
				}
				else
				{
					DGVSesgos.Rows.Add(Class4.NombreDe("P", oleDbDataReader["examen"].ToString(), "compacto"), "", oleDbDataReader["cvamax"].ToString(), oleDbDataReader["errormax"].ToString(), oleDbDataReader["cvbmin"].ToString(), oleDbDataReader["cvbmax"].ToString(), "-");
				}
			}
		}
	}

	public void LimpiarTextos(string tipo)
	{
		if (Operators.CompareString(tipo, "S", TextCompare: false) == 0)
		{
			if (!CHExamenS.Checked)
			{
				CBExamenS.Text = "";
				TBExaS.Text = "";
			}
			TBVal.Text = "";
			TBCom.Text = "";
		}
		if (Operators.CompareString(tipo, "R", TextCompare: false) == 0)
		{
			if (!CHExamenR.Checked)
			{
				CBExamenR.Text = "";
				TBExaR.Text = "";
			}
			TBCVAmax.Text = "";
			TBEmax.Text = "";
			TBCVBmin.Text = "";
			TBCVBmax.Text = "";
		}
	}

	public void LeerContenido(string tipo, string examen, string nivel, int finicio, int ftermino)
	{
		if (Operators.CompareString(tipo, "S", TextCompare: false) == 0)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesrefL WHERE tipo= 'S' AND examen= '" + examen + "' AND finicio= " + Conversions.ToString(finicio), oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					CBExamenS.Text = Class4.NombreDe("P", oleDbDataReader["examen"].ToString(), "compacto");
					TBExaS.Text = CBExamenS.Text;
					DTPFechaI.Value = Conversions.ToDate(Class4.FechaLegible(oleDbDataReader["finicio"].ToString()));
					TBVal.Text = oleDbDataReader["valor"].ToString();
					TBCom.Text = oleDbDataReader["obs"].ToString();
				}
			}
		}
		if (Operators.CompareString(tipo, "R", TextCompare: false) != 0)
		{
			return;
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM controlesrefL WHERE tipo= 'R' AND examen= '" + examen + "'", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				oleDbDataReader2.Read();
				CBExamenR.Text = Class4.NombreDe("P", oleDbDataReader2["examen"].ToString(), "compacto");
				TBExaR.Text = CBExamenR.Text;
				TBCVAmax.Text = oleDbDataReader2["cvamax"].ToString();
				TBEmax.Text = oleDbDataReader2["errormax"].ToString();
				TBCVBmin.Text = oleDbDataReader2["cvbmin"].ToString();
				TBCVBmax.Text = oleDbDataReader2["cvbmax"].ToString();
			}
		}
	}

	private void DesHabilitarBotones()
	{
		BAplicar.Enabled = false;
		BCrear.Visible = false;
		BModificar.Visible = false;
		BAceptar.Visible = true;
		BCancelar.Visible = true;
	}

	private void HabilitarBotones()
	{
		BAplicar.Enabled = true;
		BCrear.Visible = true;
		BModificar.Visible = true;
		BAceptar.Visible = false;
		BCancelar.Visible = false;
	}

	private void DesHabilitarTextos(string tipo)
	{
		if (Operators.CompareString(tipo, "S", TextCompare: false) == 0)
		{
			CBExamenS.Visible = false;
			TBExaS.Visible = true;
			CBExamenS.Enabled = false;
			DTPFechaI.Enabled = false;
			TBVal.ReadOnly = true;
			TBCom.ReadOnly = true;
		}
		if (Operators.CompareString(tipo, "R", TextCompare: false) == 0)
		{
			CBExamenR.Visible = false;
			TBExaR.Visible = true;
			CBExamenR.Enabled = false;
			TBCVAmax.ReadOnly = true;
			TBEmax.ReadOnly = true;
			TBCVBmin.ReadOnly = true;
			TBCVBmax.ReadOnly = true;
		}
	}

	private void HabilitarTextos(string tipo)
	{
		if (Operators.CompareString(tipo, "S", TextCompare: false) == 0)
		{
			CBExamenS.Visible = true;
			TBExaS.Visible = false;
			if (nuevo)
			{
				CBExamenS.Enabled = true;
			}
			else
			{
				CBExamenS.Enabled = false;
			}
			DTPFechaI.Enabled = true;
			TBVal.ReadOnly = false;
			TBCom.ReadOnly = false;
		}
		if (Operators.CompareString(tipo, "R", TextCompare: false) == 0)
		{
			CBExamenR.Visible = true;
			TBExaR.Visible = false;
			if (nuevo)
			{
				CBExamenR.Enabled = true;
			}
			else
			{
				CBExamenR.Enabled = false;
			}
			TBCVAmax.ReadOnly = false;
			TBEmax.ReadOnly = false;
			TBCVBmin.ReadOnly = false;
			TBCVBmax.ReadOnly = false;
		}
	}

	private void TBTxt_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Strings.InStr(1, "0123456789-.\b", Conversions.ToString(e.KeyChar)) == 0)
		{
			e.KeyChar = '\0';
		}
	}

	private void DGVSesgos_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (GBIngresoS.Visible)
			{
				LeerContenido("S", Class4.CodigoDe("P", Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[0].Value), "compacto"), Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[1].Value), Class4.FAbsoluta(Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[3].Value)), Class4.FAbsoluta(Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[4].Value)));
			}
			else
			{
				LeerContenido("R", Class4.CodigoDe("P", Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[0].Value), "compacto"), Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[1].Value), 0, 0);
			}
		}
	}

	private void DGVSesgos_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 6 && MessageBox.Show("esta acción eliminará este Ingreso?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			if (GBIngresoS.Visible)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM controlesrefL WHERE tipo= 'S' AND examen= '" + Class4.CodigoDe("P", Conversions.ToString(DGVSesgos.Rows[e.RowIndex].Cells[0].Value), "compacto") + "' AND finicio= " + Conversions.ToString(Class4.FAbsoluta(Conversions.ToString(DGVSesgos.Rows[e.RowIndex].Cells[3].Value))), oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				proceso = true;
				LimpiarTextos("S");
				LeerSesgos();
				proceso = false;
			}
			else
			{
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand2 = new OleDbCommand("DELETE FROM controlesrefL WHERE tipo= 'R' AND examen= '" + Class4.CodigoDe("P", Conversions.ToString(DGVSesgos.Rows[e.RowIndex].Cells[0].Value), "compacto") + "'", oleDbConnection2);
				oleDbConnection2.Open();
				object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
				oleDbConnection2.Close();
				proceso = true;
				LimpiarTextos("R");
				LeerSesgos();
				proceso = false;
			}
		}
	}

	private void CBExamenesS_SelectedValueChanged(object sender, EventArgs e)
	{
		RBExaS.Checked = true;
	}

	private void CBExamenesR_SelectedValueChanged(object sender, EventArgs e)
	{
		RBExaR.Checked = true;
	}

	private void BCrear_Click(object sender, EventArgs e)
	{
		proceso = true;
		DesHabilitarBotones();
		nuevo = true;
		if (GBIngresoS.Visible)
		{
			LimpiarTextos("S");
			HabilitarTextos("S");
		}
		else
		{
			LimpiarTextos("R");
			HabilitarTextos("R");
		}
		GBSeleccion.Enabled = false;
		DGVSesgos.Enabled = false;
		if (GBIngresoS.Visible)
		{
			CBExamenS.Focus();
		}
		else
		{
			CBExamenR.Focus();
		}
	}

	private void BModificar_Click(object sender, EventArgs e)
	{
		if (!(GBIngresoS.Visible & (Operators.CompareString(TBExaS.Text, "", TextCompare: false) == 0)) && !(GBIngresoR.Visible & (Operators.CompareString(TBExaR.Text, "", TextCompare: false) == 0)))
		{
			nuevo = false;
			if (GBIngresoS.Visible)
			{
				HabilitarTextos("S");
			}
			else
			{
				HabilitarTextos("R");
			}
			TBFInicio.Text = DTPFechaI.Value.Year + DTPFechaI.Value.Month.ToString("00") + DTPFechaI.Value.Day.ToString("00");
			DesHabilitarBotones();
			GBSeleccion.Enabled = false;
			DGVSesgos.Enabled = false;
			proceso = true;
		}
	}

	private void BAplicar_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerSesgos();
		proceso = false;
		if (GBIngresoS.Visible)
		{
			LimpiarTextos("S");
		}
		else
		{
			LimpiarTextos("R");
		}
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		if (GBIngresoS.Visible)
		{
			if (Operators.CompareString(CBExamenS.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("debe ser ingresado el Examen", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				CBExamenS.Focus();
				return;
			}
			if (Operators.CompareString(TBVal.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("debe ser ingresado un valor", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBVal.Focus();
				return;
			}
			int num = checked(DTPFechaI.Value.Year * 10000 + DTPFechaI.Value.Month * 100 + DTPFechaI.Value.Day);
			int num2 = 0;
			string text = Class4.CodigoDe("P", CBExamenS.Text, "compacto");
			string text2 = "";
			if (nuevo)
			{
				sel = "INSERT INTO controlesrefL (examen, nivel, tipo, valor, finicio, ftermino, obs, cvamax, errormax, cvbmin, cvbmax) VALUES ('";
				sel = sel + text + "', '" + text2 + "', 'S', '" + TBVal.Text + "', " + Conversions.ToString(num) + ", " + Conversions.ToString(num2) + ", '" + TBCom.Text + "', '', '', '', '')";
			}
			else
			{
				sel = "UPDATE controlesrefL SET nivel= '" + text2 + "', finicio= " + Conversions.ToString(num) + ", valor= '" + TBVal.Text + "', obs= '" + TBCom.Text + "' ";
				sel = sel + "WHERE tipo= 'S' AND examen= '" + text + "' AND finicio= " + Conversions.ToString(Conversions.ToInteger(TBFInicio.Text));
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			TBExaS.Text = CBExamenS.Text;
			LeerSesgos();
			if (DGVSesgos.Rows.Count > 0)
			{
				LeerContenido("S", Class4.CodigoDe("P", Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[0].Value), "compacto"), Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[1].Value), Class4.FAbsoluta(Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[3].Value)), Class4.FAbsoluta(Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[4].Value)));
			}
			GBSeleccion.Enabled = true;
			DGVSesgos.Enabled = true;
			HabilitarBotones();
			DesHabilitarTextos("S");
			proceso = false;
		}
		else if (Operators.CompareString(CBExamenR.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("debe ser ingresado el Examen", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			CBExamenR.Focus();
		}
		else
		{
			string text3 = Class4.CodigoDe("P", CBExamenR.Text, "compacto");
			string text4 = "";
			if (!ExisteReferencia(text3, text4))
			{
				sel = "INSERT INTO controlesrefL (examen, nivel, tipo, valor, finicio, ftermino, obs, cvamax, errormax, cvbmin, cvbmax) VALUES ('";
				sel = sel + text3 + "', '" + text4 + "', 'R', '', 0, 0, '', '" + TBCVAmax.Text + "', '" + TBEmax.Text + "', '" + TBCVBmin.Text + "', '" + TBCVBmax.Text + "')";
			}
			else
			{
				sel = "UPDATE controlesrefL SET nivel= '" + text4 + "', cvamax= '" + TBCVAmax.Text + "', errormax= '" + TBEmax.Text + "', cvbmin= '" + TBCVBmin.Text + "', cvbmax= '" + TBCVBmax.Text + "' ";
				sel = sel + "WHERE tipo= 'R' AND examen= '" + text3 + "'";
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand(sel, oleDbConnection2);
			oleDbConnection2.Open();
			object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
			TBExaR.Text = CBExamenR.Text;
			LeerSesgos();
			if (DGVSesgos.Rows.Count > 0)
			{
				LeerContenido("R", Class4.CodigoDe("P", Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[0].Value), "compacto"), Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[1].Value), 0, 0);
			}
			GBSeleccion.Enabled = true;
			DGVSesgos.Enabled = true;
			HabilitarBotones();
			DesHabilitarTextos("R");
			proceso = false;
		}
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		LeerSesgos();
		if (DGVSesgos.Rows.Count > 0)
		{
			if (GBIngresoS.Visible)
			{
				LeerContenido("S", Class4.CodigoDe("P", Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[0].Value), "compacto"), Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[1].Value), Class4.FAbsoluta(Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[3].Value)), Class4.FAbsoluta(Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[4].Value)));
			}
			else
			{
				LeerContenido("R", Class4.CodigoDe("P", Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[0].Value), "compacto"), Conversions.ToString(DGVSesgos.Rows[DGVSesgos.CurrentRow.Index].Cells[1].Value), 0, 0);
			}
		}
		GBSeleccion.Enabled = true;
		DGVSesgos.Enabled = true;
		HabilitarBotones();
		if (GBIngresoS.Visible)
		{
			DesHabilitarTextos("S");
		}
		else
		{
			DesHabilitarTextos("R");
		}
		proceso = false;
	}

	private bool ExisteSesgo(string examen, string nivel, int finicio, int ftermino)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesrefL WHERE tipo= 'S' AND examen= '" + examen + "' AND finicio= " + Conversions.ToString(finicio), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	private bool ExisteReferencia(string examen, string nivel)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesrefL WHERE tipo= 'R' AND examen= '" + examen + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}
}
