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
public class Ventana_Distribucion : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("TBMax")]
	private TextBox _TBMax;

	[AccessedThroughProperty("Label99")]
	private Label _Label99;

	[AccessedThroughProperty("TBSep")]
	private TextBox _TBSep;

	[AccessedThroughProperty("Label98")]
	private Label _Label98;

	[AccessedThroughProperty("TBPosPie")]
	private TextBox _TBPosPie;

	[AccessedThroughProperty("Label97")]
	private Label _Label97;

	[AccessedThroughProperty("TBPosCue")]
	private TextBox _TBPosCue;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TBPosEnc")]
	private TextBox _TBPosEnc;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("CHSepME")]
	private CheckBox _CHSepME;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBAnchoF")]
	private TextBox _TBAnchoF;

	[AccessedThroughProperty("TBLinPie")]
	private TextBox _TBLinPie;

	[AccessedThroughProperty("TBLinEC")]
	private TextBox _TBLinEC;

	[AccessedThroughProperty("TBLinME")]
	private TextBox _TBLinME;

	[AccessedThroughProperty("CHFir1")]
	private CheckBox _CHFir1;

	[AccessedThroughProperty("CHPie")]
	private CheckBox _CHPie;

	[AccessedThroughProperty("CHSepEC")]
	private CheckBox _CHSepEC;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("TBLinFir")]
	private TextBox _TBLinFir;

	[AccessedThroughProperty("CHFir2")]
	private CheckBox _CHFir2;

	[AccessedThroughProperty("TBGap")]
	private TextBox _TBGap;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("TBFormato")]
	private TextBox _TBFormato;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("CHUnico")]
	private CheckBox _CHUnico;

	private string servidorlab;

	private string perfil;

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

	internal virtual TextBox TBMax
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBMax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBMax = value;
		}
	}

	internal virtual Label Label99
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label99;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label99 = value;
		}
	}

	internal virtual TextBox TBSep
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSep;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSep = value;
		}
	}

	internal virtual Label Label98
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label98;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label98 = value;
		}
	}

	internal virtual TextBox TBPosPie
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPosPie;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPosPie = value;
		}
	}

	internal virtual Label Label97
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label97;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label97 = value;
		}
	}

	internal virtual TextBox TBPosCue
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPosCue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPosCue = value;
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual TextBox TBPosEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPosEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPosEnc = value;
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

	internal virtual CheckBox CHSepME
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSepME;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHSepME = value;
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

	internal virtual TextBox TBAnchoF
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAnchoF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAnchoF = value;
		}
	}

	internal virtual TextBox TBLinPie
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBLinPie;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBLinPie = value;
		}
	}

	internal virtual TextBox TBLinEC
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBLinEC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBLinEC = value;
		}
	}

	internal virtual TextBox TBLinME
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBLinME;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBLinME = value;
		}
	}

	internal virtual CheckBox CHFir1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHFir1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHFir1 = value;
		}
	}

	internal virtual CheckBox CHPie
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPie;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPie = value;
		}
	}

	internal virtual CheckBox CHSepEC
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSepEC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHSepEC = value;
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

	internal virtual TextBox TBLinFir
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBLinFir;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBLinFir = value;
		}
	}

	internal virtual CheckBox CHFir2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHFir2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHFir2 = value;
		}
	}

	internal virtual TextBox TBGap
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBGap;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBGap = value;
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

	internal virtual TextBox TBFormato
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFormato;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFormato = value;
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

	internal virtual CheckBox CHUnico
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHUnico;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHUnico != null)
			{
				_CHUnico.CheckedChanged -= CHUnico_CheckedChanged;
			}
			_CHUnico = value;
			if (_CHUnico != null)
			{
				_CHUnico.CheckedChanged += CHUnico_CheckedChanged;
			}
		}
	}

	[DebuggerNonUserCode]
	public Ventana_Distribucion()
	{
		Load += Configuracion_Load;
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
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.TBGap = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.TBMax = new System.Windows.Forms.TextBox();
		this.Label99 = new System.Windows.Forms.Label();
		this.TBSep = new System.Windows.Forms.TextBox();
		this.Label98 = new System.Windows.Forms.Label();
		this.TBPosPie = new System.Windows.Forms.TextBox();
		this.Label97 = new System.Windows.Forms.Label();
		this.TBPosCue = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.TBPosEnc = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.CHSepME = new System.Windows.Forms.CheckBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.CHFir2 = new System.Windows.Forms.CheckBox();
		this.TBLinFir = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.TBAnchoF = new System.Windows.Forms.TextBox();
		this.TBLinPie = new System.Windows.Forms.TextBox();
		this.TBLinEC = new System.Windows.Forms.TextBox();
		this.TBLinME = new System.Windows.Forms.TextBox();
		this.CHFir1 = new System.Windows.Forms.CheckBox();
		this.CHPie = new System.Windows.Forms.CheckBox();
		this.CHSepEC = new System.Windows.Forms.CheckBox();
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this.TBFormato = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this._CHUnico = new System.Windows.Forms.CheckBox();
		this._CHUnico.CheckedChanged += new System.EventHandler(this.CHUnico_CheckedChanged);
		this.GroupBox3.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox3.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox3.Controls.Add(this.TBGap);
		this.GroupBox3.Controls.Add(this.Label4);
		this.GroupBox3.Controls.Add(this.TBMax);
		this.GroupBox3.Controls.Add(this.Label99);
		this.GroupBox3.Controls.Add(this.TBSep);
		this.GroupBox3.Controls.Add(this.Label98);
		this.GroupBox3.Controls.Add(this.TBPosPie);
		this.GroupBox3.Controls.Add(this.Label97);
		this.GroupBox3.Controls.Add(this.TBPosCue);
		this.GroupBox3.Controls.Add(this.Label7);
		this.GroupBox3.Controls.Add(this.TBPosEnc);
		this.GroupBox3.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		System.Drawing.Point location = new System.Drawing.Point(15, 32);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		System.Drawing.Size size = new System.Drawing.Size(257, 175);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 55;
		this.GroupBox3.TabStop = false;
		this.TBGap.BackColor = System.Drawing.SystemColors.Control;
		this.TBGap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBGap.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBGap = this.TBGap;
		location = new System.Drawing.Point(192, 117);
		tBGap.Location = location;
		this.TBGap.MaxLength = 2;
		this.TBGap.Name = "TBGap";
		System.Windows.Forms.TextBox tBGap2 = this.TBGap;
		size = new System.Drawing.Size(47, 23);
		tBGap2.Size = size;
		this.TBGap.TabIndex = 56;
		this.TBGap.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(16, 120);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(168, 13);
		label2.Size = size;
		this.Label4.TabIndex = 55;
		this.Label4.Text = "Separación entre exámenes";
		this.TBMax.BackColor = System.Drawing.SystemColors.Control;
		this.TBMax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBMax.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBMax = this.TBMax;
		location = new System.Drawing.Point(192, 142);
		tBMax.Location = location;
		this.TBMax.MaxLength = 2;
		this.TBMax.Name = "TBMax";
		System.Windows.Forms.TextBox tBMax2 = this.TBMax;
		size = new System.Drawing.Size(47, 23);
		tBMax2.Size = size;
		this.TBMax.TabIndex = 54;
		this.TBMax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label99.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label99;
		location = new System.Drawing.Point(16, 145);
		label3.Location = location;
		this.Label99.Name = "Label99";
		System.Windows.Forms.Label label4 = this.Label99;
		size = new System.Drawing.Size(152, 13);
		label4.Size = size;
		this.Label99.TabIndex = 53;
		this.Label99.Text = "Máximo líneas de Cuerpo";
		this.TBSep.BackColor = System.Drawing.SystemColors.Control;
		this.TBSep.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSep.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSep = this.TBSep;
		location = new System.Drawing.Point(192, 92);
		tBSep.Location = location;
		this.TBSep.MaxLength = 1;
		this.TBSep.Name = "TBSep";
		System.Windows.Forms.TextBox tBSep2 = this.TBSep;
		size = new System.Drawing.Size(47, 23);
		tBSep2.Size = size;
		this.TBSep.TabIndex = 52;
		this.TBSep.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label98.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label98;
		location = new System.Drawing.Point(16, 95);
		label5.Location = location;
		this.Label98.Name = "Label98";
		System.Windows.Forms.Label label6 = this.Label98;
		size = new System.Drawing.Size(142, 13);
		label6.Size = size;
		this.Label98.TabIndex = 51;
		this.Label98.Text = "Separación entre líneas";
		this.TBPosPie.BackColor = System.Drawing.SystemColors.Control;
		this.TBPosPie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPosPie.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPosPie = this.TBPosPie;
		location = new System.Drawing.Point(192, 67);
		tBPosPie.Location = location;
		this.TBPosPie.MaxLength = 3;
		this.TBPosPie.Name = "TBPosPie";
		System.Windows.Forms.TextBox tBPosPie2 = this.TBPosPie;
		size = new System.Drawing.Size(47, 23);
		tBPosPie2.Size = size;
		this.TBPosPie.TabIndex = 50;
		this.TBPosPie.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label97.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label97;
		location = new System.Drawing.Point(16, 70);
		label7.Location = location;
		this.Label97.Name = "Label97";
		System.Windows.Forms.Label label8 = this.Label97;
		size = new System.Drawing.Size(134, 13);
		label8.Size = size;
		this.Label97.TabIndex = 49;
		this.Label97.Text = "Posición Pie de página";
		this.TBPosCue.BackColor = System.Drawing.SystemColors.Control;
		this.TBPosCue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPosCue.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPosCue = this.TBPosCue;
		location = new System.Drawing.Point(192, 42);
		tBPosCue.Location = location;
		this.TBPosCue.MaxLength = 3;
		this.TBPosCue.Name = "TBPosCue";
		System.Windows.Forms.TextBox tBPosCue2 = this.TBPosCue;
		size = new System.Drawing.Size(47, 23);
		tBPosCue2.Size = size;
		this.TBPosCue.TabIndex = 48;
		this.TBPosCue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label7;
		location = new System.Drawing.Point(16, 45);
		label9.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label10 = this.Label7;
		size = new System.Drawing.Size(99, 13);
		label10.Size = size;
		this.Label7.TabIndex = 47;
		this.Label7.Text = "Posición Cuerpo";
		this.TBPosEnc.BackColor = System.Drawing.SystemColors.Control;
		this.TBPosEnc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPosEnc.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPosEnc = this.TBPosEnc;
		location = new System.Drawing.Point(192, 17);
		tBPosEnc.Location = location;
		this.TBPosEnc.MaxLength = 3;
		this.TBPosEnc.Name = "TBPosEnc";
		System.Windows.Forms.TextBox tBPosEnc2 = this.TBPosEnc;
		size = new System.Drawing.Size(47, 23);
		tBPosEnc2.Size = size;
		this.TBPosEnc.TabIndex = 46;
		this.TBPosEnc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label2;
		location = new System.Drawing.Point(16, 20);
		label11.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label12 = this.Label2;
		size = new System.Drawing.Size(125, 13);
		label12.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Posición Encabezado";
		this.CHSepME.AutoSize = true;
		System.Windows.Forms.CheckBox cHSepME = this.CHSepME;
		location = new System.Drawing.Point(22, 38);
		cHSepME.Location = location;
		this.CHSepME.Name = "CHSepME";
		System.Windows.Forms.CheckBox cHSepME2 = this.CHSepME;
		size = new System.Drawing.Size(258, 17);
		cHSepME2.Size = size;
		this.CHSepME.TabIndex = 55;
		this.CHSepME.Text = "Línea Separación Membrete/Encabezado";
		this.CHSepME.UseVisualStyleBackColor = true;
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this.CHFir2);
		this.GroupBox1.Controls.Add(this.TBLinFir);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.TBAnchoF);
		this.GroupBox1.Controls.Add(this.TBLinPie);
		this.GroupBox1.Controls.Add(this.TBLinEC);
		this.GroupBox1.Controls.Add(this.TBLinME);
		this.GroupBox1.Controls.Add(this.CHFir1);
		this.GroupBox1.Controls.Add(this.CHPie);
		this.GroupBox1.Controls.Add(this.CHSepEC);
		this.GroupBox1.Controls.Add(this.CHSepME);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(282, 32);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(355, 175);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 56;
		this.GroupBox1.TabStop = false;
		this.CHFir2.AutoSize = true;
		System.Windows.Forms.CheckBox cHFir = this.CHFir2;
		location = new System.Drawing.Point(22, 141);
		cHFir.Location = location;
		this.CHFir2.Name = "CHFir2";
		System.Windows.Forms.CheckBox cHFir2 = this.CHFir2;
		size = new System.Drawing.Size(133, 17);
		cHFir2.Size = size;
		this.CHFir2.TabIndex = 66;
		this.CHFir2.Text = "Línea para Firma 2";
		this.CHFir2.UseVisualStyleBackColor = true;
		this.TBLinFir.BackColor = System.Drawing.SystemColors.Control;
		this.TBLinFir.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBLinFir.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBLinFir = this.TBLinFir;
		location = new System.Drawing.Point(286, 113);
		tBLinFir.Location = location;
		this.TBLinFir.MaxLength = 3;
		this.TBLinFir.Name = "TBLinFir";
		System.Windows.Forms.TextBox tBLinFir2 = this.TBLinFir;
		size = new System.Drawing.Size(47, 23);
		tBLinFir2.Size = size;
		this.TBLinFir.TabIndex = 65;
		this.TBLinFir.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label3;
		location = new System.Drawing.Point(186, 117);
		label13.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label14 = this.Label3;
		size = new System.Drawing.Size(41, 13);
		label14.Size = size;
		this.Label3.TabIndex = 64;
		this.Label3.Text = "ancho";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label1;
		location = new System.Drawing.Point(283, 16);
		label15.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label16 = this.Label1;
		size = new System.Drawing.Size(53, 13);
		label16.Size = size;
		this.Label1.TabIndex = 63;
		this.Label1.Text = "posición";
		this.TBAnchoF.BackColor = System.Drawing.SystemColors.Control;
		this.TBAnchoF.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAnchoF.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAnchoF = this.TBAnchoF;
		location = new System.Drawing.Point(233, 113);
		tBAnchoF.Location = location;
		this.TBAnchoF.MaxLength = 3;
		this.TBAnchoF.Name = "TBAnchoF";
		System.Windows.Forms.TextBox tBAnchoF2 = this.TBAnchoF;
		size = new System.Drawing.Size(47, 23);
		tBAnchoF2.Size = size;
		this.TBAnchoF.TabIndex = 62;
		this.TBAnchoF.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBLinPie.BackColor = System.Drawing.SystemColors.Control;
		this.TBLinPie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBLinPie.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBLinPie = this.TBLinPie;
		location = new System.Drawing.Point(286, 87);
		tBLinPie.Location = location;
		this.TBLinPie.MaxLength = 3;
		this.TBLinPie.Name = "TBLinPie";
		System.Windows.Forms.TextBox tBLinPie2 = this.TBLinPie;
		size = new System.Drawing.Size(47, 23);
		tBLinPie2.Size = size;
		this.TBLinPie.TabIndex = 61;
		this.TBLinPie.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBLinEC.BackColor = System.Drawing.SystemColors.Control;
		this.TBLinEC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBLinEC.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBLinEC = this.TBLinEC;
		location = new System.Drawing.Point(286, 61);
		tBLinEC.Location = location;
		this.TBLinEC.MaxLength = 3;
		this.TBLinEC.Name = "TBLinEC";
		System.Windows.Forms.TextBox tBLinEC2 = this.TBLinEC;
		size = new System.Drawing.Size(47, 23);
		tBLinEC2.Size = size;
		this.TBLinEC.TabIndex = 60;
		this.TBLinEC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBLinME.BackColor = System.Drawing.SystemColors.Control;
		this.TBLinME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBLinME.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBLinME = this.TBLinME;
		location = new System.Drawing.Point(286, 35);
		tBLinME.Location = location;
		this.TBLinME.MaxLength = 3;
		this.TBLinME.Name = "TBLinME";
		System.Windows.Forms.TextBox tBLinME2 = this.TBLinME;
		size = new System.Drawing.Size(47, 23);
		tBLinME2.Size = size;
		this.TBLinME.TabIndex = 59;
		this.TBLinME.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.CHFir1.AutoSize = true;
		System.Windows.Forms.CheckBox cHFir3 = this.CHFir1;
		location = new System.Drawing.Point(22, 116);
		cHFir3.Location = location;
		this.CHFir1.Name = "CHFir1";
		System.Windows.Forms.CheckBox cHFir4 = this.CHFir1;
		size = new System.Drawing.Size(133, 17);
		cHFir4.Size = size;
		this.CHFir1.TabIndex = 58;
		this.CHFir1.Text = "Línea para Firma 1";
		this.CHFir1.UseVisualStyleBackColor = true;
		this.CHPie.AutoSize = true;
		System.Windows.Forms.CheckBox cHPie = this.CHPie;
		location = new System.Drawing.Point(22, 91);
		cHPie.Location = location;
		this.CHPie.Name = "CHPie";
		System.Windows.Forms.CheckBox cHPie2 = this.CHPie;
		size = new System.Drawing.Size(137, 17);
		cHPie2.Size = size;
		this.CHPie.TabIndex = 57;
		this.CHPie.Text = "Línea Pie de Página";
		this.CHPie.UseVisualStyleBackColor = true;
		this.CHSepEC.AutoSize = true;
		System.Windows.Forms.CheckBox cHSepEC = this.CHSepEC;
		location = new System.Drawing.Point(22, 64);
		cHSepEC.Location = location;
		this.CHSepEC.Name = "CHSepEC";
		System.Windows.Forms.CheckBox cHSepEC2 = this.CHSepEC;
		size = new System.Drawing.Size(243, 17);
		cHSepEC2.Size = size;
		this.CHSepEC.TabIndex = 56;
		this.CHSepEC.Text = "Línea Separación Encabezado/Cuerpo";
		this.CHSepEC.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(515, 214);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(69, 22);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 79;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(438, 214);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(69, 22);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 78;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this.TBFormato.BackColor = System.Drawing.SystemColors.Control;
		this.TBFormato.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBFormato.Enabled = false;
		this.TBFormato.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBFormato = this.TBFormato;
		location = new System.Drawing.Point(322, 6);
		tBFormato.Location = location;
		this.TBFormato.MaxLength = 3;
		this.TBFormato.Name = "TBFormato";
		System.Windows.Forms.TextBox tBFormato2 = this.TBFormato;
		size = new System.Drawing.Size(47, 23);
		tBFormato2.Size = size;
		this.TBFormato.TabIndex = 80;
		this.TBFormato.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label5.AutoSize = true;
		this.Label5.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label17 = this.Label5;
		location = new System.Drawing.Point(263, 12);
		label17.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label18 = this.Label5;
		size = new System.Drawing.Size(54, 13);
		label18.Size = size;
		this.Label5.TabIndex = 81;
		this.Label5.Text = "Formato";
		this._CHUnico.AutoSize = true;
		this._CHUnico.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox cHUnico = this._CHUnico;
		location = new System.Drawing.Point(594, 3);
		cHUnico.Location = location;
		this._CHUnico.Name = "CHUnico";
		System.Windows.Forms.CheckBox cHUnico2 = this._CHUnico;
		size = new System.Drawing.Size(56, 17);
		cHUnico2.Size = size;
		this._CHUnico.TabIndex = 82;
		this._CHUnico.Text = "único";
		this._CHUnico.UseVisualStyleBackColor = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(651, 248);
		this.ClientSize = size;
		this.Controls.Add(this._CHUnico);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.TBFormato);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.GroupBox3);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Distribucion";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Distribución en el Informe";
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Configuracion_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		LeerParametrizacion();
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		int num = (Versioned.IsNumeric(TBPosEnc.Text) ? Conversions.ToInteger(TBPosEnc.Text) : 120);
		int num2 = (Versioned.IsNumeric(TBPosCue.Text) ? Conversions.ToInteger(TBPosCue.Text) : 252);
		int num3 = (Versioned.IsNumeric(TBPosPie.Text) ? Conversions.ToInteger(TBPosPie.Text) : 670);
		int num4 = (Versioned.IsNumeric(TBSep.Text) ? Conversions.ToInteger(TBSep.Text) : 2);
		int num5 = (Versioned.IsNumeric(TBGap.Text) ? Conversions.ToInteger(TBGap.Text) : 3);
		int num6 = (Versioned.IsNumeric(TBMax.Text) ? Conversions.ToInteger(TBMax.Text) : 35);
		int num7 = (Versioned.IsNumeric(TBLinME.Text) ? Conversions.ToInteger(TBLinME.Text) : 120);
		int num8 = (Versioned.IsNumeric(TBLinEC.Text) ? Conversions.ToInteger(TBLinEC.Text) : 250);
		int num9 = (Versioned.IsNumeric(TBLinPie.Text) ? Conversions.ToInteger(TBLinPie.Text) : 800);
		int num10 = (Versioned.IsNumeric(TBLinFir.Text) ? Conversions.ToInteger(TBLinFir.Text) : 740);
		int num11 = (Versioned.IsNumeric(TBAnchoF.Text) ? Conversions.ToInteger(TBAnchoF.Text) : 150);
		int num12 = (CHSepME.Checked ? 1 : 0);
		int num13 = (CHSepEC.Checked ? 1 : 0);
		int num14 = (CHPie.Checked ? 1 : 0);
		int num15 = default;
		if (!CHFir1.Checked & !CHFir2.Checked)
		{
			num15 = 0;
		}
		if (CHFir1.Checked & !CHFir2.Checked)
		{
			num15 = 1;
		}
		if (!CHFir1.Checked & CHFir2.Checked)
		{
			num15 = 2;
		}
		if (CHFir1.Checked & CHFir2.Checked)
		{
			num15 = 3;
		}
		if (num5 < 0)
		{
			num5 = checked(-num5 + 90);
		}
		string text = Strings.Format(num, "000") + Strings.Format(num2, "000") + Strings.Format(num3, "000") + Strings.Format(num4, "0") + Strings.Format(num6, "00");
		text = text + num12 + Strings.Format(num7, "000") + num13 + Strings.Format(num8, "000") + num14 + Strings.Format(num9, "000") + num15 + Strings.Format(num10, "000") + Strings.Format(num11, "000");
		text += Strings.Format(num5, "00");
		string cmdText = ((!CHUnico.Checked) ? ("UPDATE formatosL SET distribucion= '" + text + "' WHERE tipo= 'procedencias' AND numero= " + Conversions.ToString(Conversions.ToInteger(TBFormato.Text))) : ("UPDATE parametrosgloL SET distribucion= '" + text + "'"));
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		Hide();
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		Hide();
	}

	private void LeerParametrizacion()
	{
		string cmdText = ((!CHUnico.Checked) ? ("SELECT distribucion FROM formatosL WHERE tipo= 'procedencias' AND numero= " + Conversions.ToString(Conversions.ToInteger(TBFormato.Text))) : "SELECT distribucion FROM parametrosgloL");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				string str = oleDbDataReader["distribucion"].ToString();
				TBPosEnc.Text = Conversions.ToInteger(Strings.Mid(str, 1, 3)).ToString();
				TBPosCue.Text = Conversions.ToInteger(Strings.Mid(str, 4, 3)).ToString();
				TBPosPie.Text = Conversions.ToInteger(Strings.Mid(str, 7, 3)).ToString();
				TBSep.Text = Conversions.ToInteger(Strings.Mid(str, 10, 1)).ToString();
				TBMax.Text = Conversions.ToInteger(Strings.Mid(str, 11, 2)).ToString();
				if (Operators.CompareString(Strings.Mid(str, 13, 1), "1", TextCompare: false) == 0)
				{
					CHSepME.Checked = true;
				}
				else
				{
					CHSepME.Checked = false;
				}
				TBLinME.Text = Conversions.ToInteger(Strings.Mid(str, 14, 3)).ToString();
				if (Operators.CompareString(Strings.Mid(str, 17, 1), "1", TextCompare: false) == 0)
				{
					CHSepEC.Checked = true;
				}
				else
				{
					CHSepEC.Checked = false;
				}
				TBLinEC.Text = Conversions.ToInteger(Strings.Mid(str, 18, 3)).ToString();
				if (Operators.CompareString(Strings.Mid(str, 21, 1), "1", TextCompare: false) == 0)
				{
					CHPie.Checked = true;
				}
				else
				{
					CHPie.Checked = false;
				}
				TBLinPie.Text = Conversions.ToInteger(Strings.Mid(str, 22, 3)).ToString();
				if (Operators.CompareString(Strings.Mid(str, 25, 1), "0", TextCompare: false) == 0)
				{
					CHFir1.Checked = false;
					CHFir2.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 25, 1), "1", TextCompare: false) == 0)
				{
					CHFir1.Checked = true;
					CHFir2.Checked = false;
				}
				if (Operators.CompareString(Strings.Mid(str, 25, 1), "2", TextCompare: false) == 0)
				{
					CHFir1.Checked = false;
					CHFir2.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(str, 25, 1), "3", TextCompare: false) == 0)
				{
					CHFir1.Checked = true;
					CHFir2.Checked = true;
				}
				TBLinFir.Text = Conversions.ToInteger(Strings.Mid(str, 26, 3)).ToString();
				TBAnchoF.Text = Conversions.ToInteger(Strings.Mid(str, 29, 3)).ToString();
				int num = Conversions.ToInteger(Strings.Mid(str, 32, 2));
				if (num > 90)
				{
					TBGap.Text = "-" + checked(num - 90);
				}
				else
				{
					TBGap.Text = num.ToString();
				}
			}
		}
	}

	private void CHUnico_CheckedChanged(object sender, EventArgs e)
	{
		LeerParametrizacion();
	}
}
