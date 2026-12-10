using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Data.SqlClient;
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
public class Ventana_MantencionWeb : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("DGVExamenes")]
	private DataGridView _DGVExamenes;

	[AccessedThroughProperty("BCargarE")]
	private Button _BCargarE;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("DGVExamenes0")]
	private DataGridView _DGVExamenes0;

	[AccessedThroughProperty("TabPage3")]
	private TabPage _TabPage3;

	[AccessedThroughProperty("TabPage4")]
	private TabPage _TabPage4;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("RBFecha")]
	private RadioButton _RBFecha;

	[AccessedThroughProperty("DTPFecha")]
	private DateTimePicker _DTPFecha;

	[AccessedThroughProperty("RBTodosF")]
	private RadioButton _RBTodosF;

	[AccessedThroughProperty("DGVIngresos")]
	private DataGridView _DGVIngresos;

	[AccessedThroughProperty("BBuscar")]
	private Button _BBuscar;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("RBProc")]
	private RadioButton _RBProc;

	[AccessedThroughProperty("CBProc")]
	private ComboBox _CBProc;

	[AccessedThroughProperty("RBTodosP")]
	private RadioButton _RBTodosP;

	[AccessedThroughProperty("TabPage5")]
	private TabPage _TabPage5;

	[AccessedThroughProperty("DGVPacientes")]
	private DataGridView _DGVPacientes;

	[AccessedThroughProperty("TabPage6")]
	private TabPage _TabPage6;

	[AccessedThroughProperty("BLimpiar")]
	private Button _BLimpiar;

	[AccessedThroughProperty("DGVEtiquetas")]
	private DataGridView _DGVEtiquetas;

	[AccessedThroughProperty("BCargarV")]
	private Button _BCargarV;

	[AccessedThroughProperty("DGVPrevisiones")]
	private DataGridView _DGVPrevisiones;

	[AccessedThroughProperty("BActualizar")]
	private Button _BActualizar;

	[AccessedThroughProperty("DGVFormatos")]
	private DataGridView _DGVFormatos;

	[AccessedThroughProperty("BCargarP")]
	private Button _BCargarP;

	[AccessedThroughProperty("DGVProcedencias")]
	private DataGridView _DGVProcedencias;

	private string servidorlab;

	private string servidorweb;

	private string sel;

	private const int prev = 6;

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
				_DGVExamenes.CellContentClick -= DGVExamenes_CellContentClick;
			}
			_DGVExamenes = value;
			if (_DGVExamenes != null)
			{
				_DGVExamenes.CellContentClick += DGVExamenes_CellContentClick;
			}
		}
	}

	internal virtual Button BCargarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCargarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCargarE != null)
			{
				_BCargarE.Click -= BCargarE_Click;
			}
			_BCargarE = value;
			if (_BCargarE != null)
			{
				_BCargarE.Click += BCargarE_Click;
			}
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

	internal virtual DataGridView DGVExamenes0
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVExamenes0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVExamenes0 = value;
		}
	}

	internal virtual TabPage TabPage3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage3 = value;
		}
	}

	internal virtual TabPage TabPage4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage4 = value;
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual RadioButton RBFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBFecha = value;
		}
	}

	internal virtual DateTimePicker DTPFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFecha = value;
		}
	}

	internal virtual RadioButton RBTodosF
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBTodosF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBTodosF = value;
		}
	}

	internal virtual DataGridView DGVIngresos
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVIngresos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVIngresos = value;
		}
	}

	internal virtual Button BBuscar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBuscar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBuscar != null)
			{
				_BBuscar.Click -= BBuscar_Click;
			}
			_BBuscar = value;
			if (_BBuscar != null)
			{
				_BBuscar.Click += BBuscar_Click;
			}
		}
	}

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
		}
	}

	internal virtual RadioButton RBProc
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBProc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBProc = value;
		}
	}

	internal virtual ComboBox CBProc
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBProc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBProc = value;
		}
	}

	internal virtual RadioButton RBTodosP
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBTodosP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBTodosP = value;
		}
	}

	internal virtual TabPage TabPage5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage5 = value;
		}
	}

	internal virtual DataGridView DGVPacientes
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVPacientes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVPacientes = value;
		}
	}

	internal virtual TabPage TabPage6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage6 = value;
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
			_DGVEtiquetas = value;
		}
	}

	internal virtual Button BCargarV
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCargarV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCargarV != null)
			{
				_BCargarV.Click -= BCargarV_Click;
			}
			_BCargarV = value;
			if (_BCargarV != null)
			{
				_BCargarV.Click += BCargarV_Click;
			}
		}
	}

	internal virtual DataGridView DGVPrevisiones
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVPrevisiones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVPrevisiones = value;
		}
	}

	internal virtual Button BActualizar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BActualizar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BActualizar != null)
			{
				_BActualizar.Click -= BActualizar_Click;
			}
			_BActualizar = value;
			if (_BActualizar != null)
			{
				_BActualizar.Click += BActualizar_Click;
			}
		}
	}

	internal virtual DataGridView DGVFormatos
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVFormatos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVFormatos = value;
		}
	}

	internal virtual Button BCargarP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCargarP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCargarP != null)
			{
				_BCargarP.Click -= BCargarP_Click;
			}
			_BCargarP = value;
			if (_BCargarP != null)
			{
				_BCargarP.Click += BCargarP_Click;
			}
		}
	}

	internal virtual DataGridView DGVProcedencias
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVProcedencias;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVProcedencias = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_MantencionWeb()
	{
		Load += ConfiguracionLocal_Load;
		__ENCList.Add(new WeakReference(this));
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
		this._DGVExamenes = new System.Windows.Forms.DataGridView();
		this._DGVExamenes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVExamenes_CellContentClick);
		this._BCargarE = new System.Windows.Forms.Button();
		this._BCargarE.Click += new System.EventHandler(this.BCargarE_Click);
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.DGVExamenes0 = new System.Windows.Forms.DataGridView();
		this.TabPage3 = new System.Windows.Forms.TabPage();
		this.TabPage4 = new System.Windows.Forms.TabPage();
		this.TabPage5 = new System.Windows.Forms.TabPage();
		this.TabPage6 = new System.Windows.Forms.TabPage();
		this._BLimpiar = new System.Windows.Forms.Button();
		this._BLimpiar.Click += new System.EventHandler(this.BLimpiar_Click);
		this.DGVEtiquetas = new System.Windows.Forms.DataGridView();
		this.DGVPacientes = new System.Windows.Forms.DataGridView();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.RBFecha = new System.Windows.Forms.RadioButton();
		this.DTPFecha = new System.Windows.Forms.DateTimePicker();
		this.RBTodosF = new System.Windows.Forms.RadioButton();
		this.DGVIngresos = new System.Windows.Forms.DataGridView();
		this._BBuscar = new System.Windows.Forms.Button();
		this._BBuscar.Click += new System.EventHandler(this.BBuscar_Click);
		this.Panel2 = new System.Windows.Forms.Panel();
		this.RBProc = new System.Windows.Forms.RadioButton();
		this.CBProc = new System.Windows.Forms.ComboBox();
		this.RBTodosP = new System.Windows.Forms.RadioButton();
		this._BCargarV = new System.Windows.Forms.Button();
		this._BCargarV.Click += new System.EventHandler(this.BCargarV_Click);
		this.DGVPrevisiones = new System.Windows.Forms.DataGridView();
		this._BActualizar = new System.Windows.Forms.Button();
		this._BActualizar.Click += new System.EventHandler(this.BActualizar_Click);
		this.DGVFormatos = new System.Windows.Forms.DataGridView();
		this._BCargarP = new System.Windows.Forms.Button();
		this._BCargarP.Click += new System.EventHandler(this.BCargarP_Click);
		this.DGVProcedencias = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this._DGVExamenes).BeginInit();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.TabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVExamenes0).BeginInit();
		this.TabPage3.SuspendLayout();
		this.TabPage4.SuspendLayout();
		this.TabPage5.SuspendLayout();
		this.TabPage6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVEtiquetas).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DGVPacientes).BeginInit();
		this.Panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVIngresos).BeginInit();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVPrevisiones).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DGVFormatos).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DGVProcedencias).BeginInit();
		this.SuspendLayout();
		this._DGVExamenes.AllowUserToDeleteRows = false;
		this._DGVExamenes.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVExamenes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVExamenes = this._DGVExamenes;
		System.Drawing.Point location = new System.Drawing.Point(17, 6);
		dGVExamenes.Location = location;
		this._DGVExamenes.Name = "DGVExamenes";
		this._DGVExamenes.RowHeadersWidth = 24;
		this._DGVExamenes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVExamenes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVExamenes2 = this._DGVExamenes;
		System.Drawing.Size size = new System.Drawing.Size(744, 595);
		dGVExamenes2.Size = size;
		this._DGVExamenes.TabIndex = 223;
		System.Windows.Forms.Button bCargarE = this._BCargarE;
		location = new System.Drawing.Point(360, 606);
		bCargarE.Location = location;
		this._BCargarE.Name = "BCargarE";
		System.Windows.Forms.Button bCargarE2 = this._BCargarE;
		size = new System.Drawing.Size(80, 24);
		bCargarE2.Size = size;
		this._BCargarE.TabIndex = 228;
		this._BCargarE.Text = "Cargar";
		this._BCargarE.UseVisualStyleBackColor = true;
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		this.TabControl1.Controls.Add(this.TabPage3);
		this.TabControl1.Controls.Add(this.TabPage4);
		this.TabControl1.Controls.Add(this.TabPage5);
		this.TabControl1.Controls.Add(this.TabPage6);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(12, 8);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(786, 661);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 245;
		this.TabPage1.Controls.Add(this.DGVExamenes0);
		this.TabPage1.Controls.Add(this._DGVExamenes);
		this.TabPage1.Controls.Add(this._BCargarE);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(778, 635);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Exámenes";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.TabPage2.Controls.Add(this._BActualizar);
		this.TabPage2.Controls.Add(this.DGVFormatos);
		this.TabPage2.Controls.Add(this._BCargarP);
		this.TabPage2.Controls.Add(this.DGVProcedencias);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(778, 635);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Procedencias";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.DGVExamenes0.AllowUserToDeleteRows = false;
		this.DGVExamenes0.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVExamenes0.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.DGVExamenes0.ColumnHeadersVisible = false;
		System.Windows.Forms.DataGridView dGVExamenes3 = this.DGVExamenes0;
		location = new System.Drawing.Point(17, 4);
		dGVExamenes3.Location = location;
		this.DGVExamenes0.Name = "DGVExamenes0";
		this.DGVExamenes0.RowHeadersWidth = 24;
		this.DGVExamenes0.ScrollBars = System.Windows.Forms.ScrollBars.None;
		this.DGVExamenes0.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVExamenes4 = this.DGVExamenes0;
		size = new System.Drawing.Size(744, 21);
		dGVExamenes4.Size = size;
		this.DGVExamenes0.TabIndex = 237;
		this.DGVExamenes0.Visible = false;
		this.TabPage3.Controls.Add(this._BCargarV);
		this.TabPage3.Controls.Add(this.DGVPrevisiones);
		System.Windows.Forms.TabPage tabPage7 = this.TabPage3;
		location = new System.Drawing.Point(4, 22);
		tabPage7.Location = location;
		this.TabPage3.Name = "TabPage3";
		System.Windows.Forms.TabPage tabPage8 = this.TabPage3;
		size = new System.Drawing.Size(778, 635);
		tabPage8.Size = size;
		this.TabPage3.TabIndex = 2;
		this.TabPage3.Text = "Previsiones";
		this.TabPage3.UseVisualStyleBackColor = true;
		this.TabPage4.Controls.Add(this.Panel1);
		this.TabPage4.Controls.Add(this.DGVIngresos);
		this.TabPage4.Controls.Add(this._BBuscar);
		this.TabPage4.Controls.Add(this.Panel2);
		System.Windows.Forms.TabPage tabPage9 = this.TabPage4;
		location = new System.Drawing.Point(4, 22);
		tabPage9.Location = location;
		this.TabPage4.Name = "TabPage4";
		System.Windows.Forms.TabPage tabPage10 = this.TabPage4;
		size = new System.Drawing.Size(778, 635);
		tabPage10.Size = size;
		this.TabPage4.TabIndex = 3;
		this.TabPage4.Text = "Ingresos";
		this.TabPage4.UseVisualStyleBackColor = true;
		this.TabPage5.Controls.Add(this.DGVPacientes);
		System.Windows.Forms.TabPage tabPage11 = this.TabPage5;
		location = new System.Drawing.Point(4, 22);
		tabPage11.Location = location;
		this.TabPage5.Name = "TabPage5";
		System.Windows.Forms.TabPage tabPage12 = this.TabPage5;
		size = new System.Drawing.Size(778, 635);
		tabPage12.Size = size;
		this.TabPage5.TabIndex = 4;
		this.TabPage5.Text = "Pacientes";
		this.TabPage5.UseVisualStyleBackColor = true;
		this.TabPage6.Controls.Add(this._BLimpiar);
		this.TabPage6.Controls.Add(this.DGVEtiquetas);
		System.Windows.Forms.TabPage tabPage13 = this.TabPage6;
		location = new System.Drawing.Point(4, 22);
		tabPage13.Location = location;
		this.TabPage6.Name = "TabPage6";
		System.Windows.Forms.TabPage tabPage14 = this.TabPage6;
		size = new System.Drawing.Size(778, 635);
		tabPage14.Size = size;
		this.TabPage6.TabIndex = 5;
		this.TabPage6.Text = "Etiquetas";
		this.TabPage6.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bLimpiar = this._BLimpiar;
		location = new System.Drawing.Point(675, 599);
		bLimpiar.Location = location;
		this._BLimpiar.Name = "BLimpiar";
		System.Windows.Forms.Button bLimpiar2 = this._BLimpiar;
		size = new System.Drawing.Size(80, 24);
		bLimpiar2.Size = size;
		this._BLimpiar.TabIndex = 246;
		this._BLimpiar.Text = "Limpiar";
		this._BLimpiar.UseVisualStyleBackColor = true;
		this.DGVEtiquetas.AllowUserToAddRows = false;
		this.DGVEtiquetas.AllowUserToDeleteRows = false;
		this.DGVEtiquetas.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVEtiquetas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVEtiquetas = this.DGVEtiquetas;
		location = new System.Drawing.Point(29, 17);
		dGVEtiquetas.Location = location;
		this.DGVEtiquetas.Name = "DGVEtiquetas";
		this.DGVEtiquetas.RowHeadersWidth = 24;
		this.DGVEtiquetas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVEtiquetas2 = this.DGVEtiquetas;
		size = new System.Drawing.Size(631, 606);
		dGVEtiquetas2.Size = size;
		this.DGVEtiquetas.TabIndex = 245;
		this.DGVPacientes.AllowUserToAddRows = false;
		this.DGVPacientes.AllowUserToDeleteRows = false;
		this.DGVPacientes.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVPacientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVPacientes = this.DGVPacientes;
		location = new System.Drawing.Point(135, 33);
		dGVPacientes.Location = location;
		this.DGVPacientes.Name = "DGVPacientes";
		this.DGVPacientes.RowHeadersWidth = 24;
		this.DGVPacientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVPacientes2 = this.DGVPacientes;
		size = new System.Drawing.Size(482, 571);
		dGVPacientes2.Size = size;
		this.DGVPacientes.TabIndex = 228;
		this.Panel1.BackColor = System.Drawing.Color.Transparent;
		this.Panel1.Controls.Add(this.RBFecha);
		this.Panel1.Controls.Add(this.DTPFecha);
		this.Panel1.Controls.Add(this.RBTodosF);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(17, 5);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(320, 27);
		panel2.Size = size;
		this.Panel1.TabIndex = 245;
		this.RBFecha.AutoSize = true;
		this.RBFecha.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.RadioButton rBFecha = this.RBFecha;
		location = new System.Drawing.Point(6, 5);
		rBFecha.Location = location;
		this.RBFecha.Name = "RBFecha";
		System.Windows.Forms.RadioButton rBFecha2 = this.RBFecha;
		size = new System.Drawing.Size(58, 17);
		rBFecha2.Size = size;
		this.RBFecha.TabIndex = 238;
		this.RBFecha.Text = "Fecha";
		this.RBFecha.UseVisualStyleBackColor = false;
		this.DTPFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFecha = this.DTPFecha;
		location = new System.Drawing.Point(101, 3);
		dTPFecha.Location = location;
		this.DTPFecha.Name = "DTPFecha";
		System.Windows.Forms.DateTimePicker dTPFecha2 = this.DTPFecha;
		size = new System.Drawing.Size(105, 21);
		dTPFecha2.Size = size;
		this.DTPFecha.TabIndex = 232;
		this.RBTodosF.AutoSize = true;
		this.RBTodosF.BackColor = System.Drawing.Color.Transparent;
		this.RBTodosF.Checked = true;
		System.Windows.Forms.RadioButton rBTodosF = this.RBTodosF;
		location = new System.Drawing.Point(259, 5);
		rBTodosF.Location = location;
		this.RBTodosF.Name = "RBTodosF";
		System.Windows.Forms.RadioButton rBTodosF2 = this.RBTodosF;
		size = new System.Drawing.Size(58, 17);
		rBTodosF2.Size = size;
		this.RBTodosF.TabIndex = 237;
		this.RBTodosF.TabStop = true;
		this.RBTodosF.Text = "Todos";
		this.RBTodosF.UseVisualStyleBackColor = false;
		this.DGVIngresos.AllowUserToAddRows = false;
		this.DGVIngresos.AllowUserToDeleteRows = false;
		this.DGVIngresos.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVIngresos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVIngresos = this.DGVIngresos;
		location = new System.Drawing.Point(12, 64);
		dGVIngresos.Location = location;
		this.DGVIngresos.Name = "DGVIngresos";
		this.DGVIngresos.RowHeadersWidth = 24;
		this.DGVIngresos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVIngresos2 = this.DGVIngresos;
		size = new System.Drawing.Size(753, 553);
		dGVIngresos2.Size = size;
		this.DGVIngresos.TabIndex = 243;
		System.Windows.Forms.Button bBuscar = this._BBuscar;
		location = new System.Drawing.Point(349, 19);
		bBuscar.Location = location;
		this._BBuscar.Name = "BBuscar";
		System.Windows.Forms.Button bBuscar2 = this._BBuscar;
		size = new System.Drawing.Size(80, 24);
		bBuscar2.Size = size;
		this._BBuscar.TabIndex = 244;
		this._BBuscar.Text = "Buscar";
		this._BBuscar.UseVisualStyleBackColor = true;
		this.Panel2.BackColor = System.Drawing.Color.Transparent;
		this.Panel2.Controls.Add(this.RBProc);
		this.Panel2.Controls.Add(this.CBProc);
		this.Panel2.Controls.Add(this.RBTodosP);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(17, 31);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(320, 27);
		panel4.Size = size;
		this.Panel2.TabIndex = 246;
		this.RBProc.AutoSize = true;
		this.RBProc.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.RadioButton rBProc = this.RBProc;
		location = new System.Drawing.Point(6, 5);
		rBProc.Location = location;
		this.RBProc.Name = "RBProc";
		System.Windows.Forms.RadioButton rBProc2 = this.RBProc;
		size = new System.Drawing.Size(94, 17);
		rBProc2.Size = size;
		this.RBProc.TabIndex = 240;
		this.RBProc.Text = "Procedencia";
		this.RBProc.UseVisualStyleBackColor = false;
		this.CBProc.BackColor = System.Drawing.SystemColors.Window;
		this.CBProc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBProc.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBProc = this.CBProc;
		location = new System.Drawing.Point(101, 3);
		cBProc.Location = location;
		this.CBProc.Name = "CBProc";
		System.Windows.Forms.ComboBox cBProc2 = this.CBProc;
		size = new System.Drawing.Size(148, 21);
		cBProc2.Size = size;
		this.CBProc.TabIndex = 233;
		this.RBTodosP.AutoSize = true;
		this.RBTodosP.BackColor = System.Drawing.Color.Transparent;
		this.RBTodosP.Checked = true;
		System.Windows.Forms.RadioButton rBTodosP = this.RBTodosP;
		location = new System.Drawing.Point(258, 5);
		rBTodosP.Location = location;
		this.RBTodosP.Name = "RBTodosP";
		System.Windows.Forms.RadioButton rBTodosP2 = this.RBTodosP;
		size = new System.Drawing.Size(58, 17);
		rBTodosP2.Size = size;
		this.RBTodosP.TabIndex = 239;
		this.RBTodosP.TabStop = true;
		this.RBTodosP.Text = "Todas";
		this.RBTodosP.UseVisualStyleBackColor = false;
		System.Windows.Forms.Button bCargarV = this._BCargarV;
		location = new System.Drawing.Point(555, 595);
		bCargarV.Location = location;
		this._BCargarV.Name = "BCargarV";
		System.Windows.Forms.Button bCargarV2 = this._BCargarV;
		size = new System.Drawing.Size(80, 24);
		bCargarV2.Size = size;
		this._BCargarV.TabIndex = 233;
		this._BCargarV.Text = "Cargar";
		this._BCargarV.UseVisualStyleBackColor = true;
		this.DGVPrevisiones.AllowUserToDeleteRows = false;
		this.DGVPrevisiones.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVPrevisiones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVPrevisiones = this.DGVPrevisiones;
		location = new System.Drawing.Point(169, 18);
		dGVPrevisiones.Location = location;
		this.DGVPrevisiones.Name = "DGVPrevisiones";
		this.DGVPrevisiones.RowHeadersWidth = 24;
		this.DGVPrevisiones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVPrevisiones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVPrevisiones2 = this.DGVPrevisiones;
		size = new System.Drawing.Size(378, 600);
		dGVPrevisiones2.Size = size;
		this.DGVPrevisiones.TabIndex = 232;
		System.Windows.Forms.Button bActualizar = this._BActualizar;
		location = new System.Drawing.Point(453, 606);
		bActualizar.Location = location;
		this._BActualizar.Name = "BActualizar";
		System.Windows.Forms.Button bActualizar2 = this._BActualizar;
		size = new System.Drawing.Size(80, 24);
		bActualizar2.Size = size;
		this._BActualizar.TabIndex = 237;
		this._BActualizar.Text = "Actualizar";
		this._BActualizar.UseVisualStyleBackColor = true;
		this.DGVFormatos.AllowUserToDeleteRows = false;
		this.DGVFormatos.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVFormatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVFormatos = this.DGVFormatos;
		location = new System.Drawing.Point(128, 425);
		dGVFormatos.Location = location;
		this.DGVFormatos.Name = "DGVFormatos";
		this.DGVFormatos.RowHeadersVisible = false;
		this.DGVFormatos.RowHeadersWidth = 24;
		this.DGVFormatos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVFormatos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVFormatos2 = this.DGVFormatos;
		size = new System.Drawing.Size(309, 204);
		dGVFormatos2.Size = size;
		this.DGVFormatos.TabIndex = 236;
		System.Windows.Forms.Button bCargarP = this._BCargarP;
		location = new System.Drawing.Point(678, 401);
		bCargarP.Location = location;
		this._BCargarP.Name = "BCargarP";
		System.Windows.Forms.Button bCargarP2 = this._BCargarP;
		size = new System.Drawing.Size(80, 24);
		bCargarP2.Size = size;
		this._BCargarP.TabIndex = 235;
		this._BCargarP.Text = "Cargar";
		this._BCargarP.UseVisualStyleBackColor = true;
		this.DGVProcedencias.AllowUserToDeleteRows = false;
		this.DGVProcedencias.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVProcedencias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVProcedencias = this.DGVProcedencias;
		location = new System.Drawing.Point(21, 19);
		dGVProcedencias.Location = location;
		this.DGVProcedencias.Name = "DGVProcedencias";
		this.DGVProcedencias.RowHeadersWidth = 24;
		this.DGVProcedencias.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVProcedencias.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVProcedencias2 = this.DGVProcedencias;
		size = new System.Drawing.Size(736, 377);
		dGVProcedencias2.Size = size;
		this.DGVProcedencias.TabIndex = 234;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(816, 677);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_MantencionWeb";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Mantención de datos en Web";
		((System.ComponentModel.ISupportInitialize)this._DGVExamenes).EndInit();
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DGVExamenes0).EndInit();
		this.TabPage3.ResumeLayout(false);
		this.TabPage4.ResumeLayout(false);
		this.TabPage5.ResumeLayout(false);
		this.TabPage6.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DGVEtiquetas).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DGVPacientes).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVIngresos).EndInit();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVPrevisiones).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DGVFormatos).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DGVProcedencias).EndInit();
		this.ResumeLayout(false);
	}

	private void ConfiguracionLocal_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		servidorweb = Strings.Mid(MyProject.Forms.Menu00_Base.LWeb.Text, 19);
		FijarColumnas();
		LeerProcedencias();
		if (Operators.CompareString(servidorweb, "", TextCompare: false) != 0)
		{
			LeerExamenesW();
			LeerProcedenciasW();
			LeerPrevisionesW();
			LeerPacientesW();
			LeerIngresosW();
			LeerEtiquetasW();
		}
	}

	public void FijarColumnas()
	{
		DataGridView dGVExamenes = DGVExamenes;
		dGVExamenes.Columns.Clear();
		dGVExamenes.Columns.Add("Codigo", "Codigo");
		dGVExamenes.Columns.Add("Nombre", "Nombre");
		dGVExamenes.Columns.Add("Etiqueta1", "Etiqueta1");
		dGVExamenes.Columns.Add("Etiqueta2", "Etiqueta2");
		dGVExamenes.Columns.Add("Etiqueta3", "Etiqueta3");
		dGVExamenes.Columns.Add("Etiqueta4", "Etiqueta4");
		dGVExamenes.Columns.Add("Etiqueta5", "Etiqueta5");
		dGVExamenes.Columns[0].Width = 95;
		dGVExamenes.Columns[1].Width = 235;
		dGVExamenes.Columns[1].Frozen = true;
		dGVExamenes.Columns[2].Width = 130;
		dGVExamenes.Columns[3].Width = 130;
		dGVExamenes.Columns[4].Width = 65;
		dGVExamenes.Columns[5].Width = 65;
		dGVExamenes.Columns[6].Width = 65;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "actualizar";
		dataGridViewButtonColumn.HeaderText = "!";
		dGVExamenes.Columns.Add(dataGridViewButtonColumn);
		dGVExamenes.Columns[7].Width = 25;
		DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn2.Name = "eliminar";
		dataGridViewButtonColumn2.HeaderText = "-";
		dGVExamenes.Columns.Add(dataGridViewButtonColumn2);
		dGVExamenes.Columns[8].Width = 25;
		dGVExamenes.Columns.Add("actual", "actual");
		dGVExamenes.Columns[9].Visible = false;
		dGVExamenes.Columns.Add("", "");
		dGVExamenes.Columns[10].Width = 18;
		dGVExamenes.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVExamenes = null;
		DataGridView dGVProcedencias = DGVProcedencias;
		dGVProcedencias.Columns.Clear();
		dGVProcedencias.Columns.Add("Codigo", "Codigo");
		dGVProcedencias.Columns.Add("Nombre", "Nombre");
		dGVProcedencias.Columns.Add("Acceso", "Acceso");
		dGVProcedencias.Columns.Add("Prev.", "Prev.");
		dGVProcedencias.Columns.Add("Correl.", "Correl.");
		dGVProcedencias.Columns.Add("Año", "Año");
		dGVProcedencias.Columns.Add("Inicial", "Inicial");
		dGVProcedencias.Columns.Add("Impresora", "Impresora");
		dGVProcedencias.Columns.Add("AjusteX", "AjusteX");
		dGVProcedencias.Columns.Add("formatos", "formatos");
		dGVProcedencias.Columns[0].Width = 60;
		dGVProcedencias.Columns[1].Width = 100;
		dGVProcedencias.Columns[2].Width = 60;
		dGVProcedencias.Columns[3].Width = 50;
		dGVProcedencias.Columns[4].Width = 60;
		dGVProcedencias.Columns[5].Width = 40;
		dGVProcedencias.Columns[6].Width = 60;
		dGVProcedencias.Columns[7].Width = 80;
		dGVProcedencias.Columns[8].Width = 30;
		dGVProcedencias.Columns[9].Visible = false;
		DataGridViewButtonColumn dataGridViewButtonColumn3 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn3.Name = "actualizar";
		dataGridViewButtonColumn3.HeaderText = "!";
		dGVProcedencias.Columns.Add(dataGridViewButtonColumn3);
		dGVProcedencias.Columns[10].Width = 25;
		DataGridViewButtonColumn dataGridViewButtonColumn4 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn4.Name = "eliminar";
		dataGridViewButtonColumn4.HeaderText = "-";
		dGVProcedencias.Columns.Add(dataGridViewButtonColumn4);
		dGVProcedencias.Columns[11].Width = 25;
		dGVProcedencias.Columns.Add("actual", "actual");
		dGVProcedencias.Columns[12].Visible = false;
		dGVProcedencias.Columns.Add("", "");
		dGVProcedencias.Columns[13].Width = 18;
		dGVProcedencias.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVProcedencias = null;
		DataGridView dGVPrevisiones = DGVPrevisiones;
		dGVPrevisiones.Columns.Clear();
		dGVPrevisiones.Columns.Add("Codigo", "Codigo");
		dGVPrevisiones.Columns.Add("Nombre", "Nombre");
		dGVPrevisiones.Columns.Add("Proc.", "Proc.");
		dGVPrevisiones.Columns[0].Width = 60;
		dGVPrevisiones.Columns[1].Width = 100;
		dGVPrevisiones.Columns[2].Width = 60;
		DataGridViewButtonColumn dataGridViewButtonColumn5 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn5.Name = "actualizar";
		dataGridViewButtonColumn5.HeaderText = "!";
		dGVPrevisiones.Columns.Add(dataGridViewButtonColumn5);
		dGVPrevisiones.Columns[3].Width = 25;
		DataGridViewButtonColumn dataGridViewButtonColumn6 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn6.Name = "eliminar";
		dataGridViewButtonColumn6.HeaderText = "-";
		dGVPrevisiones.Columns.Add(dataGridViewButtonColumn6);
		dGVPrevisiones.Columns[4].Width = 25;
		dGVPrevisiones.Columns.Add("actual", "actual");
		dGVPrevisiones.Columns[5].Visible = false;
		dGVPrevisiones.Columns.Add("", "");
		dGVPrevisiones.Columns[6].Width = 18;
		dGVPrevisiones.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVPrevisiones = null;
		DataGridView dGVPacientes = DGVPacientes;
		dGVPacientes.Columns.Clear();
		dGVPacientes.Columns.Add("Ficha", "Ficha");
		dGVPacientes.Columns.Add("Cedula", "Cedula");
		dGVPacientes.Columns.Add("Nombre", "Nombre");
		dGVPacientes.Columns.Add("FechaNac", "FechaNac");
		dGVPacientes.Columns.Add("Edad", "Edad");
		dGVPacientes.Columns.Add("Sexo", "Sexo");
		dGVPacientes.Columns.Add("Proc.", "Proc.");
		dGVPacientes.Columns.Add("Prev.", "Prev.");
		dGVPacientes.Columns[0].Width = 60;
		dGVPacientes.Columns[1].Width = 80;
		dGVPacientes.Columns[2].Width = 120;
		dGVPacientes.Columns[3].Width = 60;
		dGVPacientes.Columns[4].Width = 50;
		dGVPacientes.Columns[5].Width = 50;
		dGVPacientes.Columns[6].Width = 50;
		dGVPacientes.Columns[7].Width = 50;
		DataGridViewButtonColumn dataGridViewButtonColumn7 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn7.Name = "actualizar";
		dataGridViewButtonColumn7.HeaderText = "!";
		dGVPacientes.Columns.Add(dataGridViewButtonColumn7);
		dGVPacientes.Columns[8].Width = 25;
		DataGridViewButtonColumn dataGridViewButtonColumn8 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn8.Name = "eliminar";
		dataGridViewButtonColumn8.HeaderText = "-";
		dGVPacientes.Columns.Add(dataGridViewButtonColumn8);
		dGVPacientes.Columns[9].Width = 25;
		dGVPacientes.Columns.Add("actual", "actual");
		dGVPacientes.Columns[10].Visible = false;
		dGVPacientes.Columns.Add("", "");
		dGVPacientes.Columns[11].Width = 18;
		dGVPacientes.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVPacientes = null;
		DataGridView dGVIngresos = DGVIngresos;
		dGVIngresos.Columns.Clear();
		dGVIngresos.Columns.Add("Fecha", "Fecha");
		dGVIngresos.Columns.Add("Orden", "Orden");
		dGVIngresos.Columns.Add("Ficha", "Ficha");
		dGVIngresos.Columns.Add("Cedula", "Cedula");
		dGVIngresos.Columns.Add("Nombre", "Nombre");
		dGVIngresos.Columns.Add("FechaNac", "FechaNac");
		dGVIngresos.Columns.Add("Edad", "Edad");
		dGVIngresos.Columns.Add("Sexo", "Sexo");
		dGVIngresos.Columns.Add("Proc.", "Proc.");
		dGVIngresos.Columns.Add("Prev.", "Prev.");
		dGVIngresos.Columns.Add("Obs.", "Obs.");
		dGVIngresos.Columns.Add("Exs.", "Exs.");
		dGVIngresos.Columns.Add("Estado", "Estado");
		dGVIngresos.Columns.Add("Hora", "Hora");
		dGVIngresos.Columns.Add("Año", "Año");
		dGVIngresos.Columns[0].Width = 80;
		dGVIngresos.Columns[1].Width = 60;
		dGVIngresos.Columns[1].ReadOnly = true;
		dGVIngresos.Columns[2].Visible = false;
		dGVIngresos.Columns[3].Width = 80;
		dGVIngresos.Columns[4].Width = 120;
		dGVIngresos.Columns[5].Width = 60;
		dGVIngresos.Columns[6].Width = 50;
		dGVIngresos.Columns[7].Width = 50;
		dGVIngresos.Columns[8].Width = 50;
		dGVIngresos.Columns[8].ReadOnly = true;
		dGVIngresos.Columns[9].Width = 50;
		dGVIngresos.Columns[10].Width = 50;
		dGVIngresos.Columns[11].Width = 250;
		dGVIngresos.Columns[12].Width = 50;
		dGVIngresos.Columns[13].Width = 40;
		dGVIngresos.Columns[14].Width = 40;
		DataGridViewButtonColumn dataGridViewButtonColumn9 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn9.Name = "actualizar";
		dataGridViewButtonColumn9.HeaderText = "!";
		dGVIngresos.Columns.Add(dataGridViewButtonColumn9);
		dGVIngresos.Columns[15].Width = 25;
		DataGridViewButtonColumn dataGridViewButtonColumn10 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn10.Name = "eliminar";
		dataGridViewButtonColumn10.HeaderText = "-";
		dGVIngresos.Columns.Add(dataGridViewButtonColumn10);
		dGVIngresos.Columns[16].Width = 25;
		dGVIngresos.Columns.Add("", "");
		dGVIngresos.Columns[17].Width = 18;
		dGVIngresos.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVIngresos = null;
		DataGridView dGVEtiquetas = DGVEtiquetas;
		dGVEtiquetas.Columns.Clear();
		dGVEtiquetas.Columns.Add("item0", "item0");
		dGVEtiquetas.Columns.Add("item1", "item1");
		dGVEtiquetas.Columns.Add("item2", "item2");
		dGVEtiquetas.Columns.Add("item3", "item3");
		dGVEtiquetas.Columns.Add("item4", "item4");
		dGVEtiquetas.Columns.Add("item5", "item5");
		dGVEtiquetas.Columns.Add("item6", "item6");
		dGVEtiquetas.Columns.Add("item7", "item7");
		dGVEtiquetas.Columns.Add("item8", "item8");
		dGVEtiquetas.Columns.Add("item9", "item9");
		dGVEtiquetas.Columns.Add("item10", "item10");
		dGVEtiquetas.Columns.Add("Proc.", "Proc.");
		dGVEtiquetas.Columns.Add("n", "n");
		dGVEtiquetas.Columns[0].Width = 50;
		dGVEtiquetas.Columns[1].Width = 50;
		dGVEtiquetas.Columns[2].Width = 50;
		dGVEtiquetas.Columns[3].Width = 50;
		dGVEtiquetas.Columns[4].Width = 50;
		dGVEtiquetas.Columns[5].Width = 50;
		dGVEtiquetas.Columns[6].Width = 50;
		dGVEtiquetas.Columns[7].Width = 50;
		dGVEtiquetas.Columns[8].Width = 50;
		dGVEtiquetas.Columns[9].Width = 50;
		dGVEtiquetas.Columns[10].Width = 50;
		dGVEtiquetas.Columns[11].Width = 50;
		dGVEtiquetas.Columns[12].Width = 50;
		DataGridViewButtonColumn dataGridViewButtonColumn11 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn11.Name = "actualizar";
		dataGridViewButtonColumn11.HeaderText = "!";
		dGVEtiquetas.Columns.Add(dataGridViewButtonColumn11);
		dGVEtiquetas.Columns[13].Width = 25;
		DataGridViewButtonColumn dataGridViewButtonColumn12 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn12.Name = "eliminar";
		dataGridViewButtonColumn12.HeaderText = "-";
		dGVEtiquetas.Columns.Add(dataGridViewButtonColumn12);
		dGVEtiquetas.Columns[14].Width = 25;
		dGVEtiquetas.Columns.Add("", "");
		dGVEtiquetas.Columns[15].Width = 18;
		dGVEtiquetas.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVEtiquetas = null;
		DataGridView dGVFormatos = DGVFormatos;
		dGVFormatos.Columns.Clear();
		dGVFormatos.Columns.Add("item", "item");
		dGVFormatos.Columns.Add("hab", "hab");
		dGVFormatos.Columns.Add("posX", "posX");
		dGVFormatos.Columns.Add("posY", "posY");
		dGVFormatos.Columns.Add("rot", "rot");
		dGVFormatos.Columns.Add("ancho", "ancho");
		dGVFormatos.Columns.Add("alto", "alto");
		dGVFormatos.Columns.Add("max", "max");
		dGVFormatos.Columns[0].Width = 50;
		dGVFormatos.Columns[1].Width = 30;
		dGVFormatos.Columns[2].Width = 35;
		dGVFormatos.Columns[3].Width = 35;
		dGVFormatos.Columns[4].Width = 35;
		dGVFormatos.Columns[5].Width = 35;
		dGVFormatos.Columns[6].Width = 35;
		dGVFormatos.Columns[7].Width = 35;
		dGVFormatos.Columns.Add("", "");
		dGVFormatos.Columns[8].Width = 18;
		dGVFormatos.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVFormatos = null;
	}

	public void LeerProcedencias()
	{
		CBProc.Items.Clear();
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
					CBProc.Items.Add(oleDbDataReader["nombre"].ToString());
				}
			}
		}
	}

	public void LeerExamenesW()
	{
		DGVExamenes.Rows.Clear();
		SqlConnection sqlConnection = new SqlConnection(servidorweb);
		SqlCommand sqlCommand = new SqlCommand("SELECT * FROM examenes ORDER BY nombre", sqlConnection);
		using (sqlConnection)
		{
			sqlConnection.Open();
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					DGVExamenes.Rows.Add(sqlDataReader["codigo"].ToString(), sqlDataReader["nombre"].ToString(), sqlDataReader["etiqueta1"].ToString(), sqlDataReader["etiqueta2"].ToString(), sqlDataReader["etiqueta3"].ToString(), sqlDataReader["etiqueta4"].ToString(), sqlDataReader["etiqueta5"].ToString(), "!", "-", sqlDataReader["codigo"].ToString());
				}
			}
		}
	}

	public void LeerProcedenciasW()
	{
		DGVProcedencias.Rows.Clear();
		SqlConnection sqlConnection = new SqlConnection(servidorweb);
		SqlCommand sqlCommand = new SqlCommand("SELECT * FROM procedencias ORDER BY codigo", sqlConnection);
		using (sqlConnection)
		{
			sqlConnection.Open();
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					DGVProcedencias.Rows.Add(sqlDataReader["codigo"].ToString(), sqlDataReader["nombre"].ToString(), sqlDataReader["acceso"].ToString(), sqlDataReader["prevision"].ToString(), sqlDataReader["correlativo"].ToString(), sqlDataReader["aa"].ToString(), sqlDataReader["inicial"].ToString(), sqlDataReader["impresora"].ToString(), sqlDataReader["ajustex"].ToString(), sqlDataReader["formatos"].ToString(), "!", "-", sqlDataReader["codigo"].ToString());
				}
			}
		}
	}

	public void LeerPrevisionesW()
	{
		DGVPrevisiones.Rows.Clear();
		SqlConnection sqlConnection = new SqlConnection(servidorweb);
		SqlCommand sqlCommand = new SqlCommand("SELECT * FROM previsiones ORDER BY nombre, procedencia", sqlConnection);
		using (sqlConnection)
		{
			sqlConnection.Open();
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					DGVPrevisiones.Rows.Add(sqlDataReader["codigo"].ToString(), sqlDataReader["nombre"].ToString(), sqlDataReader["procedencia"].ToString(), "!", "-", sqlDataReader["codigo"].ToString());
				}
			}
		}
	}

	public void LeerPacientesW()
	{
		DGVPacientes.Rows.Clear();
		SqlConnection sqlConnection = new SqlConnection(servidorweb);
		SqlCommand sqlCommand = new SqlCommand("SELECT * FROM pacientes ORDER BY nombre", sqlConnection);
		using (sqlConnection)
		{
			sqlConnection.Open();
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					DGVPacientes.Rows.Add(sqlDataReader["ficha"].ToString(), sqlDataReader["cedula"].ToString(), sqlDataReader["nombre"].ToString(), sqlDataReader["fechanac"].ToString(), sqlDataReader["edad"].ToString(), sqlDataReader["sexo"].ToString(), sqlDataReader["procedencia"].ToString(), sqlDataReader["prevision"].ToString(), "!", "-", sqlDataReader["ficha"].ToString());
				}
			}
		}
	}

	public void LeerIngresosW()
	{
		string text = DTPFecha.Value.Day.ToString("00") + "-" + DTPFecha.Value.Month.ToString("00") + "-" + DTPFecha.Value.Year;
		if (RBTodosF.Checked & RBTodosP.Checked)
		{
			sel = "SELECT * FROM ingresos ORDER BY procedencia, orden";
		}
		if (RBFecha.Checked & RBTodosP.Checked)
		{
			sel = "SELECT * FROM ingresos WHERE fecha= '" + text + "' ORDER BY procedencia, orden";
		}
		if (RBTodosF.Checked & RBProc.Checked)
		{
			sel = "SELECT * FROM ingresos WHERE procedencia= '" + Class4.CodigoDe("E1", CBProc.Text) + "' ORDER BY orden";
		}
		if (RBFecha.Checked & RBProc.Checked)
		{
			sel = "SELECT * FROM ingresos WHERE fecha= '" + text + "' AND procedencia= '" + Class4.CodigoDe("E1", CBProc.Text) + "' ORDER BY procedencia, orden";
		}
		DGVIngresos.Rows.Clear();
		SqlConnection sqlConnection = new SqlConnection(servidorweb);
		SqlCommand sqlCommand = new SqlCommand(sel, sqlConnection);
		using (sqlConnection)
		{
			sqlConnection.Open();
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					DGVIngresos.Rows.Add(sqlDataReader["fecha"].ToString(), sqlDataReader["orden"].ToString(), sqlDataReader["ficha"].ToString(), sqlDataReader["cedula"].ToString(), sqlDataReader["paciente"].ToString(), sqlDataReader["fechanac"].ToString(), sqlDataReader["edad"].ToString(), sqlDataReader["sexo"].ToString(), sqlDataReader["procedencia"].ToString(), sqlDataReader["prevision"].ToString(), sqlDataReader["obs"].ToString(), sqlDataReader["examenes"].ToString(), sqlDataReader["estado"].ToString(), sqlDataReader["hora"].ToString(), sqlDataReader["aa"].ToString(), "!", "-");
				}
			}
		}
	}

	public void LeerEtiquetasW()
	{
		DGVEtiquetas.Rows.Clear();
		SqlConnection sqlConnection = new SqlConnection(servidorweb);
		SqlCommand sqlCommand = new SqlCommand("SELECT * FROM etiquetas ORDER BY procedencia, n", sqlConnection);
		using (sqlConnection)
		{
			sqlConnection.Open();
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.HasRows)
			{
				while (sqlDataReader.Read())
				{
					DGVEtiquetas.Rows.Add(sqlDataReader["item0"].ToString(), sqlDataReader["item1"].ToString(), sqlDataReader["item2"].ToString(), sqlDataReader["item3"].ToString(), sqlDataReader["item4"].ToString(), sqlDataReader["item5"].ToString(), sqlDataReader["item6"].ToString(), sqlDataReader["item7"].ToString(), sqlDataReader["item8"].ToString(), sqlDataReader["item9"].ToString(), RuntimeHelpers.GetObjectValue(sqlDataReader["item10"]), sqlDataReader["procedencia"].ToString(), sqlDataReader["n"].ToString(), "!", "-");
				}
			}
		}
	}

	private void BCargarE_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("borrar exámenes actuales y cargar exámenes habilitados?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		SqlConnection sqlConnection = new SqlConnection(servidorweb);
		sqlConnection.Open();
		SqlCommand sqlCommand = new SqlCommand("DELETE FROM examenes", sqlConnection);
		object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo, compacto, categoria FROM examenesdefL WHERE habilitado= 1 ORDER BY codigo", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					sel = "INSERT INTO examenes (codigo, nombre, etiqueta1, etiqueta2, etiqueta3, etiqueta4, etiqueta5) VALUES ('" + oleDbDataReader["codigo"].ToString() + "', '" + oleDbDataReader["compacto"].ToString() + "', '" + oleDbDataReader["categoria"].ToString() + ";;', ';;', ';;', ';;', ';;')";
					sqlCommand = new SqlCommand(sel, sqlConnection);
					objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
				}
			}
		}
		sqlConnection.Close();
		LeerExamenesW();
	}

	private void BCargarP_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("borrar procedencias actuales y cargar procedencias habilitadas?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		SqlConnection sqlConnection = new SqlConnection(servidorweb);
		sqlConnection.Open();
		SqlCommand sqlCommand = new SqlCommand("DELETE FROM procedencias", sqlConnection);
		object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementos1L WHERE habilitado= 1 ORDER BY codigo", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					sel = "INSERT INTO procedencias (codigo, nombre, acceso, prevision, correlativo, aa, inicial, impresora, ajustex, formatos) VALUES ('" + oleDbDataReader["codigo"].ToString() + "', '" + oleDbDataReader["nombre"].ToString() + "', '" + oleDbDataReader["codigo"].ToString() + "00', '', 0, 0, 0, '', 0, '')";
					sqlCommand = new SqlCommand(sel, sqlConnection);
					objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
				}
			}
		}
		sqlConnection.Close();
		LeerProcedenciasW();
	}

	private void BCargarV_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("borrar previsiones actuales y cargar previsiones habilitadas?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		SqlConnection sqlConnection = new SqlConnection(servidorweb);
		sqlConnection.Open();
		SqlCommand sqlCommand = new SqlCommand("DELETE FROM previsiones", sqlConnection);
		object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo, nombre FROM elementosdetL WHERE numero= " + Conversions.ToString(6) + " AND habilitado= 1 ORDER BY codigo", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					sel = "INSERT INTO previsiones (codigo, nombre, procedencia) VALUES ('" + oleDbDataReader["codigo"].ToString() + "', '" + oleDbDataReader["nombre"].ToString() + "', '')";
					sqlCommand = new SqlCommand(sel, sqlConnection);
					objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
				}
			}
		}
		sqlConnection.Close();
		LeerPrevisionesW();
	}

	private void BBuscar_Click(object sender, EventArgs e)
	{
		LeerIngresosW();
	}

	private void BLimpiar_Click(object sender, EventArgs e)
	{
		sel = "DELETE FROM etiquetas";
		SqlConnection sqlConnection = new SqlConnection(servidorweb);
		sqlConnection.Open();
		SqlCommand sqlCommand = new SqlCommand(sel, sqlConnection);
		object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
		sqlConnection.Close();
		LeerEtiquetasW();
	}

	private void BActualizar_Click(object sender, EventArgs e)
	{
		string text = "";
		checked
		{
			int num = DGVFormatos.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(DGVFormatos.Rows[num2].Cells[0].Value, ";"), DGVFormatos.Rows[num2].Cells[1].Value), ";"), DGVFormatos.Rows[num2].Cells[2].Value), ";"), DGVFormatos.Rows[num2].Cells[3].Value), ";"), DGVFormatos.Rows[num2].Cells[4].Value), ";"), DGVFormatos.Rows[num2].Cells[5].Value), ";"), DGVFormatos.Rows[num2].Cells[6].Value), ";"), DGVFormatos.Rows[num2].Cells[7].Value), "\\")));
				num2++;
			}
			sel = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("UPDATE procedencias SET formatos= '" + text, "' WHERE codigo= '"), DGVProcedencias.Rows[DGVProcedencias.CurrentRow.Index].Cells[0].Value), "'"));
			SqlConnection sqlConnection = new SqlConnection(servidorweb);
			sqlConnection.Open();
			SqlCommand sqlCommand = new SqlCommand(sel, sqlConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
			sqlConnection.Close();
		}
	}

	private void DGVExamenes_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 7)
		{
			if (Operators.ConditionalCompareObjectEqual(DGVExamenes.Rows[e.RowIndex].Cells[9].Value, "", TextCompare: false))
			{
				sel = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("INSERT INTO examenes (codigo, nombre, etiqueta1, etiqueta2, etiqueta3, etiqueta4, etiqueta5) VALUES ('", DGVExamenes.Rows[e.RowIndex].Cells[0].Value), "', '"), DGVExamenes.Rows[e.RowIndex].Cells[1].Value), "', '"), DGVExamenes.Rows[e.RowIndex].Cells[2].Value), "', '"), DGVExamenes.Rows[e.RowIndex].Cells[3].Value), "', '"), DGVExamenes.Rows[e.RowIndex].Cells[4].Value), "', '"), DGVExamenes.Rows[e.RowIndex].Cells[5].Value), "', '"), DGVExamenes.Rows[e.RowIndex].Cells[6].Value), "')"));
			}
			else
			{
				sel = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE examenes SET codigo= '", DGVExamenes.Rows[e.RowIndex].Cells[0].Value), "', nombre= '"), DGVExamenes.Rows[e.RowIndex].Cells[1].Value), "', etiqueta1= '"), DGVExamenes.Rows[e.RowIndex].Cells[2].Value), "', etiqueta2= '"), DGVExamenes.Rows[e.RowIndex].Cells[3].Value), "', etiqueta3= '"), DGVExamenes.Rows[e.RowIndex].Cells[4].Value), "', etiqueta4= '"), DGVExamenes.Rows[e.RowIndex].Cells[5].Value), "', etiqueta5= '"), DGVExamenes.Rows[e.RowIndex].Cells[6].Value), "' WHERE codigo= '"), DGVExamenes.Rows[e.RowIndex].Cells[9].Value), "'"));
			}
			SqlConnection sqlConnection = new SqlConnection(servidorweb);
			sqlConnection.Open();
			SqlCommand sqlCommand = new SqlCommand(sel, sqlConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
			sqlConnection.Close();
			DGVExamenes.Rows[e.RowIndex].Cells[9].Value = RuntimeHelpers.GetObjectValue(DGVExamenes.Rows[e.RowIndex].Cells[0].Value);
		}
		if (e.ColumnIndex == 8)
		{
			sel = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM examenes WHERE codigo= '", DGVExamenes.Rows[e.RowIndex].Cells[0].Value), "'"));
			SqlConnection sqlConnection2 = new SqlConnection(servidorweb);
			sqlConnection2.Open();
			SqlCommand sqlCommand2 = new SqlCommand(sel, sqlConnection2);
			object objectValue2 = RuntimeHelpers.GetObjectValue(sqlCommand2.ExecuteScalar());
			sqlConnection2.Close();
			DGVExamenes.Rows[e.RowIndex].Visible = false;
		}
	}

	private void DGVProcedencias_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 10)
		{
			if (Operators.ConditionalCompareObjectEqual(DGVProcedencias.Rows[e.RowIndex].Cells[12].Value, "", TextCompare: false))
			{
				sel = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("INSERT INTO procedencias (codigo, nombre, acceso, prevision, correlativo, aa, inicial, impresora, ajustex, formatos) VALUES ('", DGVProcedencias.Rows[e.RowIndex].Cells[0].Value), "', '"), DGVProcedencias.Rows[e.RowIndex].Cells[1].Value), "', '"), DGVProcedencias.Rows[e.RowIndex].Cells[2].Value), "', '"), DGVProcedencias.Rows[e.RowIndex].Cells[3].Value), "', "), DGVProcedencias.Rows[e.RowIndex].Cells[4].Value), ", "), DGVProcedencias.Rows[e.RowIndex].Cells[5].Value), ", "), DGVProcedencias.Rows[e.RowIndex].Cells[6].Value), ", '"), DGVProcedencias.Rows[e.RowIndex].Cells[7].Value), "', "), DGVProcedencias.Rows[e.RowIndex].Cells[8].Value), ", '')"));
			}
			else
			{
				sel = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE procedencias SET codigo= '", DGVProcedencias.Rows[e.RowIndex].Cells[0].Value), "', nombre= '"), DGVProcedencias.Rows[e.RowIndex].Cells[1].Value), "', acceso= '"), DGVProcedencias.Rows[e.RowIndex].Cells[2].Value), "', prevision= '"), DGVProcedencias.Rows[e.RowIndex].Cells[3].Value), "', correlativo= "), DGVProcedencias.Rows[e.RowIndex].Cells[4].Value), ", aa= "), DGVProcedencias.Rows[e.RowIndex].Cells[5].Value), ", inicial= "), DGVProcedencias.Rows[e.RowIndex].Cells[6].Value), ", impresora= '"), DGVProcedencias.Rows[e.RowIndex].Cells[7].Value), "', ajustex= "), DGVProcedencias.Rows[e.RowIndex].Cells[8].Value), " WHERE codigo= '"), DGVProcedencias.Rows[e.RowIndex].Cells[12].Value), "'"));
			}
			SqlConnection sqlConnection = new SqlConnection(servidorweb);
			sqlConnection.Open();
			SqlCommand sqlCommand = new SqlCommand(sel, sqlConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
			sqlConnection.Close();
			DGVProcedencias.Rows[e.RowIndex].Cells[12].Value = RuntimeHelpers.GetObjectValue(DGVProcedencias.Rows[e.RowIndex].Cells[0].Value);
		}
		if (e.ColumnIndex == 11)
		{
			sel = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM procedencias WHERE codigo= '", DGVProcedencias.Rows[e.RowIndex].Cells[0].Value), "'"));
			SqlConnection sqlConnection2 = new SqlConnection(servidorweb);
			sqlConnection2.Open();
			SqlCommand sqlCommand2 = new SqlCommand(sel, sqlConnection2);
			object objectValue2 = RuntimeHelpers.GetObjectValue(sqlCommand2.ExecuteScalar());
			sqlConnection2.Close();
			DGVProcedencias.Rows[e.RowIndex].Visible = false;
		}
	}

	private void DGVPrevisiones_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 3)
		{
			if (Operators.ConditionalCompareObjectEqual(DGVPrevisiones.Rows[e.RowIndex].Cells[5].Value, "", TextCompare: false))
			{
				sel = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("INSERT INTO previsiones (codigo, nombre, procedencia) VALUES ('", DGVPrevisiones.Rows[e.RowIndex].Cells[0].Value), "', '"), DGVPrevisiones.Rows[e.RowIndex].Cells[1].Value), "', '"), DGVPrevisiones.Rows[e.RowIndex].Cells[2].Value), "')"));
			}
			else
			{
				sel = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE previsiones SET codigo= '", DGVPrevisiones.Rows[e.RowIndex].Cells[0].Value), "', nombre= '"), DGVPrevisiones.Rows[e.RowIndex].Cells[1].Value), "', procedencia= '"), DGVPrevisiones.Rows[e.RowIndex].Cells[2].Value), "' WHERE codigo= '"), DGVPrevisiones.Rows[e.RowIndex].Cells[5].Value), "'"));
			}
			SqlConnection sqlConnection = new SqlConnection(servidorweb);
			sqlConnection.Open();
			SqlCommand sqlCommand = new SqlCommand(sel, sqlConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
			sqlConnection.Close();
			DGVPrevisiones.Rows[e.RowIndex].Cells[5].Value = RuntimeHelpers.GetObjectValue(DGVPrevisiones.Rows[e.RowIndex].Cells[0].Value);
		}
		if (e.ColumnIndex == 4)
		{
			sel = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM previsiones WHERE codigo= '", DGVPrevisiones.Rows[e.RowIndex].Cells[0].Value), "'"));
			SqlConnection sqlConnection2 = new SqlConnection(servidorweb);
			sqlConnection2.Open();
			SqlCommand sqlCommand2 = new SqlCommand(sel, sqlConnection2);
			object objectValue2 = RuntimeHelpers.GetObjectValue(sqlCommand2.ExecuteScalar());
			sqlConnection2.Close();
			DGVPrevisiones.Rows[e.RowIndex].Visible = false;
		}
	}

	private void DGVIngresos_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 15)
		{
			sel = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("UPDATE ingresos SET fecha= '", DGVIngresos.Rows[e.RowIndex].Cells[0].Value), "', estado= '"), DGVIngresos.Rows[e.RowIndex].Cells[12].Value), "' WHERE orden= "), DGVIngresos.Rows[e.RowIndex].Cells[1].Value), " AND aa= "), DGVIngresos.Rows[e.RowIndex].Cells[14].Value), " AND procedencia= '"), DGVIngresos.Rows[e.RowIndex].Cells[8].Value), "'"));
			SqlConnection sqlConnection = new SqlConnection(servidorweb);
			sqlConnection.Open();
			SqlCommand sqlCommand = new SqlCommand(sel, sqlConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
			sqlConnection.Close();
		}
		if (e.ColumnIndex == 16)
		{
			sel = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM ingresos WHERE orden= ", DGVIngresos.Rows[e.RowIndex].Cells[1].Value), " AND aa= "), DGVIngresos.Rows[e.RowIndex].Cells[14].Value), " AND procedencia= '"), DGVIngresos.Rows[e.RowIndex].Cells[8].Value), "'"));
			SqlConnection sqlConnection2 = new SqlConnection(servidorweb);
			sqlConnection2.Open();
			SqlCommand sqlCommand2 = new SqlCommand(sel, sqlConnection2);
			object objectValue2 = RuntimeHelpers.GetObjectValue(sqlCommand2.ExecuteScalar());
			sqlConnection2.Close();
			DGVIngresos.Rows[e.RowIndex].Visible = false;
		}
	}

	private void DGVProcedencias_CurrentCellChanged(object sender, EventArgs e)
	{
		try
		{
			string[] array = DGVProcedencias.Rows[DGVProcedencias.CurrentRow.Index].Cells[8].Value.ToString().Split('\\');
			DGVFormatos.Rows.Clear();
			if (array == null)
			{
				return;
			}
			int num = Information.UBound(array);
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					string[] array2 = array[num2].Split(';');
					if (Information.UBound(array2) == 7)
					{
						DGVFormatos.Rows.Add(array2[0], array2[1], array2[2], array2[3], array2[4], array2[5], array2[6], array2[7], "!");
					}
					num2 = checked(num2 + 1);
					continue;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
