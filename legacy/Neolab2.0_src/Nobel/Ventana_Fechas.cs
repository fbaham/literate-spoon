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
public class Ventana_Fechas : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("DGVCitaciones")]
	private DataGridView _DGVCitaciones;

	[AccessedThroughProperty("TBFecha")]
	private TextBox _TBFecha;

	[AccessedThroughProperty("TBToma")]
	private TextBox _TBToma;

	[AccessedThroughProperty("BSgte")]
	private Button _BSgte;

	[AccessedThroughProperty("Label36")]
	private Label _Label36;

	[AccessedThroughProperty("DTPFecha")]
	private DateTimePicker _DTPFecha;

	[AccessedThroughProperty("BAplicar")]
	private Button _BAplicar;

	[AccessedThroughProperty("TBCupos")]
	private TextBox _TBCupos;

	[AccessedThroughProperty("LProc")]
	private Label _LProc;

	[AccessedThroughProperty("TBProc")]
	private TextBox _TBProc;

	[AccessedThroughProperty("CHUrgente")]
	private CheckBox _CHUrgente;

	[AccessedThroughProperty("TBCuposU")]
	private TextBox _TBCuposU;

	[AccessedThroughProperty("TBCweb")]
	private TextBox _TBCweb;

	private string servidorlab;

	private string servidorweb;

	private bool cweb;

	private string[] nombredia;

	internal virtual DataGridView DGVCitaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVCitaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVCitaciones != null)
			{
				_DGVCitaciones.CellContentClick -= DGVCitaciones_CellContentClick;
			}
			_DGVCitaciones = value;
			if (_DGVCitaciones != null)
			{
				_DGVCitaciones.CellContentClick += DGVCitaciones_CellContentClick;
			}
		}
	}

	internal virtual TextBox TBFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFecha = value;
		}
	}

	internal virtual TextBox TBToma
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBToma;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBToma = value;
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

	internal virtual Label Label36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label36 = value;
		}
	}

	internal virtual DateTimePicker DTPFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPFecha = value;
		}
	}

	internal virtual Button BAplicar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAplicar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAplicar != null)
			{
				_BAplicar.Click -= BAplicar_Click;
			}
			_BAplicar = value;
			if (_BAplicar != null)
			{
				_BAplicar.Click += BAplicar_Click;
			}
		}
	}

	internal virtual TextBox TBCupos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCupos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCupos = value;
		}
	}

	internal virtual Label LProc
	{
		[DebuggerNonUserCode]
		get
		{
			return _LProc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LProc = value;
		}
	}

	internal virtual TextBox TBProc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBProc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBProc = value;
		}
	}

	internal virtual CheckBox CHUrgente
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHUrgente;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHUrgente = value;
		}
	}

	internal virtual TextBox TBCuposU
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCuposU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCuposU = value;
		}
	}

	internal virtual TextBox TBCweb
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCweb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCweb = value;
		}
	}

	public Ventana_Fechas()
	{
		Load += Fechas_Load;
		__ENCList.Add(new WeakReference(this));
		nombredia = new string[7];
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
		this._DGVCitaciones = new System.Windows.Forms.DataGridView();
		this._DGVCitaciones.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVCitaciones_CellContentClick);
		this.TBFecha = new System.Windows.Forms.TextBox();
		this.TBToma = new System.Windows.Forms.TextBox();
		this._BSgte = new System.Windows.Forms.Button();
		this._BSgte.Click += new System.EventHandler(this.BSgte_Click);
		this.Label36 = new System.Windows.Forms.Label();
		this.DTPFecha = new System.Windows.Forms.DateTimePicker();
		this._BAplicar = new System.Windows.Forms.Button();
		this._BAplicar.Click += new System.EventHandler(this.BAplicar_Click);
		this.TBCupos = new System.Windows.Forms.TextBox();
		this.LProc = new System.Windows.Forms.Label();
		this.TBProc = new System.Windows.Forms.TextBox();
		this.CHUrgente = new System.Windows.Forms.CheckBox();
		this.TBCuposU = new System.Windows.Forms.TextBox();
		this.TBCweb = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this._DGVCitaciones).BeginInit();
		this.SuspendLayout();
		this._DGVCitaciones.AllowUserToAddRows = false;
		this._DGVCitaciones.AllowUserToDeleteRows = false;
		this._DGVCitaciones.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVCitaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVCitaciones = this._DGVCitaciones;
		System.Drawing.Point location = new System.Drawing.Point(69, 76);
		dGVCitaciones.Location = location;
		this._DGVCitaciones.Name = "DGVCitaciones";
		this._DGVCitaciones.ReadOnly = true;
		this._DGVCitaciones.RowHeadersWidth = 24;
		this._DGVCitaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVCitaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVCitaciones2 = this._DGVCitaciones;
		System.Drawing.Size size = new System.Drawing.Size(313, 353);
		dGVCitaciones2.Size = size;
		this._DGVCitaciones.TabIndex = 227;
		System.Windows.Forms.TextBox tBFecha = this.TBFecha;
		location = new System.Drawing.Point(0, 0);
		tBFecha.Location = location;
		this.TBFecha.Name = "TBFecha";
		System.Windows.Forms.TextBox tBFecha2 = this.TBFecha;
		size = new System.Drawing.Size(73, 21);
		tBFecha2.Size = size;
		this.TBFecha.TabIndex = 228;
		this.TBFecha.Visible = false;
		System.Windows.Forms.TextBox tBToma = this.TBToma;
		location = new System.Drawing.Point(357, 0);
		tBToma.Location = location;
		this.TBToma.Name = "TBToma";
		System.Windows.Forms.TextBox tBToma2 = this.TBToma;
		size = new System.Drawing.Size(73, 21);
		tBToma2.Size = size;
		this.TBToma.TabIndex = 229;
		this.TBToma.Visible = false;
		this._BSgte.BackColor = System.Drawing.Color.Lavender;
		this._BSgte.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bSgte = this._BSgte;
		location = new System.Drawing.Point(323, 437);
		bSgte.Location = location;
		this._BSgte.Name = "BSgte";
		System.Windows.Forms.Button bSgte2 = this._BSgte;
		size = new System.Drawing.Size(29, 24);
		bSgte2.Size = size;
		this._BSgte.TabIndex = 231;
		this._BSgte.Text = "\\/";
		this._BSgte.UseVisualStyleBackColor = false;
		this.Label36.AutoSize = true;
		this.Label36.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label36;
		location = new System.Drawing.Point(84, 19);
		label.Location = location;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label2 = this.Label36;
		size = new System.Drawing.Size(76, 13);
		label2.Size = size;
		this.Label36.TabIndex = 234;
		this.Label36.Text = "Fecha inicial";
		this.DTPFecha.CalendarFont = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFecha.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPFecha = this.DTPFecha;
		location = new System.Drawing.Point(165, 14);
		dTPFecha.Location = location;
		this.DTPFecha.Name = "DTPFecha";
		System.Windows.Forms.DateTimePicker dTPFecha2 = this.DTPFecha;
		size = new System.Drawing.Size(121, 22);
		dTPFecha2.Size = size;
		this.DTPFecha.TabIndex = 233;
		this._BAplicar.BackColor = System.Drawing.Color.LemonChiffon;
		this._BAplicar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bAplicar = this._BAplicar;
		location = new System.Drawing.Point(292, 13);
		bAplicar.Location = location;
		this._BAplicar.Name = "BAplicar";
		System.Windows.Forms.Button bAplicar2 = this._BAplicar;
		size = new System.Drawing.Size(70, 24);
		bAplicar2.Size = size;
		this._BAplicar.TabIndex = 235;
		this._BAplicar.Text = "Aplicar";
		this._BAplicar.UseVisualStyleBackColor = false;
		System.Windows.Forms.TextBox tBCupos = this.TBCupos;
		location = new System.Drawing.Point(13, 440);
		tBCupos.Location = location;
		this.TBCupos.Name = "TBCupos";
		System.Windows.Forms.TextBox tBCupos2 = this.TBCupos;
		size = new System.Drawing.Size(36, 21);
		tBCupos2.Size = size;
		this.TBCupos.TabIndex = 236;
		this.TBCupos.Visible = false;
		this.LProc.AutoSize = true;
		this.LProc.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label lProc = this.LProc;
		location = new System.Drawing.Point(84, 46);
		lProc.Location = location;
		this.LProc.Name = "LProc";
		System.Windows.Forms.Label lProc2 = this.LProc;
		size = new System.Drawing.Size(13, 13);
		lProc2.Size = size;
		this.LProc.TabIndex = 237;
		this.LProc.Text = "?";
		this.TBProc.Enabled = false;
		System.Windows.Forms.TextBox tBProc = this.TBProc;
		location = new System.Drawing.Point(165, 42);
		tBProc.Location = location;
		this.TBProc.Name = "TBProc";
		System.Windows.Forms.TextBox tBProc2 = this.TBProc;
		size = new System.Drawing.Size(196, 21);
		tBProc2.Size = size;
		this.TBProc.TabIndex = 249;
		this.CHUrgente.AutoSize = true;
		System.Windows.Forms.CheckBox cHUrgente = this.CHUrgente;
		location = new System.Drawing.Point(0, 22);
		cHUrgente.Location = location;
		this.CHUrgente.Name = "CHUrgente";
		System.Windows.Forms.CheckBox cHUrgente2 = this.CHUrgente;
		size = new System.Drawing.Size(70, 17);
		cHUrgente2.Size = size;
		this.CHUrgente.TabIndex = 250;
		this.CHUrgente.Text = "urgente";
		this.CHUrgente.UseVisualStyleBackColor = true;
		this.CHUrgente.Visible = false;
		System.Windows.Forms.TextBox tBCuposU = this.TBCuposU;
		location = new System.Drawing.Point(55, 440);
		tBCuposU.Location = location;
		this.TBCuposU.Name = "TBCuposU";
		System.Windows.Forms.TextBox tBCuposU2 = this.TBCuposU;
		size = new System.Drawing.Size(36, 21);
		tBCuposU2.Size = size;
		this.TBCuposU.TabIndex = 251;
		this.TBCuposU.Visible = false;
		System.Windows.Forms.TextBox tBCweb = this.TBCweb;
		location = new System.Drawing.Point(392, 440);
		tBCweb.Location = location;
		this.TBCweb.Name = "TBCweb";
		System.Windows.Forms.TextBox tBCweb2 = this.TBCweb;
		size = new System.Drawing.Size(38, 21);
		tBCweb2.Size = size;
		this.TBCweb.TabIndex = 252;
		this.TBCweb.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(448, 467);
		this.ClientSize = size;
		this.Controls.Add(this.TBCweb);
		this.Controls.Add(this.TBCuposU);
		this.Controls.Add(this.CHUrgente);
		this.Controls.Add(this.TBProc);
		this.Controls.Add(this.LProc);
		this.Controls.Add(this.TBCupos);
		this.Controls.Add(this._BAplicar);
		this.Controls.Add(this.Label36);
		this.Controls.Add(this.DTPFecha);
		this.Controls.Add(this._BSgte);
		this.Controls.Add(this.TBToma);
		this.Controls.Add(this.TBFecha);
		this.Controls.Add(this._DGVCitaciones);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Fechas";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Fechas para Citaciones";
		((System.ComponentModel.ISupportInitialize)this._DGVCitaciones).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Fechas_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		servidorweb = MyProject.Forms.Menu11_Citaciones.LServidorWeb.Text;
		if (Operators.CompareString(TBCweb.Text, "1", TextCompare: false) == 0)
		{
			cweb = true;
		}
		else
		{
			cweb = false;
		}
		nombredia[0] = "Domingo";
		nombredia[1] = "Lunes";
		nombredia[2] = "Martes";
		nombredia[3] = "Miércoles";
		nombredia[4] = "Jueves";
		nombredia[5] = "Viernes";
		nombredia[6] = "Sábado";
		FijarColumnas();
		DTPFecha.Value = Conversions.ToDate(Class4.FechaLegible(TBFecha.Text));
		LeerCitaciones(Conversions.ToInteger(TBFecha.Text), TBProc.Text);
	}

	public void FijarColumnas()
	{
		DataGridView dGVCitaciones = DGVCitaciones;
		dGVCitaciones.Columns.Clear();
		dGVCitaciones.Columns.Add("Fecha", "Fecha");
		dGVCitaciones.Columns[0].Width = 80;
		dGVCitaciones.Columns.Add("Dia", "Dia");
		dGVCitaciones.Columns[1].Width = 80;
		if (Conversions.ToInteger(TBCupos.Text) > 0)
		{
			dGVCitaciones.Columns.Add("Cupos", "Cupos");
			dGVCitaciones.Columns[2].Width = 60;
			dGVCitaciones.Columns.Add("Citados", "Citados");
			dGVCitaciones.Columns[3].Width = 60;
			dGVCitaciones.Columns.Add("Libres", "Libres");
			dGVCitaciones.Columns[4].Width = 60;
			DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
			dataGridViewButtonColumn.Name = "Sel";
			dataGridViewButtonColumn.HeaderText = "";
			dGVCitaciones.Columns.Add(dataGridViewButtonColumn);
			dGVCitaciones.Columns[5].Width = 50;
			dGVCitaciones.Columns.Add("", "");
			dGVCitaciones.Columns[6].Width = 18;
			DataGridView dataGridView = dGVCitaciones;
			Size size = new Size(433, 353);
			dataGridView.Size = size;
			DataGridView dataGridView2 = dGVCitaciones;
			Point location = new Point(8, 76);
			dataGridView2.Location = location;
		}
		else
		{
			dGVCitaciones.Columns.Add("Citados", "Citados");
			dGVCitaciones.Columns[2].Width = 60;
			DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
			dataGridViewButtonColumn2.Name = "Sel";
			dataGridViewButtonColumn2.HeaderText = "";
			dGVCitaciones.Columns.Add(dataGridViewButtonColumn2);
			dGVCitaciones.Columns[3].Width = 50;
			dGVCitaciones.Columns.Add("", "");
			dGVCitaciones.Columns[4].Width = 18;
			DataGridView dataGridView3 = dGVCitaciones;
			Size size = new Size(313, 353);
			dataGridView3.Size = size;
			DataGridView dataGridView4 = dGVCitaciones;
			Point location = new Point(68, 76);
			dataGridView4.Location = location;
		}
		dGVCitaciones.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVCitaciones = null;
	}

	public void LeerCitaciones(int ff, string proc)
	{
		string connectionString = servidorlab;
		if (cweb)
		{
			connectionString = servidorweb;
		}
		DGVCitaciones.Rows.Clear();
		int num = 1;
		while (num <= 15)
		{
			if (!EsExcluida(ff))
			{
				int dayOfWeek = (int)Conversions.ToDate(Class4.FechaLegible(Conversions.ToString(ff))).DayOfWeek;
				int num2 = 0;
				string text = "";
				if (Operators.CompareString(proc, "(todas)", TextCompare: false) != 0)
				{
					text = " AND elemento1= '" + Class4.CodigoDe("E1", proc) + "'";
				}
				OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT COUNT(fatencion) AS cantidad FROM citacionesL WHERE fatencion= " + Conversions.ToString(ff) + text + " AND estado<> 'Anulado'", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						oleDbDataReader.Read();
						num2 = Conversions.ToInteger(oleDbDataReader["cantidad"]);
					}
				}
				checked
				{
					if (Conversions.ToInteger(TBCupos.Text) > 0)
					{
						DGVCitaciones.Rows.Add(Class4.FechaLegible(Conversions.ToString(ff)), nombredia[dayOfWeek], TBCupos.Text, num2, Conversions.ToInteger(TBCupos.Text) - num2, "Tomar");
					}
					else
					{
						DGVCitaciones.Rows.Add(Class4.FechaLegible(Conversions.ToString(ff)), nombredia[dayOfWeek], num2, "Tomar");
					}
					num++;
				}
			}
			DateTime dateValue = Conversions.ToDate(Strings.Mid(Conversions.ToString(ff), 7, 2) + "-" + Strings.Mid(Conversions.ToString(ff), 5, 2) + "-" + Strings.Mid(Conversions.ToString(ff), 1, 4));
			DateTime dateTime = DateAndTime.DateAdd(DateInterval.Day, 1.0, dateValue);
			ff = Conversions.ToInteger(dateTime.Year + dateTime.Month.ToString("00") + dateTime.Day.ToString("00"));
			TBFecha.Text = ff.ToString();
		}
	}

	private void BAplicar_Click(object sender, EventArgs e)
	{
		TBFecha.Text = DTPFecha.Value.Year + DTPFecha.Value.Month.ToString("00") + DTPFecha.Value.Day.ToString("00");
		LeerCitaciones(Conversions.ToInteger(TBFecha.Text), TBProc.Text);
	}

	private void BSgte_Click(object sender, EventArgs e)
	{
		LeerCitaciones(Conversions.ToInteger(TBFecha.Text), TBProc.Text);
	}

	private void DGVCitaciones_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 3)
		{
			if (e.RowIndex == -1)
			{
				return;
			}
			switch (Conversions.ToInteger(TBCupos.Text))
			{
			case -1:
			{
				string fecha = Conversions.ToString(DGVCitaciones.Rows[e.RowIndex].Cells[0].Value);
				TBToma.Text = Conversions.ToString(Class4.FAbsoluta(fecha));
				Hide();
				break;
			}
			case 0:
				MessageBox.Show("la asignación de la hora debe ser efectuada en módulo de Cupos por Exámenes", "Nota", MessageBoxButtons.OK);
				Hide();
				break;
			}
		}
		if (e.ColumnIndex != 5 || e.RowIndex == -1)
		{
			return;
		}
		if (Operators.ConditionalCompareObjectLess(DGVCitaciones.Rows[e.RowIndex].Cells[4].Value, 1, TextCompare: false))
		{
			if (!CHUrgente.Checked)
			{
				MessageBox.Show("ya están asignados todos los cupos disponibles para este día", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			if ((Conversions.ToInteger(TBCuposU.Text) > 0) & (UrgentesDel(Class4.FAbsolutaF(DTPFecha.Value)) == Conversions.ToInteger(TBCuposU.Text)))
			{
				MessageBox.Show("ya están asignados todos los cupos disponibles para este día y tampoco puede ser marcado como urgente", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
		}
		string fecha2 = Conversions.ToString(DGVCitaciones.Rows[e.RowIndex].Cells[0].Value);
		TBToma.Text = Conversions.ToString(Class4.FAbsoluta(fecha2));
		Hide();
	}

	public bool EsExcluida(int fecha)
	{
		string connectionString = servidorlab;
		if (cweb)
		{
			connectionString = servidorweb;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM exclusionesL WHERE fecha= " + Conversions.ToString(fecha), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public int UrgentesDel(int fecha)
	{
		string connectionString = servidorlab;
		if (cweb)
		{
			connectionString = servidorweb;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT COUNT(urgente) AS cantidad FROM citacionesL WHERE fatencion= " + Conversions.ToString(fecha) + " AND urgente= 1", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["cantidad"]);
			}
			return 0;
		}
	}
}
