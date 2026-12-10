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
public class Ventana_HistoricoP : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	[AccessedThroughProperty("TBCedula")]
	private TextBox _TBCedula;

	[AccessedThroughProperty("DGVHistorial")]
	private DataGridView _DGVHistorial;

	[AccessedThroughProperty("BCerrar")]
	private Button _BCerrar;

	[AccessedThroughProperty("TBId")]
	private TextBox _TBId;

	[AccessedThroughProperty("TBNCorrel")]
	private TextBox _TBNCorrel;

	[AccessedThroughProperty("LIni")]
	private Label _LIni;

	[AccessedThroughProperty("LVol")]
	private Label _LVol;

	[AccessedThroughProperty("LExt")]
	private Label _LExt;

	private string servidorlab;

	private string perfil;

	private string ncorrel;

	private bool volumen;

	private bool dual;

	private DateTime finicio;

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

	[DebuggerNonUserCode]
	public Ventana_HistoricoP()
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
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.TBNombre = new System.Windows.Forms.TextBox();
		this.TBCedula = new System.Windows.Forms.TextBox();
		this.DGVHistorial = new System.Windows.Forms.DataGridView();
		this._BCerrar = new System.Windows.Forms.Button();
		this._BCerrar.Click += new System.EventHandler(this.BCerrar_Click);
		this.TBId = new System.Windows.Forms.TextBox();
		this.TBNCorrel = new System.Windows.Forms.TextBox();
		this.LIni = new System.Windows.Forms.Label();
		this.LVol = new System.Windows.Forms.Label();
		this.LExt = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DGVHistorial).BeginInit();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(71, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(26, 13);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Rut";
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(216, 16);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(52, 13);
		label4.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Nombre";
		this.TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombre.Enabled = false;
		this.TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		location = new System.Drawing.Point(274, 12);
		tBNombre.Location = location;
		this.TBNombre.MaxLength = 50;
		this.TBNombre.Name = "TBNombre";
		this.TBNombre.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		size = new System.Drawing.Size(260, 23);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 83;
		this.TBCedula.BackColor = System.Drawing.SystemColors.Control;
		this.TBCedula.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCedula.Enabled = false;
		this.TBCedula.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCedula = this.TBCedula;
		location = new System.Drawing.Point(103, 12);
		tBCedula.Location = location;
		this.TBCedula.MaxLength = 50;
		this.TBCedula.Name = "TBCedula";
		this.TBCedula.ReadOnly = true;
		System.Windows.Forms.TextBox tBCedula2 = this.TBCedula;
		size = new System.Drawing.Size(98, 23);
		tBCedula2.Size = size;
		this.TBCedula.TabIndex = 84;
		this.DGVHistorial.AllowUserToAddRows = false;
		this.DGVHistorial.AllowUserToDeleteRows = false;
		this.DGVHistorial.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVHistorial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVHistorial = this.DGVHistorial;
		location = new System.Drawing.Point(17, 48);
		dGVHistorial.Location = location;
		this.DGVHistorial.Name = "DGVHistorial";
		this.DGVHistorial.ReadOnly = true;
		this.DGVHistorial.RowHeadersWidth = 24;
		this.DGVHistorial.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVHistorial2 = this.DGVHistorial;
		size = new System.Drawing.Size(556, 213);
		dGVHistorial2.Size = size;
		this.DGVHistorial.TabIndex = 85;
		System.Windows.Forms.Button bCerrar = this._BCerrar;
		location = new System.Drawing.Point(250, 267);
		bCerrar.Location = location;
		this._BCerrar.Name = "BCerrar";
		System.Windows.Forms.Button bCerrar2 = this._BCerrar;
		size = new System.Drawing.Size(67, 24);
		bCerrar2.Size = size;
		this._BCerrar.TabIndex = 86;
		this._BCerrar.Text = "Volver";
		this._BCerrar.UseVisualStyleBackColor = true;
		this.TBId.BackColor = System.Drawing.SystemColors.Control;
		this.TBId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBId.Enabled = false;
		this.TBId.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBId = this.TBId;
		location = new System.Drawing.Point(44, 270);
		tBId.Location = location;
		this.TBId.MaxLength = 50;
		this.TBId.Name = "TBId";
		this.TBId.ReadOnly = true;
		System.Windows.Forms.TextBox tBId2 = this.TBId;
		size = new System.Drawing.Size(98, 23);
		tBId2.Size = size;
		this.TBId.TabIndex = 87;
		this.TBId.Visible = false;
		this.TBNCorrel.BackColor = System.Drawing.SystemColors.Control;
		this.TBNCorrel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNCorrel.Enabled = false;
		this.TBNCorrel.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNCorrel = this.TBNCorrel;
		location = new System.Drawing.Point(382, 270);
		tBNCorrel.Location = location;
		this.TBNCorrel.MaxLength = 50;
		this.TBNCorrel.Name = "TBNCorrel";
		this.TBNCorrel.ReadOnly = true;
		System.Windows.Forms.TextBox tBNCorrel2 = this.TBNCorrel;
		size = new System.Drawing.Size(98, 23);
		tBNCorrel2.Size = size;
		this.TBNCorrel.TabIndex = 88;
		this.TBNCorrel.Visible = false;
		this.LIni.AutoSize = true;
		System.Windows.Forms.Label lIni = this.LIni;
		location = new System.Drawing.Point(536, 276);
		lIni.Location = location;
		this.LIni.Name = "LIni";
		System.Windows.Forms.Label lIni2 = this.LIni;
		size = new System.Drawing.Size(13, 13);
		lIni2.Size = size;
		this.LIni.TabIndex = 109;
		this.LIni.Text = "?";
		this.LIni.Visible = false;
		this.LVol.AutoSize = true;
		System.Windows.Forms.Label lVol = this.LVol;
		location = new System.Drawing.Point(497, 276);
		lVol.Location = location;
		this.LVol.Name = "LVol";
		System.Windows.Forms.Label lVol2 = this.LVol;
		size = new System.Drawing.Size(13, 13);
		lVol2.Size = size;
		this.LVol.TabIndex = 108;
		this.LVol.Text = "?";
		this.LVol.Visible = false;
		this.LExt.AutoSize = true;
		System.Windows.Forms.Label lExt = this.LExt;
		location = new System.Drawing.Point(172, 275);
		lExt.Location = location;
		this.LExt.Name = "LExt";
		System.Windows.Forms.Label lExt2 = this.LExt;
		size = new System.Drawing.Size(13, 13);
		lExt2.Size = size;
		this.LExt.TabIndex = 110;
		this.LExt.Text = "?";
		this.LExt.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(589, 299);
		this.ClientSize = size;
		this.Controls.Add(this.LExt);
		this.Controls.Add(this.LIni);
		this.Controls.Add(this.LVol);
		this.Controls.Add(this.TBNCorrel);
		this.Controls.Add(this.TBId);
		this.Controls.Add(this._BCerrar);
		this.Controls.Add(this.DGVHistorial);
		this.Controls.Add(this.TBCedula);
		this.Controls.Add(this.TBNombre);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_HistoricoP";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Historial del Paciente]";
		((System.ComponentModel.ISupportInitialize)this.DGVHistorial).EndInit();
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
		FijarColumnas();
		BuscarHistorico();
	}

	private void BCerrar_Click(object sender, EventArgs e)
	{
		Hide();
	}

	private void FijarColumnas()
	{
		DataGridView dGVHistorial = DGVHistorial;
		dGVHistorial.Columns.Clear();
		dGVHistorial.Columns.Add("Fecha", "Fecha");
		dGVHistorial.Columns[0].Width = 80;
		if (Operators.CompareString(LExt.Text, "0", TextCompare: false) == 0)
		{
			dGVHistorial.Columns.Add("Orden", "Orden");
			dGVHistorial.Columns[1].Width = 80;
			dGVHistorial.Columns.Add("Examen", "Examen");
			dGVHistorial.Columns.Add("Estado", "Estado");
			dGVHistorial.Columns[2].Width = 250;
			dGVHistorial.Columns[3].Width = 100;
			dGVHistorial.Columns.Add("", "");
			dGVHistorial.Columns[4].Width = 20;
		}
		if (Operators.CompareString(LExt.Text, "1", TextCompare: false) == 0)
		{
			dGVHistorial.Columns.Add("Id", "Id");
			dGVHistorial.Columns[1].Width = 80;
			dGVHistorial.Columns.Add("Examen", "Examen");
			dGVHistorial.Columns.Add("Estado", "Estado");
			dGVHistorial.Columns.Add("Resultado", "Resultado");
			dGVHistorial.Columns[2].Width = 80;
			dGVHistorial.Columns[3].Width = 80;
			dGVHistorial.Columns[4].Width = 190;
			dGVHistorial.Columns.Add("", "");
			dGVHistorial.Columns[5].Width = 20;
		}
		dGVHistorial.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVHistorial = null;
	}

	private void BuscarHistorico()
	{
		DGVHistorial.Rows.Clear();
		if (!volumen)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE idpaciente= " + Conversions.ToString(Conversions.ToInteger(TBId.Text)) + " ORDER BY unico DESC", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (!oleDbDataReader.HasRows)
				{
					return;
				}
				string text3 = default;
				while (oleDbDataReader.Read())
				{
					string text = Strings.Format(Conversions.ToInteger(oleDbDataReader["dd"]), "00") + "." + Strings.Format(Conversions.ToInteger(oleDbDataReader["mm"]), "00") + "." + oleDbDataReader["aa"].ToString();
					string text2 = "";
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM ordenesL" + oleDbDataReader["tabla"].ToString() + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader["unico"])), oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
						if (oleDbDataReader2.HasRows)
						{
							oleDbDataReader2.Read();
							text2 = oleDbDataReader2["cuenta"].ToString();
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
							string[] array = oleDbDataReader3["resultado1"].ToString().Split('|');
							if (Operators.CompareString(LExt.Text, "0", TextCompare: false) == 0)
							{
								DGVHistorial.Rows.Add(text, text3, Class4.NombreDe("P", oleDbDataReader3["examen"].ToString(), "compacto"), oleDbDataReader3["estado"].ToString());
							}
							if (Operators.CompareString(LExt.Text, "1", TextCompare: false) == 0)
							{
								DGVHistorial.Rows.Add(text, text2, Class4.NombreDe("P", oleDbDataReader3["examen"].ToString(), "compacto"), oleDbDataReader3["estado"].ToString(), array[3]);
							}
						}
					}
				}
				return;
			}
		}
		int year = finicio.Year;
		int year2 = DateTime.Now.Year;
		string text6 = default;
		for (int num = year2; num <= year; num = checked(num - 1))
		{
			string text4 = num.ToString();
			if (dual & (Operators.CompareString(text4, DateAndTime.Now.Year.ToString(), TextCompare: false) == 0))
			{
				text4 = "";
			}
			OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM ordenesL" + text4 + " WHERE idpaciente= " + Conversions.ToString(Conversions.ToInteger(TBId.Text)) + " ORDER BY unico DESC", oleDbConnection4);
			using (oleDbConnection4)
			{
				oleDbConnection4.Open();
				OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
				if (oleDbDataReader4.HasRows)
				{
					while (oleDbDataReader4.Read())
					{
						string text5 = Strings.Format(Conversions.ToInteger(oleDbDataReader4["dd"]), "00") + "." + Strings.Format(Conversions.ToInteger(oleDbDataReader4["mm"]), "00") + "." + oleDbDataReader4["aa"].ToString();
						OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM peticionesL" + oleDbDataReader4["tabla"].ToString() + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader4["unico"])) + " AND estado<> 'Eliminado'", oleDbConnection4);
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
								switch (ncorrel)
								{
								case "diario":
									text6 = oleDbDataReader4["diario"].ToString();
									break;
								case "mensual":
									text6 = oleDbDataReader4["mensual"].ToString();
									break;
								case "anual":
									text6 = oleDbDataReader4["anual"].ToString();
									break;
								case "unico":
									text6 = oleDbDataReader4["unico"].ToString();
									break;
								case "gdiario":
									text6 = oleDbDataReader4["gdiario"].ToString();
									break;
								case "gmensual":
									text6 = oleDbDataReader4["gmensual"].ToString();
									break;
								case "ganual":
									text6 = oleDbDataReader4["ganual"].ToString();
									break;
								case "gunico":
									text6 = oleDbDataReader4["gunico"].ToString();
									break;
								}
								DGVHistorial.Rows.Add(text5, text6, Class4.NombreDe("P", oleDbDataReader5["examen"].ToString(), "compacto"), oleDbDataReader5["estado"].ToString());
							}
						}
					}
				}
			}
		}
	}
}
