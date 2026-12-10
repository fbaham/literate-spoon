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
public class Ventana_RelacionesEst : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("DGVRegistros")]
	private DataGridView _DGVRegistros;

	[AccessedThroughProperty("BModificar")]
	private Button _BModificar;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("LBExamenes1")]
	private ListBox _LBExamenes1;

	private string servidorlab;

	private int fila;

	private int columna;

	internal virtual DataGridView DGVRegistros
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVRegistros;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVRegistros != null)
			{
				_DGVRegistros.CellContentClick -= DGVRegistros_CellContentClick;
				_DGVRegistros.CellBeginEdit -= DGVRegistros_CellBeginEdit;
			}
			_DGVRegistros = value;
			if (_DGVRegistros != null)
			{
				_DGVRegistros.CellContentClick += DGVRegistros_CellContentClick;
				_DGVRegistros.CellBeginEdit += DGVRegistros_CellBeginEdit;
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

	internal virtual ListBox LBExamenes1
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBExamenes1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_LBExamenes1 != null)
			{
				_LBExamenes1.LostFocus -= LBExamenes1_LostFocus;
				_LBExamenes1.KeyPress -= LBExamenes1_KeyPress;
				_LBExamenes1.Click -= LBExamenes1_Click;
			}
			_LBExamenes1 = value;
			if (_LBExamenes1 != null)
			{
				_LBExamenes1.LostFocus += LBExamenes1_LostFocus;
				_LBExamenes1.KeyPress += LBExamenes1_KeyPress;
				_LBExamenes1.Click += LBExamenes1_Click;
			}
		}
	}

	[DebuggerNonUserCode]
	public Ventana_RelacionesEst()
	{
		Load += Operacion_Load;
		KeyUp += Operacion_KeyUp;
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
		this._DGVRegistros = new System.Windows.Forms.DataGridView();
		this._DGVRegistros.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVRegistros_CellContentClick);
		this._DGVRegistros.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVRegistros_CellBeginEdit);
		this._BModificar = new System.Windows.Forms.Button();
		this._BModificar.Click += new System.EventHandler(this.BModificar_Click);
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this._LBExamenes1 = new System.Windows.Forms.ListBox();
		this._LBExamenes1.LostFocus += new System.EventHandler(this.LBExamenes1_LostFocus);
		this._LBExamenes1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LBExamenes1_KeyPress);
		this._LBExamenes1.Click += new System.EventHandler(this.LBExamenes1_Click);
		((System.ComponentModel.ISupportInitialize)this._DGVRegistros).BeginInit();
		this.SuspendLayout();
		this._DGVRegistros.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVRegistros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVRegistros = this._DGVRegistros;
		System.Drawing.Point location = new System.Drawing.Point(20, 23);
		dGVRegistros.Location = location;
		this._DGVRegistros.Name = "DGVRegistros";
		this._DGVRegistros.ReadOnly = true;
		this._DGVRegistros.RowHeadersWidth = 24;
		this._DGVRegistros.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVRegistros2 = this._DGVRegistros;
		System.Drawing.Size size = new System.Drawing.Size(852, 369);
		dGVRegistros2.Size = size;
		this._DGVRegistros.TabIndex = 246;
		this._BModificar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bModificar = this._BModificar;
		location = new System.Drawing.Point(91, 398);
		bModificar.Location = location;
		this._BModificar.Name = "BModificar";
		System.Windows.Forms.Button bModificar2 = this._BModificar;
		size = new System.Drawing.Size(76, 24);
		bModificar2.Size = size;
		this._BModificar.TabIndex = 247;
		this._BModificar.Text = "Modificar";
		this._BModificar.UseVisualStyleBackColor = true;
		this._BCancelar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(722, 398);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(76, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 248;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		this._BCancelar.Visible = false;
		this._BAceptar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(640, 398);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(76, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 249;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._BAceptar.Visible = false;
		this._LBExamenes1.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._LBExamenes1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LBExamenes1.FormattingEnabled = true;
		this._LBExamenes1.IntegralHeight = false;
		this._LBExamenes1.ItemHeight = 16;
		System.Windows.Forms.ListBox lBExamenes = this._LBExamenes1;
		location = new System.Drawing.Point(316, 45);
		lBExamenes.Location = location;
		this._LBExamenes1.Name = "LBExamenes1";
		System.Windows.Forms.ListBox lBExamenes2 = this._LBExamenes1;
		size = new System.Drawing.Size(240, 347);
		lBExamenes2.Size = size;
		this._LBExamenes1.Sorted = true;
		this._LBExamenes1.TabIndex = 250;
		this._LBExamenes1.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(892, 431);
		this.ClientSize = size;
		this.Controls.Add(this._LBExamenes1);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this._BModificar);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._DGVRegistros);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.KeyPreview = true;
		this.Name = "Ventana_RelacionesEst";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Relación de Códigos de Examen";
		((System.ComponentModel.ISupportInitialize)this._DGVRegistros).EndInit();
		this.ResumeLayout(false);
	}

	private void Operacion_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		FijarColumnas();
		LeerExamenes();
		LeerRelaciones();
	}

	private void Operacion_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape && LBExamenes1.Visible)
		{
			LBExamenes1.Visible = false;
		}
	}

	public void FijarColumnas()
	{
		DataGridView dGVRegistros = DGVRegistros;
		dGVRegistros.Columns.Clear();
		dGVRegistros.Columns.Add("#", "#");
		dGVRegistros.Columns[0].Width = 30;
		dGVRegistros.Columns.Add("Codigo", "Codigo");
		dGVRegistros.Columns[1].Width = 70;
		dGVRegistros.Columns.Add("=", "=");
		dGVRegistros.Columns[2].Width = 15;
		dGVRegistros.Columns[2].Frozen = true;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[3].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[4].Width = 15;
		dGVRegistros.Columns.Add("Examen1", "Examen1");
		dGVRegistros.Columns[5].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "?";
		dataGridViewButtonColumn.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn);
		dGVRegistros.Columns[6].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[7].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[8].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[9].Width = 15;
		dGVRegistros.Columns.Add("Examen2", "Examen2");
		dGVRegistros.Columns[10].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn2.Name = "?";
		dataGridViewButtonColumn2.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn2);
		dGVRegistros.Columns[11].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[12].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[13].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[14].Width = 15;
		dGVRegistros.Columns.Add("Examen3", "Examen3");
		dGVRegistros.Columns[15].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn3 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn3.Name = "?";
		dataGridViewButtonColumn3.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn3);
		dGVRegistros.Columns[16].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[17].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[18].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[19].Width = 15;
		dGVRegistros.Columns.Add("Examen4", "Examen4");
		dGVRegistros.Columns[20].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn4 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn4.Name = "?";
		dataGridViewButtonColumn4.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn4);
		dGVRegistros.Columns[21].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[22].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[23].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[24].Width = 15;
		dGVRegistros.Columns.Add("Examen5", "Examen5");
		dGVRegistros.Columns[25].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn5 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn5.Name = "?";
		dataGridViewButtonColumn5.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn5);
		dGVRegistros.Columns[26].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[27].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[28].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[29].Width = 15;
		dGVRegistros.Columns.Add("Examen6", "Examen6");
		dGVRegistros.Columns[30].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn6 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn6.Name = "?";
		dataGridViewButtonColumn6.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn6);
		dGVRegistros.Columns[31].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[32].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[33].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[34].Width = 15;
		dGVRegistros.Columns.Add("Examen7", "Examen7");
		dGVRegistros.Columns[35].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn7 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn7.Name = "?";
		dataGridViewButtonColumn7.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn7);
		dGVRegistros.Columns[36].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[37].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[38].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[39].Width = 15;
		dGVRegistros.Columns.Add("Examen8", "Examen8");
		dGVRegistros.Columns[40].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn8 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn8.Name = "?";
		dataGridViewButtonColumn8.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn8);
		dGVRegistros.Columns[41].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[42].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[43].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[44].Width = 15;
		dGVRegistros.Columns.Add("Examen9", "Examen9");
		dGVRegistros.Columns[45].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn9 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn9.Name = "?";
		dataGridViewButtonColumn9.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn9);
		dGVRegistros.Columns[46].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[47].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[48].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[49].Width = 15;
		dGVRegistros.Columns.Add("Examen10", "Examen10");
		dGVRegistros.Columns[50].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn10 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn10.Name = "?";
		dataGridViewButtonColumn10.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn10);
		dGVRegistros.Columns[51].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[52].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[53].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[54].Width = 15;
		dGVRegistros.Columns.Add("Exame11", "Examen11");
		dGVRegistros.Columns[55].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn11 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn11.Name = "?";
		dataGridViewButtonColumn11.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn11);
		dGVRegistros.Columns[56].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[57].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[58].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[59].Width = 15;
		dGVRegistros.Columns.Add("Examen12", "Examen12");
		dGVRegistros.Columns[60].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn12 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn12.Name = "?";
		dataGridViewButtonColumn12.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn12);
		dGVRegistros.Columns[61].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[62].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[63].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[64].Width = 15;
		dGVRegistros.Columns.Add("Examen13", "Examen13");
		dGVRegistros.Columns[65].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn13 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn13.Name = "?";
		dataGridViewButtonColumn13.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn13);
		dGVRegistros.Columns[66].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[67].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[68].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[69].Width = 15;
		dGVRegistros.Columns.Add("Examen14", "Examen14");
		dGVRegistros.Columns[70].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn14 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn14.Name = "?";
		dataGridViewButtonColumn14.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn14);
		dGVRegistros.Columns[71].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[72].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[73].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[74].Width = 15;
		dGVRegistros.Columns.Add("Examen15", "Examen15");
		dGVRegistros.Columns[75].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn15 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn15.Name = "?";
		dataGridViewButtonColumn15.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn15);
		dGVRegistros.Columns[76].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[77].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[78].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[79].Width = 15;
		dGVRegistros.Columns.Add("Examen16", "Examen16");
		dGVRegistros.Columns[80].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn16 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn16.Name = "?";
		dataGridViewButtonColumn16.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn16);
		dGVRegistros.Columns[81].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[82].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[83].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[84].Width = 15;
		dGVRegistros.Columns.Add("Examen17", "Examen17");
		dGVRegistros.Columns[85].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn17 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn17.Name = "?";
		dataGridViewButtonColumn17.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn17);
		dGVRegistros.Columns[86].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[87].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[88].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[89].Width = 15;
		dGVRegistros.Columns.Add("Examen18", "Examen18");
		dGVRegistros.Columns[90].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn18 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn18.Name = "?";
		dataGridViewButtonColumn18.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn18);
		dGVRegistros.Columns[91].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[92].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[93].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[94].Width = 15;
		dGVRegistros.Columns.Add("Examen19", "Examen19");
		dGVRegistros.Columns[95].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn19 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn19.Name = "?";
		dataGridViewButtonColumn19.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn19);
		dGVRegistros.Columns[96].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[97].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[98].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[99].Width = 15;
		dGVRegistros.Columns.Add("Examen20", "Examen20");
		dGVRegistros.Columns[100].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn20 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn20.Name = "?";
		dataGridViewButtonColumn20.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn20);
		dGVRegistros.Columns[101].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[102].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[103].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[104].Width = 15;
		dGVRegistros.Columns.Add("Examen21", "Examen21");
		dGVRegistros.Columns[105].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn21 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn21.Name = "?";
		dataGridViewButtonColumn21.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn21);
		dGVRegistros.Columns[106].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[107].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[108].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[109].Width = 15;
		dGVRegistros.Columns.Add("Examen22", "Examen22");
		dGVRegistros.Columns[110].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn22 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn22.Name = "?";
		dataGridViewButtonColumn22.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn22);
		dGVRegistros.Columns[111].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[112].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[113].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[114].Width = 15;
		dGVRegistros.Columns.Add("Examen23", "Examen23");
		dGVRegistros.Columns[115].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn23 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn23.Name = "?";
		dataGridViewButtonColumn23.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn23);
		dGVRegistros.Columns[116].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[117].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[118].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[119].Width = 15;
		dGVRegistros.Columns.Add("Examen24", "Examen24");
		dGVRegistros.Columns[120].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn24 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn24.Name = "?";
		dataGridViewButtonColumn24.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn24);
		dGVRegistros.Columns[121].Width = 25;
		dGVRegistros.Columns.Add("+", "+");
		dGVRegistros.Columns[122].Width = 15;
		dGVRegistros.Columns.Add("n", "n");
		dGVRegistros.Columns[123].Width = 25;
		dGVRegistros.Columns.Add("x", "x");
		dGVRegistros.Columns[124].Width = 15;
		dGVRegistros.Columns.Add("Examen25", "Examen25");
		dGVRegistros.Columns[125].Width = 150;
		DataGridViewButtonColumn dataGridViewButtonColumn25 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn25.Name = "?";
		dataGridViewButtonColumn25.HeaderText = "?";
		dGVRegistros.Columns.Add(dataGridViewButtonColumn25);
		dGVRegistros.Columns[126].Width = 25;
		dGVRegistros.Columns.Add("", "");
		dGVRegistros.Columns[127].Width = 18;
		dGVRegistros.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVRegistros = null;
	}

	public void LeerExamenes()
	{
		LBExamenes1.Items.Clear();
		LBExamenes1.Items.Add("");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT compacto FROM examenesdefL WHERE habilitado= 1 ORDER BY compacto", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					LBExamenes1.Items.Add(oleDbDataReader["compacto"].ToString());
				}
			}
		}
	}

	public void LeerRelaciones()
	{
		DGVRegistros.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM relacionesestL ORDER BY item", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVRegistros.Rows.Add(oleDbDataReader["item"].ToString(), oleDbDataReader["codigo"].ToString(), "=", oleDbDataReader["cantidad1"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen1"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad2"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen2"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad3"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen3"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad4"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen4"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad5"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen5"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad6"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen6"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad7"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen7"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad8"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen8"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad9"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen9"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad10"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen10"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad11"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen11"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad12"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen12"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad13"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen13"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad14"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen14"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad15"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen15"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad16"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen16"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad17"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen17"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad18"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen18"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad19"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen19"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad20"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen20"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad21"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen21"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad22"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen22"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad23"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen23"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad24"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen24"].ToString(), "compacto"), "?", "+", oleDbDataReader["cantidad25"].ToString(), "x", Class4.NombreDe("P", oleDbDataReader["examen25"].ToString(), "compacto"), "?");
				}
			}
		}
	}

	private void BModificar_Click(object sender, EventArgs e)
	{
		DGVRegistros.ReadOnly = false;
		BModificar.Visible = false;
		BAceptar.Visible = true;
		BCancelar.Visible = true;
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("UPDATE relacionesestL SET habilitado= 0", oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				int num = 0;
				int num2 = DGVRegistros.Rows.Count - 2;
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
					if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DGVRegistros.Rows[num3].Cells[0].Value)))
					{
						DGVRegistros.Rows[num3].Cells[0].Value = num3 + 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[3].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[5].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[3].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[8].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[10].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[8].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[13].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[15].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[13].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[18].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[20].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[18].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[23].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[25].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[23].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[28].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[30].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[28].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[33].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[35].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[33].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[38].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[40].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[38].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[43].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[45].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[43].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[48].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[50].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[48].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[53].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[55].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[53].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[58].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[60].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[58].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[63].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[65].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[63].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[68].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[70].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[68].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[73].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[75].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[73].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[78].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[80].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[78].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[83].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[85].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[83].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[88].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[90].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[88].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[93].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[95].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[93].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[98].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[100].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[98].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[103].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[105].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[103].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[108].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[110].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[108].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[113].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[115].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[113].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[118].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[120].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[118].Value = 1;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(DGVRegistros.Rows[num3].Cells[123].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVRegistros.Rows[num3].Cells[125].Value, "", TextCompare: false))))
					{
						DGVRegistros.Rows[num3].Cells[123].Value = 1;
					}
					array = (string[])Utils.CopyArray(array, new string[num + 1]);
					array[num] = "INSERT INTO relacionesestL (item, codigo, ";
					string[] array2 = array;
					int num6 = num;
					array2[num6] = array[num6] + "examen1, cantidad1, examen2, cantidad2, examen3, cantidad3, examen4, cantidad4, examen5, cantidad5, ";
					string[] array3 = array;
					num6 = num;
					array3[num6] = array[num6] + "examen6, cantidad6, examen7, cantidad7, examen8, cantidad8, examen9, cantidad9, examen10, cantidad10, ";
					string[] array4 = array;
					num6 = num;
					array4[num6] = array[num6] + "examen11, cantidad11, examen12, cantidad12, examen13, cantidad13, examen14, cantidad14, examen15, cantidad15, ";
					string[] array5 = array;
					num6 = num;
					array5[num6] = array[num6] + "examen16, cantidad16, examen17, cantidad17, examen18, cantidad18, examen19, cantidad19, examen20, cantidad20, ";
					string[] array6 = array;
					num6 = num;
					array6[num6] = array[num6] + "examen21, cantidad21, examen22, cantidad22, examen23, cantidad23, examen24, cantidad24, examen25, cantidad25, ";
					string[] array7 = array;
					num6 = num;
					array7[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("habilitado) VALUES (", DGVRegistros.Rows[num3].Cells[0].Value), ", '"), DGVRegistros.Rows[num3].Cells[1].Value), "', '")));
					string[] array8 = array;
					num6 = num;
					array8[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[5].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[3].Value), "', '")));
					string[] array9 = array;
					num6 = num;
					array9[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[10].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[8].Value), "', '")));
					string[] array10 = array;
					num6 = num;
					array10[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[15].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[13].Value), "', '")));
					string[] array11 = array;
					num6 = num;
					array11[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[20].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[18].Value), "', '")));
					string[] array12 = array;
					num6 = num;
					array12[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[25].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[23].Value), "', '")));
					string[] array13 = array;
					num6 = num;
					array13[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[30].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[28].Value), "', '")));
					string[] array14 = array;
					num6 = num;
					array14[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[35].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[33].Value), "', '")));
					string[] array15 = array;
					num6 = num;
					array15[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[40].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[38].Value), "', '")));
					string[] array16 = array;
					num6 = num;
					array16[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[45].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[43].Value), "', '")));
					string[] array17 = array;
					num6 = num;
					array17[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[50].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[48].Value), "', '")));
					string[] array18 = array;
					num6 = num;
					array18[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[55].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[53].Value), "', '")));
					string[] array19 = array;
					num6 = num;
					array19[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[60].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[58].Value), "', '")));
					string[] array20 = array;
					num6 = num;
					array20[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[65].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[63].Value), "', '")));
					string[] array21 = array;
					num6 = num;
					array21[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[70].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[68].Value), "', '")));
					string[] array22 = array;
					num6 = num;
					array22[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[75].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[73].Value), "', '")));
					string[] array23 = array;
					num6 = num;
					array23[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[80].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[78].Value), "', '")));
					string[] array24 = array;
					num6 = num;
					array24[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[85].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[83].Value), "', '")));
					string[] array25 = array;
					num6 = num;
					array25[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[90].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[88].Value), "', '")));
					string[] array26 = array;
					num6 = num;
					array26[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[95].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[93].Value), "', '")));
					string[] array27 = array;
					num6 = num;
					array27[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[100].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[98].Value), "', '")));
					string[] array28 = array;
					num6 = num;
					array28[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[105].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[103].Value), "', '")));
					string[] array29 = array;
					num6 = num;
					array29[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[110].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[108].Value), "', '")));
					string[] array30 = array;
					num6 = num;
					array30[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[115].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[113].Value), "', '")));
					string[] array31 = array;
					num6 = num;
					array31[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[120].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[118].Value), "', '")));
					string[] array32 = array;
					num6 = num;
					array32[num6] = Conversions.ToString(Operators.AddObject(array[num6], Operators.ConcatenateObject(Operators.ConcatenateObject(Class4.CodigoDe("P", Conversions.ToString(DGVRegistros.Rows[num3].Cells[125].Value), "compacto") + "', '", DGVRegistros.Rows[num3].Cells[123].Value), "', 1)")));
					num++;
					num3++;
				}
				if (num > 0)
				{
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					oleDbConnection2.Open();
					int num7 = num - 1;
					int num8 = 0;
					while (true)
					{
						int num9 = num8;
						int num5 = num7;
						if (num9 > num5)
						{
							break;
						}
						OleDbCommand oleDbCommand2 = new OleDbCommand(array[num8], oleDbConnection2);
						object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
						num8++;
					}
					oleDbConnection2.Close();
				}
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand3 = new OleDbCommand("DELETE FROM relacionesestL WHERE habilitado= 0", oleDbConnection3);
				oleDbConnection3.Open();
				object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				oleDbConnection3.Close();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand4 = new OleDbCommand("UPDATE relacionesestL SET habilitado= 1", oleDbConnection4);
				oleDbConnection4.Open();
				object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
				oleDbConnection4.Close();
				MessageBox.Show(ex2.Message, "Interrupción al grabar relaciones", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
			LeerRelaciones();
			DGVRegistros.ReadOnly = true;
			BModificar.Visible = true;
			BAceptar.Visible = false;
			BCancelar.Visible = false;
		}
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		LeerRelaciones();
		DGVRegistros.ReadOnly = true;
		BModificar.Visible = true;
		BAceptar.Visible = false;
		BCancelar.Visible = false;
	}

	private void DGVRegistros_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if ((e.ColumnIndex == 2) | (e.ColumnIndex == 4) | (e.ColumnIndex == 5) | (e.ColumnIndex == 7) | (e.ColumnIndex == 9) | (e.ColumnIndex == 10))
		{
			e.Cancel = true;
		}
		if ((e.ColumnIndex == 12) | (e.ColumnIndex == 14) | (e.ColumnIndex == 15) | (e.ColumnIndex == 17) | (e.ColumnIndex == 19) | (e.ColumnIndex == 20))
		{
			e.Cancel = true;
		}
		if ((e.ColumnIndex == 22) | (e.ColumnIndex == 24) | (e.ColumnIndex == 25) | (e.ColumnIndex == 27) | (e.ColumnIndex == 29) | (e.ColumnIndex == 30))
		{
			e.Cancel = true;
		}
		if ((e.ColumnIndex == 32) | (e.ColumnIndex == 34) | (e.ColumnIndex == 35) | (e.ColumnIndex == 37) | (e.ColumnIndex == 39) | (e.ColumnIndex == 40))
		{
			e.Cancel = true;
		}
		if ((e.ColumnIndex == 42) | (e.ColumnIndex == 44) | (e.ColumnIndex == 45) | (e.ColumnIndex == 47) | (e.ColumnIndex == 49) | (e.ColumnIndex == 50))
		{
			e.Cancel = true;
		}
		if ((e.ColumnIndex == 52) | (e.ColumnIndex == 54) | (e.ColumnIndex == 55) | (e.ColumnIndex == 57) | (e.ColumnIndex == 59) | (e.ColumnIndex == 60))
		{
			e.Cancel = true;
		}
		if ((e.ColumnIndex == 62) | (e.ColumnIndex == 64) | (e.ColumnIndex == 65) | (e.ColumnIndex == 67) | (e.ColumnIndex == 69) | (e.ColumnIndex == 70))
		{
			e.Cancel = true;
		}
		if ((e.ColumnIndex == 72) | (e.ColumnIndex == 74) | (e.ColumnIndex == 75) | (e.ColumnIndex == 77) | (e.ColumnIndex == 79) | (e.ColumnIndex == 80))
		{
			e.Cancel = true;
		}
		if ((e.ColumnIndex == 82) | (e.ColumnIndex == 84) | (e.ColumnIndex == 85) | (e.ColumnIndex == 87) | (e.ColumnIndex == 89) | (e.ColumnIndex == 90))
		{
			e.Cancel = true;
		}
		if ((e.ColumnIndex == 92) | (e.ColumnIndex == 94) | (e.ColumnIndex == 95) | (e.ColumnIndex == 97) | (e.ColumnIndex == 99) | (e.ColumnIndex == 100))
		{
			e.Cancel = true;
		}
		if ((e.ColumnIndex == 102) | (e.ColumnIndex == 104) | (e.ColumnIndex == 105) | (e.ColumnIndex == 107) | (e.ColumnIndex == 109) | (e.ColumnIndex == 110))
		{
			e.Cancel = true;
		}
		if ((e.ColumnIndex == 112) | (e.ColumnIndex == 114) | (e.ColumnIndex == 115) | (e.ColumnIndex == 117) | (e.ColumnIndex == 119) | (e.ColumnIndex == 120))
		{
			e.Cancel = true;
		}
		if ((e.ColumnIndex == 122) | (e.ColumnIndex == 124) | (e.ColumnIndex == 125) | (e.ColumnIndex == 127) | (e.ColumnIndex == 129) | (e.ColumnIndex == 130))
		{
			e.Cancel = true;
		}
	}

	private void DGVRegistros_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (!DGVRegistros.ReadOnly && ((e.ColumnIndex == 6) | (e.ColumnIndex == 11) | (e.ColumnIndex == 16) | (e.ColumnIndex == 21) | (e.ColumnIndex == 26) | (e.ColumnIndex == 31) | (e.ColumnIndex == 36) | (e.ColumnIndex == 41) | (e.ColumnIndex == 46) | (e.ColumnIndex == 51) | (e.ColumnIndex == 56) | (e.ColumnIndex == 61) | (e.ColumnIndex == 66) | (e.ColumnIndex == 71) | (e.ColumnIndex == 76) | (e.ColumnIndex == 81) | (e.ColumnIndex == 86) | (e.ColumnIndex == 91) | (e.ColumnIndex == 96) | (e.ColumnIndex == 101) | (e.ColumnIndex == 106) | (e.ColumnIndex == 111) | (e.ColumnIndex == 116) | (e.ColumnIndex == 121) | (e.ColumnIndex == 126)))
		{
			fila = e.RowIndex;
			columna = checked(e.ColumnIndex - 1);
			LBExamenes1.Visible = true;
			LBExamenes1.Focus();
		}
	}

	private void LBExamenes1_Click(object sender, EventArgs e)
	{
		if (LBExamenes1.SelectedIndex != -1)
		{
			DGVRegistros.Rows[fila].Cells[columna].Value = LBExamenes1.Text;
			LBExamenes1.Visible = false;
		}
	}

	private void LBExamenes1_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0 && LBExamenes1.SelectedIndex != -1)
		{
			DGVRegistros.Rows[fila].Cells[columna].Value = LBExamenes1.Text;
			LBExamenes1.Visible = false;
		}
	}

	private void LBExamenes1_LostFocus(object sender, EventArgs e)
	{
		LBExamenes1.Visible = false;
	}
}
