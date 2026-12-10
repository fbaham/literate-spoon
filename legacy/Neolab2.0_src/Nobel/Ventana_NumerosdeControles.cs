using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_NumerosdeControles : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("DGVEquipos")]
	private DataGridView _DGVEquipos;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TBControl3")]
	private TextBox _TBControl3;

	[AccessedThroughProperty("TBControl2")]
	private TextBox _TBControl2;

	[AccessedThroughProperty("TBControl1")]
	private TextBox _TBControl1;

	[AccessedThroughProperty("BModificarI")]
	private Button _BModificarI;

	[AccessedThroughProperty("BCancelarI")]
	private Button _BCancelarI;

	[AccessedThroughProperty("BAceptarI")]
	private Button _BAceptarI;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("CBPerfil")]
	private ComboBox _CBPerfil;

	[AccessedThroughProperty("BImpE1")]
	private Button _BImpE1;

	[AccessedThroughProperty("BImpE2")]
	private Button _BImpE2;

	[AccessedThroughProperty("BImpE3")]
	private Button _BImpE3;

	[AccessedThroughProperty("SerialPort1")]
	private SerialPort _SerialPort1;

	[AccessedThroughProperty("TBEstacion")]
	private TextBox _TBEstacion;

	private string servidorlab;

	private bool proceso;

	private string[] e_posX;

	private string[] e_posY;

	private string[] e_rot;

	private string[] e_expX;

	private string[] e_expY;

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
				_DGVEquipos.CurrentCellChanged -= DGVEquipos_CurrentCellChanged;
			}
			_DGVEquipos = value;
			if (_DGVEquipos != null)
			{
				_DGVEquipos.CurrentCellChanged += DGVEquipos_CurrentCellChanged;
			}
		}
	}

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

	internal virtual Label Label4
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

	internal virtual Label Label3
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

	internal virtual TextBox TBControl3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBControl3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBControl3 != null)
			{
				_TBControl3.KeyPress -= TBControl3_KeyPress;
			}
			_TBControl3 = value;
			if (_TBControl3 != null)
			{
				_TBControl3.KeyPress += TBControl3_KeyPress;
			}
		}
	}

	internal virtual TextBox TBControl2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBControl2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBControl2 != null)
			{
				_TBControl2.KeyPress -= TBControl2_KeyPress;
			}
			_TBControl2 = value;
			if (_TBControl2 != null)
			{
				_TBControl2.KeyPress += TBControl2_KeyPress;
			}
		}
	}

	internal virtual TextBox TBControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBControl1 != null)
			{
				_TBControl1.KeyPress -= TBControl1_KeyPress;
			}
			_TBControl1 = value;
			if (_TBControl1 != null)
			{
				_TBControl1.KeyPress += TBControl1_KeyPress;
			}
		}
	}

	internal virtual Button BModificarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarI != null)
			{
				_BModificarI.Click -= BModificarI_Click;
			}
			_BModificarI = value;
			if (_BModificarI != null)
			{
				_BModificarI.Click += BModificarI_Click;
			}
		}
	}

	internal virtual Button BCancelarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarI != null)
			{
				_BCancelarI.Click -= BCancelarI_Click;
			}
			_BCancelarI = value;
			if (_BCancelarI != null)
			{
				_BCancelarI.Click += BCancelarI_Click;
			}
		}
	}

	internal virtual Button BAceptarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarI != null)
			{
				_BAceptarI.Click -= BAceptarI_Click;
			}
			_BAceptarI = value;
			if (_BAceptarI != null)
			{
				_BAceptarI.Click += BAceptarI_Click;
			}
		}
	}

	internal virtual GroupBox GroupBox2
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

	internal virtual ComboBox CBPerfil
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPerfil;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPerfil = value;
		}
	}

	internal virtual Button BImpE1
	{
		[DebuggerNonUserCode]
		get
		{
			return _BImpE1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BImpE1 != null)
			{
				_BImpE1.Click -= BImpE1_Click;
			}
			_BImpE1 = value;
			if (_BImpE1 != null)
			{
				_BImpE1.Click += BImpE1_Click;
			}
		}
	}

	internal virtual Button BImpE2
	{
		[DebuggerNonUserCode]
		get
		{
			return _BImpE2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BImpE2 != null)
			{
				_BImpE2.Click -= BImpE2_Click;
			}
			_BImpE2 = value;
			if (_BImpE2 != null)
			{
				_BImpE2.Click += BImpE2_Click;
			}
		}
	}

	internal virtual Button BImpE3
	{
		[DebuggerNonUserCode]
		get
		{
			return _BImpE3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BImpE3 != null)
			{
				_BImpE3.Click -= BImpE3_Click;
			}
			_BImpE3 = value;
			if (_BImpE3 != null)
			{
				_BImpE3.Click += BImpE3_Click;
			}
		}
	}

	internal virtual SerialPort SerialPort1
	{
		[DebuggerNonUserCode]
		get
		{
			return _SerialPort1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SerialPort1 = value;
		}
	}

	internal virtual TextBox TBEstacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEstacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEstacion = value;
		}
	}

	public Ventana_NumerosdeControles()
	{
		Load += NumerosControles_Load;
		__ENCList.Add(new WeakReference(this));
		e_posX = new string[40];
		e_posY = new string[40];
		e_rot = new string[40];
		e_expX = new string[40];
		e_expY = new string[40];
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
		this.components = new System.ComponentModel.Container();
		this._DGVEquipos = new System.Windows.Forms.DataGridView();
		this._DGVEquipos.CurrentCellChanged += new System.EventHandler(this.DGVEquipos_CurrentCellChanged);
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this._TBControl3 = new System.Windows.Forms.TextBox();
		this._TBControl3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBControl3_KeyPress);
		this._TBControl2 = new System.Windows.Forms.TextBox();
		this._TBControl2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBControl2_KeyPress);
		this._TBControl1 = new System.Windows.Forms.TextBox();
		this._TBControl1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBControl1_KeyPress);
		this._BModificarI = new System.Windows.Forms.Button();
		this._BModificarI.Click += new System.EventHandler(this.BModificarI_Click);
		this._BCancelarI = new System.Windows.Forms.Button();
		this._BCancelarI.Click += new System.EventHandler(this.BCancelarI_Click);
		this._BAceptarI = new System.Windows.Forms.Button();
		this._BAceptarI.Click += new System.EventHandler(this.BAceptarI_Click);
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.CBPerfil = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this._BImpE1 = new System.Windows.Forms.Button();
		this._BImpE1.Click += new System.EventHandler(this.BImpE1_Click);
		this._BImpE2 = new System.Windows.Forms.Button();
		this._BImpE2.Click += new System.EventHandler(this.BImpE2_Click);
		this._BImpE3 = new System.Windows.Forms.Button();
		this._BImpE3.Click += new System.EventHandler(this.BImpE3_Click);
		this.SerialPort1 = new System.IO.Ports.SerialPort(this.components);
		this.TBEstacion = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this._DGVEquipos).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.SuspendLayout();
		this._DGVEquipos.AllowUserToAddRows = false;
		this._DGVEquipos.AllowUserToDeleteRows = false;
		this._DGVEquipos.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVEquipos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVEquipos = this._DGVEquipos;
		System.Drawing.Point location = new System.Drawing.Point(23, 164);
		dGVEquipos.Location = location;
		this._DGVEquipos.Name = "DGVEquipos";
		this._DGVEquipos.ReadOnly = true;
		this._DGVEquipos.RowHeadersVisible = false;
		this._DGVEquipos.RowHeadersWidth = 24;
		this._DGVEquipos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVEquipos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVEquipos2 = this._DGVEquipos;
		System.Drawing.Size size = new System.Drawing.Size(334, 178);
		dGVEquipos2.Size = size;
		this._DGVEquipos.TabIndex = 58;
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this._TBControl3);
		this.GroupBox1.Controls.Add(this._TBControl2);
		this.GroupBox1.Controls.Add(this._TBControl1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(84, 7);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(198, 93);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 77;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Controles";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label = this.Label5;
		location = new System.Drawing.Point(11, 66);
		label.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label2 = this.Label5;
		size = new System.Drawing.Size(46, 13);
		label2.Size = size;
		this.Label5.TabIndex = 61;
		this.Label5.Text = "Nivel 3";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(11, 42);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(46, 13);
		label4.Size = size;
		this.Label4.TabIndex = 60;
		this.Label4.Text = "Nivel 2";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(11, 18);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(46, 13);
		label6.Size = size;
		this.Label3.TabIndex = 59;
		this.Label3.Text = "Nivel 1";
		this._TBControl3.BackColor = System.Drawing.SystemColors.Window;
		this._TBControl3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBControl3.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBControl = this._TBControl3;
		location = new System.Drawing.Point(60, 63);
		tBControl.Location = location;
		this._TBControl3.MaxLength = 15;
		this._TBControl3.Name = "TBControl3";
		this._TBControl3.ReadOnly = true;
		System.Windows.Forms.TextBox tBControl2 = this._TBControl3;
		size = new System.Drawing.Size(125, 22);
		tBControl2.Size = size;
		this._TBControl3.TabIndex = 58;
		this._TBControl3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._TBControl2.BackColor = System.Drawing.SystemColors.Window;
		this._TBControl2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBControl2.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBControl3 = this._TBControl2;
		location = new System.Drawing.Point(60, 39);
		tBControl3.Location = location;
		this._TBControl2.MaxLength = 15;
		this._TBControl2.Name = "TBControl2";
		this._TBControl2.ReadOnly = true;
		System.Windows.Forms.TextBox tBControl4 = this._TBControl2;
		size = new System.Drawing.Size(125, 22);
		tBControl4.Size = size;
		this._TBControl2.TabIndex = 57;
		this._TBControl2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._TBControl1.BackColor = System.Drawing.SystemColors.Window;
		this._TBControl1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBControl1.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBControl5 = this._TBControl1;
		location = new System.Drawing.Point(60, 15);
		tBControl5.Location = location;
		this._TBControl1.MaxLength = 15;
		this._TBControl1.Name = "TBControl1";
		this._TBControl1.ReadOnly = true;
		System.Windows.Forms.TextBox tBControl6 = this._TBControl1;
		size = new System.Drawing.Size(125, 22);
		tBControl6.Size = size;
		this._TBControl1.TabIndex = 56;
		this._TBControl1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.Button bModificarI = this._BModificarI;
		location = new System.Drawing.Point(45, 349);
		bModificarI.Location = location;
		this._BModificarI.Name = "BModificarI";
		System.Windows.Forms.Button bModificarI2 = this._BModificarI;
		size = new System.Drawing.Size(69, 24);
		bModificarI2.Size = size;
		this._BModificarI.TabIndex = 78;
		this._BModificarI.Text = "Modificar";
		this._BModificarI.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarI = this._BCancelarI;
		location = new System.Drawing.Point(271, 349);
		bCancelarI.Location = location;
		this._BCancelarI.Name = "BCancelarI";
		System.Windows.Forms.Button bCancelarI2 = this._BCancelarI;
		size = new System.Drawing.Size(69, 24);
		bCancelarI2.Size = size;
		this._BCancelarI.TabIndex = 80;
		this._BCancelarI.Text = "Cancelar";
		this._BCancelarI.UseVisualStyleBackColor = true;
		this._BCancelarI.Visible = false;
		System.Windows.Forms.Button bAceptarI = this._BAceptarI;
		location = new System.Drawing.Point(196, 349);
		bAceptarI.Location = location;
		this._BAceptarI.Name = "BAceptarI";
		System.Windows.Forms.Button bAceptarI2 = this._BAceptarI;
		size = new System.Drawing.Size(69, 24);
		bAceptarI2.Size = size;
		this._BAceptarI.TabIndex = 79;
		this._BAceptarI.Text = "Aceptar";
		this._BAceptarI.UseVisualStyleBackColor = true;
		this._BAceptarI.Visible = false;
		this.GroupBox2.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox2.Controls.Add(this.CBPerfil);
		this.GroupBox2.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(84, 99);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(231, 48);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 81;
		this.GroupBox2.TabStop = false;
		this.CBPerfil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPerfil.Enabled = false;
		this.CBPerfil.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBPerfil.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBPerfil = this.CBPerfil;
		location = new System.Drawing.Point(60, 17);
		cBPerfil.Location = location;
		this.CBPerfil.Name = "CBPerfil";
		System.Windows.Forms.ComboBox cBPerfil2 = this.CBPerfil;
		size = new System.Drawing.Size(154, 21);
		cBPerfil2.Size = size;
		this.CBPerfil.TabIndex = 193;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(11, 20);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(36, 13);
		label8.Size = size;
		this.Label1.TabIndex = 60;
		this.Label1.Text = "Perfil";
		System.Windows.Forms.Button bImpE = this._BImpE1;
		location = new System.Drawing.Point(287, 21);
		bImpE.Location = location;
		this._BImpE1.Name = "BImpE1";
		System.Windows.Forms.Button bImpE2 = this._BImpE1;
		size = new System.Drawing.Size(71, 24);
		bImpE2.Size = size;
		this._BImpE1.TabIndex = 82;
		this._BImpE1.Text = "Imp. Etiq.";
		this._BImpE1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bImpE3 = this._BImpE2;
		location = new System.Drawing.Point(287, 45);
		bImpE3.Location = location;
		this._BImpE2.Name = "BImpE2";
		System.Windows.Forms.Button bImpE4 = this._BImpE2;
		size = new System.Drawing.Size(71, 24);
		bImpE4.Size = size;
		this._BImpE2.TabIndex = 83;
		this._BImpE2.Text = "Imp. Etiq.";
		this._BImpE2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bImpE5 = this._BImpE3;
		location = new System.Drawing.Point(287, 69);
		bImpE5.Location = location;
		this._BImpE3.Name = "BImpE3";
		System.Windows.Forms.Button bImpE6 = this._BImpE3;
		size = new System.Drawing.Size(71, 24);
		bImpE6.Size = size;
		this._BImpE3.TabIndex = 84;
		this._BImpE3.Text = "Imp. Etiq.";
		this._BImpE3.UseVisualStyleBackColor = true;
		this.TBEstacion.BackColor = System.Drawing.SystemColors.Control;
		this.TBEstacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEstacion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEstacion = this.TBEstacion;
		location = new System.Drawing.Point(34, 14);
		tBEstacion.Location = location;
		this.TBEstacion.MaxLength = 2;
		this.TBEstacion.Name = "TBEstacion";
		this.TBEstacion.ReadOnly = true;
		System.Windows.Forms.TextBox tBEstacion2 = this.TBEstacion;
		size = new System.Drawing.Size(44, 23);
		tBEstacion2.Size = size;
		this.TBEstacion.TabIndex = 85;
		this.TBEstacion.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(382, 382);
		this.ClientSize = size;
		this.Controls.Add(this.TBEstacion);
		this.Controls.Add(this._BImpE3);
		this.Controls.Add(this._BImpE2);
		this.Controls.Add(this._BImpE1);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this._BModificarI);
		this.Controls.Add(this._BCancelarI);
		this.Controls.Add(this._BAceptarI);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this._DGVEquipos);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_NumerosdeControles";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Números de Identificación";
		((System.ComponentModel.ISupportInitialize)this._DGVEquipos).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void NumerosControles_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		proceso = true;
		FijarColumnas();
		LeerFormatoEtiquetas();
		LeerPerfiles();
		LeerEquipos();
		proceso = false;
	}

	public void LeerEquipos()
	{
		proceso = true;
		DGVEquipos.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM instanciasdefL ORDER BY instancia", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVEquipos.Rows.Add(oleDbDataReader["analizador"].ToString(), oleDbDataReader["numero"].ToString(), InstanciaDe(Conversions.ToInteger(oleDbDataReader["instancia"].ToString())), oleDbDataReader["instancia"].ToString(), oleDbDataReader["control1"].ToString(), oleDbDataReader["control2"].ToString(), oleDbDataReader["control3"].ToString(), NombreDe(oleDbDataReader["perfil"].ToString()));
				}
			}
		}
		proceso = false;
	}

	public void FijarColumnas()
	{
		DataGridView dGVEquipos = DGVEquipos;
		dGVEquipos.Columns.Clear();
		dGVEquipos.Columns.Add("Equipo", "Equipo");
		dGVEquipos.Columns[0].Width = 150;
		dGVEquipos.Columns.Add("#", "#");
		dGVEquipos.Columns[1].Width = 30;
		dGVEquipos.Columns.Add("Instancia", "Instancia");
		dGVEquipos.Columns[2].Width = 130;
		dGVEquipos.Columns.Add("n", "n");
		dGVEquipos.Columns[3].Visible = false;
		dGVEquipos.Columns.Add("control1", "control1");
		dGVEquipos.Columns[4].Visible = false;
		dGVEquipos.Columns.Add("control2", "control2");
		dGVEquipos.Columns[5].Visible = false;
		dGVEquipos.Columns.Add("control3", "control3");
		dGVEquipos.Columns[6].Visible = false;
		dGVEquipos.Columns.Add("perfil", "perfil");
		dGVEquipos.Columns[7].Visible = false;
		dGVEquipos.Columns.Add("", "");
		dGVEquipos.Columns[8].Width = 20;
		dGVEquipos.RowsDefaultCellStyle.BackColor = Color.White;
		dGVEquipos.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVEquipos = null;
	}

	public void LeerFormatoEtiquetas()
	{
		try
		{
			int num = Conversions.ToInteger(FormatoDe(TBEstacion.Text));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'B' AND conjunto= " + Conversions.ToString(num) + " ORDER BY elemento", oleDbConnection);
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
					int num2 = Conversions.ToInteger(oleDbDataReader["numero"]);
					int num3 = Conversions.ToInteger(oleDbDataReader["elemento"]);
					if (!((num2 == 31) | ((num2 == 0) & ((num3 == 0) | (num3 == 10) | (num3 == 20) | (num3 == 30) | (num3 == 40) | (num3 == 50) | (num3 == 60) | (num3 == 70) | (num3 == 80) | (num3 == 90) | (num3 == 100)))))
					{
						continue;
					}
					string text = oleDbDataReader["formato"].ToString();
					e_posX[num2] = oleDbDataReader["posicionx"].ToString();
					e_posY[num2] = oleDbDataReader["posiciony"].ToString();
					string left = oleDbDataReader["tipo"].ToString();
					if (Operators.CompareString(left, "T", TextCompare: false) == 0)
					{
						if (text.Length == 5)
						{
							e_rot[num2] = Strings.Mid(text, 1, 1);
							e_expX[num2] = Strings.Mid(text, 2, 1);
							e_expY[num2] = Strings.Mid(text, 3, 1);
						}
						else
						{
							e_rot[num2] = "0";
							e_expX[num2] = "2";
							e_expY[num2] = "1";
						}
					}
					if (Operators.CompareString(left, "C", TextCompare: false) != 0)
					{
						continue;
					}
					if (text.Length == 7)
					{
						e_expX[num2] = Strings.Mid(text, 1, 1);
						if (Operators.CompareString(Strings.Mid(text, 2, 1), "1", TextCompare: false) == 0)
						{
							e_rot[num2] = "B";
						}
						else
						{
							e_rot[num2] = "N";
						}
						e_expY[num2] = Strings.Format(Conversions.ToInteger(Strings.Mid(text, 3, 3)));
					}
					else
					{
						e_expX[num2] = "2";
						e_rot[num2] = "B";
						e_expY[num2] = "80";
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al leer Formato de Etiquetas", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public void LeerPerfiles()
	{
		CBPerfil.Items.Clear();
		CBPerfil.Items.Add("");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesgruL WHERE habilitado= 2 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBPerfil.Items.Add(oleDbDataReader["nombre"].ToString());
				}
			}
		}
	}

	public void Habilitar(string puerto)
	{
		try
		{
			SerialPort1.PortName = puerto;
			SerialPort1.Open();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public void DesHabilitar()
	{
		SerialPort1.Close();
	}

	public void ImprimirEtiqueta(string prefijo, string numero)
	{
		string text = PuertoDe(TBEstacion.Text);
		bool flag = default;
		bool flag2 = default;
		bool flag3 = default;
		bool flag4 = default;
		if (Operators.CompareString(Strings.Mid(text, 1, 1), "C", TextCompare: false) == 0)
		{
			flag = true;
			flag2 = false;
			flag3 = false;
			flag4 = false;
		}
		if (Operators.CompareString(Strings.Mid(text, 1, 1), "L", TextCompare: false) == 0)
		{
			flag = false;
			flag2 = true;
			flag3 = false;
			flag4 = false;
		}
		if (Operators.CompareString(Strings.Mid(text, 1, 1), "R", TextCompare: false) == 0)
		{
			flag = false;
			flag2 = false;
			flag3 = true;
			flag4 = false;
		}
		if (Operators.CompareString(Strings.Mid(text, 1, 1), "\\", TextCompare: false) == 0)
		{
			flag = false;
			flag2 = false;
			flag3 = false;
			flag4 = true;
		}
		if (Operators.CompareString(Strings.Mid(text, 1, 1), "U", TextCompare: false) == 0)
		{
			flag = false;
			flag2 = false;
			flag3 = false;
			flag4 = true;
		}
		if (Operators.CompareString(Strings.Mid(text, 1, 3), "USB", TextCompare: false) == 0)
		{
			text = "LPT" + Strings.Right(text, 1);
		}
		string text2 = default;
		if (Operators.CompareString(Strings.Mid(text, 1, 1), "R", TextCompare: false) == 0)
		{
			text2 = Strings.Mid(text, 2);
		}
		string[] array = new string[11];
		int num = 0;
		array[num] = "N\n";
		checked
		{
			num++;
			if (numero.Length < 6)
			{
				numero = Conversions.ToInteger(numero).ToString("000000");
			}
			string text3 = prefijo + numero;
			array[num] = "B" + e_posX[0] + "," + e_posY[0] + ",0,1," + e_expX[0] + "," + e_expX[0] + "," + e_expY[0] + "," + e_rot[0] + ",\"" + text3 + "\"\n";
			num++;
			string text4 = CBPerfil.Text;
			array[num] = "A" + e_posX[31] + "," + e_posY[31] + "," + e_rot[31] + ",1," + e_expX[31] + "," + e_expY[31] + ",N,\"" + text4 + "\"\n";
			num++;
			array[num] = "P\n";
			if (flag)
			{
				Habilitar(text);
			}
			object objectValue2 = default;
			if (flag2 | flag4)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Scripting.FileSystemObject"));
				object instance = objectValue;
				object[] array2 = new object[1] { text };
				object[] arguments = array2;
				bool[] array3 = new bool[1] { true };
				object obj = NewLateBinding.LateGet(instance, null, "CreateTextFile", arguments, null, null, array3);
				if (array3[0])
				{
					text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
				}
				objectValue2 = RuntimeHelpers.GetObjectValue(obj);
			}
			string text5 = default;
			string text6 = default;
			if (flag3)
			{
				text5 = "INSERT INTO etiquetasL (";
				text6 = "VALUES (";
			}
			int num2 = num;
			int num3 = 0;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (flag)
				{
					SerialPort1.Write(array[num3]);
				}
				else if (flag2)
				{
					object instance2 = objectValue2;
					object[] array2 = new object[1];
					object[] array4 = array2;
					int num6 = num3;
					array4[0] = array[num6];
					object[] array5 = array2;
					object[] arguments2 = array5;
					bool[] array3 = new bool[1] { true };
					NewLateBinding.LateCall(instance2, null, "Writeline", arguments2, null, null, array3, IgnoreReturn: true);
					if (array3[0])
					{
						array[num6] = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[0]), typeof(string));
					}
				}
				else if (flag4)
				{
					object instance3 = objectValue2;
					object[] array2 = new object[1];
					object[] array6 = array2;
					int num6 = num3;
					array6[0] = array[num6];
					object[] array5 = array2;
					object[] arguments3 = array5;
					bool[] array3 = new bool[1] { true };
					NewLateBinding.LateCall(instance3, null, "Writeline", arguments3, null, null, array3, IgnoreReturn: true);
					if (array3[0])
					{
						array[num6] = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[0]), typeof(string));
					}
				}
				else
				{
					text5 = text5 + "cmd" + (num3 + 1) + ", ";
					text6 = text6 + "'" + array[num3] + "', ";
				}
				num3++;
			}
			if (flag3)
			{
				int num7 = num + 1;
				while (true)
				{
					int num8 = num7;
					int num5 = 10;
					if (num8 > num5)
					{
						break;
					}
					text5 = text5 + "cmd" + (num7 + 1) + ", ";
					text6 += "'', ";
					num7++;
				}
				text5 += "n, procedencia) ";
				text6 = text6 + "1, '" + text2 + "')";
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(text5 + text6, oleDbConnection);
				oleDbConnection.Open();
				object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			if (flag)
			{
				DesHabilitar();
			}
			if (flag2 | flag4)
			{
				NewLateBinding.LateCall(objectValue2, null, "Close", new object[0], null, null, null, IgnoreReturn: true);
				object objectValue = null;
				objectValue2 = null;
			}
		}
	}

	private void BModificarI_Click(object sender, EventArgs e)
	{
		proceso = true;
		BModificarI.Visible = false;
		BAceptarI.Visible = true;
		BCancelarI.Visible = true;
		TBControl1.ReadOnly = false;
		TBControl2.ReadOnly = false;
		TBControl3.ReadOnly = false;
		CBPerfil.Enabled = true;
		TBControl1.Focus();
	}

	private void BAceptarI_Click(object sender, EventArgs e)
	{
		int num = Conversions.ToInteger(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[3].Value);
		string cmdText = "UPDATE instanciasdefL SET control1= '" + TBControl1.Text + "', control2= '" + TBControl2.Text + "', control3= '" + TBControl3.Text + "', perfil= '" + CodigoDe(CBPerfil.Text) + "' WHERE instancia= " + Conversions.ToString(num);
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[4].Value = TBControl1.Text;
		DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[5].Value = TBControl2.Text;
		DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[6].Value = TBControl3.Text;
		DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[7].Value = CBPerfil.Text;
		BModificarI.Visible = true;
		BAceptarI.Visible = false;
		BCancelarI.Visible = false;
		TBControl1.ReadOnly = true;
		TBControl2.ReadOnly = true;
		TBControl3.ReadOnly = true;
		CBPerfil.Enabled = false;
		proceso = false;
	}

	private void BCancelarI_Click(object sender, EventArgs e)
	{
		TBControl1.Text = Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[4].Value);
		TBControl2.Text = Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[5].Value);
		TBControl3.Text = Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[6].Value);
		CBPerfil.Text = Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[7].Value);
		BModificarI.Visible = true;
		BAceptarI.Visible = false;
		BCancelarI.Visible = false;
		TBControl1.ReadOnly = true;
		TBControl2.ReadOnly = true;
		TBControl3.ReadOnly = true;
		CBPerfil.Enabled = false;
		proceso = false;
	}

	private void BImpE1_Click(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBControl1.Text))
		{
			ImprimirEtiqueta("01", TBControl1.Text);
		}
	}

	private void BImpE2_Click(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBControl2.Text))
		{
			ImprimirEtiqueta("02", TBControl2.Text);
		}
	}

	private void BImpE3_Click(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBControl3.Text))
		{
			ImprimirEtiqueta("03", TBControl3.Text);
		}
	}

	private void DGVEquipos_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			TBControl1.Text = Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[4].Value);
			TBControl2.Text = Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[5].Value);
			TBControl3.Text = Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[6].Value);
			CBPerfil.Text = Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[7].Value);
		}
	}

	private void TBControl1_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void TBControl2_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void TBControl3_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	public string InstanciaDe(int einstancia)
	{
		string text = default;
		return einstancia switch
		{
			2 => "Segunda", 
			3 => "Tercera", 
			4 => "Cuarta", 
			5 => "Quinta", 
			6 => "Sexta", 
			7 => "Séptima", 
			8 => "Octava", 
			9 => "Novena", 
			10 => "Décima", 
			11 => "Décimo Primera", 
			12 => "Décimo Segunda", 
			13 => "Décimo Tercera", 
			14 => "Décimo Cuarta", 
			15 => "Décimo Quinta", 
			16 => "Décimo Sexta", 
			_ => text, 
		};
	}

	public string PuertoDe(string estacion)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT puerto FROM parametroslocL WHERE estacion= '" + estacion + "' AND red= 1", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["puerto"].ToString();
			}
			return string.Empty;
		}
	}

	public string FormatoDe(string estacion)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT formato FROM parametroslocL WHERE estacion= '" + estacion + "' AND red= 1", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToString(Conversions.ToInteger(oleDbDataReader["formato"]));
			}
			return Conversions.ToString(0);
		}
	}

	public string CodigoDe(string perfil)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesgruL WHERE habilitado= 2 AND nombre= '" + perfil + "'", oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = oleDbDataReader["codigo"].ToString();
				return result;
			}
		}
		return result;
	}

	public string NombreDe(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM examenesgruL WHERE habilitado= 2 AND codigo= '" + codigo + "'", oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = oleDbDataReader["nombre"].ToString();
				return result;
			}
		}
		return result;
	}
}
