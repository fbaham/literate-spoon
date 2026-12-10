using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_Creacion : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GBElemento6")]
	private GroupBox _GBElemento6;

	[AccessedThroughProperty("CHBS")]
	private CheckBox _CHBS;

	[AccessedThroughProperty("CHB")]
	private CheckBox _CHB;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("TBId")]
	private TextBox _TBId;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("TBCodigo")]
	private TextBox _TBCodigo;

	[AccessedThroughProperty("LElemento")]
	private Label _LElemento;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("TBOk")]
	private TextBox _TBOk;

	[AccessedThroughProperty("BSgte")]
	private Button _BSgte;

	private string servidorlab;

	private string perfil;

	internal virtual GroupBox GBElemento6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBElemento6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBElemento6 = value;
		}
	}

	internal virtual CheckBox CHBS
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHBS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHBS = value;
		}
	}

	internal virtual CheckBox CHB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHB = value;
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
			if (_TBId != null)
			{
				_TBId.KeyPress -= TBId_KeyPress;
			}
			_TBId = value;
			if (_TBId != null)
			{
				_TBId.KeyPress += TBId_KeyPress;
			}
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

	internal virtual TextBox TBCodigo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBCodigo != null)
			{
				_TBCodigo.KeyPress -= TBCodigo_KeyPress;
			}
			_TBCodigo = value;
			if (_TBCodigo != null)
			{
				_TBCodigo.KeyPress += TBCodigo_KeyPress;
			}
		}
	}

	internal virtual Label LElemento
	{
		[DebuggerNonUserCode]
		get
		{
			return _LElemento;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LElemento = value;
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
			if (_BSgte != null)
			{
				_BSgte.Click -= BSgte_Click;
			}
			_BSgte = value;
			if (_BSgte != null)
			{
				_BSgte.Click += BSgte_Click;
			}
		}
	}

	[DebuggerNonUserCode]
	public Ventana_Creacion()
	{
		Load += VentanaCreacion_Load;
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
		this.GBElemento6 = new System.Windows.Forms.GroupBox();
		this._BSgte = new System.Windows.Forms.Button();
		this._BSgte.Click += new System.EventHandler(this.BSgte_Click);
		this.CHBS = new System.Windows.Forms.CheckBox();
		this.CHB = new System.Windows.Forms.CheckBox();
		this.Label4 = new System.Windows.Forms.Label();
		this._TBId = new System.Windows.Forms.TextBox();
		this._TBId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBId_KeyPress);
		this.Label5 = new System.Windows.Forms.Label();
		this._TBNombre = new System.Windows.Forms.TextBox();
		this._TBNombre.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBNombre_KeyPress);
		this.Label7 = new System.Windows.Forms.Label();
		this._TBCodigo = new System.Windows.Forms.TextBox();
		this._TBCodigo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBCodigo_KeyPress);
		this.LElemento = new System.Windows.Forms.Label();
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this.TBOk = new System.Windows.Forms.TextBox();
		this.GBElemento6.SuspendLayout();
		this.SuspendLayout();
		this.GBElemento6.BackColor = System.Drawing.Color.Transparent;
		this.GBElemento6.Controls.Add(this._BSgte);
		this.GBElemento6.Controls.Add(this.CHBS);
		this.GBElemento6.Controls.Add(this.CHB);
		this.GBElemento6.Controls.Add(this.Label4);
		this.GBElemento6.Controls.Add(this._TBId);
		this.GBElemento6.Controls.Add(this.Label5);
		this.GBElemento6.Controls.Add(this._TBNombre);
		this.GBElemento6.Controls.Add(this.Label7);
		this.GBElemento6.Controls.Add(this._TBCodigo);
		System.Windows.Forms.GroupBox gBElemento = this.GBElemento6;
		System.Drawing.Point location = new System.Drawing.Point(27, 32);
		gBElemento.Location = location;
		this.GBElemento6.Name = "GBElemento6";
		System.Windows.Forms.GroupBox gBElemento2 = this.GBElemento6;
		System.Drawing.Size size = new System.Drawing.Size(285, 97);
		gBElemento2.Size = size;
		this.GBElemento6.TabIndex = 56;
		this.GBElemento6.TabStop = false;
		this._BSgte.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bSgte = this._BSgte;
		location = new System.Drawing.Point(153, 14);
		bSgte.Location = location;
		this._BSgte.Name = "BSgte";
		System.Windows.Forms.Button bSgte2 = this._BSgte;
		size = new System.Drawing.Size(28, 25);
		bSgte2.Size = size;
		this._BSgte.TabIndex = 94;
		this._BSgte.Text = "...";
		this._BSgte.UseVisualStyleBackColor = true;
		this.CHBS.AutoSize = true;
		this.CHBS.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHBS = this.CHBS;
		location = new System.Drawing.Point(204, 68);
		cHBS.Location = location;
		this.CHBS.Name = "CHBS";
		System.Windows.Forms.CheckBox cHBS2 = this.CHBS;
		size = new System.Drawing.Size(68, 17);
		cHBS2.Size = size;
		this.CHBS.TabIndex = 63;
		this.CHBS.Text = "Selecto";
		this.CHBS.UseVisualStyleBackColor = true;
		this.CHB.AutoSize = true;
		this.CHB.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CHB.Checked = true;
		this.CHB.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox cHB = this.CHB;
		location = new System.Drawing.Point(190, 18);
		cHB.Location = location;
		this.CHB.Name = "CHB";
		System.Windows.Forms.CheckBox cHB2 = this.CHB;
		size = new System.Drawing.Size(82, 17);
		cHB2.Size = size;
		this.CHB.TabIndex = 62;
		this.CHB.Text = "Habilitado";
		this.CHB.UseVisualStyleBackColor = true;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(11, 69);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(56, 13);
		label2.Size = size;
		this.Label4.TabIndex = 60;
		this.Label4.Text = "Id/Desc.";
		this._TBId.BackColor = System.Drawing.SystemColors.Control;
		this._TBId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBId.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBId = this._TBId;
		location = new System.Drawing.Point(75, 65);
		tBId.Location = location;
		this._TBId.MaxLength = 25;
		this._TBId.Name = "TBId";
		System.Windows.Forms.TextBox tBId2 = this._TBId;
		size = new System.Drawing.Size(123, 23);
		tBId2.Size = size;
		this._TBId.TabIndex = 59;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label5;
		location = new System.Drawing.Point(11, 44);
		label3.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label4 = this.Label5;
		size = new System.Drawing.Size(52, 13);
		label4.Size = size;
		this.Label5.TabIndex = 58;
		this.Label5.Text = "Nombre";
		this._TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this._TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this._TBNombre;
		location = new System.Drawing.Point(75, 40);
		tBNombre.Location = location;
		this._TBNombre.MaxLength = 50;
		this._TBNombre.Name = "TBNombre";
		System.Windows.Forms.TextBox tBNombre2 = this._TBNombre;
		size = new System.Drawing.Size(197, 23);
		tBNombre2.Size = size;
		this._TBNombre.TabIndex = 57;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label7;
		location = new System.Drawing.Point(11, 19);
		label5.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label6 = this.Label7;
		size = new System.Drawing.Size(47, 13);
		label6.Size = size;
		this.Label7.TabIndex = 56;
		this.Label7.Text = "Código";
		this._TBCodigo.BackColor = System.Drawing.SystemColors.Control;
		this._TBCodigo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBCodigo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigo = this._TBCodigo;
		location = new System.Drawing.Point(75, 15);
		tBCodigo.Location = location;
		this._TBCodigo.MaxLength = 5;
		this._TBCodigo.Name = "TBCodigo";
		System.Windows.Forms.TextBox tBCodigo2 = this._TBCodigo;
		size = new System.Drawing.Size(75, 23);
		tBCodigo2.Size = size;
		this._TBCodigo.TabIndex = 55;
		this.LElemento.AutoSize = true;
		this.LElemento.BackColor = System.Drawing.Color.Transparent;
		this.LElemento.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lElemento = this.LElemento;
		location = new System.Drawing.Point(142, 9);
		lElemento.Location = location;
		this.LElemento.Name = "LElemento";
		System.Windows.Forms.Label lElemento2 = this.LElemento;
		size = new System.Drawing.Size(15, 16);
		lElemento2.Size = size;
		this.LElemento.TabIndex = 57;
		this.LElemento.Text = "?";
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(245, 143);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(67, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 65;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(172, 143);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(67, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 64;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBOk = this.TBOk;
		location = new System.Drawing.Point(277, 2);
		tBOk.Location = location;
		this.TBOk.Name = "TBOk";
		System.Windows.Forms.TextBox tBOk2 = this.TBOk;
		size = new System.Drawing.Size(42, 21);
		tBOk2.Size = size;
		this.TBOk.TabIndex = 66;
		this.TBOk.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(331, 176);
		this.ClientSize = size;
		this.Controls.Add(this.TBOk);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this.LElemento);
		this.Controls.Add(this.GBElemento6);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MinimizeBox = false;
		this.Name = "Ventana_Creacion";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Creación de Elemento";
		this.GBElemento6.ResumeLayout(false);
		this.GBElemento6.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void VentanaCreacion_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBCodigo.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("el Código no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCodigo.Focus();
			return;
		}
		if (Operators.CompareString(TBNombre.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBNombre.Focus();
			return;
		}
		int num = NumeroDe(LElemento.Text);
		if (ExisteElemento(num, TBCodigo.Text))
		{
			MessageBox.Show("este Código ya está asignado", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCodigo.Focus();
			return;
		}
		int num2 = 0;
		int num3 = 0;
		if (CHB.Checked)
		{
			num2 = 1;
		}
		if (CHBS.Checked)
		{
			num3 = 1;
		}
		string cmdText = "INSERT INTO elementosdetL (numero, codigo, nombre, sigla, compacto, habilitado, selecto, grupo) VALUES (" + Conversions.ToString(num) + ", '" + TBCodigo.Text + "', '" + TBNombre.Text + "', '', '" + TBId.Text + "', " + Conversions.ToString(num2) + ", " + Conversions.ToString(num3) + ", '')";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		TBOk.Text = "ok";
		Hide();
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		Hide();
	}

	private void BSgte_Click(object sender, EventArgs e)
	{
		int num = NumeroDe(LElemento.Text);
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= " + Conversions.ToString(num) + " ORDER BY codigo DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				if (Versioned.IsNumeric(oleDbDataReader["codigo"].ToString()))
				{
					TBCodigo.Text = checked(Conversions.ToInteger(oleDbDataReader["codigo"]) + 1).ToString();
				}
				TBNombre.Focus();
			}
		}
	}

	private void TBCodigo_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			TBNombre.Focus();
		}
	}

	private void TBNombre_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			TBId.Focus();
		}
	}

	private void TBId_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			BAceptar.Focus();
		}
	}

	public int NumeroDe(string nombre)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT numero FROM elementosdefL WHERE nombre= '" + nombre + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["numero"]);
			}
			return 0;
		}
	}

	public bool ExisteElemento(int numero, string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= " + Conversions.ToString(numero) + " AND codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}
}
