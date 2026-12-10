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
public class Ventana_FechasconDetalle : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("BSgte")]
	private Button _BSgte;

	[AccessedThroughProperty("DTPFecha")]
	private DateTimePicker _DTPFecha;

	[AccessedThroughProperty("TBToma")]
	private TextBox _TBToma;

	[AccessedThroughProperty("TBFecha")]
	private TextBox _TBFecha;

	[AccessedThroughProperty("DGVCitaciones")]
	private DataGridView _DGVCitaciones;

	[AccessedThroughProperty("BAnterior")]
	private Button _BAnterior;

	[AccessedThroughProperty("BTomar")]
	private Button _BTomar;

	[AccessedThroughProperty("TBExamenes")]
	private TextBox _TBExamenes;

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

	private const int indcit = 19;

	private string[] cexamen;

	private string[] nexamen;

	private int[] cantidad;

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
			if (_DTPFecha != null)
			{
				_DTPFecha.ValueChanged -= DTPFecha_ValueChanged;
			}
			_DTPFecha = value;
			if (_DTPFecha != null)
			{
				_DTPFecha.ValueChanged += DTPFecha_ValueChanged;
			}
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
			_DGVCitaciones = value;
		}
	}

	internal virtual Button BAnterior
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAnterior;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAnterior != null)
			{
				_BAnterior.Click -= BAnterior_Click;
			}
			_BAnterior = value;
			if (_BAnterior != null)
			{
				_BAnterior.Click += BAnterior_Click;
			}
		}
	}

	internal virtual Button BTomar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BTomar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BTomar != null)
			{
				_BTomar.Click -= BTomar_Click;
			}
			_BTomar = value;
			if (_BTomar != null)
			{
				_BTomar.Click += BTomar_Click;
			}
		}
	}

	internal virtual TextBox TBExamenes
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBExamenes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBExamenes = value;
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

	public Ventana_FechasconDetalle()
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
		this._BSgte = new System.Windows.Forms.Button();
		this._BSgte.Click += new System.EventHandler(this.BSgte_Click);
		this._DTPFecha = new System.Windows.Forms.DateTimePicker();
		this._DTPFecha.ValueChanged += new System.EventHandler(this.DTPFecha_ValueChanged);
		this.TBToma = new System.Windows.Forms.TextBox();
		this.TBFecha = new System.Windows.Forms.TextBox();
		this.DGVCitaciones = new System.Windows.Forms.DataGridView();
		this._BAnterior = new System.Windows.Forms.Button();
		this._BAnterior.Click += new System.EventHandler(this.BAnterior_Click);
		this._BTomar = new System.Windows.Forms.Button();
		this._BTomar.Click += new System.EventHandler(this.BTomar_Click);
		this.TBExamenes = new System.Windows.Forms.TextBox();
		this.TBCupos = new System.Windows.Forms.TextBox();
		this.LProc = new System.Windows.Forms.Label();
		this.TBProc = new System.Windows.Forms.TextBox();
		this.CHUrgente = new System.Windows.Forms.CheckBox();
		this.TBCuposU = new System.Windows.Forms.TextBox();
		this.TBCweb = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this.DGVCitaciones).BeginInit();
		this.SuspendLayout();
		this._BSgte.BackColor = System.Drawing.Color.LemonChiffon;
		this._BSgte.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bSgte = this._BSgte;
		System.Drawing.Point location = new System.Drawing.Point(378, 17);
		bSgte.Location = location;
		this._BSgte.Name = "BSgte";
		System.Windows.Forms.Button bSgte2 = this._BSgte;
		System.Drawing.Size size = new System.Drawing.Size(34, 24);
		bSgte2.Size = size;
		this._BSgte.TabIndex = 241;
		this._BSgte.Text = ">";
		this._BSgte.UseVisualStyleBackColor = false;
		this._DTPFecha.CalendarFont = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._DTPFecha.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.DateTimePicker dTPFecha = this._DTPFecha;
		location = new System.Drawing.Point(78, 18);
		dTPFecha.Location = location;
		this._DTPFecha.Name = "DTPFecha";
		System.Windows.Forms.DateTimePicker dTPFecha2 = this._DTPFecha;
		size = new System.Drawing.Size(294, 22);
		dTPFecha2.Size = size;
		this._DTPFecha.TabIndex = 239;
		System.Windows.Forms.TextBox tBToma = this.TBToma;
		location = new System.Drawing.Point(366, 0);
		tBToma.Location = location;
		this.TBToma.Name = "TBToma";
		System.Windows.Forms.TextBox tBToma2 = this.TBToma;
		size = new System.Drawing.Size(73, 21);
		tBToma2.Size = size;
		this.TBToma.TabIndex = 238;
		this.TBToma.Visible = false;
		System.Windows.Forms.TextBox tBFecha = this.TBFecha;
		location = new System.Drawing.Point(7, 0);
		tBFecha.Location = location;
		this.TBFecha.Name = "TBFecha";
		System.Windows.Forms.TextBox tBFecha2 = this.TBFecha;
		size = new System.Drawing.Size(73, 21);
		tBFecha2.Size = size;
		this.TBFecha.TabIndex = 237;
		this.TBFecha.Visible = false;
		this.DGVCitaciones.AllowUserToAddRows = false;
		this.DGVCitaciones.AllowUserToDeleteRows = false;
		this.DGVCitaciones.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVCitaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVCitaciones = this.DGVCitaciones;
		location = new System.Drawing.Point(78, 79);
		dGVCitaciones.Location = location;
		this.DGVCitaciones.Name = "DGVCitaciones";
		this.DGVCitaciones.ReadOnly = true;
		this.DGVCitaciones.RowHeadersWidth = 24;
		this.DGVCitaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVCitaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVCitaciones2 = this.DGVCitaciones;
		size = new System.Drawing.Size(294, 525);
		dGVCitaciones2.Size = size;
		this.DGVCitaciones.TabIndex = 236;
		this._BAnterior.BackColor = System.Drawing.Color.LemonChiffon;
		this._BAnterior.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bAnterior = this._BAnterior;
		location = new System.Drawing.Point(36, 17);
		bAnterior.Location = location;
		this._BAnterior.Name = "BAnterior";
		System.Windows.Forms.Button bAnterior2 = this._BAnterior;
		size = new System.Drawing.Size(34, 24);
		bAnterior2.Size = size;
		this._BAnterior.TabIndex = 242;
		this._BAnterior.Text = "<";
		this._BAnterior.UseVisualStyleBackColor = false;
		this._BTomar.BackColor = System.Drawing.Color.LemonChiffon;
		this._BTomar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bTomar = this._BTomar;
		location = new System.Drawing.Point(192, 610);
		bTomar.Location = location;
		this._BTomar.Name = "BTomar";
		System.Windows.Forms.Button bTomar2 = this._BTomar;
		size = new System.Drawing.Size(70, 24);
		bTomar2.Size = size;
		this._BTomar.TabIndex = 243;
		this._BTomar.Text = "Tomar";
		this._BTomar.UseVisualStyleBackColor = false;
		System.Windows.Forms.TextBox tBExamenes = this.TBExamenes;
		location = new System.Drawing.Point(108, 0);
		tBExamenes.Location = location;
		this.TBExamenes.Name = "TBExamenes";
		System.Windows.Forms.TextBox tBExamenes2 = this.TBExamenes;
		size = new System.Drawing.Size(235, 21);
		tBExamenes2.Size = size;
		this.TBExamenes.TabIndex = 244;
		this.TBExamenes.Visible = false;
		System.Windows.Forms.TextBox tBCupos = this.TBCupos;
		location = new System.Drawing.Point(7, 615);
		tBCupos.Location = location;
		this.TBCupos.Name = "TBCupos";
		System.Windows.Forms.TextBox tBCupos2 = this.TBCupos;
		size = new System.Drawing.Size(36, 21);
		tBCupos2.Size = size;
		this.TBCupos.TabIndex = 245;
		this.TBCupos.Visible = false;
		this.LProc.AutoSize = true;
		this.LProc.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label lProc = this.LProc;
		location = new System.Drawing.Point(84, 50);
		lProc.Location = location;
		this.LProc.Name = "LProc";
		System.Windows.Forms.Label lProc2 = this.LProc;
		size = new System.Drawing.Size(13, 13);
		lProc2.Size = size;
		this.LProc.TabIndex = 247;
		this.LProc.Text = "?";
		this.TBProc.Enabled = false;
		System.Windows.Forms.TextBox tBProc = this.TBProc;
		location = new System.Drawing.Point(192, 46);
		tBProc.Location = location;
		this.TBProc.Name = "TBProc";
		System.Windows.Forms.TextBox tBProc2 = this.TBProc;
		size = new System.Drawing.Size(180, 21);
		tBProc2.Size = size;
		this.TBProc.TabIndex = 248;
		this.CHUrgente.AutoSize = true;
		System.Windows.Forms.CheckBox cHUrgente = this.CHUrgente;
		location = new System.Drawing.Point(7, 22);
		cHUrgente.Location = location;
		this.CHUrgente.Name = "CHUrgente";
		System.Windows.Forms.CheckBox cHUrgente2 = this.CHUrgente;
		size = new System.Drawing.Size(70, 17);
		cHUrgente2.Size = size;
		this.CHUrgente.TabIndex = 251;
		this.CHUrgente.Text = "urgente";
		this.CHUrgente.UseVisualStyleBackColor = true;
		this.CHUrgente.Visible = false;
		System.Windows.Forms.TextBox tBCuposU = this.TBCuposU;
		location = new System.Drawing.Point(46, 615);
		tBCuposU.Location = location;
		this.TBCuposU.Name = "TBCuposU";
		System.Windows.Forms.TextBox tBCuposU2 = this.TBCuposU;
		size = new System.Drawing.Size(36, 21);
		tBCuposU2.Size = size;
		this.TBCuposU.TabIndex = 252;
		this.TBCuposU.Visible = false;
		System.Windows.Forms.TextBox tBCweb = this.TBCweb;
		location = new System.Drawing.Point(401, 615);
		tBCweb.Location = location;
		this.TBCweb.Name = "TBCweb";
		System.Windows.Forms.TextBox tBCweb2 = this.TBCweb;
		size = new System.Drawing.Size(38, 21);
		tBCweb2.Size = size;
		this.TBCweb.TabIndex = 253;
		this.TBCweb.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(448, 643);
		this.ClientSize = size;
		this.Controls.Add(this.TBCweb);
		this.Controls.Add(this.TBCuposU);
		this.Controls.Add(this.TBProc);
		this.Controls.Add(this.LProc);
		this.Controls.Add(this.TBCupos);
		this.Controls.Add(this.TBExamenes);
		this.Controls.Add(this._BTomar);
		this.Controls.Add(this._BAnterior);
		this.Controls.Add(this._BSgte);
		this.Controls.Add(this._DTPFecha);
		this.Controls.Add(this.TBToma);
		this.Controls.Add(this.TBFecha);
		this.Controls.Add(this.DGVCitaciones);
		this.Controls.Add(this.CHUrgente);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_FechasconDetalle";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Fechas para Citación";
		((System.ComponentModel.ISupportInitialize)this.DGVCitaciones).EndInit();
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
		dGVCitaciones.Columns.Add("codigo", "codigo");
		dGVCitaciones.Columns[0].Visible = false;
		dGVCitaciones.Columns.Add("Examen", "Examen");
		dGVCitaciones.Columns[1].Width = 191;
		if (Conversions.ToInteger(TBCupos.Text) == 0)
		{
			dGVCitaciones.Columns.Add("Cupos", "Cupos");
			dGVCitaciones.Columns[2].Width = 60;
			dGVCitaciones.Columns.Add("Citados", "Citados");
			dGVCitaciones.Columns[3].Width = 60;
			dGVCitaciones.Columns.Add("Libres", "Libres");
			dGVCitaciones.Columns[4].Width = 60;
			dGVCitaciones.Columns.Add("hab", "hab");
			dGVCitaciones.Columns[5].Visible = false;
			dGVCitaciones.Columns.Add("", "");
			dGVCitaciones.Columns[6].Width = 18;
			DataGridView dataGridView = dGVCitaciones;
			Size size = new Size(414, 525);
			dataGridView.Size = size;
			DataGridView dataGridView2 = dGVCitaciones;
			Point location = new Point(18, 79);
			dataGridView2.Location = location;
		}
		else
		{
			dGVCitaciones.Columns.Add("Citados", "Citados");
			dGVCitaciones.Columns[2].Width = 60;
			dGVCitaciones.Columns.Add("", "");
			dGVCitaciones.Columns[3].Width = 18;
			DataGridView dataGridView3 = dGVCitaciones;
			Size size = new Size(294, 525);
			dataGridView3.Size = size;
			DataGridView dataGridView4 = dGVCitaciones;
			Point location = new Point(78, 79);
			dataGridView4.Location = location;
		}
		dGVCitaciones.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVCitaciones = null;
	}

	public void LeerExamenes()
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT codigo, compacto FROM examenesdefL WHERE habilitado= 1", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						cexamen = (string[])Utils.CopyArray(cexamen, new string[num + 1]);
						nexamen = (string[])Utils.CopyArray(nexamen, new string[num + 1]);
						cexamen[num] = oleDbDataReader["codigo"].ToString();
						nexamen[num] = oleDbDataReader["compacto"].ToString();
						num++;
					}
				}
			}
		}
	}

	public void LeerCitaciones(int ff, string proc)
	{
		string connectionString = servidorlab;
		if (cweb)
		{
			connectionString = servidorweb;
		}
		string[] array = TBExamenes.Text.Split(';');
		checked
		{
			int num = Information.UBound(array) - 1;
			cantidad = new int[num + 1];
			if (!EsExcluida(ff))
			{
				int dayOfWeek = unchecked((int)Conversions.ToDate(Class4.FechaLegible(Conversions.ToString(ff))).DayOfWeek);
				string text = "";
				if (Operators.CompareString(proc, "(todas)", TextCompare: false) != 0)
				{
					text = " AND elemento1= '" + Class4.CodigoDe("E1", proc) + "'";
				}
				OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM citacionesL WHERE fatencion= " + Conversions.ToString(ff) + text + " AND estado<> 'Anulado'", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						while (oleDbDataReader.Read())
						{
							int num2 = Conversions.ToInteger(oleDbDataReader["lineas"]);
							int num3 = 1;
							while (true)
							{
								int num4 = num3;
								int num5 = num2;
								if (num4 > num5)
								{
									break;
								}
								int num6 = Array.IndexOf(array, oleDbDataReader[num3 + 19].ToString());
								if (num6 > -1)
								{
									int[] array2 = cantidad;
									int num7 = num6;
									array2[num7] = cantidad[num7] + 1;
								}
								num3++;
							}
						}
					}
				}
			}
			DGVCitaciones.Rows.Clear();
			int num8 = num;
			int num9 = 0;
			while (true)
			{
				int num10 = num9;
				int num5 = num8;
				if (num10 > num5)
				{
					break;
				}
				if (Conversions.ToInteger(TBCupos.Text) == 0)
				{
					int num11 = CupoDe(array[num9]);
					if (num11 == 0)
					{
						DGVCitaciones.Rows.Add(array[num9], Class4.NombreDe("P", array[num9], "compacto"), "", cantidad[num9], "", 0);
					}
					else
					{
						DGVCitaciones.Rows.Add(array[num9], Class4.NombreDe("P", array[num9], "compacto"), num11, cantidad[num9], num11 - cantidad[num9], 1);
					}
				}
				else
				{
					DGVCitaciones.Rows.Add(array[num9], Class4.NombreDe("P", array[num9], "compacto"), cantidad[num9]);
				}
				num9++;
			}
		}
	}

	public void LeerCitaciones0(int ff)
	{
		string connectionString = servidorlab;
		if (cweb)
		{
			connectionString = servidorweb;
		}
		int num = Information.UBound(cexamen);
		checked
		{
			cantidad = new int[num + 1];
			if (!EsExcluida(ff))
			{
				int dayOfWeek = unchecked((int)Conversions.ToDate(Class4.FechaLegible(Conversions.ToString(ff))).DayOfWeek);
				OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM citacionesL WHERE fatencion= " + Conversions.ToString(ff) + " AND estado<> 'Anulada'", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						while (oleDbDataReader.Read())
						{
							int num2 = Conversions.ToInteger(oleDbDataReader["lineas"]);
							int num3 = 1;
							while (true)
							{
								int num4 = num3;
								int num5 = num2;
								if (num4 > num5)
								{
									break;
								}
								int num6 = Array.IndexOf(cexamen, oleDbDataReader[num3 + 19].ToString());
								if (num6 > -1)
								{
									int[] array = cantidad;
									int num7 = num6;
									array[num7] = cantidad[num7] + 1;
								}
								num3++;
							}
						}
					}
				}
			}
			DGVCitaciones.Rows.Clear();
			int num8 = num;
			int num9 = 0;
			while (true)
			{
				int num10 = num9;
				int num5 = num8;
				if (num10 <= num5)
				{
					if (cantidad[num9] > 0)
					{
						DGVCitaciones.Rows.Add(cexamen[num9], nexamen[num9], cantidad[num9]);
					}
					num9++;
					continue;
				}
				break;
			}
		}
	}

	private void DTPFecha_ValueChanged(object sender, EventArgs e)
	{
		DateTime value = DTPFecha.Value;
		LeerCitaciones(Class4.FAbsolutaF(value), TBProc.Text);
	}

	private void BSgte_Click(object sender, EventArgs e)
	{
		DateTime dateTime = Conversions.ToDate(DTPFecha.Value.AddDays(1.0).ToShortDateString());
		DTPFecha.Value = dateTime;
		LeerCitaciones(Class4.FAbsolutaF(dateTime), TBProc.Text);
	}

	private void BAnterior_Click(object sender, EventArgs e)
	{
		DateTime dateTime = Conversions.ToDate(DTPFecha.Value.AddDays(-1.0).ToShortDateString());
		DTPFecha.Value = dateTime;
		LeerCitaciones(Class4.FAbsolutaF(dateTime), TBProc.Text);
	}

	private void BTomar_Click(object sender, EventArgs e)
	{
		int num = Conversions.ToInteger(TBCupos.Text);
		checked
		{
			if (num == -1)
			{
				TBToma.Text = Conversions.ToString(Class4.FAbsolutaF(DTPFecha.Value));
				Hide();
			}
			else if (num == 0)
			{
				bool flag = true;
				int num2 = DGVCitaciones.Rows.Count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DGVCitaciones.Rows[num3].Cells[5].Value, 1, TextCompare: false) && Operators.ConditionalCompareObjectLess(DGVCitaciones.Rows[num3].Cells[4].Value, 1, TextCompare: false))
					{
						flag = false;
						break;
					}
					num3++;
				}
				if (!flag)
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
				TBToma.Text = Conversions.ToString(Class4.FAbsolutaF(DTPFecha.Value));
				Hide();
			}
			else if (num > 0)
			{
				MessageBox.Show("la asignación de la hora debe ser efectuada en módulo de Cupos por Pacientes", "Nota", MessageBoxButtons.OK);
				Hide();
			}
		}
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

	public int CupoDe(string examen)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT cupos FROM examenesdefL WHERE codigo= '" + examen + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["cupos"]);
			}
			return 0;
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
