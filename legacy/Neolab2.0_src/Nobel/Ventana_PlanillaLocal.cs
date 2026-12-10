using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_PlanillaLocal : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("TBArchivo")]
	private System.Windows.Forms.TextBox _TBArchivo;

	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[AccessedThroughProperty("BIncorporar")]
	private System.Windows.Forms.Button _BIncorporar;

	[AccessedThroughProperty("DGVRegistro")]
	private DataGridView _DGVRegistro;

	[AccessedThroughProperty("TBFecha")]
	private System.Windows.Forms.TextBox _TBFecha;

	[AccessedThroughProperty("Label2")]
	private System.Windows.Forms.Label _Label2;

	[AccessedThroughProperty("TBOk")]
	private System.Windows.Forms.TextBox _TBOk;

	[AccessedThroughProperty("LFecha")]
	private System.Windows.Forms.Label _LFecha;

	internal virtual System.Windows.Forms.TextBox TBArchivo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBArchivo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBArchivo = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label1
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

	internal virtual System.Windows.Forms.Button BIncorporar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BIncorporar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BIncorporar != null)
			{
				_BIncorporar.Click -= BIncorporar_Click;
			}
			_BIncorporar = value;
			if (_BIncorporar != null)
			{
				_BIncorporar.Click += BIncorporar_Click;
			}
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

	internal virtual System.Windows.Forms.TextBox TBFecha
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

	internal virtual System.Windows.Forms.Label Label2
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

	internal virtual System.Windows.Forms.TextBox TBOk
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

	internal virtual System.Windows.Forms.Label LFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _LFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LFecha = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_PlanillaLocal()
	{
		Load += BK_Load;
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
		this.TBArchivo = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this._BIncorporar = new System.Windows.Forms.Button();
		this._BIncorporar.Click += new System.EventHandler(this.BIncorporar_Click);
		this.DGVRegistro = new System.Windows.Forms.DataGridView();
		this.TBFecha = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.TBOk = new System.Windows.Forms.TextBox();
		this.LFecha = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.DGVRegistro).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.TextBox tBArchivo = this.TBArchivo;
		System.Drawing.Point location = new System.Drawing.Point(150, 8);
		tBArchivo.Location = location;
		this.TBArchivo.Name = "TBArchivo";
		System.Windows.Forms.TextBox tBArchivo2 = this.TBArchivo;
		System.Drawing.Size size = new System.Drawing.Size(224, 21);
		tBArchivo2.Size = size;
		this.TBArchivo.TabIndex = 114;
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(97, 11);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label2.Size = size;
		this.Label1.TabIndex = 113;
		this.Label1.Text = "Archivo";
		this._BIncorporar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bIncorporar = this._BIncorporar;
		location = new System.Drawing.Point(399, 550);
		bIncorporar.Location = location;
		this._BIncorporar.Name = "BIncorporar";
		System.Windows.Forms.Button bIncorporar2 = this._BIncorporar;
		size = new System.Drawing.Size(76, 24);
		bIncorporar2.Size = size;
		this._BIncorporar.TabIndex = 112;
		this._BIncorporar.Text = "Incorporar";
		this._BIncorporar.UseVisualStyleBackColor = true;
		this.DGVRegistro.AllowUserToAddRows = false;
		this.DGVRegistro.AllowUserToDeleteRows = false;
		this.DGVRegistro.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVRegistro.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVRegistro = this.DGVRegistro;
		location = new System.Drawing.Point(38, 37);
		dGVRegistro.Location = location;
		this.DGVRegistro.Name = "DGVRegistro";
		this.DGVRegistro.ReadOnly = true;
		this.DGVRegistro.RowHeadersWidth = 24;
		this.DGVRegistro.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		System.Windows.Forms.DataGridView dGVRegistro2 = this.DGVRegistro;
		size = new System.Drawing.Size(801, 507);
		dGVRegistro2.Size = size;
		this.DGVRegistro.TabIndex = 111;
		System.Windows.Forms.TextBox tBFecha = this.TBFecha;
		location = new System.Drawing.Point(665, 8);
		tBFecha.Location = location;
		this.TBFecha.Name = "TBFecha";
		System.Windows.Forms.TextBox tBFecha2 = this.TBFecha;
		size = new System.Drawing.Size(91, 21);
		tBFecha2.Size = size;
		this.TBFecha.TabIndex = 118;
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(622, 11);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(40, 13);
		label4.Size = size;
		this.Label2.TabIndex = 117;
		this.Label2.Text = "Fecha";
		System.Windows.Forms.TextBox tBOk = this.TBOk;
		location = new System.Drawing.Point(12, 8);
		tBOk.Location = location;
		this.TBOk.Name = "TBOk";
		System.Windows.Forms.TextBox tBOk2 = this.TBOk;
		size = new System.Drawing.Size(49, 21);
		tBOk2.Size = size;
		this.TBOk.TabIndex = 122;
		this.TBOk.Visible = false;
		this.LFecha.AutoSize = true;
		this.LFecha.BackColor = System.Drawing.Color.Transparent;
		this.LFecha.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lFecha = this.LFecha;
		location = new System.Drawing.Point(762, 11);
		lFecha.Location = location;
		this.LFecha.Name = "LFecha";
		System.Windows.Forms.Label lFecha2 = this.LFecha;
		size = new System.Drawing.Size(17, 16);
		lFecha2.Size = size;
		this.LFecha.TabIndex = 123;
		this.LFecha.Text = "*";
		this.LFecha.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(878, 580);
		this.ClientSize = size;
		this.Controls.Add(this.LFecha);
		this.Controls.Add(this.TBOk);
		this.Controls.Add(this.TBFecha);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.TBArchivo);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this._BIncorporar);
		this.Controls.Add(this.DGVRegistro);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_PlanillaLocal";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Planilla Local";
		((System.ComponentModel.ISupportInitialize)this.DGVRegistro).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void BK_Load(object sender, EventArgs e)
	{
		TBArchivo.Text = "RptPlanillaDiaria.xls";
		FijarColumnas();
		LeerArchivo();
	}

	public void FijarColumnas()
	{
		DataGridView dGVRegistro = DGVRegistro;
		dGVRegistro.Columns.Clear();
		dGVRegistro.Columns.Add("Hora", "Hora");
		dGVRegistro.Columns[0].Width = 50;
		dGVRegistro.Columns.Add("Nombre", "Nombre");
		dGVRegistro.Columns[1].Width = 200;
		dGVRegistro.Columns.Add("Cedula", "Cedula");
		dGVRegistro.Columns[2].Width = 90;
		dGVRegistro.Columns.Add("Origen", "Origen");
		dGVRegistro.Columns[3].Width = 55;
		dGVRegistro.Columns.Add("Medico", "Medico");
		dGVRegistro.Columns[4].Width = 110;
		dGVRegistro.Columns.Add("Codigo", "Codigo");
		dGVRegistro.Columns[5].Width = 80;
		dGVRegistro.Columns.Add("Examen", "Examen");
		dGVRegistro.Columns[6].Width = 200;
		dGVRegistro.Columns.Add("", "");
		dGVRegistro.Columns[7].Width = 20;
		dGVRegistro.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVRegistro = null;
	}

	public void LeerArchivo()
	{
		string text = "c:\\nobel1.0\\data";
		string text2 = TBArchivo.Text;
		string filename = text + "\\" + text2;
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Open(filename, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
		string text3 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[2, 2], null, "Value", new object[0], null, null, null));
		string[] array = text3.Split(' ');
		switch (array[3])
		{
		case "enero":
			TBFecha.Text = array[1] + ".01." + array[5];
			break;
		case "febrero":
			TBFecha.Text = array[1] + ".02." + array[5];
			break;
		case "marzo":
			TBFecha.Text = array[1] + ".03." + array[5];
			break;
		case "abril":
			TBFecha.Text = array[1] + ".04." + array[5];
			break;
		case "mayo":
			TBFecha.Text = array[1] + ".05." + array[5];
			break;
		case "junio":
			TBFecha.Text = array[1] + ".06." + array[5];
			break;
		case "julio":
			TBFecha.Text = array[1] + ".07." + array[5];
			break;
		case "agosto":
			TBFecha.Text = array[1] + ".08." + array[5];
			break;
		case "septiembre":
			TBFecha.Text = array[1] + ".09." + array[5];
			break;
		case "octubre":
			TBFecha.Text = array[1] + ".10." + array[5];
			break;
		case "noviembre":
			TBFecha.Text = array[1] + ".11." + array[5];
			break;
		case "diciembre":
			TBFecha.Text = array[1] + ".12." + array[5];
			break;
		}
		LFecha.Visible = false;
		if (!Information.IsDate(TBFecha.Text))
		{
			TBFecha.Text = DateAndTime.Now.Day.ToString("00") + "." + DateAndTime.Now.Month.ToString("00") + "." + DateAndTime.Now.Year;
			LFecha.Visible = true;
		}
		int num = 3;
		int num2 = 0;
		checked
		{
			while (num2 < 50)
			{
				string text4 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num, 3], null, "Value", new object[0], null, null, null));
				num2 = (((text4 == null) | (Operators.CompareString(text4, "", TextCompare: false) == 0)) ? (num2 + 1) : 0);
				string text5 = DateAndTime.Now.Hour.ToString("00") + ":" + DateAndTime.Now.Minute.ToString("00");
				if (text4 != null)
				{
					string[] array2 = text4.Split(' ');
					if (Information.UBound(array2) == 0)
					{
						string[] array3 = array2[0].Split(':');
						if ((Versioned.IsNumeric(array3[0]) && Information.UBound(array3) >= 1 && Versioned.IsNumeric(array3[1])) ? true : false)
						{
							text5 = Conversions.ToInteger(array3[0]).ToString("00") + ":" + Conversions.ToInteger(array3[1]);
						}
					}
					else
					{
						string[] array4 = array2[1].Split(':');
						if ((Versioned.IsNumeric(array4[0]) && Information.UBound(array4) >= 1 && Versioned.IsNumeric(array4[1])) ? true : false)
						{
							text5 = Conversions.ToInteger(array4[0]).ToString("00") + ":" + Conversions.ToInteger(array4[1]);
						}
					}
				}
				string text6 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num, 4], null, "Value", new object[0], null, null, null));
				string text7 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num, 5], null, "Value", new object[0], null, null, null));
				string text8 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num, 6], null, "Value", new object[0], null, null, null));
				string text9 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num, 8], null, "Value", new object[0], null, null, null));
				string text10 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num, 9], null, "Value", new object[0], null, null, null));
				string text11 = Conversions.ToString(NewLateBinding.LateGet(worksheet.Cells[num, 10], null, "Value", new object[0], null, null, null));
				if ((Operators.CompareString(text7, "", TextCompare: false) != 0) | (Operators.CompareString(text6, "", TextCompare: false) != 0))
				{
					DGVRegistro.Rows.Add(text5, text6, text7, text8, text9, "", "");
				}
				if ((Operators.CompareString(text10, "", TextCompare: false) != 0) & (Operators.CompareString(text10, "exa_codigo", TextCompare: false) != 0))
				{
					DGVRegistro.Rows.Add("", "", "", "", "", text10, text11);
				}
				num++;
			}
			workbook.Close(Missing.Value, Missing.Value, Missing.Value);
		}
	}

	public void LeerArchivo0()
	{
		DGVRegistro.Rows.Clear();
		string text = "c:\\nobel1.0\\data";
		string text2 = TBArchivo.Text;
		string text3 = text + "\\" + text2;
		string text4 = "QryRptPlanillaDiariaSub";
		string connectionString = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text3 + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
		OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM [" + text4 + "$]", oleDbConnection);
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
				if (Operators.CompareString(oleDbDataReader[1].ToString(), "", TextCompare: false) != 0)
				{
					string[] array = oleDbDataReader[1].ToString().Split(' ');
					switch (array[3])
					{
					case "enero":
						TBFecha.Text = array[1] + ".01." + array[5];
						break;
					case "febrero":
						TBFecha.Text = array[1] + ".02." + array[5];
						break;
					case "marzo":
						TBFecha.Text = array[1] + ".03." + array[5];
						break;
					case "abril":
						TBFecha.Text = array[1] + ".04." + array[5];
						break;
					case "mayo":
						TBFecha.Text = array[1] + ".05." + array[5];
						break;
					case "junio":
						TBFecha.Text = array[1] + ".06." + array[5];
						break;
					case "julio":
						TBFecha.Text = array[1] + ".07." + array[5];
						break;
					case "agosto":
						TBFecha.Text = array[1] + ".08." + array[5];
						break;
					case "septiembre":
						TBFecha.Text = array[1] + ".09." + array[5];
						break;
					case "octubre":
						TBFecha.Text = array[1] + ".10." + array[5];
						break;
					case "noviembre":
						TBFecha.Text = array[1] + ".11." + array[5];
						break;
					case "diciembre":
						TBFecha.Text = array[1] + ".12." + array[5];
						break;
					}
				}
				string text5 = "";
				string[] array2 = oleDbDataReader[2].ToString().Split(' ');
				if (Information.UBound(array2) == 0)
				{
					string[] array3 = array2[0].Split(':');
					if ((Versioned.IsNumeric(array3[0]) && Information.UBound(array3) >= 1 && Versioned.IsNumeric(array3[1])) ? true : false)
					{
						text5 = Conversions.ToInteger(array3[0]).ToString("00") + ":" + Conversions.ToInteger(array3[1]);
					}
				}
				else
				{
					string[] array4 = array2[1].Split(':');
					if ((Versioned.IsNumeric(array4[0]) && Information.UBound(array4) >= 1 && Versioned.IsNumeric(array4[1])) ? true : false)
					{
						text5 = Conversions.ToInteger(array4[0]).ToString("00") + ":" + Conversions.ToInteger(array4[1]);
					}
				}
				string text6 = oleDbDataReader[3].ToString();
				string text7 = oleDbDataReader[4].ToString();
				string text8 = oleDbDataReader[5].ToString();
				string text9 = oleDbDataReader[7].ToString();
				string text10 = oleDbDataReader[8].ToString();
				string text11 = oleDbDataReader[9].ToString();
				if ((Operators.CompareString(text7, "", TextCompare: false) != 0) | (Operators.CompareString(text6, "", TextCompare: false) != 0))
				{
					DGVRegistro.Rows.Add(text5, text6, text7, text8, text9, "", "");
				}
				if ((Operators.CompareString(text10, "", TextCompare: false) != 0) & (Operators.CompareString(text10, "exa_codigo", TextCompare: false) != 0))
				{
					DGVRegistro.Rows.Add("", "", "", "", "", text10, text11);
				}
			}
		}
	}

	private void BIncorporar_Click(object sender, EventArgs e)
	{
		TBOk.Text = "ok";
		Hide();
	}

	public int NumerodeLineas()
	{
		int result;
		try
		{
			string text = "c:\\nobel1.0\\data";
			string text2 = TBArchivo.Text;
			string text3 = text + "\\" + text2;
			string text4 = "QryRptPlanillaDiariaSub";
			int num = 0;
			string connectionString = "Provider=Microsoft.Jet.OLEDB.4.0; Data Source=" + text3 + "; Extended Properties=\"Excel 8.0; HDR=YES\"";
			OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM [" + text4 + "$]", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						num = checked(num + 1);
					}
				}
			}
			result = num;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = -1;
			ProjectData.ClearProjectError();
		}
		return result;
	}
}
