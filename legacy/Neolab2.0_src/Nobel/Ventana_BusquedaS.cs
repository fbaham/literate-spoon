using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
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
public class Ventana_BusquedaS : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("TBNombreS")]
	private TextBox _TBNombreS;

	[AccessedThroughProperty("TBId")]
	private TextBox _TBId;

	[AccessedThroughProperty("TBOk")]
	private TextBox _TBOk;

	[AccessedThroughProperty("BAsignar")]
	private Button _BAsignar;

	[AccessedThroughProperty("BBuscar")]
	private Button _BBuscar;

	[AccessedThroughProperty("DGVPacientes")]
	private DataGridView _DGVPacientes;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	private string servidorlab;

	private string perfil;

	private bool proceso;

	private BindingSource BindingSourceSel;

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

	internal virtual TextBox TBNombreS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreS = value;
		}
	}

	internal virtual TextBox TBId
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBId = value;
		}
	}

	internal virtual TextBox TBOk
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBOk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBOk = value;
		}
	}

	internal virtual Button BAsignar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAsignar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAsignar != null)
			{
				_BAsignar.Click -= BAsignar_Click;
			}
			_BAsignar = value;
			if (_BAsignar != null)
			{
				_BAsignar.Click += BAsignar_Click;
			}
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
			if (_DGVPacientes != null)
			{
				_DGVPacientes.CurrentCellChanged -= DGVPacientes_CurrentCellChanged;
				_DGVPacientes.CellContentClick -= DGVPacientes_CellContentClick;
			}
			_DGVPacientes = value;
			if (_DGVPacientes != null)
			{
				_DGVPacientes.CurrentCellChanged += DGVPacientes_CurrentCellChanged;
				_DGVPacientes.CellContentClick += DGVPacientes_CellContentClick;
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
			if (_TBNombre != null)
			{
				_TBNombre.KeyPress -= TBNombre_KeyPress;
			}
			_TBNombre = value;
			if (_TBNombre != null)
			{
				_TBNombre.KeyPress += TBNombre_KeyPress;
			}
		}
	}

	public Ventana_BusquedaS()
	{
		Activated += Ventana_Busqueda_Activated;
		Load += VentanaBusqueda_Load;
		__ENCList.Add(new WeakReference(this));
		BindingSourceSel = new BindingSource();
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
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.TBNombreS = new System.Windows.Forms.TextBox();
		this.TBId = new System.Windows.Forms.TextBox();
		this.TBOk = new System.Windows.Forms.TextBox();
		this._BAsignar = new System.Windows.Forms.Button();
		this._BAsignar.Click += new System.EventHandler(this.BAsignar_Click);
		this._BBuscar = new System.Windows.Forms.Button();
		this._BBuscar.Click += new System.EventHandler(this.BBuscar_Click);
		this._DGVPacientes = new System.Windows.Forms.DataGridView();
		this._DGVPacientes.CurrentCellChanged += new System.EventHandler(this.DGVPacientes_CurrentCellChanged);
		this._DGVPacientes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVPacientes_CellContentClick);
		this.Label1 = new System.Windows.Forms.Label();
		this._TBNombre = new System.Windows.Forms.TextBox();
		this._TBNombre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBNombre_KeyPress);
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVPacientes).BeginInit();
		this.SuspendLayout();
		this.GroupBox3.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox3.Controls.Add(this.TBNombreS);
		this.GroupBox3.Controls.Add(this.TBId);
		this.GroupBox3.Controls.Add(this.TBOk);
		this.GroupBox3.Controls.Add(this._BAsignar);
		this.GroupBox3.Controls.Add(this._BBuscar);
		this.GroupBox3.Controls.Add(this._DGVPacientes);
		this.GroupBox3.Controls.Add(this.Label1);
		this.GroupBox3.Controls.Add(this._TBNombre);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		System.Drawing.Point location = new System.Drawing.Point(14, 10);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		System.Drawing.Size size = new System.Drawing.Size(557, 289);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 89;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Paciente";
		System.Windows.Forms.TextBox tBNombreS = this.TBNombreS;
		location = new System.Drawing.Point(95, 256);
		tBNombreS.Location = location;
		this.TBNombreS.Name = "TBNombreS";
		System.Windows.Forms.TextBox tBNombreS2 = this.TBNombreS;
		size = new System.Drawing.Size(116, 21);
		tBNombreS2.Size = size;
		this.TBNombreS.TabIndex = 57;
		this.TBNombreS.Visible = false;
		System.Windows.Forms.TextBox tBId = this.TBId;
		location = new System.Drawing.Point(12, 256);
		tBId.Location = location;
		this.TBId.Name = "TBId";
		System.Windows.Forms.TextBox tBId2 = this.TBId;
		size = new System.Drawing.Size(67, 21);
		tBId2.Size = size;
		this.TBId.TabIndex = 56;
		this.TBId.Visible = false;
		System.Windows.Forms.TextBox tBOk = this.TBOk;
		location = new System.Drawing.Point(482, 256);
		tBOk.Location = location;
		this.TBOk.Name = "TBOk";
		System.Windows.Forms.TextBox tBOk2 = this.TBOk;
		size = new System.Drawing.Size(38, 21);
		tBOk2.Size = size;
		this.TBOk.TabIndex = 55;
		this.TBOk.Visible = false;
		System.Windows.Forms.Button bAsignar = this._BAsignar;
		location = new System.Drawing.Point(243, 256);
		bAsignar.Location = location;
		this._BAsignar.Name = "BAsignar";
		System.Windows.Forms.Button bAsignar2 = this._BAsignar;
		size = new System.Drawing.Size(80, 24);
		bAsignar2.Size = size;
		this._BAsignar.TabIndex = 54;
		this._BAsignar.Text = "Asignar";
		this._BAsignar.UseVisualStyleBackColor = true;
		this._BAsignar.Visible = false;
		System.Windows.Forms.Button bBuscar = this._BBuscar;
		location = new System.Drawing.Point(397, 22);
		bBuscar.Location = location;
		this._BBuscar.Name = "BBuscar";
		System.Windows.Forms.Button bBuscar2 = this._BBuscar;
		size = new System.Drawing.Size(80, 24);
		bBuscar2.Size = size;
		this._BBuscar.TabIndex = 53;
		this._BBuscar.Text = "Buscar";
		this._BBuscar.UseVisualStyleBackColor = true;
		this._DGVPacientes.AllowUserToAddRows = false;
		this._DGVPacientes.AllowUserToDeleteRows = false;
		this._DGVPacientes.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVPacientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVPacientes = this._DGVPacientes;
		location = new System.Drawing.Point(29, 53);
		dGVPacientes.Location = location;
		this._DGVPacientes.Name = "DGVPacientes";
		this._DGVPacientes.ReadOnly = true;
		this._DGVPacientes.RowHeadersVisible = false;
		this._DGVPacientes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVPacientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVPacientes2 = this._DGVPacientes;
		size = new System.Drawing.Size(499, 197);
		dGVPacientes2.Size = size;
		this._DGVPacientes.TabIndex = 52;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(87, 27);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(52, 13);
		label2.Size = size;
		this.Label1.TabIndex = 51;
		this.Label1.Text = "Nombre";
		this._TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this._TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this._TBNombre;
		location = new System.Drawing.Point(145, 23);
		tBNombre.Location = location;
		this._TBNombre.MaxLength = 50;
		this._TBNombre.Name = "TBNombre";
		System.Windows.Forms.TextBox tBNombre2 = this._TBNombre;
		size = new System.Drawing.Size(246, 23);
		tBNombre2.Size = size;
		this._TBNombre.TabIndex = 50;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(585, 309);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox3);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_BusquedaS";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Búsqueda por Nombre";
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVPacientes).EndInit();
		this.ResumeLayout(false);
	}

	private void VentanaBusqueda_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		proceso = false;
		TBNombre.Focus();
	}

	private void Ventana_Busqueda_Activated(object sender, EventArgs e)
	{
		BuscarPacientes();
		if (Operators.CompareString(TBNombre.Text, "", TextCompare: false) == 0)
		{
			TBNombre.Focus();
		}
	}

	public void FijarColumnas()
	{
		DGVPacientes.Columns.Clear();
		DGVPacientes.Columns.Add("rut", "rut");
		DGVPacientes.Columns.Add("nombre", "nombre");
		DGVPacientes.Columns.Add("id", "id");
		DGVPacientes.Columns[0].Width = 100;
		DGVPacientes.Columns[1].Width = 350;
		DGVPacientes.Columns[2].Visible = false;
		DGVPacientes.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
	}

	public void CompletarColumnas()
	{
		DGVPacientes.Columns[0].Width = 100;
		DGVPacientes.Columns[1].Width = 298;
		DGVPacientes.Columns[2].Visible = false;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "Seleccionar";
		dataGridViewButtonColumn.HeaderText = "";
		DGVPacientes.Columns.Add(dataGridViewButtonColumn);
		DGVPacientes.Columns[3].Width = 80;
		DGVPacientes.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		DGVPacientes.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
	}

	public void BuscarPacientes()
	{
		if (Operators.CompareString(TBNombre.Text, "", TextCompare: false) == 0)
		{
			DGVPacientes.Columns.Clear();
			return;
		}
		string[] array = new string[11];
		string text = "";
		int num = 0;
		string text2 = TBNombre.Text + " ";
		int length = text2.Length;
		int num2 = 1;
		checked
		{
			while (true)
			{
				int num3 = num2;
				int num4 = length;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.CompareString(Strings.Mid(text2, num2, 1), " ", TextCompare: false) == 0)
				{
					array[num] = text;
					text = "";
					num++;
				}
				else
				{
					text += Strings.Mid(text2, num2, 1);
				}
				num2++;
			}
			string text3 = "SELECT cedula, nombre, id FROM pacientesL WHERE ";
			int num5 = num - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				text3 = text3 + "nombre LIKE '%" + array[num6] + "%' AND ";
				num6++;
			}
			text3 = Strings.Left(text3, text3.Length - 4);
			text3 += " ORDER BY nombre";
			using OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text3, oleDbConnection);
			DataTable dataTable = new DataTable();
			oleDbDataAdapter.Fill(dataTable);
			BindingSourceSel.DataSource = dataTable;
			DGVPacientes.Columns.Clear();
			DGVPacientes.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
			CompletarColumnas();
			int num8 = DGVPacientes.Rows.Count - 1;
			int num9 = 0;
			while (true)
			{
				int num10 = num9;
				int num4 = num8;
				if (num10 <= num4)
				{
					DGVPacientes.Rows[num9].Cells[3].Value = "Seleccionar";
					num9++;
					continue;
				}
				break;
			}
		}
	}

	public void BuscarPacientes0()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT id, nombre, cedula FROM pacientesL WHERE nombre LIKE '%" + TBNombre.Text + "%' ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				proceso = true;
				DGVPacientes.Rows.Clear();
				while (oleDbDataReader.Read())
				{
					DGVPacientes.Rows.Add(oleDbDataReader["cedula"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["id"].ToString());
				}
				proceso = false;
			}
		}
	}

	private void BBuscar_Click(object sender, EventArgs e)
	{
		BuscarPacientes();
	}

	private void BAsignar_Click(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBId.Text))
		{
			TBOk.Text = "ok";
		}
		Hide();
	}

	private void DGVPacientes_CurrentCellChanged(object sender, EventArgs e)
	{
	}

	private void DGVPacientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 0)
		{
			TBId.Text = Conversions.ToString(DGVPacientes.Rows[DGVPacientes.CurrentRow.Index].Cells[3].Value);
			TBNombreS.Text = Conversions.ToString(DGVPacientes.Rows[DGVPacientes.CurrentRow.Index].Cells[2].Value);
			if (Versioned.IsNumeric(TBId.Text))
			{
				TBOk.Text = "ok";
			}
			Hide();
		}
		if (e.ColumnIndex == 3)
		{
			TBId.Text = Conversions.ToString(DGVPacientes.Rows[DGVPacientes.CurrentRow.Index].Cells[2].Value);
			TBNombreS.Text = Conversions.ToString(DGVPacientes.Rows[DGVPacientes.CurrentRow.Index].Cells[1].Value);
			if (Versioned.IsNumeric(TBId.Text))
			{
				TBOk.Text = "ok";
			}
			Hide();
		}
	}

	private void TBNombre_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			BBuscar.Focus();
		}
	}
}
