using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_ArchivosWeb : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GBSeleccionR")]
	private GroupBox _GBSeleccionR;

	[AccessedThroughProperty("TBOrden")]
	private TextBox _TBOrden;

	[AccessedThroughProperty("LRango")]
	private Label _LRango;

	[AccessedThroughProperty("DTPFecha")]
	private DateTimePicker _DTPFecha;

	[AccessedThroughProperty("TBRut")]
	private TextBox _TBRut;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	[AccessedThroughProperty("RBFecha")]
	private RadioButton _RBFecha;

	[AccessedThroughProperty("RBRut")]
	private RadioButton _RBRut;

	[AccessedThroughProperty("RBNombre")]
	private RadioButton _RBNombre;

	[AccessedThroughProperty("DGVArchivos")]
	private DataGridView _DGVArchivos;

	[AccessedThroughProperty("BEliminar")]
	private Button _BEliminar;

	[AccessedThroughProperty("CHTodos")]
	private CheckBox _CHTodos;

	[AccessedThroughProperty("BBuscar")]
	private Button _BBuscar;

	[AccessedThroughProperty("TBIpFtp")]
	private TextBox _TBIpFtp;

	[AccessedThroughProperty("TBSubDominioFtp")]
	private TextBox _TBSubDominioFtp;

	[AccessedThroughProperty("TBUsuarioFtp")]
	private TextBox _TBUsuarioFtp;

	[AccessedThroughProperty("TBClaveFtp")]
	private TextBox _TBClaveFtp;

	[AccessedThroughProperty("TBSubcMM")]
	private TextBox _TBSubcMM;

	[AccessedThroughProperty("GBOrigen")]
	private GroupBox _GBOrigen;

	[AccessedThroughProperty("RBSeparada")]
	private RadioButton _RBSeparada;

	[AccessedThroughProperty("RBRaiz")]
	private RadioButton _RBRaiz;

	[AccessedThroughProperty("TBWGrupo")]
	private TextBox _TBWGrupo;

	[AccessedThroughProperty("TBncorrel")]
	private TextBox _TBncorrel;

	private string servidorlab;

	private string dir;

	private string user;

	private string pass;

	internal virtual GroupBox GBSeleccionR
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBSeleccionR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBSeleccionR = value;
		}
	}

	internal virtual TextBox TBOrden
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBOrden;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBOrden = value;
		}
	}

	internal virtual Label LRango
	{
		[DebuggerNonUserCode]
		get
		{
			return _LRango;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LRango = value;
		}
	}

	internal virtual DateTimePicker DTPFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFecha = value;
		}
	}

	internal virtual TextBox TBRut
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBRut;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBRut = value;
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
			_TBNombre = value;
		}
	}

	internal virtual RadioButton RBFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBFecha = value;
		}
	}

	internal virtual RadioButton RBRut
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBRut;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBRut = value;
		}
	}

	internal virtual RadioButton RBNombre
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBNombre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBNombre = value;
		}
	}

	internal virtual DataGridView DGVArchivos
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVArchivos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVArchivos != null)
			{
				_DGVArchivos.CellBeginEdit -= DGVArchivos_CellBeginEdit;
			}
			_DGVArchivos = value;
			if (_DGVArchivos != null)
			{
				_DGVArchivos.CellBeginEdit += DGVArchivos_CellBeginEdit;
			}
		}
	}

	internal virtual Button BEliminar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminar != null)
			{
				_BEliminar.Click -= BEliminar_Click;
			}
			_BEliminar = value;
			if (_BEliminar != null)
			{
				_BEliminar.Click += BEliminar_Click;
			}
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

	internal virtual Button BBuscar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBuscar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBuscar != null)
			{
				_BBuscar.Click -= BBuscar_Click;
			}
			_BBuscar = value;
			if (_BBuscar != null)
			{
				_BBuscar.Click += BBuscar_Click;
			}
		}
	}

	internal virtual TextBox TBIpFtp
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIpFtp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIpFtp = value;
		}
	}

	internal virtual TextBox TBSubDominioFtp
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSubDominioFtp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSubDominioFtp = value;
		}
	}

	internal virtual TextBox TBUsuarioFtp
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUsuarioFtp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUsuarioFtp = value;
		}
	}

	internal virtual TextBox TBClaveFtp
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBClaveFtp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBClaveFtp = value;
		}
	}

	internal virtual TextBox TBSubcMM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSubcMM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSubcMM = value;
		}
	}

	internal virtual GroupBox GBOrigen
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBOrigen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBOrigen = value;
		}
	}

	internal virtual RadioButton RBSeparada
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBSeparada;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBSeparada = value;
		}
	}

	internal virtual RadioButton RBRaiz
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBRaiz;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBRaiz = value;
		}
	}

	internal virtual TextBox TBWGrupo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBWGrupo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBWGrupo = value;
		}
	}

	internal virtual TextBox TBncorrel
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBncorrel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBncorrel = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_ArchivosWeb()
	{
		Load += OperacionOrd_Load;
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
		this.GBSeleccionR = new System.Windows.Forms.GroupBox();
		this.TBRut = new System.Windows.Forms.TextBox();
		this.TBNombre = new System.Windows.Forms.TextBox();
		this.RBFecha = new System.Windows.Forms.RadioButton();
		this.RBRut = new System.Windows.Forms.RadioButton();
		this.RBNombre = new System.Windows.Forms.RadioButton();
		this.TBOrden = new System.Windows.Forms.TextBox();
		this.LRango = new System.Windows.Forms.Label();
		this.DTPFecha = new System.Windows.Forms.DateTimePicker();
		this._DGVArchivos = new System.Windows.Forms.DataGridView();
		this._DGVArchivos.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVArchivos_CellBeginEdit);
		this._BEliminar = new System.Windows.Forms.Button();
		this._BEliminar.Click += new System.EventHandler(this.BEliminar_Click);
		this._CHTodos = new System.Windows.Forms.CheckBox();
		this._CHTodos.CheckedChanged += new System.EventHandler(this.CHTodos_CheckedChanged);
		this._BBuscar = new System.Windows.Forms.Button();
		this._BBuscar.Click += new System.EventHandler(this.BBuscar_Click);
		this.TBIpFtp = new System.Windows.Forms.TextBox();
		this.TBSubDominioFtp = new System.Windows.Forms.TextBox();
		this.TBUsuarioFtp = new System.Windows.Forms.TextBox();
		this.TBClaveFtp = new System.Windows.Forms.TextBox();
		this.TBSubcMM = new System.Windows.Forms.TextBox();
		this.GBOrigen = new System.Windows.Forms.GroupBox();
		this.RBSeparada = new System.Windows.Forms.RadioButton();
		this.RBRaiz = new System.Windows.Forms.RadioButton();
		this.TBWGrupo = new System.Windows.Forms.TextBox();
		this.TBncorrel = new System.Windows.Forms.TextBox();
		this.GBSeleccionR.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVArchivos).BeginInit();
		this.GBOrigen.SuspendLayout();
		this.SuspendLayout();
		this.GBSeleccionR.BackColor = System.Drawing.Color.Transparent;
		this.GBSeleccionR.Controls.Add(this.TBRut);
		this.GBSeleccionR.Controls.Add(this.TBNombre);
		this.GBSeleccionR.Controls.Add(this.RBFecha);
		this.GBSeleccionR.Controls.Add(this.RBRut);
		this.GBSeleccionR.Controls.Add(this.RBNombre);
		this.GBSeleccionR.Controls.Add(this.TBOrden);
		this.GBSeleccionR.Controls.Add(this.LRango);
		this.GBSeleccionR.Controls.Add(this.DTPFecha);
		System.Windows.Forms.GroupBox gBSeleccionR = this.GBSeleccionR;
		System.Drawing.Point location = new System.Drawing.Point(87, 8);
		gBSeleccionR.Location = location;
		this.GBSeleccionR.Name = "GBSeleccionR";
		System.Windows.Forms.GroupBox gBSeleccionR2 = this.GBSeleccionR;
		System.Drawing.Size size = new System.Drawing.Size(311, 159);
		gBSeleccionR2.Size = size;
		this.GBSeleccionR.TabIndex = 224;
		this.GBSeleccionR.TabStop = false;
		this.GBSeleccionR.Text = "Selección";
		this.TBRut.BackColor = System.Drawing.SystemColors.Control;
		this.TBRut.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBRut.Enabled = false;
		this.TBRut.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBRut = this.TBRut;
		location = new System.Drawing.Point(37, 122);
		tBRut.Location = location;
		this.TBRut.MaxLength = 15;
		this.TBRut.Name = "TBRut";
		System.Windows.Forms.TextBox tBRut2 = this.TBRut;
		size = new System.Drawing.Size(124, 23);
		tBRut2.Size = size;
		this.TBRut.TabIndex = 61;
		this.TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombre.Enabled = false;
		this.TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		location = new System.Drawing.Point(37, 78);
		tBNombre.Location = location;
		this.TBNombre.MaxLength = 50;
		this.TBNombre.Name = "TBNombre";
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		size = new System.Drawing.Size(246, 23);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 60;
		this.RBFecha.AutoSize = true;
		this.RBFecha.Checked = true;
		System.Windows.Forms.RadioButton rBFecha = this.RBFecha;
		location = new System.Drawing.Point(17, 16);
		rBFecha.Location = location;
		this.RBFecha.Name = "RBFecha";
		System.Windows.Forms.RadioButton rBFecha2 = this.RBFecha;
		size = new System.Drawing.Size(124, 17);
		rBFecha2.Size = size;
		this.RBFecha.TabIndex = 59;
		this.RBFecha.TabStop = true;
		this.RBFecha.Text = "Fecha de Ingreso";
		this.RBFecha.UseVisualStyleBackColor = true;
		this.RBRut.AutoSize = true;
		this.RBRut.Enabled = false;
		System.Windows.Forms.RadioButton rBRut = this.RBRut;
		location = new System.Drawing.Point(17, 103);
		rBRut.Location = location;
		this.RBRut.Name = "RBRut";
		System.Windows.Forms.RadioButton rBRut2 = this.RBRut;
		size = new System.Drawing.Size(65, 17);
		rBRut2.Size = size;
		this.RBRut.TabIndex = 58;
		this.RBRut.Text = "Cédula";
		this.RBRut.UseVisualStyleBackColor = true;
		this.RBNombre.AutoSize = true;
		this.RBNombre.Enabled = false;
		System.Windows.Forms.RadioButton rBNombre = this.RBNombre;
		location = new System.Drawing.Point(17, 60);
		rBNombre.Location = location;
		this.RBNombre.Name = "RBNombre";
		System.Windows.Forms.RadioButton rBNombre2 = this.RBNombre;
		size = new System.Drawing.Size(70, 17);
		rBNombre2.Size = size;
		this.RBNombre.TabIndex = 57;
		this.RBNombre.Text = "Nombre";
		this.RBNombre.UseVisualStyleBackColor = true;
		this.TBOrden.BackColor = System.Drawing.SystemColors.Control;
		this.TBOrden.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBOrden.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBOrden = this.TBOrden;
		location = new System.Drawing.Point(193, 35);
		tBOrden.Location = location;
		this.TBOrden.MaxLength = 8;
		this.TBOrden.Name = "TBOrden";
		System.Windows.Forms.TextBox tBOrden2 = this.TBOrden;
		size = new System.Drawing.Size(90, 23);
		tBOrden2.Size = size;
		this.TBOrden.TabIndex = 56;
		this.TBOrden.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.LRango.AutoSize = true;
		System.Windows.Forms.Label lRango = this.LRango;
		location = new System.Drawing.Point(183, 18);
		lRango.Location = location;
		this.LRango.Name = "LRango";
		System.Windows.Forms.Label lRango2 = this.LRango;
		size = new System.Drawing.Size(109, 13);
		lRango2.Size = size;
		this.LRango.TabIndex = 54;
		this.LRango.Text = "Número de Orden";
		this.DTPFecha.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFecha = this.DTPFecha;
		location = new System.Drawing.Point(37, 35);
		dTPFecha.Location = location;
		this.DTPFecha.Name = "DTPFecha";
		System.Windows.Forms.DateTimePicker dTPFecha2 = this.DTPFecha;
		size = new System.Drawing.Size(124, 23);
		dTPFecha2.Size = size;
		this.DTPFecha.TabIndex = 52;
		this._DGVArchivos.AllowUserToAddRows = false;
		this._DGVArchivos.AllowUserToDeleteRows = false;
		this._DGVArchivos.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVArchivos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVArchivos = this._DGVArchivos;
		location = new System.Drawing.Point(25, 175);
		dGVArchivos.Location = location;
		this._DGVArchivos.Name = "DGVArchivos";
		this._DGVArchivos.RowHeadersWidth = 24;
		this._DGVArchivos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVArchivos2 = this._DGVArchivos;
		size = new System.Drawing.Size(691, 353);
		dGVArchivos2.Size = size;
		this._DGVArchivos.TabIndex = 225;
		this._BEliminar.BackColor = System.Drawing.Color.Azure;
		System.Windows.Forms.Button bEliminar = this._BEliminar;
		location = new System.Drawing.Point(414, 534);
		bEliminar.Location = location;
		this._BEliminar.Name = "BEliminar";
		System.Windows.Forms.Button bEliminar2 = this._BEliminar;
		size = new System.Drawing.Size(80, 24);
		bEliminar2.Size = size;
		this._BEliminar.TabIndex = 226;
		this._BEliminar.Text = "Eliminar";
		this._BEliminar.UseVisualStyleBackColor = false;
		this._CHTodos.AutoSize = true;
		this._CHTodos.BackColor = System.Drawing.Color.Transparent;
		this._CHTodos.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._CHTodos.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox cHTodos = this._CHTodos;
		location = new System.Drawing.Point(639, 150);
		cHTodos.Location = location;
		this._CHTodos.Name = "CHTodos";
		System.Windows.Forms.CheckBox cHTodos2 = this._CHTodos;
		size = new System.Drawing.Size(53, 17);
		cHTodos2.Size = size;
		this._CHTodos.TabIndex = 227;
		this._CHTodos.Text = "todos";
		this._CHTodos.UseVisualStyleBackColor = false;
		this._BBuscar.BackColor = System.Drawing.Color.Honeydew;
		this._BBuscar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bBuscar = this._BBuscar;
		location = new System.Drawing.Point(414, 143);
		bBuscar.Location = location;
		this._BBuscar.Name = "BBuscar";
		System.Windows.Forms.Button bBuscar2 = this._BBuscar;
		size = new System.Drawing.Size(76, 24);
		bBuscar2.Size = size;
		this._BBuscar.TabIndex = 228;
		this._BBuscar.Text = "Buscar";
		this._BBuscar.UseVisualStyleBackColor = false;
		System.Windows.Forms.TextBox tBIpFtp = this.TBIpFtp;
		location = new System.Drawing.Point(675, 0);
		tBIpFtp.Location = location;
		this.TBIpFtp.Name = "TBIpFtp";
		System.Windows.Forms.TextBox tBIpFtp2 = this.TBIpFtp;
		size = new System.Drawing.Size(66, 21);
		tBIpFtp2.Size = size;
		this.TBIpFtp.TabIndex = 229;
		this.TBIpFtp.Visible = false;
		System.Windows.Forms.TextBox tBSubDominioFtp = this.TBSubDominioFtp;
		location = new System.Drawing.Point(675, 20);
		tBSubDominioFtp.Location = location;
		this.TBSubDominioFtp.Name = "TBSubDominioFtp";
		System.Windows.Forms.TextBox tBSubDominioFtp2 = this.TBSubDominioFtp;
		size = new System.Drawing.Size(66, 21);
		tBSubDominioFtp2.Size = size;
		this.TBSubDominioFtp.TabIndex = 230;
		this.TBSubDominioFtp.Visible = false;
		System.Windows.Forms.TextBox tBUsuarioFtp = this.TBUsuarioFtp;
		location = new System.Drawing.Point(675, 40);
		tBUsuarioFtp.Location = location;
		this.TBUsuarioFtp.Name = "TBUsuarioFtp";
		System.Windows.Forms.TextBox tBUsuarioFtp2 = this.TBUsuarioFtp;
		size = new System.Drawing.Size(66, 21);
		tBUsuarioFtp2.Size = size;
		this.TBUsuarioFtp.TabIndex = 231;
		this.TBUsuarioFtp.Visible = false;
		System.Windows.Forms.TextBox tBClaveFtp = this.TBClaveFtp;
		location = new System.Drawing.Point(675, 60);
		tBClaveFtp.Location = location;
		this.TBClaveFtp.Name = "TBClaveFtp";
		System.Windows.Forms.TextBox tBClaveFtp2 = this.TBClaveFtp;
		size = new System.Drawing.Size(66, 21);
		tBClaveFtp2.Size = size;
		this.TBClaveFtp.TabIndex = 232;
		this.TBClaveFtp.Visible = false;
		System.Windows.Forms.TextBox tBSubcMM = this.TBSubcMM;
		location = new System.Drawing.Point(675, 84);
		tBSubcMM.Location = location;
		this.TBSubcMM.Name = "TBSubcMM";
		System.Windows.Forms.TextBox tBSubcMM2 = this.TBSubcMM;
		size = new System.Drawing.Size(66, 21);
		tBSubcMM2.Size = size;
		this.TBSubcMM.TabIndex = 233;
		this.TBSubcMM.Visible = false;
		this.GBOrigen.BackColor = System.Drawing.Color.Transparent;
		this.GBOrigen.Controls.Add(this.RBSeparada);
		this.GBOrigen.Controls.Add(this.RBRaiz);
		System.Windows.Forms.GroupBox gBOrigen = this.GBOrigen;
		location = new System.Drawing.Point(415, 9);
		gBOrigen.Location = location;
		this.GBOrigen.Name = "GBOrigen";
		System.Windows.Forms.GroupBox gBOrigen2 = this.GBOrigen;
		size = new System.Drawing.Size(158, 62);
		gBOrigen2.Size = size;
		this.GBOrigen.TabIndex = 234;
		this.GBOrigen.TabStop = false;
		this.GBOrigen.Text = "Origen";
		this.GBOrigen.Visible = false;
		this.RBSeparada.AutoSize = true;
		System.Windows.Forms.RadioButton rBSeparada = this.RBSeparada;
		location = new System.Drawing.Point(20, 36);
		rBSeparada.Location = location;
		this.RBSeparada.Name = "RBSeparada";
		System.Windows.Forms.RadioButton rBSeparada2 = this.RBSeparada;
		size = new System.Drawing.Size(125, 17);
		rBSeparada2.Size = size;
		this.RBSeparada.TabIndex = 60;
		this.RBSeparada.Text = "carpeta separada";
		this.RBSeparada.UseVisualStyleBackColor = true;
		this.RBRaiz.AutoSize = true;
		this.RBRaiz.Checked = true;
		System.Windows.Forms.RadioButton rBRaiz = this.RBRaiz;
		location = new System.Drawing.Point(20, 17);
		rBRaiz.Location = location;
		this.RBRaiz.Name = "RBRaiz";
		System.Windows.Forms.RadioButton rBRaiz2 = this.RBRaiz;
		size = new System.Drawing.Size(93, 17);
		rBRaiz2.Size = size;
		this.RBRaiz.TabIndex = 59;
		this.RBRaiz.TabStop = true;
		this.RBRaiz.Text = "carpeta raíz";
		this.RBRaiz.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBWGrupo = this.TBWGrupo;
		location = new System.Drawing.Point(675, 103);
		tBWGrupo.Location = location;
		this.TBWGrupo.Name = "TBWGrupo";
		System.Windows.Forms.TextBox tBWGrupo2 = this.TBWGrupo;
		size = new System.Drawing.Size(66, 21);
		tBWGrupo2.Size = size;
		this.TBWGrupo.TabIndex = 235;
		this.TBWGrupo.Visible = false;
		System.Windows.Forms.TextBox tBncorrel = this.TBncorrel;
		location = new System.Drawing.Point(675, 123);
		tBncorrel.Location = location;
		this.TBncorrel.Name = "TBncorrel";
		System.Windows.Forms.TextBox tBncorrel2 = this.TBncorrel;
		size = new System.Drawing.Size(66, 21);
		tBncorrel2.Size = size;
		this.TBncorrel.TabIndex = 236;
		this.TBncorrel.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(742, 566);
		this.ClientSize = size;
		this.Controls.Add(this.TBncorrel);
		this.Controls.Add(this.TBWGrupo);
		this.Controls.Add(this.GBOrigen);
		this.Controls.Add(this.TBSubcMM);
		this.Controls.Add(this.TBClaveFtp);
		this.Controls.Add(this.TBUsuarioFtp);
		this.Controls.Add(this.TBSubDominioFtp);
		this.Controls.Add(this.TBIpFtp);
		this.Controls.Add(this._BBuscar);
		this.Controls.Add(this._CHTodos);
		this.Controls.Add(this._BEliminar);
		this.Controls.Add(this._DGVArchivos);
		this.Controls.Add(this.GBSeleccionR);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_ArchivosWeb";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Archivos en Servidor Remoto";
		this.GBSeleccionR.ResumeLayout(false);
		this.GBSeleccionR.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVArchivos).EndInit();
		this.GBOrigen.ResumeLayout(false);
		this.GBOrigen.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void OperacionOrd_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		if ((Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0) & servidorlab.Contains("10.10.1.31"))
		{
			GBOrigen.Visible = true;
		}
		else
		{
			GBOrigen.Visible = false;
		}
		FijarColumnas();
	}

	public void FijarColumnas()
	{
		DataGridView dGVArchivos = DGVArchivos;
		dGVArchivos.Columns.Clear();
		dGVArchivos.Columns.Add("Archivo", "Archivo");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "Eliminar";
		dataGridViewCheckBoxColumn.HeaderText = "-";
		dGVArchivos.Columns.Add(dataGridViewCheckBoxColumn);
		dGVArchivos.Columns.Add("", "");
		dGVArchivos.Columns[0].Width = 625;
		dGVArchivos.Columns[1].Width = 25;
		dGVArchivos.Columns[2].Width = 18;
		dGVArchivos.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVArchivos = null;
	}

	public void Buscar()
	{
		checked
		{
			try
			{
				string text = default;
				if (RBRaiz.Checked)
				{
					text = "";
				}
				if (RBSeparada.Checked)
				{
					text = TBWGrupo.Text + "/";
				}
				string text2 = ((Operators.CompareString(TBSubcMM.Text, "1", TextCompare: false) != 0) ? "" : ("20" + (DTPFecha.Value.Year - 2000).ToString("00") + DTPFecha.Value.Month.ToString("00") + "/"));
				if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
				{
					if (Operators.CompareString(TBSubDominioFtp.Text, "", TextCompare: false) == 0)
					{
						dir = "ftp://" + TBIpFtp.Text + "/informes/" + text2;
						user = TBUsuarioFtp.Text;
						pass = TBClaveFtp.Text;
					}
					else
					{
						dir = "ftp://" + TBIpFtp.Text + "/" + TBSubDominioFtp.Text + "/informes/" + text2;
						user = TBUsuarioFtp.Text;
						pass = TBClaveFtp.Text;
					}
				}
				if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
				{
					if (Operators.CompareString(TBSubDominioFtp.Text, "", TextCompare: false) == 0)
					{
						dir = "ftp://" + TBIpFtp.Text + "/" + text + "informes/" + text2;
						user = TBUsuarioFtp.Text;
						pass = TBClaveFtp.Text;
					}
					else
					{
						dir = "ftp://" + TBIpFtp.Text + "/" + TBSubDominioFtp.Text + "/informes/" + text2;
						user = TBUsuarioFtp.Text;
						pass = TBClaveFtp.Text;
					}
				}
				string right = TBOrden.Text;
				string right2 = DTPFecha.Value.Day.ToString("00") + DTPFecha.Value.Month.ToString("00") + (DTPFecha.Value.Year - 2000).ToString("00");
				if ((Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0) & servidorlab.Contains("10.10.1.31"))
				{
					right2 = DTPFecha.Value.Day.ToString("00") + "-" + DTPFecha.Value.Month.ToString("00") + "-" + (DTPFecha.Value.Year - 2000).ToString("00");
				}
				DGVArchivos.Rows.Clear();
				FtpWebRequest ftpWebRequest = (FtpWebRequest)WebRequest.Create(dir);
				NetworkCredential credentials = new NetworkCredential(user, pass);
				ftpWebRequest.Credentials = credentials;
				ftpWebRequest.Method = "LIST";
				ftpWebRequest.Method = "NLST";
				StreamReader streamReader = new StreamReader(ftpWebRequest.GetResponse().GetResponseStream());
				string text3 = " ";
				while (text3 != null)
				{
					text3 = streamReader.ReadLine();
					if (text3 == null || !(text3.Contains("_") & (text3.Length > 15)))
					{
						continue;
					}
					string[] array = text3.Split('_');
					if (RBFecha.Checked)
					{
						if (Operators.CompareString(TBOrden.Text, "", TextCompare: false) == 0)
						{
							if ((Operators.CompareString(array[4], right2, TextCompare: false) == 0) | (Operators.CompareString(array[5], right2, TextCompare: false) == 0))
							{
								DGVArchivos.Rows.Add(text3, false);
							}
						}
						else if (((Operators.CompareString(array[4], right2, TextCompare: false) == 0) & (Operators.CompareString(array[5], right, TextCompare: false) == 0)) | ((Operators.CompareString(array[5], right2, TextCompare: false) == 0) & (Operators.CompareString(array[6], right, TextCompare: false) == 0)))
						{
							DGVArchivos.Rows.Add(text3, false);
						}
					}
					if (RBNombre.Checked && array[1].Contains(TBNombre.Text))
					{
						DGVArchivos.Rows.Add(text3, false);
					}
					if (RBRut.Checked && Operators.CompareString(array[2], TBRut.Text, TextCompare: false) == 0)
					{
						DGVArchivos.Rows.Add(text3, false);
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Interrupción al buscar archivos", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BBuscar_Click(object sender, EventArgs e)
	{
		BBuscar.Enabled = false;
		Buscar();
		BBuscar.Enabled = true;
	}

	private void BEliminar_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("eliminar archivos seleccionados?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
		{
			return;
		}
		BEliminar.Enabled = false;
		checked
		{
			try
			{
				int num = DGVArchivos.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DGVArchivos.Rows[num2].Cells[1].Value, true, TextCompare: false))
					{
						string text = Conversions.ToString(DGVArchivos.Rows[num2].Cells[0].Value);
						FtpWebRequest ftpWebRequest = (FtpWebRequest)WebRequest.Create(dir + "/" + text);
						NetworkCredential credentials = new NetworkCredential(user, pass);
						ftpWebRequest.Credentials = credentials;
						ftpWebRequest.Method = "DELE";
						ftpWebRequest.Method = "DELE";
						FtpWebResponse ftpWebResponse = (FtpWebResponse)ftpWebRequest.GetResponse();
						ftpWebResponse.Close();
						string[] array = text.Split('_');
						string value;
						int num5;
						if (Information.IsDate(array[4]))
						{
							value = "20" + Strings.Mid(array[4], 7, 2) + Strings.Mid(array[4], 7);
							num5 = Conversions.ToInteger(array[5]);
						}
						else
						{
							value = Strings.Mid(array[5], 6) + "20" + Strings.Mid(array[5], 7);
							num5 = Conversions.ToInteger(array[6]);
						}
						string text2 = "";
						int num6 = 0;
						OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE fabsoluta= " + Conversions.ToString(Conversions.ToInteger(value)) + " AND " + TBncorrel.Text + "= " + Conversions.ToString(num5), oleDbConnection);
						using (oleDbConnection)
						{
							oleDbConnection.Open();
							OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
							if (oleDbDataReader.HasRows)
							{
								oleDbDataReader.Read();
								text2 = oleDbDataReader["tabla"].ToString();
								num6 = Conversions.ToInteger(oleDbDataReader["unico"]);
							}
						}
						if (Versioned.IsNumeric(text2) & (num6 > 0))
						{
							OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
							string cmdText = "UPDATE peticionesL" + text2 + " SET transmitido= 0 WHERE unico= " + Conversions.ToString(num6);
							OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
							oleDbConnection2.Open();
							object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
							oleDbConnection2.Close();
						}
					}
					num2++;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Interrupción al eliminar archivos!", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
			BEliminar.Enabled = true;
			Buscar();
		}
	}

	private void DGVArchivos_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex == 0)
		{
			e.Cancel = true;
		}
	}

	private void CHTodos_CheckedChanged(object sender, EventArgs e)
	{
		if (DGVArchivos.Rows.Count == 0)
		{
			return;
		}
		checked
		{
			int num = DGVArchivos.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					if (CHTodos.Checked)
					{
						DGVArchivos.Rows[num2].Cells[1].Value = true;
					}
					else
					{
						DGVArchivos.Rows[num2].Cells[1].Value = false;
					}
					num2++;
					continue;
				}
				break;
			}
		}
	}
}
