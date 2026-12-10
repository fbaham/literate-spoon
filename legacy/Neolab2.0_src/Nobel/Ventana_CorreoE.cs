using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_CorreoE : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBDestino")]
	private TextBox _TBDestino;

	[AccessedThroughProperty("TBOrigen")]
	private TextBox _TBOrigen;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TBProveedor")]
	private TextBox _TBProveedor;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TBAsunto")]
	private TextBox _TBAsunto;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("TBMensaje")]
	private TextBox _TBMensaje;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TBAdjunto")]
	private TextBox _TBAdjunto;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("BEnviar")]
	private Button _BEnviar;

	[AccessedThroughProperty("TBClave")]
	private TextBox _TBClave;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("LClave")]
	private Label _LClave;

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

	internal virtual TextBox TBDestino
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDestino;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDestino = value;
		}
	}

	internal virtual TextBox TBOrigen
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBOrigen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBOrigen = value;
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

	internal virtual TextBox TBProveedor
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBProveedor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBProveedor = value;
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

	internal virtual TextBox TBAsunto
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAsunto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAsunto = value;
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

	internal virtual TextBox TBMensaje
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBMensaje;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBMensaje = value;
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

	internal virtual TextBox TBAdjunto
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAdjunto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAdjunto = value;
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

	internal virtual Button BEnviar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEnviar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEnviar != null)
			{
				_BEnviar.Click -= BEnviar_Click;
			}
			_BEnviar = value;
			if (_BEnviar != null)
			{
				_BEnviar.Click += BEnviar_Click;
			}
		}
	}

	internal virtual TextBox TBClave
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBClave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBClave = value;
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

	internal virtual Label LClave
	{
		[DebuggerNonUserCode]
		get
		{
			return _LClave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LClave = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_CorreoE()
	{
		Activated += Ventana_CorreoE_Activated;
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
		this.TBDestino = new System.Windows.Forms.TextBox();
		this.TBOrigen = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.TBProveedor = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.TBAsunto = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.TBMensaje = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBAdjunto = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this._BEnviar = new System.Windows.Forms.Button();
		this._BEnviar.Click += new System.EventHandler(this.BEnviar_Click);
		this.TBClave = new System.Windows.Forms.TextBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.LClave = new System.Windows.Forms.Label();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(14, 45);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(76, 13);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Destinatario";
		System.Windows.Forms.TextBox tBDestino = this.TBDestino;
		location = new System.Drawing.Point(96, 42);
		tBDestino.Location = location;
		this.TBDestino.Name = "TBDestino";
		System.Windows.Forms.TextBox tBDestino2 = this.TBDestino;
		size = new System.Drawing.Size(222, 21);
		tBDestino2.Size = size;
		this.TBDestino.TabIndex = 1;
		System.Windows.Forms.TextBox tBOrigen = this.TBOrigen;
		location = new System.Drawing.Point(96, 15);
		tBOrigen.Location = location;
		this.TBOrigen.Name = "TBOrigen";
		System.Windows.Forms.TextBox tBOrigen2 = this.TBOrigen;
		size = new System.Drawing.Size(135, 21);
		tBOrigen2.Size = size;
		this.TBOrigen.TabIndex = 3;
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(14, 18);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(45, 13);
		label4.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Origen";
		System.Windows.Forms.TextBox tBProveedor = this.TBProveedor;
		location = new System.Drawing.Point(247, 15);
		tBProveedor.Location = location;
		this.TBProveedor.Name = "TBProveedor";
		System.Windows.Forms.TextBox tBProveedor2 = this.TBProveedor;
		size = new System.Drawing.Size(115, 21);
		tBProveedor2.Size = size;
		this.TBProveedor.TabIndex = 4;
		this.TBProveedor.Text = "gmail.com";
		this.Label3.AutoSize = true;
		this.Label3.BackColor = System.Drawing.Color.Transparent;
		this.Label3.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(230, 17);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(21, 16);
		label6.Size = size;
		this.Label3.TabIndex = 5;
		this.Label3.Text = "@";
		System.Windows.Forms.TextBox tBAsunto = this.TBAsunto;
		location = new System.Drawing.Point(96, 69);
		tBAsunto.Location = location;
		this.TBAsunto.Name = "TBAsunto";
		System.Windows.Forms.TextBox tBAsunto2 = this.TBAsunto;
		size = new System.Drawing.Size(222, 21);
		tBAsunto2.Size = size;
		this.TBAsunto.TabIndex = 7;
		this.Label4.AutoSize = true;
		this.Label4.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(14, 72);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(46, 13);
		label8.Size = size;
		this.Label4.TabIndex = 6;
		this.Label4.Text = "Asunto";
		System.Windows.Forms.TextBox tBMensaje = this.TBMensaje;
		location = new System.Drawing.Point(96, 96);
		tBMensaje.Location = location;
		this.TBMensaje.Multiline = true;
		this.TBMensaje.Name = "TBMensaje";
		System.Windows.Forms.TextBox tBMensaje2 = this.TBMensaje;
		size = new System.Drawing.Size(403, 118);
		tBMensaje2.Size = size;
		this.TBMensaje.TabIndex = 9;
		this.Label5.AutoSize = true;
		this.Label5.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label9 = this.Label5;
		location = new System.Drawing.Point(14, 99);
		label9.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label10 = this.Label5;
		size = new System.Drawing.Size(54, 13);
		label10.Size = size;
		this.Label5.TabIndex = 8;
		this.Label5.Text = "Mensaje";
		System.Windows.Forms.TextBox tBAdjunto = this.TBAdjunto;
		location = new System.Drawing.Point(96, 221);
		tBAdjunto.Location = location;
		this.TBAdjunto.Multiline = true;
		this.TBAdjunto.Name = "TBAdjunto";
		System.Windows.Forms.TextBox tBAdjunto2 = this.TBAdjunto;
		size = new System.Drawing.Size(311, 90);
		tBAdjunto2.Size = size;
		this.TBAdjunto.TabIndex = 11;
		this.Label6.AutoSize = true;
		this.Label6.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label11 = this.Label6;
		location = new System.Drawing.Point(14, 224);
		label11.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label12 = this.Label6;
		size = new System.Drawing.Size(51, 13);
		label12.Size = size;
		this.Label6.TabIndex = 10;
		this.Label6.Text = "Adjunto";
		System.Windows.Forms.Button bEnviar = this._BEnviar;
		location = new System.Drawing.Point(223, 330);
		bEnviar.Location = location;
		this._BEnviar.Name = "BEnviar";
		System.Windows.Forms.Button bEnviar2 = this._BEnviar;
		size = new System.Drawing.Size(69, 22);
		bEnviar2.Size = size;
		this._BEnviar.TabIndex = 77;
		this._BEnviar.Text = "Enviar";
		this._BEnviar.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBClave = this.TBClave;
		location = new System.Drawing.Point(407, 15);
		tBClave.Location = location;
		this.TBClave.MaxLength = 25;
		this.TBClave.Name = "TBClave";
		this.TBClave.PasswordChar = '*';
		System.Windows.Forms.TextBox tBClave2 = this.TBClave;
		size = new System.Drawing.Size(92, 21);
		tBClave2.Size = size;
		this.TBClave.TabIndex = 78;
		this.TBClave.Visible = false;
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this.LClave);
		this.GroupBox1.Controls.Add(this.TBMensaje);
		this.GroupBox1.Controls.Add(this.TBClave);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.TBAdjunto);
		this.GroupBox1.Controls.Add(this.TBDestino);
		this.GroupBox1.Controls.Add(this.Label6);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.TBOrigen);
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.TBProveedor);
		this.GroupBox1.Controls.Add(this.TBAsunto);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.Label3);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(13, 4);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(512, 320);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 79;
		this.GroupBox1.TabStop = false;
		this.LClave.AutoSize = true;
		this.LClave.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label lClave = this.LClave;
		location = new System.Drawing.Point(367, 19);
		lClave.Location = location;
		this.LClave.Name = "LClave";
		System.Windows.Forms.Label lClave2 = this.LClave;
		size = new System.Drawing.Size(40, 13);
		lClave2.Size = size;
		this.LClave.TabIndex = 79;
		this.LClave.Text = "Clave";
		this.LClave.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(537, 358);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this._BEnviar);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_CorreoE";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Envío de Correo Electrónico";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
	}

	private void Ventana_CorreoE_Activated(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBClave.Text, "", TextCompare: false) == 0)
		{
			LClave.Visible = true;
			TBClave.Visible = true;
			TBOrigen.Focus();
		}
		else
		{
			LClave.Visible = false;
			TBClave.Visible = false;
			TBDestino.Focus();
		}
	}

	public void EnviarCorreo()
	{
		if ((TBDestino.Text.IndexOf("@") == -1) | (TBDestino.Text.IndexOf("@") == 0))
		{
			MessageBox.Show("correo no válido!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			TBDestino.Focus();
			return;
		}
		if (Operators.CompareString(TBClave.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("clave no válida!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			TBClave.Focus();
			return;
		}
		string text = TBOrigen.Text + "@" + TBProveedor.Text;
		string[] array = TBAdjunto.Text.Split(';');
		MailMessage mailMessage = new MailMessage();
		MailMessage mailMessage2 = mailMessage;
		mailMessage2.To.Add(TBDestino.Text);
		mailMessage2.From = new MailAddress(text, TBOrigen.Text, Encoding.UTF8);
		mailMessage2.Subject = TBAsunto.Text;
		mailMessage2.SubjectEncoding = Encoding.UTF8;
		mailMessage2.Body = TBMensaje.Text;
		mailMessage2.BodyEncoding = Encoding.UTF8;
		mailMessage2.IsBodyHtml = false;
		int num = Information.UBound(array);
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			int num4 = num;
			if (num3 > num4)
			{
				break;
			}
			if (Operators.CompareString(array[num2], "", TextCompare: false) != 0)
			{
				Attachment item = new Attachment(array[num2]);
				mailMessage2.Attachments.Add(item);
			}
			num2 = checked(num2 + 1);
		}
		mailMessage2 = null;
		SmtpClient smtpClient = new SmtpClient();
		SmtpClient smtpClient2 = smtpClient;
		smtpClient2.Credentials = new NetworkCredential(text, TBClave.Text);
		smtpClient2.Host = HostDe(TBProveedor.Text);
		smtpClient2.Port = PuertoDe(TBProveedor.Text);
		smtpClient2.EnableSsl = true;
		smtpClient2 = null;
		try
		{
			smtpClient.Send(mailMessage);
			MessageBox.Show("Correo enviado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			Hide();
		}
		catch (SmtpException ex)
		{
			ProjectData.SetProjectError(ex);
			SmtpException ex2 = ex;
			MessageBox.Show(ex2.Message, "Interrupción al enviar correo", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	private void BEnviar_Click(object sender, EventArgs e)
	{
		EnviarCorreo();
	}

	public string HostDe(string proveedor)
	{
		if (Operators.CompareString(proveedor, "gmail.com", TextCompare: false) == 0)
		{
			return "smtp.gmail.com";
		}
		if (Operators.CompareString(proveedor, "labocenter.cl", TextCompare: false) == 0)
		{
			return "mail.labocenter.cl";
		}
		string result = default;
		return result;
	}

	public int PuertoDe(string proveedor)
	{
		if (Operators.CompareString(proveedor, "gmail.com", TextCompare: false) == 0)
		{
			return 587;
		}
		if (Operators.CompareString(proveedor, "labocenter.cl", TextCompare: false) == 0)
		{
			return 587;
		}
		int result = default;
		return result;
	}
}
