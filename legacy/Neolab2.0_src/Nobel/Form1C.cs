using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Nobel;

[DesignerGenerated]
public class Form1C : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtIp")]
	private TextBox _txtIp;

	[AccessedThroughProperty("txtPuerto")]
	private TextBox _txtPuerto;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnConectar")]
	private Button _btnConectar;

	[AccessedThroughProperty("btnEnviarMensaje")]
	private Button _btnEnviarMensaje;

	[AccessedThroughProperty("txtMensaje")]
	private TextBox _txtMensaje;

	[AccessedThroughProperty("WinSockCliente")]
	private Cliente _WinSockCliente;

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

	internal virtual TextBox txtIp
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtIp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtIp = value;
		}
	}

	internal virtual TextBox txtPuerto
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPuerto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPuerto = value;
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

	internal virtual Button btnConectar
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnConectar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_btnConectar != null)
			{
				_btnConectar.Click -= btnConectar_Click;
			}
			_btnConectar = value;
			if (_btnConectar != null)
			{
				_btnConectar.Click += btnConectar_Click;
			}
		}
	}

	internal virtual Button btnEnviarMensaje
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnEnviarMensaje;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_btnEnviarMensaje != null)
			{
				_btnEnviarMensaje.Click -= btnEnviarMensaje_Click;
			}
			_btnEnviarMensaje = value;
			if (_btnEnviarMensaje != null)
			{
				_btnEnviarMensaje.Click += btnEnviarMensaje_Click;
			}
		}
	}

	internal virtual TextBox txtMensaje
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMensaje;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMensaje = value;
		}
	}

	protected virtual Cliente WinSockCliente
	{
		[DebuggerNonUserCode]
		get
		{
			return _WinSockCliente;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_WinSockCliente != null)
			{
				_WinSockCliente.ConexionTerminada -= WinSockCliente_ConexionTerminada;
				_WinSockCliente.DatosRecibidos -= WinSockCliente_DatosRecibidos;
			}
			_WinSockCliente = value;
			if (_WinSockCliente != null)
			{
				_WinSockCliente.ConexionTerminada += WinSockCliente_ConexionTerminada;
				_WinSockCliente.DatosRecibidos += WinSockCliente_DatosRecibidos;
			}
		}
	}

	public Form1C()
	{
		Closing += Form1_Closing;
		__ENCList.Add(new WeakReference(this));
		WinSockCliente = new Cliente();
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
		this.txtIp = new System.Windows.Forms.TextBox();
		this.txtPuerto = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this._btnConectar = new System.Windows.Forms.Button();
		this._btnConectar.Click += new System.EventHandler(this.btnConectar_Click);
		this._btnEnviarMensaje = new System.Windows.Forms.Button();
		this._btnEnviarMensaje.Click += new System.EventHandler(this.btnEnviarMensaje_Click);
		this.txtMensaje = new System.Windows.Forms.TextBox();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(49, 32);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(17, 13);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "IP";
		System.Windows.Forms.TextBox textBox = this.txtIp;
		location = new System.Drawing.Point(94, 29);
		textBox.Location = location;
		this.txtIp.Name = "txtIp";
		System.Windows.Forms.TextBox textBox2 = this.txtIp;
		size = new System.Drawing.Size(116, 20);
		textBox2.Size = size;
		this.txtIp.TabIndex = 1;
		System.Windows.Forms.TextBox textBox3 = this.txtPuerto;
		location = new System.Drawing.Point(94, 55);
		textBox3.Location = location;
		this.txtPuerto.Name = "txtPuerto";
		System.Windows.Forms.TextBox textBox4 = this.txtPuerto;
		size = new System.Drawing.Size(116, 20);
		textBox4.Size = size;
		this.txtPuerto.TabIndex = 3;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(49, 58);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(38, 13);
		label4.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "Puerto";
		System.Windows.Forms.Button button = this._btnConectar;
		location = new System.Drawing.Point(115, 91);
		button.Location = location;
		this._btnConectar.Name = "btnConectar";
		System.Windows.Forms.Button button2 = this._btnConectar;
		size = new System.Drawing.Size(73, 21);
		button2.Size = size;
		this._btnConectar.TabIndex = 4;
		this._btnConectar.Text = "Conectar";
		this._btnConectar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this._btnEnviarMensaje;
		location = new System.Drawing.Point(115, 205);
		button3.Location = location;
		this._btnEnviarMensaje.Name = "btnEnviarMensaje";
		System.Windows.Forms.Button button4 = this._btnEnviarMensaje;
		size = new System.Drawing.Size(73, 21);
		button4.Size = size;
		this._btnEnviarMensaje.TabIndex = 5;
		this._btnEnviarMensaje.Text = "Enviar";
		this._btnEnviarMensaje.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox5 = this.txtMensaje;
		location = new System.Drawing.Point(12, 179);
		textBox5.Location = location;
		this.txtMensaje.Name = "txtMensaje";
		System.Windows.Forms.TextBox textBox6 = this.txtMensaje;
		size = new System.Drawing.Size(260, 20);
		textBox6.Size = size;
		this.txtMensaje.TabIndex = 6;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(284, 261);
		this.ClientSize = size;
		this.Controls.Add(this.txtMensaje);
		this.Controls.Add(this._btnEnviarMensaje);
		this.Controls.Add(this._btnConectar);
		this.Controls.Add(this.txtPuerto);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.txtIp);
		this.Controls.Add(this.Label1);
		this.Name = "Form1C";
		this.Text = "Form1C";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnConectar_Click(object sender, EventArgs e)
	{
		Cliente winSockCliente = WinSockCliente;
		winSockCliente.IPDelHost = txtIp.Text;
		winSockCliente.PuertoDelHost = txtPuerto.Text;
		winSockCliente.Conectar();
		txtIp.Enabled = false;
		txtPuerto.Enabled = false;
		btnConectar.Enabled = false;
		btnEnviarMensaje.Enabled = true;
		txtMensaje.Enabled = true;
		winSockCliente = null;
	}

	private void WinSockCliente_DatosRecibidos(string datos)
	{
		Interaction.MsgBox("El servidor envio el siguiente mensaje: " + datos);
	}

	private void WinSockCliente_ConexionTerminada()
	{
		Interaction.MsgBox("Finalizo la conexion");
		txtIp.Enabled = true;
		txtPuerto.Enabled = true;
		btnConectar.Enabled = true;
		btnEnviarMensaje.Enabled = false;
		txtMensaje.Enabled = false;
	}

	private void btnEnviarMensaje_Click(object sender, EventArgs e)
	{
		WinSockCliente.EnviarDatos(txtMensaje.Text);
	}

	private void Form1_Closing(object sender, CancelEventArgs e)
	{
		ProjectData.EndApp();
	}
}
