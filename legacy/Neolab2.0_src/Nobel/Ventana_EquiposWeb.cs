using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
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
public class Ventana_EquiposWeb : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("DGVEquipos")]
	private DataGridView _DGVEquipos;

	[AccessedThroughProperty("TBId")]
	private TextBox _TBId;

	[AccessedThroughProperty("TBOk")]
	private TextBox _TBOk;

	private string servidorweb0;

	private BindingSource BindingSourceSel;

	internal virtual DataGridView DGVEquipos
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVEquipos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVEquipos != null)
			{
				_DGVEquipos.CellContentClick -= DGVEquipos_CellContentClick;
			}
			_DGVEquipos = value;
			if (_DGVEquipos != null)
			{
				_DGVEquipos.CellContentClick += DGVEquipos_CellContentClick;
			}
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

	public Ventana_EquiposWeb()
	{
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
		this._DGVEquipos = new System.Windows.Forms.DataGridView();
		this._DGVEquipos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVEquipos_CellContentClick);
		this.TBId = new System.Windows.Forms.TextBox();
		this.TBOk = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this._DGVEquipos).BeginInit();
		this.SuspendLayout();
		this._DGVEquipos.AllowUserToAddRows = false;
		this._DGVEquipos.AllowUserToDeleteRows = false;
		this._DGVEquipos.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVEquipos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVEquipos = this._DGVEquipos;
		System.Drawing.Point location = new System.Drawing.Point(33, 20);
		dGVEquipos.Location = location;
		this._DGVEquipos.Name = "DGVEquipos";
		this._DGVEquipos.ReadOnly = true;
		this._DGVEquipos.RowHeadersVisible = false;
		this._DGVEquipos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVEquipos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVEquipos2 = this._DGVEquipos;
		System.Drawing.Size size = new System.Drawing.Size(240, 197);
		dGVEquipos2.Size = size;
		this._DGVEquipos.TabIndex = 53;
		System.Windows.Forms.TextBox tBId = this.TBId;
		location = new System.Drawing.Point(105, 223);
		tBId.Location = location;
		this.TBId.Name = "TBId";
		System.Windows.Forms.TextBox tBId2 = this.TBId;
		size = new System.Drawing.Size(67, 21);
		tBId2.Size = size;
		this.TBId.TabIndex = 57;
		this.TBId.Visible = false;
		System.Windows.Forms.TextBox tBOk = this.TBOk;
		location = new System.Drawing.Point(249, 223);
		tBOk.Location = location;
		this.TBOk.Name = "TBOk";
		System.Windows.Forms.TextBox tBOk2 = this.TBOk;
		size = new System.Drawing.Size(38, 21);
		tBOk2.Size = size;
		this.TBOk.TabIndex = 58;
		this.TBOk.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(308, 245);
		this.ClientSize = size;
		this.Controls.Add(this.TBOk);
		this.Controls.Add(this.TBId);
		this.Controls.Add(this._DGVEquipos);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_EquiposWeb";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Analizadores";
		((System.ComponentModel.ISupportInitialize)this._DGVEquipos).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void VentanaBusqueda_Load(object sender, EventArgs e)
	{
		servidorweb0 = MyProject.Forms.Menu00_Base.LWeb0.Text;
		string selectCommandText = "SELECT * FROM analizadoresL ORDER BY nombre";
		checked
		{
			using OleDbConnection oleDbConnection = new OleDbConnection(servidorweb0);
			oleDbConnection.Open();
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(selectCommandText, oleDbConnection);
			DataTable dataTable = new DataTable();
			oleDbDataAdapter.Fill(dataTable);
			BindingSourceSel.DataSource = dataTable;
			DGVEquipos.Columns.Clear();
			DGVEquipos.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
			DGVEquipos.Columns[0].Width = 140;
			DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
			dataGridViewButtonColumn.Name = "Seleccionar";
			dataGridViewButtonColumn.HeaderText = "";
			DGVEquipos.Columns.Add(dataGridViewButtonColumn);
			DGVEquipos.Columns[1].Width = 80;
			DGVEquipos.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			DGVEquipos.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
			int num = DGVEquipos.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DGVEquipos.Rows[num2].Cells[1].Value = "Seleccionar";
				num2++;
			}
			DGVEquipos.Columns.Add("", "");
			DGVEquipos.Columns[2].Width = 18;
		}
	}

	private void DGVEquipos_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 1)
		{
			TBId.Text = Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[0].Value);
			TBOk.Text = "ok";
			Hide();
		}
	}
}
