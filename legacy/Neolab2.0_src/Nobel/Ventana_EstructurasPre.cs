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
public class Ventana_EstructurasPre : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("CBCol")]
	private ComboBox _CBCol;

	[AccessedThroughProperty("CBTipo")]
	private ComboBox _CBTipo;

	[AccessedThroughProperty("CBTamano")]
	private ComboBox _CBTamano;

	[AccessedThroughProperty("CBFuente")]
	private ComboBox _CBFuente;

	[AccessedThroughProperty("Label42")]
	private Label _Label42;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TBResAnt")]
	private TextBox _TBResAnt;

	[AccessedThroughProperty("TBMetodo")]
	private TextBox _TBMetodo;

	[AccessedThroughProperty("TBValorRef")]
	private TextBox _TBValorRef;

	[AccessedThroughProperty("TBUnidad")]
	private TextBox _TBUnidad;

	[AccessedThroughProperty("TBResultado")]
	private TextBox _TBResultado;

	[AccessedThroughProperty("TBParametro")]
	private TextBox _TBParametro;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("CBEfecto")]
	private ComboBox _CBEfecto;

	[AccessedThroughProperty("CHCentrado")]
	private CheckBox _CHCentrado;

	private string servidorlab;

	private string sel;

	private string columnas;

	private string fuente;

	private string tipo;

	private string tamano;

	private string efectos;

	private string parametro;

	private string resultado;

	private string unidad;

	private string valorref;

	private string metodo;

	private string resanterior;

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

	internal virtual ComboBox CBCol
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBCol;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBCol = value;
		}
	}

	internal virtual ComboBox CBTipo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBTipo = value;
		}
	}

	internal virtual ComboBox CBTamano
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamano;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBTamano = value;
		}
	}

	internal virtual ComboBox CBFuente
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFuente;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBFuente = value;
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

	internal virtual TextBox TBResAnt
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBResAnt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBResAnt = value;
		}
	}

	internal virtual TextBox TBMetodo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBMetodo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBMetodo = value;
		}
	}

	internal virtual TextBox TBValorRef
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBValorRef;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBValorRef = value;
		}
	}

	internal virtual TextBox TBUnidad
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUnidad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUnidad = value;
		}
	}

	internal virtual TextBox TBResultado
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBResultado;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBResultado = value;
		}
	}

	internal virtual TextBox TBParametro
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBParametro;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBParametro = value;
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

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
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

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual ComboBox CBEfecto
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEfecto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBEfecto = value;
		}
	}

	internal virtual CheckBox CHCentrado
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHCentrado;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHCentrado = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_EstructurasPre()
	{
		Load += EstructurasPre_Load;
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
		this.Label1 = new System.Windows.Forms.Label();
		this.CBCol = new System.Windows.Forms.ComboBox();
		this.CBTipo = new System.Windows.Forms.ComboBox();
		this.CBTamano = new System.Windows.Forms.ComboBox();
		this.CBFuente = new System.Windows.Forms.ComboBox();
		this.Label42 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.CBEfecto = new System.Windows.Forms.ComboBox();
		this.CHCentrado = new System.Windows.Forms.CheckBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.TBResAnt = new System.Windows.Forms.TextBox();
		this.TBMetodo = new System.Windows.Forms.TextBox();
		this.TBValorRef = new System.Windows.Forms.TextBox();
		this.TBUnidad = new System.Windows.Forms.TextBox();
		this.TBResultado = new System.Windows.Forms.TextBox();
		this.TBParametro = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(24, 21);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(189, 13);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Columnas de Formato Informes";
		this.CBCol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBCol.FormattingEnabled = true;
		this.CBCol.Items.AddRange(new object[3] { "", "9", "10" });
		System.Windows.Forms.ComboBox cBCol = this.CBCol;
		location = new System.Drawing.Point(231, 18);
		cBCol.Location = location;
		this.CBCol.Name = "CBCol";
		System.Windows.Forms.ComboBox cBCol2 = this.CBCol;
		size = new System.Drawing.Size(43, 21);
		cBCol2.Size = size;
		this.CBCol.TabIndex = 145;
		this.CBTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBTipo.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBTipo.FormattingEnabled = true;
		this.CBTipo.Items.AddRange(new object[5] { "", "normal", "negrita", "cursiva", "cursiva+n" });
		System.Windows.Forms.ComboBox cBTipo = this.CBTipo;
		location = new System.Drawing.Point(158, 27);
		cBTipo.Location = location;
		this.CBTipo.Name = "CBTipo";
		System.Windows.Forms.ComboBox cBTipo2 = this.CBTipo;
		size = new System.Drawing.Size(85, 21);
		cBTipo2.Size = size;
		this.CBTipo.TabIndex = 149;
		this.CBTamano.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBTamano.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBTamano.FormattingEnabled = true;
		this.CBTamano.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox cBTamano = this.CBTamano;
		location = new System.Drawing.Point(249, 27);
		cBTamano.Location = location;
		this.CBTamano.Name = "CBTamano";
		System.Windows.Forms.ComboBox cBTamano2 = this.CBTamano;
		size = new System.Drawing.Size(52, 21);
		cBTamano2.Size = size;
		this.CBTamano.TabIndex = 148;
		this.CBFuente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBFuente.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBFuente.FormattingEnabled = true;
		this.CBFuente.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox cBFuente = this.CBFuente;
		location = new System.Drawing.Point(58, 27);
		cBFuente.Location = location;
		this.CBFuente.Name = "CBFuente";
		System.Windows.Forms.ComboBox cBFuente2 = this.CBFuente;
		size = new System.Drawing.Size(94, 21);
		cBFuente2.Size = size;
		this.CBFuente.TabIndex = 147;
		this.Label42.AutoSize = true;
		this.Label42.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label42;
		location = new System.Drawing.Point(7, 30);
		label3.Location = location;
		this.Label42.Name = "Label42";
		System.Windows.Forms.Label label4 = this.Label42;
		size = new System.Drawing.Size(45, 13);
		label4.Size = size;
		this.Label42.TabIndex = 146;
		this.Label42.Text = "Fuente";
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this.CBEfecto);
		this.GroupBox1.Controls.Add(this.CHCentrado);
		this.GroupBox1.Controls.Add(this.Label8);
		this.GroupBox1.Controls.Add(this.Label7);
		this.GroupBox1.Controls.Add(this.Label6);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.Label3);
		this.GroupBox1.Controls.Add(this.TBResAnt);
		this.GroupBox1.Controls.Add(this.TBMetodo);
		this.GroupBox1.Controls.Add(this.TBValorRef);
		this.GroupBox1.Controls.Add(this.TBUnidad);
		this.GroupBox1.Controls.Add(this.TBResultado);
		this.GroupBox1.Controls.Add(this.TBParametro);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.Label42);
		this.GroupBox1.Controls.Add(this.CBFuente);
		this.GroupBox1.Controls.Add(this.CBTamano);
		this.GroupBox1.Controls.Add(this.CBTipo);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(18, 48);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(322, 271);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 151;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Encabezados";
		this.CBEfecto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBEfecto.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBEfecto.FormattingEnabled = true;
		this.CBEfecto.Items.AddRange(new object[3] { "", "subrayado", "enmarcado" });
		System.Windows.Forms.ComboBox cBEfecto = this.CBEfecto;
		location = new System.Drawing.Point(58, 52);
		cBEfecto.Location = location;
		this.CBEfecto.Name = "CBEfecto";
		System.Windows.Forms.ComboBox cBEfecto2 = this.CBEfecto;
		size = new System.Drawing.Size(94, 21);
		cBEfecto2.Size = size;
		this.CBEfecto.TabIndex = 164;
		this.CHCentrado.AutoSize = true;
		System.Windows.Forms.CheckBox cHCentrado = this.CHCentrado;
		location = new System.Drawing.Point(232, 54);
		cHCentrado.Location = location;
		this.CHCentrado.Name = "CHCentrado";
		System.Windows.Forms.CheckBox cHCentrado2 = this.CHCentrado;
		size = new System.Drawing.Size(76, 17);
		cHCentrado2.Size = size;
		this.CHCentrado.TabIndex = 163;
		this.CHCentrado.Text = "centrado";
		this.CHCentrado.UseVisualStyleBackColor = true;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label8;
		location = new System.Drawing.Point(231, 236);
		label5.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label6 = this.Label8;
		size = new System.Drawing.Size(88, 13);
		label6.Size = size;
		this.Label8.TabIndex = 162;
		this.Label8.Text = "(res. anterior)";
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label7;
		location = new System.Drawing.Point(231, 210);
		label7.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label8 = this.Label7;
		size = new System.Drawing.Size(60, 13);
		label8.Size = size;
		this.Label7.TabIndex = 161;
		this.Label7.Text = "(método)";
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label6;
		location = new System.Drawing.Point(231, 184);
		label9.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label10 = this.Label6;
		size = new System.Drawing.Size(69, 13);
		label10.Size = size;
		this.Label6.TabIndex = 160;
		this.Label6.Text = "(valor ref.)";
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label5;
		location = new System.Drawing.Point(231, 158);
		label11.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label12 = this.Label5;
		size = new System.Drawing.Size(55, 13);
		label12.Size = size;
		this.Label5.TabIndex = 159;
		this.Label5.Text = "(unidad)";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label4;
		location = new System.Drawing.Point(231, 132);
		label13.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label14 = this.Label4;
		size = new System.Drawing.Size(70, 13);
		label14.Size = size;
		this.Label4.TabIndex = 158;
		this.Label4.Text = "(resultado)";
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label3;
		location = new System.Drawing.Point(231, 106);
		label15.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label16 = this.Label3;
		size = new System.Drawing.Size(63, 13);
		label16.Size = size;
		this.Label3.TabIndex = 157;
		this.Label3.Text = "(examen)";
		this.TBResAnt.BackColor = System.Drawing.SystemColors.Control;
		this.TBResAnt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBResAnt.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBResAnt = this.TBResAnt;
		location = new System.Drawing.Point(58, 232);
		tBResAnt.Location = location;
		this.TBResAnt.MaxLength = 50;
		this.TBResAnt.Name = "TBResAnt";
		System.Windows.Forms.TextBox tBResAnt2 = this.TBResAnt;
		size = new System.Drawing.Size(157, 23);
		tBResAnt2.Size = size;
		this.TBResAnt.TabIndex = 156;
		this.TBMetodo.BackColor = System.Drawing.SystemColors.Control;
		this.TBMetodo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBMetodo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBMetodo = this.TBMetodo;
		location = new System.Drawing.Point(58, 206);
		tBMetodo.Location = location;
		this.TBMetodo.MaxLength = 50;
		this.TBMetodo.Name = "TBMetodo";
		System.Windows.Forms.TextBox tBMetodo2 = this.TBMetodo;
		size = new System.Drawing.Size(157, 23);
		tBMetodo2.Size = size;
		this.TBMetodo.TabIndex = 155;
		this.TBValorRef.BackColor = System.Drawing.SystemColors.Control;
		this.TBValorRef.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBValorRef.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBValorRef = this.TBValorRef;
		location = new System.Drawing.Point(58, 180);
		tBValorRef.Location = location;
		this.TBValorRef.MaxLength = 50;
		this.TBValorRef.Name = "TBValorRef";
		System.Windows.Forms.TextBox tBValorRef2 = this.TBValorRef;
		size = new System.Drawing.Size(157, 23);
		tBValorRef2.Size = size;
		this.TBValorRef.TabIndex = 154;
		this.TBUnidad.BackColor = System.Drawing.SystemColors.Control;
		this.TBUnidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUnidad.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUnidad = this.TBUnidad;
		location = new System.Drawing.Point(58, 154);
		tBUnidad.Location = location;
		this.TBUnidad.MaxLength = 50;
		this.TBUnidad.Name = "TBUnidad";
		System.Windows.Forms.TextBox tBUnidad2 = this.TBUnidad;
		size = new System.Drawing.Size(157, 23);
		tBUnidad2.Size = size;
		this.TBUnidad.TabIndex = 153;
		this.TBResultado.BackColor = System.Drawing.SystemColors.Control;
		this.TBResultado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBResultado.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBResultado = this.TBResultado;
		location = new System.Drawing.Point(58, 128);
		tBResultado.Location = location;
		this.TBResultado.MaxLength = 50;
		this.TBResultado.Name = "TBResultado";
		System.Windows.Forms.TextBox tBResultado2 = this.TBResultado;
		size = new System.Drawing.Size(157, 23);
		tBResultado2.Size = size;
		this.TBResultado.TabIndex = 152;
		this.TBParametro.BackColor = System.Drawing.SystemColors.Control;
		this.TBParametro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBParametro.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBParametro = this.TBParametro;
		location = new System.Drawing.Point(58, 102);
		tBParametro.Location = location;
		this.TBParametro.MaxLength = 50;
		this.TBParametro.Name = "TBParametro";
		System.Windows.Forms.TextBox tBParametro2 = this.TBParametro;
		size = new System.Drawing.Size(157, 23);
		tBParametro2.Size = size;
		this.TBParametro.TabIndex = 151;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label2;
		location = new System.Drawing.Point(7, 85);
		label17.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label18 = this.Label2;
		size = new System.Drawing.Size(58, 13);
		label18.Size = size;
		this.Label2.TabIndex = 150;
		this.Label2.Text = "Nombres";
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(169, 327);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(71, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 152;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(249, 327);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(71, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 153;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(359, 361);
		this.ClientSize = size;
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.CBCol);
		this.Controls.Add(this.Label1);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_EstructurasPre";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Configuración Global de Formatos";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void EstructurasPre_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		LeerParametrizacion();
	}

	public void LeerParametrizacion()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametrosgloL", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				CBCol.Text = oleDbDataReader["colinf"].ToString();
				columnas = CBCol.Text;
				string[] array = oleDbDataReader["encabezados"].ToString().Split(';');
				TBParametro.Text = array[0];
				parametro = TBParametro.Text;
				if (Information.UBound(array) >= 1)
				{
					TBResultado.Text = array[1];
					resultado = TBResultado.Text;
				}
				if (Information.UBound(array) >= 2)
				{
					TBUnidad.Text = array[2];
					unidad = TBUnidad.Text;
				}
				if (Information.UBound(array) >= 3)
				{
					TBValorRef.Text = array[3];
					valorref = TBValorRef.Text;
				}
				if (Information.UBound(array) >= 4)
				{
					TBMetodo.Text = array[4];
					metodo = TBMetodo.Text;
				}
				if (Information.UBound(array) >= 5)
				{
					TBResAnt.Text = array[5];
					resanterior = TBResAnt.Text;
				}
			}
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT texto4 FROM examenesdetL WHERE texto1= 'Encabezado'", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				oleDbDataReader2.Read();
				string str = oleDbDataReader2["texto4"].ToString();
				CBTipo.Text = Strings.Mid(str, 1, 10).Trim();
				tipo = CBTipo.Text;
				CBFuente.Text = Strings.Mid(str, 11, 10).Trim();
				fuente = CBFuente.Text;
				CBTamano.Text = Strings.Mid(str, 21, 2);
				if (Operators.CompareString(CBTamano.Text, "", TextCompare: false) == 0)
				{
					CBTamano.Text = "10";
				}
				tamano = CBTamano.Text;
				efectos = Strings.Mid(str, 23, 2);
				if (Operators.CompareString(Strings.Mid(efectos, 1, 1), "", TextCompare: false) == 0)
				{
					CBEfecto.Text = "";
				}
				if (Operators.CompareString(Strings.Mid(efectos, 1, 1), "1", TextCompare: false) == 0)
				{
					CBEfecto.Text = "subrayado";
				}
				if (Operators.CompareString(Strings.Mid(efectos, 1, 1), "2", TextCompare: false) == 0)
				{
					CBEfecto.Text = "enmarcado";
				}
				if (Operators.CompareString(Strings.Mid(efectos, 2, 1), "1", TextCompare: false) == 0)
				{
					CHCentrado.Checked = true;
				}
				else
				{
					CHCentrado.Checked = false;
				}
			}
		}
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(CBCol.Text) & (Operators.CompareString(CBCol.Text, columnas, TextCompare: false) != 0))
		{
			sel = "UPDATE parametrosgloL SET colinf= " + Conversions.ToString(Conversions.ToInteger(CBCol.Text));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		if (Operators.CompareString(TBParametro.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("(examen) no puede quedar en blanco!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBParametro.Focus();
			return;
		}
		if (Operators.CompareString(TBResultado.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("(resultado) no puede quedar en blanco!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBResultado.Focus();
			return;
		}
		if (Operators.CompareString(TBUnidad.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("(unidad) no puede quedar en blanco!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBUnidad.Focus();
			return;
		}
		if (Operators.CompareString(TBValorRef.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("(valor ref.) no puede quedar en blanco!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBValorRef.Focus();
			return;
		}
		if (Operators.CompareString(TBMetodo.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("(método) no puede quedar en blanco!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBMetodo.Focus();
			return;
		}
		if (Operators.CompareString(TBResAnt.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("(res. anterior) no puede quedar en blanco!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBResAnt.Focus();
			return;
		}
		if ((Operators.CompareString(TBParametro.Text, parametro, TextCompare: false) != 0) | (Operators.CompareString(TBResultado.Text, resultado, TextCompare: false) != 0) | (Operators.CompareString(TBUnidad.Text, unidad, TextCompare: false) != 0) | (Operators.CompareString(TBValorRef.Text, valorref, TextCompare: false) != 0) | (Operators.CompareString(TBMetodo.Text, metodo, TextCompare: false) != 0) | (Operators.CompareString(TBResAnt.Text, resanterior, TextCompare: false) != 0))
		{
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			oleDbConnection2.Open();
			sel = "UPDATE parametrosgloL SET encabezados= '" + TBParametro.Text + ";" + TBResultado.Text + ";" + TBUnidad.Text + ";" + TBValorRef.Text + ";" + TBMetodo.Text + ";" + TBResAnt.Text + "'";
			OleDbCommand oleDbCommand2 = new OleDbCommand(sel, oleDbConnection2);
			object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			sel = "UPDATE examenesdetL SET texto2= '" + TBParametro.Text + "' WHERE texto1= 'Encabezado' AND texto2= '" + parametro + "'";
			oleDbCommand2 = new OleDbCommand(sel, oleDbConnection2);
			objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			sel = "UPDATE examenesdetL SET texto2= '" + TBResultado.Text + "' WHERE texto1= 'Encabezado' AND texto2= '" + resultado + "'";
			oleDbCommand2 = new OleDbCommand(sel, oleDbConnection2);
			objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			sel = "UPDATE examenesdetL SET texto2= '" + TBUnidad.Text + "' WHERE texto1= 'Encabezado' AND texto2= '" + unidad + "'";
			oleDbCommand2 = new OleDbCommand(sel, oleDbConnection2);
			objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			sel = "UPDATE examenesdetL SET texto2= '" + TBValorRef.Text + "' WHERE texto1= 'Encabezado' AND texto2= '" + valorref + "'";
			oleDbCommand2 = new OleDbCommand(sel, oleDbConnection2);
			objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			sel = "UPDATE examenesdetL SET texto2= '" + TBMetodo.Text + "' WHERE texto1= 'Encabezado' AND texto2= '" + metodo + "'";
			oleDbCommand2 = new OleDbCommand(sel, oleDbConnection2);
			objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			sel = "UPDATE examenesdetL SET texto2= '" + TBResAnt.Text + "' WHERE texto1= 'Encabezado' AND texto2= '" + resanterior + "'";
			oleDbCommand2 = new OleDbCommand(sel, oleDbConnection2);
			objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
		}
		if (Operators.CompareString(CBFuente.Text, "", TextCompare: false) == 0)
		{
			CBFuente.Text = "Verdana";
		}
		if (Operators.CompareString(CBTipo.Text, "", TextCompare: false) == 0)
		{
			CBTipo.Text = "cursiva";
		}
		if (Operators.CompareString(CBTamano.Text, "", TextCompare: false) == 0)
		{
			CBTamano.Text = "10";
		}
		string text = "";
		if (Operators.CompareString(CBEfecto.Text, "", TextCompare: false) == 0)
		{
			text = "0";
		}
		if (Operators.CompareString(CBEfecto.Text, "subrayado", TextCompare: false) == 0)
		{
			text = "1";
		}
		if (Operators.CompareString(CBEfecto.Text, "enmarcado", TextCompare: false) == 0)
		{
			text = "2";
		}
		text = ((!CHCentrado.Checked) ? (text + "0") : (text + "1"));
		if ((Operators.CompareString(CBFuente.Text, fuente, TextCompare: false) != 0) | (Operators.CompareString(CBTipo.Text, tipo, TextCompare: false) != 0) | (Operators.CompareString(CBTamano.Text, tamano, TextCompare: false) != 0) | (Operators.CompareString(text, efectos, TextCompare: false) != 0))
		{
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			oleDbConnection3.Open();
			sel = "UPDATE examenesdetL SET texto4= '" + Strings.Left(CBTipo.Text + "          ", 10) + Strings.Left(CBFuente.Text + "          ", 10) + Conversions.ToInteger(CBTamano.Text).ToString("00") + text + "' WHERE texto1= 'Encabezado'";
			OleDbCommand oleDbCommand3 = new OleDbCommand(sel, oleDbConnection3);
			object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
			oleDbConnection3.Close();
		}
		Hide();
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		Hide();
	}
}
