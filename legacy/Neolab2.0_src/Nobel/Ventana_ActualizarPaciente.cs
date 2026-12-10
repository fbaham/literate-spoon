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
public class Ventana_ActualizarPaciente : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("LE15")]
	private Label _LE15;

	[AccessedThroughProperty("LE14")]
	private Label _LE14;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	[AccessedThroughProperty("LE13")]
	private Label _LE13;

	[AccessedThroughProperty("TBEle15")]
	private TextBox _TBEle15;

	[AccessedThroughProperty("Label45")]
	private Label _Label45;

	[AccessedThroughProperty("TBEle14")]
	private TextBox _TBEle14;

	[AccessedThroughProperty("Label44")]
	private Label _Label44;

	[AccessedThroughProperty("TBEle13")]
	private TextBox _TBEle13;

	[AccessedThroughProperty("LEle15")]
	private Label _LEle15;

	[AccessedThroughProperty("LE12")]
	private Label _LE12;

	[AccessedThroughProperty("LEle14")]
	private Label _LEle14;

	[AccessedThroughProperty("Label43")]
	private Label _Label43;

	[AccessedThroughProperty("LEle13")]
	private Label _LEle13;

	[AccessedThroughProperty("LE11")]
	private Label _LE11;

	[AccessedThroughProperty("Label42")]
	private Label _Label42;

	[AccessedThroughProperty("TBEdad")]
	private TextBox _TBEdad;

	[AccessedThroughProperty("TBId")]
	private TextBox _TBId;

	[AccessedThroughProperty("LEle11")]
	private Label _LEle11;

	[AccessedThroughProperty("TBCedula")]
	private TextBox _TBCedula;

	[AccessedThroughProperty("LEle12")]
	private Label _LEle12;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBEle11")]
	private TextBox _TBEle11;

	[AccessedThroughProperty("CBSexo")]
	private ComboBox _CBSexo;

	[AccessedThroughProperty("TBEle12")]
	private TextBox _TBEle12;

	[AccessedThroughProperty("BEdad")]
	private Button _BEdad;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("TBFNac")]
	private MaskedTextBox _TBFNac;

	[AccessedThroughProperty("TBOk")]
	private TextBox _TBOk;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TBGE")]
	private TextBox _TBGE;

	[AccessedThroughProperty("TBNcorrel")]
	private TextBox _TBNcorrel;

	[AccessedThroughProperty("TBProc")]
	private TextBox _TBProc;

	[AccessedThroughProperty("TBRed")]
	private TextBox _TBRed;

	[AccessedThroughProperty("TBCuenta")]
	private TextBox _TBCuenta;

	private string servidorlab;

	private string ncorrel;

	private string proc;

	private int red;

	private bool cuenta;

	private bool digitover;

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

	internal virtual Label LE15
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE15 = value;
		}
	}

	internal virtual Label LE14
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE14 = value;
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

	internal virtual Label LE13
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE13 = value;
		}
	}

	internal virtual TextBox TBEle15
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle15 = value;
		}
	}

	internal virtual Label Label45
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label45;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label45 = value;
		}
	}

	internal virtual TextBox TBEle14
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle14 = value;
		}
	}

	internal virtual Label Label44
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label44;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label44 = value;
		}
	}

	internal virtual TextBox TBEle13
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle13 = value;
		}
	}

	internal virtual Label LEle15
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle15 = value;
		}
	}

	internal virtual Label LE12
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE12 = value;
		}
	}

	internal virtual Label LEle14
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle14 = value;
		}
	}

	internal virtual Label Label43
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label43;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label43 = value;
		}
	}

	internal virtual Label LEle13
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle13 = value;
		}
	}

	internal virtual Label LE11
	{
		[DebuggerNonUserCode]
		get
		{
			return _LE11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LE11 = value;
		}
	}

	internal virtual Label Label42
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label42 = value;
		}
	}

	internal virtual TextBox TBEdad
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEdad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEdad = value;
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

	internal virtual Label LEle11
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle11 = value;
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
			if (_TBCedula != null)
			{
				_TBCedula.KeyPress -= TBCedula_KeyPress;
			}
			_TBCedula = value;
			if (_TBCedula != null)
			{
				_TBCedula.KeyPress += TBCedula_KeyPress;
			}
		}
	}

	internal virtual Label LEle12
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEle12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEle12 = value;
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

	internal virtual TextBox TBEle11
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle11 = value;
		}
	}

	internal virtual ComboBox CBSexo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSexo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSexo = value;
		}
	}

	internal virtual TextBox TBEle12
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEle12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEle12 = value;
		}
	}

	internal virtual Button BEdad
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEdad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEdad != null)
			{
				_BEdad.Click -= BEdad_Click;
			}
			_BEdad = value;
			if (_BEdad != null)
			{
				_BEdad.Click += BEdad_Click;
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

	internal virtual MaskedTextBox TBFNac
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFNac;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFNac = value;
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

	internal virtual TextBox TBGE
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBGE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBGE = value;
		}
	}

	internal virtual TextBox TBNcorrel
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNcorrel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNcorrel = value;
		}
	}

	internal virtual TextBox TBProc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBProc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBProc = value;
		}
	}

	internal virtual TextBox TBRed
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBRed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBRed = value;
		}
	}

	internal virtual TextBox TBCuenta
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCuenta;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCuenta = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_ActualizarPaciente()
	{
		Load += ActualizarPacientes_Load;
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
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBGE = new System.Windows.Forms.TextBox();
		this.TBFNac = new System.Windows.Forms.MaskedTextBox();
		this.LE15 = new System.Windows.Forms.Label();
		this.LE14 = new System.Windows.Forms.Label();
		this._TBNombre = new System.Windows.Forms.TextBox();
		this._TBNombre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBNombre_KeyPress);
		this.LE13 = new System.Windows.Forms.Label();
		this.TBEle15 = new System.Windows.Forms.TextBox();
		this.Label45 = new System.Windows.Forms.Label();
		this.TBEle14 = new System.Windows.Forms.TextBox();
		this.Label44 = new System.Windows.Forms.Label();
		this.TBEle13 = new System.Windows.Forms.TextBox();
		this.LEle15 = new System.Windows.Forms.Label();
		this.LE12 = new System.Windows.Forms.Label();
		this.LEle14 = new System.Windows.Forms.Label();
		this.Label43 = new System.Windows.Forms.Label();
		this.LEle13 = new System.Windows.Forms.Label();
		this.LE11 = new System.Windows.Forms.Label();
		this.Label42 = new System.Windows.Forms.Label();
		this.TBEdad = new System.Windows.Forms.TextBox();
		this.TBId = new System.Windows.Forms.TextBox();
		this.LEle11 = new System.Windows.Forms.Label();
		this._TBCedula = new System.Windows.Forms.TextBox();
		this._TBCedula.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBCedula_KeyPress);
		this.LEle12 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.TBEle11 = new System.Windows.Forms.TextBox();
		this.CBSexo = new System.Windows.Forms.ComboBox();
		this.TBEle12 = new System.Windows.Forms.TextBox();
		this._BEdad = new System.Windows.Forms.Button();
		this._BEdad.Click += new System.EventHandler(this.BEdad_Click);
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this.TBOk = new System.Windows.Forms.TextBox();
		this.TBNcorrel = new System.Windows.Forms.TextBox();
		this.TBProc = new System.Windows.Forms.TextBox();
		this.TBRed = new System.Windows.Forms.TextBox();
		this.TBCuenta = new System.Windows.Forms.TextBox();
		this.GroupBox2.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox2.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox2.Controls.Add(this.Label5);
		this.GroupBox2.Controls.Add(this.TBGE);
		this.GroupBox2.Controls.Add(this.TBFNac);
		this.GroupBox2.Controls.Add(this.LE15);
		this.GroupBox2.Controls.Add(this.LE14);
		this.GroupBox2.Controls.Add(this._TBNombre);
		this.GroupBox2.Controls.Add(this.LE13);
		this.GroupBox2.Controls.Add(this.TBEle15);
		this.GroupBox2.Controls.Add(this.Label45);
		this.GroupBox2.Controls.Add(this.TBEle14);
		this.GroupBox2.Controls.Add(this.Label44);
		this.GroupBox2.Controls.Add(this.TBEle13);
		this.GroupBox2.Controls.Add(this.LEle15);
		this.GroupBox2.Controls.Add(this.LE12);
		this.GroupBox2.Controls.Add(this.LEle14);
		this.GroupBox2.Controls.Add(this.Label43);
		this.GroupBox2.Controls.Add(this.LEle13);
		this.GroupBox2.Controls.Add(this.LE11);
		this.GroupBox2.Controls.Add(this.Label42);
		this.GroupBox2.Controls.Add(this.TBEdad);
		this.GroupBox2.Controls.Add(this.TBId);
		this.GroupBox2.Controls.Add(this.LEle11);
		this.GroupBox2.Controls.Add(this._TBCedula);
		this.GroupBox2.Controls.Add(this.LEle12);
		this.GroupBox2.Controls.Add(this.Label1);
		this.GroupBox2.Controls.Add(this.TBEle11);
		this.GroupBox2.Controls.Add(this.CBSexo);
		this.GroupBox2.Controls.Add(this.TBEle12);
		this.GroupBox2.Controls.Add(this._BEdad);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		System.Drawing.Point location = new System.Drawing.Point(23, 18);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		System.Drawing.Size size = new System.Drawing.Size(407, 311);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 122;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Paciente";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label = this.Label5;
		location = new System.Drawing.Point(64, 152);
		label.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label2 = this.Label5;
		size = new System.Drawing.Size(57, 13);
		label2.Size = size;
		this.Label5.TabIndex = 228;
		this.Label5.Text = "G. Etario";
		this.TBGE.BackColor = System.Drawing.SystemColors.Control;
		this.TBGE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBGE.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBGE = this.TBGE;
		location = new System.Drawing.Point(134, 147);
		tBGE.Location = location;
		this.TBGE.MaxLength = 50;
		this.TBGE.Name = "TBGE";
		this.TBGE.ReadOnly = true;
		System.Windows.Forms.TextBox tBGE2 = this.TBGE;
		size = new System.Drawing.Size(121, 23);
		tBGE2.Size = size;
		this.TBGE.TabIndex = 227;
		this.TBFNac.BackColor = System.Drawing.SystemColors.Control;
		this.TBFNac.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBFNac.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.MaskedTextBox tBFNac = this.TBFNac;
		location = new System.Drawing.Point(134, 95);
		tBFNac.Location = location;
		this.TBFNac.Mask = "00,00,0000";
		this.TBFNac.Name = "TBFNac";
		this.TBFNac.PromptChar = ' ';
		System.Windows.Forms.MaskedTextBox tBFNac2 = this.TBFNac;
		size = new System.Drawing.Size(90, 23);
		tBFNac2.Size = size;
		this.TBFNac.TabIndex = 214;
		this.LE15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE = this.LE15;
		location = new System.Drawing.Point(103, 274);
		lE.Location = location;
		this.LE15.Name = "LE15";
		System.Windows.Forms.Label lE2 = this.LE15;
		size = new System.Drawing.Size(32, 23);
		lE2.Size = size;
		this.LE15.TabIndex = 162;
		this.LE15.Text = "E15";
		this.LE15.Visible = false;
		this.LE14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE3 = this.LE14;
		location = new System.Drawing.Point(103, 249);
		lE3.Location = location;
		this.LE14.Name = "LE14";
		System.Windows.Forms.Label lE4 = this.LE14;
		size = new System.Drawing.Size(32, 23);
		lE4.Size = size;
		this.LE14.TabIndex = 161;
		this.LE14.Text = "E14";
		this.LE14.Visible = false;
		this._TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this._TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this._TBNombre;
		location = new System.Drawing.Point(134, 44);
		tBNombre.Location = location;
		this._TBNombre.MaxLength = 50;
		this._TBNombre.Name = "TBNombre";
		System.Windows.Forms.TextBox tBNombre2 = this._TBNombre;
		size = new System.Drawing.Size(260, 23);
		tBNombre2.Size = size;
		this._TBNombre.TabIndex = 82;
		this.LE13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE5 = this.LE13;
		location = new System.Drawing.Point(103, 224);
		lE5.Location = location;
		this.LE13.Name = "LE13";
		System.Windows.Forms.Label lE6 = this.LE13;
		size = new System.Drawing.Size(32, 23);
		lE6.Size = size;
		this.LE13.TabIndex = 160;
		this.LE13.Text = "E13";
		this.LE13.Visible = false;
		this.TBEle15.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle15.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle = this.TBEle15;
		location = new System.Drawing.Point(135, 274);
		tBEle.Location = location;
		this.TBEle15.MaxLength = 50;
		this.TBEle15.Name = "TBEle15";
		System.Windows.Forms.TextBox tBEle2 = this.TBEle15;
		size = new System.Drawing.Size(204, 23);
		tBEle2.Size = size;
		this.TBEle15.TabIndex = 98;
		this.Label45.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label45;
		location = new System.Drawing.Point(67, 49);
		label3.Location = location;
		this.Label45.Name = "Label45";
		System.Windows.Forms.Label label4 = this.Label45;
		size = new System.Drawing.Size(52, 13);
		label4.Size = size;
		this.Label45.TabIndex = 81;
		this.Label45.Text = "Nombre";
		this.TBEle14.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle14.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle3 = this.TBEle14;
		location = new System.Drawing.Point(135, 249);
		tBEle3.Location = location;
		this.TBEle14.MaxLength = 50;
		this.TBEle14.Name = "TBEle14";
		System.Windows.Forms.TextBox tBEle4 = this.TBEle14;
		size = new System.Drawing.Size(204, 23);
		tBEle4.Size = size;
		this.TBEle14.TabIndex = 97;
		this.Label44.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label44;
		location = new System.Drawing.Point(84, 74);
		label5.Location = location;
		this.Label44.Name = "Label44";
		System.Windows.Forms.Label label6 = this.Label44;
		size = new System.Drawing.Size(36, 13);
		label6.Size = size;
		this.Label44.TabIndex = 83;
		this.Label44.Text = "Sexo";
		this.TBEle13.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle13.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle5 = this.TBEle13;
		location = new System.Drawing.Point(135, 224);
		tBEle5.Location = location;
		this.TBEle13.MaxLength = 50;
		this.TBEle13.Name = "TBEle13";
		System.Windows.Forms.TextBox tBEle6 = this.TBEle13;
		size = new System.Drawing.Size(204, 23);
		tBEle6.Size = size;
		this.TBEle13.TabIndex = 96;
		this.LEle15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle = this.LEle15;
		location = new System.Drawing.Point(17, 274);
		lEle.Location = location;
		this.LEle15.Name = "LEle15";
		System.Windows.Forms.Label lEle2 = this.LEle15;
		size = new System.Drawing.Size(118, 23);
		lEle2.Size = size;
		this.LEle15.TabIndex = 93;
		this.LEle15.Text = "Elemento15";
		this.LE12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE7 = this.LE12;
		location = new System.Drawing.Point(103, 199);
		lE7.Location = location;
		this.LE12.Name = "LE12";
		System.Windows.Forms.Label lE8 = this.LE12;
		size = new System.Drawing.Size(32, 23);
		lE8.Size = size;
		this.LE12.TabIndex = 159;
		this.LE12.Text = "E12";
		this.LE12.Visible = false;
		this.LEle14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle3 = this.LEle14;
		location = new System.Drawing.Point(17, 249);
		lEle3.Location = location;
		this.LEle14.Name = "LEle14";
		System.Windows.Forms.Label lEle4 = this.LEle14;
		size = new System.Drawing.Size(118, 23);
		lEle4.Size = size;
		this.LEle14.TabIndex = 92;
		this.LEle14.Text = "Elemento14";
		this.Label43.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label43;
		location = new System.Drawing.Point(14, 101);
		label7.Location = location;
		this.Label43.Name = "Label43";
		System.Windows.Forms.Label label8 = this.Label43;
		size = new System.Drawing.Size(107, 13);
		label8.Size = size;
		this.Label43.TabIndex = 84;
		this.Label43.Text = "Fecha Nacimiento";
		this.LEle13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle5 = this.LEle13;
		location = new System.Drawing.Point(17, 224);
		lEle5.Location = location;
		this.LEle13.Name = "LEle13";
		System.Windows.Forms.Label lEle6 = this.LEle13;
		size = new System.Drawing.Size(118, 23);
		lEle6.Size = size;
		this.LEle13.TabIndex = 91;
		this.LEle13.Text = "Elemento13";
		this.LE11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lE9 = this.LE11;
		location = new System.Drawing.Point(103, 174);
		lE9.Location = location;
		this.LE11.Name = "LE11";
		System.Windows.Forms.Label lE10 = this.LE11;
		size = new System.Drawing.Size(32, 23);
		lE10.Size = size;
		this.LE11.TabIndex = 158;
		this.LE11.Text = "E11";
		this.LE11.Visible = false;
		this.Label42.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label42;
		location = new System.Drawing.Point(86, 126);
		label9.Location = location;
		this.Label42.Name = "Label42";
		System.Windows.Forms.Label label10 = this.Label42;
		size = new System.Drawing.Size(35, 13);
		label10.Size = size;
		this.Label42.TabIndex = 87;
		this.Label42.Text = "Edad";
		this.TBEdad.BackColor = System.Drawing.SystemColors.Control;
		this.TBEdad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEdad.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEdad = this.TBEdad;
		location = new System.Drawing.Point(134, 121);
		tBEdad.Location = location;
		this.TBEdad.MaxLength = 50;
		this.TBEdad.Name = "TBEdad";
		System.Windows.Forms.TextBox tBEdad2 = this.TBEdad;
		size = new System.Drawing.Size(144, 23);
		tBEdad2.Size = size;
		this.TBEdad.TabIndex = 88;
		this.TBId.BackColor = System.Drawing.SystemColors.Control;
		this.TBId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBId.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBId = this.TBId;
		location = new System.Drawing.Point(318, 18);
		tBId.Location = location;
		this.TBId.MaxLength = 50;
		this.TBId.Name = "TBId";
		this.TBId.ReadOnly = true;
		System.Windows.Forms.TextBox tBId2 = this.TBId;
		size = new System.Drawing.Size(76, 23);
		tBId2.Size = size;
		this.TBId.TabIndex = 156;
		this.TBId.Visible = false;
		this.LEle11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle7 = this.LEle11;
		location = new System.Drawing.Point(17, 174);
		lEle7.Location = location;
		this.LEle11.Name = "LEle11";
		System.Windows.Forms.Label lEle8 = this.LEle11;
		size = new System.Drawing.Size(118, 23);
		lEle8.Size = size;
		this.LEle11.TabIndex = 89;
		this.LEle11.Text = "Elemento11";
		this._TBCedula.BackColor = System.Drawing.SystemColors.Control;
		this._TBCedula.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBCedula.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCedula = this._TBCedula;
		location = new System.Drawing.Point(134, 18);
		tBCedula.Location = location;
		this._TBCedula.MaxLength = 50;
		this._TBCedula.Name = "TBCedula";
		System.Windows.Forms.TextBox tBCedula2 = this._TBCedula;
		size = new System.Drawing.Size(121, 23);
		tBCedula2.Size = size;
		this._TBCedula.TabIndex = 155;
		this.LEle12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lEle9 = this.LEle12;
		location = new System.Drawing.Point(17, 199);
		lEle9.Location = location;
		this.LEle12.Name = "LEle12";
		System.Windows.Forms.Label lEle10 = this.LEle12;
		size = new System.Drawing.Size(118, 23);
		lEle10.Size = size;
		this.LEle12.TabIndex = 90;
		this.LEle12.Text = "Elemento12";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label1;
		location = new System.Drawing.Point(72, 22);
		label11.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label12 = this.Label1;
		size = new System.Drawing.Size(47, 13);
		label12.Size = size;
		this.Label1.TabIndex = 154;
		this.Label1.Text = "Cédula";
		this.TBEle11.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle11.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle7 = this.TBEle11;
		location = new System.Drawing.Point(135, 174);
		tBEle7.Location = location;
		this.TBEle11.MaxLength = 50;
		this.TBEle11.Name = "TBEle11";
		System.Windows.Forms.TextBox tBEle8 = this.TBEle11;
		size = new System.Drawing.Size(204, 23);
		tBEle8.Size = size;
		this.TBEle11.TabIndex = 94;
		this.CBSexo.BackColor = System.Drawing.SystemColors.Window;
		this.CBSexo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSexo.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.CBSexo.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBSexo.FormattingEnabled = true;
		this.CBSexo.Items.AddRange(new object[3] { "", "Masculino", "Femenino" });
		System.Windows.Forms.ComboBox cBSexo = this.CBSexo;
		location = new System.Drawing.Point(134, 70);
		cBSexo.Location = location;
		this.CBSexo.Name = "CBSexo";
		System.Windows.Forms.ComboBox cBSexo2 = this.CBSexo;
		size = new System.Drawing.Size(121, 22);
		cBSexo2.Size = size;
		this.CBSexo.TabIndex = 142;
		this.TBEle12.BackColor = System.Drawing.SystemColors.Control;
		this.TBEle12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEle12.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEle9 = this.TBEle12;
		location = new System.Drawing.Point(135, 199);
		tBEle9.Location = location;
		this.TBEle12.MaxLength = 50;
		this.TBEle12.Name = "TBEle12";
		System.Windows.Forms.TextBox tBEle10 = this.TBEle12;
		size = new System.Drawing.Size(204, 23);
		tBEle10.Size = size;
		this.TBEle12.TabIndex = 95;
		this._BEdad.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bEdad = this._BEdad;
		location = new System.Drawing.Point(282, 120);
		bEdad.Location = location;
		this._BEdad.Name = "BEdad";
		System.Windows.Forms.Button bEdad2 = this._BEdad;
		size = new System.Drawing.Size(17, 25);
		bEdad2.Size = size;
		this._BEdad.TabIndex = 134;
		this._BEdad.Text = "!";
		this._BEdad.UseVisualStyleBackColor = true;
		this._BCancelar.BackColor = System.Drawing.Color.Lavender;
		this._BCancelar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(341, 341);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(76, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 224;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = false;
		this._BAceptar.BackColor = System.Drawing.Color.LightGoldenrodYellow;
		this._BAceptar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(261, 341);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(76, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 223;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = false;
		System.Windows.Forms.TextBox tBOk = this.TBOk;
		location = new System.Drawing.Point(23, 341);
		tBOk.Location = location;
		this.TBOk.Name = "TBOk";
		System.Windows.Forms.TextBox tBOk2 = this.TBOk;
		size = new System.Drawing.Size(49, 21);
		tBOk2.Size = size;
		this.TBOk.TabIndex = 225;
		this.TBOk.Visible = false;
		System.Windows.Forms.TextBox tBNcorrel = this.TBNcorrel;
		location = new System.Drawing.Point(93, 332);
		tBNcorrel.Location = location;
		this.TBNcorrel.Name = "TBNcorrel";
		System.Windows.Forms.TextBox tBNcorrel2 = this.TBNcorrel;
		size = new System.Drawing.Size(49, 21);
		tBNcorrel2.Size = size;
		this.TBNcorrel.TabIndex = 226;
		this.TBNcorrel.Visible = false;
		System.Windows.Forms.TextBox tBProc = this.TBProc;
		location = new System.Drawing.Point(93, 354);
		tBProc.Location = location;
		this.TBProc.Name = "TBProc";
		System.Windows.Forms.TextBox tBProc2 = this.TBProc;
		size = new System.Drawing.Size(49, 21);
		tBProc2.Size = size;
		this.TBProc.TabIndex = 227;
		this.TBProc.Visible = false;
		System.Windows.Forms.TextBox tBRed = this.TBRed;
		location = new System.Drawing.Point(158, 332);
		tBRed.Location = location;
		this.TBRed.Name = "TBRed";
		System.Windows.Forms.TextBox tBRed2 = this.TBRed;
		size = new System.Drawing.Size(49, 21);
		tBRed2.Size = size;
		this.TBRed.TabIndex = 228;
		this.TBRed.Visible = false;
		System.Windows.Forms.TextBox tBCuenta = this.TBCuenta;
		location = new System.Drawing.Point(158, 354);
		tBCuenta.Location = location;
		this.TBCuenta.Name = "TBCuenta";
		System.Windows.Forms.TextBox tBCuenta2 = this.TBCuenta;
		size = new System.Drawing.Size(49, 21);
		tBCuenta2.Size = size;
		this.TBCuenta.TabIndex = 229;
		this.TBCuenta.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(455, 379);
		this.ClientSize = size;
		this.Controls.Add(this.TBCuenta);
		this.Controls.Add(this.TBRed);
		this.Controls.Add(this.TBProc);
		this.Controls.Add(this.TBNcorrel);
		this.Controls.Add(this.TBOk);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this.GroupBox2);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_ActualizarPaciente";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Actualización de Paciente";
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ActualizarPacientes_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		ncorrel = TBNcorrel.Text;
		proc = TBProc.Text;
		red = Conversions.ToInteger(TBRed.Text);
		if (Operators.CompareString(TBCuenta.Text, "1", TextCompare: false) == 0)
		{
			cuenta = true;
		}
		else
		{
			cuenta = false;
		}
		digitover = true;
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(TBNombre.Text, "", TextCompare: false) == 0)
			{
				MessageBox.Show("Falta designación de Nombre", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBNombre.Focus();
				return;
			}
			if (Operators.CompareString(TBCedula.Text, "", TextCompare: false) != 0 && digitover)
			{
				if (Operators.CompareString(Strings.Right(TBCedula.Text, 1), "P", TextCompare: false) != 0)
				{
					TBCedula.Text = Class4.RutconFormato(TBCedula.Text);
					if (Operators.CompareString(Class4.DigitoVerificador(TBCedula.Text), Strings.Right(TBCedula.Text, 1), TextCompare: false) != 0)
					{
						MessageBox.Show("Rut no válido!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						return;
					}
				}
				else if (Operators.CompareString(Strings.Right(TBCedula.Text, 2), "-P", TextCompare: false) != 0)
				{
					TBCedula.Text = Strings.Left(TBCedula.Text, checked(TBCedula.Text.Length - 1)) + "-P";
				}
			}
			if (Operators.CompareString(TBFNac.Text, "", TextCompare: false) != 0)
			{
				if (!Information.IsDate(TBFNac.Text) & (Operators.CompareString(TBFNac.Text, "  .  .", TextCompare: false) != 0))
				{
					MessageBox.Show("Fecha de Nacimiento no válida", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					TBFNac.Focus();
					return;
				}
				if (Information.IsDate(TBFNac.Text))
				{
					DateTime dateTime = Conversions.ToDate(TBFNac.Text);
					if ((dateTime.Year > DateAndTime.Now.Year) | ((dateTime.Year == DateAndTime.Now.Year) & (dateTime.Month > DateAndTime.Now.Month)) | ((dateTime.Year == DateAndTime.Now.Year) & (dateTime.Month == DateAndTime.Now.Month) & (dateTime.Day > DateAndTime.Now.Day)))
					{
						MessageBox.Show("la fecha de nacimiento no puede ser posterior a la fecha actual!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						TBFNac.Focus();
						return;
					}
				}
			}
			if ((Operators.CompareString(TBCedula.Text, "", TextCompare: false) == 0) & cuenta)
			{
				int num = SiguienteCorrelativo("ficticio", 0, 0, 0, proc);
				string txt = ((Operators.CompareString(proc, "", TextCompare: false) != 0) ? ("99" + proc + num.ToString("0000") + "0") : ("9900" + num.ToString("0000") + "0"));
				txt = Class4.RutconFormato(txt);
				string text = Class4.DigitoVerificador(txt);
				txt = Strings.Left(txt, 11) + text;
				TBCedula.Text = txt;
			}
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			if (Operators.CompareString(LE11.Text, "11", TextCompare: false) == 0)
			{
				text2 = TBEle11.Text;
			}
			if (Operators.CompareString(LE12.Text, "11", TextCompare: false) == 0)
			{
				text2 = TBEle12.Text;
			}
			if (Operators.CompareString(LE13.Text, "11", TextCompare: false) == 0)
			{
				text2 = TBEle13.Text;
			}
			if (Operators.CompareString(LE14.Text, "11", TextCompare: false) == 0)
			{
				text2 = TBEle14.Text;
			}
			if (Operators.CompareString(LE15.Text, "11", TextCompare: false) == 0)
			{
				text2 = TBEle15.Text;
			}
			if (Operators.CompareString(LE11.Text, "12", TextCompare: false) == 0)
			{
				text3 = TBEle11.Text;
			}
			if (Operators.CompareString(LE12.Text, "12", TextCompare: false) == 0)
			{
				text3 = TBEle12.Text;
			}
			if (Operators.CompareString(LE13.Text, "12", TextCompare: false) == 0)
			{
				text3 = TBEle13.Text;
			}
			if (Operators.CompareString(LE14.Text, "12", TextCompare: false) == 0)
			{
				text3 = TBEle14.Text;
			}
			if (Operators.CompareString(LE15.Text, "12", TextCompare: false) == 0)
			{
				text3 = TBEle15.Text;
			}
			if (Operators.CompareString(LE11.Text, "13", TextCompare: false) == 0)
			{
				text4 = TBEle11.Text;
			}
			if (Operators.CompareString(LE12.Text, "13", TextCompare: false) == 0)
			{
				text4 = TBEle12.Text;
			}
			if (Operators.CompareString(LE13.Text, "13", TextCompare: false) == 0)
			{
				text4 = TBEle13.Text;
			}
			if (Operators.CompareString(LE14.Text, "13", TextCompare: false) == 0)
			{
				text4 = TBEle14.Text;
			}
			if (Operators.CompareString(LE15.Text, "13", TextCompare: false) == 0)
			{
				text4 = TBEle15.Text;
			}
			if (Operators.CompareString(LE11.Text, "14", TextCompare: false) == 0)
			{
				text5 = TBEle11.Text;
			}
			if (Operators.CompareString(LE12.Text, "14", TextCompare: false) == 0)
			{
				text5 = TBEle12.Text;
			}
			if (Operators.CompareString(LE13.Text, "14", TextCompare: false) == 0)
			{
				text5 = TBEle13.Text;
			}
			if (Operators.CompareString(LE14.Text, "14", TextCompare: false) == 0)
			{
				text5 = TBEle14.Text;
			}
			if (Operators.CompareString(LE15.Text, "14", TextCompare: false) == 0)
			{
				text5 = TBEle15.Text;
			}
			if (Operators.CompareString(LE11.Text, "15", TextCompare: false) == 0)
			{
				text6 = TBEle11.Text;
			}
			if (Operators.CompareString(LE12.Text, "15", TextCompare: false) == 0)
			{
				text6 = TBEle12.Text;
			}
			if (Operators.CompareString(LE13.Text, "15", TextCompare: false) == 0)
			{
				text6 = TBEle13.Text;
			}
			if (Operators.CompareString(LE14.Text, "15", TextCompare: false) == 0)
			{
				text6 = TBEle14.Text;
			}
			if (Operators.CompareString(LE15.Text, "15", TextCompare: false) == 0)
			{
				text6 = TBEle15.Text;
			}
			string text9;
			if (Operators.CompareString(TBId.Text, "", TextCompare: false) == 0)
			{
				TBId.Text = Conversions.ToString(SiguienteCorrelativo("paciente", 0, 0, 0, proc));
				string text7 = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year, "0000");
				string text8 = "";
				text9 = "INSERT INTO pacientesL (id, cedula, nombre, sexo, fnacimiento, edad, getario, alternativo, elemento11, elemento12, elemento13, elemento14, elemento15, fingreso) ";
				text9 = text9 + "VALUES (" + TBId.Text + ", '" + TBCedula.Text + "', '" + TBNombre.Text + "', '" + CBSexo.Text + "', '" + TBFNac.Text + "', '" + TBEdad.Text + "', '" + TBGE.Text + "', '" + text8 + "', ";
				text9 = text9 + "'" + text2 + "', '" + text3 + "', '" + text4 + "', '" + text5 + "', '" + text6 + "', '" + text7 + "')";
			}
			else
			{
				text9 = "UPDATE pacientesL SET nombre= '" + TBNombre.Text + "', cedula= '" + TBCedula.Text + "', sexo= '" + CBSexo.Text + "', edad= '" + TBEdad.Text + "', fnacimiento= '" + TBFNac.Text + "', getario= '" + TBGE.Text + "', ";
				text9 = text9 + "elemento11= '" + text2 + "', elemento12= '" + text3 + "', elemento13= '" + text4 + "', elemento14= '" + text5 + "', elemento15= '" + text6 + "' WHERE id= " + Conversions.ToString(Conversions.ToInteger(TBId.Text));
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(text9, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			TBOk.Text = "ok";
			Hide();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Grabar Paciente", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		Hide();
	}

	private void BEdad_Click(object sender, EventArgs e)
	{
		if (Information.IsDate(TBFNac.Text) & (TBFNac.Text.Length < 10))
		{
			MessageBox.Show("la fecha de nacimiento debe ser ingresada con año completo!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBFNac.Focus();
		}
		else
		{
			TBEdad.Text = Class4.EdadActual(TBFNac.Text);
		}
	}

	private void TBCedula_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) != 0)
		{
			return;
		}
		TBCedula.Text = TBCedula.Text.ToUpper();
		if (digitover)
		{
			if (Operators.CompareString(Strings.Right(TBCedula.Text, 1), "P", TextCompare: false) != 0)
			{
				TBCedula.Text = Class4.RutconFormato(TBCedula.Text);
				if (Operators.CompareString(Class4.DigitoVerificador(TBCedula.Text), Strings.Right(TBCedula.Text, 1), TextCompare: false) != 0)
				{
					MessageBox.Show("Rut no válido!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return;
				}
			}
			else if (Operators.CompareString(Strings.Right(TBCedula.Text, 2), "-P", TextCompare: false) != 0)
			{
				TBCedula.Text = Strings.Left(TBCedula.Text, checked(TBCedula.Text.Length - 1)) + "-P";
			}
		}
		if (Operators.CompareString(TBId.Text, "", TextCompare: false) == 0)
		{
			if (ExisteCedula(TBCedula.Text))
			{
				MessageBox.Show("este rut ya está registrado como paciente!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBCedula.Text = "";
			}
		}
		else
		{
			TBNombre.Focus();
		}
	}

	private void TBNombre_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) != 0)
		{
			return;
		}
		if ((Operators.CompareString(TBCedula.Text, "", TextCompare: false) == 0) & (Operators.CompareString(TBId.Text, "", TextCompare: false) == 0))
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM pacientesL WHERE nombre= '" + TBNombre.Text + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					string text = "este Nombre está ingresado con:\r";
					text = text + "cédula: " + oleDbDataReader["cedula"].ToString() + "\r";
					text = text + "sexo: " + oleDbDataReader["sexo"].ToString() + "\r";
					text = text + "fecha de nacimiento: " + oleDbDataReader["fnacimiento"].ToString() + "\r";
					text = text + "edad: " + oleDbDataReader["edad"].ToString() + "\r";
					if (Operators.CompareString(oleDbDataReader["elemento11"].ToString(), "", TextCompare: false) != 0)
					{
						text = text + oleDbDataReader["elemento11"].ToString() + "; ";
					}
					if (Operators.CompareString(oleDbDataReader["elemento12"].ToString(), "", TextCompare: false) != 0)
					{
						text = text + oleDbDataReader["elemento12"].ToString() + "; ";
					}
					if (Operators.CompareString(oleDbDataReader["elemento13"].ToString(), "", TextCompare: false) != 0)
					{
						text = text + oleDbDataReader["elemento13"].ToString() + "; ";
					}
					if (Operators.CompareString(oleDbDataReader["elemento14"].ToString(), "", TextCompare: false) != 0)
					{
						text = text + oleDbDataReader["elemento14"].ToString() + "; ";
					}
					if (Operators.CompareString(oleDbDataReader["elemento15"].ToString(), "", TextCompare: false) != 0)
					{
						text += oleDbDataReader["elemento15"].ToString();
					}
					text += "\rutilizar estos datos?";
					if (MessageBox.Show(text, "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
					{
						TBId.Text = oleDbDataReader["id"].ToString();
						TBCedula.Text = oleDbDataReader["cedula"].ToString();
						CBSexo.Text = oleDbDataReader["sexo"].ToString();
						TBFNac.Text = oleDbDataReader["fnacimiento"].ToString();
						TBEdad.Text = Class4.EdadActual(TBFNac.Text);
						TBEle11.Text = oleDbDataReader["elemento11"].ToString();
						TBEle12.Text = oleDbDataReader["elemento12"].ToString();
						TBEle13.Text = oleDbDataReader["elemento13"].ToString();
						TBEle14.Text = oleDbDataReader["elemento14"].ToString();
						TBEle15.Text = oleDbDataReader["elemento15"].ToString();
					}
				}
			}
		}
		CBSexo.Focus();
	}

	private bool ExisteCedula(string cedula)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM pacientesL WHERE cedula= '" + cedula + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public int SiguienteCorrelativo(string tipo, int dd = 0, int mm = 0, int aa = 0, string codigo = "")
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "";
		if (Operators.CompareString(tipo, "paciente", TextCompare: false) == 0)
		{
			cmdText = ((Operators.CompareString(ncorrel, "gunico", TextCompare: false) != 0) ? "SELECT correlativo FROM correlativosL WHERE tipo= 'P'" : ("SELECT correlativo FROM correlativosL WHERE tipo= 'P' AND elemento= '" + codigo + "'"));
		}
		else if (Operators.CompareString(tipo, "ficticio", TextCompare: false) == 0)
		{
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'F' AND elemento= '" + codigo + "'";
		}
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					num = Conversions.ToInteger(oleDbDataReader["correlativo"]) + 1;
				}
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			string cmdText2 = "";
			if (num == 0)
			{
				if (Operators.CompareString(tipo, "paciente", TextCompare: false) == 0)
				{
					num = ((Operators.CompareString(ncorrel, "gunico", TextCompare: false) != 0) ? 1 : (Conversions.ToInteger(codigo) * 1000000 + 1));
				}
				if (Operators.CompareString(tipo, "ficticio", TextCompare: false) == 0)
				{
					num = 1;
				}
				if (Operators.CompareString(tipo, "paciente", TextCompare: false) == 0)
				{
					cmdText2 = ((Operators.CompareString(ncorrel, "gunico", TextCompare: false) != 0) ? ("INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('P', " + Conversions.ToString(num) + ", 0, 0, 0, '')") : ("INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('P', " + Conversions.ToString(num) + ", 0, 0, 0, '" + codigo + "')"));
				}
				else if (Operators.CompareString(tipo, "ficticio", TextCompare: false) == 0)
				{
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('F', " + Conversions.ToString(num) + ", 0, 0, 0, '" + codigo + "')";
				}
			}
			else if (Operators.CompareString(tipo, "paciente", TextCompare: false) == 0)
			{
				cmdText2 = ((Operators.CompareString(ncorrel, "gunico", TextCompare: false) != 0) ? ("UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'P'") : ("UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'P' AND elemento= '" + codigo + "'"));
			}
			else if (Operators.CompareString(tipo, "ficticio", TextCompare: false) == 0)
			{
				cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'F' AND elemento= '" + codigo + "'";
			}
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
			oleDbConnection2.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
			if ((Operators.CompareString(tipo, "paciente", TextCompare: false) == 0) & (red > 0))
			{
				return red * 1000000 + num;
			}
			return num;
		}
	}
}
