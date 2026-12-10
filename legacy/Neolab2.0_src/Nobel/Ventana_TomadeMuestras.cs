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
public class Ventana_TomadeMuestras : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GBConexion")]
	private GroupBox _GBConexion;

	[AccessedThroughProperty("TBEstadoC")]
	private TextBox _TBEstadoC;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("BConectar")]
	private Button _BConectar;

	[AccessedThroughProperty("TBPuertoC")]
	private TextBox _TBPuertoC;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TBDireccionC")]
	private TextBox _TBDireccionC;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("DGVRegistro")]
	private DataGridView _DGVRegistro;

	[AccessedThroughProperty("TBUsuario")]
	private TextBox _TBUsuario;

	[AccessedThroughProperty("TBEstacion")]
	private TextBox _TBEstacion;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("TBEstadoE")]
	private TextBox _TBEstadoE;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("BEscuchar")]
	private Button _BEscuchar;

	[AccessedThroughProperty("TBPuertoE")]
	private TextBox _TBPuertoE;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("WinSockCliente")]
	private Cliente _WinSockCliente;

	[AccessedThroughProperty("WinSockServer")]
	private Servidor _WinSockServer;

	private string servidorlab;

	private string version;

	private string llegada;

	private int nn;

	private const int indice = 16;

	internal virtual GroupBox GBConexion
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBConexion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBConexion = value;
		}
	}

	internal virtual TextBox TBEstadoC
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEstadoC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEstadoC = value;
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

	internal virtual Button BConectar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BConectar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BConectar != null)
			{
				_BConectar.Click -= BConectar_Click;
			}
			_BConectar = value;
			if (_BConectar != null)
			{
				_BConectar.Click += BConectar_Click;
			}
		}
	}

	internal virtual TextBox TBPuertoC
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPuertoC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPuertoC = value;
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

	internal virtual TextBox TBDireccionC
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDireccionC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDireccionC = value;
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

	internal virtual DataGridView DGVRegistro
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVRegistro;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVRegistro = value;
		}
	}

	internal virtual TextBox TBUsuario
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUsuario;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUsuario = value;
		}
	}

	internal virtual TextBox TBEstacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEstacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEstacion = value;
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button1 != null)
			{
				_Button1.Click -= Button1_Click;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += Button1_Click;
			}
		}
	}

	internal virtual TextBox TBEstadoE
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEstadoE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEstadoE = value;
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

	internal virtual Button BEscuchar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEscuchar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEscuchar != null)
			{
				_BEscuchar.Click -= BEscuchar_Click;
			}
			_BEscuchar = value;
			if (_BEscuchar != null)
			{
				_BEscuchar.Click += BEscuchar_Click;
			}
		}
	}

	internal virtual TextBox TBPuertoE
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPuertoE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPuertoE = value;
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

	public Ventana_TomadeMuestras()
	{
		Load += Conexion_Load;
		__ENCList.Add(new WeakReference(this));
		WinSockCliente = new Cliente();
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
		this.GBConexion = new System.Windows.Forms.GroupBox();
		this.TBEstadoE = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this._BEscuchar = new System.Windows.Forms.Button();
		this._BEscuchar.Click += new System.EventHandler(this.BEscuchar_Click);
		this.TBPuertoE = new System.Windows.Forms.TextBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.TBEstadoC = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this._BConectar = new System.Windows.Forms.Button();
		this._BConectar.Click += new System.EventHandler(this.BConectar_Click);
		this.TBPuertoC = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.TBDireccionC = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.DGVRegistro = new System.Windows.Forms.DataGridView();
		this.TBUsuario = new System.Windows.Forms.TextBox();
		this.TBEstacion = new System.Windows.Forms.TextBox();
		this._Button1 = new System.Windows.Forms.Button();
		this._Button1.Click += new System.EventHandler(this.Button1_Click);
		this.GBConexion.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVRegistro).BeginInit();
		this.SuspendLayout();
		this.GBConexion.BackColor = System.Drawing.Color.Transparent;
		this.GBConexion.Controls.Add(this.TBEstadoE);
		this.GBConexion.Controls.Add(this.Label1);
		this.GBConexion.Controls.Add(this._BEscuchar);
		this.GBConexion.Controls.Add(this.TBPuertoE);
		this.GBConexion.Controls.Add(this.Label5);
		this.GBConexion.Controls.Add(this.TBEstadoC);
		this.GBConexion.Controls.Add(this.Label4);
		this.GBConexion.Controls.Add(this._BConectar);
		this.GBConexion.Controls.Add(this.TBPuertoC);
		this.GBConexion.Controls.Add(this.Label3);
		this.GBConexion.Controls.Add(this.TBDireccionC);
		this.GBConexion.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox gBConexion = this.GBConexion;
		System.Drawing.Point location = new System.Drawing.Point(12, 12);
		gBConexion.Location = location;
		this.GBConexion.Name = "GBConexion";
		System.Windows.Forms.GroupBox gBConexion2 = this.GBConexion;
		System.Drawing.Size size = new System.Drawing.Size(658, 81);
		gBConexion2.Size = size;
		this.GBConexion.TabIndex = 49;
		this.GBConexion.TabStop = false;
		this.GBConexion.Text = "Conexión";
		this.TBEstadoE.BackColor = System.Drawing.SystemColors.Window;
		this.TBEstadoE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEstadoE.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEstadoE = this.TBEstadoE;
		location = new System.Drawing.Point(503, 47);
		tBEstadoE.Location = location;
		this.TBEstadoE.MaxLength = 0;
		this.TBEstadoE.Name = "TBEstadoE";
		System.Windows.Forms.TextBox tBEstadoE2 = this.TBEstadoE;
		size = new System.Drawing.Size(138, 23);
		tBEstadoE2.Size = size;
		this.TBEstadoE.TabIndex = 55;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(453, 51);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(45, 13);
		label2.Size = size;
		this.Label1.TabIndex = 54;
		this.Label1.Text = "Estado";
		this._BEscuchar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bEscuchar = this._BEscuchar;
		location = new System.Drawing.Point(378, 46);
		bEscuchar.Location = location;
		this._BEscuchar.Name = "BEscuchar";
		System.Windows.Forms.Button bEscuchar2 = this._BEscuchar;
		size = new System.Drawing.Size(69, 24);
		bEscuchar2.Size = size;
		this._BEscuchar.TabIndex = 53;
		this._BEscuchar.Text = "Escuchar";
		this._BEscuchar.UseVisualStyleBackColor = true;
		this.TBPuertoE.BackColor = System.Drawing.SystemColors.Window;
		this.TBPuertoE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPuertoE.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPuertoE = this.TBPuertoE;
		location = new System.Drawing.Point(296, 46);
		tBPuertoE.Location = location;
		this.TBPuertoE.MaxLength = 5;
		this.TBPuertoE.Name = "TBPuertoE";
		System.Windows.Forms.TextBox tBPuertoE2 = this.TBPuertoE;
		size = new System.Drawing.Size(72, 23);
		tBPuertoE2.Size = size;
		this.TBPuertoE.TabIndex = 52;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label5;
		location = new System.Drawing.Point(252, 50);
		label3.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label4 = this.Label5;
		size = new System.Drawing.Size(44, 13);
		label4.Size = size;
		this.Label5.TabIndex = 51;
		this.Label5.Text = "Puerto";
		this.TBEstadoC.BackColor = System.Drawing.SystemColors.Window;
		this.TBEstadoC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEstadoC.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEstadoC = this.TBEstadoC;
		location = new System.Drawing.Point(503, 18);
		tBEstadoC.Location = location;
		this.TBEstadoC.MaxLength = 0;
		this.TBEstadoC.Name = "TBEstadoC";
		System.Windows.Forms.TextBox tBEstadoC2 = this.TBEstadoC;
		size = new System.Drawing.Size(138, 23);
		tBEstadoC2.Size = size;
		this.TBEstadoC.TabIndex = 50;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label4;
		location = new System.Drawing.Point(453, 22);
		label5.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label6 = this.Label4;
		size = new System.Drawing.Size(45, 13);
		label6.Size = size;
		this.Label4.TabIndex = 49;
		this.Label4.Text = "Estado";
		this._BConectar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bConectar = this._BConectar;
		location = new System.Drawing.Point(378, 17);
		bConectar.Location = location;
		this._BConectar.Name = "BConectar";
		System.Windows.Forms.Button bConectar2 = this._BConectar;
		size = new System.Drawing.Size(69, 24);
		bConectar2.Size = size;
		this._BConectar.TabIndex = 48;
		this._BConectar.Text = "Conectar";
		this._BConectar.UseVisualStyleBackColor = true;
		this.TBPuertoC.BackColor = System.Drawing.SystemColors.Window;
		this.TBPuertoC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPuertoC.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPuertoC = this.TBPuertoC;
		location = new System.Drawing.Point(296, 17);
		tBPuertoC.Location = location;
		this.TBPuertoC.MaxLength = 5;
		this.TBPuertoC.Name = "TBPuertoC";
		System.Windows.Forms.TextBox tBPuertoC2 = this.TBPuertoC;
		size = new System.Drawing.Size(72, 23);
		tBPuertoC2.Size = size;
		this.TBPuertoC.TabIndex = 47;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(252, 21);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(44, 13);
		label8.Size = size;
		this.Label3.TabIndex = 46;
		this.Label3.Text = "Puerto";
		this.TBDireccionC.BackColor = System.Drawing.SystemColors.Window;
		this.TBDireccionC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBDireccionC.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDireccionC = this.TBDireccionC;
		location = new System.Drawing.Point(84, 17);
		tBDireccionC.Location = location;
		this.TBDireccionC.MaxLength = 15;
		this.TBDireccionC.Name = "TBDireccionC";
		System.Windows.Forms.TextBox tBDireccionC2 = this.TBDireccionC;
		size = new System.Drawing.Size(159, 23);
		tBDireccionC2.Size = size;
		this.TBDireccionC.TabIndex = 45;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label2;
		location = new System.Drawing.Point(18, 21);
		label9.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label10 = this.Label2;
		size = new System.Drawing.Size(60, 13);
		label10.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "Dirección";
		this.DGVRegistro.AllowUserToAddRows = false;
		this.DGVRegistro.AllowUserToDeleteRows = false;
		this.DGVRegistro.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVRegistro = this.DGVRegistro;
		location = new System.Drawing.Point(13, 108);
		dGVRegistro.Location = location;
		this.DGVRegistro.Name = "DGVRegistro";
		this.DGVRegistro.ReadOnly = true;
		System.Windows.Forms.DataGridView dGVRegistro2 = this.DGVRegistro;
		size = new System.Drawing.Size(657, 280);
		dGVRegistro2.Size = size;
		this.DGVRegistro.TabIndex = 50;
		this.TBUsuario.BackColor = System.Drawing.SystemColors.Window;
		this.TBUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUsuario.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUsuario = this.TBUsuario;
		location = new System.Drawing.Point(468, 0);
		tBUsuario.Location = location;
		this.TBUsuario.MaxLength = 50;
		this.TBUsuario.Name = "TBUsuario";
		System.Windows.Forms.TextBox tBUsuario2 = this.TBUsuario;
		size = new System.Drawing.Size(72, 23);
		tBUsuario2.Size = size;
		this.TBUsuario.TabIndex = 51;
		this.TBUsuario.Visible = false;
		this.TBEstacion.BackColor = System.Drawing.SystemColors.Window;
		this.TBEstacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEstacion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEstacion = this.TBEstacion;
		location = new System.Drawing.Point(435, 0);
		tBEstacion.Location = location;
		this.TBEstacion.MaxLength = 5;
		this.TBEstacion.Name = "TBEstacion";
		System.Windows.Forms.TextBox tBEstacion2 = this.TBEstacion;
		size = new System.Drawing.Size(30, 23);
		tBEstacion2.Size = size;
		this.TBEstacion.TabIndex = 52;
		this.TBEstacion.Visible = false;
		System.Windows.Forms.Button button = this._Button1;
		location = new System.Drawing.Point(390, -3);
		button.Location = location;
		this._Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this._Button1;
		size = new System.Drawing.Size(69, 23);
		button2.Size = size;
		this._Button1.TabIndex = 53;
		this._Button1.Text = "Enviar";
		this._Button1.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(681, 400);
		this.ClientSize = size;
		this.Controls.Add(this._Button1);
		this.Controls.Add(this.TBEstacion);
		this.Controls.Add(this.TBUsuario);
		this.Controls.Add(this.DGVRegistro);
		this.Controls.Add(this.GBConexion);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_TomadeMuestras";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Toma de Muestras";
		this.GBConexion.ResumeLayout(false);
		this.GBConexion.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVRegistro).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Conexion_Load(object sender, EventArgs e)
	{
		servidorlab = "Provider=SQLOLEDB;data source=10.10.1.31; initial catalog=labocenter2; user id=sa; password=Labocenter123;";
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			version = MyProject.Forms.Menu00_Base.LVersion.Text;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			version = MyProject.Forms.Menu00_Base.LVersionNeo.Text;
		}
		FijarColumnas();
		TBPuertoC.Text = "1426";
		TBDireccionC.Text = "186.103.220.254";
		TBPuertoE.Text = "3000";
		llegada = "";
	}

	public void FijarColumnas()
	{
		DataGridView dGVRegistro = DGVRegistro;
		dGVRegistro.Columns.Clear();
		dGVRegistro.Columns.Add("Fecha", "Fecha");
		dGVRegistro.Columns[0].Width = 100;
		dGVRegistro.Columns.Add("Agente", "Agente");
		dGVRegistro.Columns[1].Width = 50;
		dGVRegistro.Columns.Add("Operacion", "Operacion");
		dGVRegistro.Columns[2].Width = 400;
		dGVRegistro.Columns.Add("", "");
		dGVRegistro.Columns[3].Width = 20;
		dGVRegistro.RowsDefaultCellStyle.BackColor = Color.White;
		dGVRegistro.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVRegistro = null;
	}

	public void Conectar()
	{
		Cliente winSockCliente = WinSockCliente;
		winSockCliente.IPDelHost = TBDireccionC.Text;
		winSockCliente.PuertoDelHost = TBPuertoC.Text;
		winSockCliente.Conectar();
		winSockCliente = null;
		TBEstadoC.Text = "en línea";
	}

	public void Escuchar()
	{
		Servidor winSockServer = WinSockServer;
		winSockServer.PuertoDeEscucha = TBPuertoE.Text;
		winSockServer.Escuchar();
		winSockServer = null;
		TBEstadoE.Text = "en espera";
	}

	public void ProcesarDatos(string data)
	{
		int length = data.Length;
		int num = 1;
		checked
		{
			while (true)
			{
				int num2 = num;
				int num3 = length;
				if (num2 > num3)
				{
					break;
				}
				if (Operators.CompareString(Strings.Mid(data, num, 3), "MSH", TextCompare: false) == 0)
				{
					data = Strings.Mid(data, num);
					break;
				}
				num++;
			}
			bool flag = false;
			string cedula = "";
			string nombres = "";
			string apellido = "";
			string apellido2 = "";
			string fnacimiento = "";
			string sexo = "";
			int atencion = 0;
			string text = "";
			int num4 = 0;
			string rmedico = "";
			string text2 = "";
			int num5 = 0;
			string[] array = data.Split('\r');
			string[] array2 = array[0].Split('|');
			if ((Information.UBound(array2) >= 8 && ((Operators.CompareString(array2[0], "MSH", TextCompare: false) == 0) & (Operators.CompareString(array2[8], "ORU^O01", TextCompare: false) == 0))) ? true : false)
			{
				flag = true;
			}
			if (Information.UBound(array) >= 1)
			{
				string[] array3 = array[1].Split('|');
				if (Operators.CompareString(array3[0], "PID", TextCompare: false) == 0)
				{
					if (Information.UBound(array3) >= 2)
					{
						string[] array4 = array3[2].Split('^');
						cedula = array4[0];
					}
					if (Information.UBound(array3) >= 5)
					{
						string[] array5 = array3[5].Split('^');
						nombres = array5[0];
						if (Information.UBound(array5) >= 1)
						{
							apellido = array5[1];
						}
						if (Information.UBound(array5) >= 2)
						{
							apellido2 = array5[2];
						}
					}
					if (Information.UBound(array3) >= 7)
					{
						fnacimiento = array3[7];
					}
					if (Information.UBound(array3) >= 8)
					{
						sexo = array3[8];
					}
				}
			}
			if (Information.UBound(array) >= 2)
			{
				string[] array6 = array[2].Split('|');
				if (Operators.CompareString(array6[0], "PV1", TextCompare: false) == 0 && Information.UBound(array6) >= 7)
				{
					string[] array7 = array6[7].Split('^');
					rmedico = array7[0];
					rmedico = Class4.RutconFormato(rmedico);
					if (Information.UBound(array7) >= 1)
					{
						text2 = array7[1];
					}
					if (Information.UBound(array7) >= 2)
					{
						text2 = text2 + " " + array7[2];
					}
				}
			}
			if (Information.UBound(array) >= 3)
			{
				string[] array8 = array[3].Split('|');
				if (Operators.CompareString(array8[0], "ORC", TextCompare: false) == 0)
				{
					if (Information.UBound(array8) >= 2)
					{
						atencion = Conversions.ToInteger(array8[2]);
					}
					if (Information.UBound(array8) >= 4)
					{
						num4 = Conversions.ToInteger(array8[4]);
						if (!Versioned.IsNumeric(num4))
						{
							num4 = Conversions.ToInteger("99");
						}
					}
					if (Information.UBound(array8) >= 9)
					{
						text = array8[9];
					}
				}
			}
			int num6 = Information.UBound(array);
			int num7 = 4;
			string[] array11 = default;
			while (true)
			{
				int num8 = num7;
				int num3 = num6;
				if (num8 > num3)
				{
					break;
				}
				string[] array9 = array[num7].Split('|');
				if (Operators.CompareString(array9[0], "OBR", TextCompare: false) == 0 && Information.UBound(array9) >= 4)
				{
					string[] array10 = array9[4].Split('^');
					array11 = (string[])Utils.CopyArray(array11, new string[num5 + 1]);
					array11[num5] = array10[0];
					num5++;
				}
				num7++;
			}
			string text3 = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00");
			string text4 = DateAndTime.Now.Day.ToString("00") + "." + DateAndTime.Now.Month.ToString("00") + "." + DateAndTime.Now.Year + " " + DateAndTime.Now.Hour.ToString("00") + ":" + DateAndTime.Now.Minute.ToString("00") + ":" + DateAndTime.Now.Second.ToString("00");
			DGVRegistro.Rows.Add(text4, "T.M.=" + num4, atencion.ToString());
			if (flag)
			{
				int unico = Conversions.ToInteger(Conversions.ToString(num4) + atencion.ToString("000000"));
				string tabla = Strings.Mid(text, 1, 6);
				int num9 = IncorporarPaciente(cedula, nombres, apellido, apellido2, sexo, fnacimiento, unico, tabla, atencion, text, Conversions.ToString(num4), rmedico, text2, array11);
				string[] etiquetas = EtiquetasDe(tabla, unico);
				EnviarEtiquetas(atencion, Conversions.ToString(num4), Conversions.ToString(num9), etiquetas);
			}
		}
	}

	public void GrabarLinea(int paciente, string codigo, int unico, int linea, string tabla, int dias, string sexo, string muestra, int costo, int pago, string forma, string prestador, string documento, string fpago, bool pagado, string estado = "Ingresado", string rut = "", string fingreso = "", string ctacte = "", string procedencia = "", string prevision = "", string servicio = "")
	{
		checked
		{
			try
			{
				byte[] array = new byte[51];
				string[] array2 = new string[51];
				string[] array3 = new string[51];
				string[] array4 = new string[51];
				string[] array5 = new string[51];
				string[] array6 = new string[51];
				string[] array7 = new string[51];
				string[] array8 = new string[51];
				string[] array9 = new string[51];
				string[] array10 = new string[51];
				int num = 0;
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + codigo + "' AND (tipo= 'Prestación' OR tipo= 'Característica' OR tipo= 'Antibiótico' OR tipo= 'Bacteria') AND num1= '1' ORDER BY posiciony, posicionx", oleDbConnection);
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
						int num2 = num;
						int num3 = 1;
						int num4 = 0;
						bool flag = false;
						array[num2] = 1;
						array3[num2] = Strings.Left(oleDbDataReader["texto1"].ToString() + "               ", 15);
						array2[num2] = Strings.Left(oleDbDataReader["tipo"].ToString(), 1);
						int num5 = Conversions.ToInteger(oleDbDataReader["elemento"]);
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + codigo + "' AND pertenencia= " + Conversions.ToString(num5) + " ORDER BY linea", oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (oleDbDataReader2.HasRows)
							{
								while (oleDbDataReader2.Read())
								{
									switch (oleDbDataReader2["tipo"].ToString())
									{
									case "Resultado":
										array4[num2] = oleDbDataReader2["texto2"].ToString();
										num3 = Conversions.ToInteger(oleDbDataReader2["numero2"]);
										if (num3 == 0)
										{
											num3 = 1;
										}
										break;
									case "Unidad":
										array5[num2] = oleDbDataReader2["texto1"].ToString();
										break;
									case "Método":
										array7[num2] = oleDbDataReader2["texto1"].ToString();
										break;
									case "Valor de Referencia":
									{
										string rangor = oleDbDataReader2["txt1"].ToString();
										string periodor = oleDbDataReader2["txt2"].ToString();
										string sexor = oleDbDataReader2["txt3"].ToString();
										if (ReferenciaVerificada(sexo, dias, rangor, periodor, sexor))
										{
											if (array[num] != 1)
											{
												array[num] = 2;
											}
											array2[num] = array2[num2];
											array3[num] = array3[num2];
											array6[num] = oleDbDataReader2["txt4"].ToString();
											array8[num2] = oleDbDataReader2["num1"].ToString();
											array9[num2] = oleDbDataReader2["num2"].ToString();
											num++;
											num4++;
											flag = true;
										}
										break;
									}
									}
								}
							}
						}
						array10[num2] = ResultadoAnteriorDe(paciente, unico, codigo, array3[num2], array2[num2]);
						if (!flag)
						{
							num++;
							num4++;
						}
						if (num3 > num4)
						{
							num += num3 - num4;
							int num6 = num - (num3 - num4);
							int num7 = num;
							int num8 = num6;
							while (true)
							{
								int num9 = num8;
								int num10 = num7;
								if (num9 > num10)
								{
									break;
								}
								array[num8] = 2;
								array2[num8] = array2[num2];
								array3[num8] = array3[num2];
								num8++;
							}
						}
						if (num3 >= num4)
						{
							continue;
						}
						int num11 = num - (num4 - num3);
						int num12 = num - 1;
						int num13 = num11;
						while (true)
						{
							int num14 = num13;
							int num10 = num12;
							if (num14 > num10)
							{
								break;
							}
							array4[num13] = "#";
							num13++;
						}
					}
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					string text = "INSERT INTO peticionesL" + tabla + " (unico, linea, examen, obs, muestra, estado, impreso, transmitido, costo, pago, forma, prestador, documento, fpago, alterado, lineas, ";
					int num15 = num;
					int num16 = 1;
					while (true)
					{
						int num17 = num16;
						int num10 = num15;
						if (num17 > num10)
						{
							break;
						}
						text = text + "resultado" + num16 + ", ";
						num16++;
					}
					text += "registro, etiquetas, condicion) ";
					text = text + "VALUES (" + Conversions.ToString(unico) + ", " + Conversions.ToString(linea) + ", '" + codigo + "', '', '" + muestra + "', '" + estado + "', 0, 0, " + Conversions.ToString(costo) + ", " + Conversions.ToString(pago) + ", '" + forma + "', '" + prestador + "', '" + documento + "', '" + fpago + "', 0, " + num + ", '";
					int num18 = num - 1;
					int num19 = 0;
					while (true)
					{
						int num20 = num19;
						int num10 = num18;
						if (num20 > num10)
						{
							break;
						}
						text = text + Conversions.ToString(array[num19]) + "|" + array2[num19] + "|" + array3[num19] + "|" + array4[num19] + "|" + array5[num19] + "|" + array6[num19] + "|" + array7[num19] + "|" + array8[num19] + "|" + array9[num19] + "| |" + array10[num19] + "', '";
						num19++;
					}
					text += "', '', '')";
					OleDbCommand oleDbCommand3 = new OleDbCommand(text, oleDbConnection3);
					oleDbConnection3.Open();
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
					oleDbConnection3.Close();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Grabar Línea", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
	}

	public void GrabarLogPeticiones(string tabla, int unico, int linea, string codigo, string contenido, string detalle, int secuencia)
	{
		try
		{
			string text = Class4.CodigoDeUsuario(TBUsuario.Text);
			contenido = Strings.Left(contenido, 100);
			detalle = Strings.Left(detalle, 500);
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string text2 = "INSERT INTO logsL" + tabla + " (fecha, accion, detalle, unico, linea, usuario, estacion, version, secuencia) ";
			text2 = text2 + "VALUES ('" + Strings.Format(DateAndTime.Now.Year) + Strings.Format(DateAndTime.Now.Month, "00") + Strings.Format(DateAndTime.Now.Day, "00") + Strings.Format(DateAndTime.Now.Hour, "00") + Strings.Format(DateAndTime.Now.Minute, "00") + "', '" + contenido + "', '" + detalle + "', " + Conversions.ToString(unico) + ", " + Conversions.ToString(linea) + ", '" + text + "', '" + TBEstacion.Text + "', '" + version + "', " + Conversions.ToString(secuencia) + ")";
			OleDbCommand oleDbCommand = new OleDbCommand(text2, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void EnviarEtiquetas(int atencion, string sucursal, string orden, string[] etiquetas)
	{
		string text = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00") + DateAndTime.Now.Second.ToString("00");
		string text2 = "MSH|^~\\&|LABOCENTER||||" + text + "||ORU^Q01|" + text + "|P|2.4|\r";
		int num = Information.UBound(etiquetas);
		int num2 = 0;
		checked
		{
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				string text3 = etiquetas[num2] + sucursal + atencion.ToString("000000");
				string text4 = DescripcionDe(etiquetas[num2]);
				text2 = text2 + "ORC|" + (num2 + 1) + "|" + atencion + "|" + orden + "|" + sucursal + "||" + text3 + "^" + text4 + "|||\r";
				num2++;
			}
			WinSockCliente.EnviarDatos(text2);
			string text5 = "c:\\neolab2.0\\data";
			string text6 = "respuesta" + nn + ".txt";
			StreamWriter streamWriter = new StreamWriter(text5 + "\\" + text6);
			streamWriter.WriteLine(text2);
			streamWriter.Flush();
			streamWriter.Close();
			streamWriter.Dispose();
			nn++;
		}
	}

	private void BConectar_Click(object sender, EventArgs e)
	{
		Conectar();
	}

	private void BEscuchar_Click(object sender, EventArgs e)
	{
		Escuchar();
	}

	private void WinSockServer_NuevaConexion(IPEndPoint IDTerminal)
	{
		TBEstadoE.Text = "en línea!";
		string text = DateAndTime.Now.Day.ToString("00") + "." + DateAndTime.Now.Month.ToString("00") + "." + DateAndTime.Now.Year + " " + DateAndTime.Now.Hour.ToString("00") + ":" + DateAndTime.Now.Minute.ToString("00") + ":" + DateAndTime.Now.Second.ToString("00");
		DGVRegistro.Rows.Add(text, "IN: ip=" + IDTerminal.Address.ToString(), "puerto=" + Conversions.ToString(IDTerminal.Port));
	}

	private void WinSockServer_ConexionTerminada(IPEndPoint IDTerminal)
	{
		TBEstadoE.Text = "desconectado!";
		string text = DateAndTime.Now.Day.ToString("00") + "." + DateAndTime.Now.Month.ToString("00") + "." + DateAndTime.Now.Year + " " + DateAndTime.Now.Hour.ToString("00") + ":" + DateAndTime.Now.Minute.ToString("00") + ":" + DateAndTime.Now.Second.ToString("00");
		DGVRegistro.Rows.Add(text, "OUT: ip=" + IDTerminal.Address.ToString(), "puerto=" + Conversions.ToString(IDTerminal.Port));
	}

	private void WinSockServer_DatosRecibidos(IPEndPoint IDTerminal)
	{
		string text = WinSockServer.ObtenerDatos(IDTerminal);
		llegada += text;
		string text2 = "c:\\neolab2.0\\data";
		string text3 = "tms" + nn + ".txt";
		StreamWriter streamWriter = new StreamWriter(text2 + "\\" + text3);
		streamWriter.WriteLine(text);
		streamWriter.Flush();
		streamWriter.Close();
		streamWriter.Dispose();
		checked
		{
			nn++;
			string text4 = DateAndTime.Now.Day.ToString("00") + "." + DateAndTime.Now.Month.ToString("00") + "." + DateAndTime.Now.Year + " " + DateAndTime.Now.Hour.ToString("00") + ":" + DateAndTime.Now.Minute.ToString("00") + ":" + DateAndTime.Now.Second.ToString("00");
			DGVRegistro.Rows.Add(text4, text);
			if (text.Contains("NTE"))
			{
				text3 = "tms-" + nn + ".txt";
				streamWriter = new StreamWriter(text2 + "\\" + text3);
				streamWriter.WriteLine(llegada);
				streamWriter.Flush();
				streamWriter.Close();
				streamWriter.Dispose();
				nn++;
				ProcesarDatos(llegada);
				llegada = "";
				string text5 = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00");
				string text6 = "MSH|^~\\&|LABOCENTER||||" + text5 + "||ACK^R01|1|P|2.4|\r";
				text6 += "MSA|OK|1||||0|\r";
				WinSockServer.EnviarDatos(text6);
			}
		}
	}

	private void WinSockCliente_DatosRecibidos(string entrada)
	{
		string text = "c:\\neolab2.0\\data";
		string text2 = "tmc" + nn + ".txt";
		StreamWriter streamWriter = new StreamWriter(text + "\\" + text2);
		streamWriter.WriteLine(entrada);
		streamWriter.Flush();
		streamWriter.Close();
		streamWriter.Dispose();
		checked
		{
			nn++;
			string text3 = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00");
			string text4 = "MSH|^~\\&|LABOCENTER||||" + text3 + "||ACK^R01|1|P|2.4|\r";
			text4 += "MSA|OK|1||||0|\r";
			WinSockCliente.EnviarDatos(text4);
		}
	}

	private void WinSockCliente_ConexionTerminada()
	{
		TBEstadoC.Text = "desconectado!";
	}

	public string CategoriaDe(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT categoria FROM examenesdefL WHERE codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["categoria"].ToString();
			}
			return string.Empty;
		}
	}

	public string DescripcionDe(object categoria)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * FROM elementosdetL WHERE numero= 4 AND codigo= '", categoria), "'")), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["nombre"].ToString() + "^" + oleDbDataReader["compacto"].ToString();
			}
			return "^";
		}
	}

	public int IdDe(string campo, string texto)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT id FROM pacientesL WHERE " + campo + "= '" + texto + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["id"]);
			}
			return 0;
		}
	}

	public string AsociadoDe(string examen)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM examenesdefL WHERE asociado1= '" + examen + "'", oleDbConnection);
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

	public int CodigoMedico(string campo, string texto)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM elementosdetL WHERE numero= 7 AND " + campo + "= '" + texto + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["codigo"].ToString());
			}
			return Conversions.ToInteger(string.Empty);
		}
	}

	public bool ExisteOrden(int unico)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE unico= " + Conversions.ToString(unico), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool ExisteOrdenExamen(string tabla, int unico, string examen)
	{
		string cmdText = "SELECT linea FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(unico) + " AND examen= '" + examen + "'";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public int SgteLinea(string tabla, int unico)
	{
		int num = 1;
		int result = default;
		int num2;
		int num3;
		do
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT linea FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(unico) + " AND linea= " + Conversions.ToString(num), oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (!oleDbDataReader.HasRows)
				{
					result = num;
					return result;
				}
			}
			num = checked(num + 1);
			num2 = num;
			num3 = 50;
		}
		while (num2 <= num3);
		return result;
	}

	public string CorrelativoBase(string sucursal)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT inicial FROM elementos1L WHERE codigo= '" + sucursal + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToString(Conversions.ToInteger(oleDbDataReader["inicial"]));
			}
			return Conversions.ToString(1);
		}
	}

	public int SgteCorrelativo(string tipo, int dd, int mm, int aa, string sucursal = "")
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = default;
		if (Operators.CompareString(tipo, "paciente", TextCompare: false) == 0)
		{
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'P' AND elemento= '" + sucursal + "'";
		}
		else if (Operators.CompareString(tipo, "gdiario", TextCompare: false) == 0)
		{
			cmdText = "SELECT correlativo FROM correlativosL WHERE tipo= 'GD' AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + sucursal + "'";
		}
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					num = Conversions.ToInteger(oleDbDataReader["correlativo"]) + 1;
				}
			}
			string cmdText2 = default;
			if (num == 0)
			{
				if (Operators.CompareString(tipo, "paciente", TextCompare: false) == 0)
				{
					num = Conversions.ToInteger(sucursal) * 1000000 + 1;
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, ss, elemento) VALUES ('P', " + Conversions.ToString(num) + ", 0, 0, 0, 0, '" + sucursal + "')";
				}
				else if (Operators.CompareString(tipo, "gdiario", TextCompare: false) == 0)
				{
					num = Conversions.ToInteger(CorrelativoBase(sucursal));
					cmdText2 = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, ss, elemento) VALUES ('GD', " + Conversions.ToString(num) + ", " + Conversions.ToString(dd) + ", " + Conversions.ToString(mm) + ", " + Conversions.ToString(aa) + ", 0, '" + sucursal + "')";
				}
			}
			else if (Operators.CompareString(tipo, "paciente", TextCompare: false) == 0)
			{
				cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'P' AND elemento= '" + sucursal + "'";
			}
			else if (Operators.CompareString(tipo, "gdiario", TextCompare: false) == 0)
			{
				cmdText2 = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'GD' AND dd= " + Conversions.ToString(dd) + " AND mm= " + Conversions.ToString(mm) + " AND aa= " + Conversions.ToString(aa) + " AND elemento= '" + sucursal + "'";
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText2, oleDbConnection2);
			oleDbConnection2.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
			return num;
		}
	}

	public int SgteMedico()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM elementosdetL WHERE numero= 7 ORDER BY codigo DESC", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					if (Versioned.IsNumeric(oleDbDataReader["codigo"].ToString()))
					{
						return Conversions.ToInteger((Conversions.ToInteger(oleDbDataReader["codigo"]) + 1).ToString());
					}
					int num = 1001;
					string text = "M" + num;
					while (ExisteMedico(text))
					{
						num++;
						text = "M" + num.ToString("0000");
					}
					return Conversions.ToInteger(text);
				}
				return Conversions.ToInteger("1001");
			}
		}
	}

	public bool ExisteMedico(string medico)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM elementosdetL WHERE numero= 7 AND codigo= '" + medico + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool ReferenciaVerificada(string sexo, int dias, string rangor, string periodor, string sexor)
	{
		if (Operators.CompareString(periodor, "", TextCompare: false) == 0)
		{
			if ((Operators.CompareString(sexor, "", TextCompare: false) == 0) | (Operators.CompareString(sexor, sexo, TextCompare: false) == 0))
			{
				return true;
			}
			return false;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int length = rangor.Length;
		int num5 = 1;
		checked
		{
			while (true)
			{
				int num6 = num5;
				int num7 = length;
				if (num6 > num7)
				{
					break;
				}
				if ((Operators.CompareString(Strings.Mid(rangor, num5, 1), "-", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(rangor, num5, 1), "/", TextCompare: false) == 0))
				{
					num3 = Conversions.ToInteger(Strings.Left(rangor, num5 - 1).Trim());
					num4 = Conversions.ToInteger(Strings.Right(rangor, rangor.Length - num5).Trim());
					break;
				}
				num5++;
			}
			int num8 = 0;
			if (Operators.CompareString(periodor, "Días", TextCompare: false) == 0)
			{
				num8 = 1;
			}
			if (Operators.CompareString(periodor, "Semanas", TextCompare: false) == 0)
			{
				num8 = 7;
			}
			if (Operators.CompareString(periodor, "Meses", TextCompare: false) == 0)
			{
				num8 = 31;
			}
			if (Operators.CompareString(periodor, "Años", TextCompare: false) == 0)
			{
				num8 = 365;
			}
			num = num3 * num8;
			num2 = num4 * num8 - 1;
			if ((dias >= num) & (dias <= num2))
			{
				if ((Operators.CompareString(sexor, "", TextCompare: false) == 0) | (Operators.CompareString(sexor, sexo, TextCompare: false) == 0))
				{
					return true;
				}
				return false;
			}
			bool result = default;
			return result;
		}
	}

	public string ResultadoAnteriorDe(int paciente, int unico, string examen, string parametro, string tipo)
	{
		checked
		{
			string result;
			try
			{
				string right = "1|" + tipo + "|" + parametro;
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE idpaciente= " + Conversions.ToString(paciente) + " AND unico< " + Conversions.ToString(unico) + " ORDER BY unico DESC", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						while (oleDbDataReader.Read())
						{
							string text = oleDbDataReader["tabla"].ToString();
							int num = Conversions.ToInteger(oleDbDataReader["unico"]);
							string text2 = "          [" + Strings.Format(Conversions.ToInteger(oleDbDataReader["dd"]), "00") + "." + Strings.Format(Conversions.ToInteger(oleDbDataReader["mm"]), "00") + "." + oleDbDataReader["aa"].ToString() + "]";
							OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM peticionesL" + oleDbDataReader["tabla"].ToString() + " WHERE (examen= '" + examen + "' OR examen= '" + parametro + "') AND unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND estado<> 'Eliminado'", oleDbConnection);
							using (oleDbConnection2)
							{
								oleDbConnection2.Open();
								OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
								if (!oleDbDataReader2.HasRows)
								{
									goto end_IL_01f4;
								}
								oleDbDataReader2.Read();
								int num2 = 1;
								while (true)
								{
									string text3 = oleDbDataReader2[num2 + 16].ToString();
									if (Operators.CompareString(Strings.Mid(text3, 1, 19), right, TextCompare: false) == 0)
									{
										int i;
										for (i = 21; (Operators.CompareString(Strings.Mid(text3, i, 1), "|", TextCompare: false) != 0) & (i < text3.Length); i++)
										{
										}
										result = ((i <= 21) ? string.Empty : (Strings.Mid(Strings.Mid(text3, 21, i - 21), 1, 28) + text2));
										break;
									}
									num2++;
									int num3 = num2;
									int num4 = 50;
									if (num3 <= num4)
									{
										continue;
									}
									goto end_IL_01f4;
								}
								goto end_IL_0002;
								end_IL_01f4:;
							}
						}
					}
				}
				result = string.Empty;
				end_IL_0002:;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				result = string.Empty;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	public int IncorporarPaciente(string cedula, string nombres, string apellido1, string apellido2, string sexo, string fnacimiento, int unico, string tabla, int atencion, string fingreso, string sucursal, string rmedico, string nmedico, string[] examenes)
	{
		cedula = Class4.RutconFormato(cedula);
		string text = (nombres + " " + apellido1 + " " + apellido2).Trim().ToUpper();
		fnacimiento = Strings.Mid(fnacimiento, 7, 2) + "." + Strings.Mid(fnacimiento, 5, 2) + "." + Strings.Mid(fnacimiento, 1, 4);
		string text2 = "";
		if (Operators.CompareString(sexo, "M", TextCompare: false) == 0)
		{
			sexo = "Masculino";
		}
		if (Operators.CompareString(sexo, "F", TextCompare: false) == 0)
		{
			sexo = "Femenino";
		}
		int num = IdDe("cedula", cedula);
		if (num == 0)
		{
			num = SgteCorrelativo("paciente", 0, 0, 0, sucursal);
			string text3 = DateAndTime.Now.Day.ToString("00") + "." + DateAndTime.Now.Month.ToString("00") + "." + DateAndTime.Now.Year;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string text4 = "INSERT INTO pacientesL (id, cedula, nombre, sexo, fnacimiento, edad, elemento11, elemento12, elemento13, elemento14, elemento15, fingreso) ";
			text4 = text4 + "VALUES (" + Conversions.ToString(num) + ", '" + cedula + "', '" + text + "', '" + sexo + "', '" + fnacimiento + "', '" + text2 + "', '', '', '', '', '', '" + text3 + "')";
			OleDbCommand oleDbCommand = new OleDbCommand(text4, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
		}
		int dias = Class4.DiasCumplidos(fnacimiento, text2);
		string text5 = Conversions.ToString(CodigoMedico("compacto", rmedico));
		if (Operators.CompareString(text5, "", TextCompare: false) == 0)
		{
			text5 = Conversions.ToString(SgteMedico());
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			string text6 = "INSERT INTO elementosdetL (numero, codigo, nombre, compacto) ";
			text6 = text6 + "VALUES (7, '" + text5 + "', '" + nmedico + "', '" + rmedico + "')";
			OleDbCommand oleDbCommand2 = new OleDbCommand(text6, oleDbConnection2);
			oleDbConnection2.Open();
			object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
		}
		int num2 = Conversions.ToInteger(fingreso.Substring(0, 4));
		int num3 = Conversions.ToInteger(fingreso.Substring(4, 2));
		int num4 = Conversions.ToInteger(fingreso.Substring(6, 2));
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		int num10 = 0;
		int num11 = 0;
		int num12 = SgteCorrelativo("gdiario", num4, num3, num2, sucursal);
		checked
		{
			if (!ExisteOrden(unico))
			{
				string text7 = fingreso.Substring(6, 2) + "." + fingreso.Substring(4, 2) + "." + fingreso.Substring(0, 4);
				int num13 = Conversions.ToInteger(fingreso.Substring(0, 8));
				string text8 = fingreso.Substring(8, 2) + ":" + fingreso.Substring(10, 2);
				string text9 = num13.ToString();
				string str = text8;
				string text10 = num13.ToString();
				string str2 = text8;
				string text11 = Strings.Mid(text8, 1, 2) + Strings.Mid(text8, 4, 2) + text9 + Strings.Mid(str, 1, 2) + Strings.Mid(str, 4, 2) + text10 + Strings.Mid(str2, 1, 2) + Strings.Mid(str2, 4, 2);
				int num14 = num2 * 10000 + num3 * 100 + num4;
				int num15 = 0;
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				string text12 = "INSERT INTO ordenesL (unico, diario, semanal, mensual, anual, gunico, gdiario, gsemanal, gmensual, ganual, externo, manual, dd, mm, aa, ss, idpaciente, tabla, fabsoluta) ";
				text12 = text12 + "VALUES (" + Conversions.ToString(unico) + ", " + Conversions.ToString(num5) + ", 0, " + Conversions.ToString(num6) + ", " + Conversions.ToString(num7) + ", " + Conversions.ToString(num8) + ", " + Conversions.ToString(num12) + ", 0, " + Conversions.ToString(num9) + ", " + Conversions.ToString(num10) + ", " + Conversions.ToString(atencion) + ", " + Conversions.ToString(num11) + ", " + Conversions.ToString(num4) + ", " + Conversions.ToString(num3) + ", " + Conversions.ToString(num2) + ", " + Conversions.ToString(num15) + ", " + Conversions.ToString(num) + ", '" + tabla + "', " + Conversions.ToString(num14) + ")";
				OleDbCommand oleDbCommand3 = new OleDbCommand(text12, oleDbConnection3);
				oleDbConnection3.Open();
				object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				oleDbConnection3.Close();
				string text13 = "INSERT INTO ordenesL" + tabla + " (idpaciente, fatencion, fh3d, fecha, unico, elemento1, elemento5, elemento6, elemento7, elemento8, elemento9, elemento10, elemento16, cuenta, obs, urgente, estado, examenes, transmitidos, validados, indiceweb) ";
				text13 = text13 + "VALUES (" + Conversions.ToString(num) + ", " + Conversions.ToString(num13) + ", '" + text11 + "', '" + text7 + "', " + Conversions.ToString(unico) + ", '" + sucursal + "', '', '', '" + text5 + "', '', '', '', '', '', '', 0, 'Procesado', 0, 0, 0, 0)";
				OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand4 = new OleDbCommand(text13, oleDbConnection4);
				oleDbConnection4.Open();
				object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
				oleDbConnection4.Close();
			}
			bool flag = false;
			int num16 = Information.UBound(examenes);
			int num17 = 0;
			while (true)
			{
				int num18 = num17;
				int num19 = num16;
				if (num18 > num19)
				{
					break;
				}
				string text14 = AsociadoDe(examenes[num17]);
				if (Operators.CompareString(text14, "", TextCompare: false) != 0 && !ExisteOrdenExamen(tabla, unico, text14))
				{
					int costo = 0;
					int pago = 0;
					string forma = "";
					string prestador = "";
					string documento = "";
					string fpago = "";
					string muestra = "0";
					bool pagado = false;
					int linea = SgteLinea(tabla, unico);
					GrabarLinea(num, text14, unico, linea, tabla, dias, sexo, muestra, costo, pago, forma, prestador, documento, fpago, pagado);
					GrabarLogPeticiones(tabla, unico, linea, text14, "Ingreso de Examen", "[" + text14 + "]", 1);
				}
				num17++;
			}
			return num12;
		}
	}

	public string[] EtiquetasDe(string tabla, int unico)
	{
		checked
		{
			string[] result = default;
			try
			{
				int num = 0;
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM peticionesL" + tabla + " WHERE unico= " + Conversions.ToString(unico) + " AND estado<> 'Eliminado'", oleDbConnection);
				string[] array = default;
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						while (oleDbDataReader.Read())
						{
							string text = oleDbDataReader["examen"].ToString();
							bool flag = false;
							string text2 = CategoriaDe(text);
							if (Operators.CompareString(text2, "", TextCompare: false) != 0)
							{
								if (array != null)
								{
									int num2 = Array.IndexOf(array, text2);
									if (num2 == -1)
									{
										array = (string[])Utils.CopyArray(array, new string[num + 1]);
										array[num] = text2;
										num++;
										flag = true;
									}
								}
								else
								{
									array = (string[])Utils.CopyArray(array, new string[num + 1]);
									array[num] = text2;
									num++;
									flag = true;
								}
							}
							if (flag)
							{
								continue;
							}
							OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + text + "' AND (tipo= 'Prestación' OR tipo= 'Característica' OR tipo= 'Antibiótico') AND num1= '1'", oleDbConnection2);
							using (oleDbConnection2)
							{
								oleDbConnection2.Open();
								OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
								if (!oleDbDataReader2.HasRows)
								{
									continue;
								}
								while (oleDbDataReader2.Read())
								{
									string codigo = oleDbDataReader2["texto1"].ToString();
									text2 = CategoriaDe(codigo);
									if (Operators.CompareString(text2, "", TextCompare: false) == 0)
									{
										continue;
									}
									if (array != null)
									{
										int num3 = Array.IndexOf(array, text2);
										if (num3 == -1)
										{
											array = (string[])Utils.CopyArray(array, new string[num + 1]);
											array[num] = text2;
											num++;
										}
									}
									else
									{
										array = (string[])Utils.CopyArray(array, new string[num + 1]);
										array[num] = text2;
										num++;
									}
								}
							}
						}
					}
				}
				result = array;
				return result;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			return result;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		StreamReader streamReader = new StreamReader("c:\\neolab2.0\\data\\hl7.hl7");
		string data = streamReader.ReadToEnd();
		ProcesarDatos(data);
	}
}
