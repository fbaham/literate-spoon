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
public class Ventana_Lotes : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GBSeleccion")]
	private GroupBox _GBSeleccion;

	[AccessedThroughProperty("RBHab")]
	private RadioButton _RBHab;

	[AccessedThroughProperty("RBTod")]
	private RadioButton _RBTod;

	[AccessedThroughProperty("DGVLotes")]
	private DataGridView _DGVLotes;

	[AccessedThroughProperty("GBLote")]
	private GroupBox _GBLote;

	[AccessedThroughProperty("BMed")]
	private Button _BMed;

	[AccessedThroughProperty("BSup")]
	private Button _BSup;

	[AccessedThroughProperty("TBExa")]
	private TextBox _TBExa;

	[AccessedThroughProperty("TBSec")]
	private TextBox _TBSec;

	[AccessedThroughProperty("TBLote")]
	private TextBox _TBLote;

	[AccessedThroughProperty("TBDes")]
	private TextBox _TBDes;

	[AccessedThroughProperty("lblLis")]
	private Label _lblLis;

	[AccessedThroughProperty("TBInf")]
	private TextBox _TBInf;

	[AccessedThroughProperty("chkHab")]
	private CheckBox _chkHab;

	[AccessedThroughProperty("TBMed")]
	private TextBox _TBMed;

	[AccessedThroughProperty("lblTM")]
	private Label _lblTM;

	[AccessedThroughProperty("TBSup")]
	private TextBox _TBSup;

	[AccessedThroughProperty("lblObs")]
	private Label _lblObs;

	[AccessedThroughProperty("lblMdc")]
	private Label _lblMdc;

	[AccessedThroughProperty("lblPvs")]
	private Label _lblPvs;

	[AccessedThroughProperty("lblProg")]
	private Label _lblProg;

	[AccessedThroughProperty("lblProc")]
	private Label _lblProc;

	[AccessedThroughProperty("lblFol")]
	private Label _lblFol;

	[AccessedThroughProperty("lblFec")]
	private Label _lblFec;

	[AccessedThroughProperty("CBExamen")]
	private ComboBox _CBExamen;

	[AccessedThroughProperty("CBSeccion")]
	private ComboBox _CBSeccion;

	[AccessedThroughProperty("BModificar")]
	private Button _BModificar;

	[AccessedThroughProperty("BCrear")]
	private Button _BCrear;

	[AccessedThroughProperty("BLimpiar")]
	private Button _BLimpiar;

	[AccessedThroughProperty("BEliminar")]
	private Button _BEliminar;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("BAplicar")]
	private Button _BAplicar;

	[AccessedThroughProperty("CHNivel")]
	private CheckBox _CHNivel;

	[AccessedThroughProperty("CHSeccion")]
	private CheckBox _CHSeccion;

	[AccessedThroughProperty("CHLote")]
	private CheckBox _CHLote;

	[AccessedThroughProperty("DTPFechaE")]
	private DateTimePicker _DTPFechaE;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBSigla")]
	private TextBox _TBSigla;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("RBLote")]
	private RadioButton _RBLote;

	[AccessedThroughProperty("CBLoteI")]
	private ComboBox _CBLoteI;

	[AccessedThroughProperty("BCancelarG")]
	private Button _BCancelarG;

	[AccessedThroughProperty("BAceptarG")]
	private Button _BAceptarG;

	[AccessedThroughProperty("BModificarG")]
	private Button _BModificarG;

	[AccessedThroughProperty("BCrearG")]
	private Button _BCrearG;

	[AccessedThroughProperty("BEliminarG")]
	private Button _BEliminarG;

	[AccessedThroughProperty("DGVLotesG")]
	private DataGridView _DGVLotesG;

	[AccessedThroughProperty("TBLoteG")]
	private TextBox _TBLoteG;

	[AccessedThroughProperty("GBContenidoG")]
	private GroupBox _GBContenidoG;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("DTPFExpG")]
	private DateTimePicker _DTPFExpG;

	[AccessedThroughProperty("CBNivelG")]
	private ComboBox _CBNivelG;

	[AccessedThroughProperty("CHHabG")]
	private CheckBox _CHHabG;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("CBSeccionG")]
	private ComboBox _CBSeccionG;

	[AccessedThroughProperty("TBSecG")]
	private TextBox _TBSecG;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("LBLotesG")]
	private ListBox _LBLotesG;

	[AccessedThroughProperty("LBExamenesG")]
	private ListBox _LBExamenesG;

	[AccessedThroughProperty("CBNivel")]
	private ComboBox _CBNivel;

	[AccessedThroughProperty("TBNivel")]
	private TextBox _TBNivel;

	[AccessedThroughProperty("TBAlias")]
	private TextBox _TBAlias;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("TBAliasG")]
	private TextBox _TBAliasG;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("BRectificarG")]
	private Button _BRectificarG;

	[AccessedThroughProperty("TBLoteR")]
	private TextBox _TBLoteR;

	private string servidorlab;

	private string sel;

	private string msg;

	private int fila;

	private bool proceso;

	private bool nuevo;

	private bool admin;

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

	internal virtual RadioButton RBHab
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBHab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_RBHab != null)
			{
				_RBHab.CheckedChanged -= RBTodHab_CheckedChanged;
			}
			_RBHab = value;
			if (_RBHab != null)
			{
				_RBHab.CheckedChanged += RBTodHab_CheckedChanged;
			}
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
			if (_RBTod != null)
			{
				_RBTod.CheckedChanged -= RBTodHab_CheckedChanged;
			}
			_RBTod = value;
			if (_RBTod != null)
			{
				_RBTod.CheckedChanged += RBTodHab_CheckedChanged;
			}
		}
	}

	internal virtual DataGridView DGVLotes
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVLotes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVLotes != null)
			{
				_DGVLotes.CellContentClick -= DataGridViewSeleccion_CellContentClick;
				_DGVLotes.CurrentCellChanged -= DGVLotes_CurrentCellChanged;
			}
			_DGVLotes = value;
			if (_DGVLotes != null)
			{
				_DGVLotes.CellContentClick += DataGridViewSeleccion_CellContentClick;
				_DGVLotes.CurrentCellChanged += DGVLotes_CurrentCellChanged;
			}
		}
	}

	internal virtual GroupBox GBLote
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBLote;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBLote = value;
		}
	}

	internal virtual Button BMed
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMed != null)
			{
				_BMed.Click -= BMed_Click;
			}
			_BMed = value;
			if (_BMed != null)
			{
				_BMed.Click += BMed_Click;
			}
		}
	}

	internal virtual Button BSup
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BSup != null)
			{
				_BSup.Click -= BSup_Click;
			}
			_BSup = value;
			if (_BSup != null)
			{
				_BSup.Click += BSup_Click;
			}
		}
	}

	internal virtual TextBox TBExa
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

	internal virtual TextBox TBSec
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSec = value;
		}
	}

	internal virtual TextBox TBLote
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
			if (_TBLote != null)
			{
				_TBLote.TextChanged -= TBLote_TextChanged;
			}
			_TBLote = value;
			if (_TBLote != null)
			{
				_TBLote.TextChanged += TBLote_TextChanged;
			}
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
			if (_TBDes != null)
			{
				_TBDes.KeyPress -= TBDes_KeyPress;
			}
			_TBDes = value;
			if (_TBDes != null)
			{
				_TBDes.KeyPress += TBDes_KeyPress;
			}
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
			if (_TBInf != null)
			{
				_TBInf.KeyPress -= TBInf_KeyPress;
			}
			_TBInf = value;
			if (_TBInf != null)
			{
				_TBInf.KeyPress += TBInf_KeyPress;
			}
		}
	}

	internal virtual CheckBox chkHab
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkHab = value;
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
			if (_TBMed != null)
			{
				_TBMed.KeyPress -= TBMed_KeyPress;
			}
			_TBMed = value;
			if (_TBMed != null)
			{
				_TBMed.KeyPress += TBMed_KeyPress;
			}
		}
	}

	internal virtual Label lblTM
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
			if (_TBSup != null)
			{
				_TBSup.KeyPress -= TBSup_KeyPress;
			}
			_TBSup = value;
			if (_TBSup != null)
			{
				_TBSup.KeyPress += TBSup_KeyPress;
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

	internal virtual Label lblProg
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

	internal virtual Label lblFol
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFol;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFol = value;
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

	internal virtual ComboBox CBSeccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSeccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBSeccion != null)
			{
				_CBSeccion.SelectedValueChanged -= CBSeccion_SelectedValueChanged;
			}
			_CBSeccion = value;
			if (_CBSeccion != null)
			{
				_CBSeccion.SelectedValueChanged += CBSeccion_SelectedValueChanged;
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

	internal virtual CheckBox CHNivel
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHNivel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHNivel = value;
		}
	}

	internal virtual CheckBox CHSeccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSeccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHSeccion = value;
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

	internal virtual DateTimePicker DTPFechaE
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFechaE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFechaE = value;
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

	internal virtual RadioButton RBLote
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBLote;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBLote = value;
		}
	}

	internal virtual ComboBox CBLoteI
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBLoteI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBLoteI != null)
			{
				_CBLoteI.SelectedIndexChanged -= CBLoteI_SelectedIndexChanged;
			}
			_CBLoteI = value;
			if (_CBLoteI != null)
			{
				_CBLoteI.SelectedIndexChanged += CBLoteI_SelectedIndexChanged;
			}
		}
	}

	internal virtual Button BCancelarG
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

	internal virtual Button BAceptarG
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

	internal virtual Button BModificarG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarG != null)
			{
				_BModificarG.Click -= BModificarG_Click;
			}
			_BModificarG = value;
			if (_BModificarG != null)
			{
				_BModificarG.Click += BModificarG_Click;
			}
		}
	}

	internal virtual Button BCrearG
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

	internal virtual Button BEliminarG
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

	internal virtual DataGridView DGVLotesG
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVLotesG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVLotesG != null)
			{
				_DGVLotesG.CellContentClick -= DGVLotesG_CellContentClick;
			}
			_DGVLotesG = value;
			if (_DGVLotesG != null)
			{
				_DGVLotesG.CellContentClick += DGVLotesG_CellContentClick;
			}
		}
	}

	internal virtual TextBox TBLoteG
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

	internal virtual GroupBox GBContenidoG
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

	internal virtual DateTimePicker DTPFExpG
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFExpG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFExpG = value;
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

	internal virtual CheckBox CHHabG
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHHabG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHHabG = value;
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

	internal virtual TextBox TBSecG
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSecG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSecG = value;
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

	internal virtual ListBox LBLotesG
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

	internal virtual ListBox LBExamenesG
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

	internal virtual ComboBox CBNivel
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBNivel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBNivel = value;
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

	internal virtual TextBox TBAlias
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAlias;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAlias = value;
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

	internal virtual TextBox TBAliasG
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAliasG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAliasG = value;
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

	internal virtual Button BRectificarG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRectificarG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRectificarG != null)
			{
				_BRectificarG.Click -= BRectificarG_Click;
			}
			_BRectificarG = value;
			if (_BRectificarG != null)
			{
				_BRectificarG.Click += BRectificarG_Click;
			}
		}
	}

	internal virtual TextBox TBLoteR
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBLoteR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBLoteR = value;
		}
	}

	public Ventana_Lotes()
	{
		Load += Ventana_Lotes_Load;
		KeyUp += VentanaLotes_KeyUp;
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
		this.GBSeleccion = new System.Windows.Forms.GroupBox();
		this.RBLote = new System.Windows.Forms.RadioButton();
		this._CBLoteI = new System.Windows.Forms.ComboBox();
		this._CBLoteI.SelectedIndexChanged += new System.EventHandler(this.CBLoteI_SelectedIndexChanged);
		this._RBHab = new System.Windows.Forms.RadioButton();
		this._RBHab.CheckedChanged += new System.EventHandler(this.RBTodHab_CheckedChanged);
		this._RBTod = new System.Windows.Forms.RadioButton();
		this._RBTod.CheckedChanged += new System.EventHandler(this.RBTodHab_CheckedChanged);
		this._DGVLotes = new System.Windows.Forms.DataGridView();
		this._DGVLotes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridViewSeleccion_CellContentClick);
		this._DGVLotes.CurrentCellChanged += new System.EventHandler(this.DGVLotes_CurrentCellChanged);
		this.GBLote = new System.Windows.Forms.GroupBox();
		this.TBAlias = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.TBSigla = new System.Windows.Forms.TextBox();
		this.DTPFechaE = new System.Windows.Forms.DateTimePicker();
		this.CHNivel = new System.Windows.Forms.CheckBox();
		this.CHSeccion = new System.Windows.Forms.CheckBox();
		this.CHLote = new System.Windows.Forms.CheckBox();
		this.CBExamen = new System.Windows.Forms.ComboBox();
		this._CBSeccion = new System.Windows.Forms.ComboBox();
		this._CBSeccion.SelectedValueChanged += new System.EventHandler(this.CBSeccion_SelectedValueChanged);
		this._BMed = new System.Windows.Forms.Button();
		this._BMed.Click += new System.EventHandler(this.BMed_Click);
		this._BSup = new System.Windows.Forms.Button();
		this._BSup.Click += new System.EventHandler(this.BSup_Click);
		this.CBNivel = new System.Windows.Forms.ComboBox();
		this.TBExa = new System.Windows.Forms.TextBox();
		this.TBSec = new System.Windows.Forms.TextBox();
		this._TBLote = new System.Windows.Forms.TextBox();
		this._TBLote.TextChanged += new System.EventHandler(this.TBLote_TextChanged);
		this._TBDes = new System.Windows.Forms.TextBox();
		this._TBDes.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBDes_KeyPress);
		this.lblLis = new System.Windows.Forms.Label();
		this._TBInf = new System.Windows.Forms.TextBox();
		this._TBInf.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBInf_KeyPress);
		this.chkHab = new System.Windows.Forms.CheckBox();
		this._TBMed = new System.Windows.Forms.TextBox();
		this._TBMed.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBMed_KeyPress);
		this.lblTM = new System.Windows.Forms.Label();
		this._TBSup = new System.Windows.Forms.TextBox();
		this._TBSup.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBSup_KeyPress);
		this.lblObs = new System.Windows.Forms.Label();
		this.lblMdc = new System.Windows.Forms.Label();
		this.lblPvs = new System.Windows.Forms.Label();
		this.lblProg = new System.Windows.Forms.Label();
		this.lblProc = new System.Windows.Forms.Label();
		this.lblFol = new System.Windows.Forms.Label();
		this.lblFec = new System.Windows.Forms.Label();
		this.TBNivel = new System.Windows.Forms.TextBox();
		this._BModificar = new System.Windows.Forms.Button();
		this._BModificar.Click += new System.EventHandler(this.BModificar_Click);
		this._BCrear = new System.Windows.Forms.Button();
		this._BCrear.Click += new System.EventHandler(this.BCrear_Click);
		this._BLimpiar = new System.Windows.Forms.Button();
		this._BLimpiar.Click += new System.EventHandler(this.BLimpiar_Click);
		this._BEliminar = new System.Windows.Forms.Button();
		this._BEliminar.Click += new System.EventHandler(this.BEliminar_Click);
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this._BAplicar = new System.Windows.Forms.Button();
		this._BAplicar.Click += new System.EventHandler(this.BAplicar_Click);
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.TBLoteR = new System.Windows.Forms.TextBox();
		this._BRectificarG = new System.Windows.Forms.Button();
		this._BRectificarG.Click += new System.EventHandler(this.BRectificarG_Click);
		this._LBExamenesG = new System.Windows.Forms.ListBox();
		this._LBExamenesG.LostFocus += new System.EventHandler(this.LBExamenesG_LostFocus);
		this._LBExamenesG.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LBExamenesG_KeyPress);
		this._LBExamenesG.Click += new System.EventHandler(this.LBExamenesG_Click);
		this.Label6 = new System.Windows.Forms.Label();
		this._LBLotesG = new System.Windows.Forms.ListBox();
		this._LBLotesG.Click += new System.EventHandler(this.LBLotesG_Click);
		this._LBLotesG.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LBLotesG_KeyPress);
		this.GBContenidoG = new System.Windows.Forms.GroupBox();
		this.TBAliasG = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.CBSeccionG = new System.Windows.Forms.ComboBox();
		this.TBSecG = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBLoteG = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.DTPFExpG = new System.Windows.Forms.DateTimePicker();
		this.CBNivelG = new System.Windows.Forms.ComboBox();
		this.CHHabG = new System.Windows.Forms.CheckBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this._BCancelarG = new System.Windows.Forms.Button();
		this._BCancelarG.Click += new System.EventHandler(this.BCancelarG_Click);
		this._BAceptarG = new System.Windows.Forms.Button();
		this._BAceptarG.Click += new System.EventHandler(this.BAceptarG_Click);
		this._BModificarG = new System.Windows.Forms.Button();
		this._BModificarG.Click += new System.EventHandler(this.BModificarG_Click);
		this._BCrearG = new System.Windows.Forms.Button();
		this._BCrearG.Click += new System.EventHandler(this.BCrearG_Click);
		this._BEliminarG = new System.Windows.Forms.Button();
		this._BEliminarG.Click += new System.EventHandler(this.BEliminarG_Click);
		this._DGVLotesG = new System.Windows.Forms.DataGridView();
		this._DGVLotesG.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVLotesG_CellContentClick);
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.GBSeleccion.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVLotes).BeginInit();
		this.GBLote.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GBContenidoG.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVLotesG).BeginInit();
		this.TabPage2.SuspendLayout();
		this.SuspendLayout();
		this.GBSeleccion.BackColor = System.Drawing.Color.Transparent;
		this.GBSeleccion.Controls.Add(this.RBLote);
		this.GBSeleccion.Controls.Add(this._CBLoteI);
		this.GBSeleccion.Controls.Add(this._RBHab);
		this.GBSeleccion.Controls.Add(this._RBTod);
		System.Windows.Forms.GroupBox gBSeleccion = this.GBSeleccion;
		System.Drawing.Point location = new System.Drawing.Point(77, 45);
		gBSeleccion.Location = location;
		this.GBSeleccion.Name = "GBSeleccion";
		System.Windows.Forms.GroupBox gBSeleccion2 = this.GBSeleccion;
		System.Drawing.Size size = new System.Drawing.Size(201, 105);
		gBSeleccion2.Size = size;
		this.GBSeleccion.TabIndex = 72;
		this.GBSeleccion.TabStop = false;
		this.GBSeleccion.Text = "Selección";
		this.RBLote.AutoSize = true;
		System.Windows.Forms.RadioButton rBLote = this.RBLote;
		location = new System.Drawing.Point(32, 52);
		rBLote.Location = location;
		this.RBLote.Name = "RBLote";
		System.Windows.Forms.RadioButton rBLote2 = this.RBLote;
		size = new System.Drawing.Size(49, 17);
		rBLote2.Size = size;
		this.RBLote.TabIndex = 83;
		this.RBLote.Text = "Lote";
		this.RBLote.UseVisualStyleBackColor = true;
		this._CBLoteI.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBLoteI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBLoteI.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBLoteI = this._CBLoteI;
		location = new System.Drawing.Point(52, 72);
		cBLoteI.Location = location;
		this._CBLoteI.Name = "CBLoteI";
		System.Windows.Forms.ComboBox cBLoteI2 = this._CBLoteI;
		size = new System.Drawing.Size(123, 21);
		cBLoteI2.Size = size;
		this._CBLoteI.TabIndex = 82;
		this._RBHab.AutoSize = true;
		System.Windows.Forms.RadioButton rBHab = this._RBHab;
		location = new System.Drawing.Point(32, 34);
		rBHab.Location = location;
		this._RBHab.Name = "RBHab";
		System.Windows.Forms.RadioButton rBHab2 = this._RBHab;
		size = new System.Drawing.Size(87, 17);
		rBHab2.Size = size;
		this._RBHab.TabIndex = 2;
		this._RBHab.Text = "Habilitados";
		this._RBHab.UseVisualStyleBackColor = true;
		this._RBTod.AutoSize = true;
		this._RBTod.Checked = true;
		System.Windows.Forms.RadioButton rBTod = this._RBTod;
		location = new System.Drawing.Point(32, 16);
		rBTod.Location = location;
		this._RBTod.Name = "RBTod";
		System.Windows.Forms.RadioButton rBTod2 = this._RBTod;
		size = new System.Drawing.Size(58, 17);
		rBTod2.Size = size;
		this._RBTod.TabIndex = 0;
		this._RBTod.TabStop = true;
		this._RBTod.Text = "Todos";
		this._RBTod.UseVisualStyleBackColor = true;
		this._DGVLotes.AllowUserToAddRows = false;
		this._DGVLotes.AllowUserToDeleteRows = false;
		this._DGVLotes.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVLotes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVLotes = this._DGVLotes;
		location = new System.Drawing.Point(54, 253);
		dGVLotes.Location = location;
		this._DGVLotes.MultiSelect = false;
		this._DGVLotes.Name = "DGVLotes";
		this._DGVLotes.ReadOnly = true;
		this._DGVLotes.RowHeadersWidth = 24;
		this._DGVLotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVLotes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVLotes2 = this._DGVLotes;
		size = new System.Drawing.Size(680, 268);
		dGVLotes2.Size = size;
		this._DGVLotes.TabIndex = 71;
		this.GBLote.BackColor = System.Drawing.Color.Transparent;
		this.GBLote.Controls.Add(this.TBAlias);
		this.GBLote.Controls.Add(this.Label8);
		this.GBLote.Controls.Add(this.Label1);
		this.GBLote.Controls.Add(this.TBSigla);
		this.GBLote.Controls.Add(this.DTPFechaE);
		this.GBLote.Controls.Add(this.CHNivel);
		this.GBLote.Controls.Add(this.CHSeccion);
		this.GBLote.Controls.Add(this.CHLote);
		this.GBLote.Controls.Add(this.CBExamen);
		this.GBLote.Controls.Add(this._CBSeccion);
		this.GBLote.Controls.Add(this._BMed);
		this.GBLote.Controls.Add(this._BSup);
		this.GBLote.Controls.Add(this.CBNivel);
		this.GBLote.Controls.Add(this.TBExa);
		this.GBLote.Controls.Add(this.TBSec);
		this.GBLote.Controls.Add(this._TBLote);
		this.GBLote.Controls.Add(this._TBDes);
		this.GBLote.Controls.Add(this.lblLis);
		this.GBLote.Controls.Add(this._TBInf);
		this.GBLote.Controls.Add(this.chkHab);
		this.GBLote.Controls.Add(this._TBMed);
		this.GBLote.Controls.Add(this.lblTM);
		this.GBLote.Controls.Add(this._TBSup);
		this.GBLote.Controls.Add(this.lblObs);
		this.GBLote.Controls.Add(this.lblMdc);
		this.GBLote.Controls.Add(this.lblPvs);
		this.GBLote.Controls.Add(this.lblProg);
		this.GBLote.Controls.Add(this.lblProc);
		this.GBLote.Controls.Add(this.lblFol);
		this.GBLote.Controls.Add(this.lblFec);
		this.GBLote.Controls.Add(this.TBNivel);
		this.GBLote.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox gBLote = this.GBLote;
		location = new System.Drawing.Point(402, 18);
		gBLote.Location = location;
		this.GBLote.Name = "GBLote";
		System.Windows.Forms.GroupBox gBLote2 = this.GBLote;
		size = new System.Drawing.Size(422, 219);
		gBLote2.Size = size;
		this.GBLote.TabIndex = 70;
		this.GBLote.TabStop = false;
		this.GBLote.Text = "Definición";
		this.TBAlias.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAlias = this.TBAlias;
		location = new System.Drawing.Point(274, 21);
		tBAlias.Location = location;
		this.TBAlias.MaxLength = 25;
		this.TBAlias.Name = "TBAlias";
		System.Windows.Forms.TextBox tBAlias2 = this.TBAlias;
		size = new System.Drawing.Size(133, 23);
		tBAlias2.Size = size;
		this.TBAlias.TabIndex = 185;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label = this.Label8;
		location = new System.Drawing.Point(238, 26);
		label.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label2 = this.Label8;
		size = new System.Drawing.Size(34, 13);
		label2.Size = size;
		this.Label8.TabIndex = 184;
		this.Label8.Text = "Alias";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(327, 60);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(53, 13);
		label4.Size = size;
		this.Label1.TabIndex = 172;
		this.Label1.Text = "Posición";
		this.TBSigla.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSigla = this.TBSigla;
		location = new System.Drawing.Point(321, 75);
		tBSigla.Location = location;
		this.TBSigla.MaxLength = 5;
		this.TBSigla.Name = "TBSigla";
		System.Windows.Forms.TextBox tBSigla2 = this.TBSigla;
		size = new System.Drawing.Size(65, 23);
		tBSigla2.Size = size;
		this.TBSigla.TabIndex = 171;
		this.TBSigla.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.DTPFechaE.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaE = this.DTPFechaE;
		location = new System.Drawing.Point(99, 129);
		dTPFechaE.Location = location;
		this.DTPFechaE.Name = "DTPFechaE";
		System.Windows.Forms.DateTimePicker dTPFechaE2 = this.DTPFechaE;
		size = new System.Drawing.Size(105, 21);
		dTPFechaE2.Size = size;
		this.DTPFechaE.TabIndex = 170;
		this.CHNivel.AutoSize = true;
		System.Windows.Forms.CheckBox cHNivel = this.CHNivel;
		location = new System.Drawing.Point(78, 106);
		cHNivel.Location = location;
		this.CHNivel.Name = "CHNivel";
		System.Windows.Forms.CheckBox cHNivel2 = this.CHNivel;
		size = new System.Drawing.Size(15, 14);
		cHNivel2.Size = size;
		this.CHNivel.TabIndex = 169;
		this.CHNivel.UseVisualStyleBackColor = true;
		this.CHSeccion.AutoSize = true;
		System.Windows.Forms.CheckBox cHSeccion = this.CHSeccion;
		location = new System.Drawing.Point(78, 53);
		cHSeccion.Location = location;
		this.CHSeccion.Name = "CHSeccion";
		System.Windows.Forms.CheckBox cHSeccion2 = this.CHSeccion;
		size = new System.Drawing.Size(15, 14);
		cHSeccion2.Size = size;
		this.CHSeccion.TabIndex = 168;
		this.CHSeccion.UseVisualStyleBackColor = true;
		this.CHLote.AutoSize = true;
		System.Windows.Forms.CheckBox cHLote = this.CHLote;
		location = new System.Drawing.Point(78, 27);
		cHLote.Location = location;
		this.CHLote.Name = "CHLote";
		System.Windows.Forms.CheckBox cHLote2 = this.CHLote;
		size = new System.Drawing.Size(15, 14);
		cHLote2.Size = size;
		this.CHLote.TabIndex = 167;
		this.CHLote.UseVisualStyleBackColor = true;
		this.CBExamen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBExamen.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBExamen = this.CBExamen;
		location = new System.Drawing.Point(99, 76);
		cBExamen.Location = location;
		this.CBExamen.Name = "CBExamen";
		System.Windows.Forms.ComboBox cBExamen2 = this.CBExamen;
		size = new System.Drawing.Size(216, 21);
		cBExamen2.Size = size;
		this.CBExamen.TabIndex = 94;
		this._CBSeccion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBSeccion.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBSeccion = this._CBSeccion;
		location = new System.Drawing.Point(99, 49);
		cBSeccion.Location = location;
		this._CBSeccion.Name = "CBSeccion";
		System.Windows.Forms.ComboBox cBSeccion2 = this._CBSeccion;
		size = new System.Drawing.Size(133, 21);
		cBSeccion2.Size = size;
		this._CBSeccion.TabIndex = 93;
		this._BMed.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMed = this._BMed;
		location = new System.Drawing.Point(186, 180);
		bMed.Location = location;
		this._BMed.Name = "BMed";
		System.Windows.Forms.Button bMed2 = this._BMed;
		size = new System.Drawing.Size(18, 24);
		bMed2.Size = size;
		this._BMed.TabIndex = 61;
		this._BMed.Text = "!";
		this._BMed.UseVisualStyleBackColor = true;
		this._BSup.Font = new System.Drawing.Font("Microsoft Sans Serif", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bSup = this._BSup;
		location = new System.Drawing.Point(389, 153);
		bSup.Location = location;
		this._BSup.Name = "BSup";
		System.Windows.Forms.Button bSup2 = this._BSup;
		size = new System.Drawing.Size(18, 24);
		bSup2.Size = size;
		this._BSup.TabIndex = 60;
		this._BSup.Text = "!";
		this._BSup.UseVisualStyleBackColor = true;
		this.CBNivel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBNivel.FormattingEnabled = true;
		this.CBNivel.Items.AddRange(new object[9] { "", "Normal", "Patológico", "Patológico Alto", "Patológico Bajo", "Positivo (+)", "Negativo (-)", "Reactivo", "No Reactivo" });
		System.Windows.Forms.ComboBox cBNivel = this.CBNivel;
		location = new System.Drawing.Point(99, 102);
		cBNivel.Location = location;
		this.CBNivel.Name = "CBNivel";
		System.Windows.Forms.ComboBox cBNivel2 = this.CBNivel;
		size = new System.Drawing.Size(133, 21);
		cBNivel2.Size = size;
		this.CBNivel.TabIndex = 59;
		this.TBExa.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBExa = this.TBExa;
		location = new System.Drawing.Point(99, 75);
		tBExa.Location = location;
		this.TBExa.MaxLength = 50;
		this.TBExa.Name = "TBExa";
		this.TBExa.ReadOnly = true;
		System.Windows.Forms.TextBox tBExa2 = this.TBExa;
		size = new System.Drawing.Size(216, 23);
		tBExa2.Size = size;
		this.TBExa.TabIndex = 57;
		this.TBSec.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSec = this.TBSec;
		location = new System.Drawing.Point(99, 48);
		tBSec.Location = location;
		this.TBSec.MaxLength = 50;
		this.TBSec.Name = "TBSec";
		this.TBSec.ReadOnly = true;
		System.Windows.Forms.TextBox tBSec2 = this.TBSec;
		size = new System.Drawing.Size(133, 23);
		tBSec2.Size = size;
		this.TBSec.TabIndex = 56;
		this._TBLote.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBLote = this._TBLote;
		location = new System.Drawing.Point(99, 21);
		tBLote.Location = location;
		this._TBLote.MaxLength = 50;
		this._TBLote.Name = "TBLote";
		System.Windows.Forms.TextBox tBLote2 = this._TBLote;
		size = new System.Drawing.Size(133, 23);
		tBLote2.Size = size;
		this._TBLote.TabIndex = 55;
		this._TBDes.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDes = this._TBDes;
		location = new System.Drawing.Point(301, 180);
		tBDes.Location = location;
		this._TBDes.MaxLength = 10;
		this._TBDes.Name = "TBDes";
		System.Windows.Forms.TextBox tBDes2 = this._TBDes;
		size = new System.Drawing.Size(85, 23);
		tBDes2.Size = size;
		this._TBDes.TabIndex = 54;
		this.lblLis.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblLis;
		location = new System.Drawing.Point(218, 185);
		label5.Location = location;
		this.lblLis.Name = "lblLis";
		System.Windows.Forms.Label label6 = this.lblLis;
		size = new System.Drawing.Size(69, 13);
		label6.Size = size;
		this.lblLis.TabIndex = 53;
		this.lblLis.Text = "Desviación";
		this._TBInf.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBInf = this._TBInf;
		location = new System.Drawing.Point(99, 154);
		tBInf.Location = location;
		this._TBInf.MaxLength = 10;
		this._TBInf.Name = "TBInf";
		System.Windows.Forms.TextBox tBInf2 = this._TBInf;
		size = new System.Drawing.Size(85, 23);
		tBInf2.Size = size;
		this._TBInf.TabIndex = 48;
		this.chkHab.AutoSize = true;
		this.chkHab.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkHab;
		location = new System.Drawing.Point(305, 105);
		checkBox.Location = location;
		this.chkHab.Name = "chkHab";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHab;
		size = new System.Drawing.Size(81, 17);
		checkBox2.Size = size;
		this.chkHab.TabIndex = 44;
		this.chkHab.Text = "habilitado";
		this.chkHab.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.chkHab.UseVisualStyleBackColor = true;
		this._TBMed.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBMed = this._TBMed;
		location = new System.Drawing.Point(99, 181);
		tBMed.Location = location;
		this._TBMed.MaxLength = 10;
		this._TBMed.Name = "TBMed";
		System.Windows.Forms.TextBox tBMed2 = this._TBMed;
		size = new System.Drawing.Size(85, 23);
		tBMed2.Size = size;
		this._TBMed.TabIndex = 43;
		this.lblTM.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblTM;
		location = new System.Drawing.Point(16, 185);
		label7.Location = location;
		this.lblTM.Name = "lblTM";
		System.Windows.Forms.Label label8 = this.lblTM;
		size = new System.Drawing.Size(40, 13);
		label8.Size = size;
		this.lblTM.TabIndex = 42;
		this.lblTM.Text = "Media";
		this._TBSup.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSup = this._TBSup;
		location = new System.Drawing.Point(301, 154);
		tBSup.Location = location;
		this._TBSup.MaxLength = 10;
		this._TBSup.Name = "TBSup";
		System.Windows.Forms.TextBox tBSup2 = this._TBSup;
		size = new System.Drawing.Size(85, 23);
		tBSup2.Size = size;
		this._TBSup.TabIndex = 29;
		this.lblObs.AutoSize = true;
		System.Windows.Forms.Label label9 = this.lblObs;
		location = new System.Drawing.Point(218, 157);
		label9.Location = location;
		this.lblObs.Name = "lblObs";
		System.Windows.Forms.Label label10 = this.lblObs;
		size = new System.Drawing.Size(71, 13);
		label10.Size = size;
		this.lblObs.TabIndex = 24;
		this.lblObs.Text = "Límite Sup.";
		this.lblMdc.AutoSize = true;
		System.Windows.Forms.Label label11 = this.lblMdc;
		location = new System.Drawing.Point(16, 158);
		label11.Location = location;
		this.lblMdc.Name = "lblMdc";
		System.Windows.Forms.Label label12 = this.lblMdc;
		size = new System.Drawing.Size(64, 13);
		label12.Size = size;
		this.lblMdc.TabIndex = 23;
		this.lblMdc.Text = "Límite Inf.";
		this.lblPvs.AutoSize = true;
		System.Windows.Forms.Label label13 = this.lblPvs;
		location = new System.Drawing.Point(16, 132);
		label13.Location = location;
		this.lblPvs.Name = "lblPvs";
		System.Windows.Forms.Label label14 = this.lblPvs;
		size = new System.Drawing.Size(69, 13);
		label14.Size = size;
		this.lblPvs.TabIndex = 22;
		this.lblPvs.Text = "Fecha Exp.";
		this.lblProg.AutoSize = true;
		System.Windows.Forms.Label label15 = this.lblProg;
		location = new System.Drawing.Point(16, 106);
		label15.Location = location;
		this.lblProg.Name = "lblProg";
		System.Windows.Forms.Label label16 = this.lblProg;
		size = new System.Drawing.Size(35, 13);
		label16.Size = size;
		this.lblProg.TabIndex = 21;
		this.lblProg.Text = "Nivel";
		this.lblProc.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblProc;
		location = new System.Drawing.Point(16, 79);
		label17.Location = location;
		this.lblProc.Name = "lblProc";
		System.Windows.Forms.Label label18 = this.lblProc;
		size = new System.Drawing.Size(53, 13);
		label18.Size = size;
		this.lblProc.TabIndex = 20;
		this.lblProc.Text = "Examen";
		this.lblFol.AutoSize = true;
		System.Windows.Forms.Label label19 = this.lblFol;
		location = new System.Drawing.Point(16, 52);
		label19.Location = location;
		this.lblFol.Name = "lblFol";
		System.Windows.Forms.Label label20 = this.lblFol;
		size = new System.Drawing.Size(51, 13);
		label20.Size = size;
		this.lblFol.TabIndex = 19;
		this.lblFol.Text = "Sección";
		this.lblFec.AutoSize = true;
		System.Windows.Forms.Label label21 = this.lblFec;
		location = new System.Drawing.Point(16, 27);
		label21.Location = location;
		this.lblFec.Name = "lblFec";
		System.Windows.Forms.Label label22 = this.lblFec;
		size = new System.Drawing.Size(49, 13);
		label22.Size = size;
		this.lblFec.TabIndex = 0;
		this.lblFec.Text = "N° Lote";
		this.TBNivel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNivel = this.TBNivel;
		location = new System.Drawing.Point(99, 101);
		tBNivel.Location = location;
		this.TBNivel.MaxLength = 50;
		this.TBNivel.Name = "TBNivel";
		this.TBNivel.ReadOnly = true;
		System.Windows.Forms.TextBox tBNivel2 = this.TBNivel;
		size = new System.Drawing.Size(133, 23);
		tBNivel2.Size = size;
		this.TBNivel.TabIndex = 173;
		System.Windows.Forms.Button bModificar = this._BModificar;
		location = new System.Drawing.Point(126, 527);
		bModificar.Location = location;
		this._BModificar.Name = "BModificar";
		System.Windows.Forms.Button bModificar2 = this._BModificar;
		size = new System.Drawing.Size(67, 24);
		bModificar2.Size = size;
		this._BModificar.TabIndex = 79;
		this._BModificar.Text = "Modificar";
		this._BModificar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCrear = this._BCrear;
		location = new System.Drawing.Point(53, 527);
		bCrear.Location = location;
		this._BCrear.Name = "BCrear";
		System.Windows.Forms.Button bCrear2 = this._BCrear;
		size = new System.Drawing.Size(67, 24);
		bCrear2.Size = size;
		this._BCrear.TabIndex = 78;
		this._BCrear.Text = "Crear";
		this._BCrear.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bLimpiar = this._BLimpiar;
		location = new System.Drawing.Point(272, 527);
		bLimpiar.Location = location;
		this._BLimpiar.Name = "BLimpiar";
		System.Windows.Forms.Button bLimpiar2 = this._BLimpiar;
		size = new System.Drawing.Size(67, 24);
		bLimpiar2.Size = size;
		this._BLimpiar.TabIndex = 81;
		this._BLimpiar.Text = "Limpiar";
		this._BLimpiar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminar = this._BEliminar;
		location = new System.Drawing.Point(199, 527);
		bEliminar.Location = location;
		this._BEliminar.Name = "BEliminar";
		System.Windows.Forms.Button bEliminar2 = this._BEliminar;
		size = new System.Drawing.Size(67, 24);
		bEliminar2.Size = size;
		this._BEliminar.TabIndex = 80;
		this._BEliminar.Text = "Eliminar";
		this._BEliminar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(420, 527);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(67, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 77;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		this._BCancelar.Visible = false;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(343, 527);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(67, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 76;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._BAceptar.Visible = false;
		System.Windows.Forms.Button bAplicar = this._BAplicar;
		location = new System.Drawing.Point(147, 156);
		bAplicar.Location = location;
		this._BAplicar.Name = "BAplicar";
		System.Windows.Forms.Button bAplicar2 = this._BAplicar;
		size = new System.Drawing.Size(67, 24);
		bAplicar2.Size = size;
		this._BAplicar.TabIndex = 79;
		this._BAplicar.Text = "Aplicar";
		this._BAplicar.UseVisualStyleBackColor = true;
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(12, 12);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(859, 587);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 190;
		this.TabPage1.Controls.Add(this.TBLoteR);
		this.TabPage1.Controls.Add(this._BRectificarG);
		this.TabPage1.Controls.Add(this._LBExamenesG);
		this.TabPage1.Controls.Add(this.Label6);
		this.TabPage1.Controls.Add(this._LBLotesG);
		this.TabPage1.Controls.Add(this.GBContenidoG);
		this.TabPage1.Controls.Add(this._BCancelarG);
		this.TabPage1.Controls.Add(this._BAceptarG);
		this.TabPage1.Controls.Add(this._BModificarG);
		this.TabPage1.Controls.Add(this._BCrearG);
		this.TabPage1.Controls.Add(this._BEliminarG);
		this.TabPage1.Controls.Add(this._DGVLotesG);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(851, 561);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Grupal";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.TBLoteR.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBLoteR = this.TBLoteR;
		location = new System.Drawing.Point(158, 528);
		tBLoteR.Location = location;
		this.TBLoteR.MaxLength = 50;
		this.TBLoteR.Name = "TBLoteR";
		System.Windows.Forms.TextBox tBLoteR2 = this.TBLoteR;
		size = new System.Drawing.Size(133, 23);
		tBLoteR2.Size = size;
		this.TBLoteR.TabIndex = 185;
		System.Windows.Forms.Button bRectificarG = this._BRectificarG;
		location = new System.Drawing.Point(51, 527);
		bRectificarG.Location = location;
		this._BRectificarG.Name = "BRectificarG";
		System.Windows.Forms.Button bRectificarG2 = this._BRectificarG;
		size = new System.Drawing.Size(69, 24);
		bRectificarG2.Size = size;
		this._BRectificarG.TabIndex = 184;
		this._BRectificarG.Text = "Rectificar";
		this._BRectificarG.UseVisualStyleBackColor = true;
		this._LBExamenesG.FormattingEnabled = true;
		System.Windows.Forms.ListBox lBExamenesG = this._LBExamenesG;
		location = new System.Drawing.Point(343, 109);
		lBExamenesG.Location = location;
		this._LBExamenesG.Name = "LBExamenesG";
		System.Windows.Forms.ListBox lBExamenesG2 = this._LBExamenesG;
		size = new System.Drawing.Size(185, 407);
		lBExamenesG2.Size = size;
		this._LBExamenesG.TabIndex = 183;
		this._LBExamenesG.Visible = false;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label6;
		location = new System.Drawing.Point(65, 87);
		label23.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label24 = this.Label6;
		size = new System.Drawing.Size(37, 13);
		label24.Size = size;
		this.Label6.TabIndex = 182;
		this.Label6.Text = "Lotes";
		this._LBLotesG.FormattingEnabled = true;
		System.Windows.Forms.ListBox lBLotesG = this._LBLotesG;
		location = new System.Drawing.Point(27, 102);
		lBLotesG.Location = location;
		this._LBLotesG.Name = "LBLotesG";
		System.Windows.Forms.ListBox lBLotesG2 = this._LBLotesG;
		size = new System.Drawing.Size(115, 329);
		lBLotesG2.Size = size;
		this._LBLotesG.TabIndex = 182;
		this.GBContenidoG.Controls.Add(this.TBAliasG);
		this.GBContenidoG.Controls.Add(this.Label7);
		this.GBContenidoG.Controls.Add(this.CBSeccionG);
		this.GBContenidoG.Controls.Add(this.TBSecG);
		this.GBContenidoG.Controls.Add(this.Label5);
		this.GBContenidoG.Controls.Add(this.TBLoteG);
		this.GBContenidoG.Controls.Add(this.Label4);
		this.GBContenidoG.Controls.Add(this.DTPFExpG);
		this.GBContenidoG.Controls.Add(this.CBNivelG);
		this.GBContenidoG.Controls.Add(this.CHHabG);
		this.GBContenidoG.Controls.Add(this.Label2);
		this.GBContenidoG.Controls.Add(this.Label3);
		this.GBContenidoG.Enabled = false;
		System.Windows.Forms.GroupBox gBContenidoG = this.GBContenidoG;
		location = new System.Drawing.Point(158, 15);
		gBContenidoG.Location = location;
		this.GBContenidoG.Name = "GBContenidoG";
		System.Windows.Forms.GroupBox gBContenidoG2 = this.GBContenidoG;
		size = new System.Drawing.Size(656, 77);
		gBContenidoG2.Size = size;
		this.GBContenidoG.TabIndex = 86;
		this.GBContenidoG.TabStop = false;
		this.TBAliasG.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAliasG = this.TBAliasG;
		location = new System.Drawing.Point(281, 16);
		tBAliasG.Location = location;
		this.TBAliasG.MaxLength = 25;
		this.TBAliasG.Name = "TBAliasG";
		System.Windows.Forms.TextBox tBAliasG2 = this.TBAliasG;
		size = new System.Drawing.Size(133, 23);
		tBAliasG2.Size = size;
		this.TBAliasG.TabIndex = 183;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label7;
		location = new System.Drawing.Point(241, 20);
		label25.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label26 = this.Label7;
		size = new System.Drawing.Size(34, 13);
		label26.Size = size;
		this.Label7.TabIndex = 182;
		this.Label7.Text = "Alias";
		this.CBSeccionG.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSeccionG.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBSeccionG = this.CBSeccionG;
		location = new System.Drawing.Point(75, 46);
		cBSeccionG.Location = location;
		this.CBSeccionG.Name = "CBSeccionG";
		System.Windows.Forms.ComboBox cBSeccionG2 = this.CBSeccionG;
		size = new System.Drawing.Size(131, 21);
		cBSeccionG2.Size = size;
		this.CBSeccionG.TabIndex = 181;
		this.TBSecG.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSecG = this.TBSecG;
		location = new System.Drawing.Point(74, 45);
		tBSecG.Location = location;
		this.TBSecG.MaxLength = 50;
		this.TBSecG.Name = "TBSecG";
		this.TBSecG.ReadOnly = true;
		System.Windows.Forms.TextBox tBSecG2 = this.TBSecG;
		size = new System.Drawing.Size(133, 23);
		tBSecG2.Size = size;
		this.TBSecG.TabIndex = 180;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label5;
		location = new System.Drawing.Point(16, 49);
		label27.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label28 = this.Label5;
		size = new System.Drawing.Size(51, 13);
		label28.Size = size;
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
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label4;
		location = new System.Drawing.Point(16, 20);
		label29.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label30 = this.Label4;
		size = new System.Drawing.Size(49, 13);
		label30.Size = size;
		this.Label4.TabIndex = 177;
		this.Label4.Text = "N° Lote";
		this.DTPFExpG.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFExpG = this.DTPFExpG;
		location = new System.Drawing.Point(516, 46);
		dTPFExpG.Location = location;
		this.DTPFExpG.Name = "DTPFExpG";
		System.Windows.Forms.DateTimePicker dTPFExpG2 = this.DTPFExpG;
		size = new System.Drawing.Size(105, 21);
		dTPFExpG2.Size = size;
		this.DTPFExpG.TabIndex = 176;
		this.CBNivelG.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBNivelG.FormattingEnabled = true;
		this.CBNivelG.Items.AddRange(new object[9] { "", "Normal", "Patológico", "Patológico Alto", "Patológico Bajo", "Positivo (+)", "Negativo (-)", "Reactivo", "No Reactivo" });
		System.Windows.Forms.ComboBox cBNivelG = this.CBNivelG;
		location = new System.Drawing.Point(282, 46);
		cBNivelG.Location = location;
		this.CBNivelG.Name = "CBNivelG";
		System.Windows.Forms.ComboBox cBNivelG2 = this.CBNivelG;
		size = new System.Drawing.Size(133, 21);
		cBNivelG2.Size = size;
		this.CBNivelG.TabIndex = 174;
		this.CHHabG.AutoSize = true;
		this.CHHabG.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHHabG = this.CHHabG;
		location = new System.Drawing.Point(542, 20);
		cHHabG.Location = location;
		this.CHHabG.Name = "CHHabG";
		System.Windows.Forms.CheckBox cHHabG2 = this.CHHabG;
		size = new System.Drawing.Size(81, 17);
		cHHabG2.Size = size;
		this.CHHabG.TabIndex = 173;
		this.CHHabG.Text = "habilitado";
		this.CHHabG.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.CHHabG.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label2;
		location = new System.Drawing.Point(444, 50);
		label31.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label32 = this.Label2;
		size = new System.Drawing.Size(69, 13);
		label32.Size = size;
		this.Label2.TabIndex = 172;
		this.Label2.Text = "Fecha Exp.";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label3;
		location = new System.Drawing.Point(241, 50);
		label33.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label34 = this.Label3;
		size = new System.Drawing.Size(35, 13);
		label34.Size = size;
		this.Label3.TabIndex = 171;
		this.Label3.Text = "Nivel";
		System.Windows.Forms.Button bCancelarG = this._BCancelarG;
		location = new System.Drawing.Point(51, 482);
		bCancelarG.Location = location;
		this._BCancelarG.Name = "BCancelarG";
		System.Windows.Forms.Button bCancelarG2 = this._BCancelarG;
		size = new System.Drawing.Size(69, 24);
		bCancelarG2.Size = size;
		this._BCancelarG.TabIndex = 85;
		this._BCancelarG.Text = "Cancelar";
		this._BCancelarG.UseVisualStyleBackColor = true;
		this._BCancelarG.Visible = false;
		System.Windows.Forms.Button bAceptarG = this._BAceptarG;
		location = new System.Drawing.Point(51, 452);
		bAceptarG.Location = location;
		this._BAceptarG.Name = "BAceptarG";
		System.Windows.Forms.Button bAceptarG2 = this._BAceptarG;
		size = new System.Drawing.Size(69, 24);
		bAceptarG2.Size = size;
		this._BAceptarG.TabIndex = 84;
		this._BAceptarG.Text = "Aceptar";
		this._BAceptarG.UseVisualStyleBackColor = true;
		this._BAceptarG.Visible = false;
		System.Windows.Forms.Button bModificarG = this._BModificarG;
		location = new System.Drawing.Point(51, 467);
		bModificarG.Location = location;
		this._BModificarG.Name = "BModificarG";
		System.Windows.Forms.Button bModificarG2 = this._BModificarG;
		size = new System.Drawing.Size(69, 24);
		bModificarG2.Size = size;
		this._BModificarG.TabIndex = 82;
		this._BModificarG.Text = "Modificar";
		this._BModificarG.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCrearG = this._BCrearG;
		location = new System.Drawing.Point(51, 437);
		bCrearG.Location = location;
		this._BCrearG.Name = "BCrearG";
		System.Windows.Forms.Button bCrearG2 = this._BCrearG;
		size = new System.Drawing.Size(69, 24);
		bCrearG2.Size = size;
		this._BCrearG.TabIndex = 81;
		this._BCrearG.Text = "Crear";
		this._BCrearG.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarG = this._BEliminarG;
		location = new System.Drawing.Point(51, 497);
		bEliminarG.Location = location;
		this._BEliminarG.Name = "BEliminarG";
		System.Windows.Forms.Button bEliminarG2 = this._BEliminarG;
		size = new System.Drawing.Size(69, 24);
		bEliminarG2.Size = size;
		this._BEliminarG.TabIndex = 83;
		this._BEliminarG.Text = "Eliminar";
		this._BEliminarG.UseVisualStyleBackColor = true;
		this._BEliminarG.Visible = false;
		this._DGVLotesG.AllowUserToDeleteRows = false;
		this._DGVLotesG.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVLotesG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVLotesG = this._DGVLotesG;
		location = new System.Drawing.Point(158, 102);
		dGVLotesG.Location = location;
		this._DGVLotesG.MultiSelect = false;
		this._DGVLotesG.Name = "DGVLotesG";
		this._DGVLotesG.ReadOnly = true;
		this._DGVLotesG.RowHeadersWidth = 24;
		this._DGVLotesG.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVLotesG.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVLotesG2 = this._DGVLotesG;
		size = new System.Drawing.Size(656, 419);
		dGVLotesG2.Size = size;
		this._DGVLotesG.TabIndex = 73;
		this.TabPage2.Controls.Add(this.GBSeleccion);
		this.TabPage2.Controls.Add(this._BCancelar);
		this.TabPage2.Controls.Add(this._BLimpiar);
		this.TabPage2.Controls.Add(this._BAceptar);
		this.TabPage2.Controls.Add(this._BModificar);
		this.TabPage2.Controls.Add(this._BAplicar);
		this.TabPage2.Controls.Add(this._BCrear);
		this.TabPage2.Controls.Add(this.GBLote);
		this.TabPage2.Controls.Add(this._DGVLotes);
		this.TabPage2.Controls.Add(this._BEliminar);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(851, 561);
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
		this.KeyPreview = true;
		this.Name = "Ventana_Lotes";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Lotes para Controles ";
		this.GBSeleccion.ResumeLayout(false);
		this.GBSeleccion.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVLotes).EndInit();
		this.GBLote.ResumeLayout(false);
		this.GBLote.PerformLayout();
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.GBContenidoG.ResumeLayout(false);
		this.GBContenidoG.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVLotesG).EndInit();
		this.TabPage2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void Ventana_Lotes_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		admin = Class4.EsAdmin(MyProject.Forms.Menu44_ControldeCalidad.TSSLUsuario.Text);
		proceso = true;
		FijarColumnas();
		LeerLotesI();
		LeerLotesG();
		LeerSecciones();
		LeerExamenes();
		HabilitarBotones();
		HabilitarBotonesG();
		DesHabilitarTextos();
		proceso = false;
	}

	private void VentanaLotes_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape && LBExamenesG.Visible)
		{
			LBExamenesG.Visible = false;
		}
	}

	public void FijarColumnas()
	{
		DataGridView dGVLotes = DGVLotes;
		dGVLotes.Columns.Add("Lote", "Lote");
		dGVLotes.Columns.Add("Alias", "Alias");
		dGVLotes.Columns.Add("Parametro", "Parametro");
		dGVLotes.Columns.Add("Nivel", "Nivel");
		dGVLotes.Columns.Add("Media", "Media");
		dGVLotes.Columns.Add("Desviacion", "Desviacion");
		dGVLotes.Columns.Add("Vencimiento", "Vencimiento");
		dGVLotes.RowsDefaultCellStyle.BackColor = Color.White;
		dGVLotes.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVLotes.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVLotes.Columns[0].Width = 60;
		dGVLotes.Columns[1].Width = 70;
		dGVLotes.Columns[2].Width = 180;
		dGVLotes.Columns[3].Width = 80;
		dGVLotes.Columns[4].Width = 60;
		dGVLotes.Columns[5].Width = 70;
		dGVLotes.Columns[6].Width = 88;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "-";
		dataGridViewButtonColumn.HeaderText = "-";
		dGVLotes.Columns.Add(dataGridViewButtonColumn);
		dGVLotes.Columns[7].Width = 30;
		dGVLotes.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVLotes.Columns.Add("", "");
		dGVLotes.Columns[8].Width = 20;
		dGVLotes = null;
		DataGridView dGVLotesG = DGVLotesG;
		dGVLotesG.Columns.Add("Examen", "Examen");
		dGVLotesG.Columns[0].Width = 160;
		DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn2.Name = "+";
		dataGridViewButtonColumn2.HeaderText = "+";
		dGVLotesG.Columns.Add(dataGridViewButtonColumn2);
		dGVLotesG.Columns[1].Width = 30;
		dGVLotesG.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVLotesG.Columns.Add("codigo", "codigo");
		dGVLotesG.Columns[2].Visible = false;
		dGVLotesG.Columns.Add("Sigla", "Sigla");
		dGVLotesG.Columns[3].Width = 50;
		dGVLotesG.Columns.Add("L. Inf.", "L. Inf.");
		dGVLotesG.Columns[4].Width = 70;
		dGVLotesG.Columns.Add("L. Sup.", "L. Sup.");
		dGVLotesG.Columns[5].Width = 70;
		dGVLotesG.Columns.Add("Media", "Media");
		dGVLotesG.Columns[6].Width = 70;
		DataGridViewButtonColumn dataGridViewButtonColumn3 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn3.Name = "!";
		dataGridViewButtonColumn3.HeaderText = "!";
		dGVLotesG.Columns.Add(dataGridViewButtonColumn3);
		dGVLotesG.Columns[7].Width = 30;
		dGVLotesG.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVLotesG.Columns.Add("Desv.S.", "Desv.S.");
		dGVLotesG.Columns[8].Width = 70;
		DataGridViewButtonColumn dataGridViewButtonColumn4 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn4.Name = "!";
		dataGridViewButtonColumn4.HeaderText = "!";
		dGVLotesG.Columns.Add(dataGridViewButtonColumn4);
		dGVLotesG.Columns[9].Width = 30;
		dGVLotesG.Columns[9].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		DataGridViewButtonColumn dataGridViewButtonColumn5 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn5.Name = "-";
		dataGridViewButtonColumn5.HeaderText = "-";
		dGVLotesG.Columns.Add(dataGridViewButtonColumn5);
		dGVLotesG.Columns[10].Width = 30;
		dGVLotesG.Columns[10].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVLotesG.Columns.Add("", "");
		dGVLotesG.Columns[11].Width = 20;
		dGVLotesG = null;
	}

	public void LeerLotesI()
	{
		if (RBTod.Checked)
		{
			sel = "SELECT * FROM controlesdefL ORDER BY fecha DESC, lote";
		}
		if (RBHab.Checked)
		{
			sel = "SELECT * FROM controlesdefL WHERE habilitado= 1 ORDER BY fecha DESC, lote";
		}
		if (RBLote.Checked)
		{
			sel = "SELECT * FROM controlesdefL WHERE lote= '" + CBLoteI.Text + "' ORDER BY fecha";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				DGVLotes.Rows.Clear();
				while (oleDbDataReader.Read())
				{
					DGVLotes.Rows.Add(oleDbDataReader["lote"].ToString(), oleDbDataReader["alias"].ToString(), Class4.NombreDe("P", oleDbDataReader["examen"].ToString(), "compacto"), oleDbDataReader["nivel"].ToString(), oleDbDataReader["media"].ToString(), oleDbDataReader["desviacion"].ToString(), oleDbDataReader["fvencimiento"].ToString(), "-");
				}
			}
		}
	}

	public void LeerLotesG()
	{
		string right = "";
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
			LBLotesG.Items.Clear();
			CBLoteI.Items.Clear();
			while (oleDbDataReader.Read())
			{
				string text = oleDbDataReader["lote"].ToString();
				if (Operators.CompareString(text, right, TextCompare: false) != 0)
				{
					LBLotesG.Items.Add(text);
					CBLoteI.Items.Add(text);
					right = text;
				}
			}
		}
	}

	public void LeerSecciones()
	{
		CBSeccion.Items.Clear();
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
					CBSeccion.Items.Add(oleDbDataReader["nombre"].ToString());
					CBSeccionG.Items.Add(oleDbDataReader["nombre"].ToString());
				}
			}
		}
	}

	public void LeerExamenes(string seccion = "")
	{
		CBExamen.Items.Clear();
		LBExamenesG.Items.Clear();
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
					LBExamenesG.Items.Add(oleDbDataReader["compacto"].ToString());
				}
			}
		}
	}

	public void LimpiarTextos()
	{
		if (!CHLote.Checked)
		{
			TBLote.Text = "";
			TBAlias.Text = "";
			DTPFechaE.Value = DateAndTime.Now.Date;
		}
		if (!CHSeccion.Checked)
		{
			TBSec.Text = "";
			CBSeccion.Text = "";
		}
		TBExa.Text = "";
		CBExamen.Text = "";
		TBSigla.Text = "";
		if (!CHNivel.Checked)
		{
			CBNivel.Text = "";
		}
		TBMed.Text = "";
		TBDes.Text = "";
		TBInf.Text = "";
		TBSup.Text = "";
		chkHab.Checked = true;
	}

	public void LimpiarTextosG()
	{
		TBLoteG.Text = "";
		TBAliasG.Text = "";
		CBSeccionG.Text = "";
		CBNivelG.Text = "";
		CHHabG.Checked = false;
	}

	private void DesHabilitarBotones()
	{
		BAplicar.Enabled = false;
		BCrear.Visible = false;
		BModificar.Visible = false;
		BEliminar.Visible = false;
		BLimpiar.Visible = false;
		BAceptar.Visible = true;
		BCancelar.Visible = true;
	}

	private void DesHabilitarBotonesG()
	{
		BCrearG.Visible = false;
		BModificarG.Visible = false;
		BEliminarG.Visible = false;
		BRectificarG.Visible = false;
		TBLoteR.Visible = false;
		BAceptarG.Visible = true;
		BCancelarG.Visible = true;
	}

	private void HabilitarBotones()
	{
		BAplicar.Enabled = true;
		BCrear.Visible = true;
		BModificar.Visible = true;
		BEliminar.Visible = true;
		BLimpiar.Visible = true;
		BAceptar.Visible = false;
		BCancelar.Visible = false;
	}

	private void HabilitarBotonesG()
	{
		BCrearG.Visible = true;
		BModificarG.Visible = true;
		if (admin)
		{
			BEliminarG.Visible = true;
		}
		BRectificarG.Visible = true;
		TBLoteR.Visible = true;
		BAceptarG.Visible = false;
		BCancelarG.Visible = false;
	}

	private void DesHabilitarTextos()
	{
		CBSeccion.Visible = false;
		TBSec.Visible = true;
		CBExamen.Visible = false;
		TBExa.Visible = true;
		TBSigla.ReadOnly = true;
		CBNivel.Visible = false;
		TBNivel.Visible = true;
		TBAlias.ReadOnly = true;
		chkHab.Enabled = false;
		DTPFechaE.Enabled = false;
		TBInf.ReadOnly = true;
		TBSup.ReadOnly = true;
		TBMed.ReadOnly = true;
		TBDes.ReadOnly = true;
	}

	private void HabilitarTextos()
	{
		CBSeccion.Visible = true;
		TBSec.Visible = false;
		CBExamen.Visible = true;
		TBExa.Visible = false;
		TBSigla.ReadOnly = false;
		CBNivel.Visible = true;
		TBNivel.Visible = false;
		if (nuevo)
		{
			TBLote.ReadOnly = false;
			CBExamen.Enabled = true;
		}
		else
		{
			TBLote.ReadOnly = true;
			CBExamen.Enabled = false;
		}
		TBAlias.ReadOnly = true;
		CBNivel.Enabled = true;
		chkHab.Enabled = true;
		DTPFechaE.Enabled = true;
		TBInf.ReadOnly = false;
		TBSup.ReadOnly = false;
		TBMed.ReadOnly = false;
		TBDes.ReadOnly = false;
	}

	public void LeerContenido(string examen, string lote, string nivel)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesdefL WHERE examen= '" + examen + "' AND lote= '" + lote + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				TBLote.Text = oleDbDataReader["lote"].ToString();
				TBAlias.Text = oleDbDataReader["alias"].ToString();
				TBExa.Text = Class4.NombreDe("P", oleDbDataReader["examen"].ToString(), "compacto");
				CBExamen.Text = TBExa.Text;
				TBSigla.Text = oleDbDataReader["tecnica"].ToString();
				TBNivel.Text = oleDbDataReader["nivel"].ToString();
				CBNivel.Text = TBNivel.Text;
				if (Conversions.ToInteger(oleDbDataReader["habilitado"]) == 1)
				{
					chkHab.Checked = true;
				}
				else
				{
					chkHab.Checked = false;
				}
				if (Information.IsDate(oleDbDataReader["fvencimiento"].ToString()))
				{
					DTPFechaE.Value = Conversions.ToDate(oleDbDataReader["fvencimiento"].ToString());
				}
				TBInf.Text = oleDbDataReader["inferior"].ToString();
				TBSup.Text = oleDbDataReader["superior"].ToString();
				TBMed.Text = oleDbDataReader["media"].ToString();
				TBDes.Text = oleDbDataReader["desviacion"].ToString();
				TBSec.Text = Class4.NombreDe("E2", oleDbDataReader["seccion"].ToString());
				CBSeccion.Text = TBSec.Text;
			}
		}
	}

	public void LeerContenidoG(string lote)
	{
		DGVLotesG.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesdefL WHERE lote= '" + lote + "' ORDER BY tecnica", oleDbConnection);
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
				if (DGVLotesG.RowCount == 1)
				{
					TBLoteG.Text = oleDbDataReader["lote"].ToString();
					TBAliasG.Text = oleDbDataReader["alias"].ToString();
					CBNivelG.Text = oleDbDataReader["nivel"].ToString();
					if (Information.IsDate(oleDbDataReader["fvencimiento"].ToString()))
					{
						DTPFExpG.Value = Conversions.ToDate(oleDbDataReader["fvencimiento"].ToString());
					}
					TBSecG.Text = Class4.NombreDe("E2", oleDbDataReader["seccion"].ToString());
					CBSeccionG.Text = TBSecG.Text;
					if (Conversions.ToInteger(oleDbDataReader["habilitado"]) == 1)
					{
						CHHabG.Checked = true;
					}
					else
					{
						CHHabG.Checked = false;
					}
				}
				DGVLotesG.Rows.Add(Class4.NombreDe("P", oleDbDataReader["examen"].ToString(), "compacto"), "+", oleDbDataReader["examen"].ToString(), oleDbDataReader["tecnica"].ToString(), oleDbDataReader["inferior"].ToString(), oleDbDataReader["superior"].ToString(), oleDbDataReader["media"].ToString(), "!", oleDbDataReader["desviacion"].ToString(), "!", "-");
			}
		}
	}

	private void DGVLotes_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			LeerContenido(Class4.CodigoDe("P", Conversions.ToString(DGVLotes.Rows[DGVLotes.CurrentRow.Index].Cells[2].Value), "compacto"), Conversions.ToString(DGVLotes.Rows[DGVLotes.CurrentRow.Index].Cells[0].Value), Conversions.ToString(DGVLotes.Rows[DGVLotes.CurrentRow.Index].Cells[3].Value));
		}
	}

	private void DataGridViewSeleccion_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 7 && MessageBox.Show("esta acción eliminará este Examen del Lote?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("DELETE FROM controlesdefL WHERE examen= '" + Class4.CodigoDe("P", Conversions.ToString(DGVLotes.Rows[e.RowIndex].Cells[2].Value), "compacto"), "' AND lote= '"), DGVLotes.Rows[e.RowIndex].Cells[0].Value), "' AND nivel= '"), DGVLotes.Rows[e.RowIndex].Cells[3].Value), "'")), oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			proceso = true;
			LimpiarTextos();
			LeerLotesI();
			proceso = false;
			TBLote.Focus();
		}
	}

	private void DGVLotesG_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (proceso && !Conversions.ToBoolean(Operators.AndObject(!nuevo & (e.ColumnIndex == 1), Operators.CompareObjectNotEqual(DGVLotesG.Rows[e.RowIndex].Cells[0].Value, "", TextCompare: false))))
		{
			if (e.ColumnIndex == 1)
			{
				LBExamenesG.Visible = true;
				fila = e.RowIndex;
				LBExamenesG.Focus();
			}
			if (e.ColumnIndex == 7 && (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DGVLotesG.Rows[e.RowIndex].Cells[4].Value)) & Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DGVLotesG.Rows[e.RowIndex].Cells[5].Value))))
			{
				DGVLotesG.Rows[e.RowIndex].Cells[6].Value = Class4.PuntoDe(Strings.Format((Conversion.Val(RuntimeHelpers.GetObjectValue(DGVLotesG.Rows[e.RowIndex].Cells[4].Value)) + Conversion.Val(RuntimeHelpers.GetObjectValue(DGVLotesG.Rows[e.RowIndex].Cells[5].Value))) / 2.0, "####.000"));
			}
			if (e.ColumnIndex == 9 && (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DGVLotesG.Rows[e.RowIndex].Cells[4].Value)) & Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DGVLotesG.Rows[e.RowIndex].Cells[5].Value))))
			{
				DGVLotesG.Rows[e.RowIndex].Cells[8].Value = Class4.PuntoDe(Desviacion2P(Conversions.ToString(DGVLotesG.Rows[e.RowIndex].Cells[4].Value), Conversions.ToString(DGVLotesG.Rows[e.RowIndex].Cells[5].Value)));
			}
			if (e.ColumnIndex == 10)
			{
				DGVLotesG.Rows[e.RowIndex].Visible = false;
			}
		}
	}

	private void LBLotesG_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0 && LBLotesG.SelectedIndex != -1)
		{
			LeerContenidoG(LBLotesG.Text);
		}
	}

	private void LBLotesG_Click(object sender, EventArgs e)
	{
		if (LBLotesG.SelectedIndex != -1)
		{
			LeerContenidoG(LBLotesG.Text);
		}
	}

	private void LBExamenesG_Click(object sender, EventArgs e)
	{
		if (LBExamenesG.SelectedIndex != -1)
		{
			string value = Class4.CodigoDe("P", LBExamenesG.Text, "compacto");
			DGVLotesG.Rows[fila].Cells[0].Value = LBExamenesG.Text;
			DGVLotesG.Rows[fila].Cells[2].Value = value;
			LBExamenesG.Visible = false;
		}
	}

	private void LBExamenesG_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0 && LBExamenesG.SelectedIndex != -1)
		{
			string value = Class4.CodigoDe("P", LBExamenesG.Text, "compacto");
			DGVLotesG.Rows[fila].Cells[0].Value = LBExamenesG.Text;
			DGVLotesG.Rows[fila].Cells[2].Value = value;
			LBExamenesG.Visible = false;
		}
	}

	private void LBExamenesG_LostFocus(object sender, EventArgs e)
	{
		LBExamenesG.Visible = false;
	}

	private void RBTodHab_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void CBSeccion_SelectedValueChanged(object sender, EventArgs e)
	{
		LeerExamenes(CBSeccion.Text);
	}

	private void TBInf_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			TBSup.Focus();
		}
		if (Strings.InStr(1, "0123456789-.\b", Conversions.ToString(e.KeyChar)) == 0)
		{
			e.KeyChar = '\0';
		}
	}

	private void TBSup_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			if (Versioned.IsNumeric(TBInf.Text) & Versioned.IsNumeric(TBSup.Text))
			{
				TBMed.Text = Class4.PuntoDe(Strings.Format((Conversion.Val(TBInf.Text) + Conversion.Val(TBSup.Text)) / 2.0, "####.000"));
			}
			TBMed.Focus();
		}
		if (Strings.InStr(1, "0123456789-.\b", Conversions.ToString(e.KeyChar)) == 0)
		{
			e.KeyChar = '\0';
		}
	}

	private void TBMed_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			if (Versioned.IsNumeric(TBInf.Text) & Versioned.IsNumeric(TBSup.Text))
			{
				TBDes.Text = Class4.PuntoDe(Desviacion2P(TBInf.Text, TBSup.Text));
			}
			TBMed.Focus();
		}
		if (Strings.InStr(1, "0123456789-.\b", Conversions.ToString(e.KeyChar)) == 0)
		{
			e.KeyChar = '\0';
		}
	}

	private void TBDes_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			TBLote.Focus();
		}
		if (Strings.InStr(1, "0123456789-.\b", Conversions.ToString(e.KeyChar)) == 0)
		{
			e.KeyChar = '\0';
		}
	}

	private void CBLoteI_SelectedIndexChanged(object sender, EventArgs e)
	{
		RBLote.Checked = true;
	}

	private void TBLote_TextChanged(object sender, EventArgs e)
	{
		TBAlias.Text = AliasDe(TBLote.Text);
	}

	private void BCrear_Click(object sender, EventArgs e)
	{
		proceso = true;
		DesHabilitarBotones();
		nuevo = true;
		LimpiarTextos();
		HabilitarTextos();
		GBSeleccion.Enabled = false;
		DGVLotes.Enabled = false;
		TBLote.Focus();
	}

	private void BCrearG_Click(object sender, EventArgs e)
	{
		proceso = true;
		LimpiarTextosG();
		DesHabilitarBotonesG();
		nuevo = true;
		LBLotesG.Enabled = false;
		GBContenidoG.Enabled = true;
		TBLoteG.Enabled = true;
		TBAliasG.Enabled = true;
		DGVLotesG.ReadOnly = false;
		DGVLotesG.Rows.Clear();
		TBLoteG.Focus();
	}

	private void BModificar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBLote.Text, "", TextCompare: false) != 0)
		{
			DesHabilitarBotones();
			nuevo = false;
			HabilitarTextos();
			GBSeleccion.Enabled = false;
			DGVLotes.Enabled = false;
			proceso = true;
		}
	}

	private void BModificarG_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBLoteG.Text, "", TextCompare: false) != 0)
		{
			DesHabilitarBotonesG();
			nuevo = false;
			LBLotesG.Enabled = false;
			GBContenidoG.Enabled = true;
			TBLoteG.Enabled = false;
			TBAliasG.Enabled = true;
			DGVLotesG.ReadOnly = false;
			proceso = true;
		}
	}

	private void BAplicar_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerLotesI();
		proceso = false;
		LimpiarTextos();
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBLote.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Debe ser ingresado el número de Lote", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			TBLote.Focus();
			return;
		}
		if (Operators.CompareString(CBExamen.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Debe ser ingresado el Examen", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			CBExamen.Focus();
			return;
		}
		if (Operators.CompareString(CBNivel.Text, "", TextCompare: false) == 0)
		{
			CBNivel.Text = "Normal";
		}
		string text = AliasDe(TBLote.Text);
		if ((Operators.CompareString(text, "", TextCompare: false) != 0) & (Operators.CompareString(TBAlias.Text, text, TextCompare: false) != 0))
		{
			TBAlias.Text = text;
		}
		int num = Class4.FAbsoluta(Conversions.ToString(DTPFechaE.Value));
		int num2 = 1;
		if (!chkHab.Checked)
		{
			num2 = 0;
		}
		if (Operators.CompareString(TBAlias.Text, "", TextCompare: false) == 0)
		{
			TBAlias.Text = TBLote.Text;
		}
		if (!ExisteLote(CBExamen.Text, TBLote.Text))
		{
			sel = "INSERT INTO controlesdefL (seccion, examen, lote, nivel, fecha, ";
			sel += "inferior, superior, media, desviacion, fvencimiento, habilitado, tecnica, predeterminado) VALUES ('";
			sel = sel + Class4.CodigoDe("E2", CBSeccion.Text) + "', '" + Class4.CodigoDe("P", CBExamen.Text, "compacto") + "', '" + TBLote.Text + "', '" + CBNivel.Text + "', " + Conversions.ToString(Class4.FAbsoluta(Conversions.ToString(DateAndTime.Now.Date))) + ", '";
			sel = sel + TBInf.Text + "', '" + TBSup.Text + "', '" + TBMed.Text + "', '" + TBDes.Text + "', '" + Conversions.ToString(num) + "', " + Conversions.ToString(num2) + ", '" + TBSigla.Text + "', 0)";
		}
		else
		{
			sel = "UPDATE controlesdefL SET nivel= '" + CBNivel.Text + "', inferior= '" + TBInf.Text + "', superior= '" + TBSup.Text + "', media= '" + TBMed.Text + "', desviacion= '" + TBDes.Text + "', ";
			sel = sel + "fvencimiento= '" + Conversions.ToString(num) + "', habilitado= " + Conversions.ToString(num2) + ", seccion= '" + Class4.CodigoDe("E2", CBSeccion.Text) + "', tecnica= '" + TBSigla.Text + "' WHERE examen= '" + Class4.CodigoDe("P", CBExamen.Text, "compacto") + "' AND lote= '" + TBLote.Text + "'";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		TBSec.Text = CBSeccion.Text;
		TBExa.Text = CBExamen.Text;
		TBNivel.Text = CBNivel.Text;
		DesHabilitarTextos();
		HabilitarBotones();
		GBSeleccion.Enabled = true;
		DGVLotes.Enabled = true;
		if (nuevo)
		{
			LeerLotesG();
		}
		LeerLotesI();
		proceso = false;
	}

	private void BAceptarG_Click(object sender, EventArgs e)
	{
		if ((nuevo && ExisteLote(TBLoteG.Text)) ? true : false)
		{
			MessageBox.Show(TBLoteG.Text + " ya está definido!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBLoteG.Focus();
			return;
		}
		if (Operators.CompareString(TBAliasG.Text, "", TextCompare: false) == 0)
		{
			TBAliasG.Text = TBLoteG.Text;
		}
		if (ExisteAlias(TBAliasG.Text, TBLoteG.Text))
		{
			MessageBox.Show(TBAliasG.Text + " ya está definido!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBAliasG.Focus();
			return;
		}
		int num = 0;
		string text = Class4.CodigoDe("E2", CBSeccionG.Text);
		int num2 = Class4.FAbsoluta(Conversions.ToString(DTPFExpG.Value));
		int num3 = 1;
		if (!CHHabG.Checked)
		{
			num3 = 0;
		}
		checked
		{
			int num4 = DGVLotesG.RowCount - 2;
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
					if (DGVLotesG.Rows[num5].Visible)
					{
						array = (string[])Utils.CopyArray(array, new string[num + 1]);
						array[num] = "INSERT INTO controlesdefL (seccion, examen, lote, alias, nivel, fecha, inferior, superior, media, desviacion, fvencimiento, habilitado, tecnica, predeterminado) VALUES ('";
						string[] array2 = array;
						int num8 = num;
						array2[num8] = Conversions.ToString(Operators.AddObject(array[num8], Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "', '", DGVLotesG.Rows[num5].Cells[2].Value), "', '"), TBLoteG.Text), "', '"), TBAliasG.Text), "', '"), CBNivelG.Text), "', "), Class4.FAbsoluta(Conversions.ToString(DateAndTime.Now.Date))), ", '")));
						string[] array3 = array;
						num8 = num;
						array3[num8] = Conversions.ToString(Operators.AddObject(array[num8], Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(DGVLotesG.Rows[num5].Cells[4].Value, "', '"), DGVLotesG.Rows[num5].Cells[5].Value), "', '"), DGVLotesG.Rows[num5].Cells[6].Value), "', '"), DGVLotesG.Rows[num5].Cells[8].Value), "', '"), num2), "', "), num3), ", '"), Strings.Mid(Conversions.ToString(DGVLotesG.Rows[num5].Cells[3].Value), 1, 5)), "', 0)")));
						num++;
					}
				}
				else if (DGVLotesG.Rows[num5].Visible)
				{
					array = (string[])Utils.CopyArray(array, new string[num + 1]);
					if (!ExisteLote(Conversions.ToString(DGVLotesG.Rows[num5].Cells[0].Value), TBLoteG.Text))
					{
						array[num] = "INSERT INTO controlesdefL (seccion, examen, lote, alias, nivel, fecha, inferior, superior, media, desviacion, fvencimiento, habilitado, tecnica, predeterminado) VALUES ('";
						string[] array4 = array;
						int num8 = num;
						array4[num8] = Conversions.ToString(Operators.AddObject(array[num8], Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "', '", DGVLotesG.Rows[num5].Cells[2].Value), "', '"), TBLoteG.Text), "', '"), TBAliasG.Text), "', '"), CBNivelG.Text), "', "), Class4.FAbsoluta(Conversions.ToString(DateAndTime.Now.Date))), ", '")));
						string[] array5 = array;
						num8 = num;
						array5[num8] = Conversions.ToString(Operators.AddObject(array[num8], Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(DGVLotesG.Rows[num5].Cells[4].Value, "', '"), DGVLotesG.Rows[num5].Cells[5].Value), "', '"), DGVLotesG.Rows[num5].Cells[6].Value), "', '"), DGVLotesG.Rows[num5].Cells[8].Value), "', '"), num2), "', "), num3), ", '"), Strings.Mid(Conversions.ToString(DGVLotesG.Rows[num5].Cells[3].Value), 1, 5)), "', 0)")));
					}
					else
					{
						array[num] = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE controlesdefL SET alias= '" + TBAliasG.Text, "', seccion= '"), text), "', nivel= '"), CBNivelG.Text), "', inferior= '"), DGVLotesG.Rows[num5].Cells[4].Value), "', superior= '"), DGVLotesG.Rows[num5].Cells[5].Value), "', media= '"), DGVLotesG.Rows[num5].Cells[6].Value), "', desviacion= '"), DGVLotesG.Rows[num5].Cells[8].Value), "', "));
						string[] array6 = array;
						int num8 = num;
						array6[num8] = Conversions.ToString(Operators.AddObject(array[num8], Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("fvencimiento= " + Conversions.ToString(num2), ", habilitado= "), Conversions.ToString(num3)), ", tecnica= '"), Strings.Mid(Conversions.ToString(DGVLotesG.Rows[num5].Cells[3].Value), 1, 5)), "' WHERE lote= '"), TBLoteG.Text), "' AND examen= '"), DGVLotesG.Rows[num5].Cells[2].Value), "'")));
					}
					num++;
				}
				else
				{
					array = (string[])Utils.CopyArray(array, new string[num + 1]);
					array[num] = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("DELETE FROM controlesdefL WHERE lote= '" + TBLoteG.Text, "' AND examen= '"), DGVLotesG.Rows[num5].Cells[2].Value), "'"));
					num++;
				}
				num5++;
			}
			if (num > 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				oleDbConnection.Open();
				int num9 = num - 1;
				int num10 = 0;
				while (true)
				{
					int num11 = num10;
					int num7 = num9;
					if (num11 > num7)
					{
						break;
					}
					OleDbCommand oleDbCommand = new OleDbCommand(array[num10], oleDbConnection);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					num10++;
				}
				oleDbConnection.Close();
			}
			LeerLotesG();
			HabilitarBotonesG();
			TBAliasG.Enabled = false;
			LBLotesG.Enabled = true;
			DGVLotesG.ReadOnly = true;
			GBContenidoG.Enabled = false;
			proceso = false;
		}
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerContenido(Class4.CodigoDe("P", Conversions.ToString(DGVLotes.Rows[DGVLotes.CurrentRow.Index].Cells[2].Value), "compacto"), Conversions.ToString(DGVLotes.Rows[DGVLotes.CurrentRow.Index].Cells[0].Value), Conversions.ToString(DGVLotes.Rows[DGVLotes.CurrentRow.Index].Cells[3].Value));
		DesHabilitarTextos();
		HabilitarBotones();
		GBSeleccion.Enabled = true;
		DGVLotes.Enabled = true;
		proceso = false;
	}

	private void BCancelarG_Click(object sender, EventArgs e)
	{
		LeerLotesG();
		HabilitarBotonesG();
		LBLotesG.Enabled = true;
		DGVLotesG.ReadOnly = true;
		GBContenidoG.Enabled = false;
	}

	private void BEliminar_Click(object sender, EventArgs e)
	{
		if (!((Operators.CompareString(TBLote.Text, "", TextCompare: false) == 0) | (Operators.CompareString(TBExa.Text, "", TextCompare: false) == 0)) && MessageBox.Show("Eliminar examen " + TBExa.Text + " de lote " + TBLote.Text + "?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM controlesdefL WHERE lote= '" + TBLote.Text + "' AND examen= '" + Class4.CodigoDe("P", TBExa.Text) + "'", oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			proceso = true;
			LeerLotesI();
			proceso = false;
		}
	}

	private void BEliminarG_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBLoteG.Text, "", TextCompare: false) != 0 && MessageBox.Show("Eliminar " + TBLoteG.Text + "?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM controlesdefL WHERE lote= '" + TBLoteG.Text + "'", oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerLotesG();
		}
	}

	private void BRectificarG_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBLoteR.Text, "", TextCompare: false) != 0 && LBLotesG.SelectedIndex != -1 && Operators.CompareString(TBLoteR.Text, LBLotesG.Text, TextCompare: false) != 0 && MessageBox.Show("el número de lote " + LBLotesG.Text + " corresponde realmente al lote " + TBLoteR.Text + "?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes && MessageBox.Show("tiene la certeza que el lote " + LBLotesG.Text + " es realmente el lote " + TBLoteR.Text + "?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			string cmdText = ((!ExisteLote(TBLoteR.Text)) ? ("UPDATE controlesdefL SET lote= '" + TBLoteR.Text + "' WHERE lote= '" + LBLotesG.Text + "'") : ("DELETE FROM controlesdefL WHERE lote= '" + LBLotesG.Text + "'"));
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbCommand = new OleDbCommand("UPDATE controlesdetL SET lote= '" + TBLoteR.Text + "' WHERE lote= '" + LBLotesG.Text + "'", oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerLotesG();
			LimpiarTextosG();
			TBLoteR.Text = "";
		}
	}

	private void BLimpiar_Click(object sender, EventArgs e)
	{
		LimpiarTextos();
	}

	private void BSup_Click(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBInf.Text) & Versioned.IsNumeric(TBSup.Text))
		{
			TBMed.Text = Class4.PuntoDe(Strings.Format((Conversion.Val(TBInf.Text) + Conversion.Val(TBSup.Text)) / 2.0, "####.000"));
		}
	}

	private void BMed_Click(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBInf.Text) & Versioned.IsNumeric(TBSup.Text))
		{
			TBDes.Text = Class4.PuntoDe(Desviacion2P(TBInf.Text, TBSup.Text));
		}
	}

	private bool ExisteLote(string examen, string lote)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesdefL WHERE examen= '" + Class4.CodigoDe("P", examen, "compacto") + "' AND lote= '" + lote + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	private bool ExisteLote(string lote)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesdefL WHERE lote= '" + lote + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	private bool ExisteAlias(string nombre, string lote)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM controlesdefL WHERE alias= '" + nombre + "' AND lote<> '" + lote + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	private string AliasDe(string lote)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT alias FROM controlesdefL WHERE lote= '" + lote + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["alias"].ToString();
			}
			return string.Empty;
		}
	}

	public string Desviacion2P(string p1, string p2)
	{
		double num = (Conversion.Val(p1) + Conversion.Val(p2)) / 2.0;
		double num2 = Math.Sqrt((Math.Pow(Conversion.Val(p1) - num, 2.0) + Math.Pow(Conversion.Val(p2) - num, 2.0)) / 2.0);
		num2 /= 2.0;
		return Strings.Format(num2, "####.000");
	}
}
