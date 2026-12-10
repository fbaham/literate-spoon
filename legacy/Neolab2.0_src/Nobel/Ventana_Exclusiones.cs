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
public class Ventana_Exclusiones : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("BExcluir")]
	private Button _BExcluir;

	[AccessedThroughProperty("DTPCitacion")]
	private DateTimePicker _DTPCitacion;

	[AccessedThroughProperty("DGVExclusiones")]
	private DataGridView _DGVExclusiones;

	[AccessedThroughProperty("TBCweb")]
	private TextBox _TBCweb;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("DTPDesde")]
	private DateTimePicker _DTPDesde;

	[AccessedThroughProperty("DTPHasta")]
	private DateTimePicker _DTPHasta;

	[AccessedThroughProperty("BGrupal")]
	private Button _BGrupal;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("BBorrar")]
	private Button _BBorrar;

	[AccessedThroughProperty("CHTodos")]
	private CheckBox _CHTodos;

	private string servidorlab;

	private string servidorweb;

	private bool cweb;

	private string[] nombredia;

	internal virtual Button BExcluir
	{
		[DebuggerNonUserCode]
		get
		{
			return _BExcluir;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BExcluir != null)
			{
				_BExcluir.Click -= BExcluir_Click;
			}
			_BExcluir = value;
			if (_BExcluir != null)
			{
				_BExcluir.Click += BExcluir_Click;
			}
		}
	}

	internal virtual DateTimePicker DTPCitacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPCitacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPCitacion = value;
		}
	}

	internal virtual DataGridView DGVExclusiones
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVExclusiones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVExclusiones != null)
			{
				_DGVExclusiones.CellContentClick -= DGVExc_CellContentClick;
			}
			_DGVExclusiones = value;
			if (_DGVExclusiones != null)
			{
				_DGVExclusiones.CellContentClick += DGVExc_CellContentClick;
			}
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

	internal virtual DateTimePicker DTPDesde
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPDesde;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPDesde = value;
		}
	}

	internal virtual DateTimePicker DTPHasta
	{
		[DebuggerNonUserCode]
		get
		{
			return _DTPHasta;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DTPHasta = value;
		}
	}

	internal virtual Button BGrupal
	{
		[DebuggerNonUserCode]
		get
		{
			return _BGrupal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BGrupal != null)
			{
				_BGrupal.Click -= BGrupal_Click;
			}
			_BGrupal = value;
			if (_BGrupal != null)
			{
				_BGrupal.Click += BGrupal_Click;
			}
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

	internal virtual Button BBorrar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBorrar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBorrar != null)
			{
				_BBorrar.Click -= BBorrar_Click;
			}
			_BBorrar = value;
			if (_BBorrar != null)
			{
				_BBorrar.Click += BBorrar_Click;
			}
		}
	}

	internal virtual CheckBox CHTodos
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHTodos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHTodos = value;
		}
	}

	public Ventana_Exclusiones()
	{
		Load += Exclusiones_Load;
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
		this._BExcluir = new System.Windows.Forms.Button();
		this._BExcluir.Click += new System.EventHandler(this.BExcluir_Click);
		this.DTPCitacion = new System.Windows.Forms.DateTimePicker();
		this._DGVExclusiones = new System.Windows.Forms.DataGridView();
		this._DGVExclusiones.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVExc_CellContentClick);
		this.TBCweb = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.DTPDesde = new System.Windows.Forms.DateTimePicker();
		this.DTPHasta = new System.Windows.Forms.DateTimePicker();
		this._BGrupal = new System.Windows.Forms.Button();
		this._BGrupal.Click += new System.EventHandler(this.BGrupal_Click);
		this.Label2 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this._BBorrar = new System.Windows.Forms.Button();
		this._BBorrar.Click += new System.EventHandler(this.BBorrar_Click);
		this.CHTodos = new System.Windows.Forms.CheckBox();
		((System.ComponentModel.ISupportInitialize)this._DGVExclusiones).BeginInit();
		this.SuspendLayout();
		this._BExcluir.BackColor = System.Drawing.Color.LemonChiffon;
		this._BExcluir.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bExcluir = this._BExcluir;
		System.Drawing.Point location = new System.Drawing.Point(208, 21);
		bExcluir.Location = location;
		this._BExcluir.Name = "BExcluir";
		System.Windows.Forms.Button bExcluir2 = this._BExcluir;
		System.Drawing.Size size = new System.Drawing.Size(89, 24);
		bExcluir2.Size = size;
		this._BExcluir.TabIndex = 225;
		this._BExcluir.Text = "Excluir Fecha";
		this._BExcluir.UseVisualStyleBackColor = false;
		this.DTPCitacion.CalendarFont = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPCitacion.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPCitacion.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPCitacion = this.DTPCitacion;
		location = new System.Drawing.Point(81, 22);
		dTPCitacion.Location = location;
		this.DTPCitacion.Name = "DTPCitacion";
		System.Windows.Forms.DateTimePicker dTPCitacion2 = this.DTPCitacion;
		size = new System.Drawing.Size(121, 22);
		dTPCitacion2.Size = size;
		this.DTPCitacion.TabIndex = 224;
		this._DGVExclusiones.AllowUserToAddRows = false;
		this._DGVExclusiones.AllowUserToDeleteRows = false;
		this._DGVExclusiones.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVExclusiones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVExclusiones = this._DGVExclusiones;
		location = new System.Drawing.Point(81, 112);
		dGVExclusiones.Location = location;
		this._DGVExclusiones.Name = "DGVExclusiones";
		this._DGVExclusiones.RowHeadersWidth = 24;
		this._DGVExclusiones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVExclusiones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVExclusiones2 = this._DGVExclusiones;
		size = new System.Drawing.Size(268, 254);
		dGVExclusiones2.Size = size;
		this._DGVExclusiones.TabIndex = 226;
		System.Windows.Forms.TextBox tBCweb = this.TBCweb;
		location = new System.Drawing.Point(0, 0);
		tBCweb.Location = location;
		this.TBCweb.Name = "TBCweb";
		System.Windows.Forms.TextBox tBCweb2 = this.TBCweb;
		size = new System.Drawing.Size(38, 21);
		tBCweb2.Size = size;
		this.TBCweb.TabIndex = 227;
		this.TBCweb.Visible = false;
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(36, 27);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(40, 13);
		label2.Size = size;
		this.Label1.TabIndex = 228;
		this.Label1.Text = "Fecha";
		this.DTPDesde.CalendarFont = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPDesde.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPDesde = this.DTPDesde;
		location = new System.Drawing.Point(81, 50);
		dTPDesde.Location = location;
		this.DTPDesde.Name = "DTPDesde";
		System.Windows.Forms.DateTimePicker dTPDesde2 = this.DTPDesde;
		size = new System.Drawing.Size(121, 22);
		dTPDesde2.Size = size;
		this.DTPDesde.TabIndex = 229;
		this.DTPHasta.CalendarFont = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPHasta.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.DTPHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dTPHasta = this.DTPHasta;
		location = new System.Drawing.Point(81, 75);
		dTPHasta.Location = location;
		this.DTPHasta.Name = "DTPHasta";
		System.Windows.Forms.DateTimePicker dTPHasta2 = this.DTPHasta;
		size = new System.Drawing.Size(121, 22);
		dTPHasta2.Size = size;
		this.DTPHasta.TabIndex = 230;
		this._BGrupal.BackColor = System.Drawing.Color.LemonChiffon;
		this._BGrupal.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bGrupal = this._BGrupal;
		location = new System.Drawing.Point(208, 49);
		bGrupal.Location = location;
		this._BGrupal.Name = "BGrupal";
		System.Windows.Forms.Button bGrupal2 = this._BGrupal;
		size = new System.Drawing.Size(89, 49);
		bGrupal2.Size = size;
		this._BGrupal.TabIndex = 231;
		this._BGrupal.Text = "Excluir Sábados y Domingos";
		this._BGrupal.UseVisualStyleBackColor = false;
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(37, 55);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(41, 13);
		label4.Size = size;
		this.Label2.TabIndex = 232;
		this.Label2.Text = "desde";
		this.Label3.AutoSize = true;
		this.Label3.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(38, 80);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(38, 13);
		label6.Size = size;
		this.Label3.TabIndex = 233;
		this.Label3.Text = "hasta";
		this._BBorrar.BackColor = System.Drawing.Color.LemonChiffon;
		this._BBorrar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bBorrar = this._BBorrar;
		location = new System.Drawing.Point(302, 49);
		bBorrar.Location = location;
		this._BBorrar.Name = "BBorrar";
		System.Windows.Forms.Button bBorrar2 = this._BBorrar;
		size = new System.Drawing.Size(89, 49);
		bBorrar2.Size = size;
		this._BBorrar.TabIndex = 234;
		this._BBorrar.Text = "Quitar Exclusiones";
		this._BBorrar.UseVisualStyleBackColor = false;
		this.CHTodos.AutoSize = true;
		System.Windows.Forms.CheckBox cHTodos = this.CHTodos;
		location = new System.Drawing.Point(392, 50);
		cHTodos.Location = location;
		this.CHTodos.Name = "CHTodos";
		System.Windows.Forms.CheckBox cHTodos2 = this.CHTodos;
		size = new System.Drawing.Size(15, 14);
		cHTodos2.Size = size;
		this.CHTodos.TabIndex = 235;
		this.CHTodos.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(430, 388);
		this.ClientSize = size;
		this.Controls.Add(this.CHTodos);
		this.Controls.Add(this._BBorrar);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this._BGrupal);
		this.Controls.Add(this.DTPHasta);
		this.Controls.Add(this.DTPDesde);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.TBCweb);
		this.Controls.Add(this._DGVExclusiones);
		this.Controls.Add(this._BExcluir);
		this.Controls.Add(this.DTPCitacion);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Exclusiones";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Exclusiones para Citaciones";
		((System.ComponentModel.ISupportInitialize)this._DGVExclusiones).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Exclusiones_Load(object sender, EventArgs e)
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
		LeerExclusiones();
	}

	private void BExcluir_Click(object sender, EventArgs e)
	{
		string connectionString = servidorlab;
		if (cweb)
		{
			connectionString = servidorweb;
		}
		DateTime value = DTPCitacion.Value;
		int dayOfWeek = (int)value.DayOfWeek;
		int num = Class4.FAbsolutaF(value);
		if (!ExisteFecha(num))
		{
			OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
			OleDbCommand oleDbCommand = new OleDbCommand("INSERT INTO exclusionesL (fecha, dia) VALUES (" + Conversions.ToString(num) + ", " + Conversions.ToString(dayOfWeek) + ")", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			DGVExclusiones.Rows.Add(Class4.FechaLegible(Conversions.ToString(num)), nombredia[dayOfWeek], "+");
		}
		else
		{
			MessageBox.Show("Fecha ya excluida!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
	}

	private void BBorrar_Click(object sender, EventArgs e)
	{
		checked
		{
			if (CHTodos.Checked)
			{
				if (MessageBox.Show("borrar listado de exclusiones?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					string connectionString = servidorlab;
					if (cweb)
					{
						connectionString = servidorweb;
					}
					OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
					OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM exclusionesL", oleDbConnection);
					oleDbConnection.Open();
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					oleDbConnection.Close();
					DGVExclusiones.Rows.Clear();
				}
			}
			else if (MessageBox.Show("borrar listado de exclusiones en el rango indicado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				string connectionString2 = servidorlab;
				if (cweb)
				{
					connectionString2 = servidorweb;
				}
				DateTime value = DTPDesde.Value;
				int num = value.Year * 10000 + value.Month * 100 + value.Day;
				value = DTPHasta.Value;
				int num2 = value.Year * 10000 + value.Month * 100 + value.Day;
				OleDbConnection oleDbConnection2 = new OleDbConnection(connectionString2);
				OleDbCommand oleDbCommand2 = new OleDbCommand("DELETE FROM exclusionesL WHERE fecha>= " + Conversions.ToString(num) + " AND fecha<= " + Conversions.ToString(num2), oleDbConnection2);
				oleDbConnection2.Open();
				object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
				oleDbConnection2.Close();
				LeerExclusiones();
			}
		}
	}

	private void BGrupal_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("excluir sábados y domingos del rango indicado?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
		{
			return;
		}
		string connectionString = servidorlab;
		if (cweb)
		{
			connectionString = servidorweb;
		}
		DateTime value = DTPDesde.Value;
		checked
		{
			int num = value.Year * 10000 + value.Month * 100 + value.Day;
			value = DTPHasta.Value;
			int num2 = value.Year * 10000 + value.Month * 100 + value.Day;
			int num3 = num;
			while (num3 <= num2)
			{
				string text = Strings.Mid(num3.ToString(), 7, 2) + "." + Strings.Mid(num3.ToString(), 5, 2) + "." + Strings.Mid(num3.ToString(), 1, 4);
				if (Information.IsDate(text))
				{
					int dayOfWeek = unchecked((int)Conversions.ToDate(text).DayOfWeek);
					if (((dayOfWeek == 6) | (dayOfWeek == 0)) && !ExisteFecha(Conversions.ToInteger(text)))
					{
						OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
						OleDbCommand oleDbCommand = new OleDbCommand("INSERT INTO exclusionesL (fecha, dia) VALUES (" + Conversions.ToString(num3) + ", " + Conversions.ToString(dayOfWeek) + ")", oleDbConnection);
						oleDbConnection.Open();
						object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
						oleDbConnection.Close();
					}
				}
				num3++;
				if (Conversions.ToInteger(Strings.Mid(num3.ToString(), 7, 2)) > 31)
				{
					num3 += 69;
				}
			}
			LeerExclusiones();
		}
	}

	private void DGVExc_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 2 && e.RowIndex != -1)
		{
			string connectionString = servidorlab;
			if (cweb)
			{
				connectionString = servidorweb;
			}
			string text = Conversions.ToString(DGVExclusiones.Rows[e.RowIndex].Cells[0].Value);
			if (MessageBox.Show("quitar " + text + " de la lista de exclusiones?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
				OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM exclusionesL WHERE fecha= " + Conversions.ToString(Class4.FAbsoluta(text)), oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				DGVExclusiones.Rows[e.RowIndex].Visible = false;
			}
		}
	}

	public void LeerExclusiones()
	{
		string connectionString = servidorlab;
		if (cweb)
		{
			connectionString = servidorweb;
		}
		DataGridView dGVExclusiones = DGVExclusiones;
		dGVExclusiones.Columns.Clear();
		dGVExclusiones.Columns.Add("Fecha", "Fecha");
		dGVExclusiones.Columns[0].Width = 100;
		dGVExclusiones.Columns.Add("Dia", "Dia");
		dGVExclusiones.Columns[1].Width = 100;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "+";
		dataGridViewButtonColumn.HeaderText = "";
		dGVExclusiones.Columns.Add(dataGridViewButtonColumn);
		dGVExclusiones.Columns[2].Width = 25;
		dGVExclusiones.Columns.Add("", "");
		dGVExclusiones.Columns[3].Width = 18;
		dGVExclusiones.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM exclusionesL ORDER BY fecha", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVExclusiones.Rows.Add(Class4.FechaLegible(oleDbDataReader["fecha"].ToString()), nombredia[Conversions.ToInteger(oleDbDataReader["dia"].ToString())], "+");
				}
			}
		}
		dGVExclusiones.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;
		dGVExclusiones = null;
	}

	public bool ExisteFecha(int fecha)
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
}
