using System;
using System.Collections;
using System.ComponentModel;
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
public class Ventana_Controles : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("LBC")]
	private System.Windows.Forms.Label _LBC;

	[AccessedThroughProperty("GBSeleccion")]
	private System.Windows.Forms.GroupBox _GBSeleccion;

	[AccessedThroughProperty("RBExa")]
	private RadioButton _RBExa;

	[AccessedThroughProperty("DGVControles")]
	private DataGridView _DGVControles;

	[AccessedThroughProperty("GBIngreso")]
	private System.Windows.Forms.GroupBox _GBIngreso;

	[AccessedThroughProperty("TBFechaE")]
	private System.Windows.Forms.TextBox _TBFechaE;

	[AccessedThroughProperty("Label2")]
	private System.Windows.Forms.Label _Label2;

	[AccessedThroughProperty("TBExa")]
	private System.Windows.Forms.TextBox _TBExa;

	[AccessedThroughProperty("TBLote")]
	private System.Windows.Forms.TextBox _TBLote;

	[AccessedThroughProperty("TBCom")]
	private System.Windows.Forms.TextBox _TBCom;

	[AccessedThroughProperty("lblLis")]
	private System.Windows.Forms.Label _lblLis;

	[AccessedThroughProperty("TBNum")]
	private System.Windows.Forms.TextBox _TBNum;

	[AccessedThroughProperty("TBMed")]
	private System.Windows.Forms.TextBox _TBMed;

	[AccessedThroughProperty("lblTM")]
	private System.Windows.Forms.Label _lblTM;

	[AccessedThroughProperty("TBVal")]
	private System.Windows.Forms.TextBox _TBVal;

	[AccessedThroughProperty("lblObs")]
	private System.Windows.Forms.Label _lblObs;

	[AccessedThroughProperty("lblMdc")]
	private System.Windows.Forms.Label _lblMdc;

	[AccessedThroughProperty("lblPvs")]
	private System.Windows.Forms.Label _lblPvs;

	[AccessedThroughProperty("lblProg")]
	private System.Windows.Forms.Label _lblProg;

	[AccessedThroughProperty("lblProc")]
	private System.Windows.Forms.Label _lblProc;

	[AccessedThroughProperty("lblFec")]
	private System.Windows.Forms.Label _lblFec;

	[AccessedThroughProperty("CBExamen")]
	private ComboBox _CBExamen;

	[AccessedThroughProperty("CBLote")]
	private ComboBox _CBLote;

	[AccessedThroughProperty("CBExamenesS")]
	private ComboBox _CBExamenesS;

	[AccessedThroughProperty("DTPFechaT")]
	private DateTimePicker _DTPFechaT;

	[AccessedThroughProperty("DTPFechaC")]
	private DateTimePicker _DTPFechaC;

	[AccessedThroughProperty("BModificar")]
	private System.Windows.Forms.Button _BModificar;

	[AccessedThroughProperty("BCrear")]
	private System.Windows.Forms.Button _BCrear;

	[AccessedThroughProperty("BLimpiar")]
	private System.Windows.Forms.Button _BLimpiar;

	[AccessedThroughProperty("BCancelar")]
	private System.Windows.Forms.Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private System.Windows.Forms.Button _BAceptar;

	[AccessedThroughProperty("CHLote")]
	private System.Windows.Forms.CheckBox _CHLote;

	[AccessedThroughProperty("BAplicar")]
	private System.Windows.Forms.Button _BAplicar;

	[AccessedThroughProperty("CBLoteS")]
	private ComboBox _CBLoteS;

	[AccessedThroughProperty("RBLot")]
	private RadioButton _RBLot;

	[AccessedThroughProperty("BGenerar")]
	private System.Windows.Forms.Button _BGenerar;

	[AccessedThroughProperty("Label4")]
	private System.Windows.Forms.Label _Label4;

	[AccessedThroughProperty("Label3")]
	private System.Windows.Forms.Label _Label3;

	[AccessedThroughProperty("DTPFechaI")]
	private DateTimePicker _DTPFechaI;

	[AccessedThroughProperty("BBuscarF")]
	private System.Windows.Forms.Button _BBuscarF;

	[AccessedThroughProperty("PB")]
	private ProgressBar _PB;

	[AccessedThroughProperty("CHHab")]
	private System.Windows.Forms.CheckBox _CHHab;

	[AccessedThroughProperty("CHFecha")]
	private System.Windows.Forms.CheckBox _CHFecha;

	[AccessedThroughProperty("CHExamen")]
	private System.Windows.Forms.CheckBox _CHExamen;

	[AccessedThroughProperty("RBTod")]
	private RadioButton _RBTod;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("LBExamenesG")]
	private System.Windows.Forms.ListBox _LBExamenesG;

	[AccessedThroughProperty("Label6")]
	private System.Windows.Forms.Label _Label6;

	[AccessedThroughProperty("LBLotesG")]
	private System.Windows.Forms.ListBox _LBLotesG;

	[AccessedThroughProperty("GBContenidoG")]
	private System.Windows.Forms.GroupBox _GBContenidoG;

	[AccessedThroughProperty("TBSeccionG")]
	private System.Windows.Forms.TextBox _TBSeccionG;

	[AccessedThroughProperty("Label5")]
	private System.Windows.Forms.Label _Label5;

	[AccessedThroughProperty("TBLoteG")]
	private System.Windows.Forms.TextBox _TBLoteG;

	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[AccessedThroughProperty("DTPFResG")]
	private DateTimePicker _DTPFResG;

	[AccessedThroughProperty("Label7")]
	private System.Windows.Forms.Label _Label7;

	[AccessedThroughProperty("Label8")]
	private System.Windows.Forms.Label _Label8;

	[AccessedThroughProperty("BCancelarG")]
	private System.Windows.Forms.Button _BCancelarG;

	[AccessedThroughProperty("BAceptarG")]
	private System.Windows.Forms.Button _BAceptarG;

	[AccessedThroughProperty("BCrearG")]
	private System.Windows.Forms.Button _BCrearG;

	[AccessedThroughProperty("BEliminarG")]
	private System.Windows.Forms.Button _BEliminarG;

	[AccessedThroughProperty("DGVControlesG")]
	private DataGridView _DGVControlesG;

	[AccessedThroughProperty("TBNivelG")]
	private System.Windows.Forms.TextBox _TBNivelG;

	[AccessedThroughProperty("CBSeccionG")]
	private ComboBox _CBSeccionG;

	[AccessedThroughProperty("BPegarG")]
	private System.Windows.Forms.Button _BPegarG;

	[AccessedThroughProperty("BCopiarG")]
	private System.Windows.Forms.Button _BCopiarG;

	[AccessedThroughProperty("TBNivel")]
	private System.Windows.Forms.TextBox _TBNivel;

	[AccessedThroughProperty("BIngresarG")]
	private System.Windows.Forms.Button _BIngresarG;

	[AccessedThroughProperty("CBNivelG")]
	private ComboBox _CBNivelG;

	private string servidorlab;

	private string sel;

	private string msg;

	private bool proceso;

	private bool nuevo;

	private bool admin;

	private int fila;

	private string[] mem;

	internal virtual System.Windows.Forms.Label LBC
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LBC = value;
		}
	}

	internal virtual System.Windows.Forms.GroupBox GBSeleccion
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

	internal virtual RadioButton RBExa
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBExa;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBExa = value;
		}
	}

	internal virtual DataGridView DGVControles
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVControles;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVControles != null)
			{
				_DGVControles.CellContentClick -= DGVControles_CellContentClick;
				_DGVControles.CurrentCellChanged -= DGVControles_CurrentCellChanged;
			}
			_DGVControles = value;
			if (_DGVControles != null)
			{
				_DGVControles.CellContentClick += DGVControles_CellContentClick;
				_DGVControles.CurrentCellChanged += DGVControles_CurrentCellChanged;
			}
		}
	}

	internal virtual System.Windows.Forms.GroupBox GBIngreso
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBIngreso;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBIngreso = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBFechaE
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFechaE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFechaE = value;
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

	internal virtual System.Windows.Forms.TextBox TBExa
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBExa;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBExa = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBLote
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBLote;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBLote = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCom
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
			if (_TBCom != null)
			{
				_TBCom.KeyPress -= TBCom_KeyPress;
			}
			_TBCom = value;
			if (_TBCom != null)
			{
				_TBCom.KeyPress += TBCom_KeyPress;
			}
		}
	}

	internal virtual System.Windows.Forms.Label lblLis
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

	internal virtual System.Windows.Forms.TextBox TBNum
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNum = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBMed
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBMed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBMed = value;
		}
	}

	internal virtual System.Windows.Forms.Label lblTM
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTM = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBVal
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
				_TBVal.KeyPress -= TBVal_KeyPress;
			}
			_TBVal = value;
			if (_TBVal != null)
			{
				_TBVal.KeyPress += TBVal_KeyPress;
			}
		}
	}

	internal virtual System.Windows.Forms.Label lblObs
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

	internal virtual System.Windows.Forms.Label lblMdc
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMdc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMdc = value;
		}
	}

	internal virtual System.Windows.Forms.Label lblPvs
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

	internal virtual System.Windows.Forms.Label lblProg
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProg = value;
		}
	}

	internal virtual System.Windows.Forms.Label lblProc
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

	internal virtual System.Windows.Forms.Label lblFec
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFec = value;
		}
	}

	internal virtual ComboBox CBExamen
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBExamen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBExamen != null)
			{
				_CBExamen.SelectedValueChanged -= CBExamen_SelectedValueChanged;
			}
			_CBExamen = value;
			if (_CBExamen != null)
			{
				_CBExamen.SelectedValueChanged += CBExamen_SelectedValueChanged;
			}
		}
	}

	internal virtual ComboBox CBLote
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBLote;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBLote != null)
			{
				_CBLote.SelectedValueChanged -= CBLote_SelectedValueChanged;
			}
			_CBLote = value;
			if (_CBLote != null)
			{
				_CBLote.SelectedValueChanged += CBLote_SelectedValueChanged;
			}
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

	internal virtual DateTimePicker DTPFechaC
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFechaC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFechaC = value;
		}
	}

	internal virtual System.Windows.Forms.Button BModificar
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

	internal virtual System.Windows.Forms.Button BCrear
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

	internal virtual System.Windows.Forms.Button BLimpiar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BLimpiar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BLimpiar != null)
			{
				_BLimpiar.Click -= BLimpiar_Click;
			}
			_BLimpiar = value;
			if (_BLimpiar != null)
			{
				_BLimpiar.Click += BLimpiar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BCancelar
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

	internal virtual System.Windows.Forms.Button BAceptar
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

	internal virtual System.Windows.Forms.CheckBox CHLote
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHLote;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHLote = value;
		}
	}

	internal virtual System.Windows.Forms.Button BAplicar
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

	internal virtual ComboBox CBLoteS
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBLoteS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBLoteS != null)
			{
				_CBLoteS.SelectedValueChanged -= CBLoteS_SelectedValueChanged;
			}
			_CBLoteS = value;
			if (_CBLoteS != null)
			{
				_CBLoteS.SelectedValueChanged += CBLoteS_SelectedValueChanged;
			}
		}
	}

	internal virtual RadioButton RBLot
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBLot;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBLot = value;
		}
	}

	internal virtual System.Windows.Forms.Button BGenerar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BGenerar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BGenerar != null)
			{
				_BGenerar.Click -= BGenerar_Click;
			}
			_BGenerar = value;
			if (_BGenerar != null)
			{
				_BGenerar.Click += BGenerar_Click;
			}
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

	internal virtual System.Windows.Forms.Button BBuscarF
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBuscarF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBuscarF != null)
			{
				_BBuscarF.Click -= BBuscarF_Click;
			}
			_BBuscarF = value;
			if (_BBuscarF != null)
			{
				_BBuscarF.Click += BBuscarF_Click;
			}
		}
	}

	internal virtual ProgressBar PB
	{
		[DebuggerNonUserCode]
		get
		{
			return _PB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PB = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHHab
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHHab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHHab = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHFecha = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHExamen
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHExamen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHExamen = value;
		}
	}

	internal virtual RadioButton RBTod
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBTod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBTod = value;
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

	internal virtual System.Windows.Forms.ListBox LBExamenesG
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBExamenesG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_LBExamenesG != null)
			{
				_LBExamenesG.LostFocus -= LBExamenesG_LostFocus;
				_LBExamenesG.KeyPress -= LBExamenesG_KeyPress;
				_LBExamenesG.Click -= LBExamenesG_Click;
			}
			_LBExamenesG = value;
			if (_LBExamenesG != null)
			{
				_LBExamenesG.LostFocus += LBExamenesG_LostFocus;
				_LBExamenesG.KeyPress += LBExamenesG_KeyPress;
				_LBExamenesG.Click += LBExamenesG_Click;
			}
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

	internal virtual System.Windows.Forms.ListBox LBLotesG
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBLotesG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_LBLotesG != null)
			{
				_LBLotesG.Click -= LBLotesG_Click;
				_LBLotesG.KeyPress -= LBLotesG_KeyPress;
			}
			_LBLotesG = value;
			if (_LBLotesG != null)
			{
				_LBLotesG.Click += LBLotesG_Click;
				_LBLotesG.KeyPress += LBLotesG_KeyPress;
			}
		}
	}

	internal virtual System.Windows.Forms.GroupBox GBContenidoG
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBContenidoG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBContenidoG = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBSeccionG
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSeccionG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSeccionG = value;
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

	internal virtual System.Windows.Forms.TextBox TBLoteG
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBLoteG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBLoteG = value;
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

	internal virtual DateTimePicker DTPFResG
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFResG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DTPFResG != null)
			{
				_DTPFResG.ValueChanged -= DTPFResG_ValueChanged;
			}
			_DTPFResG = value;
			if (_DTPFResG != null)
			{
				_DTPFResG.ValueChanged += DTPFResG_ValueChanged;
			}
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

	internal virtual System.Windows.Forms.Button BCancelarG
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

	internal virtual System.Windows.Forms.Button BAceptarG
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

	internal virtual System.Windows.Forms.Button BCrearG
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

	internal virtual System.Windows.Forms.Button BEliminarG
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
				_BEliminarG.Click -= BEliminarG_Click;
			}
			_BEliminarG = value;
			if (_BEliminarG != null)
			{
				_BEliminarG.Click += BEliminarG_Click;
			}
		}
	}

	internal virtual DataGridView DGVControlesG
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVControlesG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVControlesG != null)
			{
				_DGVControlesG.CellContentClick -= DGVControlesG_CellContentClick;
			}
			_DGVControlesG = value;
			if (_DGVControlesG != null)
			{
				_DGVControlesG.CellContentClick += DGVControlesG_CellContentClick;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBNivelG
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNivelG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNivelG = value;
		}
	}

	internal virtual ComboBox CBSeccionG
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSeccionG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSeccionG = value;
		}
	}

	internal virtual System.Windows.Forms.Button BPegarG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BPegarG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BPegarG != null)
			{
				_BPegarG.Click -= BPegarG_Click;
			}
			_BPegarG = value;
			if (_BPegarG != null)
			{
				_BPegarG.Click += BPegarG_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BCopiarG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCopiarG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCopiarG != null)
			{
				_BCopiarG.Click -= BCopiarG_Click;
			}
			_BCopiarG = value;
			if (_BCopiarG != null)
			{
				_BCopiarG.Click += BCopiarG_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBNivel
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNivel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNivel = value;
		}
	}

	internal virtual System.Windows.Forms.Button BIngresarG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BIngresarG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BIngresarG != null)
			{
				_BIngresarG.Click -= BIngresarG_Click;
			}
			_BIngresarG = value;
			if (_BIngresarG != null)
			{
				_BIngresarG.Click += BIngresarG_Click;
			}
		}
	}

	internal virtual ComboBox CBNivelG
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBNivelG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBNivelG = value;
		}
	}

	public Ventana_Controles()
	{
		Load += Controles_Load;
		KeyUp += VentanaControles_KeyUp;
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
		this.LBC = new System.Windows.Forms.Label();
		this.GBSeleccion = new System.Windows.Forms.GroupBox();
		this.RBTod = new System.Windows.Forms.RadioButton();
		this._BBuscarF = new System.Windows.Forms.Button();
		this._BBuscarF.Click += new System.EventHandler(this.BBuscarF_Click);
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.DTPFechaI = new System.Windows.Forms.DateTimePicker();
		this._CBLoteS = new System.Windows.Forms.ComboBox();
		this._CBLoteS.SelectedValueChanged += new System.EventHandler(this.CBLoteS_SelectedValueChanged);
		this.RBLot = new System.Windows.Forms.RadioButton();
		this._CBExamenesS = new System.Windows.Forms.ComboBox();
		this._CBExamenesS.SelectedValueChanged += new System.EventHandler(this.CBExamenesS_SelectedValueChanged);
		this.DTPFechaT = new System.Windows.Forms.DateTimePicker();
		this.RBExa = new System.Windows.Forms.RadioButton();
		this._DGVControles = new System.Windows.Forms.DataGridView();
		this._DGVControles.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVControles_CellContentClick);
		this._DGVControles.CurrentCellChanged += new System.EventHandler(this.DGVControles_CurrentCellChanged);
		this.GBIngreso = new System.Windows.Forms.GroupBox();
		this.TBNivel = new System.Windows.Forms.TextBox();
		this.CHFecha = new System.Windows.Forms.CheckBox();
		this.CHExamen = new System.Windows.Forms.CheckBox();
		this.CHHab = new System.Windows.Forms.CheckBox();
		this.CHLote = new System.Windows.Forms.CheckBox();
		this.DTPFechaC = new System.Windows.Forms.DateTimePicker();
		this._CBLote = new System.Windows.Forms.ComboBox();
		this._CBLote.SelectedValueChanged += new System.EventHandler(this.CBLote_SelectedValueChanged);
		this._CBExamen = new System.Windows.Forms.ComboBox();
		this._CBExamen.SelectedValueChanged += new System.EventHandler(this.CBExamen_SelectedValueChanged);
		this.TBFechaE = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.TBExa = new System.Windows.Forms.TextBox();
		this.TBLote = new System.Windows.Forms.TextBox();
		this._TBCom = new System.Windows.Forms.TextBox();
		this._TBCom.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBCom_KeyPress);
		this.lblLis = new System.Windows.Forms.Label();
		this.TBNum = new System.Windows.Forms.TextBox();
		this.TBMed = new System.Windows.Forms.TextBox();
		this.lblTM = new System.Windows.Forms.Label();
		this._TBVal = new System.Windows.Forms.TextBox();
		this._TBVal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBVal_KeyPress);
		this.lblObs = new System.Windows.Forms.Label();
		this.lblMdc = new System.Windows.Forms.Label();
		this.lblPvs = new System.Windows.Forms.Label();
		this.lblProg = new System.Windows.Forms.Label();
		this.lblProc = new System.Windows.Forms.Label();
		this.lblFec = new System.Windows.Forms.Label();
		this._BModificar = new System.Windows.Forms.Button();
		this._BModificar.Click += new System.EventHandler(this.BModificar_Click);
		this._BCrear = new System.Windows.Forms.Button();
		this._BCrear.Click += new System.EventHandler(this.BCrear_Click);
		this._BLimpiar = new System.Windows.Forms.Button();
		this._BLimpiar.Click += new System.EventHandler(this.BLimpiar_Click);
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this._BAplicar = new System.Windows.Forms.Button();
		this._BAplicar.Click += new System.EventHandler(this.BAplicar_Click);
		this._BGenerar = new System.Windows.Forms.Button();
		this._BGenerar.Click += new System.EventHandler(this.BGenerar_Click);
		this.PB = new System.Windows.Forms.ProgressBar();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this._BAceptarG = new System.Windows.Forms.Button();
		this._BAceptarG.Click += new System.EventHandler(this.BAceptarG_Click);
		this._BIngresarG = new System.Windows.Forms.Button();
		this._BIngresarG.Click += new System.EventHandler(this.BIngresarG_Click);
		this._BPegarG = new System.Windows.Forms.Button();
		this._BPegarG.Click += new System.EventHandler(this.BPegarG_Click);
		this._BCopiarG = new System.Windows.Forms.Button();
		this._BCopiarG.Click += new System.EventHandler(this.BCopiarG_Click);
		this._LBExamenesG = new System.Windows.Forms.ListBox();
		this._LBExamenesG.LostFocus += new System.EventHandler(this.LBExamenesG_LostFocus);
		this._LBExamenesG.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LBExamenesG_KeyPress);
		this._LBExamenesG.Click += new System.EventHandler(this.LBExamenesG_Click);
		this.Label6 = new System.Windows.Forms.Label();
		this._LBLotesG = new System.Windows.Forms.ListBox();
		this._LBLotesG.Click += new System.EventHandler(this.LBLotesG_Click);
		this._LBLotesG.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LBLotesG_KeyPress);
		this.GBContenidoG = new System.Windows.Forms.GroupBox();
		this.CBNivelG = new System.Windows.Forms.ComboBox();
		this.CBSeccionG = new System.Windows.Forms.ComboBox();
		this.TBNivelG = new System.Windows.Forms.TextBox();
		this.TBSeccionG = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBLoteG = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this._BCancelarG = new System.Windows.Forms.Button();
		this._BCancelarG.Click += new System.EventHandler(this.BCancelarG_Click);
		this._DTPFResG = new System.Windows.Forms.DateTimePicker();
		this._DTPFResG.ValueChanged += new System.EventHandler(this.DTPFResG_ValueChanged);
		this.Label7 = new System.Windows.Forms.Label();
		this._BCrearG = new System.Windows.Forms.Button();
		this._BCrearG.Click += new System.EventHandler(this.BCrearG_Click);
		this._BEliminarG = new System.Windows.Forms.Button();
		this._BEliminarG.Click += new System.EventHandler(this.BEliminarG_Click);
		this._DGVControlesG = new System.Windows.Forms.DataGridView();
		this._DGVControlesG.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVControlesG_CellContentClick);
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GBSeleccion.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVControles).BeginInit();
		this.GBIngreso.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GBContenidoG.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVControlesG).BeginInit();
		this.TabPage2.SuspendLayout();
		this.SuspendLayout();
		this.LBC.AutoSize = true;
		this.LBC.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label lBC = this.LBC;
		System.Drawing.Point location = new System.Drawing.Point(6, 218);
		lBC.Location = location;
		this.LBC.Name = "LBC";
		System.Windows.Forms.Label lBC2 = this.LBC;
		System.Drawing.Size size = new System.Drawing.Size(62, 13);
		lBC2.Size = size;
		this.LBC.TabIndex = 78;
		this.LBC.Text = "Controles";
		this.GBSeleccion.BackColor = System.Drawing.Color.Transparent;
		this.GBSeleccion.Controls.Add(this.RBTod);
		this.GBSeleccion.Controls.Add(this._BBuscarF);
		this.GBSeleccion.Controls.Add(this.Label4);
		this.GBSeleccion.Controls.Add(this.Label3);
		this.GBSeleccion.Controls.Add(this.DTPFechaI);
		this.GBSeleccion.Controls.Add(this._CBLoteS);
		this.GBSeleccion.Controls.Add(this.RBLot);
		this.GBSeleccion.Controls.Add(this._CBExamenesS);
		this.GBSeleccion.Controls.Add(this.DTPFechaT);
		this.GBSeleccion.Controls.Add(this.RBExa);
		System.Windows.Forms.GroupBox gBSeleccion = this.GBSeleccion;
		location = new System.Drawing.Point(72, 26);
		gBSeleccion.Location = location;
		this.GBSeleccion.Name = "GBSeleccion";
		System.Windows.Forms.GroupBox gBSeleccion2 = this.GBSeleccion;
		size = new System.Drawing.Size(250, 165);
		gBSeleccion2.Size = size;
		this.GBSeleccion.TabIndex = 77;
		this.GBSeleccion.TabStop = false;
		this.GBSeleccion.Text = "Selección";
		this.RBTod.AutoSize = true;
		this.RBTod.Checked = true;
		System.Windows.Forms.RadioButton rBTod = this.RBTod;
		location = new System.Drawing.Point(18, 68);
		rBTod.Location = location;
		this.RBTod.Name = "RBTod";
		System.Windows.Forms.RadioButton rBTod2 = this.RBTod;
		size = new System.Drawing.Size(58, 17);
		rBTod2.Size = size;
		this.RBTod.TabIndex = 179;
		this.RBTod.TabStop = true;
		this.RBTod.Text = "Todos";
		this.RBTod.UseVisualStyleBackColor = true;
		this._BBuscarF.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bBuscarF = this._BBuscarF;
		location = new System.Drawing.Point(181, 89);
		bBuscarF.Location = location;
		this._BBuscarF.Name = "BBuscarF";
		System.Windows.Forms.Button bBuscarF2 = this._BBuscarF;
		size = new System.Drawing.Size(57, 23);
		bBuscarF2.Size = size;
		this._BBuscarF.TabIndex = 178;
		this._BBuscarF.Text = "Buscar";
		this._BBuscarF.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(35, 45);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(91, 13);
		label2.Size = size;
		this.Label4.TabIndex = 177;
		this.Label4.Text = "Fecha Término";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(35, 21);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(75, 13);
		label4.Size = size;
		this.Label3.TabIndex = 176;
		this.Label3.Text = "Fecha Inicio";
		this.DTPFechaI.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaI = this.DTPFechaI;
		location = new System.Drawing.Point(132, 17);
		dTPFechaI.Location = location;
		this.DTPFechaI.Name = "DTPFechaI";
		System.Windows.Forms.DateTimePicker dTPFechaI2 = this.DTPFechaI;
		size = new System.Drawing.Size(105, 21);
		dTPFechaI2.Size = size;
		this.DTPFechaI.TabIndex = 175;
		this._CBLoteS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBLoteS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBLoteS = this._CBLoteS;
		location = new System.Drawing.Point(70, 90);
		cBLoteS.Location = location;
		this._CBLoteS.Name = "CBLoteS";
		System.Windows.Forms.ComboBox cBLoteS2 = this._CBLoteS;
		size = new System.Drawing.Size(105, 21);
		cBLoteS2.Size = size;
		this._CBLoteS.TabIndex = 174;
		this.RBLot.AutoSize = true;
		System.Windows.Forms.RadioButton rBLot = this.RBLot;
		location = new System.Drawing.Point(18, 92);
		rBLot.Location = location;
		this.RBLot.Name = "RBLot";
		System.Windows.Forms.RadioButton rBLot2 = this.RBLot;
		size = new System.Drawing.Size(49, 17);
		rBLot2.Size = size;
		this.RBLot.TabIndex = 173;
		this.RBLot.Text = "Lote";
		this.RBLot.UseVisualStyleBackColor = true;
		this._CBExamenesS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBExamenesS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBExamenesS = this._CBExamenesS;
		location = new System.Drawing.Point(37, 134);
		cBExamenesS.Location = location;
		this._CBExamenesS.Name = "CBExamenesS";
		System.Windows.Forms.ComboBox cBExamenesS2 = this._CBExamenesS;
		size = new System.Drawing.Size(200, 21);
		cBExamenesS2.Size = size;
		this._CBExamenesS.TabIndex = 172;
		this.DTPFechaT.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaT = this.DTPFechaT;
		location = new System.Drawing.Point(132, 41);
		dTPFechaT.Location = location;
		this.DTPFechaT.Name = "DTPFechaT";
		System.Windows.Forms.DateTimePicker dTPFechaT2 = this.DTPFechaT;
		size = new System.Drawing.Size(105, 21);
		dTPFechaT2.Size = size;
		this.DTPFechaT.TabIndex = 171;
		this.RBExa.AutoSize = true;
		System.Windows.Forms.RadioButton rBExa = this.RBExa;
		location = new System.Drawing.Point(18, 116);
		rBExa.Location = location;
		this.RBExa.Name = "RBExa";
		System.Windows.Forms.RadioButton rBExa2 = this.RBExa;
		size = new System.Drawing.Size(71, 17);
		rBExa2.Size = size;
		this.RBExa.TabIndex = 2;
		this.RBExa.Text = "Examen";
		this.RBExa.UseVisualStyleBackColor = true;
		this._DGVControles.AllowUserToAddRows = false;
		this._DGVControles.AllowUserToDeleteRows = false;
		this._DGVControles.BackgroundColor = System.Drawing.SystemColors.InactiveBorder;
		this._DGVControles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVControles = this._DGVControles;
		location = new System.Drawing.Point(110, 237);
		dGVControles.Location = location;
		this._DGVControles.MultiSelect = false;
		this._DGVControles.Name = "DGVControles";
		this._DGVControles.ReadOnly = true;
		this._DGVControles.RowHeadersWidth = 24;
		this._DGVControles.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVControles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVControles2 = this._DGVControles;
		size = new System.Drawing.Size(644, 287);
		dGVControles2.Size = size;
		this._DGVControles.TabIndex = 76;
		this.GBIngreso.BackColor = System.Drawing.Color.Transparent;
		this.GBIngreso.Controls.Add(this.TBNivel);
		this.GBIngreso.Controls.Add(this.CHFecha);
		this.GBIngreso.Controls.Add(this.CHExamen);
		this.GBIngreso.Controls.Add(this.CHHab);
		this.GBIngreso.Controls.Add(this.CHLote);
		this.GBIngreso.Controls.Add(this.DTPFechaC);
		this.GBIngreso.Controls.Add(this._CBLote);
		this.GBIngreso.Controls.Add(this._CBExamen);
		this.GBIngreso.Controls.Add(this.TBFechaE);
		this.GBIngreso.Controls.Add(this.Label2);
		this.GBIngreso.Controls.Add(this.TBExa);
		this.GBIngreso.Controls.Add(this.TBLote);
		this.GBIngreso.Controls.Add(this._TBCom);
		this.GBIngreso.Controls.Add(this.lblLis);
		this.GBIngreso.Controls.Add(this.TBNum);
		this.GBIngreso.Controls.Add(this.TBMed);
		this.GBIngreso.Controls.Add(this.lblTM);
		this.GBIngreso.Controls.Add(this._TBVal);
		this.GBIngreso.Controls.Add(this.lblObs);
		this.GBIngreso.Controls.Add(this.lblMdc);
		this.GBIngreso.Controls.Add(this.lblPvs);
		this.GBIngreso.Controls.Add(this.lblProg);
		this.GBIngreso.Controls.Add(this.lblProc);
		this.GBIngreso.Controls.Add(this.lblFec);
		this.GBIngreso.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox gBIngreso = this.GBIngreso;
		location = new System.Drawing.Point(351, 8);
		gBIngreso.Location = location;
		this.GBIngreso.Name = "GBIngreso";
		System.Windows.Forms.GroupBox gBIngreso2 = this.GBIngreso;
		size = new System.Drawing.Size(449, 215);
		gBIngreso2.Size = size;
		this.GBIngreso.TabIndex = 75;
		this.GBIngreso.TabStop = false;
		this.GBIngreso.Text = "Ingreso";
		this.TBNivel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNivel = this.TBNivel;
		location = new System.Drawing.Point(298, 22);
		tBNivel.Location = location;
		this.TBNivel.MaxLength = 50;
		this.TBNivel.Name = "TBNivel";
		this.TBNivel.ReadOnly = true;
		System.Windows.Forms.TextBox tBNivel2 = this.TBNivel;
		size = new System.Drawing.Size(134, 23);
		tBNivel2.Size = size;
		this.TBNivel.TabIndex = 177;
		this.CHFecha.AutoSize = true;
		System.Windows.Forms.CheckBox cHFecha = this.CHFecha;
		location = new System.Drawing.Point(105, 109);
		cHFecha.Location = location;
		this.CHFecha.Name = "CHFecha";
		System.Windows.Forms.CheckBox cHFecha2 = this.CHFecha;
		size = new System.Drawing.Size(15, 14);
		cHFecha2.Size = size;
		this.CHFecha.TabIndex = 176;
		this.CHFecha.UseVisualStyleBackColor = true;
		this.CHExamen.AutoSize = true;
		System.Windows.Forms.CheckBox cHExamen = this.CHExamen;
		location = new System.Drawing.Point(105, 54);
		cHExamen.Location = location;
		this.CHExamen.Name = "CHExamen";
		System.Windows.Forms.CheckBox cHExamen2 = this.CHExamen;
		size = new System.Drawing.Size(15, 14);
		cHExamen2.Size = size;
		this.CHExamen.TabIndex = 175;
		this.CHExamen.UseVisualStyleBackColor = true;
		this.CHHab.AutoSize = true;
		this.CHHab.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHHab = this.CHHab;
		location = new System.Drawing.Point(17, 191);
		cHHab.Location = location;
		this.CHHab.Name = "CHHab";
		System.Windows.Forms.CheckBox cHHab2 = this.CHHab;
		size = new System.Drawing.Size(122, 17);
		cHHab2.Size = size;
		this.CHHab.TabIndex = 174;
		this.CHHab.Text = "Habilitado          ";
		this.CHHab.UseVisualStyleBackColor = true;
		this.CHLote.AutoSize = true;
		System.Windows.Forms.CheckBox cHLote = this.CHLote;
		location = new System.Drawing.Point(105, 26);
		cHLote.Location = location;
		this.CHLote.Name = "CHLote";
		System.Windows.Forms.CheckBox cHLote2 = this.CHLote;
		size = new System.Drawing.Size(15, 14);
		cHLote2.Size = size;
		this.CHLote.TabIndex = 173;
		this.CHLote.UseVisualStyleBackColor = true;
		this.DTPFechaC.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaC = this.DTPFechaC;
		location = new System.Drawing.Point(125, 105);
		dTPFechaC.Location = location;
		this.DTPFechaC.Name = "DTPFechaC";
		System.Windows.Forms.DateTimePicker dTPFechaC2 = this.DTPFechaC;
		size = new System.Drawing.Size(105, 21);
		dTPFechaC2.Size = size;
		this.DTPFechaC.TabIndex = 171;
		this._CBLote.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBLote.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBLote = this._CBLote;
		location = new System.Drawing.Point(124, 23);
		cBLote.Location = location;
		this._CBLote.Name = "CBLote";
		System.Windows.Forms.ComboBox cBLote2 = this._CBLote;
		size = new System.Drawing.Size(133, 21);
		cBLote2.Size = size;
		this._CBLote.TabIndex = 96;
		this._CBExamen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBExamen.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBExamen = this._CBExamen;
		location = new System.Drawing.Point(124, 50);
		cBExamen.Location = location;
		this._CBExamen.Name = "CBExamen";
		System.Windows.Forms.ComboBox cBExamen2 = this._CBExamen;
		size = new System.Drawing.Size(216, 21);
		cBExamen2.Size = size;
		this._CBExamen.TabIndex = 95;
		this.TBFechaE.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBFechaE = this.TBFechaE;
		location = new System.Drawing.Point(329, 104);
		tBFechaE.Location = location;
		this.TBFechaE.MaxLength = 8;
		this.TBFechaE.Name = "TBFechaE";
		this.TBFechaE.ReadOnly = true;
		System.Windows.Forms.TextBox tBFechaE2 = this.TBFechaE;
		size = new System.Drawing.Size(102, 23);
		tBFechaE2.Size = size;
		this.TBFechaE.TabIndex = 64;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(254, 109);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(69, 13);
		label6.Size = size;
		this.Label2.TabIndex = 63;
		this.Label2.Text = "Fecha Exp.";
		this.TBExa.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBExa = this.TBExa;
		location = new System.Drawing.Point(123, 49);
		tBExa.Location = location;
		this.TBExa.MaxLength = 50;
		this.TBExa.Name = "TBExa";
		this.TBExa.ReadOnly = true;
		System.Windows.Forms.TextBox tBExa2 = this.TBExa;
		size = new System.Drawing.Size(216, 23);
		tBExa2.Size = size;
		this.TBExa.TabIndex = 57;
		this.TBLote.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBLote = this.TBLote;
		location = new System.Drawing.Point(123, 22);
		tBLote.Location = location;
		this.TBLote.MaxLength = 50;
		this.TBLote.Name = "TBLote";
		System.Windows.Forms.TextBox tBLote2 = this.TBLote;
		size = new System.Drawing.Size(133, 23);
		tBLote2.Size = size;
		this.TBLote.TabIndex = 55;
		this._TBCom.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCom = this._TBCom;
		location = new System.Drawing.Point(125, 160);
		tBCom.Location = location;
		this._TBCom.MaxLength = 50;
		this._TBCom.Name = "TBCom";
		System.Windows.Forms.TextBox tBCom2 = this._TBCom;
		size = new System.Drawing.Size(267, 23);
		tBCom2.Size = size;
		this._TBCom.TabIndex = 54;
		this.lblLis.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblLis;
		location = new System.Drawing.Point(17, 165);
		label7.Location = location;
		this.lblLis.Name = "lblLis";
		System.Windows.Forms.Label label8 = this.lblLis;
		size = new System.Drawing.Size(74, 13);
		label8.Size = size;
		this.lblLis.TabIndex = 53;
		this.lblLis.Text = "Comentario";
		this.TBNum.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNum = this.TBNum;
		location = new System.Drawing.Point(387, 75);
		tBNum.Location = location;
		this.TBNum.MaxLength = 2;
		this.TBNum.Name = "TBNum";
		System.Windows.Forms.TextBox tBNum2 = this.TBNum;
		size = new System.Drawing.Size(44, 23);
		tBNum2.Size = size;
		this.TBNum.TabIndex = 48;
		this.TBMed.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBMed = this.TBMed;
		location = new System.Drawing.Point(329, 132);
		tBMed.Location = location;
		this.TBMed.MaxLength = 10;
		this.TBMed.Name = "TBMed";
		this.TBMed.ReadOnly = true;
		System.Windows.Forms.TextBox tBMed2 = this.TBMed;
		size = new System.Drawing.Size(102, 23);
		tBMed2.Size = size;
		this.TBMed.TabIndex = 43;
		this.lblTM.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblTM;
		location = new System.Drawing.Point(282, 135);
		label9.Location = location;
		this.lblTM.Name = "lblTM";
		System.Windows.Forms.Label label10 = this.lblTM;
		size = new System.Drawing.Size(40, 13);
		label10.Size = size;
		this.lblTM.TabIndex = 42;
		this.lblTM.Text = "Media";
		this._TBVal.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBVal = this._TBVal;
		location = new System.Drawing.Point(125, 132);
		tBVal.Location = location;
		this._TBVal.MaxLength = 10;
		this._TBVal.Name = "TBVal";
		System.Windows.Forms.TextBox tBVal2 = this._TBVal;
		size = new System.Drawing.Size(85, 23);
		tBVal2.Size = size;
		this._TBVal.TabIndex = 29;
		this.lblObs.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblObs;
		location = new System.Drawing.Point(17, 137);
		label11.Location = location;
		this.lblObs.Name = "lblObs";
		System.Windows.Forms.Label label12 = this.lblObs;
		size = new System.Drawing.Size(36, 13);
		label12.Size = size;
		this.lblObs.TabIndex = 24;
		this.lblObs.Text = "Valor";
		this.lblMdc.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblMdc;
		location = new System.Drawing.Point(262, 80);
		label13.Location = location;
		this.lblMdc.Name = "lblMdc";
		System.Windows.Forms.Label label14 = this.lblMdc;
		size = new System.Drawing.Size(118, 13);
		label14.Size = size;
		this.lblMdc.TabIndex = 23;
		this.lblMdc.Text = "# Muestra en el día";
		this.lblPvs.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblPvs;
		location = new System.Drawing.Point(17, 109);
		label15.Location = location;
		this.lblPvs.Name = "lblPvs";
		System.Windows.Forms.Label label16 = this.lblPvs;
		size = new System.Drawing.Size(86, 13);
		label16.Size = size;
		this.lblPvs.TabIndex = 22;
		this.lblPvs.Text = "Fecha Control";
		this.lblProg.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblProg;
		location = new System.Drawing.Point(262, 26);
		label17.Location = location;
		this.lblProg.Name = "lblProg";
		System.Windows.Forms.Label label18 = this.lblProg;
		size = new System.Drawing.Size(35, 13);
		label18.Size = size;
		this.lblProg.TabIndex = 21;
		this.lblProg.Text = "Nivel";
		this.lblProc.AutoSize = true;
		System.Windows.Forms.Label label19 = this.lblProc;
		location = new System.Drawing.Point(17, 54);
		label19.Location = location;
		this.lblProc.Name = "lblProc";
		System.Windows.Forms.Label label20 = this.lblProc;
		size = new System.Drawing.Size(53, 13);
		label20.Size = size;
		this.lblProc.TabIndex = 20;
		this.lblProc.Text = "Examen";
		this.lblFec.AutoSize = true;
		System.Windows.Forms.Label label21 = this.lblFec;
		location = new System.Drawing.Point(17, 27);
		label21.Location = location;
		this.lblFec.Name = "lblFec";
		System.Windows.Forms.Label label22 = this.lblFec;
		size = new System.Drawing.Size(49, 13);
		label22.Size = size;
		this.lblFec.TabIndex = 0;
		this.lblFec.Text = "N° Lote";
		System.Windows.Forms.Button bModificar = this._BModificar;
		location = new System.Drawing.Point(328, 531);
		bModificar.Location = location;
		this._BModificar.Name = "BModificar";
		System.Windows.Forms.Button bModificar2 = this._BModificar;
		size = new System.Drawing.Size(67, 24);
		bModificar2.Size = size;
		this._BModificar.TabIndex = 85;
		this._BModificar.Text = "Modificar";
		this._BModificar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCrear = this._BCrear;
		location = new System.Drawing.Point(255, 531);
		bCrear.Location = location;
		this._BCrear.Name = "BCrear";
		System.Windows.Forms.Button bCrear2 = this._BCrear;
		size = new System.Drawing.Size(67, 24);
		bCrear2.Size = size;
		this._BCrear.TabIndex = 84;
		this._BCrear.Text = "Crear";
		this._BCrear.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bLimpiar = this._BLimpiar;
		location = new System.Drawing.Point(442, 531);
		bLimpiar.Location = location;
		this._BLimpiar.Name = "BLimpiar";
		System.Windows.Forms.Button bLimpiar2 = this._BLimpiar;
		size = new System.Drawing.Size(67, 24);
		bLimpiar2.Size = size;
		this._BLimpiar.TabIndex = 87;
		this._BLimpiar.Text = "Limpiar";
		this._BLimpiar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(627, 531);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(67, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 83;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		this._BCancelar.Visible = false;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(550, 531);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(67, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 82;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._BAceptar.Visible = false;
		System.Windows.Forms.Button bAplicar = this._BAplicar;
		location = new System.Drawing.Point(242, 199);
		bAplicar.Location = location;
		this._BAplicar.Name = "BAplicar";
		System.Windows.Forms.Button bAplicar2 = this._BAplicar;
		size = new System.Drawing.Size(67, 24);
		bAplicar2.Size = size;
		this._BAplicar.TabIndex = 88;
		this._BAplicar.Text = "Aplicar";
		this._BAplicar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bGenerar = this._BGenerar;
		location = new System.Drawing.Point(110, 531);
		bGenerar.Location = location;
		this._BGenerar.Name = "BGenerar";
		System.Windows.Forms.Button bGenerar2 = this._BGenerar;
		size = new System.Drawing.Size(67, 24);
		bGenerar2.Size = size;
		this._BGenerar.TabIndex = 89;
		this._BGenerar.Text = "Generar";
		this._BGenerar.UseVisualStyleBackColor = true;
		System.Windows.Forms.ProgressBar pB = this.PB;
		location = new System.Drawing.Point(594, 534);
		pB.Location = location;
		this.PB.Name = "PB";
		System.Windows.Forms.ProgressBar pB2 = this.PB;
		size = new System.Drawing.Size(158, 19);
		pB2.Size = size;
		this.PB.TabIndex = 90;
		this.PB.Visible = false;
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(12, 12);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(860, 592);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 190;
		this.TabPage1.Controls.Add(this._BAceptarG);
		this.TabPage1.Controls.Add(this._BIngresarG);
		this.TabPage1.Controls.Add(this._BPegarG);
		this.TabPage1.Controls.Add(this._BCopiarG);
		this.TabPage1.Controls.Add(this._LBExamenesG);
		this.TabPage1.Controls.Add(this.Label6);
		this.TabPage1.Controls.Add(this._LBLotesG);
		this.TabPage1.Controls.Add(this.GBContenidoG);
		this.TabPage1.Controls.Add(this._BCancelarG);
		this.TabPage1.Controls.Add(this._DTPFResG);
		this.TabPage1.Controls.Add(this.Label7);
		this.TabPage1.Controls.Add(this._BCrearG);
		this.TabPage1.Controls.Add(this._BEliminarG);
		this.TabPage1.Controls.Add(this._DGVControlesG);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(852, 566);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Grupal";
		this.TabPage1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptarG = this._BAceptarG;
		location = new System.Drawing.Point(59, 473);
		bAceptarG.Location = location;
		this._BAceptarG.Name = "BAceptarG";
		System.Windows.Forms.Button bAceptarG2 = this._BAceptarG;
		size = new System.Drawing.Size(67, 24);
		bAceptarG2.Size = size;
		this._BAceptarG.TabIndex = 188;
		this._BAceptarG.Text = "Aceptar";
		this._BAceptarG.UseVisualStyleBackColor = true;
		this._BAceptarG.Visible = false;
		System.Windows.Forms.Button bIngresarG = this._BIngresarG;
		location = new System.Drawing.Point(59, 486);
		bIngresarG.Location = location;
		this._BIngresarG.Name = "BIngresarG";
		System.Windows.Forms.Button bIngresarG2 = this._BIngresarG;
		size = new System.Drawing.Size(67, 24);
		bIngresarG2.Size = size;
		this._BIngresarG.TabIndex = 196;
		this._BIngresarG.Text = "Ingresar";
		this._BIngresarG.UseVisualStyleBackColor = true;
		this._BPegarG.Enabled = false;
		System.Windows.Forms.Button bPegarG = this._BPegarG;
		location = new System.Drawing.Point(743, 539);
		bPegarG.Location = location;
		this._BPegarG.Name = "BPegarG";
		System.Windows.Forms.Button bPegarG2 = this._BPegarG;
		size = new System.Drawing.Size(67, 24);
		bPegarG2.Size = size;
		this._BPegarG.TabIndex = 195;
		this._BPegarG.Text = "Pegar";
		this._BPegarG.UseVisualStyleBackColor = true;
		this._BPegarG.Visible = false;
		this._BCopiarG.Enabled = false;
		System.Windows.Forms.Button bCopiarG = this._BCopiarG;
		location = new System.Drawing.Point(673, 539);
		bCopiarG.Location = location;
		this._BCopiarG.Name = "BCopiarG";
		System.Windows.Forms.Button bCopiarG2 = this._BCopiarG;
		size = new System.Drawing.Size(67, 24);
		bCopiarG2.Size = size;
		this._BCopiarG.TabIndex = 194;
		this._BCopiarG.Text = "Copiar";
		this._BCopiarG.UseVisualStyleBackColor = true;
		this._BCopiarG.Visible = false;
		this._LBExamenesG.FormattingEnabled = true;
		System.Windows.Forms.ListBox lBExamenesG = this._LBExamenesG;
		location = new System.Drawing.Point(366, 80);
		lBExamenesG.Location = location;
		this._LBExamenesG.Name = "LBExamenesG";
		System.Windows.Forms.ListBox lBExamenesG2 = this._LBExamenesG;
		size = new System.Drawing.Size(185, 446);
		lBExamenesG2.Size = size;
		this._LBExamenesG.TabIndex = 193;
		this._LBExamenesG.Visible = false;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label6;
		location = new System.Drawing.Point(71, 81);
		label23.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label24 = this.Label6;
		size = new System.Drawing.Size(37, 13);
		label24.Size = size;
		this.Label6.TabIndex = 191;
		this.Label6.Text = "Lotes";
		this._LBLotesG.FormattingEnabled = true;
		System.Windows.Forms.ListBox lBLotesG = this._LBLotesG;
		location = new System.Drawing.Point(33, 95);
		lBLotesG.Location = location;
		this._LBLotesG.Name = "LBLotesG";
		System.Windows.Forms.ListBox lBLotesG2 = this._LBLotesG;
		size = new System.Drawing.Size(115, 355);
		lBLotesG2.Size = size;
		this._LBLotesG.TabIndex = 192;
		this.GBContenidoG.Controls.Add(this.CBNivelG);
		this.GBContenidoG.Controls.Add(this.CBSeccionG);
		this.GBContenidoG.Controls.Add(this.TBNivelG);
		this.GBContenidoG.Controls.Add(this.TBSeccionG);
		this.GBContenidoG.Controls.Add(this.Label5);
		this.GBContenidoG.Controls.Add(this.TBLoteG);
		this.GBContenidoG.Controls.Add(this.Label1);
		this.GBContenidoG.Controls.Add(this.Label8);
		this.GBContenidoG.Enabled = false;
		System.Windows.Forms.GroupBox gBContenidoG = this.GBContenidoG;
		location = new System.Drawing.Point(182, 8);
		gBContenidoG.Location = location;
		this.GBContenidoG.Name = "GBContenidoG";
		System.Windows.Forms.GroupBox gBContenidoG2 = this.GBContenidoG;
		size = new System.Drawing.Size(636, 50);
		gBContenidoG2.Size = size;
		this.GBContenidoG.TabIndex = 190;
		this.GBContenidoG.TabStop = false;
		this.CBNivelG.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBNivelG.FormattingEnabled = true;
		this.CBNivelG.Items.AddRange(new object[9] { "", "Normal", "Patológico", "Patológico Alto", "Patológico Bajo", "Positivo (+)", "Negativo (-)", "Reactivo", "No Reactivo" });
		System.Windows.Forms.ComboBox cBNivelG = this.CBNivelG;
		location = new System.Drawing.Point(488, 17);
		cBNivelG.Location = location;
		this.CBNivelG.Name = "CBNivelG";
		System.Windows.Forms.ComboBox cBNivelG2 = this.CBNivelG;
		size = new System.Drawing.Size(133, 21);
		cBNivelG2.Size = size;
		this.CBNivelG.TabIndex = 184;
		this.CBSeccionG.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSeccionG.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBSeccionG = this.CBSeccionG;
		location = new System.Drawing.Point(280, 17);
		cBSeccionG.Location = location;
		this.CBSeccionG.Name = "CBSeccionG";
		System.Windows.Forms.ComboBox cBSeccionG2 = this.CBSeccionG;
		size = new System.Drawing.Size(133, 21);
		cBSeccionG2.Size = size;
		this.CBSeccionG.TabIndex = 183;
		this.TBNivelG.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNivelG = this.TBNivelG;
		location = new System.Drawing.Point(488, 16);
		tBNivelG.Location = location;
		this.TBNivelG.MaxLength = 50;
		this.TBNivelG.Name = "TBNivelG";
		this.TBNivelG.ReadOnly = true;
		System.Windows.Forms.TextBox tBNivelG2 = this.TBNivelG;
		size = new System.Drawing.Size(133, 23);
		tBNivelG2.Size = size;
		this.TBNivelG.TabIndex = 181;
		this.TBSeccionG.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSeccionG = this.TBSeccionG;
		location = new System.Drawing.Point(280, 16);
		tBSeccionG.Location = location;
		this.TBSeccionG.MaxLength = 50;
		this.TBSeccionG.Name = "TBSeccionG";
		this.TBSeccionG.ReadOnly = true;
		System.Windows.Forms.TextBox tBSeccionG2 = this.TBSeccionG;
		size = new System.Drawing.Size(133, 23);
		tBSeccionG2.Size = size;
		this.TBSeccionG.TabIndex = 180;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label5;
		location = new System.Drawing.Point(222, 20);
		label25.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label26 = this.Label5;
		size = new System.Drawing.Size(51, 13);
		label26.Size = size;
		this.Label5.TabIndex = 179;
		this.Label5.Text = "Sección";
		this.TBLoteG.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBLoteG = this.TBLoteG;
		location = new System.Drawing.Point(74, 16);
		tBLoteG.Location = location;
		this.TBLoteG.MaxLength = 50;
		this.TBLoteG.Name = "TBLoteG";
		System.Windows.Forms.TextBox tBLoteG2 = this.TBLoteG;
		size = new System.Drawing.Size(133, 23);
		tBLoteG2.Size = size;
		this.TBLoteG.TabIndex = 178;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label1;
		location = new System.Drawing.Point(16, 20);
		label27.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label28 = this.Label1;
		size = new System.Drawing.Size(49, 13);
		label28.Size = size;
		this.Label1.TabIndex = 177;
		this.Label1.Text = "N° Lote";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label8;
		location = new System.Drawing.Point(447, 21);
		label29.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label30 = this.Label8;
		size = new System.Drawing.Size(35, 13);
		label30.Size = size;
		this.Label8.TabIndex = 171;
		this.Label8.Text = "Nivel";
		System.Windows.Forms.Button bCancelarG = this._BCancelarG;
		location = new System.Drawing.Point(59, 500);
		bCancelarG.Location = location;
		this._BCancelarG.Name = "BCancelarG";
		System.Windows.Forms.Button bCancelarG2 = this._BCancelarG;
		size = new System.Drawing.Size(67, 24);
		bCancelarG2.Size = size;
		this._BCancelarG.TabIndex = 189;
		this._BCancelarG.Text = "Cancelar";
		this._BCancelarG.UseVisualStyleBackColor = true;
		this._BCancelarG.Visible = false;
		this._DTPFResG.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFResG = this._DTPFResG;
		location = new System.Drawing.Point(39, 51);
		dTPFResG.Location = location;
		this._DTPFResG.Name = "DTPFResG";
		System.Windows.Forms.DateTimePicker dTPFResG2 = this._DTPFResG;
		size = new System.Drawing.Size(105, 21);
		dTPFResG2.Size = size;
		this._DTPFResG.TabIndex = 176;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label7;
		location = new System.Drawing.Point(30, 35);
		label31.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label32 = this.Label7;
		size = new System.Drawing.Size(106, 13);
		label32.Size = size;
		this.Label7.TabIndex = 172;
		this.Label7.Text = "Fecha Resultados";
		System.Windows.Forms.Button bCrearG = this._BCrearG;
		location = new System.Drawing.Point(59, 459);
		bCrearG.Location = location;
		this._BCrearG.Name = "BCrearG";
		System.Windows.Forms.Button bCrearG2 = this._BCrearG;
		size = new System.Drawing.Size(67, 24);
		bCrearG2.Size = size;
		this._BCrearG.TabIndex = 185;
		this._BCrearG.Text = "Crear";
		this._BCrearG.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarG = this._BEliminarG;
		location = new System.Drawing.Point(59, 513);
		bEliminarG.Location = location;
		this._BEliminarG.Name = "BEliminarG";
		System.Windows.Forms.Button bEliminarG2 = this._BEliminarG;
		size = new System.Drawing.Size(67, 24);
		bEliminarG2.Size = size;
		this._BEliminarG.TabIndex = 187;
		this._BEliminarG.Text = "Eliminar";
		this._BEliminarG.UseVisualStyleBackColor = true;
		this._BEliminarG.Visible = false;
		this._DGVControlesG.AllowUserToDeleteRows = false;
		this._DGVControlesG.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVControlesG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVControlesG = this._DGVControlesG;
		location = new System.Drawing.Point(182, 71);
		dGVControlesG.Location = location;
		this._DGVControlesG.MultiSelect = false;
		this._DGVControlesG.Name = "DGVControlesG";
		this._DGVControlesG.ReadOnly = true;
		this._DGVControlesG.RowHeadersWidth = 24;
		this._DGVControlesG.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVControlesG.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVControlesG2 = this._DGVControlesG;
		size = new System.Drawing.Size(636, 465);
		dGVControlesG2.Size = size;
		this._DGVControlesG.TabIndex = 184;
		this.TabPage2.Controls.Add(this.LBC);
		this.TabPage2.Controls.Add(this._DGVControles);
		this.TabPage2.Controls.Add(this._BAplicar);
		this.TabPage2.Controls.Add(this.PB);
		this.TabPage2.Controls.Add(this._BLimpiar);
		this.TabPage2.Controls.Add(this.GBSeleccion);
		this.TabPage2.Controls.Add(this._BGenerar);
		this.TabPage2.Controls.Add(this.GBIngreso);
		this.TabPage2.Controls.Add(this._BAceptar);
		this.TabPage2.Controls.Add(this._BCancelar);
		this.TabPage2.Controls.Add(this._BModificar);
		this.TabPage2.Controls.Add(this._BCrear);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(852, 566);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Individual";
		this.TabPage2.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(884, 616);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Controles";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Ingreso Manual de Valores de Controles";
		this.GBSeleccion.ResumeLayout(false);
		this.GBSeleccion.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVControles).EndInit();
		this.GBIngreso.ResumeLayout(false);
		this.GBIngreso.PerformLayout();
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.GBContenidoG.ResumeLayout(false);
		this.GBContenidoG.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVControlesG).EndInit();
		this.TabPage2.ResumeLayout(false);
		this.TabPage2.PerformLayout();
		this.ResumeLayout(false);
	}

	private void Controles_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		admin = Class4.EsAdmin(MyProject.Forms.Menu44_ControldeCalidad.TSSLUsuario.Text);
		proceso = true;
		FijarColumnas();
		LeerLotes();
		LeerSecciones();
		LeerExamenes("");
		LeerControles();
		HabilitarBotones();
		HabilitarBotonesG();
		DesHabilitarTextos();
		proceso = false;
	}

	private void VentanaControles_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape && LBExamenesG.Visible)
		{
			LBExamenesG.Visible = false;
		}
	}

	public void FijarColumnas()
	{
		DataGridView dGVControles = DGVControles;
		dGVControles.Columns.Clear();
		dGVControles.Columns.Add("Fecha", "Fecha");
		dGVControles.Columns.Add("Lote", "Lote");
		dGVControles.Columns.Add("Parametro", "Parametro");
		dGVControles.Columns.Add("Nivel", "Nivel");
		dGVControles.Columns.Add("#", "#");
		dGVControles.Columns.Add("Valor", "Valor");
		dGVControles.Columns.Add("Comentario", "Comentario");
		dGVControles.RowsDefaultCellStyle.BackColor = Color.White;
		dGVControles.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVControles.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVControles.Columns[0].Width = 80;
		dGVControles.Columns[1].Width = 80;
		dGVControles.Columns[2].Width = 100;
		dGVControles.Columns[3].Width = 80;
		dGVControles.Columns[4].Width = 40;
		dGVControles.Columns[5].Width = 60;
		dGVControles.Columns[6].Width = 100;
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "Hab";
		dataGridViewCheckBoxColumn.HeaderText = "Hab";
		dGVControles.Columns.Add(dataGridViewCheckBoxColumn);
		dGVControles.Columns[7].Width = 30;
		dGVControles.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "-";
		dataGridViewButtonColumn.HeaderText = "-";
		dGVControles.Columns.Add(dataGridViewButtonColumn);
		dGVControles.Columns[8].Width = 30;
		dGVControles.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVControles.Columns.Add("", "");
		dGVControles.Columns[9].Width = 20;
		dGVControles = null;
		DataGridView dGVControlesG = DGVControlesG;
		dGVControlesG.Columns.Clear();
		dGVControlesG.Columns.Add("Parametro", "Parametro");
		DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn2.Name = "+";
		dataGridViewButtonColumn2.HeaderText = "+";
		dGVControlesG.Columns.Add(dataGridViewButtonColumn2);
		dGVControlesG.Columns[1].Width = 30;
		dGVControlesG.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVControlesG.Columns.Add("examen", "examen");
		dGVControlesG.Columns.Add("#", "#");
		dGVControlesG.Columns.Add("Valor", "Valor");
		dGVControlesG.Columns.Add("Comentario", "Comentario");
		dGVControlesG.Columns[0].Width = 200;
		dGVControlesG.Columns[1].Width = 30;
		dGVControlesG.Columns[2].Visible = false;
		dGVControlesG.Columns[3].Width = 30;
		dGVControlesG.Columns[4].Width = 60;
		dGVControlesG.Columns[5].Width = 200;
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn2.Name = "Hab";
		dataGridViewCheckBoxColumn2.HeaderText = "Hab";
		dGVControlesG.Columns.Add(dataGridViewCheckBoxColumn2);
		dGVControlesG.Columns[6].Width = 30;
		dGVControlesG.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		DataGridViewButtonColumn dataGridViewButtonColumn3 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn3.Name = "-";
		dataGridViewButtonColumn3.HeaderText = "-";
		dGVControlesG.Columns.Add(dataGridViewButtonColumn3);
		dGVControlesG.Columns[7].Width = 30;
		dGVControlesG.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVControlesG.Columns.Add("", "");
		dGVControlesG.Columns[8].Width = 20;
		dGVControlesG = null;
	}

	public void LeerLotes()
	{
		string right = "";
		LBLotesG.Items.Clear();
		CBLote.Items.Clear();
		CBLoteS.Items.Clear();
		CBLote.Items.Add("");
		CBLoteS.Items.Add("");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT lote, fecha FROM controlesdefL GROUP BY lote, fecha ORDER BY fecha DESC, lote", oleDbConnection);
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
				string text = oleDbDataReader["lote"].ToString();
				if (Operators.CompareString(text, right, TextCompare: false) != 0)
				{
					LBLotesG.Items.Add(text);
					CBLote.Items.Add(text);
					CBLoteS.Items.Add(text);
					CBLoteS.Text = text;
					right = text;
				}
			}
		}
	}

	public void LeerExamenes(string seccion)
	{
		CBExamen.Items.Clear();
		CBExamenesS.Items.Clear();
		LBExamenesG.Items.Clear();
		CBExamen.Items.Add("");
		string cmdText = ((Operators.CompareString(seccion, "", TextCompare: false) != 0) ? ("SELECT compacto FROM examenesdefL WHERE controlable= 1 AND seccion= '" + Class4.CodigoDe("E2", seccion) + "' ORDER BY nombre") : "SELECT compacto FROM examenesdefL WHERE controlable= 1 ORDER BY nombre");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					LBExamenesG.Items.Add(oleDbDataReader["compacto"].ToString());
				}
			}
		}
		cmdText = "SELECT compacto FROM examenesdefL WHERE controlable= 1 ORDER BY nombre";
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				while (oleDbDataReader2.Read())
				{
					CBExamen.Items.Add(oleDbDataReader2["compacto"].ToString());
					CBExamenesS.Items.Add(oleDbDataReader2["compacto"].ToString());
				}
			}
		}
	}

	public void LeerSecciones()
	{
		CBSeccionG.Items.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 2 AND selecto= 1 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBSeccionG.Items.Add(oleDbDataReader["nombre"].ToString());
				}
			}
		}
	}

	public void LeerControles()
	{
		DGVControles.Rows.Clear();
		int num = checked(DTPFechaT.Value.Year * 10000 + DTPFechaT.Value.Month * 100 + DTPFechaT.Value.Day);
		string text = Class4.CodigoDe("P", CBExamenesS.Text, "compacto");
		DateTime value = DTPFechaI.Value;
		DateTime value2 = DTPFechaT.Value;
		string text2 = "fecha>= " + Conversions.ToString(Class4.FAbsolutaF(value)) + " AND fecha<= " + Conversions.ToString(Class4.FAbsolutaF(value2));
		if (RBTod.Checked)
		{
			sel = "SELECT * FROM controlesdetL WHERE " + text2 + " ORDER BY examen, nivel, fecha, linea";
		}
		if (RBExa.Checked)
		{
			sel = "SELECT * FROM controlesdetL WHERE " + text2 + " AND examen= '" + text + "' ORDER BY fecha, nivel, linea";
		}
		if (RBLot.Checked)
		{
			sel = "SELECT * FROM controlesdetL WHERE " + text2 + " AND lote= '" + CBLoteS.Text + "' ORDER BY examen, nivel, fecha, linea";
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
					string text3 = Class4.FechaLegible(oleDbDataReader["fecha"].ToString());
					bool flag = true;
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["habilitado"])) && Conversions.ToInteger(oleDbDataReader["habilitado"]) == 0)
					{
						flag = false;
					}
					DGVControles.Rows.Add(text3, oleDbDataReader["lote"].ToString(), Class4.NombreDe("P", oleDbDataReader["examen"].ToString(), "compacto"), NivelDe(oleDbDataReader["lote"].ToString(), oleDbDataReader["examen"].ToString()), oleDbDataReader["linea"].ToString(), oleDbDataReader["valor"].ToString(), oleDbDataReader["obs"].ToString(), flag, "-");
				}
			}
		}
		LBC.Text = "Controles (" + DGVControles.RowCount + ")";
	}

	public void LeerControlesG()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesdefL WHERE lote= '" + TBLoteG.Text + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				CBNivelG.Text = oleDbDataReader["nivel"].ToString();
				CBSeccionG.Text = Class4.NombreDe("E2", oleDbDataReader["seccion"].ToString());
			}
		}
		DGVControlesG.Rows.Clear();
		int num = checked(DTPFResG.Value.Year * 10000 + DTPFResG.Value.Month * 100 + DTPFResG.Value.Day);
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM controlesdetL WHERE lote= '" + TBLoteG.Text + "' AND fecha= " + Conversions.ToString(num) + " ORDER BY examen, linea", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				while (oleDbDataReader2.Read())
				{
					bool flag = true;
					if ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["habilitado"])) && Conversions.ToInteger(oleDbDataReader2["habilitado"]) == 0) ? true : false)
					{
						flag = false;
					}
					DGVControlesG.Rows.Add(Class4.NombreDe("P", oleDbDataReader2["examen"].ToString(), "compacto"), "+", oleDbDataReader2["examen"].ToString(), oleDbDataReader2["linea"].ToString(), oleDbDataReader2["valor"].ToString(), oleDbDataReader2["obs"].ToString(), flag, "-");
				}
			}
		}
		if (DGVControlesG.Rows.Count > 1)
		{
			return;
		}
		OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM controlesdefL WHERE lote= '" + TBLoteG.Text + "' ORDER BY tecnica", oleDbConnection3);
		using (oleDbConnection3)
		{
			oleDbConnection3.Open();
			OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
			if (oleDbDataReader3.HasRows)
			{
				while (oleDbDataReader3.Read())
				{
					DGVControlesG.Rows.Add(Class4.NombreDe("P", oleDbDataReader3["examen"].ToString(), "compacto"), "+", oleDbDataReader3["examen"].ToString(), 1, "", "", false, "-");
				}
			}
		}
	}

	public void LimpiarTextos()
	{
		TBNum.Text = "";
		if (!CHLote.Checked)
		{
			CBLote.Text = "";
			TBLote.Text = "";
		}
		if (!CHExamen.Checked)
		{
			CBExamen.Text = "";
			TBExa.Text = "";
		}
		TBFechaE.Text = "";
		TBVal.Text = "";
		TBMed.Text = "";
		TBCom.Text = "";
		CHHab.Checked = false;
	}

	public void LimpiarTextosG()
	{
		TBLoteG.Text = "";
		CBSeccionG.Text = "";
		TBNivelG.Text = "";
	}

	public void LeerContenido(int fecha, string lote, string examen, int linea)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesdetL WHERE fecha= " + Conversions.ToString(fecha) + " AND examen= '" + examen + "' AND linea= " + Conversions.ToString(linea) + " AND lote= '" + lote + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				DTPFechaC.Value = Conversions.ToDate(Class4.FechaLegible(oleDbDataReader["fecha"].ToString()));
				TBNivel.Text = NivelDe(lote, examen);
				TBNum.Text = oleDbDataReader["linea"].ToString();
				CBLote.Text = oleDbDataReader["lote"].ToString();
				TBLote.Text = CBLote.Text;
				CBExamen.Text = Class4.NombreDe("P", oleDbDataReader["examen"].ToString(), "compacto");
				TBExa.Text = CBExamen.Text;
				TBVal.Text = oleDbDataReader["valor"].ToString();
				TBCom.Text = oleDbDataReader["obs"].ToString();
				CHHab.Checked = true;
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["habilitado"])) && Conversions.ToInteger(oleDbDataReader["habilitado"]) == 0)
				{
					CHHab.Checked = false;
				}
			}
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM controlesdefL WHERE examen= '" + examen + "' AND lote= '" + lote + "'", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				oleDbDataReader2.Read();
				TBFechaE.Text = oleDbDataReader2["fvencimiento"].ToString();
				TBMed.Text = oleDbDataReader2["media"].ToString();
			}
		}
	}

	private void DesHabilitarBotones()
	{
		BAplicar.Enabled = false;
		BCrear.Visible = false;
		BModificar.Visible = false;
		BLimpiar.Visible = false;
		BAceptar.Visible = true;
		BCancelar.Visible = true;
	}

	private void DesHabilitarBotonesG()
	{
		BCrearG.Visible = false;
		BIngresarG.Visible = false;
		BEliminarG.Visible = false;
		BAceptarG.Visible = true;
		BCancelarG.Visible = true;
		BCopiarG.Enabled = false;
		BPegarG.Enabled = true;
	}

	private void HabilitarBotones()
	{
		BAplicar.Enabled = true;
		BCrear.Visible = true;
		BModificar.Visible = true;
		BLimpiar.Visible = true;
		BAceptar.Visible = false;
		BCancelar.Visible = false;
	}

	private void HabilitarBotonesG()
	{
		BCrearG.Visible = true;
		BIngresarG.Visible = true;
		if (admin)
		{
			BEliminarG.Visible = true;
		}
		BAceptarG.Visible = false;
		BCancelarG.Visible = false;
		BCopiarG.Enabled = true;
		BPegarG.Enabled = false;
	}

	private void DesHabilitarTextos()
	{
		CBLote.Visible = false;
		TBLote.Visible = true;
		CBExamen.Visible = false;
		TBExa.Visible = true;
		CBLote.Enabled = false;
		CBExamen.Enabled = false;
		DTPFechaC.Enabled = false;
		TBVal.ReadOnly = true;
		TBNum.ReadOnly = true;
		TBCom.ReadOnly = true;
		CHHab.Enabled = false;
	}

	private void HabilitarTextos()
	{
		CBLote.Visible = true;
		TBLote.Visible = false;
		CBExamen.Visible = true;
		TBExa.Visible = false;
		if (nuevo)
		{
			CBLote.Enabled = true;
			CBExamen.Enabled = true;
		}
		else
		{
			CBLote.Enabled = false;
			CBExamen.Enabled = false;
		}
		DTPFechaC.Enabled = true;
		TBVal.ReadOnly = false;
		TBNum.ReadOnly = false;
		TBCom.ReadOnly = false;
		CHHab.Enabled = true;
	}

	private void CBLote_SelectedValueChanged(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesdefL WHERE lote= '" + CBLote.Text + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				TBFechaE.Text = oleDbDataReader["fvencimiento"].ToString();
			}
		}
	}

	private void CBExamen_SelectedValueChanged(object sender, EventArgs e)
	{
		string text = Class4.CodigoDe("P", CBExamen.Text, "compacto");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesdefL WHERE lote= '" + CBLote.Text + "' AND examen= '" + text + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				TBMed.Text = oleDbDataReader["media"].ToString();
			}
		}
	}

	private void TBVal_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			TBCom.Focus();
		}
		if (Strings.InStr(1, "0123456789-.\b", Conversions.ToString(e.KeyChar)) == 0)
		{
			e.KeyChar = '\0';
		}
	}

	private void TBCom_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			CBLote.Focus();
		}
	}

	private void DGVControles_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			LeerContenido(Class4.FAbsoluta(Conversions.ToString(DGVControles.Rows[DGVControles.CurrentRow.Index].Cells[0].Value)), Conversions.ToString(DGVControles.Rows[DGVControles.CurrentRow.Index].Cells[1].Value), Class4.CodigoDe("P", Conversions.ToString(DGVControles.Rows[DGVControles.CurrentRow.Index].Cells[2].Value), "compacto"), Conversions.ToInteger(DGVControles.Rows[DGVControles.CurrentRow.Index].Cells[4].Value));
		}
	}

	private void DGVControles_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 8 && MessageBox.Show("esta acción eliminará esta Medición de Control?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("DELETE FROM controlesdetL WHERE fecha= " + Conversions.ToString(Class4.FAbsoluta(Conversions.ToString(DGVControles.Rows[e.RowIndex].Cells[0].Value))), " AND examen= '"), Class4.CodigoDe("P", Conversions.ToString(DGVControles.Rows[e.RowIndex].Cells[2].Value), "compacto")), "' AND linea= "), DGVControles.Rows[e.RowIndex].Cells[4].Value), " AND lote= '"), DGVControles.Rows[e.RowIndex].Cells[1].Value), "'")), oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			proceso = true;
			LimpiarTextos();
			LeerControles();
			proceso = false;
		}
	}

	private void DGVControlesG_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (proceso && !Conversions.ToBoolean(Operators.AndObject(!nuevo & (e.ColumnIndex == 1), Operators.CompareObjectNotEqual(DGVControlesG.Rows[e.RowIndex].Cells[0].Value, "", TextCompare: false))))
		{
			if (e.ColumnIndex == 1)
			{
				LBExamenesG.Visible = true;
				fila = e.RowIndex;
				LBExamenesG.Focus();
			}
			if (e.ColumnIndex == 7)
			{
				DGVControlesG.Rows[e.RowIndex].Visible = false;
			}
		}
	}

	private void DTPFResG_ValueChanged(object sender, EventArgs e)
	{
		if (LBLotesG.SelectedIndex != -1)
		{
			TBLoteG.Text = LBLotesG.Text;
			LeerControlesG();
		}
	}

	private void LBLotesG_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0 && LBLotesG.SelectedIndex != -1)
		{
			TBLoteG.Text = LBLotesG.Text;
			LeerControlesG();
		}
	}

	private void LBLotesG_Click(object sender, EventArgs e)
	{
		if (LBLotesG.SelectedIndex != -1)
		{
			TBLoteG.Text = LBLotesG.Text;
			LeerControlesG();
		}
	}

	private void CBLoteS_SelectedValueChanged(object sender, EventArgs e)
	{
		RBLot.Checked = true;
	}

	private void CBExamenesS_SelectedValueChanged(object sender, EventArgs e)
	{
		RBExa.Checked = true;
	}

	private void LBExamenesG_Click(object sender, EventArgs e)
	{
		if (LBExamenesG.SelectedIndex != -1)
		{
			string value = Class4.CodigoDe("P", LBExamenesG.Text, "compacto");
			DGVControlesG.Rows[fila].Cells[0].Value = LBExamenesG.Text;
			DGVControlesG.Rows[fila].Cells[2].Value = value;
			LBExamenesG.Visible = false;
		}
	}

	private void LBExamenesG_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0 && LBExamenesG.SelectedIndex != -1)
		{
			string value = Class4.CodigoDe("P", LBExamenesG.Text, "compacto");
			DGVControlesG.Rows[fila].Cells[0].Value = LBExamenesG.Text;
			DGVControlesG.Rows[fila].Cells[2].Value = value;
			LBExamenesG.Visible = false;
		}
	}

	private void LBExamenesG_LostFocus(object sender, EventArgs e)
	{
		LBExamenesG.Visible = false;
	}

	private void BCrear_Click(object sender, EventArgs e)
	{
		proceso = true;
		DesHabilitarBotones();
		nuevo = true;
		LimpiarTextos();
		CHHab.Checked = true;
		HabilitarTextos();
		GBSeleccion.Enabled = false;
		DGVControles.Enabled = false;
		CBLote.Focus();
	}

	private void BCrearG_Click(object sender, EventArgs e)
	{
		proceso = true;
		LimpiarTextosG();
		DesHabilitarBotonesG();
		LeerExamenes(CBSeccionG.Text);
		nuevo = true;
		LBLotesG.Enabled = false;
		DTPFResG.Enabled = true;
		GBContenidoG.Enabled = true;
		TBLoteG.Enabled = true;
		DGVControlesG.ReadOnly = false;
		DGVControlesG.Rows.Clear();
		TBLoteG.Focus();
	}

	private void BIngresarG_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBLoteG.Text, "", TextCompare: false) != 0)
		{
			proceso = true;
			DesHabilitarBotonesG();
			DGVControlesG.ReadOnly = false;
			nuevo = false;
			LBLotesG.Enabled = false;
			DTPFResG.Enabled = false;
			GBContenidoG.Enabled = false;
			DGVControlesG.Focus();
		}
	}

	private void BModificar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBLote.Text, "", TextCompare: false) != 0)
		{
			DesHabilitarBotones();
			LeerExamenes(CBSeccionG.Text);
			nuevo = false;
			CBExamen.Text = TBExa.Text;
			HabilitarTextos();
			GBSeleccion.Enabled = false;
			DGVControles.Enabled = false;
			proceso = true;
		}
	}

	private void BBuscarF_Click(object sender, EventArgs e)
	{
		string cmdText = "SELECT * FROM controlesdetL WHERE lote= '" + CBLoteS.Text + "' ORDER BY fecha DESC";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				string text = Class4.FechaLegible(oleDbDataReader["fecha"].ToString());
				if (Information.IsDate(text))
				{
					DTPFechaT.Value = Conversions.ToDate(text);
				}
			}
		}
		cmdText = "SELECT * FROM controlesdetL WHERE lote= '" + CBLoteS.Text + "' ORDER BY fecha";
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				oleDbDataReader2.Read();
				string text2 = Class4.FechaLegible(oleDbDataReader2["fecha"].ToString());
				if (Information.IsDate(text2))
				{
					DTPFechaI.Value = Conversions.ToDate(text2);
				}
			}
		}
		RBLot.Checked = true;
	}

	private void BAplicar_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerControles();
		proceso = false;
		LimpiarTextos();
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBExamen.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("debe ser ingresado el Examen", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			CBExamen.Focus();
			return;
		}
		if (Operators.CompareString(TBVal.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("debe ser ingresado el Valor de la medición del Control", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBVal.Focus();
			return;
		}
		int num = checked(DTPFechaC.Value.Year * 10000 + DTPFechaC.Value.Month * 100 + DTPFechaC.Value.Day);
		string text = Class4.CodigoDe("P", CBExamen.Text, "compacto");
		if (Operators.CompareString(TBNum.Text, "", TextCompare: false) == 0)
		{
			TBNum.Text = Conversions.ToString(SgteLinea(num, text, CBLote.Text));
		}
		int num2 = 1;
		if (!CHHab.Checked)
		{
			num2 = 0;
		}
		if (!ExisteControl(num, text, Conversions.ToInteger(TBNum.Text), CBLote.Text))
		{
			sel = "INSERT INTO controlesdetL (fecha, lote, examen, nivel, linea, valor, obs, habilitado) VALUES (";
			sel = sel + Conversions.ToString(num) + ", '" + CBLote.Text + "', '" + text + "', '" + TBNivel.Text + "', " + Conversions.ToString(Conversions.ToInteger(TBNum.Text)) + ", '" + TBVal.Text + "', '" + TBCom.Text + "', " + Conversions.ToString(num2) + ")";
		}
		else
		{
			sel = "UPDATE controlesdetL SET valor= '" + TBVal.Text + "', obs= '" + TBCom.Text + "', habilitado= " + Conversions.ToString(num2);
			sel = sel + " WHERE fecha= " + Conversions.ToString(num) + " AND examen= '" + text + "' AND lote= '" + CBLote.Text + "' AND linea= " + Conversions.ToString(Conversions.ToInteger(TBNum.Text));
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		CBLoteS.Text = CBLote.Text;
		LeerControles();
		if (DGVControles.Rows.Count > 0)
		{
			LeerContenido(Class4.FAbsoluta(Conversions.ToString(DGVControles.Rows[DGVControles.CurrentRow.Index].Cells[0].Value)), Conversions.ToString(DGVControles.Rows[DGVControles.CurrentRow.Index].Cells[1].Value), Class4.CodigoDe("P", Conversions.ToString(DGVControles.Rows[DGVControles.CurrentRow.Index].Cells[2].Value), "compacto"), Conversions.ToInteger(DGVControles.Rows[DGVControles.CurrentRow.Index].Cells[4].Value));
		}
		GBSeleccion.Enabled = true;
		DGVControles.Enabled = true;
		HabilitarBotones();
		DesHabilitarTextos();
		proceso = false;
	}

	private void BAceptarG_Click(object sender, EventArgs e)
	{
		checked
		{
			int num = DTPFResG.Value.Year * 10000 + DTPFResG.Value.Month * 100 + DTPFResG.Value.Day;
			int num2 = DTPFResG.Value.Hour * 100 + DTPFResG.Value.Minute;
			if ((nuevo && ExisteControl(num, TBLoteG.Text)) ? true : false)
			{
				MessageBox.Show(TBLoteG.Text + " ya está definido!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBLoteG.Focus();
				return;
			}
			int num3 = 0;
			string text = Class4.CodigoDe("E2", CBSeccionG.Text);
			if (Operators.CompareString(CBNivelG.Text, "", TextCompare: false) == 0)
			{
				CBNivelG.Text = "Normal";
			}
			string text2 = CBNivelG.Text;
			int num4 = DGVControlesG.RowCount - 2;
			int num5 = 0;
			string[] array = default;
			while (true)
			{
				int num6 = num5;
				int num7 = num4;
				if (num6 > num7)
				{
					break;
				}
				if (nuevo)
				{
					if (DGVControlesG.Rows[num5].Visible)
					{
						int num8 = 1;
						if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DGVControlesG.Rows[num5].Cells[3].Value)))
						{
							num8 = Conversions.ToInteger(DGVControlesG.Rows[num5].Cells[3].Value);
						}
						int num9 = 1;
						if (Operators.ConditionalCompareObjectEqual(DGVControlesG.Rows[num5].Cells[6].Value, false, TextCompare: false))
						{
							num9 = 0;
						}
						array = (string[])Utils.CopyArray(array, new string[num3 + 1]);
						array[num3] = "INSERT INTO controlesdetL (fecha, hora, lote, examen, nivel, linea, valor, obs, habilitado) VALUES (";
						string[] array2 = array;
						int num10 = num3;
						array2[num10] = Conversions.ToString(Operators.AddObject(array[num10], Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(Conversions.ToString(num) + ", ", Conversions.ToString(num2)), ", '"), TBLoteG.Text), "', '"), DGVControlesG.Rows[num5].Cells[2].Value), "', '"), CBNivelG.Text), "', "), num8), ", '"), DGVControlesG.Rows[num5].Cells[4].Value), "', '"), DGVControlesG.Rows[num5].Cells[5].Value), "', "), num9), ")")));
						num3++;
						if (!ExisteLote(Conversions.ToString(DGVControlesG.Rows[num5].Cells[2].Value), TBLoteG.Text))
						{
							array = (string[])Utils.CopyArray(array, new string[num3 + 1]);
							array[num3] = "INSERT INTO controlesdefL (seccion, examen, lote, nivel, fecha, inferior, superior, media, desviacion, fvencimiento, habilitado, tecnica, predeterminado) VALUES ('";
							string[] array3 = array;
							num10 = num3;
							array3[num10] = Conversions.ToString(Operators.AddObject(array[num10], Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "', '", DGVControlesG.Rows[num5].Cells[2].Value), "', '"), TBLoteG.Text), "', '"), CBNivelG.Text), "', "), Class4.FAbsoluta(Conversions.ToString(DateAndTime.Now.Date))), ", '', '', '', '', '', 1, '"), Strings.Mid(Conversions.ToString(DGVControlesG.Rows[num5].Cells[0].Value), 1, 1)), "', 0)")));
							num3++;
						}
					}
				}
				else if (DGVControlesG.Rows[num5].Visible)
				{
					int num11 = 1;
					if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DGVControlesG.Rows[num5].Cells[3].Value)))
					{
						num11 = Conversions.ToInteger(DGVControlesG.Rows[num5].Cells[3].Value);
					}
					int num12 = 1;
					if (Operators.ConditionalCompareObjectEqual(DGVControlesG.Rows[num5].Cells[6].Value, false, TextCompare: false))
					{
						num12 = 0;
					}
					array = (string[])Utils.CopyArray(array, new string[num3 + 1]);
					if (!ExisteControl(num, Conversions.ToString(DGVControlesG.Rows[num5].Cells[2].Value), num11, TBLoteG.Text))
					{
						array[num3] = "INSERT INTO controlesdetL (fecha, hora, lote, examen, nivel, linea, valor, obs, habilitado) VALUES (";
						string[] array4 = array;
						int num10 = num3;
						array4[num10] = Conversions.ToString(Operators.AddObject(array[num10], Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(Conversions.ToString(num) + ", ", Conversions.ToString(num2)), ", '"), TBLoteG.Text), "', '"), DGVControlesG.Rows[num5].Cells[2].Value), "', '"), CBNivelG.Text), "', "), num11), ", '"), DGVControlesG.Rows[num5].Cells[4].Value), "', '"), DGVControlesG.Rows[num5].Cells[5].Value), "', "), num12), ")")));
					}
					else
					{
						array[num3] = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE controlesdetL SET valor= '", DGVControlesG.Rows[num5].Cells[4].Value), "', obs= '"), DGVControlesG.Rows[num5].Cells[5].Value), "', habilitado= "), num12));
						string[] array5 = array;
						int num10 = num3;
						array5[num10] = Conversions.ToString(Operators.AddObject(array[num10], Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" WHERE fecha= " + Conversions.ToString(num), " AND lote= '"), TBLoteG.Text), "' AND examen= '"), DGVControlesG.Rows[num5].Cells[2].Value), "' AND linea= "), num11)));
					}
					num3++;
					if (!ExisteLote(Conversions.ToString(DGVControlesG.Rows[num5].Cells[2].Value), TBLoteG.Text))
					{
						array = (string[])Utils.CopyArray(array, new string[num3 + 1]);
						array[num3] = "INSERT INTO controlesdefL (seccion, examen, lote, nivel, fecha, inferior, superior, media, desviacion, fvencimiento, habilitado, tecnica, predeterminado) VALUES ('";
						string[] array6 = array;
						int num10 = num3;
						array6[num10] = Conversions.ToString(Operators.AddObject(array[num10], Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "', '", DGVControlesG.Rows[num5].Cells[2].Value), "', '"), TBLoteG.Text), "', '"), CBNivelG.Text), "', "), Class4.FAbsoluta(Conversions.ToString(DateAndTime.Now.Date))), ", '', '', '', '', '', 1, '"), Strings.Mid(Conversions.ToString(DGVControlesG.Rows[num5].Cells[0].Value), 1, 1)), "', 0)")));
						num3++;
					}
				}
				else
				{
					int num13 = 1;
					if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DGVControlesG.Rows[num5].Cells[3].Value)))
					{
						num13 = Conversions.ToInteger(DGVControlesG.Rows[num5].Cells[3].Value);
					}
					array = (string[])Utils.CopyArray(array, new string[num3 + 1]);
					array[num3] = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("DELETE FROM controlesdetL WHERE fecha= " + Conversions.ToString(num), " AND lote= '"), TBLoteG.Text), "' AND examen= '"), DGVControlesG.Rows[num5].Cells[2].Value), "' AND linea= "), num13));
					num3++;
				}
				num5++;
			}
			if (num3 > 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				oleDbConnection.Open();
				int num14 = num3 - 1;
				int num15 = 0;
				while (true)
				{
					int num16 = num15;
					int num7 = num14;
					if (num16 > num7)
					{
						break;
					}
					OleDbCommand oleDbCommand = new OleDbCommand(array[num15], oleDbConnection);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					num15++;
				}
				oleDbConnection.Close();
			}
			if (nuevo)
			{
				LeerLotes();
			}
			LeerControlesG();
			HabilitarBotonesG();
			LBLotesG.Enabled = true;
			DTPFResG.Enabled = true;
			DGVControlesG.ReadOnly = true;
			GBContenidoG.Enabled = false;
			proceso = false;
		}
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		LeerControles();
		if (DGVControles.RowCount > 0)
		{
			LeerContenido(Class4.FAbsoluta(Conversions.ToString(DGVControles.Rows[DGVControles.CurrentRow.Index].Cells[0].Value)), Conversions.ToString(DGVControles.Rows[DGVControles.CurrentRow.Index].Cells[1].Value), Class4.CodigoDe("P", Conversions.ToString(DGVControles.Rows[DGVControles.CurrentRow.Index].Cells[2].Value), "compacto"), Conversions.ToInteger(DGVControles.Rows[DGVControles.CurrentRow.Index].Cells[4].Value));
		}
		GBSeleccion.Enabled = true;
		DGVControles.Enabled = true;
		HabilitarBotones();
		DesHabilitarTextos();
		proceso = false;
	}

	private void BCancelarG_Click(object sender, EventArgs e)
	{
		LeerControlesG();
		HabilitarBotonesG();
		LBLotesG.Enabled = true;
		DTPFResG.Enabled = true;
		DGVControlesG.ReadOnly = true;
		GBContenidoG.Enabled = false;
	}

	private void BEliminarG_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBLoteG.Text, "", TextCompare: false) != 0 && MessageBox.Show("Eliminar resultados del " + Conversions.ToString(DTPFResG.Value) + " de lote " + TBLoteG.Text + "?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			int num = checked(DTPFResG.Value.Year * 10000 + DTPFResG.Value.Month * 100 + DTPFResG.Value.Day);
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM controlesdetL WHERE lote= '" + TBLoteG.Text + "' AND fecha= " + Conversions.ToString(num), oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
	}

	private void BLimpiar_Click(object sender, EventArgs e)
	{
		LimpiarTextos();
	}

	private void BCopiarG_Click(object sender, EventArgs e)
	{
		if ((DGVControlesG.Rows.Count < 2) | (Operators.CompareString(TBLoteG.Text, "", TextCompare: false) == 0))
		{
			return;
		}
		int num = 0;
		checked
		{
			mem = (string[])Utils.CopyArray(mem, new string[num + 1]);
			mem[num] = TBLoteG.Text;
			num++;
			int num2 = DGVControlesG.Rows.Count - 2;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVControlesG.Rows[num3].Cells[3].Value, "1", TextCompare: false))
				{
					mem = (string[])Utils.CopyArray(mem, new string[num + 1]);
					mem[num] = Conversions.ToString(DGVControlesG.Rows[num3].Cells[2].Value);
					num++;
				}
				num3++;
			}
			MessageBox.Show("controles memorizados!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void BPegarG_Click(object sender, EventArgs e)
	{
		if (mem == null)
		{
			return;
		}
		TBLoteG.Text = mem[0];
		int num = Information.UBound(mem);
		int num2 = 1;
		while (true)
		{
			int num3 = num2;
			int num4 = num;
			if (num3 <= num4)
			{
				DGVControlesG.Rows.Add(Class4.NombreDe("P", mem[num2], "compacto"), "+", mem[num2], 1, "", "", true, "-");
				num2 = checked(num2 + 1);
				continue;
			}
			break;
		}
	}

	private void BGenerar_Click(object sender, EventArgs e)
	{
		if (DGVControles.Rows.Count == 0 || MessageBox.Show("generar planilla con regisros seleccionados?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
		{
			return;
		}
		BGenerar.Enabled = false;
		PB.Value = 0;
		PB.Visible = true;
		string text = "(" + Strings.Format(DateAndTime.Now.Day, "00") + Strings.Format(DateAndTime.Now.Month, "00") + DateAndTime.Now.Year + Strings.Format(DateAndTime.Now.Hour, "00") + Strings.Format(DateAndTime.Now.Minute, "00") + Strings.Format(DateAndTime.Now.Second, "00") + ")";
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Add(Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
		string text2 = "";
		string text3 = "";
		string text4 = "";
		int num = 0;
		worksheet.Cells[1, 1] = "Resultados de Controles";
		worksheet.Cells[5, 3] = "Lote";
		((_Worksheet)worksheet).get_Range((object)"c5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, 4] = "Examen";
		((_Worksheet)worksheet).get_Range((object)"d5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, 5] = "Nivel";
		((_Worksheet)worksheet).get_Range((object)"e5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, 6] = "Fecha";
		((_Worksheet)worksheet).get_Range((object)"f5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, 7] = "#";
		((_Worksheet)worksheet).get_Range((object)"g5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, 8] = "Valor";
		((_Worksheet)worksheet).get_Range((object)"h5", (object)Missing.Value).Font.Italic = true;
		worksheet.Cells[5, 9] = "Comentario";
		((_Worksheet)worksheet).get_Range((object)"i5", (object)Missing.Value).Font.Italic = true;
		checked
		{
			int num2 = DGVControles.Rows.Count - 1;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				PB.Value = (int)Math.Round((double)num3 / (double)DGVControles.Rows.Count * 100.0);
				if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.AndObject(Operators.CompareObjectNotEqual(DGVControles.Rows[num3].Cells[1].Value, text2, TextCompare: false), Operators.CompareString(text2, "", TextCompare: false) != 0), Operators.AndObject(Operators.CompareObjectNotEqual(DGVControles.Rows[num3].Cells[2].Value, text3, TextCompare: false), Operators.CompareString(text3, "", TextCompare: false) != 0)), Operators.AndObject(Operators.CompareObjectNotEqual(DGVControles.Rows[num3].Cells[3].Value, text4, TextCompare: false), Operators.CompareString(text4, "", TextCompare: false) != 0))))
				{
					num++;
				}
				worksheet.Cells[6 + num, 3] = RuntimeHelpers.GetObjectValue(DGVControles.Rows[num3].Cells[1].Value);
				worksheet.Cells[6 + num, 4] = RuntimeHelpers.GetObjectValue(DGVControles.Rows[num3].Cells[2].Value);
				worksheet.Cells[6 + num, 5] = RuntimeHelpers.GetObjectValue(DGVControles.Rows[num3].Cells[3].Value);
				worksheet.Cells[6 + num, 6] = RuntimeHelpers.GetObjectValue(DGVControles.Rows[num3].Cells[0].Value);
				worksheet.Cells[6 + num, 7] = RuntimeHelpers.GetObjectValue(DGVControles.Rows[num3].Cells[4].Value);
				worksheet.Cells[6 + num, 8] = ComaDe(Conversions.ToString(DGVControles.Rows[num3].Cells[5].Value));
				worksheet.Cells[6 + num, 9] = RuntimeHelpers.GetObjectValue(DGVControles.Rows[num3].Cells[6].Value);
				num++;
				text2 = Conversions.ToString(DGVControles.Rows[num3].Cells[1].Value);
				text3 = Conversions.ToString(DGVControles.Rows[num3].Cells[2].Value);
				text4 = Conversions.ToString(DGVControles.Rows[num3].Cells[3].Value);
				num3++;
			}
			worksheet.Application.Visible = true;
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				worksheet.SaveAs("c:\\nobel1.0\\informes\\controles" + text + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			}
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				worksheet.SaveAs("c:\\neolab2.0\\informes\\controles" + text + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			}
			PB.Visible = false;
			BGenerar.Enabled = true;
		}
	}

	private bool ExisteControl(int fecha, string lote)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesdetL WHERE fecha= " + Conversions.ToString(fecha) + " AND lote= '" + lote + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	private bool ExisteControl(int fecha, string examen, int linea, string lote)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesdetL WHERE fecha= " + Conversions.ToString(fecha) + " AND examen= '" + examen + "' AND linea= " + Conversions.ToString(linea) + " AND lote= '" + lote + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	private bool ExisteLote(string examen, string lote)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesdefL WHERE examen= '" + examen + "' AND lote= '" + lote + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public string NivelDe(string lote, string examen)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nivel FROM controlesdefL WHERE lote= '" + lote + "' AND examen= '" + examen + "'", oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = oleDbDataReader["nivel"].ToString();
				return result;
			}
		}
		return result;
	}

	private int SgteLinea(int fecha, string examen, string lote)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesdetL WHERE fecha= " + Conversions.ToString(fecha) + " AND examen= '" + examen + "' AND lote= '" + lote + "' ORDER BY linea DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return checked(Conversions.ToInteger(oleDbDataReader["linea"]) + 1);
			}
			return 1;
		}
	}

	private string ComaDe(string valor)
	{
		int length = valor.Length;
		int num = 1;
		while (true)
		{
			int num2 = num;
			int num3 = length;
			if (num2 > num3)
			{
				break;
			}
			if (Operators.CompareString(Strings.Mid(valor, num, 1), ".", TextCompare: false) == 0)
			{
				StringType.MidStmtStr(ref valor, num, 1, ",");
			}
			num = checked(num + 1);
		}
		return valor;
	}
}
