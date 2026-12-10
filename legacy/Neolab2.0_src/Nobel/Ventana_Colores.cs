using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_Colores : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("LBC")]
	private ListBox _LBC;

	[AccessedThroughProperty("BAplicar")]
	private Button _BAplicar;

	[AccessedThroughProperty("TBOk")]
	private TextBox _TBOk;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("RBB")]
	private RadioButton _RBB;

	[AccessedThroughProperty("RBN")]
	private RadioButton _RBN;

	internal virtual ListBox LBC
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_LBC != null)
			{
				_LBC.SelectedIndexChanged -= LBC_SelectedIndexChanged;
			}
			_LBC = value;
			if (_LBC != null)
			{
				_LBC.SelectedIndexChanged += LBC_SelectedIndexChanged;
			}
		}
	}

	internal virtual Button BAplicar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAplicar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAplicar != null)
			{
				_BAplicar.Click -= BAplicar_Click;
			}
			_BAplicar = value;
			if (_BAplicar != null)
			{
				_BAplicar.Click += BAplicar_Click;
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

	internal virtual RadioButton RBB
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_RBB != null)
			{
				_RBB.CheckedChanged -= RBB_CheckedChanged;
			}
			_RBB = value;
			if (_RBB != null)
			{
				_RBB.CheckedChanged += RBB_CheckedChanged;
			}
		}
	}

	internal virtual RadioButton RBN
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_RBN != null)
			{
				_RBN.CheckedChanged -= RBN_CheckedChanged;
			}
			_RBN = value;
			if (_RBN != null)
			{
				_RBN.CheckedChanged += RBN_CheckedChanged;
			}
		}
	}

	[DebuggerNonUserCode]
	public Ventana_Colores()
	{
		Load += VentanaColores_Load;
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
		this._LBC = new System.Windows.Forms.ListBox();
		this._LBC.SelectedIndexChanged += new System.EventHandler(this.LBC_SelectedIndexChanged);
		this._BAplicar = new System.Windows.Forms.Button();
		this._BAplicar.Click += new System.EventHandler(this.BAplicar_Click);
		this.TBOk = new System.Windows.Forms.TextBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this._RBB = new System.Windows.Forms.RadioButton();
		this._RBB.CheckedChanged += new System.EventHandler(this.RBB_CheckedChanged);
		this._RBN = new System.Windows.Forms.RadioButton();
		this._RBN.CheckedChanged += new System.EventHandler(this.RBN_CheckedChanged);
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this._LBC.FormattingEnabled = true;
		System.Windows.Forms.ListBox lBC = this._LBC;
		System.Drawing.Point location = new System.Drawing.Point(57, 17);
		lBC.Location = location;
		this._LBC.Name = "LBC";
		System.Windows.Forms.ListBox lBC2 = this._LBC;
		System.Drawing.Size size = new System.Drawing.Size(216, 264);
		lBC2.Size = size;
		this._LBC.TabIndex = 0;
		System.Windows.Forms.Button bAplicar = this._BAplicar;
		location = new System.Drawing.Point(110, 289);
		bAplicar.Location = location;
		this._BAplicar.Name = "BAplicar";
		System.Windows.Forms.Button bAplicar2 = this._BAplicar;
		size = new System.Drawing.Size(117, 24);
		bAplicar2.Size = size;
		this._BAplicar.TabIndex = 48;
		this._BAplicar.Text = "Seleccionar";
		this._BAplicar.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBOk = this.TBOk;
		location = new System.Drawing.Point(12, 12);
		tBOk.Location = location;
		this.TBOk.Name = "TBOk";
		System.Windows.Forms.TextBox tBOk2 = this.TBOk;
		size = new System.Drawing.Size(30, 21);
		tBOk2.Size = size;
		this.TBOk.TabIndex = 49;
		this.TBOk.Visible = false;
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this._RBB);
		this.GroupBox1.Controls.Add(this._RBN);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(30, 248);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(271, 35);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 51;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Visible = false;
		this._RBB.AutoSize = true;
		System.Windows.Forms.RadioButton rBB = this._RBB;
		location = new System.Drawing.Point(148, 12);
		rBB.Location = location;
		this._RBB.Name = "RBB";
		System.Windows.Forms.RadioButton rBB2 = this._RBB;
		size = new System.Drawing.Size(117, 17);
		rBB2.Size = size;
		this._RBB.TabIndex = 1;
		this._RBB.Text = "Texto en Blanco";
		this._RBB.UseVisualStyleBackColor = true;
		this._RBN.AutoSize = true;
		this._RBN.Checked = true;
		System.Windows.Forms.RadioButton rBN = this._RBN;
		location = new System.Drawing.Point(15, 12);
		rBN.Location = location;
		this._RBN.Name = "RBN";
		System.Windows.Forms.RadioButton rBN2 = this._RBN;
		size = new System.Drawing.Size(113, 17);
		rBN2.Size = size;
		this._RBN.TabIndex = 0;
		this._RBN.TabStop = true;
		this._RBN.Text = "Texto en Negro";
		this._RBN.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(332, 324);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.TBOk);
		this.Controls.Add(this._BAplicar);
		this.Controls.Add(this._LBC);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "Ventana_Colores";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Paleta de Colores";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void VentanaColores_Load(object sender, EventArgs e)
	{
		LeerColores();
		LBC.Focus();
	}

	public void LeerColores()
	{
		LBC.Items.Clear();
		LBC.Items.Add("AliceBlue");
		LBC.Items.Add("AntiqueWhite");
		LBC.Items.Add("Aqua");
		LBC.Items.Add("Aquamarine");
		LBC.Items.Add("Azure");
		LBC.Items.Add("Beige");
		LBC.Items.Add("Bisque");
		LBC.Items.Add("LightGoldenrodYellow");
		LBC.Items.Add("BlueViolet");
	}

	private void LBC_SelectedIndexChanged(object sender, EventArgs e)
	{
		switch (LBC.Text)
		{
		case "AliceBlue":
			BAplicar.BackColor = Color.AliceBlue;
			BAplicar.ForeColor = Color.Black;
			break;
		case "AntiqueWhite":
			BAplicar.BackColor = Color.AntiqueWhite;
			BAplicar.ForeColor = Color.Black;
			break;
		case "Aqua":
			BAplicar.BackColor = Color.Aqua;
			BAplicar.ForeColor = Color.Black;
			break;
		case "Aquamarine":
			BAplicar.BackColor = Color.Aquamarine;
			BAplicar.ForeColor = Color.Black;
			break;
		case "Azure":
			BAplicar.BackColor = Color.Azure;
			BAplicar.ForeColor = Color.Black;
			break;
		case "Beige":
			BAplicar.BackColor = Color.Beige;
			BAplicar.ForeColor = Color.Black;
			break;
		case "Bisque":
			BAplicar.BackColor = Color.Bisque;
			BAplicar.ForeColor = Color.Black;
			break;
		case "LightGoldenrodYellow":
			BAplicar.BackColor = Color.LightGoldenrodYellow;
			BAplicar.ForeColor = Color.Black;
			break;
		case "BlueViolet":
			BAplicar.BackColor = Color.BlueViolet;
			BAplicar.ForeColor = Color.White;
			break;
		}
	}

	private void BAplicar_Click(object sender, EventArgs e)
	{
		TBOk.Text = "ok";
		Hide();
	}

	private void RBN_CheckedChanged(object sender, EventArgs e)
	{
		BAplicar.ForeColor = Color.Black;
	}

	private void RBB_CheckedChanged(object sender, EventArgs e)
	{
		BAplicar.ForeColor = Color.White;
	}
}
