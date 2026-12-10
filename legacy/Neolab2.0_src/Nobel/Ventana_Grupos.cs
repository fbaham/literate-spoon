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
public class Ventana_Grupos : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("LN")]
	private Label _LN;

	[AccessedThroughProperty("DGVExamenes")]
	private DataGridView _DGVExamenes;

	[AccessedThroughProperty("DGVGrupos")]
	private DataGridView _DGVGrupos;

	[AccessedThroughProperty("GBElemento6")]
	private GroupBox _GBElemento6;

	[AccessedThroughProperty("CHHab")]
	private CheckBox _CHHab;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TBCodigo")]
	private TextBox _TBCodigo;

	[AccessedThroughProperty("BModificar")]
	private Button _BModificar;

	[AccessedThroughProperty("BCrear")]
	private Button _BCrear;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("BEliminar")]
	private Button _BEliminar;

	[AccessedThroughProperty("Blistar")]
	private Button _Blistar;

	[AccessedThroughProperty("TBAlc")]
	private TextBox _TBAlc;

	private string servidorlab;

	private bool nuevo;

	private bool proceso;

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
				_DGVExamenes.CellBeginEdit -= DGVAgrupacion_CellBeginEdit;
			}
			_DGVExamenes = value;
			if (_DGVExamenes != null)
			{
				_DGVExamenes.CellBeginEdit += DGVAgrupacion_CellBeginEdit;
			}
		}
	}

	internal virtual DataGridView DGVGrupos
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVGrupos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVGrupos != null)
			{
				_DGVGrupos.CurrentCellChanged -= DGVElemento_CurrentCellChanged;
			}
			_DGVGrupos = value;
			if (_DGVGrupos != null)
			{
				_DGVGrupos.CurrentCellChanged += DGVElemento_CurrentCellChanged;
			}
		}
	}

	internal virtual GroupBox GBElemento6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBElemento6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBElemento6 = value;
		}
	}

	internal virtual CheckBox CHHab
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

	internal virtual TextBox TBCodigo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigo = value;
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

	internal virtual Button Blistar
	{
		[DebuggerNonUserCode]
		get
		{
			return _Blistar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Blistar = value;
		}
	}

	internal virtual TextBox TBAlc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAlc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAlc = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_Grupos()
	{
		Load += Grupos_Load;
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
		this.LN = new System.Windows.Forms.Label();
		this._DGVExamenes = new System.Windows.Forms.DataGridView();
		this._DGVExamenes.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVAgrupacion_CellBeginEdit);
		this._DGVGrupos = new System.Windows.Forms.DataGridView();
		this._DGVGrupos.CurrentCellChanged += new System.EventHandler(this.DGVElemento_CurrentCellChanged);
		this.GBElemento6 = new System.Windows.Forms.GroupBox();
		this.CHHab = new System.Windows.Forms.CheckBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBNombre = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.TBCodigo = new System.Windows.Forms.TextBox();
		this._BModificar = new System.Windows.Forms.Button();
		this._BModificar.Click += new System.EventHandler(this.BModificar_Click);
		this._BCrear = new System.Windows.Forms.Button();
		this._BCrear.Click += new System.EventHandler(this.BCrear_Click);
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this._BEliminar = new System.Windows.Forms.Button();
		this._BEliminar.Click += new System.EventHandler(this.BEliminar_Click);
		this.Blistar = new System.Windows.Forms.Button();
		this.TBAlc = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this._DGVExamenes).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._DGVGrupos).BeginInit();
		this.GBElemento6.SuspendLayout();
		this.SuspendLayout();
		this.LN.AutoSize = true;
		this.LN.BackColor = System.Drawing.Color.Transparent;
		this.LN.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lN = this.LN;
		System.Drawing.Point location = new System.Drawing.Point(53, 242);
		lN.Location = location;
		this.LN.Name = "LN";
		System.Windows.Forms.Label lN2 = this.LN;
		System.Drawing.Size size = new System.Drawing.Size(16, 13);
		lN2.Size = size;
		this.LN.TabIndex = 144;
		this.LN.Text = "#";
		this._DGVExamenes.AllowUserToAddRows = false;
		this._DGVExamenes.AllowUserToDeleteRows = false;
		this._DGVExamenes.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVExamenes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVExamenes = this._DGVExamenes;
		location = new System.Drawing.Point(121, 98);
		dGVExamenes.Location = location;
		this._DGVExamenes.MultiSelect = false;
		this._DGVExamenes.Name = "DGVExamenes";
		this._DGVExamenes.ReadOnly = true;
		this._DGVExamenes.RowHeadersVisible = false;
		this._DGVExamenes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVExamenes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVExamenes2 = this._DGVExamenes;
		size = new System.Drawing.Size(222, 151);
		dGVExamenes2.Size = size;
		this._DGVExamenes.TabIndex = 68;
		this._DGVGrupos.AllowUserToAddRows = false;
		this._DGVGrupos.AllowUserToDeleteRows = false;
		this._DGVGrupos.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVGrupos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVGrupos = this._DGVGrupos;
		location = new System.Drawing.Point(50, 258);
		dGVGrupos.Location = location;
		this._DGVGrupos.Name = "DGVGrupos";
		this._DGVGrupos.ReadOnly = true;
		this._DGVGrupos.RowHeadersWidth = 24;
		this._DGVGrupos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVGrupos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVGrupos2 = this._DGVGrupos;
		size = new System.Drawing.Size(293, 111);
		dGVGrupos2.Size = size;
		this._DGVGrupos.TabIndex = 59;
		this.GBElemento6.BackColor = System.Drawing.Color.Transparent;
		this.GBElemento6.Controls.Add(this.CHHab);
		this.GBElemento6.Controls.Add(this.Label5);
		this.GBElemento6.Controls.Add(this.TBNombre);
		this.GBElemento6.Controls.Add(this.Label7);
		this.GBElemento6.Controls.Add(this.TBCodigo);
		System.Windows.Forms.GroupBox gBElemento = this.GBElemento6;
		location = new System.Drawing.Point(50, 12);
		gBElemento.Location = location;
		this.GBElemento6.Name = "GBElemento6";
		System.Windows.Forms.GroupBox gBElemento2 = this.GBElemento6;
		size = new System.Drawing.Size(308, 80);
		gBElemento2.Size = size;
		this.GBElemento6.TabIndex = 55;
		this.GBElemento6.TabStop = false;
		this.CHHab.AutoSize = true;
		this.CHHab.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHHab = this.CHHab;
		location = new System.Drawing.Point(211, 21);
		cHHab.Location = location;
		this.CHHab.Name = "CHHab";
		System.Windows.Forms.CheckBox cHHab2 = this.CHHab;
		size = new System.Drawing.Size(82, 17);
		cHHab2.Size = size;
		this.CHHab.TabIndex = 62;
		this.CHHab.Text = "Habilitado";
		this.CHHab.UseVisualStyleBackColor = true;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label = this.Label5;
		location = new System.Drawing.Point(9, 50);
		label.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label2 = this.Label5;
		size = new System.Drawing.Size(52, 13);
		label2.Size = size;
		this.Label5.TabIndex = 58;
		this.Label5.Text = "Nombre";
		this.TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		location = new System.Drawing.Point(71, 46);
		tBNombre.Location = location;
		this.TBNombre.MaxLength = 50;
		this.TBNombre.Name = "TBNombre";
		this.TBNombre.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		size = new System.Drawing.Size(222, 23);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 57;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label7;
		location = new System.Drawing.Point(9, 23);
		label3.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label4 = this.Label7;
		size = new System.Drawing.Size(47, 13);
		label4.Size = size;
		this.Label7.TabIndex = 56;
		this.Label7.Text = "Código";
		this.TBCodigo.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigo = this.TBCodigo;
		location = new System.Drawing.Point(71, 19);
		tBCodigo.Location = location;
		this.TBCodigo.MaxLength = 5;
		this.TBCodigo.Name = "TBCodigo";
		this.TBCodigo.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigo2 = this.TBCodigo;
		size = new System.Drawing.Size(56, 23);
		tBCodigo2.Size = size;
		this.TBCodigo.TabIndex = 55;
		System.Windows.Forms.Button bModificar = this._BModificar;
		location = new System.Drawing.Point(129, 375);
		bModificar.Location = location;
		this._BModificar.Name = "BModificar";
		System.Windows.Forms.Button bModificar2 = this._BModificar;
		size = new System.Drawing.Size(67, 24);
		bModificar2.Size = size;
		this._BModificar.TabIndex = 148;
		this._BModificar.Text = "Modificar";
		this._BModificar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCrear = this._BCrear;
		location = new System.Drawing.Point(56, 375);
		bCrear.Location = location;
		this._BCrear.Name = "BCrear";
		System.Windows.Forms.Button bCrear2 = this._BCrear;
		size = new System.Drawing.Size(67, 24);
		bCrear2.Size = size;
		this._BCrear.TabIndex = 147;
		this._BCrear.Text = "Crear";
		this._BCrear.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(275, 375);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(67, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 146;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		this._BCancelar.Visible = false;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(202, 375);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(67, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 145;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._BAceptar.Visible = false;
		System.Windows.Forms.Button bEliminar = this._BEliminar;
		location = new System.Drawing.Point(202, 375);
		bEliminar.Location = location;
		this._BEliminar.Name = "BEliminar";
		System.Windows.Forms.Button bEliminar2 = this._BEliminar;
		size = new System.Drawing.Size(67, 24);
		bEliminar2.Size = size;
		this._BEliminar.TabIndex = 149;
		this._BEliminar.Text = "Eliminar";
		this._BEliminar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button blistar = this.Blistar;
		location = new System.Drawing.Point(275, 375);
		blistar.Location = location;
		this.Blistar.Name = "Blistar";
		System.Windows.Forms.Button blistar2 = this.Blistar;
		size = new System.Drawing.Size(67, 24);
		blistar2.Size = size;
		this.Blistar.TabIndex = 150;
		this.Blistar.Text = "Listar";
		this.Blistar.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBAlc = this.TBAlc;
		location = new System.Drawing.Point(3, 3);
		tBAlc.Location = location;
		this.TBAlc.Name = "TBAlc";
		System.Windows.Forms.TextBox tBAlc2 = this.TBAlc;
		size = new System.Drawing.Size(32, 21);
		tBAlc2.Size = size;
		this.TBAlc.TabIndex = 151;
		this.TBAlc.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(394, 409);
		this.ClientSize = size;
		this.Controls.Add(this.TBAlc);
		this.Controls.Add(this._BModificar);
		this.Controls.Add(this._BCrear);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this._BEliminar);
		this.Controls.Add(this.Blistar);
		this.Controls.Add(this.LN);
		this.Controls.Add(this._DGVGrupos);
		this.Controls.Add(this.GBElemento6);
		this.Controls.Add(this._DGVExamenes);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Grupos";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "SubConjuntos de Exámenes";
		((System.ComponentModel.ISupportInitialize)this._DGVExamenes).EndInit();
		((System.ComponentModel.ISupportInitialize)this._DGVGrupos).EndInit();
		this.GBElemento6.ResumeLayout(false);
		this.GBElemento6.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Grupos_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		FijarColumnas();
		LeerExamenes();
		LeerGrupos();
		DGVGrupos.Focus();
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
		DataGridView dGVGrupos = DGVGrupos;
		dGVGrupos.Columns.Clear();
		dGVGrupos.Columns.Add("Codigo", "Codigo");
		dGVGrupos.Columns.Add("Nombre", "Nombre");
		dGVGrupos.Columns.Add("hab", "hab");
		dGVGrupos.Columns.Add("grupo", "grupo");
		dGVGrupos.Columns.Add("", "");
		dGVGrupos.Columns[0].Width = 50;
		dGVGrupos.Columns[1].Width = 200;
		dGVGrupos.Columns[2].Visible = false;
		dGVGrupos.Columns[3].Visible = false;
		dGVGrupos.Columns[4].Width = 20;
		dGVGrupos = null;
	}

	public void LeerExamenes()
	{
		string cmdText = default;
		if (Operators.CompareString(TBAlc.Text, "T", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE habilitado= 0 ORDER BY nombre";
		}
		if (Operators.CompareString(TBAlc.Text, "H", TextCompare: false) == 0)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE habilitado= 1 ORDER BY nombre";
		}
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
					DGVExamenes.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["compacto"].ToString(), false);
				}
			}
		}
	}

	public void LeerGrupos()
	{
		DGVGrupos.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesgruL WHERE tipo= 'G' AND (habilitado= 0 OR habilitado= 1) ORDER BY nombre", oleDbConnection);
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
							num3 = 99;
						}
						while (num2 <= num3);
						DGVGrupos.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["habilitado"].ToString(), text);
					}
				}
			}
			LN.Text = DGVGrupos.Rows.Count.ToString();
		}
	}

	public void LimpiarTextos()
	{
		TBCodigo.Text = "";
		TBNombre.Text = "";
		CHHab.Checked = false;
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

	private void HabilitarTextos()
	{
		if (nuevo)
		{
			TBCodigo.ReadOnly = false;
		}
		else
		{
			TBCodigo.ReadOnly = true;
		}
		TBNombre.ReadOnly = false;
		CHHab.Enabled = true;
		DGVExamenes.ReadOnly = false;
	}

	private void DesHabilitarTextos()
	{
		TBCodigo.ReadOnly = true;
		TBNombre.ReadOnly = true;
		CHHab.Enabled = false;
		DGVExamenes.ReadOnly = true;
	}

	private void HabilitarBotones()
	{
		BCrear.Visible = true;
		BModificar.Visible = true;
		BEliminar.Visible = true;
		Blistar.Visible = true;
		BAceptar.Visible = false;
		BCancelar.Visible = false;
	}

	private void DesHabilitarBotones()
	{
		BCrear.Visible = false;
		BModificar.Visible = false;
		BEliminar.Visible = false;
		Blistar.Visible = false;
		BAceptar.Visible = true;
		BCancelar.Visible = true;
	}

	public void LeerContenidoElemento()
	{
		checked
		{
			try
			{
				TBCodigo.Text = Conversions.ToString(DGVGrupos.Rows[DGVGrupos.CurrentRow.Index].Cells[0].Value);
				TBNombre.Text = Conversions.ToString(DGVGrupos.Rows[DGVGrupos.CurrentRow.Index].Cells[1].Value);
				if (Operators.ConditionalCompareObjectEqual(DGVGrupos.Rows[DGVGrupos.CurrentRow.Index].Cells[2].Value, "1", TextCompare: false))
				{
					CHHab.Checked = true;
				}
				else
				{
					CHHab.Checked = false;
				}
				string str = Conversions.ToString(DGVGrupos.Rows[DGVGrupos.CurrentRow.Index].Cells[3].Value);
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
				string right51 = Strings.Mid(str, 751, 15).Trim();
				string right52 = Strings.Mid(str, 766, 15).Trim();
				string right53 = Strings.Mid(str, 781, 15).Trim();
				string right54 = Strings.Mid(str, 796, 15).Trim();
				string right55 = Strings.Mid(str, 801, 15).Trim();
				string right56 = Strings.Mid(str, 816, 15).Trim();
				string right57 = Strings.Mid(str, 831, 15).Trim();
				string right58 = Strings.Mid(str, 846, 15).Trim();
				string right59 = Strings.Mid(str, 861, 15).Trim();
				string right60 = Strings.Mid(str, 876, 15).Trim();
				string right61 = Strings.Mid(str, 891, 15).Trim();
				string right62 = Strings.Mid(str, 906, 15).Trim();
				string right63 = Strings.Mid(str, 921, 15).Trim();
				string right64 = Strings.Mid(str, 936, 15).Trim();
				string right65 = Strings.Mid(str, 951, 15).Trim();
				string right66 = Strings.Mid(str, 966, 15).Trim();
				string right67 = Strings.Mid(str, 981, 15).Trim();
				string right68 = Strings.Mid(str, 996, 15).Trim();
				string right69 = Strings.Mid(str, 1011, 15).Trim();
				string right70 = Strings.Mid(str, 1026, 15).Trim();
				string right71 = Strings.Mid(str, 1041, 15).Trim();
				string right72 = Strings.Mid(str, 1056, 15).Trim();
				string right73 = Strings.Mid(str, 1071, 15).Trim();
				string right74 = Strings.Mid(str, 1086, 15).Trim();
				string right75 = Strings.Mid(str, 1101, 15).Trim();
				string right76 = Strings.Mid(str, 1116, 15).Trim();
				string right77 = Strings.Mid(str, 1131, 15).Trim();
				string right78 = Strings.Mid(str, 1146, 15).Trim();
				string right79 = Strings.Mid(str, 1161, 15).Trim();
				string right80 = Strings.Mid(str, 1176, 15).Trim();
				string right81 = Strings.Mid(str, 1191, 15).Trim();
				string right82 = Strings.Mid(str, 1206, 15).Trim();
				string right83 = Strings.Mid(str, 1221, 15).Trim();
				string right84 = Strings.Mid(str, 1236, 15).Trim();
				string right85 = Strings.Mid(str, 1251, 15).Trim();
				string right86 = Strings.Mid(str, 1266, 15).Trim();
				string right87 = Strings.Mid(str, 1281, 15).Trim();
				string right88 = Strings.Mid(str, 1296, 15).Trim();
				string right89 = Strings.Mid(str, 1311, 15).Trim();
				string right90 = Strings.Mid(str, 1326, 15).Trim();
				string right91 = Strings.Mid(str, 1341, 15).Trim();
				string right92 = Strings.Mid(str, 1356, 15).Trim();
				string right93 = Strings.Mid(str, 1371, 15).Trim();
				string right94 = Strings.Mid(str, 1386, 15).Trim();
				string right95 = Strings.Mid(str, 1401, 15).Trim();
				string right96 = Strings.Mid(str, 1416, 15).Trim();
				string right97 = Strings.Mid(str, 1431, 15).Trim();
				string right98 = Strings.Mid(str, 1446, 15).Trim();
				string right99 = Strings.Mid(str, 1661, 15).Trim();
				string right100 = Strings.Mid(str, 1676, 15).Trim();
				int num = DGVExamenes.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						if (Conversions.ToBoolean(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.OrObject(Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right, TextCompare: false), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right2, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right3, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right4, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right5, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right6, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right7, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right8, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right9, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right10, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right11, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right12, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right13, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right14, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right15, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right16, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right17, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right18, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right19, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right20, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right21, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right22, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right23, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right24, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right25, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right26, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right27, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right28, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right29, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right30, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right31, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right32, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right33, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right34, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right35, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right36, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right37, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right38, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right39, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right40, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right41, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right42, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right43, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right44, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right45, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right46, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right47, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right48, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right49, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right50, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right51, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right52, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right53, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right54, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right55, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right56, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right57, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right58, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right59, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right60, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right61, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right62, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right63, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right64, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right65, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right66, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right67, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right68, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right69, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right70, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right71, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right72, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right73, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right74, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right75, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right76, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right77, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right78, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right79, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right80, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right81, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right82, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right83, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right84, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right85, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right86, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right87, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right88, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right89, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right90, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right91, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right92, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right93, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right94, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right95, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right96, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right97, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right98, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right99, TextCompare: false)), Operators.CompareObjectEqual(DGVExamenes.Rows[num2].Cells[0].Value, right100, TextCompare: false))))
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
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BCrear_Click(object sender, EventArgs e)
	{
		proceso = true;
		DesHabilitarBotones();
		nuevo = true;
		LimpiarTextos();
		HabilitarTextos();
		TBCodigo.Focus();
	}

	private void BModificar_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Operators.ConditionalCompareObjectEqual(DGVGrupos.Rows[DGVGrupos.CurrentRow.Index].Cells[0].Value, "", TextCompare: false))
			{
				DesHabilitarBotones();
				nuevo = false;
				HabilitarTextos();
				proceso = true;
				LeerContenidoElemento();
				TBNombre.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		if (nuevo & (Operators.CompareString(TBCodigo.Text, "", TextCompare: false) == 0))
		{
			MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCodigo.Focus();
			return;
		}
		if (Operators.CompareString(TBNombre.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBNombre.Focus();
			return;
		}
		if (nuevo & ExisteCodigo(TBCodigo.Text))
		{
			MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCodigo.Focus();
			return;
		}
		if (ExisteNombre(TBNombre.Text))
		{
			MessageBox.Show("este Nombre ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBNombre.Focus();
			return;
		}
		int num = 0;
		if (CHHab.Checked)
		{
			num = 1;
		}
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
					if (nuevo)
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
				int num6 = 100;
				if (num8 > num6)
				{
					break;
				}
				if (nuevo)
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
			string cmdText = ((!nuevo) ? ("UPDATE examenesgruL SET nombre= '" + TBNombre.Text + "', habilitado= " + Conversions.ToString(num) + text3 + " WHERE codigo= '" + TBCodigo.Text + "'") : ("INSERT INTO examenesgruL (codigo, nombre, seccion, tipo, habilitado" + text + ") VALUES ('" + TBCodigo.Text + "', '" + TBNombre.Text + "', '', 'G', " + Conversions.ToString(num) + text2 + ")"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerGrupos();
			DesHabilitarTextos();
			GBElemento6.Enabled = true;
			DGVGrupos.Enabled = true;
			HabilitarBotones();
			proceso = false;
		}
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		LeerContenidoElemento();
		DesHabilitarTextos();
		GBElemento6.Enabled = true;
		DGVGrupos.Enabled = true;
		DGVExamenes.Visible = true;
		HabilitarBotones();
		proceso = false;
	}

	private void BEliminar_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVGrupos.Rows[DGVGrupos.CurrentRow.Index].Cells[1].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			proceso = true;
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM examenesgruL WHERE codigo= '", DGVGrupos.Rows[DGVGrupos.CurrentRow.Index].Cells[0].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerGrupos();
			proceso = false;
		}
	}

	private void DGVAgrupacion_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex == 1)
		{
			e.Cancel = true;
		}
	}

	private void DGVElemento_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			LeerContenidoElemento();
		}
	}

	public bool ExisteCodigo(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM examenesgruL WHERE codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool ExisteNombre(string compacto)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM examenesgruL WHERE tipo= 'G' AND nombre= '" + compacto + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}
}
