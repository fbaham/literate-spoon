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
public class Ventana_Historico : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("LHistorico")]
	private Label _LHistorico;

	[AccessedThroughProperty("DGVHistorico")]
	private DataGridView _DGVHistorico;

	[AccessedThroughProperty("LPaciente")]
	private Label _LPaciente;

	[AccessedThroughProperty("LCodigo")]
	private Label _LCodigo;

	[AccessedThroughProperty("LEstacion")]
	private Label _LEstacion;

	[AccessedThroughProperty("LUsuario")]
	private Label _LUsuario;

	[AccessedThroughProperty("LLinea")]
	private Label _LLinea;

	[AccessedThroughProperty("LUnico")]
	private Label _LUnico;

	[AccessedThroughProperty("LTabla")]
	private Label _LTabla;

	[AccessedThroughProperty("LIni")]
	private Label _LIni;

	[AccessedThroughProperty("LVol")]
	private Label _LVol;

	private string servidorlab;

	private string perfil;

	private string numeracion;

	private string ncorrel;

	private bool volumen;

	private bool dual;

	private DateTime finicio;

	private string[] parametros;

	private const int indice = 16;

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

	internal virtual Label LHistorico
	{
		[DebuggerNonUserCode]
		get
		{
			return _LHistorico;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LHistorico = value;
		}
	}

	internal virtual DataGridView DGVHistorico
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVHistorico;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVHistorico = value;
		}
	}

	internal virtual Label LPaciente
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPaciente;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPaciente = value;
		}
	}

	internal virtual Label LCodigo
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCodigo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LCodigo = value;
		}
	}

	internal virtual Label LEstacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _LEstacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LEstacion = value;
		}
	}

	internal virtual Label LUsuario
	{
		[DebuggerNonUserCode]
		get
		{
			return _LUsuario;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LUsuario = value;
		}
	}

	internal virtual Label LLinea
	{
		[DebuggerNonUserCode]
		get
		{
			return _LLinea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LLinea = value;
		}
	}

	internal virtual Label LUnico
	{
		[DebuggerNonUserCode]
		get
		{
			return _LUnico;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LUnico = value;
		}
	}

	internal virtual Label LTabla
	{
		[DebuggerNonUserCode]
		get
		{
			return _LTabla;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LTabla = value;
		}
	}

	internal virtual Label LIni
	{
		[DebuggerNonUserCode]
		get
		{
			return _LIni;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LIni = value;
		}
	}

	internal virtual Label LVol
	{
		[DebuggerNonUserCode]
		get
		{
			return _LVol;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LVol = value;
		}
	}

	public Ventana_Historico()
	{
		Load += OperacionOrd_Load;
		__ENCList.Add(new WeakReference(this));
		parametros = new string[51];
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.LHistorico = new System.Windows.Forms.Label();
		this.DGVHistorico = new System.Windows.Forms.DataGridView();
		this.LPaciente = new System.Windows.Forms.Label();
		this.LCodigo = new System.Windows.Forms.Label();
		this.LEstacion = new System.Windows.Forms.Label();
		this.LUsuario = new System.Windows.Forms.Label();
		this.LLinea = new System.Windows.Forms.Label();
		this.LUnico = new System.Windows.Forms.Label();
		this.LTabla = new System.Windows.Forms.Label();
		this.LIni = new System.Windows.Forms.Label();
		this.LVol = new System.Windows.Forms.Label();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVHistorico).BeginInit();
		this.SuspendLayout();
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this.LHistorico);
		this.GroupBox1.Controls.Add(this.DGVHistorico);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(12, 25);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(925, 539);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.LHistorico.AutoSize = true;
		this.LHistorico.BackColor = System.Drawing.Color.Transparent;
		this.LHistorico.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lHistorico = this.LHistorico;
		location = new System.Drawing.Point(239, 16);
		lHistorico.Location = location;
		this.LHistorico.Name = "LHistorico";
		System.Windows.Forms.Label lHistorico2 = this.LHistorico;
		size = new System.Drawing.Size(15, 16);
		lHistorico2.Size = size;
		this.LHistorico.TabIndex = 103;
		this.LHistorico.Text = "?";
		this.DGVHistorico.AllowUserToAddRows = false;
		this.DGVHistorico.AllowUserToDeleteRows = false;
		this.DGVHistorico.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVHistorico.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVHistorico = this.DGVHistorico;
		location = new System.Drawing.Point(20, 44);
		dGVHistorico.Location = location;
		this.DGVHistorico.Name = "DGVHistorico";
		this.DGVHistorico.ReadOnly = true;
		this.DGVHistorico.RowHeadersVisible = false;
		this.DGVHistorico.RowHeadersWidth = 24;
		this.DGVHistorico.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVHistorico2 = this.DGVHistorico;
		size = new System.Drawing.Size(885, 462);
		dGVHistorico2.Size = size;
		this.DGVHistorico.TabIndex = 102;
		this.LPaciente.AutoSize = true;
		System.Windows.Forms.Label lPaciente = this.LPaciente;
		location = new System.Drawing.Point(924, 9);
		lPaciente.Location = location;
		this.LPaciente.Name = "LPaciente";
		System.Windows.Forms.Label lPaciente2 = this.LPaciente;
		size = new System.Drawing.Size(13, 13);
		lPaciente2.Size = size;
		this.LPaciente.TabIndex = 112;
		this.LPaciente.Text = "?";
		this.LPaciente.Visible = false;
		this.LCodigo.AutoSize = true;
		System.Windows.Forms.Label lCodigo = this.LCodigo;
		location = new System.Drawing.Point(23, 9);
		lCodigo.Location = location;
		this.LCodigo.Name = "LCodigo";
		System.Windows.Forms.Label lCodigo2 = this.LCodigo;
		size = new System.Drawing.Size(13, 13);
		lCodigo2.Size = size;
		this.LCodigo.TabIndex = 111;
		this.LCodigo.Text = "?";
		this.LCodigo.Visible = false;
		this.LEstacion.AutoSize = true;
		System.Windows.Forms.Label lEstacion = this.LEstacion;
		location = new System.Drawing.Point(869, 9);
		lEstacion.Location = location;
		this.LEstacion.Name = "LEstacion";
		System.Windows.Forms.Label lEstacion2 = this.LEstacion;
		size = new System.Drawing.Size(13, 13);
		lEstacion2.Size = size;
		this.LEstacion.TabIndex = 110;
		this.LEstacion.Text = "?";
		this.LEstacion.Visible = false;
		this.LUsuario.AutoSize = true;
		System.Windows.Forms.Label lUsuario = this.LUsuario;
		location = new System.Drawing.Point(729, 9);
		lUsuario.Location = location;
		this.LUsuario.Name = "LUsuario";
		System.Windows.Forms.Label lUsuario2 = this.LUsuario;
		size = new System.Drawing.Size(13, 13);
		lUsuario2.Size = size;
		this.LUsuario.TabIndex = 109;
		this.LUsuario.Text = "?";
		this.LUsuario.Visible = false;
		this.LLinea.AutoSize = true;
		System.Windows.Forms.Label lLinea = this.LLinea;
		location = new System.Drawing.Point(801, 9);
		lLinea.Location = location;
		this.LLinea.Name = "LLinea";
		System.Windows.Forms.Label lLinea2 = this.LLinea;
		size = new System.Drawing.Size(13, 13);
		lLinea2.Size = size;
		this.LLinea.TabIndex = 108;
		this.LLinea.Text = "?";
		this.LLinea.Visible = false;
		this.LUnico.AutoSize = true;
		System.Windows.Forms.Label lUnico = this.LUnico;
		location = new System.Drawing.Point(672, 9);
		lUnico.Location = location;
		this.LUnico.Name = "LUnico";
		System.Windows.Forms.Label lUnico2 = this.LUnico;
		size = new System.Drawing.Size(13, 13);
		lUnico2.Size = size;
		this.LUnico.TabIndex = 107;
		this.LUnico.Text = "?";
		this.LUnico.Visible = false;
		this.LTabla.AutoSize = true;
		System.Windows.Forms.Label lTabla = this.LTabla;
		location = new System.Drawing.Point(609, 9);
		lTabla.Location = location;
		this.LTabla.Name = "LTabla";
		System.Windows.Forms.Label lTabla2 = this.LTabla;
		size = new System.Drawing.Size(13, 13);
		lTabla2.Size = size;
		this.LTabla.TabIndex = 106;
		this.LTabla.Text = "?";
		this.LTabla.Visible = false;
		this.LIni.AutoSize = true;
		System.Windows.Forms.Label lIni = this.LIni;
		location = new System.Drawing.Point(404, 9);
		lIni.Location = location;
		this.LIni.Name = "LIni";
		System.Windows.Forms.Label lIni2 = this.LIni;
		size = new System.Drawing.Size(13, 13);
		lIni2.Size = size;
		this.LIni.TabIndex = 114;
		this.LIni.Text = "?";
		this.LIni.Visible = false;
		this.LVol.AutoSize = true;
		System.Windows.Forms.Label lVol = this.LVol;
		location = new System.Drawing.Point(340, 9);
		lVol.Location = location;
		this.LVol.Name = "LVol";
		System.Windows.Forms.Label lVol2 = this.LVol;
		size = new System.Drawing.Size(13, 13);
		lVol2.Size = size;
		this.LVol.TabIndex = 113;
		this.LVol.Text = "?";
		this.LVol.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(951, 592);
		this.ClientSize = size;
		this.Controls.Add(this.LIni);
		this.Controls.Add(this.LVol);
		this.Controls.Add(this.LPaciente);
		this.Controls.Add(this.LCodigo);
		this.Controls.Add(this.LEstacion);
		this.Controls.Add(this.LUsuario);
		this.Controls.Add(this.LLinea);
		this.Controls.Add(this.LUnico);
		this.Controls.Add(this.LTabla);
		this.Controls.Add(this.GroupBox1);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Historico";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Histórico de Examen]";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVHistorico).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void OperacionOrd_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		if (Operators.CompareString(LVol.Text, "0", TextCompare: false) == 0)
		{
			volumen = false;
		}
		else
		{
			volumen = true;
		}
		if (Operators.CompareString(LVol.Text, "2", TextCompare: false) == 0)
		{
			dual = true;
		}
		else
		{
			dual = false;
		}
		finicio = Conversions.ToDate(LIni.Text);
		BuscarHistorico();
	}

	public void FijarColumnasHistorico(string examen)
	{
		DataGridView dGVHistorico = DGVHistorico;
		dGVHistorico.Columns.Clear();
		dGVHistorico.Columns.Add("Fecha", "Fecha");
		dGVHistorico.Columns[0].Width = 80;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + examen + "' AND (tipo= 'Prestación' OR tipo= 'Característica' OR tipo= 'Antibiótico') ORDER BY ingresoy", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				int num = 1;
				string text = default;
				while (oleDbDataReader.Read())
				{
					parametros[num] = oleDbDataReader["texto1"].ToString();
					if (Operators.ConditionalCompareObjectEqual(oleDbDataReader["tipo"], "Prestación", TextCompare: false))
					{
						text = Class4.NombreDe("P", oleDbDataReader["texto1"].ToString(), "compacto");
					}
					if (Operators.ConditionalCompareObjectEqual(oleDbDataReader["tipo"], "Característica", TextCompare: false))
					{
						text = Class4.NombreDe("C", oleDbDataReader["texto1"].ToString(), "compacto");
					}
					if (Operators.ConditionalCompareObjectEqual(oleDbDataReader["tipo"], "Antibiótico", TextCompare: false))
					{
						text = Class4.NombreDe("A", oleDbDataReader["texto1"].ToString(), "compacto");
					}
					dGVHistorico.Columns.Add(text, text);
					dGVHistorico.Columns[num].Width = 100;
					num = checked(num + 1);
				}
			}
		}
		dGVHistorico.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVHistorico = null;
	}

	private void BuscarHistorico()
	{
		FijarColumnasHistorico(LCodigo.Text);
		checked
		{
			if (!volumen)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE idpaciente= " + Conversions.ToString(Conversions.ToInteger(LPaciente.Text)) + " ORDER BY fabsoluta DESC", oleDbConnection);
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
						string text = Strings.Format(Conversions.ToInteger(oleDbDataReader["dd"]), "00") + "." + Strings.Format(Conversions.ToInteger(oleDbDataReader["mm"]), "00") + "." + oleDbDataReader["aa"].ToString();
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM peticionesL" + oleDbDataReader["tabla"].ToString() + " WHERE examen= '" + LCodigo.Text + "' AND unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND estado= 'Validado'", oleDbConnection);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (!oleDbDataReader2.HasRows)
							{
								continue;
							}
							DGVHistorico.Rows.Add(text);
							int index = DGVHistorico.Rows.Count - 1;
							while (oleDbDataReader2.Read())
							{
								int num = 1;
								int num3;
								int num4;
								do
								{
									string text2 = oleDbDataReader2[num + 16].ToString();
									if (Operators.CompareString(text2, "", TextCompare: false) == 0)
									{
										break;
									}
									string value = Strings.Mid(text2, 5, 15).Trim();
									string value2 = "";
									int i;
									for (i = 21; (Operators.CompareString(Strings.Mid(text2, i, 1), "|", TextCompare: false) != 0) & (i < text2.Length); i++)
									{
									}
									if (i > 21)
									{
										value2 = Strings.Mid(Strings.Mid(text2, 21, i - 21), 1, 37);
									}
									int num2 = Array.IndexOf(parametros, value);
									if (num2 != -1)
									{
										DGVHistorico.Rows[index].Cells[num2].Value = value2;
									}
									num++;
									num3 = num;
									num4 = 50;
								}
								while (num3 <= num4);
							}
						}
					}
					return;
				}
			}
			int year = finicio.Year;
			int year2 = DateTime.Now.Year;
			for (int num5 = year2; num5 <= year; num5--)
			{
				string text3 = num5.ToString();
				if (dual & (Operators.CompareString(text3, DateAndTime.Now.Year.ToString(), TextCompare: false) == 0))
				{
					text3 = "";
				}
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM ordenesL" + text3 + " WHERE idpaciente= " + Conversions.ToString(Conversions.ToInteger(LPaciente.Text)) + " ORDER BY fabsoluta DESC", oleDbConnection3);
				using (oleDbConnection3)
				{
					oleDbConnection3.Open();
					OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
					if (oleDbDataReader3.HasRows)
					{
						while (oleDbDataReader3.Read())
						{
							string text4 = Strings.Format(Conversions.ToInteger(oleDbDataReader3["dd"]), "00") + "." + Strings.Format(Conversions.ToInteger(oleDbDataReader3["mm"]), "00") + "." + oleDbDataReader3["aa"].ToString();
							OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM peticionesL" + oleDbDataReader3["tabla"].ToString() + " WHERE examen= '" + LCodigo.Text + "' AND unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["unico"])) + " AND estado= 'Validado'", oleDbConnection3);
							using (oleDbConnection4)
							{
								oleDbConnection4.Open();
								OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
								if (!oleDbDataReader4.HasRows)
								{
									continue;
								}
								DGVHistorico.Rows.Add(text4);
								int index2 = DGVHistorico.Rows.Count - 1;
								while (oleDbDataReader4.Read())
								{
									int num6 = 1;
									int num8;
									int num4;
									do
									{
										string text5 = oleDbDataReader4[num6 + 16].ToString();
										if (Operators.CompareString(text5, "", TextCompare: false) == 0)
										{
											break;
										}
										string value3 = Strings.Mid(text5, 5, 15).Trim();
										string value4 = "";
										int j;
										for (j = 21; (Operators.CompareString(Strings.Mid(text5, j, 1), "|", TextCompare: false) != 0) & (j < text5.Length); j++)
										{
										}
										if (j > 21)
										{
											value4 = Strings.Mid(Strings.Mid(text5, 21, j - 21), 1, 37);
										}
										int num7 = Array.IndexOf(parametros, value3);
										if (num7 != -1)
										{
											DGVHistorico.Rows[index2].Cells[num7].Value = value4;
										}
										num6++;
										num8 = num6;
										num4 = 50;
									}
									while (num8 <= num4);
								}
							}
						}
					}
				}
			}
		}
	}

	private void BuscarHistorico0()
	{
		FijarColumnasHistorico(LCodigo.Text);
		checked
		{
			if (!volumen)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE idpaciente= " + Conversions.ToString(Conversions.ToInteger(LPaciente.Text)) + " ORDER BY fabsoluta DESC", oleDbConnection);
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
						string text = Strings.Format(Conversions.ToInteger(oleDbDataReader["dd"]), "00") + "." + Strings.Format(Conversions.ToInteger(oleDbDataReader["mm"]), "00") + "." + oleDbDataReader["aa"].ToString();
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM peticionesL" + oleDbDataReader["tabla"].ToString() + " WHERE examen= '" + LCodigo.Text + "' AND unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND estado= 'Validado'", oleDbConnection);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (!oleDbDataReader2.HasRows)
							{
								continue;
							}
							DGVHistorico.Rows.Add(text);
							int index = DGVHistorico.Rows.Count - 1;
							while (oleDbDataReader2.Read())
							{
								int num = 1;
								int num3;
								int num4;
								do
								{
									string text2 = oleDbDataReader2[num + 16].ToString();
									if (Operators.CompareString(text2, "", TextCompare: false) == 0)
									{
										break;
									}
									string value = Strings.Mid(text2, 5, 15).Trim();
									string value2 = "";
									int i;
									for (i = 21; (Operators.CompareString(Strings.Mid(text2, i, 1), "|", TextCompare: false) != 0) & (i < text2.Length); i++)
									{
									}
									if (i > 21)
									{
										value2 = Strings.Mid(Strings.Mid(text2, 21, i - 21), 1, 37);
									}
									int num2 = Array.IndexOf(parametros, value);
									if (num2 != -1)
									{
										DGVHistorico.Rows[index].Cells[num2].Value = value2;
									}
									num++;
									num3 = num;
									num4 = 50;
								}
								while (num3 <= num4);
							}
						}
					}
					return;
				}
			}
			int year = finicio.Year;
			int year2 = DateTime.Now.Year;
			for (int num5 = year2; num5 <= year; num5--)
			{
				string text3 = num5.ToString();
				if (dual & (Operators.CompareString(text3, DateAndTime.Now.Year.ToString(), TextCompare: false) == 0))
				{
					text3 = "";
				}
				OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM ordenesL" + text3 + " WHERE idpaciente= " + Conversions.ToString(Conversions.ToInteger(LPaciente.Text)) + " ORDER BY fabsoluta DESC", oleDbConnection3);
				using (oleDbConnection3)
				{
					oleDbConnection3.Open();
					OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
					if (oleDbDataReader3.HasRows)
					{
						while (oleDbDataReader3.Read())
						{
							string text4 = Strings.Format(Conversions.ToInteger(oleDbDataReader3["dd"]), "00") + "." + Strings.Format(Conversions.ToInteger(oleDbDataReader3["mm"]), "00") + "." + oleDbDataReader3["aa"].ToString();
							OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM peticionesL" + oleDbDataReader3["tabla"].ToString() + " WHERE examen= '" + LCodigo.Text + "' AND unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["unico"])) + " AND estado= 'Validado'", oleDbConnection3);
							using (oleDbConnection4)
							{
								oleDbConnection4.Open();
								OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
								if (!oleDbDataReader4.HasRows)
								{
									continue;
								}
								DGVHistorico.Rows.Add(text4);
								int index2 = DGVHistorico.Rows.Count - 1;
								while (oleDbDataReader4.Read())
								{
									int num6 = 1;
									int num8;
									int num4;
									do
									{
										string text5 = oleDbDataReader4[num6 + 16].ToString();
										if (Operators.CompareString(text5, "", TextCompare: false) == 0)
										{
											break;
										}
										string value3 = Strings.Mid(text5, 5, 15).Trim();
										string value4 = "";
										int j;
										for (j = 21; (Operators.CompareString(Strings.Mid(text5, j, 1), "|", TextCompare: false) != 0) & (j < text5.Length); j++)
										{
										}
										if (j > 21)
										{
											value4 = Strings.Mid(Strings.Mid(text5, 21, j - 21), 1, 37);
										}
										int num7 = Array.IndexOf(parametros, value3);
										if (num7 != -1)
										{
											DGVHistorico.Rows[index2].Cells[num7].Value = value4;
										}
										num6++;
										num8 = num6;
										num4 = 50;
									}
									while (num8 <= num4);
								}
							}
						}
					}
				}
			}
		}
	}

	public string NombreDeUsuario(string usuario)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM usuariosL WHERE codigo= '" + usuario + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["nombre"].ToString();
			}
			return usuario;
		}
	}

	public string CodigoDeUsuario(string usuario)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo FROM usuariosL WHERE nombre= '" + usuario + "'", oleDbConnection);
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
}
