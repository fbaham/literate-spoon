using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_MantencionCitaciones : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("BAplicar")]
	private Button _BAplicar;

	[AccessedThroughProperty("Label36")]
	private Label _Label36;

	[AccessedThroughProperty("DTPFechaI")]
	private DateTimePicker _DTPFechaI;

	[AccessedThroughProperty("DGVCitaciones")]
	private DataGridView _DGVCitaciones;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("RBTodos")]
	private RadioButton _RBTodos;

	[AccessedThroughProperty("DTPFechaF")]
	private DateTimePicker _DTPFechaF;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("RBFecha")]
	private RadioButton _RBFecha;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("RBAnulados")]
	private RadioButton _RBAnulados;

	[AccessedThroughProperty("RBAtendidos")]
	private RadioButton _RBAtendidos;

	[AccessedThroughProperty("RBCitados")]
	private RadioButton _RBCitados;

	[AccessedThroughProperty("BAnular")]
	private Button _BAnular;

	[AccessedThroughProperty("CHTodos")]
	private CheckBox _CHTodos;

	[AccessedThroughProperty("LReg")]
	private Label _LReg;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("RBE")]
	private RadioButton _RBE;

	[AccessedThroughProperty("RBP")]
	private RadioButton _RBP;

	[AccessedThroughProperty("TBCupos")]
	private TextBox _TBCupos;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("BModificar")]
	private Button _BModificar;

	[AccessedThroughProperty("LConfig")]
	private Label _LConfig;

	[AccessedThroughProperty("RBN")]
	private RadioButton _RBN;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("RBG")]
	private RadioButton _RBG;

	[AccessedThroughProperty("RBL")]
	private RadioButton _RBL;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("TBUrgentes")]
	private TextBox _TBUrgentes;

	[AccessedThroughProperty("RBA")]
	private RadioButton _RBA;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TBCweb")]
	private TextBox _TBCweb;

	private string servidorlab;

	private string servidorweb;

	private bool cweb;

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

	internal virtual Label Label36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label36 = value;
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

	internal virtual DataGridView DGVCitaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVCitaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVCitaciones != null)
			{
				_DGVCitaciones.CellBeginEdit -= DGVCitaciones_CellBeginEdit;
			}
			_DGVCitaciones = value;
			if (_DGVCitaciones != null)
			{
				_DGVCitaciones.CellBeginEdit += DGVCitaciones_CellBeginEdit;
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

	internal virtual RadioButton RBTodos
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBTodos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBTodos = value;
		}
	}

	internal virtual DateTimePicker DTPFechaF
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFechaF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFechaF = value;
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

	internal virtual RadioButton RBAnulados
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBAnulados;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBAnulados = value;
		}
	}

	internal virtual RadioButton RBAtendidos
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBAtendidos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBAtendidos = value;
		}
	}

	internal virtual RadioButton RBCitados
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBCitados;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBCitados = value;
		}
	}

	internal virtual Button BAnular
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAnular;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAnular != null)
			{
				_BAnular.Click -= BAnular_Click;
			}
			_BAnular = value;
			if (_BAnular != null)
			{
				_BAnular.Click += BAnular_Click;
			}
		}
	}

	internal virtual CheckBox CHTodos
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHTodos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHTodos != null)
			{
				_CHTodos.CheckedChanged -= CHTodos_CheckedChanged;
			}
			_CHTodos = value;
			if (_CHTodos != null)
			{
				_CHTodos.CheckedChanged += CHTodos_CheckedChanged;
			}
		}
	}

	internal virtual Label LReg
	{
		[DebuggerNonUserCode]
		get
		{
			return _LReg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LReg = value;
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

	internal virtual RadioButton RBE
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBE = value;
		}
	}

	internal virtual RadioButton RBP
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBP = value;
		}
	}

	internal virtual TextBox TBCupos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCupos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCupos = value;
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

	internal virtual Label LConfig
	{
		[DebuggerNonUserCode]
		get
		{
			return _LConfig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LConfig = value;
		}
	}

	internal virtual RadioButton RBN
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBN = value;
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

	internal virtual RadioButton RBG
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBG = value;
		}
	}

	internal virtual RadioButton RBL
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBL = value;
		}
	}

	internal virtual GroupBox GroupBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox4 = value;
		}
	}

	internal virtual TextBox TBUrgentes
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUrgentes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUrgentes = value;
		}
	}

	internal virtual RadioButton RBA
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBA = value;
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

	internal virtual TextBox TBCweb
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCweb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCweb = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_MantencionCitaciones()
	{
		Load += Fechas_Load;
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
		this._BAplicar = new System.Windows.Forms.Button();
		this._BAplicar.Click += new System.EventHandler(this.BAplicar_Click);
		this.Label36 = new System.Windows.Forms.Label();
		this.DTPFechaI = new System.Windows.Forms.DateTimePicker();
		this._DGVCitaciones = new System.Windows.Forms.DataGridView();
		this._DGVCitaciones.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVCitaciones_CellBeginEdit);
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.DTPFechaF = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.RBFecha = new System.Windows.Forms.RadioButton();
		this.RBTodos = new System.Windows.Forms.RadioButton();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.RBAnulados = new System.Windows.Forms.RadioButton();
		this.RBAtendidos = new System.Windows.Forms.RadioButton();
		this.RBCitados = new System.Windows.Forms.RadioButton();
		this._BAnular = new System.Windows.Forms.Button();
		this._BAnular.Click += new System.EventHandler(this.BAnular_Click);
		this._CHTodos = new System.Windows.Forms.CheckBox();
		this._CHTodos.CheckedChanged += new System.EventHandler(this.CHTodos_CheckedChanged);
		this.LReg = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.TBUrgentes = new System.Windows.Forms.TextBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.RBA = new System.Windows.Forms.RadioButton();
		this.RBG = new System.Windows.Forms.RadioButton();
		this.RBL = new System.Windows.Forms.RadioButton();
		this.RBN = new System.Windows.Forms.RadioButton();
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this.TBCupos = new System.Windows.Forms.TextBox();
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this.RBE = new System.Windows.Forms.RadioButton();
		this._BModificar = new System.Windows.Forms.Button();
		this._BModificar.Click += new System.EventHandler(this.BModificar_Click);
		this.RBP = new System.Windows.Forms.RadioButton();
		this.LConfig = new System.Windows.Forms.Label();
		this.TBCweb = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this._DGVCitaciones).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.SuspendLayout();
		this._BAplicar.BackColor = System.Drawing.Color.LemonChiffon;
		this._BAplicar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bAplicar = this._BAplicar;
		System.Drawing.Point location = new System.Drawing.Point(590, 89);
		bAplicar.Location = location;
		this._BAplicar.Name = "BAplicar";
		System.Windows.Forms.Button bAplicar2 = this._BAplicar;
		System.Drawing.Size size = new System.Drawing.Size(70, 24);
		bAplicar2.Size = size;
		this._BAplicar.TabIndex = 239;
		this._BAplicar.Text = "Aplicar";
		this._BAplicar.UseVisualStyleBackColor = false;
		this.Label36.AutoSize = true;
		this.Label36.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label36;
		location = new System.Drawing.Point(38, 56);
		label.Location = location;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label2 = this.Label36;
		size = new System.Drawing.Size(43, 13);
		label2.Size = size;
		this.Label36.TabIndex = 238;
		this.Label36.Text = "Desde";
		this.DTPFechaI.CalendarFont = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFechaI.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFechaI.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaI = this.DTPFechaI;
		location = new System.Drawing.Point(83, 51);
		dTPFechaI.Location = location;
		this.DTPFechaI.Name = "DTPFechaI";
		System.Windows.Forms.DateTimePicker dTPFechaI2 = this.DTPFechaI;
		size = new System.Drawing.Size(121, 22);
		dTPFechaI2.Size = size;
		this.DTPFechaI.TabIndex = 237;
		this._DGVCitaciones.AllowUserToAddRows = false;
		this._DGVCitaciones.AllowUserToDeleteRows = false;
		this._DGVCitaciones.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVCitaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVCitaciones = this._DGVCitaciones;
		location = new System.Drawing.Point(17, 137);
		dGVCitaciones.Location = location;
		this._DGVCitaciones.Name = "DGVCitaciones";
		this._DGVCitaciones.RowHeadersWidth = 24;
		this._DGVCitaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVCitaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVCitaciones2 = this._DGVCitaciones;
		size = new System.Drawing.Size(873, 353);
		dGVCitaciones2.Size = size;
		this._DGVCitaciones.TabIndex = 236;
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this.DTPFechaF);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.RBFecha);
		this.GroupBox1.Controls.Add(this.RBTodos);
		this.GroupBox1.Controls.Add(this.DTPFechaI);
		this.GroupBox1.Controls.Add(this.Label36);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(666, 7);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(223, 106);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 240;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Alcance";
		this.DTPFechaF.CalendarFont = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFechaF.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFechaF.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFechaF = this.DTPFechaF;
		location = new System.Drawing.Point(83, 76);
		dTPFechaF.Location = location;
		this.DTPFechaF.Name = "DTPFechaF";
		System.Windows.Forms.DateTimePicker dTPFechaF2 = this.DTPFechaF;
		size = new System.Drawing.Size(121, 22);
		dTPFechaF2.Size = size;
		this.DTPFechaF.TabIndex = 241;
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(38, 81);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(39, 13);
		label4.Size = size;
		this.Label1.TabIndex = 242;
		this.Label1.Text = "Hasta";
		this.RBFecha.AutoSize = true;
		System.Windows.Forms.RadioButton rBFecha = this.RBFecha;
		location = new System.Drawing.Point(21, 31);
		rBFecha.Location = location;
		this.RBFecha.Name = "RBFecha";
		System.Windows.Forms.RadioButton rBFecha2 = this.RBFecha;
		size = new System.Drawing.Size(129, 17);
		rBFecha2.Size = size;
		this.RBFecha.TabIndex = 240;
		this.RBFecha.Text = "Fecha de Atención";
		this.RBFecha.UseVisualStyleBackColor = true;
		this.RBTodos.AutoSize = true;
		this.RBTodos.Checked = true;
		System.Windows.Forms.RadioButton rBTodos = this.RBTodos;
		location = new System.Drawing.Point(21, 14);
		rBTodos.Location = location;
		this.RBTodos.Name = "RBTodos";
		System.Windows.Forms.RadioButton rBTodos2 = this.RBTodos;
		size = new System.Drawing.Size(58, 17);
		rBTodos2.Size = size;
		this.RBTodos.TabIndex = 239;
		this.RBTodos.TabStop = true;
		this.RBTodos.Text = "Todos";
		this.RBTodos.UseVisualStyleBackColor = true;
		this.GroupBox2.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox2.Controls.Add(this.RBAnulados);
		this.GroupBox2.Controls.Add(this.RBAtendidos);
		this.GroupBox2.Controls.Add(this.RBCitados);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(547, 7);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(112, 74);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 241;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Selección";
		this.RBAnulados.AutoSize = true;
		System.Windows.Forms.RadioButton rBAnulados = this.RBAnulados;
		location = new System.Drawing.Point(19, 51);
		rBAnulados.Location = location;
		this.RBAnulados.Name = "RBAnulados";
		System.Windows.Forms.RadioButton rBAnulados2 = this.RBAnulados;
		size = new System.Drawing.Size(77, 17);
		rBAnulados2.Size = size;
		this.RBAnulados.TabIndex = 2;
		this.RBAnulados.TabStop = true;
		this.RBAnulados.Text = "Anulados";
		this.RBAnulados.UseVisualStyleBackColor = true;
		this.RBAtendidos.AutoSize = true;
		System.Windows.Forms.RadioButton rBAtendidos = this.RBAtendidos;
		location = new System.Drawing.Point(19, 33);
		rBAtendidos.Location = location;
		this.RBAtendidos.Name = "RBAtendidos";
		System.Windows.Forms.RadioButton rBAtendidos2 = this.RBAtendidos;
		size = new System.Drawing.Size(81, 17);
		rBAtendidos2.Size = size;
		this.RBAtendidos.TabIndex = 1;
		this.RBAtendidos.TabStop = true;
		this.RBAtendidos.Text = "Atendidos";
		this.RBAtendidos.UseVisualStyleBackColor = true;
		this.RBCitados.AutoSize = true;
		this.RBCitados.Checked = true;
		System.Windows.Forms.RadioButton rBCitados = this.RBCitados;
		location = new System.Drawing.Point(19, 14);
		rBCitados.Location = location;
		this.RBCitados.Name = "RBCitados";
		System.Windows.Forms.RadioButton rBCitados2 = this.RBCitados;
		size = new System.Drawing.Size(68, 17);
		rBCitados2.Size = size;
		this.RBCitados.TabIndex = 0;
		this.RBCitados.TabStop = true;
		this.RBCitados.Text = "Citados";
		this.RBCitados.UseVisualStyleBackColor = true;
		this._BAnular.BackColor = System.Drawing.Color.LemonChiffon;
		this._BAnular.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bAnular = this._BAnular;
		location = new System.Drawing.Point(684, 499);
		bAnular.Location = location;
		this._BAnular.Name = "BAnular";
		System.Windows.Forms.Button bAnular2 = this._BAnular;
		size = new System.Drawing.Size(70, 24);
		bAnular2.Size = size;
		this._BAnular.TabIndex = 242;
		this._BAnular.Text = "Anular";
		this._BAnular.UseVisualStyleBackColor = false;
		this._CHTodos.AutoSize = true;
		this._CHTodos.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox cHTodos = this._CHTodos;
		location = new System.Drawing.Point(850, 118);
		cHTodos.Location = location;
		this._CHTodos.Name = "CHTodos";
		System.Windows.Forms.CheckBox cHTodos2 = this._CHTodos;
		size = new System.Drawing.Size(59, 17);
		cHTodos2.Size = size;
		this._CHTodos.TabIndex = 243;
		this._CHTodos.Text = "Todos";
		this._CHTodos.UseVisualStyleBackColor = false;
		this.LReg.AutoSize = true;
		this.LReg.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label lReg = this.LReg;
		location = new System.Drawing.Point(28, 120);
		lReg.Location = location;
		this.LReg.Name = "LReg";
		System.Windows.Forms.Label lReg2 = this.LReg;
		size = new System.Drawing.Size(13, 13);
		lReg2.Size = size;
		this.LReg.TabIndex = 244;
		this.LReg.Text = "?";
		this.Panel1.BackColor = System.Drawing.Color.Transparent;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.GroupBox4);
		this.Panel1.Controls.Add(this.GroupBox3);
		this.Panel1.Controls.Add(this.RBN);
		this.Panel1.Controls.Add(this._BCancelar);
		this.Panel1.Controls.Add(this.TBCupos);
		this.Panel1.Controls.Add(this._BAceptar);
		this.Panel1.Controls.Add(this.RBE);
		this.Panel1.Controls.Add(this._BModificar);
		this.Panel1.Controls.Add(this.RBP);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(17, 14);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(508, 98);
		panel2.Size = size;
		this.Panel1.TabIndex = 245;
		this.GroupBox4.Controls.Add(this.Label2);
		this.GroupBox4.Controls.Add(this.TBUrgentes);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(398, 1);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(94, 70);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 252;
		this.GroupBox4.TabStop = false;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(6, 10);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(85, 28);
		label6.Size = size;
		this.Label2.TabIndex = 253;
		this.Label2.Text = "Cupos diarios Urgente";
		this.TBUrgentes.BackColor = System.Drawing.SystemColors.Control;
		this.TBUrgentes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUrgentes.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUrgentes = this.TBUrgentes;
		location = new System.Drawing.Point(31, 40);
		tBUrgentes.Location = location;
		this.TBUrgentes.MaxLength = 3;
		this.TBUrgentes.Name = "TBUrgentes";
		this.TBUrgentes.ReadOnly = true;
		System.Windows.Forms.TextBox tBUrgentes2 = this.TBUrgentes;
		size = new System.Drawing.Size(44, 23);
		tBUrgentes2.Size = size;
		this.TBUrgentes.TabIndex = 252;
		this.TBUrgentes.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GroupBox3.Controls.Add(this.RBA);
		this.GroupBox3.Controls.Add(this.RBG);
		this.GroupBox3.Controls.Add(this.RBL);
		this.GroupBox3.Enabled = false;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(258, 1);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(132, 70);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 250;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Alcance";
		this.RBA.AutoSize = true;
		this.RBA.Enabled = false;
		System.Windows.Forms.RadioButton rBA = this.RBA;
		location = new System.Drawing.Point(13, 48);
		rBA.Location = location;
		this.RBA.Name = "RBA";
		System.Windows.Forms.RadioButton rBA2 = this.RBA;
		size = new System.Drawing.Size(111, 17);
		rBA2.Size = size;
		this.RBA.TabIndex = 3;
		this.RBA.Text = "por agrupación";
		this.RBA.UseVisualStyleBackColor = true;
		this.RBG.AutoSize = true;
		this.RBG.Checked = true;
		this.RBG.Enabled = false;
		System.Windows.Forms.RadioButton rBG = this.RBG;
		location = new System.Drawing.Point(13, 13);
		rBG.Location = location;
		this.RBG.Name = "RBG";
		System.Windows.Forms.RadioButton rBG2 = this.RBG;
		size = new System.Drawing.Size(59, 17);
		rBG2.Size = size;
		this.RBG.TabIndex = 1;
		this.RBG.TabStop = true;
		this.RBG.Text = "global";
		this.RBG.UseVisualStyleBackColor = true;
		this.RBL.AutoSize = true;
		this.RBL.Enabled = false;
		System.Windows.Forms.RadioButton rBL = this.RBL;
		location = new System.Drawing.Point(13, 30);
		rBL.Location = location;
		this.RBL.Name = "RBL";
		System.Windows.Forms.RadioButton rBL2 = this.RBL;
		size = new System.Drawing.Size(117, 17);
		rBL2.Size = size;
		this.RBL.TabIndex = 2;
		this.RBL.Text = "por procedencia";
		this.RBL.UseVisualStyleBackColor = true;
		this.RBN.AutoSize = true;
		this.RBN.Checked = true;
		this.RBN.Enabled = false;
		System.Windows.Forms.RadioButton rBN = this.RBN;
		location = new System.Drawing.Point(12, 8);
		rBN.Location = location;
		this.RBN.Name = "RBN";
		System.Windows.Forms.RadioButton rBN2 = this.RBN;
		size = new System.Drawing.Size(144, 17);
		rBN2.Size = size;
		this.RBN.TabIndex = 249;
		this.RBN.TabStop = true;
		this.RBN.Text = "Cupos sin restricción";
		this.RBN.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(175, 68);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(71, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 248;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		this._BCancelar.Visible = false;
		this.TBCupos.BackColor = System.Drawing.SystemColors.Control;
		this.TBCupos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCupos.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCupos = this.TBCupos;
		location = new System.Drawing.Point(202, 25);
		tBCupos.Location = location;
		this.TBCupos.MaxLength = 3;
		this.TBCupos.Name = "TBCupos";
		this.TBCupos.ReadOnly = true;
		System.Windows.Forms.TextBox tBCupos2 = this.TBCupos;
		size = new System.Drawing.Size(44, 23);
		tBCupos2.Size = size;
		this.TBCupos.TabIndex = 47;
		this.TBCupos.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(102, 68);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(71, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 247;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._BAceptar.Visible = false;
		this.RBE.AutoSize = true;
		this.RBE.Enabled = false;
		System.Windows.Forms.RadioButton rBE = this.RBE;
		location = new System.Drawing.Point(12, 45);
		rBE.Location = location;
		this.RBE.Name = "RBE";
		System.Windows.Forms.RadioButton rBE2 = this.RBE;
		size = new System.Drawing.Size(189, 17);
		rBE2.Size = size;
		this.RBE.TabIndex = 4;
		this.RBE.TabStop = true;
		this.RBE.Text = "Cupos diarios por Exámenes";
		this.RBE.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bModificar = this._BModificar;
		location = new System.Drawing.Point(12, 68);
		bModificar.Location = location;
		this._BModificar.Name = "BModificar";
		System.Windows.Forms.Button bModificar2 = this._BModificar;
		size = new System.Drawing.Size(71, 24);
		bModificar2.Size = size;
		this._BModificar.TabIndex = 246;
		this._BModificar.Text = "Modificar";
		this._BModificar.UseVisualStyleBackColor = true;
		this.RBP.AutoSize = true;
		this.RBP.Enabled = false;
		System.Windows.Forms.RadioButton rBP = this.RBP;
		location = new System.Drawing.Point(12, 27);
		rBP.Location = location;
		this.RBP.Name = "RBP";
		System.Windows.Forms.RadioButton rBP2 = this.RBP;
		size = new System.Drawing.Size(184, 17);
		rBP2.Size = size;
		this.RBP.TabIndex = 3;
		this.RBP.TabStop = true;
		this.RBP.Text = "Cupos diarios por Pacientes";
		this.RBP.UseVisualStyleBackColor = true;
		this.LConfig.AutoSize = true;
		this.LConfig.BackColor = System.Drawing.Color.Transparent;
		this.LConfig.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lConfig = this.LConfig;
		location = new System.Drawing.Point(28, 6);
		lConfig.Location = location;
		this.LConfig.Name = "LConfig";
		System.Windows.Forms.Label lConfig2 = this.LConfig;
		size = new System.Drawing.Size(97, 13);
		lConfig2.Size = size;
		this.LConfig.TabIndex = 246;
		this.LConfig.Text = "Configuración";
		System.Windows.Forms.TextBox tBCweb = this.TBCweb;
		location = new System.Drawing.Point(17, 499);
		tBCweb.Location = location;
		this.TBCweb.Name = "TBCweb";
		System.Windows.Forms.TextBox tBCweb2 = this.TBCweb;
		size = new System.Drawing.Size(38, 21);
		tBCweb2.Size = size;
		this.TBCweb.TabIndex = 247;
		this.TBCweb.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(912, 528);
		this.ClientSize = size;
		this.Controls.Add(this.TBCweb);
		this.Controls.Add(this.LConfig);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.LReg);
		this.Controls.Add(this._CHTodos);
		this.Controls.Add(this._BAnular);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this._BAplicar);
		this.Controls.Add(this._DGVCitaciones);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_MantencionCitaciones";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Mantención Citaciones";
		((System.ComponentModel.ISupportInitialize)this._DGVCitaciones).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Fechas_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		servidorweb = MyProject.Forms.Menu11_Citaciones.LServidorWeb.Text;
		if (Operators.CompareString(TBCweb.Text, "1", TextCompare: false) == 0)
		{
			cweb = true;
		}
		else
		{
			cweb = false;
		}
		LeerParametrizacion();
		FijarColumnas();
	}

	public void FijarColumnas()
	{
		DataGridView dGVCitaciones = DGVCitaciones;
		dGVCitaciones.Columns.Clear();
		dGVCitaciones.Columns.Add("F.Citacion", "F.Citacion");
		dGVCitaciones.Columns[0].Width = 80;
		dGVCitaciones.Columns.Add("Citacion", "Citacion");
		dGVCitaciones.Columns[1].Width = 80;
		dGVCitaciones.Columns.Add("F.Atencion", "F.Atencion");
		dGVCitaciones.Columns[2].Width = 80;
		dGVCitaciones.Columns.Add("F.Recepcion", "F.Recepcion");
		dGVCitaciones.Columns[3].Width = 80;
		dGVCitaciones.Columns.Add("Orden", "Orden");
		dGVCitaciones.Columns[4].Width = 80;
		dGVCitaciones.Columns.Add("Nombre", "Nombre");
		dGVCitaciones.Columns[5].Width = 200;
		dGVCitaciones.Columns.Add("Rut", "Rut");
		dGVCitaciones.Columns[6].Width = 100;
		dGVCitaciones.Columns.Add("Exs.", "Exs.");
		dGVCitaciones.Columns[7].Width = 40;
		dGVCitaciones.Columns.Add("Estado", "Estado");
		dGVCitaciones.Columns[8].Width = 60;
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "Sel";
		dataGridViewCheckBoxColumn.HeaderText = "";
		dGVCitaciones.Columns.Add(dataGridViewCheckBoxColumn);
		dGVCitaciones.Columns[9].Width = 30;
		dGVCitaciones.Columns.Add("unico", "unico");
		dGVCitaciones.Columns[10].Visible = false;
		dGVCitaciones.Columns.Add("", "");
		dGVCitaciones.Columns[11].Width = 18;
		dGVCitaciones.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVCitaciones = null;
	}

	public void LeerParametrizacion()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT cupos, enter FROM parametrosgloL", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				switch (Conversions.ToInteger(oleDbDataReader["cupos"]))
				{
				case -1:
					RBN.Checked = true;
					RBP.Checked = false;
					RBE.Checked = false;
					TBCupos.Text = "";
					break;
				case 0:
					RBN.Checked = false;
					RBP.Checked = false;
					RBE.Checked = true;
					TBCupos.Text = "";
					break;
				default:
					RBN.Checked = false;
					RBP.Checked = true;
					RBE.Checked = false;
					TBCupos.Text = oleDbDataReader["cupos"].ToString();
					break;
				}
				TBUrgentes.Text = oleDbDataReader["enter"].ToString();
			}
		}
	}

	public void LeerCitaciones()
	{
		string connectionString = servidorlab;
		if (cweb)
		{
			connectionString = servidorweb;
		}
		DGVCitaciones.Rows.Clear();
		checked
		{
			int num = DTPFechaI.Value.Year * 10000 + DTPFechaI.Value.Month * 100 + DTPFechaI.Value.Day;
			int num2 = DTPFechaF.Value.Year * 10000 + DTPFechaF.Value.Month * 100 + DTPFechaF.Value.Day;
			string text = "";
			if (RBFecha.Checked)
			{
				text = " AND fatencion>= " + Conversions.ToString(num) + " AND fatencion<= " + Conversions.ToString(num2);
			}
			string text2 = default;
			if (RBCitados.Checked)
			{
				text2 = "estado= 'Citado'";
			}
			if (RBAtendidos.Checked)
			{
				text2 = "estado= 'Atendido'";
			}
			if (RBAnulados.Checked)
			{
				text2 = "estado= 'Anulado'";
			}
			string cmdText = "SELECT * FROM citacionesL WHERE " + text2 + text + " ORDER BY fatencion, citacion";
			OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						DGVCitaciones.Rows.Add(Class4.FechaLegible(oleDbDataReader["fcitacion"].ToString()), oleDbDataReader["citacion"].ToString(), Class4.FechaLegible(oleDbDataReader["fatencion"].ToString()), Class4.FechaLegible(oleDbDataReader["frecepcion"].ToString()), oleDbDataReader["orden"].ToString(), NombreDe(Conversions.ToInteger(oleDbDataReader["idpaciente"].ToString())), RutDe(Conversions.ToInteger(oleDbDataReader["idpaciente"].ToString())), oleDbDataReader["lineas"].ToString(), oleDbDataReader["estado"].ToString(), false, oleDbDataReader["unico"].ToString());
					}
				}
			}
			if (DGVCitaciones.Rows.Count == 1)
			{
				LReg.Text = "1 registro";
			}
			else
			{
				LReg.Text = DGVCitaciones.Rows.Count + " registros";
			}
		}
	}

	private void BAplicar_Click(object sender, EventArgs e)
	{
		LeerCitaciones();
	}

	private void BAnular_Click(object sender, EventArgs e)
	{
		string connectionString = servidorlab;
		if (cweb)
		{
			connectionString = servidorweb;
		}
		if (DGVCitaciones.Rows.Count == 0 || MessageBox.Show("anular citaciones pendientes seleccionadas?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.None)
		{
			return;
		}
		BAnular.Enabled = false;
		int num = 0;
		checked
		{
			int num2 = DGVCitaciones.RowCount - 1;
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
				if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVCitaciones.Rows[num3].Cells[8].Value, "Citado", TextCompare: false), Operators.CompareObjectEqual(DGVCitaciones.Rows[num3].Cells[9].Value, true, TextCompare: false))))
				{
					array = (string[])Utils.CopyArray(array, new string[num + 1]);
					array[num] = Conversions.ToString(Operators.ConcatenateObject("UPDATE citacionesL SET estado= 'Anulado' WHERE unico= ", DGVCitaciones.Rows[num3].Cells[10].Value));
					num++;
				}
				num3++;
			}
			if (num > 0)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
				oleDbConnection.Open();
				int num6 = num - 1;
				int num7 = 0;
				while (true)
				{
					int num8 = num7;
					int num5 = num6;
					if (num8 > num5)
					{
						break;
					}
					OleDbCommand oleDbCommand = new OleDbCommand(array[num7], oleDbConnection);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					num7++;
				}
				oleDbConnection.Close();
			}
			LeerCitaciones();
			BAnular.Enabled = true;
		}
	}

	private void BModificar_Click(object sender, EventArgs e)
	{
		RBN.Enabled = true;
		RBP.Enabled = true;
		RBE.Enabled = true;
		RBG.Enabled = true;
		RBL.Enabled = true;
		RBA.Enabled = true;
		TBCupos.ReadOnly = false;
		TBUrgentes.ReadOnly = false;
		BModificar.Visible = false;
		BAceptar.Visible = true;
		BCancelar.Visible = true;
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		int num = default;
		if (RBN.Checked)
		{
			num = -1;
			TBCupos.Text = "";
		}
		if (RBE.Checked)
		{
			num = 0;
			TBCupos.Text = "";
		}
		if (RBP.Checked)
		{
			if (!Versioned.IsNumeric(TBCupos.Text))
			{
				TBCupos.Text = "1";
			}
			num = Conversions.ToInteger(TBCupos.Text);
		}
		if (!Versioned.IsNumeric(TBUrgentes.Text))
		{
			TBUrgentes.Text = "0";
		}
		int num2 = Conversions.ToInteger(TBUrgentes.Text);
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("UPDATE parametrosgloL SET cupos= " + Conversions.ToString(num) + ", enter= " + Conversions.ToString(num2), oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		RBN.Enabled = false;
		RBP.Enabled = false;
		RBE.Enabled = false;
		RBG.Enabled = false;
		RBL.Enabled = false;
		RBA.Enabled = false;
		TBCupos.ReadOnly = true;
		TBUrgentes.ReadOnly = true;
		BModificar.Visible = true;
		BAceptar.Visible = false;
		BCancelar.Visible = false;
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		LeerParametrizacion();
		RBN.Enabled = false;
		RBP.Enabled = false;
		RBE.Enabled = false;
		RBG.Enabled = false;
		RBL.Enabled = false;
		RBA.Enabled = false;
		TBCupos.ReadOnly = true;
		TBUrgentes.ReadOnly = true;
		BModificar.Visible = true;
		BAceptar.Visible = false;
		BCancelar.Visible = false;
	}

	private void CHTodos_CheckedChanged(object sender, EventArgs e)
	{
		if (DGVCitaciones.Rows.Count == 0)
		{
			return;
		}
		checked
		{
			int num = DGVCitaciones.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					if (CHTodos.Checked)
					{
						DGVCitaciones.Rows[num2].Cells[9].Value = true;
					}
					else
					{
						DGVCitaciones.Rows[num2].Cells[9].Value = false;
					}
					num2++;
					continue;
				}
				break;
			}
		}
	}

	private void DGVCitaciones_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex < 9)
		{
			e.Cancel = true;
		}
	}

	public string NombreDe(int idpac)
	{
		string connectionString = servidorlab;
		if (cweb)
		{
			connectionString = servidorweb;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM pacientesL WHERE id= " + Conversions.ToString(idpac), oleDbConnection);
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

	public string RutDe(int idpac)
	{
		string connectionString = servidorlab;
		if (cweb)
		{
			connectionString = servidorweb;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT cedula FROM pacientesL WHERE id= " + Conversions.ToString(idpac), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["cedula"].ToString();
			}
			return string.Empty;
		}
	}
}
