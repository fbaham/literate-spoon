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
public class Ventana_EstadisticaSel : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("TBCodigo")]
	private TextBox _TBCodigo;

	[AccessedThroughProperty("TBOk")]
	private TextBox _TBOk;

	[AccessedThroughProperty("DGVSeleccion")]
	private DataGridView _DGVSeleccion;

	private string servidorlab;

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

	internal virtual DataGridView DGVSeleccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVSeleccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVSeleccion != null)
			{
				_DGVSeleccion.CellContentClick -= DGVSeleccion_CellContentClick;
			}
			_DGVSeleccion = value;
			if (_DGVSeleccion != null)
			{
				_DGVSeleccion.CellContentClick += DGVSeleccion_CellContentClick;
			}
		}
	}

	[DebuggerNonUserCode]
	public Ventana_EstadisticaSel()
	{
		Load += VentanaEstadisticaSel_Load;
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
		this.TBCodigo = new System.Windows.Forms.TextBox();
		this.TBOk = new System.Windows.Forms.TextBox();
		this._DGVSeleccion = new System.Windows.Forms.DataGridView();
		this._DGVSeleccion.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVSeleccion_CellContentClick);
		((System.ComponentModel.ISupportInitialize)this._DGVSeleccion).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.TextBox tBCodigo = this.TBCodigo;
		System.Drawing.Point location = new System.Drawing.Point(12, 2);
		tBCodigo.Location = location;
		this.TBCodigo.Name = "TBCodigo";
		System.Windows.Forms.TextBox tBCodigo2 = this.TBCodigo;
		System.Drawing.Size size = new System.Drawing.Size(67, 21);
		tBCodigo2.Size = size;
		this.TBCodigo.TabIndex = 59;
		this.TBCodigo.Visible = false;
		System.Windows.Forms.TextBox tBOk = this.TBOk;
		location = new System.Drawing.Point(477, 2);
		tBOk.Location = location;
		this.TBOk.Name = "TBOk";
		System.Windows.Forms.TextBox tBOk2 = this.TBOk;
		size = new System.Drawing.Size(38, 21);
		tBOk2.Size = size;
		this.TBOk.TabIndex = 58;
		this.TBOk.Visible = false;
		this._DGVSeleccion.AllowUserToAddRows = false;
		this._DGVSeleccion.AllowUserToDeleteRows = false;
		this._DGVSeleccion.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVSeleccion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVSeleccion = this._DGVSeleccion;
		location = new System.Drawing.Point(12, 23);
		dGVSeleccion.Location = location;
		this._DGVSeleccion.Name = "DGVSeleccion";
		this._DGVSeleccion.ReadOnly = true;
		this._DGVSeleccion.RowHeadersVisible = false;
		this._DGVSeleccion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVSeleccion.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVSeleccion2 = this._DGVSeleccion;
		size = new System.Drawing.Size(673, 197);
		dGVSeleccion2.Size = size;
		this._DGVSeleccion.TabIndex = 57;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(697, 239);
		this.ClientSize = size;
		this.Controls.Add(this.TBCodigo);
		this.Controls.Add(this.TBOk);
		this.Controls.Add(this._DGVSeleccion);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_EstadisticaSel";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Selecciones prefijadas";
		((System.ComponentModel.ISupportInitialize)this._DGVSeleccion).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void VentanaEstadisticaSel_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		FijarColumnas();
		MostrarSeleccion();
		DGVSeleccion.Focus();
	}

	public void FijarColumnas()
	{
		DGVSeleccion.Columns.Clear();
		DGVSeleccion.Columns.Add("#", "#");
		DGVSeleccion.Columns.Add("Prefijado", "Prefijado");
		DGVSeleccion.Columns[0].Width = 25;
		DGVSeleccion.Columns[1].Width = 380;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "Seleccionar";
		dataGridViewButtonColumn.HeaderText = "";
		DGVSeleccion.Columns.Add(dataGridViewButtonColumn);
		DGVSeleccion.Columns[2].Width = 80;
		DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn2.Name = "Eliminar";
		dataGridViewButtonColumn2.HeaderText = "-";
		DGVSeleccion.Columns.Add(dataGridViewButtonColumn2);
		DGVSeleccion.Columns[3].Width = 25;
		DGVSeleccion.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
	}

	public void MostrarSeleccion()
	{
		DGVSeleccion.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM programacionesL WHERE codigo= '" + TBCodigo.Text + "' ORDER BY numero", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVSeleccion.Rows.Add(Conversions.ToInteger(oleDbDataReader["numero"]), oleDbDataReader["item1"].ToString() + "; " + oleDbDataReader["item2"].ToString() + "; " + oleDbDataReader["item3"].ToString() + "; " + oleDbDataReader["item4"].ToString() + "; " + oleDbDataReader["item5"].ToString() + "; " + oleDbDataReader["item6"].ToString() + "; " + oleDbDataReader["item7"].ToString() + "; " + oleDbDataReader["item8"].ToString() + "; " + oleDbDataReader["item9"].ToString() + "; " + oleDbDataReader["item10"].ToString() + "; " + oleDbDataReader["item11"].ToString() + "; " + oleDbDataReader["item12"].ToString() + "; " + oleDbDataReader["item13"].ToString() + "; " + oleDbDataReader["item14"].ToString() + "; " + oleDbDataReader["item15"].ToString() + "; " + oleDbDataReader["item16"].ToString() + "; " + oleDbDataReader["item17"].ToString() + "; " + oleDbDataReader["item18"].ToString() + "; " + oleDbDataReader["item19"].ToString() + "; " + oleDbDataReader["item20"].ToString(), "Seleccionar", "-");
				}
			}
		}
	}

	private void DGVSeleccion_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 2)
		{
			TBCodigo.Text = Conversions.ToString(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[0].Value);
			if (Versioned.IsNumeric(TBCodigo.Text))
			{
				TBOk.Text = "ok";
			}
			Hide();
		}
		if (e.ColumnIndex == 3)
		{
			int num = Conversions.ToInteger(DGVSeleccion.Rows[DGVSeleccion.CurrentRow.Index].Cells[0].Value);
			if (MessageBox.Show("Eliminar criterio número " + num + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				oleDbConnection.Open();
				OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM programacionesL WHERE codigo= '" + TBCodigo.Text + "' AND numero= " + Conversions.ToString(num), oleDbConnection);
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbCommand = new OleDbCommand("UPDATE programacionesL SET numero= numero - 1 WHERE codigo= '" + TBCodigo.Text + "' AND numero> " + Conversions.ToString(num), oleDbConnection);
				objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				MostrarSeleccion();
			}
		}
	}
}
