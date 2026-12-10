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
public class Ventana_NumerosdeOrden : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("BSgte")]
	private Button _BSgte;

	[AccessedThroughProperty("BAnterior")]
	private Button _BAnterior;

	[AccessedThroughProperty("TBFecha")]
	private TextBox _TBFecha;

	[AccessedThroughProperty("LBOrdenes")]
	private ListBox _LBOrdenes;

	[AccessedThroughProperty("BSeleccionar")]
	private Button _BSeleccionar;

	[AccessedThroughProperty("TBOk")]
	private TextBox _TBOk;

	[AccessedThroughProperty("TBCorrel")]
	private TextBox _TBCorrel;

	[AccessedThroughProperty("TBVol")]
	private TextBox _TBVol;

	private string servidorlab;

	private string ncorrel;

	private bool volumen;

	private bool dual;

	internal virtual Button BSgte
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSgte;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BSgte = value;
		}
	}

	internal virtual Button BAnterior
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAnterior;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAnterior = value;
		}
	}

	internal virtual TextBox TBFecha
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

	internal virtual ListBox LBOrdenes
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBOrdenes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LBOrdenes = value;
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

	internal virtual TextBox TBCorrel
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCorrel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCorrel = value;
		}
	}

	internal virtual TextBox TBVol
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBVol;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBVol = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_NumerosdeOrden()
	{
		Load += NumerosOrden_Load;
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
		this.BSgte = new System.Windows.Forms.Button();
		this.BAnterior = new System.Windows.Forms.Button();
		this.TBFecha = new System.Windows.Forms.TextBox();
		this.LBOrdenes = new System.Windows.Forms.ListBox();
		this._BSeleccionar = new System.Windows.Forms.Button();
		this._BSeleccionar.Click += new System.EventHandler(this.BSeleccionar_Click);
		this.TBOk = new System.Windows.Forms.TextBox();
		this.TBCorrel = new System.Windows.Forms.TextBox();
		this.TBVol = new System.Windows.Forms.TextBox();
		this.SuspendLayout();
		this.BSgte.BackColor = System.Drawing.Color.Transparent;
		this.BSgte.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bSgte = this.BSgte;
		System.Drawing.Point location = new System.Drawing.Point(215, 12);
		bSgte.Location = location;
		this.BSgte.Name = "BSgte";
		System.Windows.Forms.Button bSgte2 = this.BSgte;
		System.Drawing.Size size = new System.Drawing.Size(25, 25);
		bSgte2.Size = size;
		this.BSgte.TabIndex = 223;
		this.BSgte.Text = ">";
		this.BSgte.UseVisualStyleBackColor = false;
		this.BAnterior.BackColor = System.Drawing.Color.Transparent;
		this.BAnterior.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bAnterior = this.BAnterior;
		location = new System.Drawing.Point(84, 12);
		bAnterior.Location = location;
		this.BAnterior.Name = "BAnterior";
		System.Windows.Forms.Button bAnterior2 = this.BAnterior;
		size = new System.Drawing.Size(25, 25);
		bAnterior2.Size = size;
		this.BAnterior.TabIndex = 222;
		this.BAnterior.Text = "<";
		this.BAnterior.UseVisualStyleBackColor = false;
		this.TBFecha.BackColor = System.Drawing.SystemColors.Control;
		this.TBFecha.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBFecha.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBFecha = this.TBFecha;
		location = new System.Drawing.Point(115, 13);
		tBFecha.Location = location;
		this.TBFecha.MaxLength = 0;
		this.TBFecha.Name = "TBFecha";
		this.TBFecha.ReadOnly = true;
		System.Windows.Forms.TextBox tBFecha2 = this.TBFecha;
		size = new System.Drawing.Size(94, 23);
		tBFecha2.Size = size;
		this.TBFecha.TabIndex = 221;
		this.TBFecha.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.LBOrdenes.Font = new System.Drawing.Font("Verdana", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.LBOrdenes.FormattingEnabled = true;
		this.LBOrdenes.ItemHeight = 18;
		System.Windows.Forms.ListBox lBOrdenes = this.LBOrdenes;
		location = new System.Drawing.Point(104, 56);
		lBOrdenes.Location = location;
		this.LBOrdenes.Name = "LBOrdenes";
		System.Windows.Forms.ListBox lBOrdenes2 = this.LBOrdenes;
		size = new System.Drawing.Size(113, 202);
		lBOrdenes2.Size = size;
		this.LBOrdenes.TabIndex = 224;
		this._BSeleccionar.BackColor = System.Drawing.Color.Honeydew;
		this._BSeleccionar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bSeleccionar = this._BSeleccionar;
		location = new System.Drawing.Point(119, 276);
		bSeleccionar.Location = location;
		this._BSeleccionar.Name = "BSeleccionar";
		System.Windows.Forms.Button bSeleccionar2 = this._BSeleccionar;
		size = new System.Drawing.Size(84, 24);
		bSeleccionar2.Size = size;
		this._BSeleccionar.TabIndex = 225;
		this._BSeleccionar.Text = "Seleccionar";
		this._BSeleccionar.UseVisualStyleBackColor = false;
		System.Windows.Forms.TextBox tBOk = this.TBOk;
		location = new System.Drawing.Point(283, 14);
		tBOk.Location = location;
		this.TBOk.Name = "TBOk";
		System.Windows.Forms.TextBox tBOk2 = this.TBOk;
		size = new System.Drawing.Size(36, 21);
		tBOk2.Size = size;
		this.TBOk.TabIndex = 226;
		this.TBOk.Visible = false;
		System.Windows.Forms.TextBox tBCorrel = this.TBCorrel;
		location = new System.Drawing.Point(12, 16);
		tBCorrel.Location = location;
		this.TBCorrel.Name = "TBCorrel";
		System.Windows.Forms.TextBox tBCorrel2 = this.TBCorrel;
		size = new System.Drawing.Size(36, 21);
		tBCorrel2.Size = size;
		this.TBCorrel.TabIndex = 227;
		this.TBCorrel.Visible = false;
		System.Windows.Forms.TextBox tBVol = this.TBVol;
		location = new System.Drawing.Point(12, 43);
		tBVol.Location = location;
		this.TBVol.Name = "TBVol";
		System.Windows.Forms.TextBox tBVol2 = this.TBVol;
		size = new System.Drawing.Size(36, 21);
		tBVol2.Size = size;
		this.TBVol.TabIndex = 228;
		this.TBVol.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(331, 311);
		this.ClientSize = size;
		this.Controls.Add(this.TBVol);
		this.Controls.Add(this.TBCorrel);
		this.Controls.Add(this.TBOk);
		this.Controls.Add(this._BSeleccionar);
		this.Controls.Add(this.LBOrdenes);
		this.Controls.Add(this.BSgte);
		this.Controls.Add(this.BAnterior);
		this.Controls.Add(this.TBFecha);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_NumerosdeOrden";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Números de Orden";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void NumerosOrden_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		ncorrel = TBCorrel.Text;
		if (Operators.CompareString(TBVol.Text, "0", TextCompare: false) == 0)
		{
			volumen = false;
		}
		else
		{
			volumen = true;
		}
		if (Operators.CompareString(TBVol.Text, "2", TextCompare: false) == 0)
		{
			dual = true;
		}
		else
		{
			dual = false;
		}
		LeerNumeros();
	}

	public void LeerNumeros()
	{
		int num = Conversions.ToInteger(Strings.Mid(TBFecha.Text, 1, 2));
		int num2 = Conversions.ToInteger(Strings.Mid(TBFecha.Text, 4, 2));
		int num3 = Conversions.ToInteger(Strings.Mid(TBFecha.Text, 7, 4));
		string text = "";
		if (volumen & (!dual | (dual & (num3 != DateAndTime.Now.Year))))
		{
			text = num3.ToString();
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL" + text + " WHERE dd= " + Conversions.ToString(num) + " AND mm= " + Conversions.ToString(num2) + " AND aa= " + Conversions.ToString(num3) + " ORDER BY unico", oleDbConnection);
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
				switch (ncorrel)
				{
				case "diario":
					LBOrdenes.Items.Add(oleDbDataReader["diario"].ToString());
					break;
				case "mensual":
					LBOrdenes.Items.Add(oleDbDataReader["mensual"].ToString());
					break;
				case "anual":
					LBOrdenes.Items.Add(oleDbDataReader["anual"].ToString());
					break;
				case "unico":
					LBOrdenes.Items.Add(oleDbDataReader["interno"].ToString());
					break;
				case "gdiario":
					LBOrdenes.Items.Add(oleDbDataReader["gdiario"].ToString());
					break;
				case "gmensual":
					LBOrdenes.Items.Add(oleDbDataReader["gmensual"].ToString());
					break;
				case "ganual":
					LBOrdenes.Items.Add(oleDbDataReader["ganual"].ToString());
					break;
				case "gunico":
					LBOrdenes.Items.Add(oleDbDataReader["gunico"].ToString());
					break;
				}
			}
		}
	}

	private void BSeleccionar_Click(object sender, EventArgs e)
	{
		if (LBOrdenes.SelectedIndex != -1)
		{
			TBOk.Text = "ok";
			Hide();
		}
	}
}
