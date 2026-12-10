using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_Perfiles : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("LSeleccion")]
	private Label _LSeleccion;

	[AccessedThroughProperty("PEle1G")]
	private Panel _PEle1G;

	[AccessedThroughProperty("DGVExamenes")]
	private DataGridView _DGVExamenes;

	[AccessedThroughProperty("BModificarP")]
	private Button _BModificarP;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("DGVPerfiles")]
	private DataGridView _DGVPerfiles;

	[AccessedThroughProperty("TBNombreP")]
	private TextBox _TBNombreP;

	[AccessedThroughProperty("TBCodigoP")]
	private TextBox _TBCodigoP;

	[AccessedThroughProperty("BCrearP")]
	private Button _BCrearP;

	[AccessedThroughProperty("BEliminarP")]
	private Button _BEliminarP;

	[AccessedThroughProperty("BCancelarP")]
	private Button _BCancelarP;

	[AccessedThroughProperty("BAceptarP")]
	private Button _BAceptarP;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("CBLoteS")]
	private ComboBox _CBLoteS;

	[AccessedThroughProperty("DTPFechaS")]
	private DateTimePicker _DTPFechaS;

	[AccessedThroughProperty("BAplicar")]
	private Button _BAplicar;

	[AccessedThroughProperty("DGVControles")]
	private DataGridView _DGVControles;

	[AccessedThroughProperty("CBPerfilS")]
	private ComboBox _CBPerfilS;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("BModificarR")]
	private Button _BModificarR;

	[AccessedThroughProperty("BIngresarR")]
	private Button _BIngresarR;

	[AccessedThroughProperty("BCancelarR")]
	private Button _BCancelarR;

	[AccessedThroughProperty("BAceptarR")]
	private Button _BAceptarR;

	[AccessedThroughProperty("LN")]
	private Label _LN;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("BImprimirE")]
	private Button _BImprimirE;

	[AccessedThroughProperty("CBPerfilE")]
	private ComboBox _CBPerfilE;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("GBSel")]
	private GroupBox _GBSel;

	[AccessedThroughProperty("CBLoteE")]
	private ComboBox _CBLoteE;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("DGVEtiquetas")]
	private DataGridView _DGVEtiquetas;

	[AccessedThroughProperty("BModificarE")]
	private Button _BModificarE;

	[AccessedThroughProperty("BCrearE")]
	private Button _BCrearE;

	[AccessedThroughProperty("BEliminarE")]
	private Button _BEliminarE;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TBCBarra")]
	private TextBox _TBCBarra;

	[AccessedThroughProperty("BCancelarE")]
	private Button _BCancelarE;

	[AccessedThroughProperty("BAceptarE")]
	private Button _BAceptarE;

	[AccessedThroughProperty("TBCodigoE")]
	private TextBox _TBCodigoE;

	[AccessedThroughProperty("SerialPort1")]
	private SerialPort _SerialPort1;

	[AccessedThroughProperty("TBEstacion")]
	private TextBox _TBEstacion;

	[AccessedThroughProperty("TBNivelS")]
	private TextBox _TBNivelS;

	[AccessedThroughProperty("TBLoteCB")]
	private TextBox _TBLoteCB;

	[AccessedThroughProperty("TBNivelE")]
	private TextBox _TBNivelE;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	private const int indice = 3;

	private string servidorlab;

	private string sel;

	private bool nuevoP;

	private bool nuevoE;

	private bool nuevoC;

	private bool procesoP;

	private bool procesoE;

	private string[] e_posX;

	private string[] e_posY;

	private string[] e_rot;

	private string[] e_expX;

	private string[] e_expY;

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

	internal virtual DataGridView DGVExamenes
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVExamenes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVExamenes != null)
			{
				_DGVExamenes.CellBeginEdit -= DGVExamenes_CellBeginEdit;
			}
			_DGVExamenes = value;
			if (_DGVExamenes != null)
			{
				_DGVExamenes.CellBeginEdit += DGVExamenes_CellBeginEdit;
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

	internal virtual DataGridView DGVPerfiles
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVPerfiles;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVPerfiles != null)
			{
				_DGVPerfiles.CurrentCellChanged -= DGVPerfiles_CurrentCellChanged;
			}
			_DGVPerfiles = value;
			if (_DGVPerfiles != null)
			{
				_DGVPerfiles.CurrentCellChanged += DGVPerfiles_CurrentCellChanged;
			}
		}
	}

	internal virtual TextBox TBNombreP
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreP = value;
		}
	}

	internal virtual TextBox TBCodigoP
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoP = value;
		}
	}

	internal virtual Button BCrearP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearP != null)
			{
				_BCrearP.Click -= BCrearP_Click;
			}
			_BCrearP = value;
			if (_BCrearP != null)
			{
				_BCrearP.Click += BCrearP_Click;
			}
		}
	}

	internal virtual Button BEliminarP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarP != null)
			{
				_BEliminarP.Click -= BEliminarP_Click;
			}
			_BEliminarP = value;
			if (_BEliminarP != null)
			{
				_BEliminarP.Click += BEliminarP_Click;
			}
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
			_CBLoteS = value;
		}
	}

	internal virtual DateTimePicker DTPFechaS
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFechaS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFechaS = value;
		}
	}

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
				_DGVControles.CellBeginEdit -= DGVControles_CellBeginEdit;
			}
			_DGVControles = value;
			if (_DGVControles != null)
			{
				_DGVControles.CellBeginEdit += DGVControles_CellBeginEdit;
			}
		}
	}

	internal virtual ComboBox CBPerfilS
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPerfilS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPerfilS = value;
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

	internal virtual Button BModificarR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarR != null)
			{
				_BModificarR.Click -= BModificarR_Click;
			}
			_BModificarR = value;
			if (_BModificarR != null)
			{
				_BModificarR.Click += BModificarR_Click;
			}
		}
	}

	internal virtual Button BIngresarR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BIngresarR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BIngresarR != null)
			{
				_BIngresarR.Click -= BIngresarR_Click;
			}
			_BIngresarR = value;
			if (_BIngresarR != null)
			{
				_BIngresarR.Click += BIngresarR_Click;
			}
		}
	}

	internal virtual Button BCancelarR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarR != null)
			{
				_BCancelarR.Click -= BCancelarR_Click;
			}
			_BCancelarR = value;
			if (_BCancelarR != null)
			{
				_BCancelarR.Click += BCancelarR_Click;
			}
		}
	}

	internal virtual Button BAceptarR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarR != null)
			{
				_BAceptarR.Click -= BAceptarR_Click;
			}
			_BAceptarR = value;
			if (_BAceptarR != null)
			{
				_BAceptarR.Click += BAceptarR_Click;
			}
		}
	}

	internal virtual Label LN
	{
		[DebuggerNonUserCode]
		get
		{
			return _LN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LN = value;
		}
	}

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual Button BImprimirE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BImprimirE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BImprimirE != null)
			{
				_BImprimirE.Click -= BImprimir_Click;
			}
			_BImprimirE = value;
			if (_BImprimirE != null)
			{
				_BImprimirE.Click += BImprimir_Click;
			}
		}
	}

	internal virtual ComboBox CBPerfilE
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPerfilE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPerfilE = value;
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

	internal virtual GroupBox GBSel
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBSel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBSel = value;
		}
	}

	internal virtual ComboBox CBLoteE
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBLoteE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBLoteE != null)
			{
				_CBLoteE.KeyPress -= CBLoteE_KeyPress;
				_CBLoteE.TextChanged -= CBLoteE_TextChanged;
			}
			_CBLoteE = value;
			if (_CBLoteE != null)
			{
				_CBLoteE.KeyPress += CBLoteE_KeyPress;
				_CBLoteE.TextChanged += CBLoteE_TextChanged;
			}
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

	internal virtual DataGridView DGVEtiquetas
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVEtiquetas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVEtiquetas != null)
			{
				_DGVEtiquetas.CurrentCellChanged -= DGVEtiquetas_CurrentCellChanged;
			}
			_DGVEtiquetas = value;
			if (_DGVEtiquetas != null)
			{
				_DGVEtiquetas.CurrentCellChanged += DGVEtiquetas_CurrentCellChanged;
			}
		}
	}

	internal virtual Button BModificarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE != null)
			{
				_BModificarE.Click -= BModificarE_Click;
			}
			_BModificarE = value;
			if (_BModificarE != null)
			{
				_BModificarE.Click += BModificarE_Click;
			}
		}
	}

	internal virtual Button BCrearE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE != null)
			{
				_BCrearE.Click -= BCrearE_Click;
			}
			_BCrearE = value;
			if (_BCrearE != null)
			{
				_BCrearE.Click += BCrearE_Click;
			}
		}
	}

	internal virtual Button BEliminarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarE != null)
			{
				_BEliminarE.Click -= BEliminarE_Click;
			}
			_BEliminarE = value;
			if (_BEliminarE != null)
			{
				_BEliminarE.Click += BEliminarE_Click;
			}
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

	internal virtual TextBox TBCBarra
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCBarra;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCBarra = value;
		}
	}

	internal virtual Button BCancelarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE != null)
			{
				_BCancelarE.Click -= BCancelarE_Click;
			}
			_BCancelarE = value;
			if (_BCancelarE != null)
			{
				_BCancelarE.Click += BCancelarE_Click;
			}
		}
	}

	internal virtual Button BAceptarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE != null)
			{
				_BAceptarE.Click -= BAceptarE_Click;
			}
			_BAceptarE = value;
			if (_BAceptarE != null)
			{
				_BAceptarE.Click += BAceptarE_Click;
			}
		}
	}

	internal virtual TextBox TBCodigoE
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigoE = value;
		}
	}

	internal virtual SerialPort SerialPort1
	{
		[DebuggerNonUserCode]
		get
		{
			return _SerialPort1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SerialPort1 = value;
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

	internal virtual TextBox TBNivelS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNivelS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNivelS = value;
		}
	}

	internal virtual TextBox TBLoteCB
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBLoteCB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBLoteCB = value;
		}
	}

	internal virtual TextBox TBNivelE
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNivelE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNivelE = value;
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

	public Ventana_Perfiles()
	{
		Load += DefinicionesAdi_Load;
		__ENCList.Add(new WeakReference(this));
		e_posX = new string[40];
		e_posY = new string[40];
		e_rot = new string[40];
		e_expX = new string[40];
		e_expY = new string[40];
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
		this.LSeleccion = new System.Windows.Forms.Label();
		this.PEle1G = new System.Windows.Forms.Panel();
		this.LN = new System.Windows.Forms.Label();
		this._DGVExamenes = new System.Windows.Forms.DataGridView();
		this._DGVExamenes.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVExamenes_CellBeginEdit);
		this._BModificarP = new System.Windows.Forms.Button();
		this._BModificarP.Click += new System.EventHandler(this.BModificarP_Click);
		this.Label33 = new System.Windows.Forms.Label();
		this._DGVPerfiles = new System.Windows.Forms.DataGridView();
		this._DGVPerfiles.CurrentCellChanged += new System.EventHandler(this.DGVPerfiles_CurrentCellChanged);
		this.TBNombreP = new System.Windows.Forms.TextBox();
		this.TBCodigoP = new System.Windows.Forms.TextBox();
		this._BCrearP = new System.Windows.Forms.Button();
		this._BCrearP.Click += new System.EventHandler(this.BCrearP_Click);
		this._BCancelarP = new System.Windows.Forms.Button();
		this._BCancelarP.Click += new System.EventHandler(this.BCancelarP_Click);
		this._BAceptarP = new System.Windows.Forms.Button();
		this._BAceptarP.Click += new System.EventHandler(this.BAceptarP_Click);
		this._BEliminarP = new System.Windows.Forms.Button();
		this._BEliminarP.Click += new System.EventHandler(this.BEliminarP_Click);
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this._BModificarR = new System.Windows.Forms.Button();
		this._BModificarR.Click += new System.EventHandler(this.BModificarR_Click);
		this._BIngresarR = new System.Windows.Forms.Button();
		this._BIngresarR.Click += new System.EventHandler(this.BIngresarR_Click);
		this._BCancelarR = new System.Windows.Forms.Button();
		this._BCancelarR.Click += new System.EventHandler(this.BCancelarR_Click);
		this._BAceptarR = new System.Windows.Forms.Button();
		this._BAceptarR.Click += new System.EventHandler(this.BAceptarR_Click);
		this._DGVControles = new System.Windows.Forms.DataGridView();
		this._DGVControles.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVControles_CellBeginEdit);
		this._BAplicar = new System.Windows.Forms.Button();
		this._BAplicar.Click += new System.EventHandler(this.BAplicar_Click);
		this.CBPerfilS = new System.Windows.Forms.ComboBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.CBLoteS = new System.Windows.Forms.ComboBox();
		this.DTPFechaS = new System.Windows.Forms.DateTimePicker();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.TBLoteCB = new System.Windows.Forms.TextBox();
		this.TBCodigoE = new System.Windows.Forms.TextBox();
		this._BCancelarE = new System.Windows.Forms.Button();
		this._BCancelarE.Click += new System.EventHandler(this.BCancelarE_Click);
		this._BAceptarE = new System.Windows.Forms.Button();
		this._BAceptarE.Click += new System.EventHandler(this.BAceptarE_Click);
		this._BModificarE = new System.Windows.Forms.Button();
		this._BModificarE.Click += new System.EventHandler(this.BModificarE_Click);
		this._BCrearE = new System.Windows.Forms.Button();
		this._BCrearE.Click += new System.EventHandler(this.BCrearE_Click);
		this._BEliminarE = new System.Windows.Forms.Button();
		this._BEliminarE.Click += new System.EventHandler(this.BEliminarE_Click);
		this.Label5 = new System.Windows.Forms.Label();
		this.TBCBarra = new System.Windows.Forms.TextBox();
		this._DGVEtiquetas = new System.Windows.Forms.DataGridView();
		this._DGVEtiquetas.CurrentCellChanged += new System.EventHandler(this.DGVEtiquetas_CurrentCellChanged);
		this._CBLoteE = new System.Windows.Forms.ComboBox();
		this._CBLoteE.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CBLoteE_KeyPress);
		this._CBLoteE.TextChanged += new System.EventHandler(this.CBLoteE_TextChanged);
		this.Label6 = new System.Windows.Forms.Label();
		this._BImprimirE = new System.Windows.Forms.Button();
		this._BImprimirE.Click += new System.EventHandler(this.BImprimir_Click);
		this.CBPerfilE = new System.Windows.Forms.ComboBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.GBSel = new System.Windows.Forms.GroupBox();
		this.TBNivelS = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.SerialPort1 = new System.IO.Ports.SerialPort(this.components);
		this.TBEstacion = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.TBNivelE = new System.Windows.Forms.TextBox();
		this.PEle1G.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVExamenes).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._DGVPerfiles).BeginInit();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVControles).BeginInit();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVEtiquetas).BeginInit();
		this.GBSel.SuspendLayout();
		this.SuspendLayout();
		this.LSeleccion.AutoSize = true;
		this.LSeleccion.BackColor = System.Drawing.Color.Transparent;
		this.LSeleccion.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lSeleccion = this.LSeleccion;
		System.Drawing.Point location = new System.Drawing.Point(414, 5);
		lSeleccion.Location = location;
		this.LSeleccion.Name = "LSeleccion";
		System.Windows.Forms.Label lSeleccion2 = this.LSeleccion;
		System.Drawing.Size size = new System.Drawing.Size(57, 13);
		lSeleccion2.Size = size;
		this.LSeleccion.TabIndex = 57;
		this.LSeleccion.Text = "Perfiles";
		this.PEle1G.BackColor = System.Drawing.Color.Transparent;
		this.PEle1G.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEle1G.Controls.Add(this.LN);
		this.PEle1G.Controls.Add(this._DGVExamenes);
		this.PEle1G.Controls.Add(this._BModificarP);
		this.PEle1G.Controls.Add(this.Label33);
		this.PEle1G.Controls.Add(this._DGVPerfiles);
		this.PEle1G.Controls.Add(this.TBNombreP);
		this.PEle1G.Controls.Add(this.TBCodigoP);
		this.PEle1G.Controls.Add(this._BCrearP);
		this.PEle1G.Controls.Add(this._BCancelarP);
		this.PEle1G.Controls.Add(this._BAceptarP);
		this.PEle1G.Controls.Add(this._BEliminarP);
		System.Windows.Forms.Panel pEle1G = this.PEle1G;
		location = new System.Drawing.Point(405, 12);
		pEle1G.Location = location;
		this.PEle1G.Name = "PEle1G";
		System.Windows.Forms.Panel pEle1G2 = this.PEle1G;
		size = new System.Drawing.Size(309, 261);
		pEle1G2.Size = size;
		this.PEle1G.TabIndex = 56;
		this.LN.AutoSize = true;
		this.LN.BackColor = System.Drawing.Color.Transparent;
		this.LN.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lN = this.LN;
		location = new System.Drawing.Point(13, 120);
		lN.Location = location;
		this.LN.Name = "LN";
		System.Windows.Forms.Label lN2 = this.LN;
		size = new System.Drawing.Size(16, 13);
		lN2.Size = size;
		this.LN.TabIndex = 145;
		this.LN.Text = "#";
		this._DGVExamenes.AllowUserToAddRows = false;
		this._DGVExamenes.AllowUserToDeleteRows = false;
		this._DGVExamenes.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVExamenes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVExamenes = this._DGVExamenes;
		location = new System.Drawing.Point(83, 36);
		dGVExamenes.Location = location;
		this._DGVExamenes.MultiSelect = false;
		this._DGVExamenes.Name = "DGVExamenes";
		this._DGVExamenes.ReadOnly = true;
		this._DGVExamenes.RowHeadersVisible = false;
		this._DGVExamenes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVExamenes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVExamenes2 = this._DGVExamenes;
		size = new System.Drawing.Size(206, 89);
		dGVExamenes2.Size = size;
		this._DGVExamenes.TabIndex = 59;
		System.Windows.Forms.Button bModificarP = this._BModificarP;
		location = new System.Drawing.Point(83, 230);
		bModificarP.Location = location;
		this._BModificarP.Name = "BModificarP";
		System.Windows.Forms.Button bModificarP2 = this._BModificarP;
		size = new System.Drawing.Size(67, 24);
		bModificarP2.Size = size;
		this._BModificarP.TabIndex = 61;
		this._BModificarP.Text = "Modificar";
		this._BModificarP.UseVisualStyleBackColor = true;
		this.Label33.AutoSize = true;
		System.Windows.Forms.Label label = this.Label33;
		location = new System.Drawing.Point(25, 13);
		label.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label2 = this.Label33;
		size = new System.Drawing.Size(52, 13);
		label2.Size = size;
		this.Label33.TabIndex = 58;
		this.Label33.Text = "Nombre";
		this._DGVPerfiles.AllowUserToAddRows = false;
		this._DGVPerfiles.AllowUserToDeleteRows = false;
		this._DGVPerfiles.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVPerfiles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVPerfiles = this._DGVPerfiles;
		location = new System.Drawing.Point(11, 135);
		dGVPerfiles.Location = location;
		this._DGVPerfiles.Name = "DGVPerfiles";
		this._DGVPerfiles.ReadOnly = true;
		this._DGVPerfiles.RowHeadersWidth = 24;
		this._DGVPerfiles.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVPerfiles2 = this._DGVPerfiles;
		size = new System.Drawing.Size(285, 91);
		dGVPerfiles2.Size = size;
		this._DGVPerfiles.TabIndex = 59;
		this.TBNombreP.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombreP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombreP.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreP = this.TBNombreP;
		location = new System.Drawing.Point(83, 9);
		tBNombreP.Location = location;
		this.TBNombreP.MaxLength = 50;
		this.TBNombreP.Name = "TBNombreP";
		this.TBNombreP.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombreP2 = this.TBNombreP;
		size = new System.Drawing.Size(206, 23);
		tBNombreP2.Size = size;
		this.TBNombreP.TabIndex = 57;
		this.TBCodigoP.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoP.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoP = this.TBCodigoP;
		location = new System.Drawing.Point(28, 36);
		tBCodigoP.Location = location;
		this.TBCodigoP.MaxLength = 5;
		this.TBCodigoP.Name = "TBCodigoP";
		this.TBCodigoP.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoP2 = this.TBCodigoP;
		size = new System.Drawing.Size(44, 23);
		tBCodigoP2.Size = size;
		this.TBCodigoP.TabIndex = 55;
		this.TBCodigoP.Visible = false;
		System.Windows.Forms.Button bCrearP = this._BCrearP;
		location = new System.Drawing.Point(10, 230);
		bCrearP.Location = location;
		this._BCrearP.Name = "BCrearP";
		System.Windows.Forms.Button bCrearP2 = this._BCrearP;
		size = new System.Drawing.Size(67, 24);
		bCrearP2.Size = size;
		this._BCrearP.TabIndex = 58;
		this._BCrearP.Text = "Crear";
		this._BCrearP.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarP = this._BCancelarP;
		location = new System.Drawing.Point(229, 230);
		bCancelarP.Location = location;
		this._BCancelarP.Name = "BCancelarP";
		System.Windows.Forms.Button bCancelarP2 = this._BCancelarP;
		size = new System.Drawing.Size(67, 24);
		bCancelarP2.Size = size;
		this._BCancelarP.TabIndex = 57;
		this._BCancelarP.Text = "Cancelar";
		this._BCancelarP.UseVisualStyleBackColor = true;
		this._BCancelarP.Visible = false;
		System.Windows.Forms.Button bAceptarP = this._BAceptarP;
		location = new System.Drawing.Point(156, 230);
		bAceptarP.Location = location;
		this._BAceptarP.Name = "BAceptarP";
		System.Windows.Forms.Button bAceptarP2 = this._BAceptarP;
		size = new System.Drawing.Size(67, 24);
		bAceptarP2.Size = size;
		this._BAceptarP.TabIndex = 56;
		this._BAceptarP.Text = "Aceptar";
		this._BAceptarP.UseVisualStyleBackColor = true;
		this._BAceptarP.Visible = false;
		System.Windows.Forms.Button bEliminarP = this._BEliminarP;
		location = new System.Drawing.Point(156, 230);
		bEliminarP.Location = location;
		this._BEliminarP.Name = "BEliminarP";
		System.Windows.Forms.Button bEliminarP2 = this._BEliminarP;
		size = new System.Drawing.Size(67, 24);
		bEliminarP2.Size = size;
		this._BEliminarP.TabIndex = 62;
		this._BEliminarP.Text = "Eliminar";
		this._BEliminarP.UseVisualStyleBackColor = true;
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this._BModificarR);
		this.GroupBox1.Controls.Add(this._BIngresarR);
		this.GroupBox1.Controls.Add(this._BCancelarR);
		this.GroupBox1.Controls.Add(this._BAceptarR);
		this.GroupBox1.Controls.Add(this._DGVControles);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(25, 179);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(362, 331);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 58;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Resultados";
		System.Windows.Forms.Button bModificarR = this._BModificarR;
		location = new System.Drawing.Point(113, 299);
		bModificarR.Location = location;
		this._BModificarR.Name = "BModificarR";
		System.Windows.Forms.Button bModificarR2 = this._BModificarR;
		size = new System.Drawing.Size(67, 24);
		bModificarR2.Size = size;
		this._BModificarR.TabIndex = 187;
		this._BModificarR.Text = "Modificar";
		this._BModificarR.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bIngresarR = this._BIngresarR;
		location = new System.Drawing.Point(40, 299);
		bIngresarR.Location = location;
		this._BIngresarR.Name = "BIngresarR";
		System.Windows.Forms.Button bIngresarR2 = this._BIngresarR;
		size = new System.Drawing.Size(67, 24);
		bIngresarR2.Size = size;
		this._BIngresarR.TabIndex = 186;
		this._BIngresarR.Text = "Ingresar";
		this._BIngresarR.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarR = this._BCancelarR;
		location = new System.Drawing.Point(259, 299);
		bCancelarR.Location = location;
		this._BCancelarR.Name = "BCancelarR";
		System.Windows.Forms.Button bCancelarR2 = this._BCancelarR;
		size = new System.Drawing.Size(67, 24);
		bCancelarR2.Size = size;
		this._BCancelarR.TabIndex = 185;
		this._BCancelarR.Text = "Cancelar";
		this._BCancelarR.UseVisualStyleBackColor = true;
		this._BCancelarR.Visible = false;
		System.Windows.Forms.Button bAceptarR = this._BAceptarR;
		location = new System.Drawing.Point(186, 299);
		bAceptarR.Location = location;
		this._BAceptarR.Name = "BAceptarR";
		System.Windows.Forms.Button bAceptarR2 = this._BAceptarR;
		size = new System.Drawing.Size(67, 24);
		bAceptarR2.Size = size;
		this._BAceptarR.TabIndex = 184;
		this._BAceptarR.Text = "Aceptar";
		this._BAceptarR.UseVisualStyleBackColor = true;
		this._BAceptarR.Visible = false;
		this._DGVControles.AllowUserToAddRows = false;
		this._DGVControles.AllowUserToDeleteRows = false;
		this._DGVControles.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVControles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVControles = this._DGVControles;
		location = new System.Drawing.Point(14, 24);
		dGVControles.Location = location;
		this._DGVControles.Name = "DGVControles";
		this._DGVControles.ReadOnly = true;
		this._DGVControles.RowHeadersWidth = 24;
		this._DGVControles.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVControles2 = this._DGVControles;
		size = new System.Drawing.Size(334, 269);
		dGVControles2.Size = size;
		this._DGVControles.TabIndex = 182;
		System.Windows.Forms.Button bAplicar = this._BAplicar;
		location = new System.Drawing.Point(214, 129);
		bAplicar.Location = location;
		this._BAplicar.Name = "BAplicar";
		System.Windows.Forms.Button bAplicar2 = this._BAplicar;
		size = new System.Drawing.Size(67, 24);
		bAplicar2.Size = size;
		this._BAplicar.TabIndex = 183;
		this._BAplicar.Text = "Aplicar";
		this._BAplicar.UseVisualStyleBackColor = true;
		this.CBPerfilS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPerfilS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBPerfilS = this.CBPerfilS;
		location = new System.Drawing.Point(79, 74);
		cBPerfilS.Location = location;
		this.CBPerfilS.Name = "CBPerfilS";
		System.Windows.Forms.ComboBox cBPerfilS2 = this.CBPerfilS;
		size = new System.Drawing.Size(151, 21);
		cBPerfilS2.Size = size;
		this.CBPerfilS.TabIndex = 180;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(14, 77);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(36, 13);
		label4.Size = size;
		this.Label3.TabIndex = 179;
		this.Label3.Text = "Perfil";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(14, 25);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(40, 13);
		label6.Size = size;
		this.Label2.TabIndex = 178;
		this.Label2.Text = "Fecha";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(14, 51);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(31, 13);
		label8.Size = size;
		this.Label1.TabIndex = 177;
		this.Label1.Text = "Lote";
		this.CBLoteS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBLoteS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBLoteS = this.CBLoteS;
		location = new System.Drawing.Point(79, 48);
		cBLoteS.Location = location;
		this.CBLoteS.Name = "CBLoteS";
		System.Windows.Forms.ComboBox cBLoteS2 = this.CBLoteS;
		size = new System.Drawing.Size(151, 21);
		cBLoteS2.Size = size;
		this.CBLoteS.TabIndex = 176;
		this.DTPFechaS.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaS = this.DTPFechaS;
		location = new System.Drawing.Point(79, 21);
		dTPFechaS.Location = location;
		this.DTPFechaS.Name = "DTPFechaS";
		System.Windows.Forms.DateTimePicker dTPFechaS2 = this.DTPFechaS;
		size = new System.Drawing.Size(105, 21);
		dTPFechaS2.Size = size;
		this.DTPFechaS.TabIndex = 175;
		this.GroupBox2.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox2.Controls.Add(this.TBNivelE);
		this.GroupBox2.Controls.Add(this.Label8);
		this.GroupBox2.Controls.Add(this.TBLoteCB);
		this.GroupBox2.Controls.Add(this.TBCodigoE);
		this.GroupBox2.Controls.Add(this._BCancelarE);
		this.GroupBox2.Controls.Add(this._BAceptarE);
		this.GroupBox2.Controls.Add(this._BModificarE);
		this.GroupBox2.Controls.Add(this._BCrearE);
		this.GroupBox2.Controls.Add(this._BEliminarE);
		this.GroupBox2.Controls.Add(this.Label5);
		this.GroupBox2.Controls.Add(this.TBCBarra);
		this.GroupBox2.Controls.Add(this._DGVEtiquetas);
		this.GroupBox2.Controls.Add(this._CBLoteE);
		this.GroupBox2.Controls.Add(this.Label6);
		this.GroupBox2.Controls.Add(this._BImprimirE);
		this.GroupBox2.Controls.Add(this.CBPerfilE);
		this.GroupBox2.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(405, 285);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(366, 262);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 59;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Etiquetas";
		this.TBLoteCB.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBLoteCB = this.TBLoteCB;
		location = new System.Drawing.Point(213, 100);
		tBLoteCB.Location = location;
		this.TBLoteCB.MaxLength = 8;
		this.TBLoteCB.Name = "TBLoteCB";
		this.TBLoteCB.ReadOnly = true;
		System.Windows.Forms.TextBox tBLoteCB2 = this.TBLoteCB;
		size = new System.Drawing.Size(78, 23);
		tBLoteCB2.Size = size;
		this.TBLoteCB.TabIndex = 198;
		this.TBCodigoE.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigoE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigoE.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoE = this.TBCodigoE;
		location = new System.Drawing.Point(306, 16);
		tBCodigoE.Location = location;
		this.TBCodigoE.MaxLength = 5;
		this.TBCodigoE.Name = "TBCodigoE";
		this.TBCodigoE.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigoE2 = this.TBCodigoE;
		size = new System.Drawing.Size(44, 23);
		tBCodigoE2.Size = size;
		this.TBCodigoE.TabIndex = 197;
		this.TBCodigoE.Visible = false;
		System.Windows.Forms.Button bCancelarE = this._BCancelarE;
		location = new System.Drawing.Point(258, 230);
		bCancelarE.Location = location;
		this._BCancelarE.Name = "BCancelarE";
		System.Windows.Forms.Button bCancelarE2 = this._BCancelarE;
		size = new System.Drawing.Size(67, 24);
		bCancelarE2.Size = size;
		this._BCancelarE.TabIndex = 196;
		this._BCancelarE.Text = "Cancelar";
		this._BCancelarE.UseVisualStyleBackColor = true;
		this._BCancelarE.Visible = false;
		System.Windows.Forms.Button bAceptarE = this._BAceptarE;
		location = new System.Drawing.Point(185, 230);
		bAceptarE.Location = location;
		this._BAceptarE.Name = "BAceptarE";
		System.Windows.Forms.Button bAceptarE2 = this._BAceptarE;
		size = new System.Drawing.Size(67, 24);
		bAceptarE2.Size = size;
		this._BAceptarE.TabIndex = 195;
		this._BAceptarE.Text = "Aceptar";
		this._BAceptarE.UseVisualStyleBackColor = true;
		this._BAceptarE.Visible = false;
		System.Windows.Forms.Button bModificarE = this._BModificarE;
		location = new System.Drawing.Point(90, 230);
		bModificarE.Location = location;
		this._BModificarE.Name = "BModificarE";
		System.Windows.Forms.Button bModificarE2 = this._BModificarE;
		size = new System.Drawing.Size(67, 24);
		bModificarE2.Size = size;
		this._BModificarE.TabIndex = 193;
		this._BModificarE.Text = "Modificar";
		this._BModificarE.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCrearE = this._BCrearE;
		location = new System.Drawing.Point(17, 230);
		bCrearE.Location = location;
		this._BCrearE.Name = "BCrearE";
		System.Windows.Forms.Button bCrearE2 = this._BCrearE;
		size = new System.Drawing.Size(67, 24);
		bCrearE2.Size = size;
		this._BCrearE.TabIndex = 192;
		this._BCrearE.Text = "Crear";
		this._BCrearE.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarE = this._BEliminarE;
		location = new System.Drawing.Point(163, 230);
		bEliminarE.Location = location;
		this._BEliminarE.Name = "BEliminarE";
		System.Windows.Forms.Button bEliminarE2 = this._BEliminarE;
		size = new System.Drawing.Size(67, 24);
		bEliminarE2.Size = size;
		this._BEliminarE.TabIndex = 194;
		this._BEliminarE.Text = "Eliminar";
		this._BEliminarE.UseVisualStyleBackColor = true;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(71, 105);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(101, 13);
		label10.Size = size;
		this.Label5.TabIndex = 191;
		this.Label5.Text = "Código de Barra";
		this.TBCBarra.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCBarra = this.TBCBarra;
		location = new System.Drawing.Point(183, 100);
		tBCBarra.Location = location;
		this.TBCBarra.MaxLength = 2;
		this.TBCBarra.Name = "TBCBarra";
		this.TBCBarra.ReadOnly = true;
		System.Windows.Forms.TextBox tBCBarra2 = this.TBCBarra;
		size = new System.Drawing.Size(29, 23);
		tBCBarra2.Size = size;
		this.TBCBarra.TabIndex = 190;
		this._DGVEtiquetas.AllowUserToAddRows = false;
		this._DGVEtiquetas.AllowUserToDeleteRows = false;
		this._DGVEtiquetas.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVEtiquetas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVEtiquetas = this._DGVEtiquetas;
		location = new System.Drawing.Point(17, 133);
		dGVEtiquetas.Location = location;
		this._DGVEtiquetas.Name = "DGVEtiquetas";
		this._DGVEtiquetas.ReadOnly = true;
		this._DGVEtiquetas.RowHeadersWidth = 24;
		this._DGVEtiquetas.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVEtiquetas2 = this._DGVEtiquetas;
		size = new System.Drawing.Size(333, 91);
		dGVEtiquetas2.Size = size;
		this._DGVEtiquetas.TabIndex = 189;
		this._CBLoteE.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBLoteE.Enabled = false;
		this._CBLoteE.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBLoteE.FormattingEnabled = true;
		this._CBLoteE.Items.AddRange(new object[4] { "Normal", "Patológico", "Patológico Alto", "Patológico Bajo" });
		System.Windows.Forms.ComboBox cBLoteE = this._CBLoteE;
		location = new System.Drawing.Point(140, 43);
		cBLoteE.Location = location;
		this._CBLoteE.Name = "CBLoteE";
		System.Windows.Forms.ComboBox cBLoteE2 = this._CBLoteE;
		size = new System.Drawing.Size(151, 21);
		cBLoteE2.Size = size;
		this._CBLoteE.TabIndex = 188;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label6;
		location = new System.Drawing.Point(71, 46);
		label11.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label12 = this.Label6;
		size = new System.Drawing.Size(31, 13);
		label12.Size = size;
		this.Label6.TabIndex = 187;
		this.Label6.Text = "Lote";
		System.Windows.Forms.Button bImprimirE = this._BImprimirE;
		location = new System.Drawing.Point(282, 230);
		bImprimirE.Location = location;
		this._BImprimirE.Name = "BImprimirE";
		System.Windows.Forms.Button bImprimirE2 = this._BImprimirE;
		size = new System.Drawing.Size(67, 24);
		bImprimirE2.Size = size;
		this._BImprimirE.TabIndex = 186;
		this._BImprimirE.Text = "Imprimir";
		this._BImprimirE.UseVisualStyleBackColor = true;
		this.CBPerfilE.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPerfilE.Enabled = false;
		this.CBPerfilE.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBPerfilE = this.CBPerfilE;
		location = new System.Drawing.Point(140, 16);
		cBPerfilE.Location = location;
		this.CBPerfilE.Name = "CBPerfilE";
		System.Windows.Forms.ComboBox cBPerfilE2 = this.CBPerfilE;
		size = new System.Drawing.Size(151, 21);
		cBPerfilE2.Size = size;
		this.CBPerfilE.TabIndex = 185;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label4;
		location = new System.Drawing.Point(72, 19);
		label13.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label14 = this.Label4;
		size = new System.Drawing.Size(36, 13);
		label14.Size = size;
		this.Label4.TabIndex = 184;
		this.Label4.Text = "Perfil";
		this.GBSel.BackColor = System.Drawing.Color.Transparent;
		this.GBSel.Controls.Add(this.TBNivelS);
		this.GBSel.Controls.Add(this.Label7);
		this.GBSel.Controls.Add(this.CBLoteS);
		this.GBSel.Controls.Add(this.DTPFechaS);
		this.GBSel.Controls.Add(this.Label1);
		this.GBSel.Controls.Add(this.Label2);
		this.GBSel.Controls.Add(this._BAplicar);
		this.GBSel.Controls.Add(this.Label3);
		this.GBSel.Controls.Add(this.CBPerfilS);
		System.Windows.Forms.GroupBox gBSel = this.GBSel;
		location = new System.Drawing.Point(25, 17);
		gBSel.Location = location;
		this.GBSel.Name = "GBSel";
		System.Windows.Forms.GroupBox gBSel2 = this.GBSel;
		size = new System.Drawing.Size(299, 163);
		gBSel2.Size = size;
		this.GBSel.TabIndex = 60;
		this.GBSel.TabStop = false;
		this.GBSel.Text = "Selección";
		this.TBNivelS.BackColor = System.Drawing.SystemColors.Control;
		this.TBNivelS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNivelS.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNivelS = this.TBNivelS;
		location = new System.Drawing.Point(79, 99);
		tBNivelS.Location = location;
		this.TBNivelS.MaxLength = 50;
		this.TBNivelS.Name = "TBNivelS";
		this.TBNivelS.ReadOnly = true;
		System.Windows.Forms.TextBox tBNivelS2 = this.TBNivelS;
		size = new System.Drawing.Size(151, 23);
		tBNivelS2.Size = size;
		this.TBNivelS.TabIndex = 185;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label7;
		location = new System.Drawing.Point(14, 103);
		label15.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label16 = this.Label7;
		size = new System.Drawing.Size(35, 13);
		label16.Size = size;
		this.Label7.TabIndex = 184;
		this.Label7.Text = "Nivel";
		this.TBEstacion.BackColor = System.Drawing.SystemColors.Control;
		this.TBEstacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEstacion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEstacion = this.TBEstacion;
		location = new System.Drawing.Point(330, 24);
		tBEstacion.Location = location;
		this.TBEstacion.MaxLength = 2;
		this.TBEstacion.Name = "TBEstacion";
		this.TBEstacion.ReadOnly = true;
		System.Windows.Forms.TextBox tBEstacion2 = this.TBEstacion;
		size = new System.Drawing.Size(44, 23);
		tBEstacion2.Size = size;
		this.TBEstacion.TabIndex = 61;
		this.TBEstacion.Visible = false;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label8;
		location = new System.Drawing.Point(71, 73);
		label17.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label18 = this.Label8;
		size = new System.Drawing.Size(35, 13);
		label18.Size = size;
		this.Label8.TabIndex = 199;
		this.Label8.Text = "Nivel";
		this.TBNivelE.BackColor = System.Drawing.SystemColors.Control;
		this.TBNivelE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNivelE.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNivelE = this.TBNivelE;
		location = new System.Drawing.Point(140, 70);
		tBNivelE.Location = location;
		this.TBNivelE.MaxLength = 50;
		this.TBNivelE.Name = "TBNivelE";
		this.TBNivelE.ReadOnly = true;
		System.Windows.Forms.TextBox tBNivelE2 = this.TBNivelE;
		size = new System.Drawing.Size(151, 23);
		tBNivelE2.Size = size;
		this.TBNivelE.TabIndex = 200;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(791, 555);
		this.ClientSize = size;
		this.Controls.Add(this.TBEstacion);
		this.Controls.Add(this.GBSel);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.LSeleccion);
		this.Controls.Add(this.PEle1G);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Perfiles";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Perfiles de Controles";
		this.PEle1G.ResumeLayout(false);
		this.PEle1G.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVExamenes).EndInit();
		((System.ComponentModel.ISupportInitialize)this._DGVPerfiles).EndInit();
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._DGVControles).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVEtiquetas).EndInit();
		this.GBSel.ResumeLayout(false);
		this.GBSel.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void DefinicionesAdi_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		FijarColumnas();
		procesoP = true;
		procesoE = true;
		LeerLotes();
		LeerExamenes();
		LeerPerfiles();
		LeerEtiquetas();
		procesoP = procesoE;
	}

	public void FijarColumnas()
	{
		DataGridView dGVExamenes = DGVExamenes;
		dGVExamenes.Columns.Clear();
		dGVExamenes.Columns.Add("codigo", "codigo");
		dGVExamenes.Columns.Add("Nombre", "Nombre");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "Marcar";
		dataGridViewCheckBoxColumn.HeaderText = "+";
		dGVExamenes.Columns.Add(dataGridViewCheckBoxColumn);
		dGVExamenes.Columns[2].Width = 20;
		dGVExamenes.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVExamenes.Columns[0].Visible = false;
		dGVExamenes.Columns[1].Width = 165;
		dGVExamenes.Columns.Add("", "");
		dGVExamenes.Columns[3].Width = 15;
		dGVExamenes = null;
		DataGridView dGVPerfiles = DGVPerfiles;
		dGVPerfiles.Columns.Clear();
		dGVPerfiles.Columns.Add("Codigo", "Codigo");
		dGVPerfiles.Columns.Add("Nombre", "Nombre");
		dGVPerfiles.Columns.Add("hab", "hab");
		dGVPerfiles.Columns.Add("perfil", "perfil");
		dGVPerfiles.Columns.Add("", "");
		dGVPerfiles.Columns[0].Width = 50;
		dGVPerfiles.Columns[1].Width = 200;
		dGVPerfiles.Columns[2].Visible = false;
		dGVPerfiles.Columns[3].Visible = false;
		dGVPerfiles.Columns[4].Width = 20;
		dGVPerfiles = null;
		DataGridView dGVEtiquetas = DGVEtiquetas;
		dGVEtiquetas.Columns.Clear();
		dGVEtiquetas.Columns.Add("Codigo", "Codigo");
		dGVEtiquetas.Columns.Add("Perfil", "Perfil");
		dGVEtiquetas.Columns.Add("Tipo", "Tipo");
		dGVEtiquetas.Columns.Add("C.B.", "C.B.");
		dGVEtiquetas.Columns.Add("", "");
		dGVEtiquetas.Columns[0].Visible = false;
		dGVEtiquetas.Columns[1].Width = 125;
		dGVEtiquetas.Columns[2].Width = 100;
		dGVEtiquetas.Columns[3].Width = 75;
		dGVEtiquetas.Columns[4].Width = 20;
		dGVEtiquetas = null;
		DataGridView dGVControles = DGVControles;
		dGVControles.Columns.Add("Parametro", "Parametro");
		dGVControles.Columns.Add("#", "#");
		dGVControles.Columns.Add("Valor", "Valor");
		dGVControles.Columns.Add("Comentario", "Comentario");
		dGVControles.RowsDefaultCellStyle.BackColor = Color.White;
		dGVControles.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVControles.Columns[0].Width = 110;
		dGVControles.Columns[1].Width = 25;
		dGVControles.Columns[2].Width = 50;
		dGVControles.Columns[3].Width = 78;
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn2.Name = "Hab";
		dataGridViewCheckBoxColumn2.HeaderText = "Hab";
		dGVControles.Columns.Add(dataGridViewCheckBoxColumn2);
		dGVControles.Columns[4].Width = 30;
		dGVControles.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVControles.Columns.Add("", "");
		dGVControles.Columns[5].Width = 15;
		dGVControles = null;
	}

	public void LeerLotes()
	{
		string right = "";
		CBLoteS.Items.Clear();
		CBLoteE.Items.Clear();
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
					CBLoteS.Items.Add(text);
					if (Versioned.IsNumeric(text))
					{
						CBLoteE.Items.Add(text);
					}
					right = text;
				}
			}
		}
	}

	public void LeerExamenes()
	{
		DGVExamenes.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdefL WHERE controlable= 1 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVExamenes.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["compacto"].ToString(), false);
				}
			}
		}
	}

	public void LeerPerfiles()
	{
		DGVPerfiles.Rows.Clear();
		CBPerfilS.Items.Clear();
		CBPerfilE.Items.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesgruL WHERE habilitado= 2 ORDER BY nombre", oleDbConnection);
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
							text += Strings.Left(oleDbDataReader[num + 3].ToString() + "               ", 15);
							num++;
							num2 = num;
							num3 = 49;
						}
						while (num2 <= num3);
						DGVPerfiles.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["habilitado"].ToString(), text);
						CBPerfilS.Items.Add(oleDbDataReader["nombre"].ToString());
						CBPerfilE.Items.Add(oleDbDataReader["nombre"].ToString());
					}
				}
			}
			LN.Text = DGVPerfiles.Rows.Count.ToString();
		}
	}

	public void LeerEtiquetas()
	{
		DGVEtiquetas.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesgruL ORDER BY codigo", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVEtiquetas.Rows.Add(oleDbDataReader["codigo"].ToString(), NombreDe(oleDbDataReader["perfil"].ToString()), oleDbDataReader["nivel"].ToString(), oleDbDataReader["cbarra"].ToString());
				}
			}
		}
	}

	public void LeerFormatoEtiquetas()
	{
		try
		{
			int num = Conversions.ToInteger(FormatoDe(TBEstacion.Text));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'B' AND conjunto= " + Conversions.ToString(num) + " ORDER BY elemento", oleDbConnection);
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
					int num2 = Conversions.ToInteger(oleDbDataReader["numero"]);
					int num3 = Conversions.ToInteger(oleDbDataReader["elemento"]);
					if (!((num2 == 31) | ((num2 == 0) & ((num3 == 0) | (num3 == 10) | (num3 == 20) | (num3 == 30) | (num3 == 40) | (num3 == 50) | (num3 == 60) | (num3 == 70) | (num3 == 80) | (num3 == 90) | (num3 == 100)))))
					{
						continue;
					}
					string text = oleDbDataReader["formato"].ToString();
					e_posX[num2] = oleDbDataReader["posicionx"].ToString();
					e_posY[num2] = oleDbDataReader["posiciony"].ToString();
					string left = oleDbDataReader["tipo"].ToString();
					if (Operators.CompareString(left, "T", TextCompare: false) == 0)
					{
						if (text.Length == 5)
						{
							e_rot[num2] = Strings.Mid(text, 1, 1);
							e_expX[num2] = Strings.Mid(text, 2, 1);
							e_expY[num2] = Strings.Mid(text, 3, 1);
						}
						else
						{
							e_rot[num2] = "0";
							e_expX[num2] = "2";
							e_expY[num2] = "1";
						}
					}
					if (Operators.CompareString(left, "C", TextCompare: false) != 0)
					{
						continue;
					}
					if (text.Length == 7)
					{
						e_expX[num2] = Strings.Mid(text, 1, 1);
						if (Operators.CompareString(Strings.Mid(text, 2, 1), "1", TextCompare: false) == 0)
						{
							e_rot[num2] = "B";
						}
						else
						{
							e_rot[num2] = "N";
						}
						e_expY[num2] = Strings.Format(Conversions.ToInteger(Strings.Mid(text, 3, 3)));
					}
					else
					{
						e_expX[num2] = "2";
						e_rot[num2] = "B";
						e_expY[num2] = "80";
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al leer Formato de Etiquetas", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public void LeerControles()
	{
		string text = "";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesgruL WHERE nombre= '" + CBPerfilS.Text + "'", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					int num = 0;
					int num2;
					int num3;
					do
					{
						string text2 = oleDbDataReader[num + 3].ToString();
						if (Operators.CompareString(text2, "", TextCompare: false) != 0)
						{
							text = text + "examen= '" + text2 + "' OR ";
							num++;
							num2 = num;
							num3 = 49;
							continue;
						}
						break;
					}
					while (num2 <= num3);
					if (text.Length > 4)
					{
						text = Strings.Left(text, text.Length - 4);
					}
				}
			}
			int num4 = DTPFechaS.Value.Year * 10000 + DTPFechaS.Value.Month * 100 + DTPFechaS.Value.Day;
			sel = "SELECT * FROM controlesdetL WHERE fecha= " + Conversions.ToString(num4) + " AND (" + text + ") AND lote= '" + CBLoteS.Text + "' ORDER BY examen, linea";
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				return;
			}
			DGVControles.Rows.Clear();
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand(sel, oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (!oleDbDataReader2.HasRows)
				{
					return;
				}
				DGVControles.Rows.Clear();
				while (oleDbDataReader2.Read())
				{
					bool flag = true;
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["habilitado"])) && Conversions.ToInteger(oleDbDataReader2["habilitado"]) == 0)
					{
						flag = false;
					}
					DGVControles.Rows.Add(Class4.NombreDe("P", oleDbDataReader2["examen"].ToString(), "compacto"), oleDbDataReader2["linea"].ToString(), oleDbDataReader2["valor"].ToString(), oleDbDataReader2["obs"].ToString(), flag);
				}
			}
		}
	}

	public void LimpiarTextosP()
	{
		TBCodigoP.Text = "";
		TBNombreP.Text = "";
		checked
		{
			int num = DGVExamenes.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					DGVExamenes.Rows[num2].Cells[2].Value = false;
					num2++;
					continue;
				}
				break;
			}
		}
	}

	public void LimpiarTextosE()
	{
		CBPerfilE.Text = "";
		CBLoteE.Text = "";
		TBCBarra.Text = "";
		TBLoteCB.Text = "";
	}

	private void HabilitarTextosP()
	{
		if (nuevoP)
		{
			TBCodigoP.ReadOnly = false;
		}
		else
		{
			TBCodigoP.ReadOnly = true;
		}
		TBNombreP.ReadOnly = false;
		DGVExamenes.ReadOnly = false;
	}

	private void HabilitarTextosE()
	{
		CBPerfilE.Enabled = true;
		CBLoteE.Enabled = true;
		TBCBarra.ReadOnly = false;
		TBLoteCB.ReadOnly = false;
		DGVEtiquetas.Enabled = false;
	}

	private void DesHabilitarTextosP()
	{
		TBCodigoP.ReadOnly = true;
		TBNombreP.ReadOnly = true;
		DGVExamenes.ReadOnly = true;
	}

	private void DesHabilitarTextosE()
	{
		CBPerfilE.Enabled = false;
		CBLoteE.Enabled = false;
		TBCBarra.ReadOnly = true;
		TBLoteCB.ReadOnly = true;
		DGVEtiquetas.Enabled = true;
	}

	private void HabilitarBotonesP()
	{
		BCrearP.Visible = true;
		BModificarP.Visible = true;
		BEliminarP.Visible = true;
		BAceptarP.Visible = false;
		BCancelarP.Visible = false;
	}

	private void HabilitarBotonesE()
	{
		BCrearE.Visible = true;
		BModificarE.Visible = true;
		BEliminarE.Visible = true;
		BImprimirE.Visible = true;
		BAceptarE.Visible = false;
		BCancelarE.Visible = false;
	}

	private void HabilitarBotonesR()
	{
		BIngresarR.Visible = true;
		BModificarR.Visible = true;
		BAceptarR.Visible = false;
		BCancelarR.Visible = false;
	}

	private void DesHabilitarBotonesP()
	{
		BCrearP.Visible = false;
		BModificarP.Visible = false;
		BEliminarP.Visible = false;
		BAceptarP.Visible = true;
		BCancelarP.Visible = true;
	}

	private void DesHabilitarBotonesE()
	{
		BCrearE.Visible = false;
		BModificarE.Visible = false;
		BEliminarE.Visible = false;
		BImprimirE.Visible = false;
		BAceptarE.Visible = true;
		BCancelarE.Visible = true;
	}

	private void DesHabilitarBotonesR()
	{
		BIngresarR.Visible = false;
		BModificarR.Visible = false;
		BAceptarR.Visible = true;
		BCancelarR.Visible = true;
	}

	public void LeerContenidoElementoP()
	{
		if (DGVPerfiles.CurrentRow.Index < 0)
		{
			return;
		}
		TBCodigoP.Text = Conversions.ToString(DGVPerfiles.Rows[DGVPerfiles.CurrentRow.Index].Cells[0].Value);
		TBNombreP.Text = Conversions.ToString(DGVPerfiles.Rows[DGVPerfiles.CurrentRow.Index].Cells[1].Value);
		string str = Conversions.ToString(DGVPerfiles.Rows[DGVPerfiles.CurrentRow.Index].Cells[3].Value);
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
		checked
		{
			int num = DGVExamenes.RowCount - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right, TextCompare: false), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right2, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right3, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right4, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right5, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right6, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right7, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right8, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right9, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right10, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right11, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right12, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right13, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right14, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right15, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right16, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right17, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right18, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right19, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right20, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right21, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right22, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right23, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right24, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right25, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right26, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right27, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right28, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right29, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right30, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right31, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right32, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right33, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right34, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right35, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right36, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right37, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right38, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right39, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right40, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right41, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right42, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right43, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right44, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right45, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right46, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right47, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right48, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right49, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right50, TextCompare: false))))
					{
						DGVExamenes.Rows[num2].Cells[2].Value = true;
					}
					else
					{
						DGVExamenes.Rows[num2].Cells[2].Value = false;
					}
					num2++;
					continue;
				}
				break;
			}
		}
	}

	public void LeerContenidoElementoE()
	{
		try
		{
			TBCodigoE.Text = Conversions.ToString(DGVEtiquetas.Rows[DGVEtiquetas.CurrentRow.Index].Cells[0].Value);
			CBPerfilE.Text = Conversions.ToString(DGVEtiquetas.Rows[DGVEtiquetas.CurrentRow.Index].Cells[1].Value);
			CBLoteE.Text = Conversions.ToString(DGVEtiquetas.Rows[DGVEtiquetas.CurrentRow.Index].Cells[2].Value);
			TBCBarra.Text = Strings.Mid(DGVEtiquetas.Rows[DGVEtiquetas.CurrentRow.Index].Cells[3].Value.ToString(), 1, 2);
			TBLoteCB.Text = Strings.Mid(DGVEtiquetas.Rows[DGVEtiquetas.CurrentRow.Index].Cells[3].Value.ToString(), 3);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void Habilitar(string puerto)
	{
		try
		{
			SerialPort1.PortName = puerto;
			SerialPort1.Open();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public void DesHabilitar()
	{
		SerialPort1.Close();
	}

	private void BAplicar_Click(object sender, EventArgs e)
	{
		LeerControles();
	}

	private void BCrearP_Click(object sender, EventArgs e)
	{
		procesoP = true;
		DesHabilitarBotonesP();
		nuevoP = true;
		LimpiarTextosP();
		HabilitarTextosP();
		TBNombreP.Focus();
	}

	private void BCrearE_Click(object sender, EventArgs e)
	{
		procesoE = true;
		DesHabilitarBotonesE();
		nuevoE = true;
		LimpiarTextosE();
		HabilitarTextosE();
		CBPerfilE.Focus();
	}

	private void BIngresarR_Click(object sender, EventArgs e)
	{
		if ((Operators.CompareString(CBPerfilS.Text, "", TextCompare: false) == 0) | (Operators.CompareString(CBLoteS.Text, "", TextCompare: false) == 0))
		{
			return;
		}
		LeerControles();
		if (DGVControles.RowCount > 0)
		{
			return;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesgruL WHERE nombre= '" + CBPerfilS.Text + "'", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					int num = 0;
					int num2;
					int num3;
					do
					{
						string text = oleDbDataReader[num + 3].ToString();
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							DGVControles.Rows.Add(Class4.NombreDe("P", text, "compacto"), 1, "", "", true);
							num++;
							num2 = num;
							num3 = 49;
							continue;
						}
						break;
					}
					while (num2 <= num3);
				}
			}
			nuevoC = true;
			GBSel.Enabled = false;
			DGVControles.ReadOnly = false;
			DesHabilitarBotonesR();
			DGVControles.Focus();
		}
	}

	private void BModificarP_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(DGVPerfiles.Rows[DGVPerfiles.CurrentRow.Index].Cells[0].Value, "", TextCompare: false))
			{
				DesHabilitarBotonesP();
				nuevoP = false;
				HabilitarTextosP();
				procesoP = true;
				LeerContenidoElementoP();
				TBNombreP.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BModificarE_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(DGVEtiquetas.Rows[DGVEtiquetas.CurrentRow.Index].Cells[0].Value, "", TextCompare: false))
			{
				DesHabilitarBotonesE();
				nuevoE = false;
				HabilitarTextosE();
				procesoE = true;
				LeerContenidoElementoE();
				CBPerfilE.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BModificarR_Click(object sender, EventArgs e)
	{
		if (!((Operators.CompareString(CBPerfilS.Text, "", TextCompare: false) == 0) | (Operators.CompareString(CBLoteS.Text, "", TextCompare: false) == 0)) && DGVControles.Rows.Count != 0)
		{
			nuevoC = false;
			GBSel.Enabled = false;
			DGVControles.ReadOnly = false;
			DesHabilitarBotonesR();
			DGVControles.Focus();
		}
	}

	private void BAceptarP_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBNombreP.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBNombreP.Focus();
			return;
		}
		if (ExisteNombre(TBNombreP.Text))
		{
			MessageBox.Show("este Nombre ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBNombreP.Focus();
			return;
		}
		int num = 2;
		int num2 = 1;
		string text = "";
		string text2 = "";
		string text3 = "";
		checked
		{
			int num3 = DGVExamenes.RowCount - 1;
			int num4 = 0;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVExamenes.Rows[num4].Cells[2].Value, true, TextCompare: false))
				{
					if (nuevoP)
					{
						text = text + ", codigo" + num2;
						text2 = Conversions.ToString(Operators.AddObject(text2, Operators.ConcatenateObject(Operators.ConcatenateObject(", '", DGVExamenes.Rows[num4].Cells[0].Value), "'")));
					}
					else
					{
						text3 = Conversions.ToString(Operators.AddObject(text3, Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(", codigo" + num2, "= '"), DGVExamenes.Rows[num4].Cells[0].Value), "'")));
					}
					num2++;
				}
				num4++;
			}
			if (num2 == 1)
			{
				MessageBox.Show("no han sido seleccionados exámenes", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				DGVExamenes.Focus();
				return;
			}
			int num7 = num2;
			while (true)
			{
				int num8 = num7;
				int num6 = 50;
				if (num8 > num6)
				{
					break;
				}
				if (nuevoP)
				{
					text = text + ", codigo" + num7;
					text2 += ", ''";
				}
				else
				{
					text3 = text3 + ", codigo" + num7 + "= ''";
				}
				num7++;
			}
			string cmdText;
			if (nuevoP)
			{
				TBCodigoP.Text = Conversions.ToString(SgteCodigoP());
				cmdText = "INSERT INTO examenesgruL (codigo, nombre, habilitado" + text + ") VALUES ('" + TBCodigoP.Text + "', '" + TBNombreP.Text + "', " + Conversions.ToString(num) + text2 + ")";
			}
			else
			{
				cmdText = "UPDATE examenesgruL SET nombre= '" + TBNombreP.Text + "', habilitado= " + Conversions.ToString(num) + text3 + " WHERE codigo= '" + TBCodigoP.Text + "'";
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerPerfiles();
			DesHabilitarTextosP();
			DGVPerfiles.Enabled = true;
			HabilitarBotonesP();
			procesoP = false;
		}
	}

	private void BAceptarE_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBPerfilE.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("el Perfil no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			CBPerfilE.Focus();
			return;
		}
		if (Operators.CompareString(CBLoteE.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("el Lote no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			CBLoteE.Focus();
			return;
		}
		if (Operators.CompareString(TBCBarra.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("el Código de Barra no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCBarra.Focus();
			return;
		}
		if (Operators.CompareString(TBLoteCB.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("el Código de Barra no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBLoteCB.Focus();
			return;
		}
		if (nuevoE)
		{
			TBCodigoE.Text = Conversions.ToString(SgteCodigoE());
			sel = "INSERT INTO controlesgruL (codigo, perfil, nivel, cbarra) VALUES ('" + TBCodigoE.Text + "', '" + CodigoDe(CBPerfilE.Text) + "', '" + TBNivelE.Text + "', '" + TBCBarra.Text + TBLoteCB.Text + "')";
		}
		else
		{
			sel = "UPDATE controlesgruL SET perfil= '" + CodigoDe(CBPerfilE.Text) + "', nivel= '" + TBNivelE.Text + "', cbarra= '" + TBCBarra.Text + TBLoteCB.Text + "' WHERE codigo= '" + TBCodigoE.Text + "'";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		LeerEtiquetas();
		DesHabilitarTextosE();
		DGVEtiquetas.Enabled = true;
		HabilitarBotonesE();
		procesoE = false;
	}

	private void BAceptarR_Click(object sender, EventArgs e)
	{
		checked
		{
			int num = DTPFechaS.Value.Year * 10000 + DTPFechaS.Value.Month * 100 + DTPFechaS.Value.Day;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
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
				int num6 = 1;
				if (Operators.ConditionalCompareObjectEqual(DGVControles.Rows[num3].Cells[4].Value, false, TextCompare: false))
				{
					num6 = 0;
				}
				if (nuevoC)
				{
					sel = "INSERT INTO controlesdetL (fecha, lote, examen, nivel, linea, valor, obs, habilitado) VALUES (";
					sel = Conversions.ToString(Operators.AddObject(sel, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(Conversions.ToString(num) + ", '", CBLoteS.Text), "', '"), Class4.CodigoDe("P", Conversions.ToString(DGVControles.Rows[num3].Cells[0].Value), "compacto")), "', '"), TBNivelS.Text), "', "), DGVControles.Rows[num3].Cells[1].Value), ", '"), DGVControles.Rows[num3].Cells[2].Value), "', '"), DGVControles.Rows[num3].Cells[3].Value), "', "), num6), ")")));
				}
				else
				{
					sel = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE controlesdetL SET valor= '", DGVControles.Rows[num3].Cells[2].Value), "', obs= '"), DGVControles.Rows[num3].Cells[3].Value), "', habilitado= "), num6));
					sel = Conversions.ToString(Operators.AddObject(sel, Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(" WHERE fecha= " + Conversions.ToString(num), " AND lote= '"), CBLoteS.Text), "' AND nivel= '"), TBNivelS.Text), "' AND examen= '"), Class4.CodigoDe("P", Conversions.ToString(DGVControles.Rows[num3].Cells[0].Value), "compacto")), "' AND linea= "), DGVControles.Rows[num3].Cells[1].Value)));
				}
				OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				num3++;
			}
			oleDbConnection.Close();
			LeerControles();
			GBSel.Enabled = true;
			DGVControles.ReadOnly = true;
			HabilitarBotonesR();
		}
	}

	private void BCancelarP_Click(object sender, EventArgs e)
	{
		LeerContenidoElementoP();
		DesHabilitarTextosP();
		DGVPerfiles.Enabled = true;
		HabilitarBotonesP();
		procesoP = false;
	}

	private void BCancelarE_Click(object sender, EventArgs e)
	{
		LeerContenidoElementoE();
		DesHabilitarTextosE();
		DGVEtiquetas.Enabled = true;
		HabilitarBotonesE();
		procesoE = false;
	}

	private void BCancelarR_Click(object sender, EventArgs e)
	{
		LeerControles();
		GBSel.Enabled = true;
		DGVControles.ReadOnly = true;
		HabilitarBotonesR();
	}

	private void BEliminarP_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVPerfiles.Rows[DGVPerfiles.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			procesoP = true;
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM examenesgruL WHERE codigo= '", DGVPerfiles.Rows[DGVPerfiles.CurrentRow.Index].Cells[0].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerPerfiles();
			procesoP = false;
		}
	}

	private void BEliminarE_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("eliminar preparación de etiqueta?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			procesoE = true;
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM controlesgruL WHERE codigo= '", DGVEtiquetas.Rows[DGVEtiquetas.CurrentRow.Index].Cells[0].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerEtiquetas();
			procesoE = false;
		}
	}

	private void BImprimir_Click(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric(TBCBarra.Text))
		{
			return;
		}
		string text = PuertoDe(TBEstacion.Text);
		bool flag = default;
		bool flag2 = default;
		bool flag3 = default;
		bool flag4 = default;
		if (Operators.CompareString(Strings.Mid(text, 1, 1), "C", TextCompare: false) == 0)
		{
			flag = true;
			flag2 = false;
			flag3 = false;
			flag4 = false;
		}
		if (Operators.CompareString(Strings.Mid(text, 1, 1), "L", TextCompare: false) == 0)
		{
			flag = false;
			flag2 = true;
			flag3 = false;
			flag4 = false;
		}
		if (Operators.CompareString(Strings.Mid(text, 1, 1), "R", TextCompare: false) == 0)
		{
			flag = false;
			flag2 = false;
			flag3 = true;
			flag4 = false;
		}
		if (Operators.CompareString(Strings.Mid(text, 1, 1), "\\", TextCompare: false) == 0)
		{
			flag = false;
			flag2 = false;
			flag3 = false;
			flag4 = true;
		}
		if (Operators.CompareString(Strings.Mid(text, 1, 1), "U", TextCompare: false) == 0)
		{
			flag = false;
			flag2 = false;
			flag3 = false;
			flag4 = true;
		}
		if (Operators.CompareString(Strings.Mid(text, 1, 3), "USB", TextCompare: false) == 0)
		{
			text = "LPT" + Strings.Right(text, 1);
		}
		string text2 = default;
		if (Operators.CompareString(Strings.Mid(text, 1, 1), "R", TextCompare: false) == 0)
		{
			text2 = Strings.Mid(text, 2);
		}
		string[] array = new string[11];
		int num = 0;
		array[num] = "N\n";
		checked
		{
			num++;
			string text3 = TBCBarra.Text;
			array[num] = "B" + e_posX[0] + "," + e_posY[0] + ",0,1," + e_expX[0] + "," + e_expX[0] + "," + e_expY[0] + "," + e_rot[0] + ",\"" + text3 + "\"\n";
			num++;
			string text4 = CBPerfilE.Text + " " + CBLoteE.Text;
			array[num] = "A" + e_posX[31] + "," + e_posY[31] + "," + e_rot[31] + ",1," + e_expX[31] + "," + e_expY[31] + ",N,\"" + text4 + "\"\n";
			num++;
			array[num] = "P\n";
			if (flag)
			{
				Habilitar(text);
			}
			object objectValue2 = default;
			if (flag2 | flag4)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Scripting.FileSystemObject"));
				object instance = objectValue;
				object[] array2 = new object[1] { text };
				object[] arguments = array2;
				bool[] array3 = new bool[1] { true };
				object obj = NewLateBinding.LateGet(instance, null, "CreateTextFile", arguments, null, null, array3);
				if (array3[0])
				{
					text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
				}
				objectValue2 = RuntimeHelpers.GetObjectValue(obj);
			}
			string text5 = default;
			string text6 = default;
			if (flag3)
			{
				text5 = "INSERT INTO etiquetasL (";
				text6 = "VALUES (";
			}
			int num2 = num;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (flag)
				{
					SerialPort1.Write(array[num3]);
				}
				else if (flag2)
				{
					object instance2 = objectValue2;
					object[] array2 = new object[1];
					object[] array4 = array2;
					int num6 = num3;
					array4[0] = array[num6];
					object[] array5 = array2;
					object[] arguments2 = array5;
					bool[] array3 = new bool[1] { true };
					NewLateBinding.LateCall(instance2, null, "Writeline", arguments2, null, null, array3, IgnoreReturn: true);
					if (array3[0])
					{
						array[num6] = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[0]), typeof(string));
					}
				}
				else if (flag4)
				{
					object instance3 = objectValue2;
					object[] array2 = new object[1];
					object[] array6 = array2;
					int num6 = num3;
					array6[0] = array[num6];
					object[] array5 = array2;
					object[] arguments3 = array5;
					bool[] array3 = new bool[1] { true };
					NewLateBinding.LateCall(instance3, null, "Writeline", arguments3, null, null, array3, IgnoreReturn: true);
					if (array3[0])
					{
						array[num6] = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[0]), typeof(string));
					}
				}
				else
				{
					text5 = text5 + "cmd" + (num3 + 1) + ", ";
					text6 = text6 + "'" + array[num3] + "', ";
				}
				num3++;
			}
			if (flag3)
			{
				int num7 = num + 1;
				while (true)
				{
					int num8 = num7;
					int num5 = 10;
					if (num8 > num5)
					{
						break;
					}
					text5 = text5 + "cmd" + (num7 + 1) + ", ";
					text6 += "'', ";
					num7++;
				}
				text5 += "n, procedencia) ";
				text6 = text6 + "1, '" + text2 + "')";
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(text5 + text6, oleDbConnection);
				oleDbConnection.Open();
				object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			if (flag)
			{
				DesHabilitar();
			}
			if (flag2 | flag4)
			{
				NewLateBinding.LateCall(objectValue2, null, "Close", new object[0], null, null, null, IgnoreReturn: true);
				object objectValue = null;
				objectValue2 = null;
			}
		}
	}

	private void DGVControles_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if ((e.ColumnIndex == 0) | (e.ColumnIndex == 1) | (e.ColumnIndex == 5))
		{
			e.Cancel = true;
		}
	}

	private void DGVExamenes_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex == 1)
		{
			e.Cancel = true;
		}
	}

	private void DGVPerfiles_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!procesoP)
		{
			LeerContenidoElementoP();
		}
	}

	private void DGVEtiquetas_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!procesoE)
		{
			LeerContenidoElementoE();
		}
	}

	private void CBLoteE_TextChanged(object sender, EventArgs e)
	{
		if ((BAceptarE.Visible && Versioned.IsNumeric(CBLoteE.Text)) ? true : false)
		{
			string left = NivelDe(CBLoteE.Text);
			TBNivelE.Text = left;
			if (Operators.CompareString(left, "Normal", TextCompare: false) == 0)
			{
				TBCBarra.Text = "01";
			}
			if (Operators.CompareString(left, "Patológico", TextCompare: false) == 0)
			{
				TBCBarra.Text = "02";
			}
			if (Operators.CompareString(left, "Patológico Bajo", TextCompare: false) == 0)
			{
				TBCBarra.Text = "02";
			}
			if (Operators.CompareString(left, "Patológico Alto", TextCompare: false) == 0)
			{
				TBCBarra.Text = "03";
			}
			TBLoteCB.Text = Conversions.ToInteger(CBLoteE.Text).ToString("000000");
		}
	}

	private void CBLoteE_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0 && ((BAceptarE.Visible && Versioned.IsNumeric(CBLoteE.Text)) ? true : false))
		{
			string left = NivelDe(CBLoteE.Text);
			TBNivelE.Text = left;
			if (Operators.CompareString(left, "Normal", TextCompare: false) == 0)
			{
				TBCBarra.Text = "01";
			}
			if (Operators.CompareString(left, "Patológico", TextCompare: false) == 0)
			{
				TBCBarra.Text = "02";
			}
			if (Operators.CompareString(left, "Patológico Bajo", TextCompare: false) == 0)
			{
				TBCBarra.Text = "02";
			}
			if (Operators.CompareString(left, "Patológico Alto", TextCompare: false) == 0)
			{
				TBCBarra.Text = "03";
			}
			TBLoteCB.Text = Conversions.ToInteger(CBLoteE.Text).ToString("000000");
		}
	}

	public object SgteCodigoP()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesgruL WHERE habilitado= 2 ORDER BY codigo DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				string text = oleDbDataReader["codigo"].ToString();
				text = text.Substring(2);
				return "PC" + checked(Conversions.ToInteger(text) + 1).ToString("000");
			}
			return "PC001";
		}
	}

	public object SgteCodigoE()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesgruL ORDER BY codigo DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				string text = oleDbDataReader["codigo"].ToString();
				text = text.Substring(2);
				return "EC" + checked(Conversions.ToInteger(text) + 1).ToString("000");
			}
			return "EC001";
		}
	}

	public bool ExisteNombre(string compacto)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM examenesgruL WHERE nombre= '" + compacto + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public string NombreDe(string perfil)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM examenesgruL WHERE codigo= '" + perfil + "'", oleDbConnection);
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

	public string CodigoDe(string perfil)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM examenesgruL WHERE nombre= '" + perfil + "'", oleDbConnection);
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

	public string PuertoDe(string estacion)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT puerto FROM parametroslocL WHERE estacion= '" + estacion + "' AND red= 1", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["puerto"].ToString();
			}
			return string.Empty;
		}
	}

	public string FormatoDe(string estacion)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT formato FROM parametroslocL WHERE estacion= '" + estacion + "' AND red= 1", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToString(Conversions.ToInteger(oleDbDataReader["formato"]));
			}
			return Conversions.ToString(0);
		}
	}

	public string NivelDe(string lote)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nivel FROM controlesdefL WHERE lote= '" + lote + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["nivel"].ToString();
			}
			return string.Empty;
		}
	}
}
