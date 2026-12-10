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
public class Ventana_Configuracion : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("DGVEstaciones")]
	private DataGridView _DGVEstaciones;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("TBOk")]
	private TextBox _TBOk;

	private string servidorlab;

	private string[] estacion;

	private string[] mdedicado;

	private string[] mimpretiq;

	private string[] mpuerto;

	private string[] mformato;

	private string[] msuperior;

	private string[] mizquierdo;

	private string[] mweb;

	private string[] mautoing;

	private string[] msolodia;

	internal virtual DataGridView DGVEstaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVEstaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVEstaciones != null)
			{
				_DGVEstaciones.CellBeginEdit -= DGVEstaciones_CellBeginEdit;
			}
			_DGVEstaciones = value;
			if (_DGVEstaciones != null)
			{
				_DGVEstaciones.CellBeginEdit += DGVEstaciones_CellBeginEdit;
			}
		}
	}

	internal virtual Button BCancelar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelar != null)
			{
				_BCancelar.Click -= BCancelar_Click;
			}
			_BCancelar = value;
			if (_BCancelar != null)
			{
				_BCancelar.Click += BCancelar_Click;
			}
		}
	}

	internal virtual Button BAceptar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptar != null)
			{
				_BAceptar.Click -= BAceptar_Click;
			}
			_BAceptar = value;
			if (_BAceptar != null)
			{
				_BAceptar.Click += BAceptar_Click;
			}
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

	[DebuggerNonUserCode]
	public Ventana_Configuracion()
	{
		Load += Configuracion_Load;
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
		this._DGVEstaciones = new System.Windows.Forms.DataGridView();
		this._DGVEstaciones.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVEstaciones_CellBeginEdit);
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this.TBOk = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this._DGVEstaciones).BeginInit();
		this.SuspendLayout();
		this._DGVEstaciones.AllowUserToAddRows = false;
		this._DGVEstaciones.AllowUserToDeleteRows = false;
		this._DGVEstaciones.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVEstaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVEstaciones = this._DGVEstaciones;
		System.Drawing.Point location = new System.Drawing.Point(21, 25);
		dGVEstaciones.Location = location;
		this._DGVEstaciones.Name = "DGVEstaciones";
		this._DGVEstaciones.RowHeadersVisible = false;
		this._DGVEstaciones.RowHeadersWidth = 24;
		this._DGVEstaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVEstaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVEstaciones2 = this._DGVEstaciones;
		System.Drawing.Size size = new System.Drawing.Size(832, 234);
		dGVEstaciones2.Size = size;
		this._DGVEstaciones.TabIndex = 58;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(741, 271);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(80, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 61;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(656, 271);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(80, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 60;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBOk = this.TBOk;
		location = new System.Drawing.Point(104, 270);
		tBOk.Location = location;
		this.TBOk.Name = "TBOk";
		System.Windows.Forms.TextBox tBOk2 = this.TBOk;
		size = new System.Drawing.Size(45, 21);
		tBOk2.Size = size;
		this.TBOk.TabIndex = 62;
		this.TBOk.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(875, 303);
		this.ClientSize = size;
		this.Controls.Add(this.TBOk);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this._DGVEstaciones);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Configuracion";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Configuración Global de Estaciones de Trabajo";
		((System.ComponentModel.ISupportInitialize)this._DGVEstaciones).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Configuracion_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		FijarColumnas();
		LeerParametros();
	}

	private void FijarColumnas()
	{
		DataGridView dGVEstaciones = DGVEstaciones;
		dGVEstaciones.Columns.Clear();
		dGVEstaciones.Columns.Add("Numero", "Numero");
		dGVEstaciones.Columns.Add("Descripcion", "Descripcion");
		dGVEstaciones.Columns.Add("Dedicado", "Dedicado");
		dGVEstaciones.Columns.Add("Etiq. Resumen", "Etiq. Resumen");
		dGVEstaciones.Columns.Add("Puerto", "Puerto");
		dGVEstaciones.Columns.Add("Formato", "Formato");
		dGVEstaciones.Columns.Add("Margen Sup.", "Margen Sup.");
		dGVEstaciones.Columns.Add("Margen Izq.", "Margen Izq.");
		dGVEstaciones.Columns.Add("Web", "Web");
		dGVEstaciones.Columns.Add("Auto Ingreso", "Auto Ingreso");
		dGVEstaciones.Columns.Add("Solo Día", "Solo Día");
		dGVEstaciones.Columns.Add("", "");
		dGVEstaciones.Columns[0].Width = 55;
		dGVEstaciones.Columns[1].Width = 118;
		dGVEstaciones.Columns[2].Width = 65;
		dGVEstaciones.Columns[3].Width = 65;
		dGVEstaciones.Columns[4].Width = 150;
		dGVEstaciones.Columns[5].Width = 60;
		dGVEstaciones.Columns[6].Width = 60;
		dGVEstaciones.Columns[7].Width = 60;
		dGVEstaciones.Columns[8].Width = 60;
		dGVEstaciones.Columns[9].Width = 60;
		dGVEstaciones.Columns[10].Width = 60;
		dGVEstaciones.Columns[11].Width = 18;
		dGVEstaciones.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVEstaciones = null;
	}

	private void LeerParametros()
	{
		DGVEstaciones.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametroslocL WHERE red= 1 ORDER BY estacion", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					int num = 0;
					while (oleDbDataReader.Read())
					{
						estacion = (string[])Utils.CopyArray(estacion, new string[num + 1]);
						estacion[num] = oleDbDataReader["estacion"].ToString();
						mdedicado = (string[])Utils.CopyArray(mdedicado, new string[num + 1]);
						mdedicado[num] = oleDbDataReader["dedicado"].ToString();
						mimpretiq = (string[])Utils.CopyArray(mimpretiq, new string[num + 1]);
						mimpretiq[num] = oleDbDataReader["impretiq"].ToString();
						mpuerto = (string[])Utils.CopyArray(mpuerto, new string[num + 1]);
						mpuerto[num] = oleDbDataReader["puerto"].ToString();
						mformato = (string[])Utils.CopyArray(mformato, new string[num + 1]);
						mformato[num] = oleDbDataReader["formato"].ToString();
						msuperior = (string[])Utils.CopyArray(msuperior, new string[num + 1]);
						msuperior[num] = oleDbDataReader["ancho"].ToString();
						mizquierdo = (string[])Utils.CopyArray(mizquierdo, new string[num + 1]);
						mizquierdo[num] = oleDbDataReader["margen1"].ToString();
						mweb = (string[])Utils.CopyArray(mweb, new string[num + 1]);
						mweb[num] = oleDbDataReader["separacion"].ToString();
						mautoing = (string[])Utils.CopyArray(mautoing, new string[num + 1]);
						mautoing[num] = oleDbDataReader["ingunico"].ToString();
						msolodia = (string[])Utils.CopyArray(msolodia, new string[num + 1]);
						msolodia[num] = oleDbDataReader["ingreso"].ToString();
						DGVEstaciones.Rows.Add(estacion[num], oleDbDataReader["descripcion"].ToString(), mdedicado[num], mimpretiq[num], mpuerto[num], mformato[num], msuperior[num], mizquierdo[num], mweb[num], mautoing[num], msolodia[num]);
						num++;
					}
				}
			}
		}
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		DataGridView dGVEstaciones = DGVEstaciones;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		checked
		{
			int num = DGVEstaciones.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				string text = "";
				if (Operators.ConditionalCompareObjectNotEqual(dGVEstaciones.Rows[num2].Cells[2].Value, mdedicado[num2], TextCompare: false))
				{
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(Operators.ConcatenateObject(", dedicado= '", dGVEstaciones.Rows[num2].Cells[2].Value), "'")));
				}
				if (Operators.ConditionalCompareObjectNotEqual(dGVEstaciones.Rows[num2].Cells[3].Value, mimpretiq[num2], TextCompare: false))
				{
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(", impretiq= ", dGVEstaciones.Rows[num2].Cells[3].Value)));
				}
				if (Operators.ConditionalCompareObjectNotEqual(dGVEstaciones.Rows[num2].Cells[4].Value, mpuerto[num2], TextCompare: false))
				{
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(Operators.ConcatenateObject(", puerto= '", dGVEstaciones.Rows[num2].Cells[4].Value), "'")));
				}
				if (Operators.ConditionalCompareObjectNotEqual(dGVEstaciones.Rows[num2].Cells[5].Value, mformato[num2], TextCompare: false))
				{
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(", formato= ", dGVEstaciones.Rows[num2].Cells[5].Value)));
				}
				if (Operators.ConditionalCompareObjectNotEqual(dGVEstaciones.Rows[num2].Cells[6].Value, msuperior[num2], TextCompare: false))
				{
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(", ancho= ", dGVEstaciones.Rows[num2].Cells[6].Value)));
				}
				if (Operators.ConditionalCompareObjectNotEqual(dGVEstaciones.Rows[num2].Cells[7].Value, mizquierdo[num2], TextCompare: false))
				{
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(", margen1= ", dGVEstaciones.Rows[num2].Cells[7].Value)));
				}
				if (Operators.ConditionalCompareObjectNotEqual(dGVEstaciones.Rows[num2].Cells[8].Value, mweb[num2], TextCompare: false))
				{
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(", separacion= ", dGVEstaciones.Rows[num2].Cells[8].Value)));
				}
				if (Operators.ConditionalCompareObjectNotEqual(dGVEstaciones.Rows[num2].Cells[9].Value, mautoing[num2], TextCompare: false))
				{
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(", ingunico= ", dGVEstaciones.Rows[num2].Cells[9].Value)));
				}
				if (Operators.ConditionalCompareObjectNotEqual(dGVEstaciones.Rows[num2].Cells[10].Value, msolodia[num2], TextCompare: false))
				{
					text = Conversions.ToString(Operators.AddObject(text, Operators.ConcatenateObject(", ingreso= ", dGVEstaciones.Rows[num2].Cells[10].Value)));
				}
				if (Operators.CompareString(text, "", TextCompare: false) != 0)
				{
					text = Strings.Right(text, text.Length - 2);
					text = "UPDATE parametroslocL SET " + text + " WHERE estacion= '" + estacion[num2] + "'";
					OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
					object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				}
				num2++;
			}
			oleDbConnection.Close();
			dGVEstaciones = null;
			TBOk.Text = "ok";
			Hide();
		}
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		Hide();
	}

	private void DGVEstaciones_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if ((e.ColumnIndex == 0) | (e.ColumnIndex == 1))
		{
			e.Cancel = true;
		}
	}
}
