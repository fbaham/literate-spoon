using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Nobel;

[DesignerGenerated]
public class Form1S : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("btnEnviarMensaje")]
	private Button _btnEnviarMensaje;

	[AccessedThroughProperty("txtMensaje")]
	private TextBox _txtMensaje;

	[AccessedThroughProperty("WinSockServer")]
	private Servidor _WinSockServer;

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

	protected virtual Servidor WinSockServer
	{
		[DebuggerNonUserCode]
		get
		{
			return _WinSockServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_WinSockServer != null)
			{
				_WinSockServer.DatosRecibidos -= WinSockServer_DatosRecibidos;
				_WinSockServer.ConexionTerminada -= WinSockServer_ConexionTerminada;
				_WinSockServer.NuevaConexion -= WinSockServer_NuevaConexion;
			}
			_WinSockServer = value;
			if (_WinSockServer != null)
			{
				_WinSockServer.DatosRecibidos += WinSockServer_DatosRecibidos;
				_WinSockServer.ConexionTerminada += WinSockServer_ConexionTerminada;
				_WinSockServer.NuevaConexion += WinSockServer_NuevaConexion;
			}
		}
	}

	public Form1S()
	{
		Load += Form1_Load;
		__ENCList.Add(new WeakReference(this));
		WinSockServer = new Servidor();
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
		this._btnEnviarMensaje = new System.Windows.Forms.Button();
		this._btnEnviarMensaje.Click += new System.EventHandler(this.btnEnviarMensaje_Click);
		this.txtMensaje = new System.Windows.Forms.TextBox();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this._btnEnviarMensaje;
		System.Drawing.Point location = new System.Drawing.Point(98, 179);
		button.Location = location;
		this._btnEnviarMensaje.Name = "btnEnviarMensaje";
		System.Windows.Forms.Button button2 = this._btnEnviarMensaje;
		System.Drawing.Size size = new System.Drawing.Size(79, 23);
		button2.Size = size;
		this._btnEnviarMensaje.TabIndex = 0;
		this._btnEnviarMensaje.Text = "Enviar";
		this._btnEnviarMensaje.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtMensaje;
		location = new System.Drawing.Point(12, 103);
		textBox.Location = location;
		this.txtMensaje.Name = "txtMensaje";
		System.Windows.Forms.TextBox textBox2 = this.txtMensaje;
		size = new System.Drawing.Size(260, 20);
		textBox2.Size = size;
		this.txtMensaje.TabIndex = 1;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(284, 261);
		this.ClientSize = size;
		this.Controls.Add(this.txtMensaje);
		this.Controls.Add(this._btnEnviarMensaje);
		this.Name = "Form1S";
		this.Text = "Form1S";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Form1_Load(object sender, EventArgs e)
	{
		Servidor winSockServer = WinSockServer;
		winSockServer.PuertoDeEscucha = Conversions.ToString(8050);
		winSockServer.Escuchar();
		winSockServer = null;
	}

	private void WinSockServer_NuevaConexion(IPEndPoint IDTerminal)
	{
		Interaction.MsgBox("Se ha conectado un nuevo cliente desde la IP= " + IDTerminal.Address.ToString() + ",Puerto = " + Conversions.ToString(IDTerminal.Port));
	}

	private void WinSockServer_ConexionTerminada(IPEndPoint IDTerminal)
	{
		Interaction.MsgBox("Se ha desconectado el cliente desde la IP= " + IDTerminal.Address.ToString() + ",Puerto = " + Conversions.ToString(IDTerminal.Port));
	}

	private void WinSockServer_DatosRecibidos(IPEndPoint IDTerminal)
	{
		Interaction.MsgBox("Nuevo mensaje desde el cliente de la IP= " + IDTerminal.Address.ToString() + ",Puerto = " + Conversions.ToString(IDTerminal.Port));
		Interaction.MsgBox(WinSockServer.ObtenerDatos(IDTerminal));
	}

	private void btnEnviarMensaje_Click(object sender, EventArgs e)
	{
		WinSockServer.EnviarDatos(txtMensaje.Text);
	}
}
