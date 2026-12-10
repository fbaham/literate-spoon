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
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace Nobel;

[DesignerGenerated]
public class Ventana_Ordenes : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBNota")]
	private TextBox _TBNota;

	[AccessedThroughProperty("BAgregar")]
	private Button _BAgregar;

	[AccessedThroughProperty("BImprimir")]
	private Button _BImprimir;

	[AccessedThroughProperty("DGVTrazas")]
	private DataGridView _DGVTrazas;

	[AccessedThroughProperty("LExamen")]
	private Label _LExamen;

	[AccessedThroughProperty("LPaciente")]
	private Label _LPaciente;

	[AccessedThroughProperty("LCodigo")]
	private Label _LCodigo;

	[AccessedThroughProperty("LEstacion")]
	private Label _LEstacion;

	[AccessedThroughProperty("LUsuario")]
	private Label _LUsuario;

	[AccessedThroughProperty("LLinea")]
	private Label _LLinea;

	[AccessedThroughProperty("LUnico")]
	private Label _LUnico;

	[AccessedThroughProperty("LTabla")]
	private Label _LTabla;

	[AccessedThroughProperty("LCom")]
	private Label _LCom;

	[AccessedThroughProperty("GBCondicion")]
	private GroupBox _GBCondicion;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("CBCondicion")]
	private ComboBox _CBCondicion;

	[AccessedThroughProperty("CBMotivo")]
	private ComboBox _CBMotivo;

	[AccessedThroughProperty("BCambiarC")]
	private Button _BCambiarC;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("DGVExamenes")]
	private DataGridView _DGVExamenes;

	[AccessedThroughProperty("CHTodos")]
	private CheckBox _CHTodos;

	private string servidorlab;

	private string version;

	private string perfil;

	private string numeracion;

	private string ncorrel;

	private string[] parametros;

	private const int indice = 16;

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

	internal virtual TextBox TBNota
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNota;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNota = value;
		}
	}

	internal virtual Button BAgregar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAgregar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAgregar != null)
			{
				_BAgregar.Click -= BAgregar_Click;
			}
			_BAgregar = value;
			if (_BAgregar != null)
			{
				_BAgregar.Click += BAgregar_Click;
			}
		}
	}

	internal virtual Button BImprimir
	{
		[DebuggerNonUserCode]
		get
		{
			return _BImprimir;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BImprimir != null)
			{
				_BImprimir.Click -= BImprimir_Click;
			}
			_BImprimir = value;
			if (_BImprimir != null)
			{
				_BImprimir.Click += BImprimir_Click;
			}
		}
	}

	internal virtual DataGridView DGVTrazas
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVTrazas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVTrazas = value;
		}
	}

	internal virtual Label LExamen
	{
		[DebuggerNonUserCode]
		get
		{
			return _LExamen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LExamen = value;
		}
	}

	internal virtual Label LPaciente
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPaciente;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPaciente = value;
		}
	}

	internal virtual Label LCodigo
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCodigo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LCodigo = value;
		}
	}

	internal virtual Label LEstacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEstacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEstacion = value;
		}
	}

	internal virtual Label LUsuario
	{
		[DebuggerNonUserCode]
		get
		{
			return _LUsuario;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LUsuario = value;
		}
	}

	internal virtual Label LLinea
	{
		[DebuggerNonUserCode]
		get
		{
			return _LLinea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LLinea = value;
		}
	}

	internal virtual Label LUnico
	{
		[DebuggerNonUserCode]
		get
		{
			return _LUnico;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LUnico = value;
		}
	}

	internal virtual Label LTabla
	{
		[DebuggerNonUserCode]
		get
		{
			return _LTabla;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LTabla = value;
		}
	}

	internal virtual Label LCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LCom = value;
		}
	}

	internal virtual GroupBox GBCondicion
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBCondicion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBCondicion = value;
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

	internal virtual ComboBox CBCondicion
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBCondicion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBCondicion = value;
		}
	}

	internal virtual ComboBox CBMotivo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBMotivo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBMotivo = value;
		}
	}

	internal virtual Button BCambiarC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCambiarC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCambiarC != null)
			{
				_BCambiarC.Click -= BCambiarC_Click;
			}
			_BCambiarC = value;
			if (_BCambiarC != null)
			{
				_BCambiarC.Click += BCambiarC_Click;
			}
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

	internal virtual CheckBox CHTodos
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHTodos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHTodos != null)
			{
				_CHTodos.CheckedChanged -= CHTodos_CheckedChanged;
			}
			_CHTodos = value;
			if (_CHTodos != null)
			{
				_CHTodos.CheckedChanged += CHTodos_CheckedChanged;
			}
		}
	}

	public Ventana_Ordenes()
	{
		Load += OperacionOrd_Load;
		__ENCList.Add(new WeakReference(this));
		parametros = new string[51];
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GBCondicion = new System.Windows.Forms.GroupBox();
		this.DGVExamenes = new System.Windows.Forms.DataGridView();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.CBCondicion = new System.Windows.Forms.ComboBox();
		this.CBMotivo = new System.Windows.Forms.ComboBox();
		this._BCambiarC = new System.Windows.Forms.Button();
		this._BCambiarC.Click += new System.EventHandler(this.BCambiarC_Click);
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.TBNota = new System.Windows.Forms.TextBox();
		this._BAgregar = new System.Windows.Forms.Button();
		this._BAgregar.Click += new System.EventHandler(this.BAgregar_Click);
		this._BImprimir = new System.Windows.Forms.Button();
		this._BImprimir.Click += new System.EventHandler(this.BImprimir_Click);
		this.DGVTrazas = new System.Windows.Forms.DataGridView();
		this.LExamen = new System.Windows.Forms.Label();
		this.LPaciente = new System.Windows.Forms.Label();
		this.LCodigo = new System.Windows.Forms.Label();
		this.LEstacion = new System.Windows.Forms.Label();
		this.LUsuario = new System.Windows.Forms.Label();
		this.LLinea = new System.Windows.Forms.Label();
		this.LUnico = new System.Windows.Forms.Label();
		this.LTabla = new System.Windows.Forms.Label();
		this.LCom = new System.Windows.Forms.Label();
		this._CHTodos = new System.Windows.Forms.CheckBox();
		this._CHTodos.CheckedChanged += new System.EventHandler(this.CHTodos_CheckedChanged);
		this.GroupBox1.SuspendLayout();
		this.GBCondicion.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVExamenes).BeginInit();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVTrazas).BeginInit();
		this.SuspendLayout();
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this._CHTodos);
		this.GroupBox1.Controls.Add(this.GBCondicion);
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this._BImprimir);
		this.GroupBox1.Controls.Add(this.DGVTrazas);
		this.GroupBox1.Controls.Add(this.LExamen);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(35, 25);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(942, 522);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GBCondicion.BackColor = System.Drawing.Color.Transparent;
		this.GBCondicion.Controls.Add(this.DGVExamenes);
		this.GBCondicion.Controls.Add(this.Label4);
		this.GBCondicion.Controls.Add(this.Label3);
		this.GBCondicion.Controls.Add(this.CBCondicion);
		this.GBCondicion.Controls.Add(this.CBMotivo);
		this.GBCondicion.Controls.Add(this._BCambiarC);
		this.GBCondicion.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox gBCondicion = this.GBCondicion;
		location = new System.Drawing.Point(354, 316);
		gBCondicion.Location = location;
		this.GBCondicion.Name = "GBCondicion";
		System.Windows.Forms.GroupBox gBCondicion2 = this.GBCondicion;
		size = new System.Drawing.Size(579, 197);
		gBCondicion2.Size = size;
		this.GBCondicion.TabIndex = 112;
		this.GBCondicion.TabStop = false;
		this.DGVExamenes.AllowUserToAddRows = false;
		this.DGVExamenes.AllowUserToDeleteRows = false;
		this.DGVExamenes.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVExamenes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVExamenes = this.DGVExamenes;
		location = new System.Drawing.Point(323, 13);
		dGVExamenes.Location = location;
		this.DGVExamenes.MultiSelect = false;
		this.DGVExamenes.Name = "DGVExamenes";
		this.DGVExamenes.RowHeadersVisible = false;
		this.DGVExamenes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVExamenes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVExamenes2 = this.DGVExamenes;
		size = new System.Drawing.Size(240, 177);
		dGVExamenes2.Size = size;
		this.DGVExamenes.TabIndex = 154;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(247, 172);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(66, 13);
		label2.Size = size;
		this.Label4.TabIndex = 107;
		this.Label4.Text = "Exámenes";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(8, 46);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(46, 13);
		label4.Size = size;
		this.Label3.TabIndex = 106;
		this.Label3.Text = "Causal";
		this.CBCondicion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBCondicion.FormattingEnabled = true;
		this.CBCondicion.Items.AddRange(new object[4] { "", "Recepcionado", "Intermedio", "Rechazado" });
		System.Windows.Forms.ComboBox cBCondicion = this.CBCondicion;
		location = new System.Drawing.Point(74, 14);
		cBCondicion.Location = location;
		this.CBCondicion.Name = "CBCondicion";
		System.Windows.Forms.ComboBox cBCondicion2 = this.CBCondicion;
		size = new System.Drawing.Size(125, 21);
		cBCondicion2.Size = size;
		this.CBCondicion.TabIndex = 105;
		this.CBMotivo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBMotivo.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBMotivo = this.CBMotivo;
		location = new System.Drawing.Point(74, 42);
		cBMotivo.Location = location;
		this.CBMotivo.Name = "CBMotivo";
		System.Windows.Forms.ComboBox cBMotivo2 = this.CBMotivo;
		size = new System.Drawing.Size(233, 21);
		cBMotivo2.Size = size;
		this.CBMotivo.TabIndex = 104;
		System.Windows.Forms.Button bCambiarC = this._BCambiarC;
		location = new System.Drawing.Point(230, 13);
		bCambiarC.Location = location;
		this._BCambiarC.Name = "BCambiarC";
		System.Windows.Forms.Button bCambiarC2 = this._BCambiarC;
		size = new System.Drawing.Size(78, 24);
		bCambiarC2.Size = size;
		this._BCambiarC.TabIndex = 102;
		this._BCambiarC.Text = "Cambiar";
		this._BCambiarC.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(8, 18);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(63, 13);
		label6.Size = size;
		this.Label2.TabIndex = 100;
		this.Label2.Text = "Condición";
		this.GroupBox2.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox2.Controls.Add(this.Label1);
		this.GroupBox2.Controls.Add(this.TBNota);
		this.GroupBox2.Controls.Add(this._BAgregar);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(8, 316);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(329, 126);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 103;
		this.GroupBox2.TabStop = false;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(18, 18);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(33, 13);
		label8.Size = size;
		this.Label1.TabIndex = 98;
		this.Label1.Text = "Nota";
		this.TBNota.BackColor = System.Drawing.SystemColors.Control;
		this.TBNota.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNota.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNota = this.TBNota;
		location = new System.Drawing.Point(54, 14);
		tBNota.Location = location;
		this.TBNota.MaxLength = 50;
		this.TBNota.Multiline = true;
		this.TBNota.Name = "TBNota";
		System.Windows.Forms.TextBox tBNota2 = this.TBNota;
		size = new System.Drawing.Size(250, 75);
		tBNota2.Size = size;
		this.TBNota.TabIndex = 98;
		System.Windows.Forms.Button bAgregar = this._BAgregar;
		location = new System.Drawing.Point(226, 95);
		bAgregar.Location = location;
		this._BAgregar.Name = "BAgregar";
		System.Windows.Forms.Button bAgregar2 = this._BAgregar;
		size = new System.Drawing.Size(78, 24);
		bAgregar2.Size = size;
		this._BAgregar.TabIndex = 97;
		this._BAgregar.Text = "Agregar";
		this._BAgregar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bImprimir = this._BImprimir;
		location = new System.Drawing.Point(419, 289);
		bImprimir.Location = location;
		this._BImprimir.Name = "BImprimir";
		System.Windows.Forms.Button bImprimir2 = this._BImprimir;
		size = new System.Drawing.Size(78, 24);
		bImprimir2.Size = size;
		this._BImprimir.TabIndex = 102;
		this._BImprimir.Text = "Imprimir";
		this._BImprimir.UseVisualStyleBackColor = true;
		this.DGVTrazas.AllowUserToAddRows = false;
		this.DGVTrazas.AllowUserToDeleteRows = false;
		this.DGVTrazas.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVTrazas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVTrazas = this.DGVTrazas;
		location = new System.Drawing.Point(8, 35);
		dGVTrazas.Location = location;
		this.DGVTrazas.Name = "DGVTrazas";
		this.DGVTrazas.ReadOnly = true;
		this.DGVTrazas.RowHeadersVisible = false;
		this.DGVTrazas.RowHeadersWidth = 24;
		this.DGVTrazas.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVTrazas2 = this.DGVTrazas;
		size = new System.Drawing.Size(925, 251);
		dGVTrazas2.Size = size;
		this.DGVTrazas.TabIndex = 101;
		this.LExamen.AutoSize = true;
		this.LExamen.BackColor = System.Drawing.Color.Transparent;
		this.LExamen.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lExamen = this.LExamen;
		location = new System.Drawing.Point(238, 13);
		lExamen.Location = location;
		this.LExamen.Name = "LExamen";
		System.Windows.Forms.Label lExamen2 = this.LExamen;
		size = new System.Drawing.Size(15, 16);
		lExamen2.Size = size;
		this.LExamen.TabIndex = 104;
		this.LExamen.Text = "?";
		this.LPaciente.AutoSize = true;
		System.Windows.Forms.Label lPaciente = this.LPaciente;
		location = new System.Drawing.Point(936, 9);
		lPaciente.Location = location;
		this.LPaciente.Name = "LPaciente";
		System.Windows.Forms.Label lPaciente2 = this.LPaciente;
		size = new System.Drawing.Size(13, 13);
		lPaciente2.Size = size;
		this.LPaciente.TabIndex = 110;
		this.LPaciente.Text = "?";
		this.LPaciente.Visible = false;
		this.LCodigo.AutoSize = true;
		System.Windows.Forms.Label lCodigo = this.LCodigo;
		location = new System.Drawing.Point(35, 9);
		lCodigo.Location = location;
		this.LCodigo.Name = "LCodigo";
		System.Windows.Forms.Label lCodigo2 = this.LCodigo;
		size = new System.Drawing.Size(13, 13);
		lCodigo2.Size = size;
		this.LCodigo.TabIndex = 109;
		this.LCodigo.Text = "?";
		this.LCodigo.Visible = false;
		this.LEstacion.AutoSize = true;
		System.Windows.Forms.Label lEstacion = this.LEstacion;
		location = new System.Drawing.Point(881, 9);
		lEstacion.Location = location;
		this.LEstacion.Name = "LEstacion";
		System.Windows.Forms.Label lEstacion2 = this.LEstacion;
		size = new System.Drawing.Size(13, 13);
		lEstacion2.Size = size;
		this.LEstacion.TabIndex = 108;
		this.LEstacion.Text = "?";
		this.LEstacion.Visible = false;
		this.LUsuario.AutoSize = true;
		System.Windows.Forms.Label lUsuario = this.LUsuario;
		location = new System.Drawing.Point(741, 9);
		lUsuario.Location = location;
		this.LUsuario.Name = "LUsuario";
		System.Windows.Forms.Label lUsuario2 = this.LUsuario;
		size = new System.Drawing.Size(13, 13);
		lUsuario2.Size = size;
		this.LUsuario.TabIndex = 107;
		this.LUsuario.Text = "?";
		this.LUsuario.Visible = false;
		this.LLinea.AutoSize = true;
		System.Windows.Forms.Label lLinea = this.LLinea;
		location = new System.Drawing.Point(813, 9);
		lLinea.Location = location;
		this.LLinea.Name = "LLinea";
		System.Windows.Forms.Label lLinea2 = this.LLinea;
		size = new System.Drawing.Size(13, 13);
		lLinea2.Size = size;
		this.LLinea.TabIndex = 106;
		this.LLinea.Text = "?";
		this.LLinea.Visible = false;
		this.LUnico.AutoSize = true;
		System.Windows.Forms.Label lUnico = this.LUnico;
		location = new System.Drawing.Point(684, 9);
		lUnico.Location = location;
		this.LUnico.Name = "LUnico";
		System.Windows.Forms.Label lUnico2 = this.LUnico;
		size = new System.Drawing.Size(13, 13);
		lUnico2.Size = size;
		this.LUnico.TabIndex = 105;
		this.LUnico.Text = "?";
		this.LUnico.Visible = false;
		this.LTabla.AutoSize = true;
		System.Windows.Forms.Label lTabla = this.LTabla;
		location = new System.Drawing.Point(621, 9);
		lTabla.Location = location;
		this.LTabla.Name = "LTabla";
		System.Windows.Forms.Label lTabla2 = this.LTabla;
		size = new System.Drawing.Size(13, 13);
		lTabla2.Size = size;
		this.LTabla.TabIndex = 104;
		this.LTabla.Text = "?";
		this.LTabla.Visible = false;
		this.LCom.AutoSize = true;
		System.Windows.Forms.Label lCom = this.LCom;
		location = new System.Drawing.Point(108, 9);
		lCom.Location = location;
		this.LCom.Name = "LCom";
		System.Windows.Forms.Label lCom2 = this.LCom;
		size = new System.Drawing.Size(13, 13);
		lCom2.Size = size;
		this.LCom.TabIndex = 111;
		this.LCom.Text = "?";
		this.LCom.Visible = false;
		this._CHTodos.AutoSize = true;
		System.Windows.Forms.CheckBox cHTodos = this._CHTodos;
		location = new System.Drawing.Point(882, 306);
		cHTodos.Location = location;
		this._CHTodos.Name = "CHTodos";
		System.Windows.Forms.CheckBox cHTodos2 = this._CHTodos;
		size = new System.Drawing.Size(57, 17);
		cHTodos2.Size = size;
		this._CHTodos.TabIndex = 113;
		this._CHTodos.Text = "todos";
		this._CHTodos.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 559);
		this.ClientSize = size;
		this.Controls.Add(this.LCom);
		this.Controls.Add(this.LPaciente);
		this.Controls.Add(this.LCodigo);
		this.Controls.Add(this.LEstacion);
		this.Controls.Add(this.LUsuario);
		this.Controls.Add(this.LLinea);
		this.Controls.Add(this.LUnico);
		this.Controls.Add(this.LTabla);
		this.Controls.Add(this.GroupBox1);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Ordenes";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "[Registro de Atenciones]";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GBCondicion.ResumeLayout(false);
		this.GBCondicion.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVExamenes).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVTrazas).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void OperacionOrd_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			version = MyProject.Forms.Menu00_Base.LVersion.Text;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			version = MyProject.Forms.Menu00_Base.LVersionNeo.Text;
		}
		FijarColumnas();
		LeerCondiciones();
		LeerTrazas();
		LeerExamenes();
		if (Operators.CompareString(LCom.Text, "1", TextCompare: false) == 0)
		{
			BAgregar.Enabled = true;
		}
		else
		{
			BAgregar.Enabled = false;
		}
	}

	public void FijarColumnas()
	{
		DataGridView dGVTrazas = DGVTrazas;
		dGVTrazas.Columns.Clear();
		dGVTrazas.Columns.Add("Fecha", "Fecha");
		dGVTrazas.Columns[0].Width = 75;
		dGVTrazas.Columns.Add("Hora", "Hora");
		dGVTrazas.Columns[1].Width = 45;
		dGVTrazas.Columns.Add("Accion", "Accion");
		dGVTrazas.Columns[2].Width = 200;
		dGVTrazas.Columns.Add("Detalle", "Detalle");
		dGVTrazas.Columns[3].Width = 480;
		dGVTrazas.Columns.Add("Usuario", "Usuario");
		dGVTrazas.Columns[4].Width = 95;
		dGVTrazas.Columns.Add("Estacion", "PC");
		dGVTrazas.Columns[5].Width = 30;
		dGVTrazas.Columns.Add("version", "version");
		dGVTrazas.Columns[6].Width = 75;
		dGVTrazas.Columns.Add("", "");
		dGVTrazas.Columns[7].Width = 20;
		dGVTrazas.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVTrazas = null;
		DataGridView dGVExamenes = DGVExamenes;
		dGVExamenes.Columns.Clear();
		dGVExamenes.Columns.Add("linea", "#");
		dGVExamenes.Columns[0].Width = 25;
		dGVExamenes.Columns[0].ReadOnly = true;
		dGVExamenes.Columns.Add("Nombre", "Nombre");
		dGVExamenes.Columns[1].Width = 175;
		dGVExamenes.Columns[1].ReadOnly = true;
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "Marcar";
		dataGridViewCheckBoxColumn.HeaderText = "+";
		dGVExamenes.Columns.Add(dataGridViewCheckBoxColumn);
		dGVExamenes.Columns[2].Width = 20;
		dGVExamenes.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVExamenes.Columns.Add("", "");
		dGVExamenes.Columns[3].Width = 15;
		dGVExamenes.Columns[3].ReadOnly = true;
		dGVExamenes.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVExamenes = null;
	}

	public void LeerCondiciones()
	{
		CBMotivo.Items.Clear();
		CBMotivo.Items.Add("");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM condicionesL ORDER BY descripcion", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBMotivo.Items.Add(oleDbDataReader["descripcion"].ToString());
				}
			}
		}
	}

	public void LeerTrazas()
	{
		DGVTrazas.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM logsL" + LTabla.Text + " WHERE unico= " + LUnico.Text + " AND linea= " + LLinea.Text + " ORDER BY fecha, secuencia", oleDbConnection);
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
				string text = oleDbDataReader["fecha"].ToString();
				string text2 = "";
				if (text.Length > 10)
				{
					text2 = Strings.Mid(text, 9, 2) + ":" + Strings.Mid(text, 11, 2);
					text = Strings.Mid(text, 7, 2) + "." + Strings.Mid(text, 5, 2) + "." + Strings.Mid(text, 1, 4);
				}
				string text3 = oleDbDataReader["detalle"].ToString();
				if (Operators.CompareString(text3, "", TextCompare: false) == 0)
				{
					DGVTrazas.Rows.Add(text, text2, oleDbDataReader["accion"].ToString(), "", NombreDeUsuario(oleDbDataReader["usuario"].ToString()), oleDbDataReader["estacion"].ToString(), oleDbDataReader["version"].ToString());
					continue;
				}
				int length = text3.Length;
				int num = 1;
				while (true)
				{
					int num2 = num;
					int num3 = length;
					if (num2 > num3)
					{
						break;
					}
					if (num == 1)
					{
						DGVTrazas.Rows.Add(text, text2, oleDbDataReader["accion"].ToString(), Strings.Mid(text3, num, 70), NombreDeUsuario(oleDbDataReader["usuario"].ToString()), oleDbDataReader["estacion"].ToString(), oleDbDataReader["version"].ToString());
					}
					else
					{
						DGVTrazas.Rows.Add("", "", "", Strings.Mid(text3, num, 70), "", "", "");
					}
					num = checked(num + 70);
				}
			}
		}
	}

	public void LeerExamenes()
	{
		DGVExamenes.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT linea, examen FROM peticionesL" + LTabla.Text + " WHERE unico= " + LUnico.Text + " ORDER BY linea", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVExamenes.Rows.Add(oleDbDataReader["linea"].ToString(), Class4.NombreDe("P", oleDbDataReader["examen"].ToString(), "compacto"), false);
				}
			}
		}
	}

	private void BAgregar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBNota.Text, "", TextCompare: false) != 0)
		{
			string text = "INSERT INTO logsL" + LTabla.Text + " (fecha, hora, accion, detalle, unico, linea, usuario, estacion, version, secuencia) ";
			text = text + "VALUES ('" + Strings.Format(DateTime.Now.Year) + Strings.Format(DateTime.Now.Month, "00") + Strings.Format(DateTime.Now.Day, "00") + Strings.Format(DateTime.Now.Hour, "00") + Strings.Format(DateTime.Now.Minute, "00") + "' ,'', '";
			text = text + "Nota agregada', '" + TBNota.Text + "', " + Conversions.ToString(Conversions.ToInteger(LUnico.Text)) + ", " + Conversions.ToString(Conversions.ToInteger(LLinea.Text)) + ", '" + CodigoDeUsuario(LUsuario.Text) + "', '" + LEstacion.Text + "', '" + version + "', 1)";
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			TBNota.Text = "";
			LeerTrazas();
		}
	}

	private void BCambiarC_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBCondicion.Text, "", TextCompare: false) == 0 || MessageBox.Show("cambiar exámenes seleccionados a condición de " + CBMotivo.Text + "?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
		{
			return;
		}
		string text = "";
		if (Operators.CompareString(CBCondicion.Text, "Rechazado", TextCompare: false) == 0)
		{
			text = "estado= 'Rechazado', ";
		}
		text = "estado= '" + CBCondicion.Text + "', ";
		string text2 = "";
		string text3 = "";
		text2 = "Recepción de Muestra (múltiple)";
		text3 = CBMotivo.Text;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		string text4 = "INSERT INTO logsL" + LTabla.Text + " (fecha, hora, accion, detalle, unico, linea, usuario, estacion, version, secuencia) ";
		text4 = text4 + "VALUES ('" + DateTime.Now.Year + DateTime.Now.Month.ToString("00") + DateTime.Now.Day.ToString("00") + DateTime.Now.Hour.ToString("00") + DateTime.Now.Minute.ToString("00") + "' ,'', '";
		text4 = text4 + text2 + "', '" + text3 + "', " + Conversions.ToString(Conversions.ToInteger(LUnico.Text)) + ", " + Conversions.ToString(Conversions.ToInteger(LLinea.Text)) + ", '" + Class4.CodigoDeUsuario(LUsuario.Text) + "', '" + LEstacion.Text + "', '" + version + "', 1)";
		OleDbCommand oleDbCommand = new OleDbCommand(text4, oleDbConnection);
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		checked
		{
			int num = DGVExamenes.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectEqual(DGVExamenes.Rows[num2].Cells[2].Value, true, TextCompare: false))
				{
					text4 = Conversions.ToString(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE peticionesL" + LTabla.Text, " SET "), text), "condicion= '"), CBCondicion.Text), "' WHERE unico= "), Conversions.ToString(Conversions.ToInteger(LUnico.Text))), " AND linea= "), DGVExamenes.Rows[num2].Cells[0].Value));
					oleDbCommand = new OleDbCommand(text4, oleDbConnection);
					objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					text4 = "INSERT INTO logsL" + LTabla.Text + " (fecha, hora, accion, detalle, unico, linea, usuario, estacion, version, secuencia) ";
					text4 = text4 + "VALUES ('" + DateTime.Now.Year + DateTime.Now.Month.ToString("00") + DateTime.Now.Day.ToString("00") + DateTime.Now.Hour.ToString("00") + DateTime.Now.Minute.ToString("00") + "' ,'', '";
					text4 = Conversions.ToString(Operators.AddObject(text4, Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(text2 + "', '", text3), "', "), Conversions.ToString(Conversions.ToInteger(LUnico.Text))), ", "), DGVExamenes.Rows[num2].Cells[0].Value), ", '"), Class4.CodigoDeUsuario(LUsuario.Text)), "', '"), LEstacion.Text), "', '"), version), "', 1)")));
					oleDbCommand = new OleDbCommand(text4, oleDbConnection);
					objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				}
				num2++;
			}
			string sInsert = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00");
			string sDest = Fh3dDe(LTabla.Text, Conversions.ToInteger(LUnico.Text));
			StringType.MidStmtStr(ref sDest, 17, 12, sInsert);
			text4 = "UPDATE ordenesL" + LTabla.Text + " SET fh3d= '" + sDest + "' WHERE unico= " + Conversions.ToString(Conversions.ToInteger(LUnico.Text));
			oleDbCommand = new OleDbCommand(text4, oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerTrazas();
		}
	}

	private void BImprimir_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				int num = 55;
				PdfDocument pdfDocument = new PdfDocument();
				PdfPage page = pdfDocument.AddPage();
				XGraphics xGraphics = XGraphics.FromPdfPage(page);
				XFontStyle style = XFontStyle.Regular;
				XFontStyle style2 = XFontStyle.Bold;
				XFontStyle style3 = XFontStyle.Italic;
				XFont font = new XFont("Verdana", 10.0, style);
				XFont xFont = new XFont("Verdana", 8.0, style);
				XFont font2 = new XFont("Verdana", 8.0, style3);
				XFont font3 = new XFont("Verdana", 9.0, style);
				XFont xFont2 = new XFont("Verdana", 9.0, style2);
				XFont xFont3 = new XFont("Verdana", 9.0, style3);
				XPen pen = new XPen(XColors.Black, 0.5);
				int num2 = 10;
				int num3 = 20;
				string s = "Historial de " + LExamen.Text;
				XSolidBrush black = XBrushes.Black;
				XPoint point = new XPoint(num2 + 270, num3);
				xGraphics.DrawString(s, font, black, point, XStringFormat.TopCenter);
				xGraphics.DrawLine(pen, num2, num3 + 15, num2 + 570, num3 + 15);
				num3 += 25;
				XSolidBrush black2 = XBrushes.Black;
				point = new XPoint(num2 + 10, num3);
				xGraphics.DrawString("Fecha", font2, black2, point, XStringFormat.TopLeft);
				XSolidBrush black3 = XBrushes.Black;
				point = new XPoint(num2 + 75, num3);
				xGraphics.DrawString("Hora", font2, black3, point, XStringFormat.TopLeft);
				XSolidBrush black4 = XBrushes.Black;
				point = new XPoint(num2 + 120, num3);
				xGraphics.DrawString("Acción", font2, black4, point, XStringFormat.TopLeft);
				XSolidBrush black5 = XBrushes.Black;
				point = new XPoint(num2 + 400, num3);
				xGraphics.DrawString("Usuario", font2, black5, point, XStringFormat.TopLeft);
				XSolidBrush black6 = XBrushes.Black;
				point = new XPoint(num2 + 525, num3);
				xGraphics.DrawString("Estación", font2, black6, point, XStringFormat.TopLeft);
				xGraphics.DrawLine(pen, num2, num3 + 15, num2 + 570, num3 + 15);
				num3 += 15;
				int num4 = DGVTrazas.Rows.Count - 1;
				int num5 = 0;
				while (true)
				{
					int num6 = num5;
					int num7 = num4;
					if (num6 > num7)
					{
						break;
					}
					string s2 = Conversions.ToString(DGVTrazas.Rows[num5].Cells[0].Value);
					XSolidBrush black7 = XBrushes.Black;
					point = new XPoint(num2 + 10, num3);
					xGraphics.DrawString(s2, font3, black7, point, XStringFormat.TopLeft);
					string s3 = Conversions.ToString(DGVTrazas.Rows[num5].Cells[1].Value);
					XSolidBrush black8 = XBrushes.Black;
					point = new XPoint(num2 + 75, num3);
					xGraphics.DrawString(s3, font3, black8, point, XStringFormat.TopLeft);
					string s4 = Conversions.ToString(DGVTrazas.Rows[num5].Cells[2].Value);
					XSolidBrush black9 = XBrushes.Black;
					point = new XPoint(num2 + 120, num3);
					xGraphics.DrawString(s4, font3, black9, point, XStringFormat.TopLeft);
					string s5 = Conversions.ToString(DGVTrazas.Rows[num5].Cells[4].Value);
					XSolidBrush black10 = XBrushes.Black;
					point = new XPoint(num2 + 400, num3);
					xGraphics.DrawString(s5, font3, black10, point, XStringFormat.TopLeft);
					string s6 = Conversions.ToString(DGVTrazas.Rows[num5].Cells[5].Value);
					XSolidBrush black11 = XBrushes.Black;
					point = new XPoint(num2 + 550, num3);
					xGraphics.DrawString(s6, font3, black11, point, XStringFormat.TopLeft);
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectNotEqual(DGVTrazas.Rows[num5].Cells[0].Value, "", TextCompare: false), Operators.CompareObjectNotEqual(DGVTrazas.Rows[num5].Cells[3].Value, "", TextCompare: false))))
					{
						XSolidBrush black12 = XBrushes.Black;
						point = new XPoint(num2 + 75, num3 + 15);
						xGraphics.DrawString("Detalle:", font3, black12, point, XStringFormat.TopLeft);
					}
					num3 += 15;
					string s7 = Conversions.ToString(DGVTrazas.Rows[num5].Cells[3].Value);
					XSolidBrush black13 = XBrushes.Black;
					point = new XPoint(num2 + 120, num3);
					xGraphics.DrawString(s7, font3, black13, point, XStringFormat.TopLeft);
					xGraphics.DrawLine(pen, num2, num3 + 15, num2 + 570, num3 + 15);
					num3 += 15;
					num5++;
				}
				string text = "reporte.pdf";
				pdfDocument.Save(text);
				Process.Start(text);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Imprimir Reporte", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void CHTodos_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			int num = DGVExamenes.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					if (CHTodos.Checked)
					{
						DGVExamenes.Rows[num2].Cells[2].Value = true;
					}
					else
					{
						DGVExamenes.Rows[num2].Cells[2].Value = false;
					}
					num2++;
					continue;
				}
				break;
			}
		}
	}

	public string NombreDeUsuario(string usuario)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM usuariosL WHERE codigo= '" + usuario + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["nombre"].ToString();
			}
			return usuario;
		}
	}

	public string CodigoDeUsuario(string usuario)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM usuariosL WHERE nombre= '" + usuario + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["codigo"].ToString();
			}
			return string.Empty;
		}
	}

	public string Fh3dDe(string tabla, int unico)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT fh3d FROM ordenesL" + tabla + " WHERE unico= " + Conversions.ToString(unico), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["fh3d"].ToString();
			}
			return string.Empty;
		}
	}
}
