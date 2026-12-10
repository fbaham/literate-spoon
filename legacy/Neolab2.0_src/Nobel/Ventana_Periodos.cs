using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_Periodos : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("CBMes")]
	private ComboBox _CBMes;

	[AccessedThroughProperty("GBMensual")]
	private GroupBox _GBMensual;

	[AccessedThroughProperty("TBAa")]
	private TextBox _TBAa;

	[AccessedThroughProperty("LAa")]
	private Label _LAa;

	[AccessedThroughProperty("LMm")]
	private Label _LMm;

	[AccessedThroughProperty("BMenos")]
	private Button _BMenos;

	[AccessedThroughProperty("BMas")]
	private Button _BMas;

	[AccessedThroughProperty("BSeleccionar")]
	private Button _BSeleccionar;

	[AccessedThroughProperty("TBPeriodo")]
	private TextBox _TBPeriodo;

	[AccessedThroughProperty("TBAlcance")]
	private TextBox _TBAlcance;

	internal virtual ComboBox CBMes
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBMes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBMes = value;
		}
	}

	internal virtual GroupBox GBMensual
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBMensual;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBMensual = value;
		}
	}

	internal virtual TextBox TBAa
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAa;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAa = value;
		}
	}

	internal virtual Label LAa
	{
		[DebuggerNonUserCode]
		get
		{
			return _LAa;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LAa = value;
		}
	}

	internal virtual Label LMm
	{
		[DebuggerNonUserCode]
		get
		{
			return _LMm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LMm = value;
		}
	}

	internal virtual Button BMenos
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMenos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMenos != null)
			{
				_BMenos.Click -= BMenos_Click;
			}
			_BMenos = value;
			if (_BMenos != null)
			{
				_BMenos.Click += BMenos_Click;
			}
		}
	}

	internal virtual Button BMas
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMas != null)
			{
				_BMas.Click -= BMas_Click;
			}
			_BMas = value;
			if (_BMas != null)
			{
				_BMas.Click += BMas_Click;
			}
		}
	}

	internal virtual Button BSeleccionar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSeleccionar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BSeleccionar != null)
			{
				_BSeleccionar.Click -= BSeleccionar_Click;
			}
			_BSeleccionar = value;
			if (_BSeleccionar != null)
			{
				_BSeleccionar.Click += BSeleccionar_Click;
			}
		}
	}

	internal virtual TextBox TBPeriodo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPeriodo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPeriodo = value;
		}
	}

	internal virtual TextBox TBAlcance
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAlcance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAlcance = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_Periodos()
	{
		Load += Periodos_Load;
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
		this.CBMes = new System.Windows.Forms.ComboBox();
		this.GBMensual = new System.Windows.Forms.GroupBox();
		this.TBAa = new System.Windows.Forms.TextBox();
		this.LAa = new System.Windows.Forms.Label();
		this.LMm = new System.Windows.Forms.Label();
		this._BMenos = new System.Windows.Forms.Button();
		this._BMenos.Click += new System.EventHandler(this.BMenos_Click);
		this._BMas = new System.Windows.Forms.Button();
		this._BMas.Click += new System.EventHandler(this.BMas_Click);
		this._BSeleccionar = new System.Windows.Forms.Button();
		this._BSeleccionar.Click += new System.EventHandler(this.BSeleccionar_Click);
		this.TBPeriodo = new System.Windows.Forms.TextBox();
		this.TBAlcance = new System.Windows.Forms.TextBox();
		this.GBMensual.SuspendLayout();
		this.SuspendLayout();
		this.CBMes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBMes.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBMes.FormattingEnabled = true;
		this.CBMes.Items.AddRange(new object[12]
		{
			"Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre",
			"Noviembre", "Diciembre"
		});
		System.Windows.Forms.ComboBox cBMes = this.CBMes;
		System.Drawing.Point location = new System.Drawing.Point(60, 20);
		cBMes.Location = location;
		this.CBMes.Name = "CBMes";
		System.Windows.Forms.ComboBox cBMes2 = this.CBMes;
		System.Drawing.Size size = new System.Drawing.Size(119, 22);
		cBMes2.Size = size;
		this.CBMes.TabIndex = 59;
		this.GBMensual.BackColor = System.Drawing.Color.Transparent;
		this.GBMensual.Controls.Add(this.TBAa);
		this.GBMensual.Controls.Add(this.LAa);
		this.GBMensual.Controls.Add(this.LMm);
		this.GBMensual.Controls.Add(this.CBMes);
		System.Windows.Forms.GroupBox gBMensual = this.GBMensual;
		location = new System.Drawing.Point(39, 34);
		gBMensual.Location = location;
		this.GBMensual.Name = "GBMensual";
		System.Windows.Forms.GroupBox gBMensual2 = this.GBMensual;
		size = new System.Drawing.Size(206, 83);
		gBMensual2.Size = size;
		this.GBMensual.TabIndex = 60;
		this.GBMensual.TabStop = false;
		System.Windows.Forms.TextBox tBAa = this.TBAa;
		location = new System.Drawing.Point(60, 48);
		tBAa.Location = location;
		this.TBAa.MaxLength = 4;
		this.TBAa.Name = "TBAa";
		System.Windows.Forms.TextBox tBAa2 = this.TBAa;
		size = new System.Drawing.Size(55, 21);
		tBAa2.Size = size;
		this.TBAa.TabIndex = 62;
		this.TBAa.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.LAa.AutoSize = true;
		System.Windows.Forms.Label lAa = this.LAa;
		location = new System.Drawing.Point(17, 53);
		lAa.Location = location;
		this.LAa.Name = "LAa";
		System.Windows.Forms.Label lAa2 = this.LAa;
		size = new System.Drawing.Size(29, 13);
		lAa2.Size = size;
		this.LAa.TabIndex = 61;
		this.LAa.Text = "Año";
		this.LMm.AutoSize = true;
		System.Windows.Forms.Label lMm = this.LMm;
		location = new System.Drawing.Point(17, 24);
		lMm.Location = location;
		this.LMm.Name = "LMm";
		System.Windows.Forms.Label lMm2 = this.LMm;
		size = new System.Drawing.Size(29, 13);
		lMm2.Size = size;
		this.LMm.TabIndex = 60;
		this.LMm.Text = "Mes";
		System.Windows.Forms.Button bMenos = this._BMenos;
		location = new System.Drawing.Point(99, 12);
		bMenos.Location = location;
		this._BMenos.Name = "BMenos";
		System.Windows.Forms.Button bMenos2 = this._BMenos;
		size = new System.Drawing.Size(34, 22);
		bMenos2.Size = size;
		this._BMenos.TabIndex = 61;
		this._BMenos.Text = "<";
		this._BMenos.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bMas = this._BMas;
		location = new System.Drawing.Point(185, 12);
		bMas.Location = location;
		this._BMas.Name = "BMas";
		System.Windows.Forms.Button bMas2 = this._BMas;
		size = new System.Drawing.Size(34, 22);
		bMas2.Size = size;
		this._BMas.TabIndex = 62;
		this._BMas.Text = ">";
		this._BMas.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bSeleccionar = this._BSeleccionar;
		location = new System.Drawing.Point(109, 124);
		bSeleccionar.Location = location;
		this._BSeleccionar.Name = "BSeleccionar";
		System.Windows.Forms.Button bSeleccionar2 = this._BSeleccionar;
		size = new System.Drawing.Size(85, 24);
		bSeleccionar2.Size = size;
		this._BSeleccionar.TabIndex = 63;
		this._BSeleccionar.Text = "Seleccionar";
		this._BSeleccionar.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBPeriodo = this.TBPeriodo;
		location = new System.Drawing.Point(200, 126);
		tBPeriodo.Location = location;
		this.TBPeriodo.Name = "TBPeriodo";
		System.Windows.Forms.TextBox tBPeriodo2 = this.TBPeriodo;
		size = new System.Drawing.Size(46, 21);
		tBPeriodo2.Size = size;
		this.TBPeriodo.TabIndex = 65;
		this.TBPeriodo.Visible = false;
		System.Windows.Forms.TextBox tBAlcance = this.TBAlcance;
		location = new System.Drawing.Point(39, 126);
		tBAlcance.Location = location;
		this.TBAlcance.Name = "TBAlcance";
		System.Windows.Forms.TextBox tBAlcance2 = this.TBAlcance;
		size = new System.Drawing.Size(46, 21);
		tBAlcance2.Size = size;
		this.TBAlcance.TabIndex = 66;
		this.TBAlcance.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(283, 155);
		this.ClientSize = size;
		this.Controls.Add(this.TBAlcance);
		this.Controls.Add(this.TBPeriodo);
		this.Controls.Add(this._BSeleccionar);
		this.Controls.Add(this._BMas);
		this.Controls.Add(this._BMenos);
		this.Controls.Add(this.GBMensual);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Periodos";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Periodo";
		this.GBMensual.ResumeLayout(false);
		this.GBMensual.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Periodos_Load(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric(TBAa.Text))
		{
			TBAa.Text = DateAndTime.Now.Year.ToString();
		}
		if (Operators.CompareString(TBAlcance.Text, "M", TextCompare: false) == 0)
		{
			LMm.Visible = true;
			CBMes.Visible = true;
			CBMes.Focus();
		}
		if (Operators.CompareString(TBAlcance.Text, "A", TextCompare: false) == 0)
		{
			LMm.Visible = false;
			CBMes.Visible = false;
			TBAa.Focus();
		}
	}

	private void BSeleccionar_Click(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBAa.Text) && Conversions.ToInteger(TBAa.Text) >= 2000)
		{
			switch (CBMes.Text)
			{
			default:
				return;
			case "Enero":
				TBPeriodo.Text = TBAa.Text + "01";
				break;
			case "Febrero":
				TBPeriodo.Text = TBAa.Text + "02";
				break;
			case "Marzo":
				TBPeriodo.Text = TBAa.Text + "03";
				break;
			case "Abril":
				TBPeriodo.Text = TBAa.Text + "04";
				break;
			case "Mayo":
				TBPeriodo.Text = TBAa.Text + "05";
				break;
			case "Junio":
				TBPeriodo.Text = TBAa.Text + "06";
				break;
			case "Julio":
				TBPeriodo.Text = TBAa.Text + "07";
				break;
			case "Agosto":
				TBPeriodo.Text = TBAa.Text + "08";
				break;
			case "Septiembre":
				TBPeriodo.Text = TBAa.Text + "09";
				break;
			case "Octubre":
				TBPeriodo.Text = TBAa.Text + "10";
				break;
			case "Noviembre":
				TBPeriodo.Text = TBAa.Text + "11";
				break;
			case "Diciembre":
				TBPeriodo.Text = TBAa.Text + "12";
				break;
			}
			Hide();
		}
	}

	private void BMas_Click(object sender, EventArgs e)
	{
		switch (CBMes.Text)
		{
		case "Enero":
			CBMes.Text = "Febrero";
			break;
		case "Febrero":
			CBMes.Text = "Marzo";
			break;
		case "Marzo":
			CBMes.Text = "Abril";
			break;
		case "Abril":
			CBMes.Text = "Mayo";
			break;
		case "Mayo":
			CBMes.Text = "Junio";
			break;
		case "Junio":
			CBMes.Text = "Julio";
			break;
		case "Julio":
			CBMes.Text = "Agosto";
			break;
		case "Agosto":
			CBMes.Text = "Septiembre";
			break;
		case "Septiembre":
			CBMes.Text = "Octubre";
			break;
		case "Octubre":
			CBMes.Text = "Noviembre";
			break;
		case "Noviembre":
			CBMes.Text = "Diciembre";
			break;
		case "Diciembre":
			CBMes.Text = "Enero";
			TBAa.Text = Conversions.ToString(checked(Conversions.ToInteger(TBAa.Text) + 1));
			break;
		}
	}

	private void BMenos_Click(object sender, EventArgs e)
	{
		switch (CBMes.Text)
		{
		case "Enero":
			CBMes.Text = "Diciembre";
			TBAa.Text = Conversions.ToString(checked(Conversions.ToInteger(TBAa.Text) - 1));
			break;
		case "Febrero":
			CBMes.Text = "Enero";
			break;
		case "Marzo":
			CBMes.Text = "Febrero";
			break;
		case "Abril":
			CBMes.Text = "Marzo";
			break;
		case "Mayo":
			CBMes.Text = "Abril";
			break;
		case "Junio":
			CBMes.Text = "Mayo";
			break;
		case "Julio":
			CBMes.Text = "Junio";
			break;
		case "Agosto":
			CBMes.Text = "Julio";
			break;
		case "Septiembre":
			CBMes.Text = "Agosto";
			break;
		case "Octubre":
			CBMes.Text = "Septiembre";
			break;
		case "Noviembre":
			CBMes.Text = "Octubre";
			break;
		case "Diciembre":
			CBMes.Text = "Noviembre";
			break;
		}
	}
}
