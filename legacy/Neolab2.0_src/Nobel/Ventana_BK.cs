using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_BK : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("DGVRegistro")]
	private DataGridView _DGVRegistro;

	[AccessedThroughProperty("BIncorporar")]
	private System.Windows.Forms.Button _BIncorporar;

	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[AccessedThroughProperty("TBArchivoTxt")]
	private System.Windows.Forms.TextBox _TBArchivoTxt;

	[AccessedThroughProperty("Label2")]
	private System.Windows.Forms.Label _Label2;

	[AccessedThroughProperty("TBFechaTxt")]
	private System.Windows.Forms.TextBox _TBFechaTxt;

	[AccessedThroughProperty("TBOk")]
	private System.Windows.Forms.TextBox _TBOk;

	[AccessedThroughProperty("TBCol1")]
	private System.Windows.Forms.TextBox _TBCol1;

	[AccessedThroughProperty("TBCol2")]
	private System.Windows.Forms.TextBox _TBCol2;

	[AccessedThroughProperty("TBCol3")]
	private System.Windows.Forms.TextBox _TBCol3;

	[AccessedThroughProperty("TBCol4")]
	private System.Windows.Forms.TextBox _TBCol4;

	[AccessedThroughProperty("Label3")]
	private System.Windows.Forms.Label _Label3;

	[AccessedThroughProperty("BLeerTxT")]
	private System.Windows.Forms.Button _BLeerTxT;

	[AccessedThroughProperty("GroupBox1")]
	private System.Windows.Forms.GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private System.Windows.Forms.GroupBox _GroupBox2;

	[AccessedThroughProperty("TBArchivoExc")]
	private System.Windows.Forms.TextBox _TBArchivoExc;

	[AccessedThroughProperty("BLeerExc")]
	private System.Windows.Forms.Button _BLeerExc;

	[AccessedThroughProperty("Label4")]
	private System.Windows.Forms.Label _Label4;

	[AccessedThroughProperty("Label5")]
	private System.Windows.Forms.Label _Label5;

	[AccessedThroughProperty("TBFechaExc")]
	private System.Windows.Forms.TextBox _TBFechaExc;

	[AccessedThroughProperty("TBFecha")]
	private System.Windows.Forms.TextBox _TBFecha;

	internal virtual DataGridView DGVRegistro
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVRegistro;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVRegistro = value;
		}
	}

	internal virtual System.Windows.Forms.Button BIncorporar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BIncorporar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BIncorporar != null)
			{
				_BIncorporar.Click -= BIncorporar_Click;
			}
			_BIncorporar = value;
			if (_BIncorporar != null)
			{
				_BIncorporar.Click += BIncorporar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label1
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

	internal virtual System.Windows.Forms.TextBox TBArchivoTxt
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBArchivoTxt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBArchivoTxt = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label2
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

	internal virtual System.Windows.Forms.TextBox TBFechaTxt
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFechaTxt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFechaTxt = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBOk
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

	internal virtual System.Windows.Forms.TextBox TBCol1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCol1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCol1 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCol2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCol2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCol2 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCol3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCol3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCol3 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCol4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCol4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCol4 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual System.Windows.Forms.Button BLeerTxT
	{
		[DebuggerNonUserCode]
		get
		{
			return _BLeerTxT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BLeerTxT != null)
			{
				_BLeerTxT.Click -= BLeerTxt_Click;
			}
			_BLeerTxT = value;
			if (_BLeerTxT != null)
			{
				_BLeerTxT.Click += BLeerTxt_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.GroupBox GroupBox1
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

	internal virtual System.Windows.Forms.GroupBox GroupBox2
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

	internal virtual System.Windows.Forms.TextBox TBArchivoExc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBArchivoExc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBArchivoExc = value;
		}
	}

	internal virtual System.Windows.Forms.Button BLeerExc
	{
		[DebuggerNonUserCode]
		get
		{
			return _BLeerExc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BLeerExc != null)
			{
				_BLeerExc.Click -= BLeerExc_Click;
			}
			_BLeerExc = value;
			if (_BLeerExc != null)
			{
				_BLeerExc.Click += BLeerExc_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label5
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

	internal virtual System.Windows.Forms.TextBox TBFechaExc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFechaExc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFechaExc = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFecha = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_BK()
	{
		Load += BK_Load;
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
		this.DGVRegistro = new System.Windows.Forms.DataGridView();
		this._BIncorporar = new System.Windows.Forms.Button();
		this._BIncorporar.Click += new System.EventHandler(this.BIncorporar_Click);
		this.Label1 = new System.Windows.Forms.Label();
		this.TBArchivoTxt = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.TBFechaTxt = new System.Windows.Forms.TextBox();
		this.TBOk = new System.Windows.Forms.TextBox();
		this.TBCol1 = new System.Windows.Forms.TextBox();
		this.TBCol2 = new System.Windows.Forms.TextBox();
		this.TBCol3 = new System.Windows.Forms.TextBox();
		this.TBCol4 = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this._BLeerTxT = new System.Windows.Forms.Button();
		this._BLeerTxT.Click += new System.EventHandler(this.BLeerTxt_Click);
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.TBArchivoExc = new System.Windows.Forms.TextBox();
		this._BLeerExc = new System.Windows.Forms.Button();
		this._BLeerExc.Click += new System.EventHandler(this.BLeerExc_Click);
		this.Label4 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBFechaExc = new System.Windows.Forms.TextBox();
		this.TBFecha = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this.DGVRegistro).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.SuspendLayout();
		this.DGVRegistro.AllowUserToAddRows = false;
		this.DGVRegistro.AllowUserToDeleteRows = false;
		this.DGVRegistro.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVRegistro.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVRegistro = this.DGVRegistro;
		System.Drawing.Point location = new System.Drawing.Point(34, 129);
		dGVRegistro.Location = location;
		this.DGVRegistro.Name = "DGVRegistro";
		this.DGVRegistro.ReadOnly = true;
		this.DGVRegistro.RowHeadersWidth = 24;
		this.DGVRegistro.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVRegistro2 = this.DGVRegistro;
		System.Drawing.Size size = new System.Drawing.Size(669, 507);
		dGVRegistro2.Size = size;
		this.DGVRegistro.TabIndex = 1;
		this._BIncorporar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bIncorporar = this._BIncorporar;
		location = new System.Drawing.Point(332, 642);
		bIncorporar.Location = location;
		this._BIncorporar.Name = "BIncorporar";
		System.Windows.Forms.Button bIncorporar2 = this._BIncorporar;
		size = new System.Drawing.Size(76, 24);
		bIncorporar2.Size = size;
		this._BIncorporar.TabIndex = 104;
		this._BIncorporar.Text = "Incorporar";
		this._BIncorporar.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(125, 18);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(52, 13);
		label2.Size = size;
		this.Label1.TabIndex = 105;
		this.Label1.Text = "Nombre";
		System.Windows.Forms.TextBox tBArchivoTxt = this.TBArchivoTxt;
		location = new System.Drawing.Point(184, 15);
		tBArchivoTxt.Location = location;
		this.TBArchivoTxt.Name = "TBArchivoTxt";
		this.TBArchivoTxt.ReadOnly = true;
		System.Windows.Forms.TextBox tBArchivoTxt2 = this.TBArchivoTxt;
		size = new System.Drawing.Size(224, 21);
		tBArchivoTxt2.Size = size;
		this.TBArchivoTxt.TabIndex = 106;
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(430, 19);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(40, 13);
		label4.Size = size;
		this.Label2.TabIndex = 107;
		this.Label2.Text = "Fecha";
		System.Windows.Forms.TextBox tBFechaTxt = this.TBFechaTxt;
		location = new System.Drawing.Point(476, 15);
		tBFechaTxt.Location = location;
		this.TBFechaTxt.Name = "TBFechaTxt";
		this.TBFechaTxt.ReadOnly = true;
		System.Windows.Forms.TextBox tBFechaTxt2 = this.TBFechaTxt;
		size = new System.Drawing.Size(102, 21);
		tBFechaTxt2.Size = size;
		this.TBFechaTxt.TabIndex = 108;
		System.Windows.Forms.TextBox tBOk = this.TBOk;
		location = new System.Drawing.Point(34, 642);
		tBOk.Location = location;
		this.TBOk.Name = "TBOk";
		System.Windows.Forms.TextBox tBOk2 = this.TBOk;
		size = new System.Drawing.Size(49, 21);
		tBOk2.Size = size;
		this.TBOk.TabIndex = 109;
		this.TBOk.Visible = false;
		System.Windows.Forms.TextBox tBCol = this.TBCol1;
		location = new System.Drawing.Point(102, 41);
		tBCol.Location = location;
		this.TBCol1.MaxLength = 3;
		this.TBCol1.Name = "TBCol1";
		System.Windows.Forms.TextBox tBCol2 = this.TBCol1;
		size = new System.Drawing.Size(36, 21);
		tBCol2.Size = size;
		this.TBCol1.TabIndex = 110;
		this.TBCol1.Text = "1";
		this.TBCol1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.TextBox tBCol3 = this.TBCol2;
		location = new System.Drawing.Point(261, 41);
		tBCol3.Location = location;
		this.TBCol2.MaxLength = 3;
		this.TBCol2.Name = "TBCol2";
		System.Windows.Forms.TextBox tBCol4 = this.TBCol2;
		size = new System.Drawing.Size(36, 21);
		tBCol4.Size = size;
		this.TBCol2.TabIndex = 111;
		this.TBCol2.Text = "11";
		this.TBCol2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.TextBox tBCol5 = this.TBCol3;
		location = new System.Drawing.Point(406, 41);
		tBCol5.Location = location;
		this.TBCol3.MaxLength = 3;
		this.TBCol3.Name = "TBCol3";
		System.Windows.Forms.TextBox tBCol6 = this.TBCol3;
		size = new System.Drawing.Size(36, 21);
		tBCol6.Size = size;
		this.TBCol3.TabIndex = 112;
		this.TBCol3.Text = "46";
		this.TBCol3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.TextBox tBCol7 = this.TBCol4;
		location = new System.Drawing.Point(566, 41);
		tBCol7.Location = location;
		this.TBCol4.MaxLength = 3;
		this.TBCol4.Name = "TBCol4";
		System.Windows.Forms.TextBox tBCol8 = this.TBCol4;
		size = new System.Drawing.Size(36, 21);
		tBCol8.Size = size;
		this.TBCol4.TabIndex = 113;
		this.TBCol4.Text = "70";
		this.TBCol4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label3.AutoSize = true;
		this.Label3.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(11, 43);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(86, 13);
		label6.Size = size;
		this.Label3.TabIndex = 114;
		this.Label3.Text = "Pos. Columna";
		this._BLeerTxT.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bLeerTxT = this._BLeerTxT;
		location = new System.Drawing.Point(621, 13);
		bLeerTxT.Location = location;
		this._BLeerTxT.Name = "BLeerTxT";
		System.Windows.Forms.Button bLeerTxT2 = this._BLeerTxT;
		size = new System.Drawing.Size(59, 24);
		bLeerTxT2.Size = size;
		this._BLeerTxT.TabIndex = 115;
		this._BLeerTxT.Text = "Leer";
		this._BLeerTxT.UseVisualStyleBackColor = true;
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this.TBArchivoTxt);
		this.GroupBox1.Controls.Add(this._BLeerTxT);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.TBCol4);
		this.GroupBox1.Controls.Add(this.TBCol3);
		this.GroupBox1.Controls.Add(this.TBFechaTxt);
		this.GroupBox1.Controls.Add(this.TBCol1);
		this.GroupBox1.Controls.Add(this.TBCol2);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(22, 54);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(693, 69);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 116;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Archivo de Texto";
		this.GroupBox2.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox2.Controls.Add(this.Label5);
		this.GroupBox2.Controls.Add(this.TBFechaExc);
		this.GroupBox2.Controls.Add(this.TBArchivoExc);
		this.GroupBox2.Controls.Add(this._BLeerExc);
		this.GroupBox2.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(22, 5);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(692, 49);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 117;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Archivo Excel";
		System.Windows.Forms.TextBox tBArchivoExc = this.TBArchivoExc;
		location = new System.Drawing.Point(184, 18);
		tBArchivoExc.Location = location;
		this.TBArchivoExc.Name = "TBArchivoExc";
		this.TBArchivoExc.ReadOnly = true;
		System.Windows.Forms.TextBox tBArchivoExc2 = this.TBArchivoExc;
		size = new System.Drawing.Size(224, 21);
		tBArchivoExc2.Size = size;
		this.TBArchivoExc.TabIndex = 117;
		this._BLeerExc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bLeerExc = this._BLeerExc;
		location = new System.Drawing.Point(621, 16);
		bLeerExc.Location = location;
		this._BLeerExc.Name = "BLeerExc";
		System.Windows.Forms.Button bLeerExc2 = this._BLeerExc;
		size = new System.Drawing.Size(59, 24);
		bLeerExc2.Size = size;
		this._BLeerExc.TabIndex = 118;
		this._BLeerExc.Text = "Leer";
		this._BLeerExc.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		this.Label4.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(125, 21);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(52, 13);
		label8.Size = size;
		this.Label4.TabIndex = 116;
		this.Label4.Text = "Nombre";
		this.Label5.AutoSize = true;
		this.Label5.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(430, 22);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(40, 13);
		label10.Size = size;
		this.Label5.TabIndex = 119;
		this.Label5.Text = "Fecha";
		System.Windows.Forms.TextBox tBFechaExc = this.TBFechaExc;
		location = new System.Drawing.Point(476, 18);
		tBFechaExc.Location = location;
		this.TBFechaExc.Name = "TBFechaExc";
		this.TBFechaExc.ReadOnly = true;
		System.Windows.Forms.TextBox tBFechaExc2 = this.TBFechaExc;
		size = new System.Drawing.Size(102, 21);
		tBFechaExc2.Size = size;
		this.TBFechaExc.TabIndex = 120;
		System.Windows.Forms.TextBox tBFecha = this.TBFecha;
		location = new System.Drawing.Point(601, 645);
		tBFecha.Location = location;
		this.TBFecha.Name = "TBFecha";
		this.TBFecha.ReadOnly = true;
		System.Windows.Forms.TextBox tBFecha2 = this.TBFecha;
		size = new System.Drawing.Size(102, 21);
		tBFecha2.Size = size;
		this.TBFecha.TabIndex = 118;
		this.TBFecha.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(734, 677);
		this.ClientSize = size;
		this.Controls.Add(this.TBFecha);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.TBOk);
		this.Controls.Add(this._BIncorporar);
		this.Controls.Add(this.DGVRegistro);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_BK";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Barnafi Krause";
		((System.ComponentModel.ISupportInitialize)this.DGVRegistro).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void BK_Load(object sender, EventArgs e)
	{
		TBArchivoTxt.Text = "barnafi_krause.txt";
		TBArchivoExc.Text = "barnafi_krause.xls";
		FijarColumnas();
	}

	public void FijarColumnas()
	{
		DataGridView dGVRegistro = DGVRegistro;
		dGVRegistro.Columns.Clear();
		dGVRegistro.Columns.Add("Columna 1", "Codigo");
		dGVRegistro.Columns[0].Width = 100;
		dGVRegistro.Columns.Add("Columna 2", "Examen");
		dGVRegistro.Columns[1].Width = 250;
		dGVRegistro.Columns.Add("Columna 3", "Resultado");
		dGVRegistro.Columns[2].Width = 175;
		dGVRegistro.Columns.Add("Columna 4", "Orden");
		dGVRegistro.Columns[3].Width = 100;
		dGVRegistro.Columns.Add("Columna 5", "#");
		dGVRegistro.Columns[4].Visible = false;
		dGVRegistro.Columns.Add("", "");
		dGVRegistro.Columns[5].Width = 20;
		dGVRegistro.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVRegistro = null;
	}

	public void LeerArchivoTxt()
	{
		try
		{
			if (!Versioned.IsNumeric(TBCol1.Text))
			{
				TBCol1.Text = "1";
			}
			if (!Versioned.IsNumeric(TBCol2.Text))
			{
				TBCol2.Text = "11";
			}
			if (!Versioned.IsNumeric(TBCol3.Text))
			{
				TBCol3.Text = "46";
			}
			if (!Versioned.IsNumeric(TBCol4.Text))
			{
				TBCol4.Text = "70";
			}
			int start = Conversions.ToInteger(TBCol1.Text);
			int start2 = Conversions.ToInteger(TBCol2.Text);
			int start3 = Conversions.ToInteger(TBCol3.Text);
			int start4 = Conversions.ToInteger(TBCol4.Text);
			string text = default;
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				text = "C:\\nobel1.0\\data";
			}
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				text = "C:\\neolab2.0\\data";
			}
			StreamReader streamReader = new StreamReader(text + "\\" + TBArchivoTxt.Text);
			string text2 = streamReader.ReadToEnd();
			streamReader.Close();
			streamReader.Dispose();
			string text3 = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + "-" + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00");
			string text4 = "bk(" + text3 + ").txt";
			StreamWriter streamWriter = new StreamWriter(text + "\\" + text4);
			streamWriter.Write(text2);
			streamWriter.Flush();
			streamWriter.Close();
			streamWriter.Dispose();
			DGVRegistro.Rows.Clear();
			int num = 1;
			string[] array = text2.Split('\n');
			if ((Operators.CompareString(Strings.Mid(array[0], 1, 10), "Resultados", TextCompare: false) == 0) & (Operators.CompareString(TBFechaTxt.Text, "", TextCompare: false) == 0))
			{
				TBFechaTxt.Text = Strings.Mid(array[0], 20, 2) + "." + Strings.Mid(array[0], 23, 2) + "." + Strings.Mid(array[0], 26, 4);
			}
			int num2 = Information.UBound(array);
			int num3 = 5;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (array[num3].Length > 1)
				{
					if (Operators.CompareString(Strings.Mid(array[num3], 9, 1), "-", TextCompare: false) == 0)
					{
						DGVRegistro.Rows.Add(Strings.Mid(array[num3], 1, 8).Trim(), Strings.Mid(array[num3], 11).Trim());
					}
					else
					{
						string text5 = Strings.Mid(array[num3], start, 10).Trim();
						string text6 = Strings.Mid(array[num3], start2, 30).Trim();
						string text7 = Strings.Mid(array[num3], start3, 24).Trim();
						string text8 = Strings.Mid(array[num3], start4, 10).Trim();
						if (Operators.CompareString(text7, "", TextCompare: false) == 0)
						{
							DGVRegistro.Rows.Add(text5, text6, text7, text8);
						}
						else
						{
							DGVRegistro.Rows.Add(text5, text6, text7, text8, num);
						}
					}
				}
				num3 = checked(num3 + 1);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
		finally
		{
			TBFecha.Text = TBFechaTxt.Text;
		}
	}

	public void LeerArchivoExc()
	{
		checked
		{
			try
			{
				string text = default;
				if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
				{
					text = "C:\\nobel1.0\\data";
				}
				if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
				{
					text = "C:\\neolab2.0\\data";
				}
				string filename = text + "\\" + TBArchivoExc.Text;
				Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
				Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
				Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
				string str = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[1, 1], null, "Value", new object[0], null, null, null));
				if ((Operators.CompareString(Strings.Mid(str, 1, 10), "Resultados", TextCompare: false) == 0) & (Operators.CompareString(TBFechaExc.Text, "", TextCompare: false) == 0))
				{
					TBFechaExc.Text = Strings.Mid(str, 20, 2) + "." + Strings.Mid(str, 23, 2) + "." + Strings.Mid(str, 26, 4);
				}
				DGVRegistro.Rows.Clear();
				int num = 0;
				int num2 = 5;
				bool flag = true;
				int num3 = 0;
				string text7 = default;
				string text8 = default;
				string text9 = default;
				while (num < 5)
				{
					string text2 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num2, 1], null, "Value", new object[0], null, null, null));
					string text3 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num2, 2], null, "Value", new object[0], null, null, null));
					string text4 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num2, 3], null, "Value", new object[0], null, null, null));
					string text5 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num2, 5], null, "Value", new object[0], null, null, null));
					num = ((!((Operators.CompareString(text2, "", TextCompare: false) != 0) | (Operators.CompareString(text3, "", TextCompare: false) != 0))) ? (num + 1) : 0);
					if (Operators.CompareString(Strings.Mid(text2, 9, 1), "-", TextCompare: false) == 0)
					{
						DGVRegistro.Rows.Add(Strings.Mid(text2, 1, 8).Trim(), Strings.Mid(text2, 11).Trim());
						flag = true;
					}
					else if (flag)
					{
						flag = false;
					}
					else
					{
						string text6 = text3;
						if (Operators.CompareString(text2, "", TextCompare: false) != 0)
						{
							text7 = text2;
							text8 = text4;
							text9 = text5;
							num3 = 1;
						}
						if (num < 2)
						{
							if ((Operators.CompareString(text2, "", TextCompare: false) == 0) & (Operators.CompareString(text3, "", TextCompare: false) == 0) & (Operators.CompareString(text4, "", TextCompare: false) == 0) & (Operators.CompareString(text5, "", TextCompare: false) == 0))
							{
								DGVRegistro.Rows.Add(text5, text2, text3, text4);
							}
							else
							{
								if (Operators.CompareString(text6, "", TextCompare: false) != 0)
								{
									DGVRegistro.Rows.Add(text9, text7, text6, text8, num3);
								}
								if ((Operators.CompareString(text2, "", TextCompare: false) == 0) & (Operators.CompareString(text6, "", TextCompare: false) != 0))
								{
									num3++;
								}
							}
						}
					}
					num2++;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
			finally
			{
				TBFecha.Text = TBFechaExc.Text;
			}
		}
	}

	private void BIncorporar_Click(object sender, EventArgs e)
	{
		TBOk.Text = "ok";
		Hide();
	}

	private void BLeerTxt_Click(object sender, EventArgs e)
	{
		LeerArchivoTxt();
	}

	private void BLeerExc_Click(object sender, EventArgs e)
	{
		LeerArchivoExc();
	}
}
