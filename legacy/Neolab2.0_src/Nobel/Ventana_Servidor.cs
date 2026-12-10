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
public class Ventana_Servidor : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("BUtilizar")]
	private Button _BUtilizar;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("TBUbicacion")]
	private TextBox _TBUbicacion;

	[AccessedThroughProperty("TBOk")]
	private TextBox _TBOk;

	[AccessedThroughProperty("TBClave")]
	private TextBox _TBClave;

	[AccessedThroughProperty("TBUsuario")]
	private TextBox _TBUsuario;

	[AccessedThroughProperty("TBBase")]
	private TextBox _TBBase;

	[AccessedThroughProperty("LServidor")]
	private Label _LServidor;

	private string servidorlab;

	internal virtual Button BUtilizar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BUtilizar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BUtilizar != null)
			{
				_BUtilizar.Click -= BUtilizar_Click;
			}
			_BUtilizar = value;
			if (_BUtilizar != null)
			{
				_BUtilizar.Click += BUtilizar_Click;
			}
		}
	}

	internal virtual Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual TextBox TBUbicacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUbicacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBUbicacion = value;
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

	internal virtual TextBox TBBase
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBBase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBBase = value;
		}
	}

	internal virtual Label LServidor
	{
		[DebuggerNonUserCode]
		get
		{
			return _LServidor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LServidor = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_Servidor()
	{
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
		this._BUtilizar = new System.Windows.Forms.Button();
		this._BUtilizar.Click += new System.EventHandler(this.BUtilizar_Click);
		this.Label19 = new System.Windows.Forms.Label();
		this.TBUbicacion = new System.Windows.Forms.TextBox();
		this.TBOk = new System.Windows.Forms.TextBox();
		this.TBClave = new System.Windows.Forms.TextBox();
		this.TBUsuario = new System.Windows.Forms.TextBox();
		this.TBBase = new System.Windows.Forms.TextBox();
		this.LServidor = new System.Windows.Forms.Label();
		this.SuspendLayout();
		this._BUtilizar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bUtilizar = this._BUtilizar;
		System.Drawing.Point location = new System.Drawing.Point(172, 82);
		bUtilizar.Location = location;
		this._BUtilizar.Name = "BUtilizar";
		System.Windows.Forms.Button bUtilizar2 = this._BUtilizar;
		System.Drawing.Size size = new System.Drawing.Size(71, 24);
		bUtilizar2.Size = size;
		this._BUtilizar.TabIndex = 42;
		this._BUtilizar.Text = "Utilizar";
		this._BUtilizar.UseVisualStyleBackColor = true;
		this.Label19.AutoSize = true;
		this.Label19.BackColor = System.Drawing.Color.Transparent;
		this.Label19.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label19;
		location = new System.Drawing.Point(27, 28);
		label.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label2 = this.Label19;
		size = new System.Drawing.Size(177, 13);
		label2.Size = size;
		this.Label19.TabIndex = 40;
		this.Label19.Text = "Nueva Ubicación de Servidor:";
		this.TBUbicacion.BackColor = System.Drawing.SystemColors.Window;
		this.TBUbicacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUbicacion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUbicacion = this.TBUbicacion;
		location = new System.Drawing.Point(125, 50);
		tBUbicacion.Location = location;
		this.TBUbicacion.MaxLength = 50;
		this.TBUbicacion.Name = "TBUbicacion";
		System.Windows.Forms.TextBox tBUbicacion2 = this.TBUbicacion;
		size = new System.Drawing.Size(159, 23);
		tBUbicacion2.Size = size;
		this.TBUbicacion.TabIndex = 41;
		System.Windows.Forms.TextBox tBOk = this.TBOk;
		location = new System.Drawing.Point(278, 12);
		tBOk.Location = location;
		this.TBOk.Name = "TBOk";
		System.Windows.Forms.TextBox tBOk2 = this.TBOk;
		size = new System.Drawing.Size(41, 21);
		tBOk2.Size = size;
		this.TBOk.TabIndex = 43;
		this.TBOk.Visible = false;
		this.TBClave.BackColor = System.Drawing.SystemColors.Window;
		this.TBClave.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBClave.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBClave = this.TBClave;
		location = new System.Drawing.Point(241, 112);
		tBClave.Location = location;
		this.TBClave.MaxLength = 50;
		this.TBClave.Name = "TBClave";
		System.Windows.Forms.TextBox tBClave2 = this.TBClave;
		size = new System.Drawing.Size(89, 23);
		tBClave2.Size = size;
		this.TBClave.TabIndex = 48;
		this.TBClave.UseSystemPasswordChar = true;
		this.TBClave.Visible = false;
		this.TBUsuario.BackColor = System.Drawing.SystemColors.Window;
		this.TBUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBUsuario.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUsuario = this.TBUsuario;
		location = new System.Drawing.Point(128, 112);
		tBUsuario.Location = location;
		this.TBUsuario.MaxLength = 50;
		this.TBUsuario.Name = "TBUsuario";
		System.Windows.Forms.TextBox tBUsuario2 = this.TBUsuario;
		size = new System.Drawing.Size(107, 23);
		tBUsuario2.Size = size;
		this.TBUsuario.TabIndex = 47;
		this.TBUsuario.Visible = false;
		this.TBBase.BackColor = System.Drawing.SystemColors.Window;
		this.TBBase.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBBase.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBBase = this.TBBase;
		location = new System.Drawing.Point(1, 112);
		tBBase.Location = location;
		this.TBBase.MaxLength = 50;
		this.TBBase.Name = "TBBase";
		System.Windows.Forms.TextBox tBBase2 = this.TBBase;
		size = new System.Drawing.Size(159, 23);
		tBBase2.Size = size;
		this.TBBase.TabIndex = 46;
		this.TBBase.Visible = false;
		this.LServidor.AutoSize = true;
		System.Windows.Forms.Label lServidor = this.LServidor;
		location = new System.Drawing.Point(12, 9);
		lServidor.Location = location;
		this.LServidor.Name = "LServidor";
		System.Windows.Forms.Label lServidor2 = this.LServidor;
		size = new System.Drawing.Size(13, 13);
		lServidor2.Size = size;
		this.LServidor.TabIndex = 50;
		this.LServidor.Text = "?";
		this.LServidor.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(331, 138);
		this.ClientSize = size;
		this.Controls.Add(this.LServidor);
		this.Controls.Add(this.TBClave);
		this.Controls.Add(this.TBUsuario);
		this.Controls.Add(this.TBBase);
		this.Controls.Add(this.TBOk);
		this.Controls.Add(this._BUtilizar);
		this.Controls.Add(this.Label19);
		this.Controls.Add(this.TBUbicacion);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MinimizeBox = false;
		this.Name = "Ventana_Servidor";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Dato requerido";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void BUtilizar_Click(object sender, EventArgs e)
	{
		try
		{
			servidorlab = "Provider=SQLOLEDB; data source=" + TBUbicacion.Text + "; initial catalog= " + TBBase.Text + "; user id= " + TBUsuario.Text + "; password= " + TBClave.Text + ";";
			bool flag = true;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT table_name FROM information_schema.tables WHERE table_type= 'base table'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						string left = oleDbDataReader["table_name"].ToString();
						if (Operators.CompareString(left, "parametrosgloL", TextCompare: false) == 0)
						{
							flag = false;
							break;
						}
					}
				}
			}
			if (flag)
			{
				MessageBox.Show("No se encuentra base de datos en la ubicación indicada!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				TBUbicacion.Focus();
				return;
			}
			string ruta = default;
			string archivo = default;
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				ruta = MyProject.Forms.Menu00_Base.LUnidad.Text + ":\\nobel1.0";
				archivo = "nobel.lab";
			}
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				ruta = MyProject.Forms.Menu00_Base.LUnidad.Text + ":\\neolab2.0";
				archivo = "neolab.lab";
			}
			Class4.EscribirUbicacion2(ruta, archivo, "SQL", TBUbicacion.Text, TBBase.Text, TBUsuario.Text, TBClave.Text);
			TBOk.Text = "ok";
			Hide();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("No se encuentra base de datos en la ubicación indicada!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBUbicacion.Focus();
			ProjectData.ClearProjectError();
		}
	}
}
