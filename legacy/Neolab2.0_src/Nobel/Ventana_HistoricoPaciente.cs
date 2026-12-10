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
public class Ventana_HistoricoPaciente : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("LExt")]
	private Label _LExt;

	[AccessedThroughProperty("LIni")]
	private Label _LIni;

	[AccessedThroughProperty("LVol")]
	private Label _LVol;

	[AccessedThroughProperty("TBNCorrel")]
	private TextBox _TBNCorrel;

	[AccessedThroughProperty("TBId")]
	private TextBox _TBId;

	[AccessedThroughProperty("BCerrar")]
	private Button _BCerrar;

	[AccessedThroughProperty("DGVHistorial")]
	private DataGridView _DGVHistorial;

	[AccessedThroughProperty("TBCedula")]
	private TextBox _TBCedula;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("LHist")]
	private Label _LHist;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	private string servidorlab;

	private string perfil;

	private string ncorrel;

	private bool volumen;

	private bool dual;

	private bool res;

	private bool col;

	private bool sel;

	private DateTime finicio;

	private string[] examenes;

	private string[] parametros;

	private string[] unidad;

	private string[] fechas;

	private string[] ordenes;

	private const int indice = 16;

	internal virtual Label LExt
	{
		[DebuggerNonUserCode]
		get
		{
			return _LExt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LExt = value;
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

	internal virtual TextBox TBNCorrel
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNCorrel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNCorrel = value;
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
			_TBId = value;
		}
	}

	internal virtual Button BCerrar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCerrar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCerrar != null)
			{
				_BCerrar.Click -= BCerrar_Click;
			}
			_BCerrar = value;
			if (_BCerrar != null)
			{
				_BCerrar.Click += BCerrar_Click;
			}
		}
	}

	internal virtual DataGridView DGVHistorial
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVHistorial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVHistorial = value;
		}
	}

	internal virtual TextBox TBCedula
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCedula;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCedula = value;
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
			_TBNombre = value;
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

	internal virtual Label LHist
	{
		[DebuggerNonUserCode]
		get
		{
			return _LHist;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LHist = value;
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_HistoricoPaciente()
	{
		Load += Ventana_HistoricoP_Load;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		this.LExt = new System.Windows.Forms.Label();
		this.LIni = new System.Windows.Forms.Label();
		this.LVol = new System.Windows.Forms.Label();
		this.TBNCorrel = new System.Windows.Forms.TextBox();
		this.TBId = new System.Windows.Forms.TextBox();
		this._BCerrar = new System.Windows.Forms.Button();
		this._BCerrar.Click += new System.EventHandler(this.BCerrar_Click);
		this.DGVHistorial = new System.Windows.Forms.DataGridView();
		this.TBCedula = new System.Windows.Forms.TextBox();
		this.TBNombre = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.LHist = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		((System.ComponentModel.ISupportInitialize)this.DGVHistorial).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.LExt.AutoSize = true;
		System.Windows.Forms.Label lExt = this.LExt;
		System.Drawing.Point location = new System.Drawing.Point(751, 10);
		lExt.Location = location;
		this.LExt.Name = "LExt";
		System.Windows.Forms.Label lExt2 = this.LExt;
		System.Drawing.Size size = new System.Drawing.Size(13, 13);
		lExt2.Size = size;
		this.LExt.TabIndex = 122;
		this.LExt.Text = "?";
		this.LExt.Visible = false;
		this.LIni.AutoSize = true;
		System.Windows.Forms.Label lIni = this.LIni;
		location = new System.Drawing.Point(820, 10);
		lIni.Location = location;
		this.LIni.Name = "LIni";
		System.Windows.Forms.Label lIni2 = this.LIni;
		size = new System.Drawing.Size(13, 13);
		lIni2.Size = size;
		this.LIni.TabIndex = 121;
		this.LIni.Text = "?";
		this.LIni.Visible = false;
		this.LVol.AutoSize = true;
		System.Windows.Forms.Label lVol = this.LVol;
		location = new System.Drawing.Point(788, 10);
		lVol.Location = location;
		this.LVol.Name = "LVol";
		System.Windows.Forms.Label lVol2 = this.LVol;
		size = new System.Drawing.Size(13, 13);
		lVol2.Size = size;
		this.LVol.TabIndex = 120;
		this.LVol.Text = "?";
		this.LVol.Visible = false;
		this.TBNCorrel.BackColor = System.Drawing.SystemColors.Control;
		this.TBNCorrel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNCorrel.Enabled = false;
		this.TBNCorrel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNCorrel = this.TBNCorrel;
		location = new System.Drawing.Point(73, 4);
		tBNCorrel.Location = location;
		this.TBNCorrel.MaxLength = 50;
		this.TBNCorrel.Name = "TBNCorrel";
		this.TBNCorrel.ReadOnly = true;
		System.Windows.Forms.TextBox tBNCorrel2 = this.TBNCorrel;
		size = new System.Drawing.Size(98, 23);
		tBNCorrel2.Size = size;
		this.TBNCorrel.TabIndex = 119;
		this.TBNCorrel.Visible = false;
		this.TBId.BackColor = System.Drawing.SystemColors.Control;
		this.TBId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBId.Enabled = false;
		this.TBId.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBId = this.TBId;
		location = new System.Drawing.Point(19, 4);
		tBId.Location = location;
		this.TBId.MaxLength = 50;
		this.TBId.Name = "TBId";
		this.TBId.ReadOnly = true;
		System.Windows.Forms.TextBox tBId2 = this.TBId;
		size = new System.Drawing.Size(98, 23);
		tBId2.Size = size;
		this.TBId.TabIndex = 118;
		this.TBId.Text = "0";
		this.TBId.Visible = false;
		System.Windows.Forms.Button bCerrar = this._BCerrar;
		location = new System.Drawing.Point(404, 659);
		bCerrar.Location = location;
		this._BCerrar.Name = "BCerrar";
		System.Windows.Forms.Button bCerrar2 = this._BCerrar;
		size = new System.Drawing.Size(67, 24);
		bCerrar2.Size = size;
		this._BCerrar.TabIndex = 117;
		this._BCerrar.Text = "Volver";
		this._BCerrar.UseVisualStyleBackColor = true;
		this._BCerrar.Visible = false;
		this.DGVHistorial.AllowUserToAddRows = false;
		this.DGVHistorial.AllowUserToDeleteRows = false;
		this.DGVHistorial.BackgroundColor = System.Drawing.Color.Ivory;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.MidnightBlue;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.ControlDarkDark;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.DGVHistorial.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.DGVHistorial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DGVHistorial.DefaultCellStyle = dataGridViewCellStyle2;
		this.DGVHistorial.EnableHeadersVisualStyles = false;
		System.Windows.Forms.DataGridView dGVHistorial = this.DGVHistorial;
		location = new System.Drawing.Point(23, 33);
		dGVHistorial.Location = location;
		this.DGVHistorial.Name = "DGVHistorial";
		this.DGVHistorial.ReadOnly = true;
		this.DGVHistorial.RowHeadersWidth = 24;
		this.DGVHistorial.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVHistorial.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVHistorial2 = this.DGVHistorial;
		size = new System.Drawing.Size(808, 627);
		dGVHistorial2.Size = size;
		this.DGVHistorial.TabIndex = 116;
		this.TBCedula.BackColor = System.Drawing.SystemColors.Control;
		this.TBCedula.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCedula.Enabled = false;
		this.TBCedula.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCedula = this.TBCedula;
		location = new System.Drawing.Point(56, 2);
		tBCedula.Location = location;
		this.TBCedula.MaxLength = 50;
		this.TBCedula.Name = "TBCedula";
		this.TBCedula.ReadOnly = true;
		System.Windows.Forms.TextBox tBCedula2 = this.TBCedula;
		size = new System.Drawing.Size(98, 23);
		tBCedula2.Size = size;
		this.TBCedula.TabIndex = 115;
		this.TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombre.Enabled = false;
		this.TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		location = new System.Drawing.Point(227, 2);
		tBNombre.Location = location;
		this.TBNombre.MaxLength = 50;
		this.TBNombre.Name = "TBNombre";
		this.TBNombre.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		size = new System.Drawing.Size(260, 23);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 114;
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(169, 6);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(52, 13);
		label2.Size = size;
		this.Label2.TabIndex = 113;
		this.Label2.Text = "Nombre";
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(24, 6);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(26, 13);
		label4.Size = size;
		this.Label1.TabIndex = 112;
		this.Label1.Text = "Rut";
		this.LHist.AutoSize = true;
		System.Windows.Forms.Label lHist = this.LHist;
		location = new System.Drawing.Point(711, 10);
		lHist.Location = location;
		this.LHist.Name = "LHist";
		System.Windows.Forms.Label lHist2 = this.LHist;
		size = new System.Drawing.Size(13, 13);
		lHist2.Size = size;
		this.LHist.TabIndex = 126;
		this.LHist.Text = "?";
		this.LHist.Visible = false;
		this.Panel1.BackColor = System.Drawing.Color.Transparent;
		this.Panel1.Controls.Add(this.TBNombre);
		this.Panel1.Controls.Add(this.Label1);
		this.Panel1.Controls.Add(this.TBCedula);
		this.Panel1.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(177, 0);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(502, 27);
		panel2.Size = size;
		this.Panel1.TabIndex = 128;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(856, 672);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.LHist);
		this.Controls.Add(this.LExt);
		this.Controls.Add(this.LIni);
		this.Controls.Add(this.LVol);
		this.Controls.Add(this.TBNCorrel);
		this.Controls.Add(this.TBId);
		this.Controls.Add(this._BCerrar);
		this.Controls.Add(this.DGVHistorial);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_HistoricoPaciente";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Historial del Paciente]";
		((System.ComponentModel.ISupportInitialize)this.DGVHistorial).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Ventana_HistoricoP_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		ncorrel = TBNCorrel.Text;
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
		if (Operators.CompareString(LHist.Text, "0", TextCompare: false) == 0)
		{
			res = false;
			col = false;
		}
		if (Operators.CompareString(LHist.Text, "1", TextCompare: false) == 0)
		{
			res = false;
			col = true;
		}
		if (Operators.CompareString(LHist.Text, "2", TextCompare: false) == 0)
		{
			res = true;
			col = false;
		}
		if (Operators.CompareString(LHist.Text, "3", TextCompare: false) == 0)
		{
			res = true;
			col = true;
		}
		BuscarTitulos();
		FijarColumnas();
		BuscarHistorico();
		ColorearSeleccion();
	}

	private void BCerrar_Click(object sender, EventArgs e)
	{
		Hide();
	}

	public void BuscarTitulos()
	{
		int num = 0;
		int num2 = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementos1L WHERE selecto= 1", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					if (Operators.CompareString(oleDbDataReader["grupo"].ToString(), "2", TextCompare: false) == 0)
					{
						int num3 = 13;
						while (Operators.CompareString(oleDbDataReader[num3].ToString(), "", TextCompare: false) != 0)
						{
							string text = oleDbDataReader[num3].ToString();
							if (!res)
							{
								examenes = (string[])Utils.CopyArray(examenes, new string[num + 1]);
								examenes[num] = text;
								num++;
							}
							else
							{
								examenes = (string[])Utils.CopyArray(examenes, new string[num2 + 1]);
								examenes[num2] = text;
								num2++;
								OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT texto1, pertenencia FROM examenesdetL WHERE codigo= '" + text + "' AND (tipo= 'Prestación' OR tipo= 'Característica' OR tipo= 'Antibiótico' OR tipo= 'Bacteria') ORDER BY ingresoy", oleDbConnection2);
								using (oleDbConnection2)
								{
									oleDbConnection2.Open();
									OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
									if (oleDbDataReader2.HasRows)
									{
										while (oleDbDataReader2.Read())
										{
											parametros = (string[])Utils.CopyArray(parametros, new string[num + 1]);
											unidad = (string[])Utils.CopyArray(unidad, new string[num + 1]);
											parametros[num] = text + "/" + oleDbDataReader2["texto1"].ToString();
											OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT texto1 FROM examenesdetL WHERE codigo= '" + text + "' AND tipo= 'Unidad' AND pertenencia= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["pertenencia"])), oleDbConnection3);
											using (oleDbConnection3)
											{
												oleDbConnection3.Open();
												OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
												if (oleDbDataReader3.HasRows)
												{
													oleDbDataReader3.Read();
													unidad[num] = oleDbDataReader3["texto1"].ToString();
												}
											}
											num++;
										}
									}
								}
							}
							num3++;
							int num4 = num3;
							int num5 = 52;
							if (num4 > num5)
							{
								break;
							}
						}
					}
				}
			}
			if (num == 0)
			{
				sel = false;
			}
			else
			{
				sel = true;
			}
			if (num == 0)
			{
				examenes = (string[])Utils.CopyArray(examenes, new string[num + 1]);
				parametros = (string[])Utils.CopyArray(parametros, new string[num + 1]);
				unidad = (string[])Utils.CopyArray(unidad, new string[num + 1]);
				examenes[num] = "";
				parametros[num] = "";
				unidad[num] = "";
				OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM ordenesL WHERE idpaciente= " + TBId.Text + " ORDER BY fabsoluta DESC", oleDbConnection4);
				using (oleDbConnection4)
				{
					oleDbConnection4.Open();
					OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
					if (oleDbDataReader4.HasRows)
					{
						while (oleDbDataReader4.Read())
						{
							OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM peticionesL" + oleDbDataReader4["tabla"].ToString() + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["unico"])) + " AND estado<> 'Eliminado'", oleDbConnection5);
							using (oleDbConnection5)
							{
								oleDbConnection5.Open();
								OleDbDataReader oleDbDataReader5 = oleDbCommand5.ExecuteReader();
								if (!oleDbDataReader5.HasRows)
								{
									continue;
								}
								while (oleDbDataReader5.Read())
								{
									string text2 = oleDbDataReader5["examen"].ToString();
									int num6 = Array.IndexOf(examenes, text2);
									if (num6 != -1)
									{
										continue;
									}
									if (!res)
									{
										examenes = (string[])Utils.CopyArray(examenes, new string[num + 1]);
										examenes[num] = text2;
										num++;
										continue;
									}
									examenes = (string[])Utils.CopyArray(examenes, new string[num2 + 1]);
									examenes[num2] = text2;
									num2++;
									OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
									OleDbCommand oleDbCommand6 = new OleDbCommand("SELECT texto1, pertenencia FROM examenesdetL WHERE codigo= '" + text2 + "' AND (tipo= 'Prestación' OR tipo= 'Característica' OR tipo= 'Antibiótico' OR tipo= 'Bacteria')", oleDbConnection6);
									using (oleDbConnection6)
									{
										oleDbConnection6.Open();
										OleDbDataReader oleDbDataReader6 = oleDbCommand6.ExecuteReader();
										if (!oleDbDataReader6.HasRows)
										{
											continue;
										}
										while (oleDbDataReader6.Read())
										{
											parametros = (string[])Utils.CopyArray(parametros, new string[num + 1]);
											unidad = (string[])Utils.CopyArray(unidad, new string[num + 1]);
											parametros[num] = text2 + "/" + oleDbDataReader6["texto1"].ToString();
											OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand7 = new OleDbCommand("SELECT texto1 FROM examenesdetL WHERE codigo= '" + text2 + "' AND tipo= 'Unidad' AND pertenencia= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader6["pertenencia"])), oleDbConnection7);
											using (oleDbConnection7)
											{
												oleDbConnection7.Open();
												OleDbDataReader oleDbDataReader7 = oleDbCommand7.ExecuteReader();
												if (oleDbDataReader7.HasRows)
												{
													oleDbDataReader7.Read();
													unidad[num] = oleDbDataReader7["texto1"].ToString();
												}
											}
											num++;
										}
									}
								}
							}
						}
					}
				}
			}
			int num7 = 0;
			OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand8 = new OleDbCommand("SELECT * FROM ordenesL WHERE idpaciente= " + TBId.Text + " ORDER BY fabsoluta DESC", oleDbConnection8);
			using (oleDbConnection8)
			{
				oleDbConnection8.Open();
				OleDbDataReader oleDbDataReader8 = oleDbCommand8.ExecuteReader();
				if (!oleDbDataReader8.HasRows)
				{
					return;
				}
				while (oleDbDataReader8.Read())
				{
					fechas = (string[])Utils.CopyArray(fechas, new string[num7 + 1]);
					ordenes = (string[])Utils.CopyArray(ordenes, new string[num7 + 1]);
					fechas[num7] = oleDbDataReader8["fabsoluta"].ToString();
					switch (ncorrel)
					{
					case "diario":
						ordenes[num7] = oleDbDataReader8["diario"].ToString();
						break;
					case "mensual":
						ordenes[num7] = oleDbDataReader8["mensual"].ToString();
						break;
					case "anual":
						ordenes[num7] = oleDbDataReader8["anual"].ToString();
						break;
					case "unico":
						ordenes[num7] = oleDbDataReader8["unico"].ToString();
						break;
					case "gdiario":
						ordenes[num7] = oleDbDataReader8["gdiario"].ToString();
						break;
					case "gmensual":
						ordenes[num7] = oleDbDataReader8["gmensual"].ToString();
						break;
					case "ganual":
						ordenes[num7] = oleDbDataReader8["ganual"].ToString();
						break;
					case "gunico":
						ordenes[num7] = oleDbDataReader8["gunico"].ToString();
						break;
					}
					num7++;
				}
			}
		}
	}

	private void FijarColumnas()
	{
		DataGridView dGVHistorial = DGVHistorial;
		dGVHistorial.Columns.Clear();
		checked
		{
			if (!res)
			{
				if (!sel)
				{
					if (!col)
					{
						dGVHistorial.Columns.Add("Fecha", "Fecha");
						dGVHistorial.Columns[0].Width = 80;
						dGVHistorial.Columns.Add("Orden", "Orden");
						dGVHistorial.Columns[1].Width = 80;
						dGVHistorial.Columns.Add("Examen", "Examen");
						dGVHistorial.Columns.Add("Estado", "Estado");
						dGVHistorial.Columns[2].Width = 250;
						dGVHistorial.Columns[3].Width = 100;
						dGVHistorial.Columns.Add("", "");
						dGVHistorial.Columns[4].Width = 20;
					}
					else
					{
						dGVHistorial.Columns.Add("Fecha", "Fecha");
						dGVHistorial.Columns[0].Width = 80;
						dGVHistorial.Columns.Add("Orden", "Orden");
						dGVHistorial.Columns[1].Width = 80;
						dGVHistorial.Columns[1].Frozen = true;
						int num = Information.UBound(examenes);
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 <= num4)
							{
								string text = Strings.Mid(Class4.NombreDe("P", examenes[num2], "compacto"), 1, 20);
								dGVHistorial.Columns.Add(text, text);
								dGVHistorial.Columns[num2 + 2].Width = 100;
								num2++;
								continue;
							}
							break;
						}
					}
				}
				else if (!col)
				{
					dGVHistorial.Columns.Add("Examen", "Examen");
					dGVHistorial.Columns[0].Frozen = true;
					dGVHistorial.Columns[0].Width = 180;
					int num5 = Information.UBound(fechas);
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 <= num4)
						{
							string text2 = Class4.FechaLegible(fechas[num6]) + " [" + ordenes[num6] + "]";
							dGVHistorial.Columns.Add(text2, text2);
							dGVHistorial.Columns[num6 + 1].Width = 100;
							num6++;
							continue;
						}
						break;
					}
				}
				else
				{
					dGVHistorial.Columns.Add("Fecha", "Fecha");
					dGVHistorial.Columns[0].Width = 80;
					dGVHistorial.Columns.Add("Orden", "Orden");
					dGVHistorial.Columns[1].Width = 80;
					dGVHistorial.Columns[1].Frozen = true;
					int num8 = Information.UBound(examenes);
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						int num4 = num8;
						if (num10 <= num4)
						{
							string text3 = Strings.Mid(Class4.NombreDe("P", examenes[num9], "compacto"), 1, 20);
							dGVHistorial.Columns.Add(text3, text3);
							dGVHistorial.Columns[num9 + 2].Width = 100;
							num9++;
							continue;
						}
						break;
					}
				}
			}
			else if (!sel)
			{
				if (!col)
				{
					dGVHistorial.Columns.Add("Orden", "Orden");
					dGVHistorial.Columns[1].Width = 80;
					dGVHistorial.Columns.Add("Examen", "Examen");
					dGVHistorial.Columns.Add("Estado", "Estado");
					dGVHistorial.Columns.Add("Resultado", "Resultado");
					dGVHistorial.Columns[2].Width = 180;
					dGVHistorial.Columns[3].Width = 80;
					dGVHistorial.Columns[4].Width = 190;
					dGVHistorial.Columns.Add("", "");
					dGVHistorial.Columns[5].Width = 20;
				}
				else
				{
					dGVHistorial.Columns.Add("Orden", "Orden");
					dGVHistorial.Columns[1].Width = 80;
					dGVHistorial.Columns[1].Frozen = true;
					int num11 = Information.UBound(examenes);
					int num12 = 0;
					while (true)
					{
						int num13 = num12;
						int num4 = num11;
						if (num13 <= num4)
						{
							string text4 = Strings.Mid(Class4.NombreDe("P", examenes[num12], "compacto"), 1, 20);
							string text5 = Strings.Mid(Class4.NombreDe("P", parametros[num12], "compacto"), 1, 20);
							dGVHistorial.Columns.Add(text5, text4 + " / " + text5 + " " + unidad[num12]);
							dGVHistorial.Columns[num12 + 2].Width = 100;
							num12++;
							continue;
						}
						break;
					}
				}
			}
			else if (!col)
			{
				dGVHistorial.Columns.Add("Examen", "Examen");
				dGVHistorial.Columns.Add("Parametro", "Parametro");
				dGVHistorial.Columns.Add("Unidad", "Unidad");
				dGVHistorial.Columns[0].Width = 150;
				dGVHistorial.Columns[1].Width = 150;
				dGVHistorial.Columns[2].Width = 75;
				dGVHistorial.Columns[2].Frozen = true;
				int num14 = Information.UBound(fechas);
				int num15 = 0;
				while (true)
				{
					int num16 = num15;
					int num4 = num14;
					if (num16 <= num4)
					{
						string text6 = Class4.FechaLegible(fechas[num15]) + " [" + ordenes[num15] + "]";
						dGVHistorial.Columns.Add(text6, text6);
						dGVHistorial.Columns[num15 + 3].Width = 100;
						num15++;
						continue;
					}
					break;
				}
			}
			else
			{
				dGVHistorial.Columns.Add("Orden", "Orden");
				dGVHistorial.Columns[1].Width = 80;
				dGVHistorial.Columns[1].Frozen = true;
				int num17 = Information.UBound(examenes);
				int num18 = 0;
				while (true)
				{
					int num19 = num18;
					int num4 = num17;
					if (num19 > num4)
					{
						break;
					}
					string text7 = Strings.Mid(Class4.NombreDe("P", examenes[num18], "compacto"), 1, 20);
					string text8 = Strings.Mid(Class4.NombreDe("P", parametros[num18], "compacto"), 1, 20);
					dGVHistorial.Columns.Add(text8, text7 + " / " + text8 + " " + unidad[num18]);
					dGVHistorial.Columns[num18 + 2].Width = 100;
					num18++;
				}
			}
			dGVHistorial = null;
		}
	}

	private void BuscarHistorico()
	{
		checked
		{
			string[,] array = new string[Information.UBound(parametros) + 2 + 1, Information.UBound(fechas) + 3 + 1];
			string right = "";
			int num = Information.UBound(parametros);
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				string[] array2 = parametros[num2].Split('/');
				string text = Class4.NombreDe("P", array2[0], "compacto");
				if (Operators.CompareString(text, right, TextCompare: false) != 0)
				{
					array[num2, 0] = text;
					right = text;
				}
				else
				{
					array[num2, 0] = "";
				}
				if (res)
				{
					array[num2, 1] = Class4.NombreDe("P", array2[1], "compacto");
					array[num2, 2] = unidad[num2];
				}
				num2++;
			}
			int num5 = 0;
			int num6 = 0;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE idpaciente= " + TBId.Text + " ORDER BY unico DESC", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					string text3 = default;
					while (oleDbDataReader.Read())
					{
						string text2 = Strings.Format(Conversions.ToInteger(oleDbDataReader["dd"]), "00") + "." + Strings.Format(Conversions.ToInteger(oleDbDataReader["mm"]), "00") + "." + oleDbDataReader["aa"].ToString();
						string value = oleDbDataReader["fabsoluta"].ToString();
						switch (ncorrel)
						{
						case "diario":
							text3 = oleDbDataReader["diario"].ToString();
							break;
						case "mensual":
							text3 = oleDbDataReader["mensual"].ToString();
							break;
						case "anual":
							text3 = oleDbDataReader["anual"].ToString();
							break;
						case "unico":
							text3 = oleDbDataReader["unico"].ToString();
							break;
						case "gdiario":
							text3 = oleDbDataReader["gdiario"].ToString();
							break;
						case "gmensual":
							text3 = oleDbDataReader["gmensual"].ToString();
							break;
						case "ganual":
							text3 = oleDbDataReader["ganual"].ToString();
							break;
						case "gunico":
							text3 = oleDbDataReader["gunico"].ToString();
							break;
						}
						string text4 = "";
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM ordenesL" + oleDbDataReader["tabla"].ToString() + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])), oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (oleDbDataReader2.HasRows)
							{
								oleDbDataReader2.Read();
								text4 = oleDbDataReader2["cuenta"].ToString();
							}
						}
						OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM peticionesL" + oleDbDataReader["tabla"].ToString() + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND estado<> 'Eliminado'", oleDbConnection3);
						using (oleDbConnection3)
						{
							oleDbConnection3.Open();
							OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
							if (!oleDbDataReader3.HasRows)
							{
								continue;
							}
							while (oleDbDataReader3.Read())
							{
								if (!sel)
								{
									if (!col)
									{
										if (!res)
										{
											array[num5, num6] = text2;
											array[num5, num6 + 1] = text3;
											array[num5, num6 + 2] = Class4.NombreDe("P", oleDbDataReader3["examen"].ToString(), "compacto");
											array[num5, num6 + 3] = oleDbDataReader3["estado"].ToString();
											continue;
										}
										int num7 = Conversions.ToInteger(oleDbDataReader3["lineas"]);
										int num8 = 1;
										while (true)
										{
											int num9 = num8;
											int num4 = num7;
											if (num9 <= num4)
											{
												string[] array3 = oleDbDataReader3[num8 + 16].ToString().Split('|');
												if (num8 == 1)
												{
													array[num5, num6] = text2;
													array[num5, num6 + 1] = text3;
													array[num5, num6 + 2] = Class4.NombreDe("P", oleDbDataReader3["examen"].ToString(), "compacto");
													array[num5, num6 + 3] = oleDbDataReader3["estado"].ToString();
													array[num5, num6 + 4] = Class4.NombreDe("P", array3[2].Trim(), "compacto") + "=" + array3[3];
												}
												else
												{
													array[num5, num6] = "";
													array[num5, num6 + 1] = "";
													array[num5, num6 + 2] = "";
													array[num5, num6 + 3] = "";
													array[num5, num6 + 4] = Class4.NombreDe("P", array3[2].Trim(), "compacto") + "=" + array3[3];
												}
												num5++;
												num8++;
												continue;
											}
											break;
										}
									}
									else if (!res)
									{
										string text5 = oleDbDataReader3["estado"].ToString();
										string value2 = oleDbDataReader3["examen"].ToString();
										int num10 = Array.IndexOf(examenes, value2);
										if (num10 != -1)
										{
											array[num5, 2 + num10] = text5;
										}
									}
								}
								else if (!col)
								{
									if (!res)
									{
										int num11 = Array.IndexOf(examenes, oleDbDataReader3["examen"].ToString());
										if (num11 != 1)
										{
											num5 = num11;
											array[num5, 0] = Class4.NombreDe("P", oleDbDataReader3["examen"].ToString(), "compacto");
											num11 = Array.IndexOf(fechas, value);
											if (num11 != -1)
											{
												num6 = num11;
												array[num5, 1 + num6] = oleDbDataReader3["estado"].ToString();
											}
										}
										continue;
									}
									int num12 = Conversions.ToInteger(oleDbDataReader3["lineas"]);
									int num13 = 1;
									while (true)
									{
										int num14 = num13;
										int num4 = num12;
										if (num14 > num4)
										{
											break;
										}
										string[] array4 = oleDbDataReader3[num13 + 16].ToString().Split('|');
										string value3 = oleDbDataReader3["examen"].ToString() + "/" + array4[2].Trim();
										int num15 = Array.IndexOf(parametros, value3);
										if (num15 != -1)
										{
											num5 = num15;
											num15 = Array.IndexOf(fechas, value);
											if (num15 != -1)
											{
												num6 = num15;
												array[num5, 3 + num6] = array4[3];
											}
										}
										num13++;
									}
								}
								else if (!res)
								{
									string text6 = oleDbDataReader3["estado"].ToString();
									string value4 = oleDbDataReader3["examen"].ToString();
									int num16 = Array.IndexOf(examenes, value4);
									if (num16 != -1)
									{
										array[num5, 2 + num16] = text6;
									}
								}
							}
						}
					}
				}
			}
			if (num5 <= 0)
			{
				return;
			}
			int num17 = Information.UBound(parametros);
			int num18 = 0;
			while (true)
			{
				int num19 = num18;
				int num4 = num17;
				if (num19 <= num4)
				{
					switch (Information.UBound(fechas))
					{
					case 0:
						DGVHistorial.Rows.Add(array[num18, 0], array[num18, 1], array[num18, 2], array[num18, 3]);
						break;
					case 1:
						DGVHistorial.Rows.Add(array[num18, 0], array[num18, 1], array[num18, 2], array[num18, 3], array[num18, 4]);
						break;
					case 2:
						DGVHistorial.Rows.Add(array[num18, 0], array[num18, 1], array[num18, 2], array[num18, 3], array[num18, 4], array[num18, 5]);
						break;
					case 3:
						DGVHistorial.Rows.Add(array[num18, 0], array[num18, 1], array[num18, 2], array[num18, 3], array[num18, 4], array[num18, 5], array[num18, 6]);
						break;
					case 4:
						DGVHistorial.Rows.Add(array[num18, 0], array[num18, 1], array[num18, 2], array[num18, 3], array[num18, 4], array[num18, 5], array[num18, 6], array[num18, 7]);
						break;
					case 5:
						DGVHistorial.Rows.Add(array[num18, 0], array[num18, 1], array[num18, 2], array[num18, 3], array[num18, 4], array[num18, 5], array[num18, 6], array[num18, 7], array[num18, 8]);
						break;
					case 6:
						DGVHistorial.Rows.Add(array[num18, 0], array[num18, 1], array[num18, 2], array[num18, 3], array[num18, 4], array[num18, 5], array[num18, 6], array[num18, 7], array[num18, 8], array[num18, 9]);
						break;
					case 7:
						DGVHistorial.Rows.Add(array[num18, 0], array[num18, 1], array[num18, 2], array[num18, 3], array[num18, 4], array[num18, 5], array[num18, 6], array[num18, 7], array[num18, 8], array[num18, 9], array[num18, 10]);
						break;
					case 8:
						DGVHistorial.Rows.Add(array[num18, 0], array[num18, 1], array[num18, 2], array[num18, 3], array[num18, 4], array[num18, 5], array[num18, 6], array[num18, 7], array[num18, 8], array[num18, 9], array[num18, 10], array[num18, 11]);
						break;
					case 9:
						DGVHistorial.Rows.Add(array[num18, 0], array[num18, 1], array[num18, 2], array[num18, 3], array[num18, 4], array[num18, 5], array[num18, 6], array[num18, 7], array[num18, 8], array[num18, 9], array[num18, 10], array[num18, 11], array[num18, 12]);
						break;
					case 10:
						DGVHistorial.Rows.Add(array[num18, 0], array[num18, 1], array[num18, 2], array[num18, 3], array[num18, 4], array[num18, 5], array[num18, 6], array[num18, 7], array[num18, 8], array[num18, 9], array[num18, 10], array[num18, 11], array[num18, 12], array[num18, 13]);
						break;
					case 11:
						DGVHistorial.Rows.Add(array[num18, 0], array[num18, 1], array[num18, 2], array[num18, 3], array[num18, 4], array[num18, 5], array[num18, 6], array[num18, 7], array[num18, 8], array[num18, 9], array[num18, 10], array[num18, 11], array[num18, 12], array[num18, 13], array[num18, 14]);
						break;
					case 12:
						DGVHistorial.Rows.Add(array[num18, 0], array[num18, 1], array[num18, 2], array[num18, 3], array[num18, 4], array[num18, 5], array[num18, 6], array[num18, 7], array[num18, 8], array[num18, 9], array[num18, 10], array[num18, 11], array[num18, 12], array[num18, 13], array[num18, 14], array[num18, 15]);
						break;
					default:
						DGVHistorial.Rows.Add(array[num18, 0], array[num18, 1], array[num18, 2], array[num18, 3], array[num18, 4], array[num18, 5], array[num18, 6], array[num18, 7], array[num18, 8], array[num18, 9], array[num18, 10], array[num18, 11], array[num18, 12], array[num18, 13], array[num18, 14], array[num18, 15], array[num18, 16]);
						break;
					}
					num18++;
					continue;
				}
				break;
			}
		}
	}

	private void BuscarHistorico0()
	{
		int num = 0;
		if (col)
		{
			num = Information.UBound(examenes);
		}
		DGVHistorial.Rows.Clear();
		if (volumen)
		{
			return;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE idpaciente= " + TBId.Text + " ORDER BY unico DESC", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (!oleDbDataReader.HasRows)
				{
					return;
				}
				string text2 = default;
				while (oleDbDataReader.Read())
				{
					string text = Strings.Format(Conversions.ToInteger(oleDbDataReader["dd"]), "00") + "." + Strings.Format(Conversions.ToInteger(oleDbDataReader["mm"]), "00") + "." + oleDbDataReader["aa"].ToString();
					switch (ncorrel)
					{
					case "diario":
						text2 = oleDbDataReader["diario"].ToString();
						break;
					case "mensual":
						text2 = oleDbDataReader["mensual"].ToString();
						break;
					case "anual":
						text2 = oleDbDataReader["anual"].ToString();
						break;
					case "unico":
						text2 = oleDbDataReader["unico"].ToString();
						break;
					case "gdiario":
						text2 = oleDbDataReader["gdiario"].ToString();
						break;
					case "gmensual":
						text2 = oleDbDataReader["gmensual"].ToString();
						break;
					case "ganual":
						text2 = oleDbDataReader["ganual"].ToString();
						break;
					case "gunico":
						text2 = oleDbDataReader["gunico"].ToString();
						break;
					}
					string text3 = "";
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM ordenesL" + oleDbDataReader["tabla"].ToString() + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])), oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
						if (oleDbDataReader2.HasRows)
						{
							oleDbDataReader2.Read();
							text3 = oleDbDataReader2["cuenta"].ToString();
						}
					}
					string[] array = new string[num + 1];
					int num2 = num;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						array[num3] = "";
						num3++;
					}
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM peticionesL" + oleDbDataReader["tabla"].ToString() + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])) + " AND estado<> 'Eliminado'", oleDbConnection3);
					using (oleDbConnection3)
					{
						oleDbConnection3.Open();
						OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
						if (oleDbDataReader3.HasRows)
						{
							while (oleDbDataReader3.Read())
							{
								if (!col)
								{
									if (!res)
									{
										DGVHistorial.Rows.Add(text, text2, Class4.NombreDe("P", oleDbDataReader3["examen"].ToString(), "compacto"), oleDbDataReader3["estado"].ToString());
										continue;
									}
									int num6 = Conversions.ToInteger(oleDbDataReader3["lineas"]);
									int num7 = 1;
									while (true)
									{
										int num8 = num7;
										int num5 = num6;
										if (num8 <= num5)
										{
											string[] array2 = oleDbDataReader3[num7 + 16].ToString().Split('|');
											if (num7 == 1)
											{
												DGVHistorial.Rows.Add(text, text2, Class4.NombreDe("P", oleDbDataReader3["examen"].ToString(), "compacto"), oleDbDataReader3["estado"].ToString(), Class4.NombreDe("P", array2[2].Trim(), "compacto") + "=" + array2[3]);
											}
											else
											{
												DGVHistorial.Rows.Add("", "", "", "", Class4.NombreDe("P", array2[2].Trim(), "compacto") + "=" + array2[3]);
											}
											num7++;
											continue;
										}
										break;
									}
								}
								else if (!res)
								{
									string text4 = oleDbDataReader3["estado"].ToString();
									string value = oleDbDataReader3["examen"].ToString();
									int num9 = Array.IndexOf(examenes, value);
									if (num9 != -1)
									{
										array[num9] = text4;
									}
								}
							}
						}
					}
					if (col)
					{
						switch (num)
						{
						case 0:
							DGVHistorial.Rows.Add(text, text2, array[0]);
							break;
						case 1:
							DGVHistorial.Rows.Add(text, text2, array[0], array[1]);
							break;
						case 2:
							DGVHistorial.Rows.Add(text, text2, array[0], array[1], array[2]);
							break;
						case 3:
							DGVHistorial.Rows.Add(text, text2, array[0], array[1], array[2], array[3]);
							break;
						case 4:
							DGVHistorial.Rows.Add(text, text2, array[0], array[1], array[2], array[3], array[4]);
							break;
						case 5:
							DGVHistorial.Rows.Add(text, text2, array[0], array[1], array[2], array[3], array[4], array[5]);
							break;
						case 6:
							DGVHistorial.Rows.Add(text, text2, array[0], array[1], array[2], array[3], array[4], array[5], array[6]);
							break;
						case 7:
							DGVHistorial.Rows.Add(text, text2, array[0], array[1], array[2], array[3], array[4], array[5], array[6], array[7]);
							break;
						case 8:
							DGVHistorial.Rows.Add(text, text2, array[0], array[1], array[2], array[3], array[4], array[5], array[6], array[7], array[8]);
							break;
						case 9:
							DGVHistorial.Rows.Add(text, text2, array[0], array[1], array[2], array[3], array[4], array[5], array[6], array[7], array[8], array[9]);
							break;
						case 10:
							DGVHistorial.Rows.Add(text, text2, array[0], array[1], array[2], array[3], array[4], array[5], array[6], array[7], array[8], array[9], array[10]);
							break;
						case 11:
							DGVHistorial.Rows.Add(text, text2, array[0], array[1], array[2], array[3], array[4], array[5], array[6], array[7], array[8], array[9], array[10], array[11]);
							break;
						case 12:
							DGVHistorial.Rows.Add(text, text2, array[0], array[1], array[2], array[3], array[4], array[5], array[6], array[7], array[8], array[9], array[10], array[11], array[12]);
							break;
						case 13:
							DGVHistorial.Rows.Add(text, text2, array[0], array[1], array[2], array[3], array[4], array[5], array[6], array[7], array[8], array[9], array[10], array[11], array[12], array[13]);
							break;
						case 14:
							DGVHistorial.Rows.Add(text, text2, array[0], array[1], array[2], array[3], array[4], array[5], array[6], array[7], array[8], array[9], array[10], array[11], array[12], array[13], array[14]);
							break;
						case 15:
							DGVHistorial.Rows.Add(text, text2, array[0], array[1], array[2], array[3], array[4], array[5], array[6], array[7], array[8], array[9], array[10], array[11], array[12], array[13], array[14], array[15]);
							break;
						default:
							DGVHistorial.Rows.Add(text, text2, array[0], array[1], array[2], array[3], array[4], array[5], array[6], array[7], array[8], array[9], array[10], array[11], array[12], array[13], array[14], array[15], array[16]);
							break;
						}
					}
				}
			}
		}
	}

	public void ColorearSeleccion()
	{
		int num = 0;
		int num2 = 0;
		checked
		{
			int num3 = DGVHistorial.Rows.Count - 1;
			int num4 = 0;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				if (Operators.ConditionalCompareObjectNotEqual(DGVHistorial.Rows[num4].Cells[0].Value, "", TextCompare: false))
				{
					num2++;
					if (num2 == 6)
					{
						num2 = 1;
					}
				}
				switch (num2)
				{
				case 1:
					DGVHistorial.Rows[num4].DefaultCellStyle.BackColor = Color.AliceBlue;
					break;
				case 2:
					DGVHistorial.Rows[num4].DefaultCellStyle.BackColor = Color.LightGoldenrodYellow;
					break;
				case 3:
					DGVHistorial.Rows[num4].DefaultCellStyle.BackColor = Color.OldLace;
					break;
				case 4:
					DGVHistorial.Rows[num4].DefaultCellStyle.BackColor = Color.Honeydew;
					break;
				case 5:
					DGVHistorial.Rows[num4].DefaultCellStyle.BackColor = Color.AntiqueWhite;
					break;
				}
				num4++;
			}
		}
	}
}
