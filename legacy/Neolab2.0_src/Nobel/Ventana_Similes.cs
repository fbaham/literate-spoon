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
public class Ventana_Similes : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("DGVTubos")]
	private DataGridView _DGVTubos;

	[AccessedThroughProperty("DGVExamenes")]
	private DataGridView _DGVExamenes;

	[AccessedThroughProperty("BModificar")]
	private Button _BModificar;

	[AccessedThroughProperty("BModificar2")]
	private Button _BModificar2;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("BCancelar2")]
	private Button _BCancelar2;

	[AccessedThroughProperty("BAceptar2")]
	private Button _BAceptar2;

	[AccessedThroughProperty("BBorrar")]
	private Button _BBorrar;

	[AccessedThroughProperty("BCargar")]
	private Button _BCargar;

	[AccessedThroughProperty("BBorrar2")]
	private Button _BBorrar2;

	[AccessedThroughProperty("BCargar2")]
	private Button _BCargar2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("LNT")]
	private Label _LNT;

	[AccessedThroughProperty("LNE")]
	private Label _LNE;

	private string servidorlab;

	private string servidorweb0;

	internal virtual DataGridView DGVTubos
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVTubos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVTubos = value;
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
			_DGVExamenes = value;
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

	internal virtual Button BModificar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificar2 != null)
			{
				_BModificar2.Click -= BModificar2_Click;
			}
			_BModificar2 = value;
			if (_BModificar2 != null)
			{
				_BModificar2.Click += BModificar2_Click;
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

	internal virtual Button BCancelar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelar2 != null)
			{
				_BCancelar2.Click -= BCancelar2_Click;
			}
			_BCancelar2 = value;
			if (_BCancelar2 != null)
			{
				_BCancelar2.Click += BCancelar2_Click;
			}
		}
	}

	internal virtual Button BAceptar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptar2 != null)
			{
				_BAceptar2.Click -= BAceptar2_Click;
			}
			_BAceptar2 = value;
			if (_BAceptar2 != null)
			{
				_BAceptar2.Click += BAceptar2_Click;
			}
		}
	}

	internal virtual Button BBorrar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBorrar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBorrar != null)
			{
				_BBorrar.Click -= BBorrar_Click;
			}
			_BBorrar = value;
			if (_BBorrar != null)
			{
				_BBorrar.Click += BBorrar_Click;
			}
		}
	}

	internal virtual Button BCargar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCargar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCargar != null)
			{
				_BCargar.Click -= BCargar_Click;
			}
			_BCargar = value;
			if (_BCargar != null)
			{
				_BCargar.Click += BCargar_Click;
			}
		}
	}

	internal virtual Button BBorrar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBorrar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBorrar2 != null)
			{
				_BBorrar2.Click -= BBorrar2_Click;
			}
			_BBorrar2 = value;
			if (_BBorrar2 != null)
			{
				_BBorrar2.Click += BBorrar2_Click;
			}
		}
	}

	internal virtual Button BCargar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCargar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCargar2 != null)
			{
				_BCargar2.Click -= BCargar2_Click;
			}
			_BCargar2 = value;
			if (_BCargar2 != null)
			{
				_BCargar2.Click += BCargar2_Click;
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

	internal virtual Label LNT
	{
		[DebuggerNonUserCode]
		get
		{
			return _LNT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LNT = value;
		}
	}

	internal virtual Label LNE
	{
		[DebuggerNonUserCode]
		get
		{
			return _LNE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LNE = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_Similes()
	{
		Load += Similes_Load;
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
		this.DGVTubos = new System.Windows.Forms.DataGridView();
		this.DGVExamenes = new System.Windows.Forms.DataGridView();
		this._BModificar = new System.Windows.Forms.Button();
		this._BModificar.Click += new System.EventHandler(this.BModificar_Click);
		this._BModificar2 = new System.Windows.Forms.Button();
		this._BModificar2.Click += new System.EventHandler(this.BModificar2_Click);
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this._BCancelar2 = new System.Windows.Forms.Button();
		this._BCancelar2.Click += new System.EventHandler(this.BCancelar2_Click);
		this._BAceptar2 = new System.Windows.Forms.Button();
		this._BAceptar2.Click += new System.EventHandler(this.BAceptar2_Click);
		this._BBorrar = new System.Windows.Forms.Button();
		this._BBorrar.Click += new System.EventHandler(this.BBorrar_Click);
		this._BCargar = new System.Windows.Forms.Button();
		this._BCargar.Click += new System.EventHandler(this.BCargar_Click);
		this._BBorrar2 = new System.Windows.Forms.Button();
		this._BBorrar2.Click += new System.EventHandler(this.BBorrar2_Click);
		this._BCargar2 = new System.Windows.Forms.Button();
		this._BCargar2.Click += new System.EventHandler(this.BCargar2_Click);
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.LNT = new System.Windows.Forms.Label();
		this.LNE = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DGVTubos).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DGVExamenes).BeginInit();
		this.SuspendLayout();
		this.DGVTubos.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVTubos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVTubos = this.DGVTubos;
		System.Drawing.Point location = new System.Drawing.Point(25, 38);
		dGVTubos.Location = location;
		this.DGVTubos.Name = "DGVTubos";
		this.DGVTubos.ReadOnly = true;
		this.DGVTubos.RowHeadersWidth = 24;
		this.DGVTubos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVTubos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVTubos2 = this.DGVTubos;
		System.Drawing.Size size = new System.Drawing.Size(358, 353);
		dGVTubos2.Size = size;
		this.DGVTubos.TabIndex = 127;
		this.DGVExamenes.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVExamenes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVExamenes = this.DGVExamenes;
		location = new System.Drawing.Point(411, 38);
		dGVExamenes.Location = location;
		this.DGVExamenes.Name = "DGVExamenes";
		this.DGVExamenes.ReadOnly = true;
		this.DGVExamenes.RowHeadersWidth = 24;
		this.DGVExamenes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVExamenes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVExamenes2 = this.DGVExamenes;
		size = new System.Drawing.Size(570, 353);
		dGVExamenes2.Size = size;
		this.DGVExamenes.TabIndex = 128;
		System.Windows.Forms.Button bModificar = this._BModificar;
		location = new System.Drawing.Point(25, 397);
		bModificar.Location = location;
		this._BModificar.Name = "BModificar";
		System.Windows.Forms.Button bModificar2 = this._BModificar;
		size = new System.Drawing.Size(71, 24);
		bModificar2.Size = size;
		this._BModificar.TabIndex = 129;
		this._BModificar.Text = "Modificar";
		this._BModificar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bModificar3 = this._BModificar2;
		location = new System.Drawing.Point(411, 397);
		bModificar3.Location = location;
		this._BModificar2.Name = "BModificar2";
		System.Windows.Forms.Button bModificar4 = this._BModificar2;
		size = new System.Drawing.Size(71, 24);
		bModificar4.Size = size;
		this._BModificar2.TabIndex = 130;
		this._BModificar2.Text = "Modificar";
		this._BModificar2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(299, 397);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(71, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 132;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		this._BCancelar.Visible = false;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(222, 397);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(71, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 131;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._BAceptar.Visible = false;
		System.Windows.Forms.Button bCancelar3 = this._BCancelar2;
		location = new System.Drawing.Point(910, 397);
		bCancelar3.Location = location;
		this._BCancelar2.Name = "BCancelar2";
		System.Windows.Forms.Button bCancelar4 = this._BCancelar2;
		size = new System.Drawing.Size(71, 24);
		bCancelar4.Size = size;
		this._BCancelar2.TabIndex = 134;
		this._BCancelar2.Text = "Cancelar";
		this._BCancelar2.UseVisualStyleBackColor = true;
		this._BCancelar2.Visible = false;
		System.Windows.Forms.Button bAceptar3 = this._BAceptar2;
		location = new System.Drawing.Point(833, 397);
		bAceptar3.Location = location;
		this._BAceptar2.Name = "BAceptar2";
		System.Windows.Forms.Button bAceptar4 = this._BAceptar2;
		size = new System.Drawing.Size(71, 24);
		bAceptar4.Size = size;
		this._BAceptar2.TabIndex = 133;
		this._BAceptar2.Text = "Aceptar";
		this._BAceptar2.UseVisualStyleBackColor = true;
		this._BAceptar2.Visible = false;
		System.Windows.Forms.Button bBorrar = this._BBorrar;
		location = new System.Drawing.Point(102, 397);
		bBorrar.Location = location;
		this._BBorrar.Name = "BBorrar";
		System.Windows.Forms.Button bBorrar2 = this._BBorrar;
		size = new System.Drawing.Size(71, 24);
		bBorrar2.Size = size;
		this._BBorrar.TabIndex = 135;
		this._BBorrar.Text = "Borrar";
		this._BBorrar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCargar = this._BCargar;
		location = new System.Drawing.Point(179, 397);
		bCargar.Location = location;
		this._BCargar.Name = "BCargar";
		System.Windows.Forms.Button bCargar2 = this._BCargar;
		size = new System.Drawing.Size(71, 24);
		bCargar2.Size = size;
		this._BCargar.TabIndex = 136;
		this._BCargar.Text = "Cargar";
		this._BCargar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bBorrar3 = this._BBorrar2;
		location = new System.Drawing.Point(488, 397);
		bBorrar3.Location = location;
		this._BBorrar2.Name = "BBorrar2";
		System.Windows.Forms.Button bBorrar4 = this._BBorrar2;
		size = new System.Drawing.Size(71, 24);
		bBorrar4.Size = size;
		this._BBorrar2.TabIndex = 137;
		this._BBorrar2.Text = "Borrar";
		this._BBorrar2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCargar3 = this._BCargar2;
		location = new System.Drawing.Point(565, 397);
		bCargar3.Location = location;
		this._BCargar2.Name = "BCargar2";
		System.Windows.Forms.Button bCargar4 = this._BCargar2;
		size = new System.Drawing.Size(71, 24);
		bCargar4.Size = size;
		this._BCargar2.TabIndex = 138;
		this._BCargar2.Text = "Cargar";
		this._BCargar2.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(164, 22);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(86, 13);
		label2.Size = size;
		this.Label1.TabIndex = 139;
		this.Label1.Text = "Tipos de Tubo";
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(666, 22);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(66, 13);
		label4.Size = size;
		this.Label2.TabIndex = 140;
		this.Label2.Text = "Exámenes";
		this.LNT.AutoSize = true;
		this.LNT.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label lNT = this.LNT;
		location = new System.Drawing.Point(22, 22);
		lNT.Location = location;
		this.LNT.Name = "LNT";
		System.Windows.Forms.Label lNT2 = this.LNT;
		size = new System.Drawing.Size(16, 13);
		lNT2.Size = size;
		this.LNT.TabIndex = 141;
		this.LNT.Text = "#";
		this.LNE.AutoSize = true;
		this.LNE.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label lNE = this.LNE;
		location = new System.Drawing.Point(408, 22);
		lNE.Location = location;
		this.LNE.Name = "LNE";
		System.Windows.Forms.Label lNE2 = this.LNE;
		size = new System.Drawing.Size(16, 13);
		lNE2.Size = size;
		this.LNE.TabIndex = 142;
		this.LNE.Text = "#";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 444);
		this.ClientSize = size;
		this.Controls.Add(this.LNE);
		this.Controls.Add(this.LNT);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this._BCargar2);
		this.Controls.Add(this._BBorrar2);
		this.Controls.Add(this._BCargar);
		this.Controls.Add(this._BBorrar);
		this.Controls.Add(this._BCancelar2);
		this.Controls.Add(this._BAceptar2);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this._BModificar2);
		this.Controls.Add(this._BModificar);
		this.Controls.Add(this.DGVExamenes);
		this.Controls.Add(this.DGVTubos);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Similes";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Códigos de Exámenes y Tipos de Tubo para Sistema Externo";
		((System.ComponentModel.ISupportInitialize)this.DGVTubos).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DGVExamenes).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Similes_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		servidorweb0 = MyProject.Forms.Menu00_Base.LWeb0.Text;
		FijarColumnas();
		LeerTubos();
		LeerExamenes();
	}

	private void FijarColumnas()
	{
		DataGridView dGVExamenes = DGVExamenes;
		dGVExamenes.Columns.Clear();
		dGVExamenes.Columns.Add("Codigo", "Codigo");
		dGVExamenes.Columns.Add("Nombre", "Nombre");
		dGVExamenes.Columns.Add("Fonasa", "Fonasa");
		dGVExamenes.Columns.Add("Tipo", "Tipo");
		dGVExamenes.Columns.Add("Tubos", "Tubos");
		dGVExamenes.Columns.Add("", "");
		dGVExamenes.RowsDefaultCellStyle.BackColor = Color.White;
		dGVExamenes.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVExamenes.Columns[0].Width = 90;
		dGVExamenes.Columns[1].Width = 200;
		dGVExamenes.Columns[2].Width = 95;
		dGVExamenes.Columns[3].Width = 35;
		dGVExamenes.Columns[4].Width = 100;
		dGVExamenes.Columns[5].Width = 20;
		dGVExamenes = null;
		DataGridView dGVTubos = DGVTubos;
		dGVTubos.Columns.Clear();
		dGVTubos.Columns.Add("#", "#");
		dGVTubos.Columns.Add("Descripcion", "Descripcion");
		dGVTubos.Columns.Add("SubDescripcion", "SubDescripcion");
		dGVTubos.Columns.Add("Tiempo", "Tiempo");
		dGVTubos.Columns.Add("", "");
		dGVTubos.RowsDefaultCellStyle.BackColor = Color.White;
		dGVTubos.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVTubos.Columns[0].Width = 30;
		dGVTubos.Columns[1].Width = 100;
		dGVTubos.Columns[2].Width = 125;
		dGVTubos.Columns[3].Width = 50;
		dGVTubos.Columns[4].Width = 20;
		dGVTubos = null;
	}

	public void LeerTubos()
	{
		DGVTubos.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorweb0);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM tuboslab ORDER BY codigo", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVTubos.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["descripcion"].ToString(), oleDbDataReader["subdescripcion"].ToString(), oleDbDataReader["tiempo"].ToString());
				}
			}
		}
		LNT.Text = checked(DGVTubos.Rows.Count - 1).ToString();
	}

	public void LeerExamenes()
	{
		DGVExamenes.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorweb0);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM exameneslab ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVExamenes.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["fonasa"].ToString(), oleDbDataReader["tipo"].ToString(), oleDbDataReader["tubos"].ToString());
				}
			}
		}
		LNE.Text = checked(DGVExamenes.Rows.Count - 1).ToString();
	}

	private void BModificar_Click(object sender, EventArgs e)
	{
		DGVTubos.ReadOnly = false;
		BModificar.Visible = false;
		BBorrar.Visible = false;
		BCargar.Visible = false;
		BAceptar.Visible = true;
		BCancelar.Visible = true;
	}

	private void BModificar2_Click(object sender, EventArgs e)
	{
		DGVExamenes.ReadOnly = false;
		BModificar2.Visible = false;
		BBorrar2.Visible = false;
		BCargar2.Visible = false;
		BAceptar2.Visible = true;
		BCancelar2.Visible = true;
	}

	private void BBorrar_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("eliminar todos los registros de tubos?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			string cmdText = "DELETE FROM tuboslab";
			OleDbConnection oleDbConnection = new OleDbConnection(servidorweb0);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerTubos();
		}
	}

	private void BBorrar2_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("eliminar todos los registros de exámenes?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes && MessageBox.Show("después al cargar de nuevo habrá que volver a construir columna 'tubos'\r\nestá realmente seguro?", "Reconfirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			string cmdText = "DELETE FROM exameneslab";
			OleDbConnection oleDbConnection = new OleDbConnection(servidorweb0);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerExamenes();
		}
	}

	private void BCargar_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("traer registros de tubos desde base de datos de laboratorio?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
		{
			return;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorweb0);
		oleDbConnection.Open();
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= 4 ORDER BY codigo", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					string text = "INSERT INTO tuboslab (codigo, descripcion, subdescripcion, tiempo, marca) VALUES ('";
					text = text + oleDbDataReader["codigo"].ToString() + "', '" + oleDbDataReader["nombre"].ToString() + "', '" + oleDbDataReader["compacto"].ToString() + "', 0, 0)";
					OleDbCommand oleDbCommand2 = new OleDbCommand(text, oleDbConnection);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
				}
			}
		}
		oleDbConnection.Close();
		LeerTubos();
	}

	private void BCargar2_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("traer registros de exámenes desde base de datos de laboratorio?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
		{
			return;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorweb0);
		oleDbConnection.Open();
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdefL WHERE habilitado= 1 ORDER BY codigo", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					string text = "INSERT INTO exameneslab (codigo, nombre, fonasa, tipo, tubos, marca) VALUES ('";
					text = text + oleDbDataReader["codigo"].ToString() + "', '" + oleDbDataReader["compacto"].ToString() + "', '" + oleDbDataReader["generico"].ToString() + "', 'P', '', 0)";
					OleDbCommand oleDbCommand2 = new OleDbCommand(text, oleDbConnection);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
				}
			}
		}
		oleDbConnection.Close();
		LeerExamenes();
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				string cmdText = "UPDATE tuboslab SET marca= 1";
				OleDbConnection oleDbConnection = new OleDbConnection(servidorweb0);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorweb0);
				oleDbConnection2.Open();
				int num = DGVTubos.RowCount - 2;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					cmdText = "INSERT INTO tuboslab (codigo, descripcion, subdescripcion, tiempo, marca) VALUES ('";
					cmdText = Conversions.ToString(Operators.AddObject(cmdText, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(DGVTubos.Rows[num2].Cells[0].Value, "', '"), DGVTubos.Rows[num2].Cells[1].Value), "', '"), DGVTubos.Rows[num2].Cells[2].Value), "', "), DGVTubos.Rows[num2].Cells[3].Value), ", 0)")));
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					num2++;
				}
				oleDbConnection2.Close();
				cmdText = "DELETE FROM tuboslab WHERE marca= 1";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Interrupción al grabar registros", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				string cmdText2 = "DELETE FROM tuboslab WHERE marca= 0";
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorweb0);
				oleDbConnection3.Open();
				OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText2, oleDbConnection3);
				object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				cmdText2 = "UPDATE tuboslab SET marca= 0 WHERE marca= 1";
				oleDbCommand3 = new OleDbCommand(cmdText2, oleDbConnection3);
				objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				ProjectData.ClearProjectError();
			}
			DGVTubos.ReadOnly = true;
			BModificar.Visible = true;
			BBorrar.Visible = true;
			BCargar.Visible = true;
			BAceptar.Visible = false;
			BCancelar.Visible = false;
			LeerTubos();
		}
	}

	private void BAceptar2_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				string cmdText = "UPDATE exameneslab SET marca= 1";
				OleDbConnection oleDbConnection = new OleDbConnection(servidorweb0);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				OleDbConnection oleDbConnection2 = new OleDbConnection(servidorweb0);
				oleDbConnection2.Open();
				int num = DGVExamenes.RowCount - 2;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					cmdText = "INSERT INTO exameneslab (codigo, nombre, fonasa, tipo, tubos, marca) VALUES ('";
					cmdText = Conversions.ToString(Operators.AddObject(cmdText, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(DGVExamenes.Rows[num2].Cells[0].Value, "', '"), DGVExamenes.Rows[num2].Cells[1].Value), "', '"), DGVExamenes.Rows[num2].Cells[2].Value), "', '"), DGVExamenes.Rows[num2].Cells[3].Value), "', '"), DGVExamenes.Rows[num2].Cells[4].Value), "', 0)")));
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
					object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					num2++;
				}
				oleDbConnection2.Close();
				cmdText = "DELETE FROM exameneslab WHERE marca= 1";
				oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Interrupción al grabar registros", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				string cmdText2 = "DELETE FROM exameneslab WHERE marca= 0";
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorweb0);
				oleDbConnection3.Open();
				OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText2, oleDbConnection3);
				object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				cmdText2 = "UPDATE exameneslab SET marca= 0 WHERE marca= 1";
				oleDbCommand3 = new OleDbCommand(cmdText2, oleDbConnection3);
				objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				ProjectData.ClearProjectError();
			}
			DGVExamenes.ReadOnly = true;
			BModificar2.Visible = true;
			BBorrar2.Visible = true;
			BCargar2.Visible = true;
			BAceptar2.Visible = false;
			BCancelar2.Visible = false;
			LeerExamenes();
		}
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		DGVTubos.ReadOnly = true;
		BModificar.Visible = true;
		BBorrar.Visible = true;
		BCargar.Visible = true;
		BAceptar.Visible = false;
		BCancelar.Visible = false;
		LeerTubos();
	}

	private void BCancelar2_Click(object sender, EventArgs e)
	{
		DGVExamenes.ReadOnly = true;
		BModificar2.Visible = true;
		BBorrar2.Visible = true;
		BCargar2.Visible = true;
		BAceptar2.Visible = false;
		BCancelar2.Visible = false;
		LeerExamenes();
	}
}
