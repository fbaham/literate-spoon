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
public class Ventana_BusquedaCit : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("TBUnico")]
	private TextBox _TBUnico;

	[AccessedThroughProperty("TBOk")]
	private TextBox _TBOk;

	[AccessedThroughProperty("DGVCitaciones")]
	private DataGridView _DGVCitaciones;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBCedula")]
	private TextBox _TBCedula;

	[AccessedThroughProperty("TBCweb")]
	private TextBox _TBCweb;

	private string servidorlab;

	private string servidorweb;

	private string perfil;

	private bool cweb;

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

	internal virtual TextBox TBUnico
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUnico;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUnico = value;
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
				_DGVCitaciones.CellContentClick -= DGVCitaciones_CellContentClick;
			}
			_DGVCitaciones = value;
			if (_DGVCitaciones != null)
			{
				_DGVCitaciones.CellContentClick += DGVCitaciones_CellContentClick;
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

	internal virtual TextBox TBCedula
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCedula;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCedula = value;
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

	public Ventana_BusquedaCit()
	{
		Load += VentanaBusquedaCit_Load;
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
		this.TBUnico = new System.Windows.Forms.TextBox();
		this.TBOk = new System.Windows.Forms.TextBox();
		this._DGVCitaciones = new System.Windows.Forms.DataGridView();
		this._DGVCitaciones.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVCitaciones_CellContentClick);
		this.Label1 = new System.Windows.Forms.Label();
		this.TBCedula = new System.Windows.Forms.TextBox();
		this.TBCweb = new System.Windows.Forms.TextBox();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVCitaciones).BeginInit();
		this.SuspendLayout();
		this.GroupBox3.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox3.Controls.Add(this.TBCweb);
		this.GroupBox3.Controls.Add(this.TBUnico);
		this.GroupBox3.Controls.Add(this.TBOk);
		this.GroupBox3.Controls.Add(this._DGVCitaciones);
		this.GroupBox3.Controls.Add(this.Label1);
		this.GroupBox3.Controls.Add(this.TBCedula);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		System.Drawing.Point location = new System.Drawing.Point(22, 12);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		System.Drawing.Size size = new System.Drawing.Size(554, 270);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 90;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Citaciones";
		System.Windows.Forms.TextBox tBUnico = this.TBUnico;
		location = new System.Drawing.Point(29, 23);
		tBUnico.Location = location;
		this.TBUnico.Name = "TBUnico";
		System.Windows.Forms.TextBox tBUnico2 = this.TBUnico;
		size = new System.Drawing.Size(67, 21);
		tBUnico2.Size = size;
		this.TBUnico.TabIndex = 56;
		this.TBUnico.Visible = false;
		System.Windows.Forms.TextBox tBOk = this.TBOk;
		location = new System.Drawing.Point(436, 23);
		tBOk.Location = location;
		this.TBOk.Name = "TBOk";
		System.Windows.Forms.TextBox tBOk2 = this.TBOk;
		size = new System.Drawing.Size(38, 21);
		tBOk2.Size = size;
		this.TBOk.TabIndex = 55;
		this.TBOk.Visible = false;
		this._DGVCitaciones.AllowUserToAddRows = false;
		this._DGVCitaciones.AllowUserToDeleteRows = false;
		this._DGVCitaciones.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVCitaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVCitaciones = this._DGVCitaciones;
		location = new System.Drawing.Point(29, 53);
		dGVCitaciones.Location = location;
		this._DGVCitaciones.Name = "DGVCitaciones";
		this._DGVCitaciones.ReadOnly = true;
		this._DGVCitaciones.RowHeadersVisible = false;
		this._DGVCitaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVCitaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVCitaciones2 = this._DGVCitaciones;
		size = new System.Drawing.Size(498, 197);
		dGVCitaciones2.Size = size;
		this._DGVCitaciones.TabIndex = 52;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(169, 27);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(26, 13);
		label2.Size = size;
		this.Label1.TabIndex = 51;
		this.Label1.Text = "Rut";
		this.TBCedula.BackColor = System.Drawing.SystemColors.Control;
		this.TBCedula.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCedula.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCedula = this.TBCedula;
		location = new System.Drawing.Point(224, 23);
		tBCedula.Location = location;
		this.TBCedula.MaxLength = 50;
		this.TBCedula.Name = "TBCedula";
		this.TBCedula.ReadOnly = true;
		System.Windows.Forms.TextBox tBCedula2 = this.TBCedula;
		size = new System.Drawing.Size(131, 23);
		tBCedula2.Size = size;
		this.TBCedula.TabIndex = 50;
		System.Windows.Forms.TextBox tBCweb = this.TBCweb;
		location = new System.Drawing.Point(489, 23);
		tBCweb.Location = location;
		this.TBCweb.Name = "TBCweb";
		System.Windows.Forms.TextBox tBCweb2 = this.TBCweb;
		size = new System.Drawing.Size(38, 21);
		tBCweb2.Size = size;
		this.TBCweb.TabIndex = 57;
		this.TBCweb.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(597, 296);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox3);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_BusquedaCit";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Búsqueda de Citaciones";
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVCitaciones).EndInit();
		this.ResumeLayout(false);
	}

	private void VentanaBusquedaCit_Load(object sender, EventArgs e)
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
		FijarColumnas();
		BuscarCitaciones();
		DGVCitaciones.Focus();
	}

	public void FijarColumnas()
	{
		DGVCitaciones.Columns.Clear();
		DGVCitaciones.Columns.Add("F.Citacion", "F.Citacion");
		DGVCitaciones.Columns.Add("N.Citacion", "N.Citacion");
		DGVCitaciones.Columns.Add("F.Atencion", "F.Atencion");
		DGVCitaciones.Columns.Add("Orden", "Orden");
		DGVCitaciones.Columns.Add("Estado", "Estado");
		DGVCitaciones.Columns.Add("unico", "unico");
		DGVCitaciones.Columns[0].Width = 80;
		DGVCitaciones.Columns[1].Width = 80;
		DGVCitaciones.Columns[2].Width = 80;
		DGVCitaciones.Columns[3].Width = 80;
		DGVCitaciones.Columns[4].Width = 80;
		DGVCitaciones.Columns[5].Visible = false;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "Seleccionar";
		dataGridViewButtonColumn.HeaderText = "";
		DGVCitaciones.Columns.Add(dataGridViewButtonColumn);
		DGVCitaciones.Columns[6].Width = 80;
		DGVCitaciones.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
	}

	public void CompletarColumnas()
	{
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "Seleccionar";
		dataGridViewButtonColumn.HeaderText = "";
		DGVCitaciones.Columns.Add(dataGridViewButtonColumn);
		DGVCitaciones.Columns[6].Width = 80;
		DGVCitaciones.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
	}

	public void BuscarCitaciones()
	{
		string connectionString = servidorlab;
		if (cweb)
		{
			connectionString = servidorweb;
		}
		DGVCitaciones.Rows.Clear();
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT id FROM pacientesL WHERE cedula= '" + TBCedula.Text + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				num = Conversions.ToInteger(oleDbDataReader["id"]);
			}
		}
		if (num == 0)
		{
			return;
		}
		string cmdText = "SELECT fcitacion, citacion, fatencion, orden, estado, unico FROM citacionesL WHERE idpaciente =" + Conversions.ToString(num) + " ORDER BY citacion DESC";
		OleDbConnection oleDbConnection2 = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				while (oleDbDataReader2.Read())
				{
					DGVCitaciones.Rows.Add(RuntimeHelpers.GetObjectValue(FechaLegible(oleDbDataReader2["fcitacion"].ToString())), oleDbDataReader2["citacion"].ToString(), RuntimeHelpers.GetObjectValue(FechaLegible(oleDbDataReader2["fatencion"].ToString())), oleDbDataReader2["orden"].ToString(), oleDbDataReader2["estado"].ToString(), oleDbDataReader2["unico"].ToString(), "Seleccionar");
				}
			}
		}
	}

	private void DGVCitaciones_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 6)
		{
			TBUnico.Text = Conversions.ToString(DGVCitaciones.Rows[DGVCitaciones.CurrentRow.Index].Cells[5].Value);
			if (Versioned.IsNumeric(TBUnico.Text))
			{
				TBOk.Text = "ok";
			}
			Hide();
		}
	}

	public object FechaLegible(string fecha)
	{
		return Strings.Mid(fecha, 7, 2) + "." + Strings.Mid(fecha, 5, 2) + "." + Strings.Mid(fecha, 1, 4);
	}
}
