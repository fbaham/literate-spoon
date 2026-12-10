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

namespace Nobel;

[DesignerGenerated]
public class Ventana_Estaciones : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("DGVEstaciones")]
	private DataGridView _DGVEstaciones;

	public string servidorlab;

	internal virtual DataGridView DGVEstaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVEstaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVEstaciones = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_Estaciones()
	{
		Load += Estaciones_Load;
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
		this.DGVEstaciones = new System.Windows.Forms.DataGridView();
		((System.ComponentModel.ISupportInitialize)this.DGVEstaciones).BeginInit();
		this.SuspendLayout();
		this.DGVEstaciones.AllowUserToAddRows = false;
		this.DGVEstaciones.AllowUserToDeleteRows = false;
		this.DGVEstaciones.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVEstaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVEstaciones = this.DGVEstaciones;
		System.Drawing.Point location = new System.Drawing.Point(37, 29);
		dGVEstaciones.Location = location;
		this.DGVEstaciones.Name = "DGVEstaciones";
		this.DGVEstaciones.ReadOnly = true;
		this.DGVEstaciones.RowHeadersVisible = false;
		this.DGVEstaciones.RowHeadersWidth = 24;
		this.DGVEstaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVEstaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVEstaciones2 = this.DGVEstaciones;
		System.Drawing.Size size = new System.Drawing.Size(255, 199);
		dGVEstaciones2.Size = size;
		this.DGVEstaciones.TabIndex = 58;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(331, 261);
		this.ClientSize = size;
		this.Controls.Add(this.DGVEstaciones);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Estaciones";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Estaciones de Trabajo en Red";
		((System.ComponentModel.ISupportInitialize)this.DGVEstaciones).EndInit();
		this.ResumeLayout(false);
	}

	private void Estaciones_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		FijarColumnas();
		LeerEstaciones();
	}

	public void FijarColumnas()
	{
		DataGridView dGVEstaciones = DGVEstaciones;
		dGVEstaciones.Columns.Add("Numero", "Numero");
		dGVEstaciones.Columns.Add("Descripcion", "Descripcion");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "Svr";
		dataGridViewCheckBoxColumn.HeaderText = "Svr";
		dGVEstaciones.Columns.Add(dataGridViewCheckBoxColumn);
		dGVEstaciones.Columns.Add("", "");
		dGVEstaciones.Columns[0].Width = 55;
		dGVEstaciones.Columns[1].Width = 150;
		dGVEstaciones.Columns[2].Width = 30;
		dGVEstaciones.Columns[3].Width = 20;
		dGVEstaciones.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVEstaciones = null;
	}

	public void LeerEstaciones()
	{
		string right = "";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT servidor FROM parametrosgloL", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				right = oleDbDataReader["servidor"].ToString();
			}
		}
		DGVEstaciones.Rows.Clear();
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM parametroslocL WHERE red= 1 ORDER BY estacion", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				while (oleDbDataReader2.Read())
				{
					string text = oleDbDataReader2["estacion"].ToString();
					bool flag = Operators.CompareString(text, right, TextCompare: false) == 0;
					DGVEstaciones.Rows.Add(text, oleDbDataReader2["descripcion"].ToString(), flag);
				}
			}
		}
	}
}
