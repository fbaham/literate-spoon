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
public class Ventana_Eliminados : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("LFHasta")]
	private Label _LFHasta;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("DTPHasta")]
	private DateTimePicker _DTPHasta;

	[AccessedThroughProperty("DTPDesde")]
	private DateTimePicker _DTPDesde;

	[AccessedThroughProperty("BBuscar")]
	private Button _BBuscar;

	[AccessedThroughProperty("BInicio")]
	private Button _BInicio;

	[AccessedThroughProperty("DGVOrdenes")]
	private DataGridView _DGVOrdenes;

	[AccessedThroughProperty("DGVPeticiones")]
	private DataGridView _DGVPeticiones;

	[AccessedThroughProperty("DGVLogsP")]
	private DataGridView _DGVLogsP;

	[AccessedThroughProperty("DGVResultados")]
	private DataGridView _DGVResultados;

	[AccessedThroughProperty("DGVLogsO")]
	private DataGridView _DGVLogsO;

	private string servidorlab;

	private string sel;

	private const int indice = 16;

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

	internal virtual Label LFHasta
	{
		[DebuggerNonUserCode]
		get
		{
			return _LFHasta;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LFHasta = value;
		}
	}

	internal virtual Label Label25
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

	internal virtual DateTimePicker DTPHasta
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPHasta;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPHasta = value;
		}
	}

	internal virtual DateTimePicker DTPDesde
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPDesde;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPDesde = value;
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

	internal virtual DataGridView DGVOrdenes
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVOrdenes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVOrdenes != null)
			{
				_DGVOrdenes.CurrentCellChanged -= DGVOrdenes_CurrentCellChanged;
			}
			_DGVOrdenes = value;
			if (_DGVOrdenes != null)
			{
				_DGVOrdenes.CurrentCellChanged += DGVOrdenes_CurrentCellChanged;
			}
		}
	}

	internal virtual DataGridView DGVPeticiones
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVPeticiones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVPeticiones != null)
			{
				_DGVPeticiones.CurrentCellChanged -= DGVPeticiones_CurrentCellChanged;
			}
			_DGVPeticiones = value;
			if (_DGVPeticiones != null)
			{
				_DGVPeticiones.CurrentCellChanged += DGVPeticiones_CurrentCellChanged;
			}
		}
	}

	internal virtual DataGridView DGVLogsP
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVLogsP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVLogsP = value;
		}
	}

	internal virtual DataGridView DGVResultados
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVResultados;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVResultados = value;
		}
	}

	internal virtual DataGridView DGVLogsO
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVLogsO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVLogsO = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_Eliminados()
	{
		Load += OperacionOrd_Load;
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this._BInicio = new System.Windows.Forms.Button();
		this._BInicio.Click += new System.EventHandler(this.BInicio_Click);
		this.LFHasta = new System.Windows.Forms.Label();
		this.Label25 = new System.Windows.Forms.Label();
		this.DTPHasta = new System.Windows.Forms.DateTimePicker();
		this.DTPDesde = new System.Windows.Forms.DateTimePicker();
		this._BBuscar = new System.Windows.Forms.Button();
		this._BBuscar.Click += new System.EventHandler(this.BBuscar_Click);
		this._DGVOrdenes = new System.Windows.Forms.DataGridView();
		this._DGVOrdenes.CurrentCellChanged += new System.EventHandler(this.DGVOrdenes_CurrentCellChanged);
		this._DGVPeticiones = new System.Windows.Forms.DataGridView();
		this._DGVPeticiones.CurrentCellChanged += new System.EventHandler(this.DGVPeticiones_CurrentCellChanged);
		this.DGVLogsP = new System.Windows.Forms.DataGridView();
		this.DGVResultados = new System.Windows.Forms.DataGridView();
		this.DGVLogsO = new System.Windows.Forms.DataGridView();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVOrdenes).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._DGVPeticiones).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DGVLogsP).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DGVResultados).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DGVLogsO).BeginInit();
		this.SuspendLayout();
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this._BInicio);
		this.GroupBox1.Controls.Add(this.LFHasta);
		this.GroupBox1.Controls.Add(this.Label25);
		this.GroupBox1.Controls.Add(this.DTPHasta);
		this.GroupBox1.Controls.Add(this.DTPDesde);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(12, 159);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(166, 138);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Rango";
		this._BInicio.BackColor = System.Drawing.Color.LightYellow;
		this._BInicio.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bInicio = this._BInicio;
		location = new System.Drawing.Point(138, 46);
		bInicio.Location = location;
		this._BInicio.Name = "BInicio";
		System.Windows.Forms.Button bInicio2 = this._BInicio;
		size = new System.Drawing.Size(22, 23);
		bInicio2.Size = size;
		this._BInicio.TabIndex = 158;
		this._BInicio.Text = "°";
		this._BInicio.UseVisualStyleBackColor = false;
		this.LFHasta.AutoSize = true;
		System.Windows.Forms.Label lFHasta = this.LFHasta;
		location = new System.Drawing.Point(58, 75);
		lFHasta.Location = location;
		this.LFHasta.Name = "LFHasta";
		System.Windows.Forms.Label lFHasta2 = this.LFHasta;
		size = new System.Drawing.Size(17, 13);
		lFHasta2.Size = size;
		this.LFHasta.TabIndex = 54;
		this.LFHasta.Text = "al";
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label = this.Label25;
		location = new System.Drawing.Point(19, 26);
		label.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label2 = this.Label25;
		size = new System.Drawing.Size(111, 13);
		label2.Size = size;
		this.Label25.TabIndex = 53;
		this.Label25.Text = "Fecha de Atención";
		this.DTPHasta.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPHasta = this.DTPHasta;
		location = new System.Drawing.Point(13, 95);
		dTPHasta.Location = location;
		this.DTPHasta.Name = "DTPHasta";
		System.Windows.Forms.DateTimePicker dTPHasta2 = this.DTPHasta;
		size = new System.Drawing.Size(124, 23);
		dTPHasta2.Size = size;
		this.DTPHasta.TabIndex = 52;
		this.DTPDesde.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPDesde = this.DTPDesde;
		location = new System.Drawing.Point(13, 46);
		dTPDesde.Location = location;
		this.DTPDesde.Name = "DTPDesde";
		System.Windows.Forms.DateTimePicker dTPDesde2 = this.DTPDesde;
		size = new System.Drawing.Size(124, 23);
		dTPDesde2.Size = size;
		this.DTPDesde.TabIndex = 51;
		this._BBuscar.BackColor = System.Drawing.Color.OldLace;
		this._BBuscar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bBuscar = this._BBuscar;
		location = new System.Drawing.Point(57, 304);
		bBuscar.Location = location;
		this._BBuscar.Name = "BBuscar";
		System.Windows.Forms.Button bBuscar2 = this._BBuscar;
		size = new System.Drawing.Size(76, 24);
		bBuscar2.Size = size;
		this._BBuscar.TabIndex = 83;
		this._BBuscar.Text = "Buscar";
		this._BBuscar.UseVisualStyleBackColor = false;
		this._DGVOrdenes.AllowUserToAddRows = false;
		this._DGVOrdenes.AllowUserToDeleteRows = false;
		this._DGVOrdenes.AllowUserToResizeRows = false;
		this._DGVOrdenes.BackgroundColor = System.Drawing.Color.Honeydew;
		this._DGVOrdenes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVOrdenes = this._DGVOrdenes;
		location = new System.Drawing.Point(187, 2);
		dGVOrdenes.Location = location;
		this._DGVOrdenes.Name = "DGVOrdenes";
		this._DGVOrdenes.ReadOnly = true;
		this._DGVOrdenes.RowHeadersWidth = 24;
		this._DGVOrdenes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVOrdenes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVOrdenes2 = this._DGVOrdenes;
		size = new System.Drawing.Size(679, 177);
		dGVOrdenes2.Size = size;
		this._DGVOrdenes.TabIndex = 96;
		this._DGVPeticiones.AllowUserToAddRows = false;
		this._DGVPeticiones.AllowUserToDeleteRows = false;
		this._DGVPeticiones.AllowUserToResizeRows = false;
		this._DGVPeticiones.BackgroundColor = System.Drawing.Color.AliceBlue;
		this._DGVPeticiones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVPeticiones = this._DGVPeticiones;
		location = new System.Drawing.Point(187, 262);
		dGVPeticiones.Location = location;
		this._DGVPeticiones.Name = "DGVPeticiones";
		this._DGVPeticiones.ReadOnly = true;
		this._DGVPeticiones.RowHeadersWidth = 24;
		this._DGVPeticiones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVPeticiones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVPeticiones2 = this._DGVPeticiones;
		size = new System.Drawing.Size(679, 177);
		dGVPeticiones2.Size = size;
		this._DGVPeticiones.TabIndex = 97;
		this.DGVLogsP.AllowUserToAddRows = false;
		this.DGVLogsP.AllowUserToDeleteRows = false;
		this.DGVLogsP.AllowUserToResizeRows = false;
		this.DGVLogsP.BackgroundColor = System.Drawing.Color.Lavender;
		this.DGVLogsP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVLogsP = this.DGVLogsP;
		location = new System.Drawing.Point(187, 622);
		dGVLogsP.Location = location;
		this.DGVLogsP.Name = "DGVLogsP";
		this.DGVLogsP.ReadOnly = true;
		this.DGVLogsP.RowHeadersWidth = 24;
		this.DGVLogsP.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVLogsP.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVLogsP2 = this.DGVLogsP;
		size = new System.Drawing.Size(679, 67);
		dGVLogsP2.Size = size;
		this.DGVLogsP.TabIndex = 98;
		this.DGVResultados.AllowUserToAddRows = false;
		this.DGVResultados.AllowUserToDeleteRows = false;
		this.DGVResultados.AllowUserToResizeRows = false;
		this.DGVResultados.BackgroundColor = System.Drawing.Color.OldLace;
		this.DGVResultados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVResultados = this.DGVResultados;
		location = new System.Drawing.Point(187, 442);
		dGVResultados.Location = location;
		this.DGVResultados.Name = "DGVResultados";
		this.DGVResultados.ReadOnly = true;
		this.DGVResultados.RowHeadersWidth = 24;
		this.DGVResultados.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVResultados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVResultados2 = this.DGVResultados;
		size = new System.Drawing.Size(679, 177);
		dGVResultados2.Size = size;
		this.DGVResultados.TabIndex = 99;
		this.DGVLogsO.AllowUserToAddRows = false;
		this.DGVLogsO.AllowUserToDeleteRows = false;
		this.DGVLogsO.AllowUserToResizeRows = false;
		this.DGVLogsO.BackgroundColor = System.Drawing.Color.Lavender;
		this.DGVLogsO.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVLogsO = this.DGVLogsO;
		location = new System.Drawing.Point(187, 182);
		dGVLogsO.Location = location;
		this.DGVLogsO.Name = "DGVLogsO";
		this.DGVLogsO.ReadOnly = true;
		this.DGVLogsO.RowHeadersWidth = 24;
		this.DGVLogsO.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVLogsO.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVLogsO2 = this.DGVLogsO;
		size = new System.Drawing.Size(679, 67);
		dGVLogsO2.Size = size;
		this.DGVLogsO.TabIndex = 100;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(879, 702);
		this.ClientSize = size;
		this.Controls.Add(this.DGVLogsO);
		this.Controls.Add(this.DGVResultados);
		this.Controls.Add(this.DGVLogsP);
		this.Controls.Add(this._DGVPeticiones);
		this.Controls.Add(this._DGVOrdenes);
		this.Controls.Add(this._BBuscar);
		this.Controls.Add(this.GroupBox1);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Eliminados";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Registros eliminados";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVOrdenes).EndInit();
		((System.ComponentModel.ISupportInitialize)this._DGVPeticiones).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DGVLogsP).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DGVResultados).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DGVLogsO).EndInit();
		this.ResumeLayout(false);
	}

	private void OperacionOrd_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		FijarColumnas();
		DGVOrdenes.Rows.Clear();
		DGVPeticiones.Rows.Clear();
		DGVResultados.Rows.Clear();
		DGVLogsO.Rows.Clear();
		DGVLogsP.Rows.Clear();
	}

	private void BBuscar_Click(object sender, EventArgs e)
	{
		LeerSeleccion();
	}

	private void BInicio_Click(object sender, EventArgs e)
	{
		DTPDesde.Value = Conversions.ToDate(Class4.FechaInicio());
	}

	public void FijarColumnas()
	{
		DataGridView dGVOrdenes = DGVOrdenes;
		dGVOrdenes.Columns.Clear();
		dGVOrdenes.Columns.Add("fecha", "fecha");
		dGVOrdenes.Columns.Add("orden", "orden");
		dGVOrdenes.Columns.Add("nombre", "nombre");
		dGVOrdenes.Columns.Add("estado", "estado");
		dGVOrdenes.Columns.Add("eliminacion", "eliminacion");
		dGVOrdenes.Columns.Add("usuario", "usuario");
		dGVOrdenes.Columns.Add("pc", "pc");
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "Recuperar";
		dataGridViewButtonColumn.HeaderText = "+";
		dGVOrdenes.Columns.Add(dataGridViewButtonColumn);
		dGVOrdenes.Columns.Add("unico", "unico");
		dGVOrdenes.Columns.Add("tabla", "tabla");
		dGVOrdenes.Columns.Add("", "");
		dGVOrdenes.Columns[0].Width = 78;
		dGVOrdenes.Columns[1].Width = 79;
		dGVOrdenes.Columns[2].Width = 160;
		dGVOrdenes.Columns[3].Width = 70;
		dGVOrdenes.Columns[4].Width = 120;
		dGVOrdenes.Columns[5].Width = 80;
		dGVOrdenes.Columns[6].Width = 25;
		dGVOrdenes.Columns[7].Width = 25;
		dGVOrdenes.Columns[8].Visible = false;
		dGVOrdenes.Columns[9].Visible = false;
		dGVOrdenes.Columns[10].Width = 18;
		dGVOrdenes.RowsDefaultCellStyle.BackColor = Color.White;
		dGVOrdenes.AlternatingRowsDefaultCellStyle.BackColor = Color.Honeydew;
		dGVOrdenes = null;
		DataGridView dGVPeticiones = DGVPeticiones;
		dGVPeticiones.Columns.Add("#", "#");
		dGVPeticiones.Columns.Add("codigo", "codigo");
		dGVPeticiones.Columns.Add("examen", "examen");
		dGVPeticiones.Columns.Add("estado", "estado");
		dGVPeticiones.Columns.Add("eliminacion", "eliminacion");
		dGVPeticiones.Columns.Add("usuario", "usuario");
		dGVPeticiones.Columns.Add("pc", "pc");
		DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn2.Name = "Recuperar";
		dataGridViewButtonColumn2.HeaderText = "+";
		dGVPeticiones.Columns.Add(dataGridViewButtonColumn2);
		dGVPeticiones.Columns.Add("unico", "unico");
		dGVPeticiones.Columns.Add("tabla", "tabla");
		dGVPeticiones.Columns.Add("", "");
		dGVPeticiones.Columns[0].Width = 25;
		dGVPeticiones.Columns[1].Width = 90;
		dGVPeticiones.Columns[2].Width = 200;
		dGVPeticiones.Columns[3].Width = 70;
		dGVPeticiones.Columns[4].Width = 120;
		dGVPeticiones.Columns[5].Width = 80;
		dGVPeticiones.Columns[6].Width = 25;
		dGVPeticiones.Columns[7].Width = 25;
		dGVPeticiones.Columns[8].Visible = false;
		dGVPeticiones.Columns[9].Visible = false;
		dGVPeticiones.Columns[10].Width = 18;
		dGVPeticiones.RowsDefaultCellStyle.BackColor = Color.White;
		dGVPeticiones.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVPeticiones = null;
		DataGridView dGVResultados = DGVResultados;
		dGVResultados.Columns.Add("examen", "examen");
		dGVResultados.Columns.Add("resultado", "resultado");
		dGVResultados.Columns.Add("!", "!");
		dGVResultados.Columns.Add("unidad", "unidad");
		dGVResultados.Columns.Add("valor ref.", "valor ref.");
		dGVResultados.Columns.Add("metodo", "metodo");
		dGVResultados.Columns.Add("", "");
		dGVResultados.Columns[0].Width = 170;
		dGVResultados.Columns[1].Width = 125;
		dGVResultados.Columns[2].Width = 30;
		dGVResultados.Columns[3].Width = 70;
		dGVResultados.Columns[4].Width = 140;
		dGVResultados.Columns[5].Width = 100;
		dGVResultados.Columns[6].Width = 18;
		dGVResultados.RowsDefaultCellStyle.BackColor = Color.White;
		dGVResultados.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVResultados = null;
		DataGridView dGVLogsO = DGVLogsO;
		dGVLogsO.Columns.Add("#", "#");
		dGVLogsO.Columns.Add("fecha", "fecha");
		dGVLogsO.Columns.Add("accion", "accion");
		dGVLogsO.Columns.Add("detalle", "detalle");
		dGVLogsO.Columns.Add("eliminacion", "eliminacion");
		dGVLogsO.Columns.Add("usuario", "usuario");
		dGVLogsO.Columns.Add("pc", "pc");
		DataGridViewButtonColumn dataGridViewButtonColumn3 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn3.Name = "Recuperar";
		dataGridViewButtonColumn3.HeaderText = "+";
		dGVLogsO.Columns.Add(dataGridViewButtonColumn3);
		dGVLogsO.Columns.Add("unico", "unico");
		dGVLogsO.Columns.Add("tabla", "tabla");
		dGVLogsO.Columns.Add("", "");
		dGVLogsO.Columns[0].Width = 25;
		dGVLogsO.Columns[1].Width = 120;
		dGVLogsO.Columns[2].Width = 80;
		dGVLogsO.Columns[3].Width = 155;
		dGVLogsO.Columns[4].Width = 120;
		dGVLogsO.Columns[5].Width = 80;
		dGVLogsO.Columns[6].Width = 30;
		dGVLogsO.Columns[7].Width = 25;
		dGVLogsO.Columns[8].Visible = false;
		dGVLogsO.Columns[9].Visible = false;
		dGVLogsO.Columns[10].Width = 18;
		dGVLogsO.RowsDefaultCellStyle.BackColor = Color.White;
		dGVLogsO.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVLogsO = null;
		DataGridView dGVLogsP = DGVLogsP;
		dGVLogsP.Columns.Add("#", "#");
		dGVLogsP.Columns.Add("fecha", "fecha");
		dGVLogsP.Columns.Add("accion", "accion");
		dGVLogsP.Columns.Add("detalle", "detalle");
		dGVLogsP.Columns.Add("eliminacion", "eliminacion");
		dGVLogsP.Columns.Add("usuario", "usuario");
		dGVLogsP.Columns.Add("pc", "pc");
		DataGridViewButtonColumn dataGridViewButtonColumn4 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn4.Name = "Recuperar";
		dataGridViewButtonColumn4.HeaderText = "+";
		dGVLogsP.Columns.Add(dataGridViewButtonColumn4);
		dGVLogsP.Columns.Add("unico", "unico");
		dGVLogsP.Columns.Add("tabla", "tabla");
		dGVLogsP.Columns.Add("", "");
		dGVLogsP.Columns[0].Width = 25;
		dGVLogsP.Columns[1].Width = 120;
		dGVLogsP.Columns[2].Width = 80;
		dGVLogsP.Columns[3].Width = 155;
		dGVLogsP.Columns[4].Width = 120;
		dGVLogsP.Columns[5].Width = 80;
		dGVLogsP.Columns[6].Width = 30;
		dGVLogsP.Columns[7].Width = 25;
		dGVLogsP.Columns[8].Visible = false;
		dGVLogsP.Columns[9].Visible = false;
		dGVLogsP.Columns[10].Width = 18;
		dGVLogsP.RowsDefaultCellStyle.BackColor = Color.White;
		dGVLogsP.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVLogsP = null;
	}

	public void LeerSeleccion()
	{
		int year = DTPDesde.Value.Year;
		int month = DTPDesde.Value.Month;
		int day = DTPDesde.Value.Day;
		int year2 = DTPHasta.Value.Year;
		int month2 = DTPHasta.Value.Month;
		int day2 = DTPHasta.Value.Day;
		checked
		{
			int num = year * 10000 + month * 100 + day;
			int num2 = year2 * 10000 + month2 * 100 + day2;
			DGVOrdenes.Rows.Clear();
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesdelL WHERE fatencion>= " + Conversions.ToString(num) + " AND fatencion<= " + Conversions.ToString(num2) + " ORDER by fatencion, orden", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						string text = "";
						if (Operators.CompareString(oleDbDataReader["estado"].ToString(), "Eliminado", TextCompare: false) == 0)
						{
							text = "+";
						}
						string[] array = oleDbDataReader["eliminacion"].ToString().Split(';');
						DGVOrdenes.Rows.Add(oleDbDataReader["fecha"].ToString(), oleDbDataReader["orden"].ToString(), PacienteDe(Conversions.ToInteger(oleDbDataReader["idpaciente"].ToString())), oleDbDataReader["estado"].ToString(), Class4.FechaLegible(array[0]), Class4.NombreDeUsuario(array[1]), array[2], text, oleDbDataReader["unico"].ToString(), Strings.Mid(oleDbDataReader["fatencion"].ToString(), 1, 6));
					}
				}
			}
			DGVPeticiones.Rows.Clear();
			DGVResultados.Rows.Clear();
			DGVLogsO.Rows.Clear();
			DGVLogsP.Rows.Clear();
		}
	}

	public void MostrarExamenes(int unico, string tabla)
	{
		DGVPeticiones.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesdelL WHERE unico= " + Conversions.ToString(unico) + " ORDER by linea", oleDbConnection);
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
				string text = "";
				if (Operators.CompareString(oleDbDataReader["estado"].ToString(), "Eliminado", TextCompare: false) == 0)
				{
					text = "+";
				}
				string[] array = oleDbDataReader["eliminacion"].ToString().Split(';');
				DGVPeticiones.Rows.Add(oleDbDataReader["linea"].ToString(), oleDbDataReader["examen"].ToString(), Class4.NombreDe("P", oleDbDataReader["examen"].ToString(), "compacto"), oleDbDataReader["estado"].ToString(), Class4.FechaLegible(array[0]), Class4.NombreDeUsuario(array[1]), array[2], text, oleDbDataReader["unico"].ToString(), tabla);
			}
		}
	}

	public void MostrarLogO(int unico, string tabla)
	{
		DGVLogsO.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM logsdelL WHERE unico= " + Conversions.ToString(unico) + " AND linea= 0 ORDER by fecha", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					string text = "+";
					string[] array = oleDbDataReader["eliminacion"].ToString().Split(';');
					DGVLogsO.Rows.Add(oleDbDataReader["linea"].ToString(), Class4.FechaLegible(oleDbDataReader["fecha"].ToString()), oleDbDataReader["accion"].ToString(), oleDbDataReader["detalle"].ToString(), Class4.FechaLegible(array[0]), Class4.NombreDeUsuario(array[1]), array[2], text, oleDbDataReader["unico"].ToString(), tabla);
				}
			}
		}
	}

	public void MostrarLogP(int linea, int unico, string tabla)
	{
		DGVLogsP.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM logsdelL WHERE unico= " + Conversions.ToString(unico) + " AND linea= " + Conversions.ToString(linea) + " ORDER by fecha", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					string text = "+";
					string[] array = oleDbDataReader["eliminacion"].ToString().Split(';');
					DGVLogsP.Rows.Add(oleDbDataReader["linea"].ToString(), Class4.FechaLegible(oleDbDataReader["fecha"].ToString()), oleDbDataReader["accion"].ToString(), oleDbDataReader["detalle"].ToString(), Class4.FechaLegible(array[0]), Class4.NombreDeUsuario(array[1]), array[2], text, oleDbDataReader["unico"].ToString(), tabla);
				}
			}
		}
	}

	public void MostrarResultados(int linea, int unico, string tabla)
	{
		DGVResultados.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesdelL WHERE unico= " + Conversions.ToString(unico) + " AND linea= " + Conversions.ToString(linea), oleDbConnection);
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
				while (oleDbDataReader.Read())
				{
					int num = Conversions.ToInteger(oleDbDataReader["lineas"]);
					int num2 = 1;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						string[] array = oleDbDataReader[num2 + 16].ToString().Split('|');
						if (Operators.CompareString(array[0], "1", TextCompare: false) == 0)
						{
							DGVResultados.Rows.Add(Class4.NombreDe("P", array[2].Trim(), "compacto"), array[3], array[9], array[4], array[5], array[6]);
						}
						else
						{
							DGVResultados.Rows.Add("", array[3], "", "", array[5], "");
						}
						num2++;
					}
				}
			}
		}
	}

	private void DGVOrdenes_CurrentCellChanged(object sender, EventArgs e)
	{
		try
		{
			MostrarExamenes(Conversions.ToInteger(DGVOrdenes.Rows[DGVOrdenes.CurrentRow.Index].Cells[8].Value), Conversions.ToString(DGVOrdenes.Rows[DGVOrdenes.CurrentRow.Index].Cells[9].Value));
			MostrarLogO(Conversions.ToInteger(DGVOrdenes.Rows[DGVOrdenes.CurrentRow.Index].Cells[8].Value), Conversions.ToString(DGVOrdenes.Rows[DGVOrdenes.CurrentRow.Index].Cells[9].Value));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void DGVPeticiones_CurrentCellChanged(object sender, EventArgs e)
	{
		try
		{
			MostrarLogP(Conversions.ToInteger(DGVPeticiones.Rows[DGVPeticiones.CurrentRow.Index].Cells[0].Value), Conversions.ToInteger(DGVPeticiones.Rows[DGVPeticiones.CurrentRow.Index].Cells[8].Value), Conversions.ToString(DGVPeticiones.Rows[DGVPeticiones.CurrentRow.Index].Cells[9].Value));
			MostrarResultados(Conversions.ToInteger(DGVPeticiones.Rows[DGVPeticiones.CurrentRow.Index].Cells[0].Value), Conversions.ToInteger(DGVPeticiones.Rows[DGVPeticiones.CurrentRow.Index].Cells[8].Value), Conversions.ToString(DGVPeticiones.Rows[DGVPeticiones.CurrentRow.Index].Cells[9].Value));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public string CedulaDe(int codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT cedula FROM pacientesL WHERE id= " + Conversions.ToString(codigo), oleDbConnection);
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

	public string PacienteDe(int codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM pacientesL WHERE id= " + Conversions.ToString(codigo), oleDbConnection);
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
}
