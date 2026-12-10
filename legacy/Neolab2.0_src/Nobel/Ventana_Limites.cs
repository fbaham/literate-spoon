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
public class Ventana_Limites : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("BAplicar")]
	private Button _BAplicar;

	[AccessedThroughProperty("BModificar")]
	private Button _BModificar;

	[AccessedThroughProperty("BCrear")]
	private Button _BCrear;

	[AccessedThroughProperty("BLimpiar")]
	private Button _BLimpiar;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GBSeleccion")]
	private GroupBox _GBSeleccion;

	[AccessedThroughProperty("CBExamenesS")]
	private ComboBox _CBExamenesS;

	[AccessedThroughProperty("RBExa")]
	private RadioButton _RBExa;

	[AccessedThroughProperty("RBTod")]
	private RadioButton _RBTod;

	[AccessedThroughProperty("DGVLimites")]
	private DataGridView _DGVLimites;

	[AccessedThroughProperty("GBIngreso")]
	private GroupBox _GBIngreso;

	[AccessedThroughProperty("CHLote")]
	private CheckBox _CHLote;

	[AccessedThroughProperty("DTPFechaI")]
	private DateTimePicker _DTPFechaI;

	[AccessedThroughProperty("CBLote")]
	private ComboBox _CBLote;

	[AccessedThroughProperty("CBExamen")]
	private ComboBox _CBExamen;

	[AccessedThroughProperty("TBN")]
	private TextBox _TBN;

	[AccessedThroughProperty("LMuestras")]
	private Label _LMuestras;

	[AccessedThroughProperty("lblPvs")]
	private Label _lblPvs;

	[AccessedThroughProperty("lblProc")]
	private Label _lblProc;

	[AccessedThroughProperty("lblFec")]
	private Label _lblFec;

	[AccessedThroughProperty("TBDes")]
	private TextBox _TBDes;

	[AccessedThroughProperty("lblLis")]
	private Label _lblLis;

	[AccessedThroughProperty("TBInf")]
	private TextBox _TBInf;

	[AccessedThroughProperty("TBMed")]
	private TextBox _TBMed;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TBSup")]
	private TextBox _TBSup;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("lblMdc")]
	private Label _lblMdc;

	[AccessedThroughProperty("DTPFechaT")]
	private DateTimePicker _DTPFechaT;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("BCalcular")]
	private Button _BCalcular;

	[AccessedThroughProperty("CHExamen")]
	private CheckBox _CHExamen;

	[AccessedThroughProperty("CBN")]
	private ComboBox _CBN;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("BTermino")]
	private Button _BTermino;

	[AccessedThroughProperty("BInicio")]
	private Button _BInicio;

	[AccessedThroughProperty("CHPre")]
	private CheckBox _CHPre;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TBSigla")]
	private TextBox _TBSigla;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TBNivel")]
	private TextBox _TBNivel;

	[AccessedThroughProperty("BCalcularR")]
	private Button _BCalcularR;

	[AccessedThroughProperty("BCalcularM")]
	private Button _BCalcularM;

	[AccessedThroughProperty("GBDec")]
	private GroupBox _GBDec;

	[AccessedThroughProperty("RB3D")]
	private RadioButton _RB3D;

	[AccessedThroughProperty("RB2D")]
	private RadioButton _RB2D;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	[AccessedThroughProperty("GBDes")]
	private GroupBox _GBDes;

	[AccessedThroughProperty("RB1S")]
	private RadioButton _RB1S;

	[AccessedThroughProperty("RB3S")]
	private RadioButton _RB3S;

	[AccessedThroughProperty("RB2S")]
	private RadioButton _RB2S;

	[AccessedThroughProperty("DGVCal")]
	private DataGridView _DGVCal;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("BCancelarP")]
	private Button _BCancelarP;

	[AccessedThroughProperty("BAceptarP")]
	private Button _BAceptarP;

	[AccessedThroughProperty("BModificarP")]
	private Button _BModificarP;

	private string servidorlab;

	private string sel;

	private string msg;

	private bool proceso;

	private bool nuevo;

	private const int inicio = 10;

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

	internal virtual Button BLimpiar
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
				_CBExamenesS.SelectedIndexChanged -= CBExamenesS_SelectedIndexChanged;
			}
			_CBExamenesS = value;
			if (_CBExamenesS != null)
			{
				_CBExamenesS.SelectedIndexChanged += CBExamenesS_SelectedIndexChanged;
			}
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

	internal virtual DataGridView DGVLimites
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVLimites;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVLimites != null)
			{
				_DGVLimites.CurrentCellChanged -= DGVLimites_CurrentCellChanged;
				_DGVLimites.CellContentClick -= DataGridViewLimites_CellContentClick;
			}
			_DGVLimites = value;
			if (_DGVLimites != null)
			{
				_DGVLimites.CurrentCellChanged += DGVLimites_CurrentCellChanged;
				_DGVLimites.CellContentClick += DataGridViewLimites_CellContentClick;
			}
		}
	}

	internal virtual GroupBox GBIngreso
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

	internal virtual CheckBox CHLote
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
			_CBLote = value;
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
			_CBExamen = value;
		}
	}

	internal virtual TextBox TBN
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBN = value;
		}
	}

	internal virtual Label LMuestras
	{
		[DebuggerNonUserCode]
		get
		{
			return _LMuestras;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LMuestras = value;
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

	internal virtual Label lblFec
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

	internal virtual TextBox TBDes
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDes = value;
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

	internal virtual TextBox TBInf
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBInf;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBInf = value;
		}
	}

	internal virtual TextBox TBMed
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

	internal virtual TextBox TBSup
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSup = value;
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

	internal virtual Label lblMdc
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

	internal virtual Button BCalcular
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCalcular;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCalcular != null)
			{
				_BCalcular.Click -= BCalcular_Click;
			}
			_BCalcular = value;
			if (_BCalcular != null)
			{
				_BCalcular.Click += BCalcular_Click;
			}
		}
	}

	internal virtual CheckBox CHExamen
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

	internal virtual ComboBox CBN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBN = value;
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

	internal virtual Button BTermino
	{
		[DebuggerNonUserCode]
		get
		{
			return _BTermino;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BTermino != null)
			{
				_BTermino.Click -= BTermino_Click;
			}
			_BTermino = value;
			if (_BTermino != null)
			{
				_BTermino.Click += BTermino_Click;
			}
		}
	}

	internal virtual Button BInicio
	{
		[DebuggerNonUserCode]
		get
		{
			return _BInicio;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BInicio != null)
			{
				_BInicio.Click -= BInicio_Click;
			}
			_BInicio = value;
			if (_BInicio != null)
			{
				_BInicio.Click += BInicio_Click;
			}
		}
	}

	internal virtual CheckBox CHPre
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPre = value;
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

	internal virtual TextBox TBSigla
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSigla;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSigla = value;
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

	internal virtual TextBox TBNivel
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

	internal virtual Button BCalcularR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCalcularR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCalcularR != null)
			{
				_BCalcularR.Click -= BCalcularR_Click;
			}
			_BCalcularR = value;
			if (_BCalcularR != null)
			{
				_BCalcularR.Click += BCalcularR_Click;
			}
		}
	}

	internal virtual Button BCalcularM
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCalcularM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCalcularM != null)
			{
				_BCalcularM.Click -= BCalcularM_Click;
			}
			_BCalcularM = value;
			if (_BCalcularM != null)
			{
				_BCalcularM.Click += BCalcularM_Click;
			}
		}
	}

	internal virtual GroupBox GBDec
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBDec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBDec = value;
		}
	}

	internal virtual RadioButton RB3D
	{
		[DebuggerNonUserCode]
		get
		{
			return _RB3D;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RB3D = value;
		}
	}

	internal virtual RadioButton RB2D
	{
		[DebuggerNonUserCode]
		get
		{
			return _RB2D;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RB2D = value;
		}
	}

	internal virtual TextBox TBNombre
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombre = value;
		}
	}

	internal virtual GroupBox GBDes
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBDes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBDes = value;
		}
	}

	internal virtual RadioButton RB1S
	{
		[DebuggerNonUserCode]
		get
		{
			return _RB1S;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RB1S = value;
		}
	}

	internal virtual RadioButton RB3S
	{
		[DebuggerNonUserCode]
		get
		{
			return _RB3S;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RB3S = value;
		}
	}

	internal virtual RadioButton RB2S
	{
		[DebuggerNonUserCode]
		get
		{
			return _RB2S;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RB2S = value;
		}
	}

	internal virtual DataGridView DGVCal
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVCal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVCal = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual Button BCancelarP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarP != null)
			{
				_BCancelarP.Click -= BCancelarP_Click;
			}
			_BCancelarP = value;
			if (_BCancelarP != null)
			{
				_BCancelarP.Click += BCancelarP_Click;
			}
		}
	}

	internal virtual Button BAceptarP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarP != null)
			{
				_BAceptarP.Click -= BAceptarP_Click;
			}
			_BAceptarP = value;
			if (_BAceptarP != null)
			{
				_BAceptarP.Click += BAceptarP_Click;
			}
		}
	}

	internal virtual Button BModificarP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarP != null)
			{
				_BModificarP.Click -= BModificarP_Click;
			}
			_BModificarP = value;
			if (_BModificarP != null)
			{
				_BModificarP.Click += BModificarP_Click;
			}
		}
	}

	public Ventana_Limites()
	{
		Load += Ventana_Limites_Load;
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
		this.Label1 = new System.Windows.Forms.Label();
		this.GBSeleccion = new System.Windows.Forms.GroupBox();
		this._CBExamenesS = new System.Windows.Forms.ComboBox();
		this._CBExamenesS.SelectedIndexChanged += new System.EventHandler(this.CBExamenesS_SelectedIndexChanged);
		this.RBExa = new System.Windows.Forms.RadioButton();
		this.RBTod = new System.Windows.Forms.RadioButton();
		this._DGVLimites = new System.Windows.Forms.DataGridView();
		this._DGVLimites.CurrentCellChanged += new System.EventHandler(this.DGVLimites_CurrentCellChanged);
		this._DGVLimites.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridViewLimites_CellContentClick);
		this.GBIngreso = new System.Windows.Forms.GroupBox();
		this.DGVCal = new System.Windows.Forms.DataGridView();
		this.TBNombre = new System.Windows.Forms.TextBox();
		this._BCalcularR = new System.Windows.Forms.Button();
		this._BCalcularR.Click += new System.EventHandler(this.BCalcularR_Click);
		this._BCalcularM = new System.Windows.Forms.Button();
		this._BCalcularM.Click += new System.EventHandler(this.BCalcularM_Click);
		this.Label7 = new System.Windows.Forms.Label();
		this.TBNivel = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.TBSigla = new System.Windows.Forms.TextBox();
		this.CHPre = new System.Windows.Forms.CheckBox();
		this._BTermino = new System.Windows.Forms.Button();
		this._BTermino.Click += new System.EventHandler(this.BTermino_Click);
		this._BInicio = new System.Windows.Forms.Button();
		this._BInicio.Click += new System.EventHandler(this.BInicio_Click);
		this.CBN = new System.Windows.Forms.ComboBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.CHExamen = new System.Windows.Forms.CheckBox();
		this.DTPFechaT = new System.Windows.Forms.DateTimePicker();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBDes = new System.Windows.Forms.TextBox();
		this.lblLis = new System.Windows.Forms.Label();
		this.TBInf = new System.Windows.Forms.TextBox();
		this.TBMed = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.TBSup = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.lblMdc = new System.Windows.Forms.Label();
		this.CHLote = new System.Windows.Forms.CheckBox();
		this.DTPFechaI = new System.Windows.Forms.DateTimePicker();
		this.CBLote = new System.Windows.Forms.ComboBox();
		this.CBExamen = new System.Windows.Forms.ComboBox();
		this.TBN = new System.Windows.Forms.TextBox();
		this.LMuestras = new System.Windows.Forms.Label();
		this.lblPvs = new System.Windows.Forms.Label();
		this.lblProc = new System.Windows.Forms.Label();
		this.lblFec = new System.Windows.Forms.Label();
		this.GBDes = new System.Windows.Forms.GroupBox();
		this.RB1S = new System.Windows.Forms.RadioButton();
		this.RB3S = new System.Windows.Forms.RadioButton();
		this.RB2S = new System.Windows.Forms.RadioButton();
		this.GBDec = new System.Windows.Forms.GroupBox();
		this.RB3D = new System.Windows.Forms.RadioButton();
		this.RB2D = new System.Windows.Forms.RadioButton();
		this._BCalcular = new System.Windows.Forms.Button();
		this._BCalcular.Click += new System.EventHandler(this.BCalcular_Click);
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this._BCancelarP = new System.Windows.Forms.Button();
		this._BCancelarP.Click += new System.EventHandler(this.BCancelarP_Click);
		this._BAceptarP = new System.Windows.Forms.Button();
		this._BAceptarP.Click += new System.EventHandler(this.BAceptarP_Click);
		this._BModificarP = new System.Windows.Forms.Button();
		this._BModificarP.Click += new System.EventHandler(this.BModificarP_Click);
		this.GBSeleccion.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVLimites).BeginInit();
		this.GBIngreso.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVCal).BeginInit();
		this.GBDes.SuspendLayout();
		this.GBDec.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button bAplicar = this._BAplicar;
		System.Drawing.Point location = new System.Drawing.Point(181, 279);
		bAplicar.Location = location;
		this._BAplicar.Name = "BAplicar";
		System.Windows.Forms.Button bAplicar2 = this._BAplicar;
		System.Drawing.Size size = new System.Drawing.Size(67, 24);
		bAplicar2.Size = size;
		this._BAplicar.TabIndex = 99;
		this._BAplicar.Text = "Aplicar";
		this._BAplicar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bModificar = this._BModificar;
		location = new System.Drawing.Point(198, 523);
		bModificar.Location = location;
		this._BModificar.Name = "BModificar";
		System.Windows.Forms.Button bModificar2 = this._BModificar;
		size = new System.Drawing.Size(67, 24);
		bModificar2.Size = size;
		this._BModificar.TabIndex = 96;
		this._BModificar.Text = "Modificar";
		this._BModificar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCrear = this._BCrear;
		location = new System.Drawing.Point(125, 523);
		bCrear.Location = location;
		this._BCrear.Name = "BCrear";
		System.Windows.Forms.Button bCrear2 = this._BCrear;
		size = new System.Drawing.Size(67, 24);
		bCrear2.Size = size;
		this._BCrear.TabIndex = 95;
		this._BCrear.Text = "Crear";
		this._BCrear.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bLimpiar = this._BLimpiar;
		location = new System.Drawing.Point(408, 523);
		bLimpiar.Location = location;
		this._BLimpiar.Name = "BLimpiar";
		System.Windows.Forms.Button bLimpiar2 = this._BLimpiar;
		size = new System.Drawing.Size(67, 24);
		bLimpiar2.Size = size;
		this._BLimpiar.TabIndex = 98;
		this._BLimpiar.Text = "Limpiar";
		this._BLimpiar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(720, 523);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(67, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 94;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		this._BCancelar.Visible = false;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(643, 523);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(67, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 93;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._BAceptar.Visible = false;
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(20, 300);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(47, 13);
		label2.Size = size;
		this.Label1.TabIndex = 92;
		this.Label1.Text = "Límites";
		this.GBSeleccion.BackColor = System.Drawing.Color.Transparent;
		this.GBSeleccion.Controls.Add(this._CBExamenesS);
		this.GBSeleccion.Controls.Add(this.RBExa);
		this.GBSeleccion.Controls.Add(this.RBTod);
		System.Windows.Forms.GroupBox gBSeleccion = this.GBSeleccion;
		location = new System.Drawing.Point(23, 178);
		gBSeleccion.Location = location;
		this.GBSeleccion.Name = "GBSeleccion";
		System.Windows.Forms.GroupBox gBSeleccion2 = this.GBSeleccion;
		size = new System.Drawing.Size(242, 97);
		gBSeleccion2.Size = size;
		this.GBSeleccion.TabIndex = 91;
		this.GBSeleccion.TabStop = false;
		this.GBSeleccion.Text = "Selección";
		this._CBExamenesS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBExamenesS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBExamenesS = this._CBExamenesS;
		location = new System.Drawing.Point(36, 64);
		cBExamenesS.Location = location;
		this._CBExamenesS.Name = "CBExamenesS";
		System.Windows.Forms.ComboBox cBExamenesS2 = this._CBExamenesS;
		size = new System.Drawing.Size(189, 21);
		cBExamenesS2.Size = size;
		this._CBExamenesS.TabIndex = 172;
		this.RBExa.AutoSize = true;
		System.Windows.Forms.RadioButton rBExa = this.RBExa;
		location = new System.Drawing.Point(18, 43);
		rBExa.Location = location;
		this.RBExa.Name = "RBExa";
		System.Windows.Forms.RadioButton rBExa2 = this.RBExa;
		size = new System.Drawing.Size(71, 17);
		rBExa2.Size = size;
		this.RBExa.TabIndex = 2;
		this.RBExa.Text = "Examen";
		this.RBExa.UseVisualStyleBackColor = true;
		this.RBTod.AutoSize = true;
		this.RBTod.Checked = true;
		System.Windows.Forms.RadioButton rBTod = this.RBTod;
		location = new System.Drawing.Point(18, 20);
		rBTod.Location = location;
		this.RBTod.Name = "RBTod";
		System.Windows.Forms.RadioButton rBTod2 = this.RBTod;
		size = new System.Drawing.Size(58, 17);
		rBTod2.Size = size;
		this.RBTod.TabIndex = 0;
		this.RBTod.TabStop = true;
		this.RBTod.Text = "Todos";
		this.RBTod.UseVisualStyleBackColor = true;
		this._DGVLimites.AllowUserToAddRows = false;
		this._DGVLimites.AllowUserToDeleteRows = false;
		this._DGVLimites.BackgroundColor = System.Drawing.SystemColors.InactiveBorder;
		this._DGVLimites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVLimites = this._DGVLimites;
		location = new System.Drawing.Point(23, 316);
		dGVLimites.Location = location;
		this._DGVLimites.MultiSelect = false;
		this._DGVLimites.Name = "DGVLimites";
		this._DGVLimites.ReadOnly = true;
		this._DGVLimites.RowHeadersWidth = 24;
		this._DGVLimites.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVLimites.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVLimites2 = this._DGVLimites;
		size = new System.Drawing.Size(829, 199);
		dGVLimites2.Size = size;
		this._DGVLimites.TabIndex = 90;
		this.GBIngreso.BackColor = System.Drawing.Color.Transparent;
		this.GBIngreso.Controls.Add(this.DGVCal);
		this.GBIngreso.Controls.Add(this.TBNombre);
		this.GBIngreso.Controls.Add(this._BCalcularR);
		this.GBIngreso.Controls.Add(this._BCalcularM);
		this.GBIngreso.Controls.Add(this.Label7);
		this.GBIngreso.Controls.Add(this.TBNivel);
		this.GBIngreso.Controls.Add(this.Label2);
		this.GBIngreso.Controls.Add(this.TBSigla);
		this.GBIngreso.Controls.Add(this.CHPre);
		this.GBIngreso.Controls.Add(this._BTermino);
		this.GBIngreso.Controls.Add(this._BInicio);
		this.GBIngreso.Controls.Add(this.CBN);
		this.GBIngreso.Controls.Add(this.Label6);
		this.GBIngreso.Controls.Add(this.CHExamen);
		this.GBIngreso.Controls.Add(this.DTPFechaT);
		this.GBIngreso.Controls.Add(this.Label5);
		this.GBIngreso.Controls.Add(this.TBDes);
		this.GBIngreso.Controls.Add(this.lblLis);
		this.GBIngreso.Controls.Add(this.TBInf);
		this.GBIngreso.Controls.Add(this.TBMed);
		this.GBIngreso.Controls.Add(this.Label3);
		this.GBIngreso.Controls.Add(this.TBSup);
		this.GBIngreso.Controls.Add(this.Label4);
		this.GBIngreso.Controls.Add(this.lblMdc);
		this.GBIngreso.Controls.Add(this.CHLote);
		this.GBIngreso.Controls.Add(this.DTPFechaI);
		this.GBIngreso.Controls.Add(this.CBLote);
		this.GBIngreso.Controls.Add(this.CBExamen);
		this.GBIngreso.Controls.Add(this.TBN);
		this.GBIngreso.Controls.Add(this.LMuestras);
		this.GBIngreso.Controls.Add(this.lblPvs);
		this.GBIngreso.Controls.Add(this.lblProc);
		this.GBIngreso.Controls.Add(this.lblFec);
		this.GBIngreso.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox gBIngreso = this.GBIngreso;
		location = new System.Drawing.Point(285, 7);
		gBIngreso.Location = location;
		this.GBIngreso.Name = "GBIngreso";
		System.Windows.Forms.GroupBox gBIngreso2 = this.GBIngreso;
		size = new System.Drawing.Size(567, 296);
		gBIngreso2.Size = size;
		this.GBIngreso.TabIndex = 89;
		this.GBIngreso.TabStop = false;
		this.GBIngreso.Text = "Ingreso";
		this.DGVCal.AllowUserToAddRows = false;
		this.DGVCal.AllowUserToDeleteRows = false;
		this.DGVCal.BackgroundColor = System.Drawing.SystemColors.InactiveBorder;
		this.DGVCal.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVCal = this.DGVCal;
		location = new System.Drawing.Point(295, 101);
		dGVCal.Location = location;
		this.DGVCal.MultiSelect = false;
		this.DGVCal.Name = "DGVCal";
		this.DGVCal.ReadOnly = true;
		this.DGVCal.RowHeadersVisible = false;
		this.DGVCal.RowHeadersWidth = 24;
		this.DGVCal.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVCal.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVCal2 = this.DGVCal;
		size = new System.Drawing.Size(250, 176);
		dGVCal2.Size = size;
		this.DGVCal.TabIndex = 200;
		this.TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		location = new System.Drawing.Point(178, 73);
		tBNombre.Location = location;
		this.TBNombre.MaxLength = 50;
		this.TBNombre.Name = "TBNombre";
		this.TBNombre.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		size = new System.Drawing.Size(258, 23);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 199;
		this._BCalcularR.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bCalcularR = this._BCalcularR;
		location = new System.Drawing.Point(225, 241);
		bCalcularR.Location = location;
		this._BCalcularR.Name = "BCalcularR";
		System.Windows.Forms.Button bCalcularR2 = this._BCalcularR;
		size = new System.Drawing.Size(64, 24);
		bCalcularR2.Size = size;
		this._BCalcularR.TabIndex = 197;
		this._BCalcularR.Text = "Calcular";
		this._BCalcularR.UseVisualStyleBackColor = true;
		this._BCalcularM.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bCalcularM = this._BCalcularM;
		location = new System.Drawing.Point(225, 189);
		bCalcularM.Location = location;
		this._BCalcularM.Name = "BCalcularM";
		System.Windows.Forms.Button bCalcularM2 = this._BCalcularM;
		size = new System.Drawing.Size(64, 24);
		bCalcularM2.Size = size;
		this._BCalcularM.TabIndex = 196;
		this._BCalcularM.Text = "Calcular";
		this._BCalcularM.UseVisualStyleBackColor = true;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label7;
		location = new System.Drawing.Point(263, 24);
		label3.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label4 = this.Label7;
		size = new System.Drawing.Size(35, 13);
		label4.Size = size;
		this.Label7.TabIndex = 195;
		this.Label7.Text = "Nivel";
		this.TBNivel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNivel = this.TBNivel;
		location = new System.Drawing.Point(304, 19);
		tBNivel.Location = location;
		this.TBNivel.MaxLength = 10;
		this.TBNivel.Name = "TBNivel";
		this.TBNivel.ReadOnly = true;
		System.Windows.Forms.TextBox tBNivel2 = this.TBNivel;
		size = new System.Drawing.Size(132, 23);
		tBNivel2.Size = size;
		this.TBNivel.TabIndex = 194;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(334, 51);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(35, 13);
		label6.Size = size;
		this.Label2.TabIndex = 193;
		this.Label2.Text = "Sigla";
		this.TBSigla.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSigla = this.TBSigla;
		location = new System.Drawing.Point(371, 46);
		tBSigla.Location = location;
		this.TBSigla.MaxLength = 5;
		this.TBSigla.Name = "TBSigla";
		this.TBSigla.ReadOnly = true;
		System.Windows.Forms.TextBox tBSigla2 = this.TBSigla;
		size = new System.Drawing.Size(65, 23);
		tBSigla2.Size = size;
		this.TBSigla.TabIndex = 192;
		this.TBSigla.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CHPre.AutoSize = true;
		this.CHPre.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CHPre.Enabled = false;
		System.Windows.Forms.CheckBox cHPre = this.CHPre;
		location = new System.Drawing.Point(440, 77);
		cHPre.Location = location;
		this.CHPre.Name = "CHPre";
		System.Windows.Forms.CheckBox cHPre2 = this.CHPre;
		size = new System.Drawing.Size(117, 17);
		cHPre2.Size = size;
		this.CHPre.TabIndex = 191;
		this.CHPre.Text = "predeterminado";
		this.CHPre.UseVisualStyleBackColor = true;
		this._BTermino.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bTermino = this._BTermino;
		location = new System.Drawing.Point(225, 150);
		bTermino.Location = location;
		this._BTermino.Name = "BTermino";
		System.Windows.Forms.Button bTermino2 = this._BTermino;
		size = new System.Drawing.Size(64, 23);
		bTermino2.Size = size;
		this._BTermino.TabIndex = 190;
		this._BTermino.Text = "Buscar";
		this._BTermino.UseVisualStyleBackColor = true;
		this._BInicio.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bInicio = this._BInicio;
		location = new System.Drawing.Point(225, 100);
		bInicio.Location = location;
		this._BInicio.Name = "BInicio";
		System.Windows.Forms.Button bInicio2 = this._BInicio;
		size = new System.Drawing.Size(64, 23);
		bInicio2.Size = size;
		this._BInicio.TabIndex = 189;
		this._BInicio.Text = "Buscar";
		this._BInicio.UseVisualStyleBackColor = true;
		this.CBN.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBN.Enabled = false;
		this.CBN.FormattingEnabled = true;
		this.CBN.Items.AddRange(new object[11]
		{
			"", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10"
		});
		System.Windows.Forms.ComboBox cBN = this.CBN;
		location = new System.Drawing.Point(114, 73);
		cBN.Location = location;
		this.CBN.Name = "CBN";
		System.Windows.Forms.ComboBox cBN2 = this.CBN;
		size = new System.Drawing.Size(56, 21);
		cBN2.Size = size;
		this.CBN.TabIndex = 173;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label6;
		location = new System.Drawing.Point(17, 78);
		label7.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label8 = this.Label6;
		size = new System.Drawing.Size(59, 13);
		label8.Size = size;
		this.Label6.TabIndex = 188;
		this.Label6.Text = "Límite N°";
		this.CHExamen.AutoSize = true;
		System.Windows.Forms.CheckBox cHExamen = this.CHExamen;
		location = new System.Drawing.Point(94, 50);
		cHExamen.Location = location;
		this.CHExamen.Name = "CHExamen";
		System.Windows.Forms.CheckBox cHExamen2 = this.CHExamen;
		size = new System.Drawing.Size(15, 14);
		cHExamen2.Size = size;
		this.CHExamen.TabIndex = 187;
		this.CHExamen.UseVisualStyleBackColor = true;
		this.DTPFechaT.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaT = this.DTPFechaT;
		location = new System.Drawing.Point(114, 151);
		dTPFechaT.Location = location;
		this.DTPFechaT.Name = "DTPFechaT";
		System.Windows.Forms.DateTimePicker dTPFechaT2 = this.DTPFechaT;
		size = new System.Drawing.Size(105, 21);
		dTPFechaT2.Size = size;
		this.DTPFechaT.TabIndex = 185;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(16, 155);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(91, 13);
		label10.Size = size;
		this.Label5.TabIndex = 184;
		this.Label5.Text = "Fecha Término";
		this.TBDes.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDes = this.TBDes;
		location = new System.Drawing.Point(114, 202);
		tBDes.Location = location;
		this.TBDes.MaxLength = 10;
		this.TBDes.Name = "TBDes";
		System.Windows.Forms.TextBox tBDes2 = this.TBDes;
		size = new System.Drawing.Size(85, 23);
		tBDes2.Size = size;
		this.TBDes.TabIndex = 181;
		this.lblLis.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblLis;
		location = new System.Drawing.Point(17, 207);
		label11.Location = location;
		this.lblLis.Name = "lblLis";
		System.Windows.Forms.Label label12 = this.lblLis;
		size = new System.Drawing.Size(69, 13);
		label12.Size = size;
		this.lblLis.TabIndex = 180;
		this.lblLis.Text = "Desviación";
		this.TBInf.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBInf = this.TBInf;
		location = new System.Drawing.Point(114, 229);
		tBInf.Location = location;
		this.TBInf.MaxLength = 5;
		this.TBInf.Name = "TBInf";
		this.TBInf.ReadOnly = true;
		System.Windows.Forms.TextBox tBInf2 = this.TBInf;
		size = new System.Drawing.Size(85, 23);
		tBInf2.Size = size;
		this.TBInf.TabIndex = 179;
		this.TBMed.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBMed = this.TBMed;
		location = new System.Drawing.Point(114, 176);
		tBMed.Location = location;
		this.TBMed.MaxLength = 10;
		this.TBMed.Name = "TBMed";
		System.Windows.Forms.TextBox tBMed2 = this.TBMed;
		size = new System.Drawing.Size(85, 23);
		tBMed2.Size = size;
		this.TBMed.TabIndex = 178;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label3;
		location = new System.Drawing.Point(17, 180);
		label13.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label14 = this.Label3;
		size = new System.Drawing.Size(40, 13);
		label14.Size = size;
		this.Label3.TabIndex = 177;
		this.Label3.Text = "Media";
		this.TBSup.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSup = this.TBSup;
		location = new System.Drawing.Point(114, 256);
		tBSup.Location = location;
		this.TBSup.MaxLength = 200;
		this.TBSup.Name = "TBSup";
		this.TBSup.ReadOnly = true;
		System.Windows.Forms.TextBox tBSup2 = this.TBSup;
		size = new System.Drawing.Size(85, 23);
		tBSup2.Size = size;
		this.TBSup.TabIndex = 176;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label4;
		location = new System.Drawing.Point(17, 260);
		label15.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label16 = this.Label4;
		size = new System.Drawing.Size(70, 13);
		label16.Size = size;
		this.Label4.TabIndex = 175;
		this.Label4.Text = "L. Superior";
		this.lblMdc.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblMdc;
		location = new System.Drawing.Point(17, 233);
		label17.Location = location;
		this.lblMdc.Name = "lblMdc";
		System.Windows.Forms.Label label18 = this.lblMdc;
		size = new System.Drawing.Size(64, 13);
		label18.Size = size;
		this.lblMdc.TabIndex = 174;
		this.lblMdc.Text = "L. Inferior";
		this.CHLote.AutoSize = true;
		System.Windows.Forms.CheckBox cHLote = this.CHLote;
		location = new System.Drawing.Point(94, 22);
		cHLote.Location = location;
		this.CHLote.Name = "CHLote";
		System.Windows.Forms.CheckBox cHLote2 = this.CHLote;
		size = new System.Drawing.Size(15, 14);
		cHLote2.Size = size;
		this.CHLote.TabIndex = 173;
		this.CHLote.UseVisualStyleBackColor = true;
		this.DTPFechaI.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaI = this.DTPFechaI;
		location = new System.Drawing.Point(114, 101);
		dTPFechaI.Location = location;
		this.DTPFechaI.Name = "DTPFechaI";
		System.Windows.Forms.DateTimePicker dTPFechaI2 = this.DTPFechaI;
		size = new System.Drawing.Size(105, 21);
		dTPFechaI2.Size = size;
		this.DTPFechaI.TabIndex = 171;
		this.CBLote.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBLote.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBLote = this.CBLote;
		location = new System.Drawing.Point(114, 19);
		cBLote.Location = location;
		this.CBLote.Name = "CBLote";
		System.Windows.Forms.ComboBox cBLote2 = this.CBLote;
		size = new System.Drawing.Size(133, 21);
		cBLote2.Size = size;
		this.CBLote.TabIndex = 96;
		this.CBExamen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBExamen.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBExamen = this.CBExamen;
		location = new System.Drawing.Point(114, 46);
		cBExamen.Location = location;
		this.CBExamen.Name = "CBExamen";
		System.Windows.Forms.ComboBox cBExamen2 = this.CBExamen;
		size = new System.Drawing.Size(216, 21);
		cBExamen2.Size = size;
		this.CBExamen.TabIndex = 95;
		this.TBN.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBN = this.TBN;
		location = new System.Drawing.Point(114, 125);
		tBN.Location = location;
		this.TBN.MaxLength = 10;
		this.TBN.Name = "TBN";
		System.Windows.Forms.TextBox tBN2 = this.TBN;
		size = new System.Drawing.Size(53, 23);
		tBN2.Size = size;
		this.TBN.TabIndex = 29;
		this.LMuestras.AutoSize = true;
		System.Windows.Forms.Label lMuestras = this.LMuestras;
		location = new System.Drawing.Point(16, 130);
		lMuestras.Location = location;
		this.LMuestras.Name = "LMuestras";
		System.Windows.Forms.Label lMuestras2 = this.LMuestras;
		size = new System.Drawing.Size(58, 13);
		lMuestras2.Size = size;
		this.LMuestras.TabIndex = 24;
		this.LMuestras.Text = "Muestras";
		this.lblPvs.AutoSize = true;
		System.Windows.Forms.Label label19 = this.lblPvs;
		location = new System.Drawing.Point(16, 105);
		label19.Location = location;
		this.lblPvs.Name = "lblPvs";
		System.Windows.Forms.Label label20 = this.lblPvs;
		size = new System.Drawing.Size(75, 13);
		label20.Size = size;
		this.lblPvs.TabIndex = 22;
		this.lblPvs.Text = "Fecha Inicio";
		this.lblProc.AutoSize = true;
		System.Windows.Forms.Label label21 = this.lblProc;
		location = new System.Drawing.Point(16, 50);
		label21.Location = location;
		this.lblProc.Name = "lblProc";
		System.Windows.Forms.Label label22 = this.lblProc;
		size = new System.Drawing.Size(53, 13);
		label22.Size = size;
		this.lblProc.TabIndex = 20;
		this.lblProc.Text = "Examen";
		this.lblFec.AutoSize = true;
		System.Windows.Forms.Label label23 = this.lblFec;
		location = new System.Drawing.Point(16, 23);
		label23.Location = location;
		this.lblFec.Name = "lblFec";
		System.Windows.Forms.Label label24 = this.lblFec;
		size = new System.Drawing.Size(49, 13);
		label24.Size = size;
		this.lblFec.TabIndex = 0;
		this.lblFec.Text = "N° Lote";
		this.GBDes.BackColor = System.Drawing.Color.Transparent;
		this.GBDes.Controls.Add(this.RB1S);
		this.GBDes.Controls.Add(this.RB3S);
		this.GBDes.Controls.Add(this.RB2S);
		this.GBDes.Enabled = false;
		System.Windows.Forms.GroupBox gBDes = this.GBDes;
		location = new System.Drawing.Point(27, 20);
		gBDes.Location = location;
		this.GBDes.Name = "GBDes";
		System.Windows.Forms.GroupBox gBDes2 = this.GBDes;
		size = new System.Drawing.Size(98, 76);
		gBDes2.Size = size;
		this.GBDes.TabIndex = 200;
		this.GBDes.TabStop = false;
		this.GBDes.Text = "Desviaciones";
		this.RB1S.AutoSize = true;
		System.Windows.Forms.RadioButton rB1S = this.RB1S;
		location = new System.Drawing.Point(39, 14);
		rB1S.Location = location;
		this.RB1S.Name = "RB1S";
		System.Windows.Forms.RadioButton rB1S2 = this.RB1S;
		size = new System.Drawing.Size(32, 17);
		rB1S2.Size = size;
		this.RB1S.TabIndex = 2;
		this.RB1S.Text = "1";
		this.RB1S.UseVisualStyleBackColor = true;
		this.RB3S.AutoSize = true;
		this.RB3S.Checked = true;
		System.Windows.Forms.RadioButton rB3S = this.RB3S;
		location = new System.Drawing.Point(39, 52);
		rB3S.Location = location;
		this.RB3S.Name = "RB3S";
		System.Windows.Forms.RadioButton rB3S2 = this.RB3S;
		size = new System.Drawing.Size(32, 17);
		rB3S2.Size = size;
		this.RB3S.TabIndex = 1;
		this.RB3S.TabStop = true;
		this.RB3S.Text = "3";
		this.RB3S.UseVisualStyleBackColor = true;
		this.RB2S.AutoSize = true;
		System.Windows.Forms.RadioButton rB2S = this.RB2S;
		location = new System.Drawing.Point(39, 33);
		rB2S.Location = location;
		this.RB2S.Name = "RB2S";
		System.Windows.Forms.RadioButton rB2S2 = this.RB2S;
		size = new System.Drawing.Size(32, 17);
		rB2S2.Size = size;
		this.RB2S.TabIndex = 0;
		this.RB2S.Text = "2";
		this.RB2S.UseVisualStyleBackColor = true;
		this.GBDec.BackColor = System.Drawing.Color.Transparent;
		this.GBDec.Controls.Add(this.RB3D);
		this.GBDec.Controls.Add(this.RB2D);
		this.GBDec.Enabled = false;
		System.Windows.Forms.GroupBox gBDec = this.GBDec;
		location = new System.Drawing.Point(135, 20);
		gBDec.Location = location;
		this.GBDec.Name = "GBDec";
		System.Windows.Forms.GroupBox gBDec2 = this.GBDec;
		size = new System.Drawing.Size(82, 76);
		gBDec2.Size = size;
		this.GBDec.TabIndex = 198;
		this.GBDec.TabStop = false;
		this.GBDec.Text = "Decimales";
		this.RB3D.AutoSize = true;
		System.Windows.Forms.RadioButton rB3D = this.RB3D;
		location = new System.Drawing.Point(33, 43);
		rB3D.Location = location;
		this.RB3D.Name = "RB3D";
		System.Windows.Forms.RadioButton rB3D2 = this.RB3D;
		size = new System.Drawing.Size(32, 17);
		rB3D2.Size = size;
		this.RB3D.TabIndex = 1;
		this.RB3D.Text = "3";
		this.RB3D.UseVisualStyleBackColor = true;
		this.RB2D.AutoSize = true;
		this.RB2D.Checked = true;
		System.Windows.Forms.RadioButton rB2D = this.RB2D;
		location = new System.Drawing.Point(33, 23);
		rB2D.Location = location;
		this.RB2D.Name = "RB2D";
		System.Windows.Forms.RadioButton rB2D2 = this.RB2D;
		size = new System.Drawing.Size(32, 17);
		rB2D2.Size = size;
		this.RB2D.TabIndex = 0;
		this.RB2D.TabStop = true;
		this.RB2D.Text = "2";
		this.RB2D.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCalcular = this._BCalcular;
		location = new System.Drawing.Point(159, 286);
		bCalcular.Location = location;
		this._BCalcular.Name = "BCalcular";
		System.Windows.Forms.Button bCalcular2 = this._BCalcular;
		size = new System.Drawing.Size(106, 24);
		bCalcular2.Size = size;
		this._BCalcular.TabIndex = 186;
		this._BCalcular.Text = "Calcular Todos";
		this._BCalcular.UseVisualStyleBackColor = true;
		this._BCalcular.Visible = false;
		this.GroupBox3.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox3.Controls.Add(this._BCancelarP);
		this.GroupBox3.Controls.Add(this._BAceptarP);
		this.GroupBox3.Controls.Add(this._BModificarP);
		this.GroupBox3.Controls.Add(this.GBDes);
		this.GroupBox3.Controls.Add(this.GBDec);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(23, 7);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(242, 142);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 187;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Preferencias";
		System.Windows.Forms.Button bCancelarP = this._BCancelarP;
		location = new System.Drawing.Point(151, 104);
		bCancelarP.Location = location;
		this._BCancelarP.Name = "BCancelarP";
		System.Windows.Forms.Button bCancelarP2 = this._BCancelarP;
		size = new System.Drawing.Size(67, 24);
		bCancelarP2.Size = size;
		this._BCancelarP.TabIndex = 203;
		this._BCancelarP.Text = "Cancelar";
		this._BCancelarP.UseVisualStyleBackColor = true;
		this._BCancelarP.Visible = false;
		System.Windows.Forms.Button bAceptarP = this._BAceptarP;
		location = new System.Drawing.Point(82, 104);
		bAceptarP.Location = location;
		this._BAceptarP.Name = "BAceptarP";
		System.Windows.Forms.Button bAceptarP2 = this._BAceptarP;
		size = new System.Drawing.Size(67, 24);
		bAceptarP2.Size = size;
		this._BAceptarP.TabIndex = 202;
		this._BAceptarP.Text = "Aceptar";
		this._BAceptarP.UseVisualStyleBackColor = true;
		this._BAceptarP.Visible = false;
		System.Windows.Forms.Button bModificarP = this._BModificarP;
		location = new System.Drawing.Point(27, 104);
		bModificarP.Location = location;
		this._BModificarP.Name = "BModificarP";
		System.Windows.Forms.Button bModificarP2 = this._BModificarP;
		size = new System.Drawing.Size(67, 24);
		bModificarP2.Size = size;
		this._BModificarP.TabIndex = 201;
		this._BModificarP.Text = "Modificar";
		this._BModificarP.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(874, 555);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this._BAplicar);
		this.Controls.Add(this._BModificar);
		this.Controls.Add(this._BCrear);
		this.Controls.Add(this._BLimpiar);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.GBSeleccion);
		this.Controls.Add(this._DGVLimites);
		this.Controls.Add(this.GBIngreso);
		this.Controls.Add(this._BCalcular);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Limites";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Límites de Controles";
		this.GBSeleccion.ResumeLayout(false);
		this.GBSeleccion.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVLimites).EndInit();
		this.GBIngreso.ResumeLayout(false);
		this.GBIngreso.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVCal).EndInit();
		this.GBDes.ResumeLayout(false);
		this.GBDes.PerformLayout();
		this.GBDec.ResumeLayout(false);
		this.GBDec.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Ventana_Limites_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		proceso = true;
		FijarColumnas();
		LeerLotes();
		LeerExamenes();
		HabilitarBotones();
		DesHabilitarTextos();
		LeerLimites();
		LeerParametrizacion();
		proceso = false;
	}

	private void BAplicar_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerLimites();
		proceso = false;
	}

	private void BCrear_Click(object sender, EventArgs e)
	{
		proceso = true;
		DesHabilitarBotones();
		nuevo = true;
		LimpiarTextos();
		HabilitarTextos();
		GBSeleccion.Enabled = false;
		DGVLimites.Enabled = false;
		CBLote.Focus();
	}

	private void BModificar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBLote.Text, "", TextCompare: false) != 0)
		{
			DesHabilitarBotones();
			nuevo = false;
			HabilitarTextos();
			GBSeleccion.Enabled = false;
			DGVLimites.Enabled = false;
			proceso = true;
		}
	}

	private void BModificarP_Click(object sender, EventArgs e)
	{
		GBDes.Enabled = true;
		GBDec.Enabled = true;
		BModificarP.Visible = false;
		BAceptarP.Visible = true;
		BCancelarP.Visible = true;
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBLote.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Debe ser ingresado el número de Lote", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			CBLote.Focus();
			return;
		}
		if (Operators.CompareString(CBExamen.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Debe ser ingresado el Examen", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			CBExamen.Focus();
			return;
		}
		if (Operators.CompareString(CBN.Text, "", TextCompare: false) == 0)
		{
			CBN.Text = "1";
		}
		if (!Versioned.IsNumeric(TBN.Text))
		{
			TBN.Text = "00";
		}
		int num = Conversions.ToInteger(CBN.Text);
		string text = DTPFechaI.Value.Day.ToString("00") + "." + DTPFechaI.Value.Month.ToString("00") + "." + DTPFechaI.Value.Year;
		string text2 = DTPFechaT.Value.Day.ToString("00") + "." + DTPFechaT.Value.Month.ToString("00") + "." + DTPFechaT.Value.Year;
		TBNombre.Text = "N" + TBN.Text + "-" + TBSigla.Text + "(" + text + "-" + text2 + ")";
		string text3 = TBNombre.Text;
		sel = "UPDATE controlesdefL SET ";
		if (CHPre.Checked)
		{
			sel = sel + "predeterminado= " + Conversions.ToString(num) + ", ";
		}
		sel = sel + "limite" + num + "= '" + text3 + "', inferior" + num + "= '" + TBInf.Text + "', superior" + num + "= '" + TBSup.Text + "', media" + num + "= '" + TBMed.Text + "', desviacion" + num + "= '" + TBDes.Text + "' ";
		sel = sel + "WHERE examen= '" + Class4.CodigoDe("P", CBExamen.Text, "compacto") + "' AND lote= '" + CBLote.Text + "'";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		LimpiarTextos();
		DesHabilitarTextos();
		HabilitarBotones();
		GBSeleccion.Enabled = true;
		DGVLimites.Enabled = true;
		LeerLimites();
		proceso = false;
	}

	private void BAceptarP_Click(object sender, EventArgs e)
	{
		int num = 0;
		if (RB1S.Checked & RB2D.Checked)
		{
			num = 12;
		}
		if (RB1S.Checked & RB3D.Checked)
		{
			num = 13;
		}
		if (RB2S.Checked & RB2D.Checked)
		{
			num = 22;
		}
		if (RB2S.Checked & RB3D.Checked)
		{
			num = 23;
		}
		if (RB3S.Checked & RB2D.Checked)
		{
			num = 32;
		}
		if (RB3S.Checked & RB3D.Checked)
		{
			num = 33;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("UPDATE parametrosgloL SET preferencia= " + Conversions.ToString(num), oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		GBDes.Enabled = false;
		GBDec.Enabled = false;
		BModificarP.Visible = true;
		BAceptarP.Visible = false;
		BCancelarP.Visible = false;
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerContenido();
		DesHabilitarTextos();
		HabilitarBotones();
		GBSeleccion.Enabled = true;
		DGVLimites.Enabled = true;
		proceso = false;
	}

	private void BCancelarP_Click(object sender, EventArgs e)
	{
		LeerParametrizacion();
		GBDes.Enabled = false;
		GBDec.Enabled = false;
		BModificarP.Visible = true;
		BAceptarP.Visible = false;
		BCancelarP.Visible = false;
	}

	private void BLimpiar_Click(object sender, EventArgs e)
	{
		LimpiarTextos();
	}

	private void BInicio_Click(object sender, EventArgs e)
	{
		string cmdText = "SELECT * FROM controlesdetL WHERE examen= '" + Class4.CodigoDe("P", CBExamen.Text, "compacto") + "' AND lote= '" + CBLote.Text + "' ORDER BY fecha";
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
					DTPFechaI.Value = Conversions.ToDate(text);
				}
			}
		}
		DGVCal.Rows.Clear();
	}

	private void BTermino_Click(object sender, EventArgs e)
	{
		int num = ((!Versioned.IsNumeric(TBN.Text)) ? 1 : Conversions.ToInteger(TBN.Text));
		string text = DTPFechaI.Value.Day.ToString("00") + "." + DTPFechaI.Value.Month.ToString("00") + "." + DTPFechaI.Value.Year;
		string text2 = text;
		string cmdText = "SELECT fecha FROM controlesdetL WHERE examen= '" + Class4.CodigoDe("P", CBExamen.Text, "compacto") + "' AND lote= '" + CBLote.Text + "' AND habilitado= 1 GROUP BY fecha ORDER BY fecha";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				int num2 = 0;
				while (oleDbDataReader.Read())
				{
					string text3 = Class4.FechaLegible(oleDbDataReader["fecha"].ToString());
					if (Operators.CompareString(text3, text, TextCompare: false) == 0)
					{
						num2 = 1;
					}
					if (num2 > 0)
					{
						if (num2 == num)
						{
							text2 = text3;
							break;
						}
						num2 = checked(num2 + 1);
					}
				}
			}
		}
		DTPFechaT.Value = Conversions.ToDate(text2);
		if ((DateTime.Compare(DTPFechaT.Value, DTPFechaI.Value) == 0) & (num > 1))
		{
			MessageBox.Show("hay menos resultados de controles ingresados que número de muestras solicitado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		TBNombre.Text = "N" + TBN.Text + "-" + TBSigla.Text + "(" + text + "-" + text2 + ")";
		DGVCal.Rows.Clear();
	}

	private void BCalcular_Click(object sender, EventArgs e)
	{
		checked
		{
			int num = DTPFechaI.Value.Year * 10000 + DTPFechaI.Value.Month * 100 + DTPFechaI.Value.Day;
			int num2 = DTPFechaT.Value.Year * 10000 + DTPFechaT.Value.Month * 100 + DTPFechaT.Value.Day;
			string cmdText = "SELECT * FROM controlesdetL WHERE examen= '" + Class4.CodigoDe("P", CBExamen.Text, "compacto") + "' AND lote= '" + CBLote.Text + "' AND fecha>= " + Conversions.ToString(num) + " AND fecha<= " + Conversions.ToString(num2) + " AND habilitado= 1 ORDER BY fecha, linea";
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			int num3 = 0;
			string[] array = default;
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						array = (string[])Utils.CopyArray(array, new string[num3 + 1]);
						array[num3] = oleDbDataReader["valor"].ToString();
						num3++;
					}
				}
			}
			if (num3 > 0)
			{
				double num4 = 0.0;
				int num5 = num3 - 1;
				int num6 = 0;
				double num10 = default;
				double num11 = default;
				while (true)
				{
					int num7 = num6;
					int num8 = num5;
					if (num7 > num8)
					{
						break;
					}
					double num9 = Conversion.Val(array[num6]);
					if (num6 == 0)
					{
						num10 = num9;
						num11 = num9;
					}
					if (num9 > num10)
					{
						num10 = num9;
					}
					if (num9 < num11)
					{
						num11 = num9;
					}
					num4 += num9;
					num6++;
				}
				double num12 = num4 / (double)num3;
				double num13 = 0.0;
				int num14 = num3 - 1;
				int num15 = 0;
				while (true)
				{
					int num16 = num15;
					int num8 = num14;
					if (num16 > num8)
					{
						break;
					}
					num13 += Math.Pow(Conversion.Val(array[num15]) - num12, 2.0);
					num15++;
				}
				num13 = Math.Sqrt(num13 / (double)num3);
				int num17 = default;
				if (RB1S.Checked)
				{
					num17 = 1;
				}
				if (RB2S.Checked)
				{
					num17 = 2;
				}
				if (RB3S.Checked)
				{
					num17 = 3;
				}
				num10 = num12 + num13 * (double)num17;
				num11 = num12 - num13 * (double)num17;
				if (RB2D.Checked)
				{
					TBSup.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(Class4.PuntoDe(Conversions.ToString(num10))), "####.00"));
					TBInf.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(Class4.PuntoDe(Conversions.ToString(num11))), "####.00"));
					TBMed.Text = Class4.PuntoDe(Strings.Format(num12, "####.00"));
					TBDes.Text = Class4.PuntoDe(Strings.Format(num13, "####.00"));
				}
				if (RB3D.Checked)
				{
					TBSup.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(Class4.PuntoDe(Conversions.ToString(num10))), "####.000"));
					TBInf.Text = Class4.PuntoDe(Strings.Format(Conversion.Val(Class4.PuntoDe(Conversions.ToString(num11))), "####.000"));
					TBMed.Text = Class4.PuntoDe(Strings.Format(num12, "####.000"));
					TBDes.Text = Class4.PuntoDe(Strings.Format(num13, "####.000"));
				}
			}
			else
			{
				TBSup.Text = "";
				TBInf.Text = "";
				TBMed.Text = "";
				TBDes.Text = "";
			}
		}
	}

	private void BCalcularM_Click(object sender, EventArgs e)
	{
		checked
		{
			int num = DTPFechaI.Value.Year * 10000 + DTPFechaI.Value.Month * 100 + DTPFechaI.Value.Day;
			int num2 = DTPFechaT.Value.Year * 10000 + DTPFechaT.Value.Month * 100 + DTPFechaT.Value.Day;
			string cmdText = "SELECT * FROM controlesdetL WHERE examen= '" + Class4.CodigoDe("P", CBExamen.Text, "compacto") + "' AND lote= '" + CBLote.Text + "' AND fecha>= " + Conversions.ToString(num) + " AND fecha<= " + Conversions.ToString(num2) + " AND habilitado= 1 ORDER BY fecha, linea";
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			double num3 = 0.0;
			int num4 = 0;
			DGVCal.Rows.Clear();
			string[] array = default;
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						num3 += Conversion.Val(oleDbDataReader["valor"].ToString());
						array = (string[])Utils.CopyArray(array, new string[num4 + 1]);
						array[num4] = oleDbDataReader["valor"].ToString();
						num4++;
						DGVCal.Rows.Add(num4.ToString(), Class4.FechaLegible(oleDbDataReader["fecha"].ToString()), oleDbDataReader["linea"].ToString(), oleDbDataReader["valor"].ToString());
					}
				}
			}
			TBN.Text = num4.ToString("00");
			if (num4 > 0)
			{
				double num5 = num3 / (double)num4;
				if (RB2D.Checked)
				{
					TBMed.Text = Class4.PuntoDe(Strings.Format(num5, "####.00"));
				}
				if (RB3D.Checked)
				{
					TBMed.Text = Class4.PuntoDe(Strings.Format(num5, "####.000"));
				}
				double num6 = 0.0;
				int num7 = num4 - 1;
				int num8 = 0;
				while (true)
				{
					int num9 = num8;
					int num10 = num7;
					if (num9 > num10)
					{
						break;
					}
					num6 += Math.Pow(Conversion.Val(array[num8]) - num5, 2.0);
					num8++;
				}
				num6 = Math.Sqrt(num6 / (double)num4);
				if (RB2D.Checked)
				{
					TBDes.Text = Class4.PuntoDe(Strings.Format(num6, "####.00"));
				}
				if (RB3D.Checked)
				{
					TBDes.Text = Class4.PuntoDe(Strings.Format(num6, "####.000"));
				}
			}
			else
			{
				TBMed.Text = "";
				TBDes.Text = "";
			}
		}
	}

	private void BCalcularR_Click(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBMed.Text) & Versioned.IsNumeric(TBDes.Text))
		{
			int num = default;
			if (RB1S.Checked)
			{
				num = 1;
			}
			if (RB2S.Checked)
			{
				num = 2;
			}
			if (RB3S.Checked)
			{
				num = 3;
			}
			double num2 = Conversion.Val(TBMed.Text) + (double)num * Conversion.Val(TBDes.Text);
			double num3 = Conversion.Val(TBMed.Text) - (double)num * Conversion.Val(TBDes.Text);
			if (RB2D.Checked)
			{
				TBSup.Text = Class4.PuntoDe(Strings.Format(num2, "####.00"));
				TBInf.Text = Class4.PuntoDe(Strings.Format(num3, "####.00"));
			}
			if (RB3D.Checked)
			{
				TBSup.Text = Class4.PuntoDe(Strings.Format(num2, "####.000"));
				TBInf.Text = Class4.PuntoDe(Strings.Format(num3, "####.000"));
			}
		}
		else
		{
			TBSup.Text = "";
			TBInf.Text = "";
		}
	}

	private void DataGridViewLimites_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 12 && MessageBox.Show("esta acción eliminará este Límite?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			int num = Conversions.ToInteger(DGVLimites.Rows[e.RowIndex].Cells[0].Value);
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			sel = "UPDATE controlesdefL SET limite" + num + "= '', inferior" + num + "= '', superior" + num + "= '', media" + num + "= '', desviacion" + num + "= ''";
			sel = Conversions.ToString(Operators.AddObject(sel, Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(" WHERE examen= '" + Class4.CodigoDe("P", Conversions.ToString(DGVLimites.Rows[e.RowIndex].Cells[2].Value), "compacto"), "' AND lote= '"), DGVLimites.Rows[e.RowIndex].Cells[1].Value), "'")));
			OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			proceso = true;
			LimpiarTextos();
			LeerLimites();
			proceso = false;
		}
	}

	public void FijarColumnas()
	{
		DataGridView dGVCal = DGVCal;
		dGVCal.Columns.Add("n", "n");
		dGVCal.Columns.Add("Fecha", "Fecha");
		dGVCal.Columns.Add("#", "#");
		dGVCal.Columns.Add("Valor", "Valor");
		dGVCal.Columns[0].Width = 30;
		dGVCal.Columns[1].Width = 80;
		dGVCal.Columns[2].Width = 30;
		dGVCal.Columns[3].Width = 85;
		dGVCal.Columns.Add("", "");
		dGVCal.Columns[4].Width = 20;
		dGVCal.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVCal = null;
		DataGridView dGVLimites = DGVLimites;
		dGVLimites.Columns.Add("#", "#");
		dGVLimites.Columns.Add("Lote", "Lote");
		dGVLimites.Columns.Add("Parametro", "Parametro");
		dGVLimites.Columns.Add("Nivel", "Nivel");
		dGVLimites.Columns.Add("Limite", "Limite");
		dGVLimites.Columns.Add("Inferior", "Inferior");
		dGVLimites.Columns.Add("Superior", "Superior");
		dGVLimites.Columns.Add("Media", "Media");
		dGVLimites.Columns.Add("Desviacion", "Desviacion");
		dGVLimites.Columns.Add("Vencimiento", "Vencimiento");
		dGVLimites.Columns.Add("predeterminado", "predeterminado");
		dGVLimites.Columns.Add("tecnica", "tecnica");
		dGVLimites.RowsDefaultCellStyle.BackColor = Color.White;
		dGVLimites.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVLimites.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVLimites.Columns[0].Width = 30;
		dGVLimites.Columns[1].Width = 60;
		dGVLimites.Columns[2].Width = 135;
		dGVLimites.Columns[3].Width = 80;
		dGVLimites.Columns[4].Width = 200;
		dGVLimites.Columns[5].Width = 60;
		dGVLimites.Columns[6].Width = 60;
		dGVLimites.Columns[7].Width = 60;
		dGVLimites.Columns[8].Width = 70;
		dGVLimites.Columns[9].Width = 90;
		dGVLimites.Columns[9].Visible = false;
		dGVLimites.Columns[10].Visible = false;
		dGVLimites.Columns[11].Visible = false;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "-";
		dataGridViewButtonColumn.HeaderText = "-";
		dGVLimites.Columns.Add(dataGridViewButtonColumn);
		dGVLimites.Columns[12].Width = 30;
		dGVLimites.Columns[12].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVLimites.Columns.Add("", "");
		dGVLimites.Columns[13].Width = 20;
		dGVLimites = null;
	}

	public void LeerLotes()
	{
		CBLote.Items.Clear();
		CBLote.Items.Add("");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT lote, fecha FROM controlesdefL WHERE habilitado= 1 GROUP BY lote, fecha ORDER BY fecha", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBLote.Items.Add(oleDbDataReader["lote"].ToString());
				}
			}
		}
	}

	public void LeerExamenes(string seccion = "")
	{
		CBExamen.Items.Clear();
		CBExamen.Items.Add("");
		CBExamenesS.Items.Clear();
		if (Operators.CompareString(seccion, "", TextCompare: false) == 0)
		{
			sel = "SELECT compacto FROM examenesdefL WHERE controlable= 1 ORDER BY nombre";
		}
		else
		{
			sel = "SELECT compacto FROM examenesdefL WHERE controlable= 1 AND seccion= '" + Class4.CodigoDe("seccion", seccion) + "' ORDER BY nombre";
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
					CBExamen.Items.Add(oleDbDataReader["compacto"].ToString());
					CBExamenesS.Items.Add(oleDbDataReader["compacto"].ToString());
				}
			}
		}
	}

	public void LeerLimites()
	{
		if (RBTod.Checked)
		{
			sel = "SELECT * FROM controlesdefL ORDER BY fecha, lote, examen, nivel";
		}
		if (RBExa.Checked)
		{
			sel = "SELECT * FROM controlesdefL WHERE examen= '" + Class4.CodigoDe("P", CBExamenesS.Text, "compacto") + "' ORDER BY fecha, lote, examen, nivel";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (!oleDbDataReader.HasRows)
				{
					return;
				}
				DGVLimites.Rows.Clear();
				while (oleDbDataReader.Read())
				{
					int num = 0;
					int num2;
					int num3;
					do
					{
						string text = oleDbDataReader[10 + num * 5].ToString();
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							string text2 = oleDbDataReader[10 + num * 5 + 1].ToString();
							string text3 = oleDbDataReader[10 + num * 5 + 2].ToString();
							string text4 = oleDbDataReader[10 + num * 5 + 3].ToString();
							string text5 = oleDbDataReader[10 + num * 5 + 4].ToString();
							DGVLimites.Rows.Add((num + 1).ToString(), oleDbDataReader["lote"].ToString(), Class4.NombreDe("P", oleDbDataReader["examen"].ToString(), "compacto"), oleDbDataReader["nivel"].ToString(), text, text2, text3, text4, text5, oleDbDataReader["fvencimiento"].ToString(), oleDbDataReader["predeterminado"].ToString(), oleDbDataReader["tecnica"].ToString(), "-");
						}
						num++;
						num2 = num;
						num3 = 9;
					}
					while (num2 <= num3);
				}
			}
		}
	}

	public void LeerParametrizacion()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT preferencia FROM parametrosgloL", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				switch (Conversions.ToInteger(oleDbDataReader["preferencia"]))
				{
				case 12:
					RB1S.Checked = true;
					RB2D.Checked = true;
					break;
				case 13:
					RB1S.Checked = true;
					RB3D.Checked = true;
					break;
				case 22:
					RB2S.Checked = true;
					RB2D.Checked = true;
					break;
				case 23:
					RB2S.Checked = true;
					RB3D.Checked = true;
					break;
				case 32:
					RB3S.Checked = true;
					RB2D.Checked = true;
					break;
				case 33:
					RB3S.Checked = true;
					RB3D.Checked = true;
					break;
				case 14:
				case 15:
				case 16:
				case 17:
				case 18:
				case 19:
				case 20:
				case 21:
				case 24:
				case 25:
				case 26:
				case 27:
				case 28:
				case 29:
				case 30:
				case 31:
					break;
				}
			}
		}
	}

	public void LeerContenido()
	{
		CBN.Text = Conversions.ToString(DGVLimites.Rows[DGVLimites.CurrentRow.Index].Cells[0].Value);
		CBLote.Text = Conversions.ToString(DGVLimites.Rows[DGVLimites.CurrentRow.Index].Cells[1].Value);
		CBExamen.Text = Conversions.ToString(DGVLimites.Rows[DGVLimites.CurrentRow.Index].Cells[2].Value);
		TBNivel.Text = Conversions.ToString(DGVLimites.Rows[DGVLimites.CurrentRow.Index].Cells[3].Value);
		string text = Conversions.ToString(DGVLimites.Rows[DGVLimites.CurrentRow.Index].Cells[4].Value);
		TBNombre.Text = text;
		int length = text.Length;
		int num = 2;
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
				if (Operators.CompareString(Strings.Mid(text, num, 1), "-", TextCompare: false) == 0)
				{
					TBN.Text = Strings.Mid(text, 2, num - 2);
				}
				if (Operators.CompareString(Strings.Mid(text, num, 1), "(", TextCompare: false) == 0)
				{
					DTPFechaI.Value = Conversions.ToDate(Strings.Mid(text, num + 1, 10));
					DTPFechaT.Value = Conversions.ToDate(Strings.Mid(text, num + 12, 10));
					break;
				}
				num++;
			}
			TBInf.Text = Conversions.ToString(DGVLimites.Rows[DGVLimites.CurrentRow.Index].Cells[5].Value);
			TBSup.Text = Conversions.ToString(DGVLimites.Rows[DGVLimites.CurrentRow.Index].Cells[6].Value);
			TBMed.Text = Conversions.ToString(DGVLimites.Rows[DGVLimites.CurrentRow.Index].Cells[7].Value);
			TBDes.Text = Conversions.ToString(DGVLimites.Rows[DGVLimites.CurrentRow.Index].Cells[8].Value);
			if (Operators.ConditionalCompareObjectEqual(DGVLimites.Rows[DGVLimites.CurrentRow.Index].Cells[10].Value, "1", TextCompare: false))
			{
				CHPre.Checked = true;
			}
			else
			{
				CHPre.Checked = false;
			}
			TBSigla.Text = Conversions.ToString(DGVLimites.Rows[DGVLimites.CurrentRow.Index].Cells[11].Value);
			DGVCal.Rows.Clear();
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
		BCalcular.Enabled = true;
		BCalcularM.Enabled = true;
		BCalcularR.Enabled = true;
		BInicio.Enabled = true;
		BTermino.Enabled = true;
	}

	private void HabilitarBotones()
	{
		BAplicar.Enabled = true;
		BCrear.Visible = true;
		BModificar.Visible = true;
		BLimpiar.Visible = true;
		BAceptar.Visible = false;
		BCancelar.Visible = false;
		BCalcular.Enabled = false;
		BCalcularM.Enabled = false;
		BCalcularR.Enabled = false;
		BInicio.Enabled = false;
		BTermino.Enabled = false;
	}

	private void DesHabilitarTextos()
	{
		CBLote.Enabled = false;
		CBExamen.Enabled = false;
		DTPFechaI.Enabled = false;
		DTPFechaT.Enabled = false;
		CBN.Enabled = false;
		TBN.ReadOnly = true;
	}

	private void HabilitarTextos()
	{
		CBLote.Enabled = true;
		CBExamen.Enabled = true;
		DTPFechaI.Enabled = true;
		DTPFechaT.Enabled = true;
		TBN.ReadOnly = false;
	}

	public void LimpiarTextos()
	{
		if (!CHLote.Checked)
		{
			CBLote.Text = "";
		}
		if (!CHExamen.Checked)
		{
			CBExamen.Text = "";
			TBSigla.Text = "";
		}
		TBNivel.Text = "";
		TBNombre.Text = "";
		CBN.Text = "1";
		TBN.Text = "";
		TBMed.Text = "";
		TBDes.Text = "";
		TBInf.Text = "";
		TBSup.Text = "";
		CHPre.Checked = true;
	}

	private void DGVLimites_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			LeerContenido();
		}
	}

	private void CBExamenesS_SelectedIndexChanged(object sender, EventArgs e)
	{
		RBExa.Checked = true;
	}

	private bool ExisteLimite(string examen, string lote, int n)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesdefL WHERE examen= '" + Class4.CodigoDe("P", examen, "compacto") + "' AND lote= '" + lote + "'", oleDbConnection);
		bool result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				if (Operators.CompareString(oleDbDataReader[checked(10 + n * 5)].ToString(), "", TextCompare: false) == 0)
				{
					result = false;
					return result;
				}
				result = true;
				return result;
			}
		}
		return result;
	}
}
