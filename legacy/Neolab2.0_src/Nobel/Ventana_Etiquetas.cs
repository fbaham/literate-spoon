using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO.Ports;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_Etiquetas : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GBPrueba")]
	private GroupBox _GBPrueba;

	[AccessedThroughProperty("BImprimir")]
	private Button _BImprimir;

	[AccessedThroughProperty("TBEtq")]
	private TextBox _TBEtq;

	[AccessedThroughProperty("CHSoloCB")]
	private CheckBox _CHSoloCB;

	[AccessedThroughProperty("TBPuerto")]
	private TextBox _TBPuerto;

	[AccessedThroughProperty("SerialPort1")]
	private SerialPort _SerialPort1;

	[AccessedThroughProperty("TBPosX")]
	private TextBox _TBPosX;

	[AccessedThroughProperty("TBPosY")]
	private TextBox _TBPosY;

	[AccessedThroughProperty("TBExpX")]
	private TextBox _TBExpX;

	[AccessedThroughProperty("TBExpY")]
	private TextBox _TBExpY;

	[AccessedThroughProperty("TBERot")]
	private TextBox _TBERot;

	[AccessedThroughProperty("BLimpiar")]
	private Button _BLimpiar;

	private string servidorlab;

	internal virtual GroupBox GBPrueba
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBPrueba;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBPrueba = value;
		}
	}

	internal virtual Button BImprimir
	{
		[DebuggerNonUserCode]
		get
		{
			return _BImprimir;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BImprimir != null)
			{
				_BImprimir.Click -= BImprimir_Click;
			}
			_BImprimir = value;
			if (_BImprimir != null)
			{
				_BImprimir.Click += BImprimir_Click;
			}
		}
	}

	internal virtual TextBox TBEtq
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEtq;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBEtq != null)
			{
				_TBEtq.KeyPress -= TBEtq_KeyPress;
			}
			_TBEtq = value;
			if (_TBEtq != null)
			{
				_TBEtq.KeyPress += TBEtq_KeyPress;
			}
		}
	}

	internal virtual CheckBox CHSoloCB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSoloCB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHSoloCB = value;
		}
	}

	internal virtual TextBox TBPuerto
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPuerto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPuerto = value;
		}
	}

	internal virtual SerialPort SerialPort1
	{
		[DebuggerNonUserCode]
		get
		{
			return _SerialPort1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SerialPort1 = value;
		}
	}

	internal virtual TextBox TBPosX
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPosX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPosX = value;
		}
	}

	internal virtual TextBox TBPosY
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPosY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPosY = value;
		}
	}

	internal virtual TextBox TBExpX
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBExpX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBExpX = value;
		}
	}

	internal virtual TextBox TBExpY
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBExpY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBExpY = value;
		}
	}

	internal virtual TextBox TBERot
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBERot;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBERot = value;
		}
	}

	internal virtual Button BLimpiar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BLimpiar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BLimpiar != null)
			{
				_BLimpiar.Click -= BLimpiar_Click;
			}
			_BLimpiar = value;
			if (_BLimpiar != null)
			{
				_BLimpiar.Click += BLimpiar_Click;
			}
		}
	}

	public Ventana_Etiquetas()
	{
		Activated += Ventana_Activated;
		__ENCList.Add(new WeakReference(this));
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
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
		this.components = new System.ComponentModel.Container();
		this.GBPrueba = new System.Windows.Forms.GroupBox();
		this._BLimpiar = new System.Windows.Forms.Button();
		this._BLimpiar.Click += new System.EventHandler(this.BLimpiar_Click);
		this._BImprimir = new System.Windows.Forms.Button();
		this._BImprimir.Click += new System.EventHandler(this.BImprimir_Click);
		this._TBEtq = new System.Windows.Forms.TextBox();
		this._TBEtq.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBEtq_KeyPress);
		this.CHSoloCB = new System.Windows.Forms.CheckBox();
		this.TBPuerto = new System.Windows.Forms.TextBox();
		this.SerialPort1 = new System.IO.Ports.SerialPort(this.components);
		this.TBPosX = new System.Windows.Forms.TextBox();
		this.TBPosY = new System.Windows.Forms.TextBox();
		this.TBExpX = new System.Windows.Forms.TextBox();
		this.TBExpY = new System.Windows.Forms.TextBox();
		this.TBERot = new System.Windows.Forms.TextBox();
		this.GBPrueba.SuspendLayout();
		this.SuspendLayout();
		this.GBPrueba.BackColor = System.Drawing.Color.Transparent;
		this.GBPrueba.Controls.Add(this._BLimpiar);
		this.GBPrueba.Controls.Add(this._BImprimir);
		this.GBPrueba.Controls.Add(this._TBEtq);
		System.Windows.Forms.GroupBox gBPrueba = this.GBPrueba;
		System.Drawing.Point location = new System.Drawing.Point(25, 26);
		gBPrueba.Location = location;
		this.GBPrueba.Name = "GBPrueba";
		System.Windows.Forms.GroupBox gBPrueba2 = this.GBPrueba;
		System.Drawing.Size size = new System.Drawing.Size(313, 180);
		gBPrueba2.Size = size;
		this.GBPrueba.TabIndex = 77;
		this.GBPrueba.TabStop = false;
		this._BLimpiar.Font = new System.Drawing.Font("Arial Unicode MS", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bLimpiar = this._BLimpiar;
		location = new System.Drawing.Point(290, 21);
		bLimpiar.Location = location;
		this._BLimpiar.Name = "BLimpiar";
		System.Windows.Forms.Button bLimpiar2 = this._BLimpiar;
		size = new System.Drawing.Size(18, 22);
		bLimpiar2.Size = size;
		this._BLimpiar.TabIndex = 155;
		this._BLimpiar.Text = "x";
		this._BLimpiar.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BLimpiar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bImprimir = this._BImprimir;
		location = new System.Drawing.Point(121, 146);
		bImprimir.Location = location;
		this._BImprimir.Name = "BImprimir";
		System.Windows.Forms.Button bImprimir2 = this._BImprimir;
		size = new System.Drawing.Size(69, 24);
		bImprimir2.Size = size;
		this._BImprimir.TabIndex = 59;
		this._BImprimir.Text = "Imprimir";
		this._BImprimir.UseVisualStyleBackColor = true;
		this._TBEtq.BackColor = System.Drawing.SystemColors.Control;
		this._TBEtq.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBEtq.Font = new System.Drawing.Font("Tahoma", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEtq = this._TBEtq;
		location = new System.Drawing.Point(24, 22);
		tBEtq.Location = location;
		this._TBEtq.MaxLength = 0;
		this._TBEtq.Multiline = true;
		this._TBEtq.Name = "TBEtq";
		System.Windows.Forms.TextBox tBEtq2 = this._TBEtq;
		size = new System.Drawing.Size(261, 115);
		tBEtq2.Size = size;
		this._TBEtq.TabIndex = 58;
		this.CHSoloCB.BackColor = System.Drawing.Color.Transparent;
		this.CHSoloCB.Checked = true;
		this.CHSoloCB.CheckState = System.Windows.Forms.CheckState.Checked;
		this.CHSoloCB.Enabled = false;
		System.Windows.Forms.CheckBox cHSoloCB = this.CHSoloCB;
		location = new System.Drawing.Point(279, 1);
		cHSoloCB.Location = location;
		this.CHSoloCB.Name = "CHSoloCB";
		System.Windows.Forms.CheckBox cHSoloCB2 = this.CHSoloCB;
		size = new System.Drawing.Size(80, 30);
		cHSoloCB2.Size = size;
		this.CHSoloCB.TabIndex = 60;
		this.CHSoloCB.Text = "Sólo C.B.";
		this.CHSoloCB.UseVisualStyleBackColor = false;
		System.Windows.Forms.TextBox tBPuerto = this.TBPuerto;
		location = new System.Drawing.Point(25, 7);
		tBPuerto.Location = location;
		this.TBPuerto.Name = "TBPuerto";
		System.Windows.Forms.TextBox tBPuerto2 = this.TBPuerto;
		size = new System.Drawing.Size(28, 21);
		tBPuerto2.Size = size;
		this.TBPuerto.TabIndex = 78;
		this.TBPuerto.Visible = false;
		System.Windows.Forms.TextBox tBPosX = this.TBPosX;
		location = new System.Drawing.Point(59, 7);
		tBPosX.Location = location;
		this.TBPosX.Name = "TBPosX";
		System.Windows.Forms.TextBox tBPosX2 = this.TBPosX;
		size = new System.Drawing.Size(28, 21);
		tBPosX2.Size = size;
		this.TBPosX.TabIndex = 79;
		this.TBPosX.Visible = false;
		System.Windows.Forms.TextBox tBPosY = this.TBPosY;
		location = new System.Drawing.Point(89, 7);
		tBPosY.Location = location;
		this.TBPosY.Name = "TBPosY";
		System.Windows.Forms.TextBox tBPosY2 = this.TBPosY;
		size = new System.Drawing.Size(28, 21);
		tBPosY2.Size = size;
		this.TBPosY.TabIndex = 80;
		this.TBPosY.Visible = false;
		System.Windows.Forms.TextBox tBExpX = this.TBExpX;
		location = new System.Drawing.Point(119, 7);
		tBExpX.Location = location;
		this.TBExpX.Name = "TBExpX";
		System.Windows.Forms.TextBox tBExpX2 = this.TBExpX;
		size = new System.Drawing.Size(28, 21);
		tBExpX2.Size = size;
		this.TBExpX.TabIndex = 81;
		this.TBExpX.Visible = false;
		System.Windows.Forms.TextBox tBExpY = this.TBExpY;
		location = new System.Drawing.Point(149, 7);
		tBExpY.Location = location;
		this.TBExpY.Name = "TBExpY";
		System.Windows.Forms.TextBox tBExpY2 = this.TBExpY;
		size = new System.Drawing.Size(28, 21);
		tBExpY2.Size = size;
		this.TBExpY.TabIndex = 82;
		this.TBExpY.Visible = false;
		System.Windows.Forms.TextBox tBERot = this.TBERot;
		location = new System.Drawing.Point(179, 7);
		tBERot.Location = location;
		this.TBERot.Name = "TBERot";
		System.Windows.Forms.TextBox tBERot2 = this.TBERot;
		size = new System.Drawing.Size(28, 21);
		tBERot2.Size = size;
		this.TBERot.TabIndex = 83;
		this.TBERot.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(360, 226);
		this.ClientSize = size;
		this.Controls.Add(this.TBERot);
		this.Controls.Add(this.TBExpY);
		this.Controls.Add(this.TBExpX);
		this.Controls.Add(this.TBPosY);
		this.Controls.Add(this.TBPosX);
		this.Controls.Add(this.TBPuerto);
		this.Controls.Add(this.CHSoloCB);
		this.Controls.Add(this.GBPrueba);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Etiquetas";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Etiquetas";
		this.GBPrueba.ResumeLayout(false);
		this.GBPrueba.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Ventana_Activated(object sender, EventArgs e)
	{
		TBEtq.Focus();
	}

	private void BImprimir_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBEtq.Text, "", TextCompare: false) == 0)
		{
			return;
		}
		BImprimir.Enabled = false;
		int num = 0;
		string[] array = TBEtq.Text.Split(',');
		int num2 = Information.UBound(array);
		int num3 = 0;
		checked
		{
			string[] array2 = default;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (Versioned.IsNumeric(array[num3]))
				{
					array2 = (string[])Utils.CopyArray(array2, new string[num + 1]);
					array2[num] = array[num3].Trim();
					num++;
				}
				else
				{
					string[] array3 = array[num3].Split('-');
					int num6 = 0;
					int num7 = 0;
					if (Versioned.IsNumeric(array3[0]))
					{
						num6 = Conversions.ToInteger(array3[0]);
					}
					if (Information.UBound(array3) > 0 && Versioned.IsNumeric(array3[1]))
					{
						num7 = Conversions.ToInteger(array3[1]);
					}
					num7 = Conversions.ToInteger(array3[1]);
					int num8 = num6;
					int num9 = num7;
					int num10 = num8;
					while (true)
					{
						int num11 = num10;
						num5 = num9;
						if (num11 > num5)
						{
							break;
						}
						array2 = (string[])Utils.CopyArray(array2, new string[num + 1]);
						array2[num] = Conversions.ToString(num10);
						num++;
						num10++;
					}
				}
				num3++;
			}
			string text = TBPuerto.Text;
			bool flag = default;
			bool flag2 = default;
			bool flag3 = default;
			bool flag4 = default;
			if (Operators.CompareString(Strings.Mid(text, 1, 1), "C", TextCompare: false) == 0)
			{
				flag = true;
				flag2 = false;
				flag3 = false;
				flag4 = false;
			}
			if (Operators.CompareString(Strings.Mid(text, 1, 1), "L", TextCompare: false) == 0)
			{
				flag = false;
				flag2 = true;
				flag3 = false;
				flag4 = false;
			}
			if (Operators.CompareString(Strings.Mid(text, 1, 1), "R", TextCompare: false) == 0)
			{
				flag = false;
				flag2 = false;
				flag3 = true;
				flag4 = false;
			}
			if (Operators.CompareString(Strings.Mid(text, 1, 1), "\\", TextCompare: false) == 0)
			{
				flag = false;
				flag2 = false;
				flag3 = false;
				flag4 = true;
			}
			if (Operators.CompareString(Strings.Mid(text, 1, 1), "U", TextCompare: false) == 0)
			{
				flag = false;
				flag2 = false;
				flag3 = false;
				flag4 = true;
			}
			if (Operators.CompareString(Strings.Mid(text, 1, 3), "USB", TextCompare: false) == 0)
			{
				text = "LPT" + Strings.Right(text, 1);
			}
			string text2 = default;
			if (Operators.CompareString(Strings.Mid(text, 1, 1), "R", TextCompare: false) == 0)
			{
				text2 = Strings.Mid(text, 2);
			}
			if (flag)
			{
				Habilitar(text);
			}
			object objectValue2 = default;
			if (flag2 | flag4)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Scripting.FileSystemObject"));
				object instance = objectValue;
				object[] array4 = new object[1] { text };
				object[] arguments = array4;
				bool[] array5 = new bool[1] { true };
				object obj = NewLateBinding.LateGet(instance, null, "CreateTextFile", arguments, null, null, array5);
				if (array5[0])
				{
					text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array4[0]), typeof(string));
				}
				objectValue2 = RuntimeHelpers.GetObjectValue(obj);
			}
			int num12 = num - 1;
			int num13 = 0;
			string text4 = default;
			string text5 = default;
			while (true)
			{
				int num14 = num13;
				int num5 = num12;
				if (num14 > num5)
				{
					break;
				}
				string[] array6 = new string[11];
				int num15 = 0;
				array6[num15] = "N\n";
				num15++;
				string text3 = array2[num13];
				array6[num15] = "B" + TBPosX.Text + "," + TBPosY.Text + ",0,1," + TBExpX.Text + "," + TBExpX.Text + "," + TBExpY.Text + "," + TBERot.Text + ",\"" + text3 + "\"\n";
				num15++;
				array6[num15] = "P\n";
				if (flag3)
				{
					text4 = "INSERT INTO etiquetasL (";
					text5 = "VALUES (";
				}
				int num16 = num15;
				int num17 = 0;
				while (true)
				{
					int num18 = num17;
					num5 = num16;
					if (num18 > num5)
					{
						break;
					}
					if (flag)
					{
						SerialPort1.Write(array6[num17]);
					}
					else if (flag2)
					{
						object instance2 = objectValue2;
						object[] array4 = new object[1];
						object[] array7 = array4;
						int num19 = num17;
						array7[0] = array6[num19];
						object[] array8 = array4;
						object[] arguments2 = array8;
						bool[] array5 = new bool[1] { true };
						NewLateBinding.LateCall(instance2, null, "Writeline", arguments2, null, null, array5, IgnoreReturn: true);
						if (array5[0])
						{
							array6[num19] = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(string));
						}
					}
					else if (flag4)
					{
						object instance3 = objectValue2;
						object[] array4 = new object[1];
						object[] array9 = array4;
						int num19 = num17;
						array9[0] = array6[num19];
						object[] array8 = array4;
						object[] arguments3 = array8;
						bool[] array5 = new bool[1] { true };
						NewLateBinding.LateCall(instance3, null, "Writeline", arguments3, null, null, array5, IgnoreReturn: true);
						if (array5[0])
						{
							array6[num19] = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array8[0]), typeof(string));
						}
					}
					else
					{
						text4 = text4 + "cmd" + (num17 + 1) + ", ";
						text5 = text5 + "'" + array6[num17] + "', ";
					}
					num17++;
				}
				if (flag3)
				{
					int num20 = num15 + 1;
					while (true)
					{
						int num21 = num20;
						num5 = 10;
						if (num21 > num5)
						{
							break;
						}
						text4 = text4 + "cmd" + (num20 + 1) + ", ";
						text5 += "'', ";
						num20++;
					}
					text4 += "n, procedencia) ";
					text5 = text5 + (num13 + 1) + ", '" + text2 + "')";
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand(text4 + text5, oleDbConnection);
					oleDbConnection.Open();
					object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					oleDbConnection.Close();
				}
				num13++;
			}
			if (flag)
			{
				DesHabilitar();
			}
			if (flag2 | flag4)
			{
				NewLateBinding.LateCall(objectValue2, null, "Close", new object[0], null, null, null, IgnoreReturn: true);
				object objectValue = null;
				objectValue2 = null;
			}
			BImprimir.Enabled = true;
		}
	}

	private void BLimpiar_Click(object sender, EventArgs e)
	{
		TBEtq.Text = "";
		TBEtq.Focus();
	}

	private void TBEtq_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			BImprimir.Focus();
		}
		if (Strings.InStr(1, "0123456789,-\b", Conversions.ToString(e.KeyChar)) == 0)
		{
			e.KeyChar = '\0';
		}
	}

	public void Habilitar(string puerto)
	{
		try
		{
			SerialPort1.PortName = puerto;
			SerialPort1.Open();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public void DesHabilitar()
	{
		SerialPort1.Close();
	}
}
