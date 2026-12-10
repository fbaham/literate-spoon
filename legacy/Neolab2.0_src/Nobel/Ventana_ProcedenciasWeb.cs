using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;
using Microsoft.VisualBasic.FileIO;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_ProcedenciasWeb : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("DGVElemento5")]
	private DataGridView _DGVElemento5;

	[AccessedThroughProperty("BModificarE5")]
	private Button _BModificarE5;

	[AccessedThroughProperty("BCancelarE5")]
	private Button _BCancelarE5;

	[AccessedThroughProperty("BAceptarE5")]
	private Button _BAceptarE5;

	[AccessedThroughProperty("BCrearE5")]
	private Button _BCrearE5;

	private string servidorlab;

	private string ipftp;

	private string subd;

	private string usuarioftp;

	private string claveftp;

	internal virtual DataGridView DGVElemento5
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVElemento5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVElemento5 != null)
			{
				_DGVElemento5.CellContentClick -= DGVElemento5_CellContentClick;
			}
			_DGVElemento5 = value;
			if (_DGVElemento5 != null)
			{
				_DGVElemento5.CellContentClick += DGVElemento5_CellContentClick;
			}
		}
	}

	internal virtual Button BModificarE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE5 != null)
			{
				_BModificarE5.Click -= BModificarE5_Click;
			}
			_BModificarE5 = value;
			if (_BModificarE5 != null)
			{
				_BModificarE5.Click += BModificarE5_Click;
			}
		}
	}

	internal virtual Button BCancelarE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE5 != null)
			{
				_BCancelarE5.Click -= BCancelarE5_Click;
			}
			_BCancelarE5 = value;
			if (_BCancelarE5 != null)
			{
				_BCancelarE5.Click += BCancelarE5_Click;
			}
		}
	}

	internal virtual Button BAceptarE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE5 != null)
			{
				_BAceptarE5.Click -= BAceptarE5_Click;
			}
			_BAceptarE5 = value;
			if (_BAceptarE5 != null)
			{
				_BAceptarE5.Click += BAceptarE5_Click;
			}
		}
	}

	internal virtual Button BCrearE5
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearE5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearE5 != null)
			{
				_BCrearE5.Click -= BCrearE5_Click;
			}
			_BCrearE5 = value;
			if (_BCrearE5 != null)
			{
				_BCrearE5.Click += BCrearE5_Click;
			}
		}
	}

	[DebuggerNonUserCode]
	public Ventana_ProcedenciasWeb()
	{
		Load += ProcedenciasWeb_Load;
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
		this._DGVElemento5 = new System.Windows.Forms.DataGridView();
		this._DGVElemento5.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVElemento5_CellContentClick);
		this._BModificarE5 = new System.Windows.Forms.Button();
		this._BModificarE5.Click += new System.EventHandler(this.BModificarE5_Click);
		this._BCancelarE5 = new System.Windows.Forms.Button();
		this._BCancelarE5.Click += new System.EventHandler(this.BCancelarE5_Click);
		this._BAceptarE5 = new System.Windows.Forms.Button();
		this._BAceptarE5.Click += new System.EventHandler(this.BAceptarE5_Click);
		this._BCrearE5 = new System.Windows.Forms.Button();
		this._BCrearE5.Click += new System.EventHandler(this.BCrearE5_Click);
		((System.ComponentModel.ISupportInitialize)this._DGVElemento5).BeginInit();
		this.SuspendLayout();
		this._DGVElemento5.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVElemento5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVElemento = this._DGVElemento5;
		System.Drawing.Point location = new System.Drawing.Point(34, 36);
		dGVElemento.Location = location;
		this._DGVElemento5.Name = "DGVElemento5";
		this._DGVElemento5.ReadOnly = true;
		this._DGVElemento5.RowHeadersWidth = 24;
		this._DGVElemento5.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVElemento5.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVElemento2 = this._DGVElemento5;
		System.Drawing.Size size = new System.Drawing.Size(398, 355);
		dGVElemento2.Size = size;
		this._DGVElemento5.TabIndex = 60;
		this._BModificarE5.BackColor = System.Drawing.Color.GhostWhite;
		this._BModificarE5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button bModificarE = this._BModificarE5;
		location = new System.Drawing.Point(163, 399);
		bModificarE.Location = location;
		this._BModificarE5.Name = "BModificarE5";
		System.Windows.Forms.Button bModificarE2 = this._BModificarE5;
		size = new System.Drawing.Size(68, 24);
		bModificarE2.Size = size;
		this._BModificarE5.TabIndex = 64;
		this._BModificarE5.Text = "Modificar";
		this._BModificarE5.UseVisualStyleBackColor = false;
		this._BCancelarE5.BackColor = System.Drawing.Color.GhostWhite;
		this._BCancelarE5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button bCancelarE = this._BCancelarE5;
		location = new System.Drawing.Point(311, 399);
		bCancelarE.Location = location;
		this._BCancelarE5.Name = "BCancelarE5";
		System.Windows.Forms.Button bCancelarE2 = this._BCancelarE5;
		size = new System.Drawing.Size(68, 24);
		bCancelarE2.Size = size;
		this._BCancelarE5.TabIndex = 63;
		this._BCancelarE5.Text = "Cancelar";
		this._BCancelarE5.UseVisualStyleBackColor = false;
		this._BCancelarE5.Visible = false;
		this._BAceptarE5.BackColor = System.Drawing.Color.GhostWhite;
		this._BAceptarE5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button bAceptarE = this._BAceptarE5;
		location = new System.Drawing.Point(240, 399);
		bAceptarE.Location = location;
		this._BAceptarE5.Name = "BAceptarE5";
		System.Windows.Forms.Button bAceptarE2 = this._BAceptarE5;
		size = new System.Drawing.Size(68, 24);
		bAceptarE2.Size = size;
		this._BAceptarE5.TabIndex = 62;
		this._BAceptarE5.Text = "Grabar";
		this._BAceptarE5.UseVisualStyleBackColor = false;
		this._BAceptarE5.Visible = false;
		this._BCrearE5.BackColor = System.Drawing.Color.GhostWhite;
		this._BCrearE5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button bCrearE = this._BCrearE5;
		location = new System.Drawing.Point(89, 399);
		bCrearE.Location = location;
		this._BCrearE5.Name = "BCrearE5";
		System.Windows.Forms.Button bCrearE2 = this._BCrearE5;
		size = new System.Drawing.Size(68, 24);
		bCrearE2.Size = size;
		this._BCrearE5.TabIndex = 65;
		this._BCrearE5.Text = "Crear";
		this._BCrearE5.UseVisualStyleBackColor = false;
		this._BCrearE5.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(469, 440);
		this.ClientSize = size;
		this.Controls.Add(this._BCrearE5);
		this.Controls.Add(this._BModificarE5);
		this.Controls.Add(this._BCancelarE5);
		this.Controls.Add(this._BAceptarE5);
		this.Controls.Add(this._DGVElemento5);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_ProcedenciasWeb";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Procedencias en Web";
		((System.ComponentModel.ISupportInitialize)this._DGVElemento5).EndInit();
		this.ResumeLayout(false);
	}

	private void ProcedenciasWeb_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		FijarColumnas();
		LeerParametrizacion();
		LeerProcedenciasWeb();
		if (DGVElemento5.Rows.Count < 2)
		{
			BCrearE5.Visible = true;
		}
		else
		{
			BCrearE5.Visible = false;
		}
		if (DGVElemento5.Rows.Count < 2)
		{
			BModificarE5.Visible = false;
		}
		else
		{
			BModificarE5.Visible = true;
		}
	}

	public void FijarColumnas()
	{
		DataGridView dGVElemento = DGVElemento5;
		dGVElemento.Columns.Clear();
		dGVElemento.Columns.Add("Codigo", "Codigo");
		dGVElemento.Columns.Add("Nombre", "Nombre");
		dGVElemento.Columns.Add("acceso", "acceso");
		dGVElemento.Columns.Add("#", "#");
		dGVElemento.Columns[0].Width = 50;
		dGVElemento.Columns[1].Width = 180;
		dGVElemento.Columns[2].Width = 70;
		dGVElemento.Columns[3].Width = 30;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "-";
		dataGridViewButtonColumn.HeaderText = "-";
		dGVElemento.Columns.Add(dataGridViewButtonColumn);
		dGVElemento.Columns[4].Width = 25;
		dGVElemento.Columns.Add("", "");
		dGVElemento.Columns[5].Width = 18;
		dGVElemento.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVElemento = null;
	}

	public void LeerParametrizacion()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT ftpweb FROM parametrosgloL", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				string[] array = oleDbDataReader["ftpweb"].ToString().Split(';');
				ipftp = array[0];
				if (Information.UBound(array) >= 1)
				{
					subd = array[1];
				}
				if (Information.UBound(array) >= 2)
				{
					usuarioftp = array[2];
				}
				if (Information.UBound(array) == 3)
				{
					claveftp = array[3];
				}
				if (Operators.CompareString(subd, "", TextCompare: false) != 0)
				{
					subd = "/" + subd;
				}
			}
		}
	}

	public void LeerProcedenciasWeb()
	{
		try
		{
			string text = "ftp://" + ipftp + subd + "/data";
			string text2 = usuarioftp;
			string text3 = claveftp;
			if (servidorlab.Contains("10.10.1.31"))
			{
				text = "ftp://" + ipftp;
			}
			string right = "procedencias.lab";
			string text4 = default;
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				text4 = "c:\\nobel1.0\\data";
			}
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				text4 = "c:\\neolab2.0\\data";
			}
			DGVElemento5.Rows.Clear();
			FtpWebRequest ftpWebRequest = (FtpWebRequest)WebRequest.Create(text);
			NetworkCredential credentials = new NetworkCredential(text2, text3);
			ftpWebRequest.Credentials = credentials;
			ftpWebRequest.Method = "LIST";
			ftpWebRequest.Method = "NLST";
			StreamReader streamReader = new StreamReader(ftpWebRequest.GetResponse().GetResponseStream());
			string text5 = " ";
			while (text5 != null)
			{
				text5 = streamReader.ReadLine();
				if (text5 == null || Operators.CompareString(text5, right, TextCompare: false) != 0)
				{
					continue;
				}
				((ServerComputer)MyProject.Computer).Network.DownloadFile(text + "/" + text5, text4 + "\\" + text5, text2, text3, true, 5000, true);
				StreamReader streamReader2 = new StreamReader(text4 + "\\" + text5);
				string text6 = streamReader2.ReadToEnd();
				streamReader2.Close();
				streamReader2.Dispose();
				string[] array = text6.Split('\n');
				if (array == null)
				{
					continue;
				}
				int num = Information.UBound(array);
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					string[] array2 = array[num2].Split(';');
					if (array2 != null && Information.UBound(array2) >= 2)
					{
						DGVElemento5.Rows.Add(array2[0], array2[1], array2[2], array2[3], "-");
					}
					num2 = checked(num2 + 1);
				}
			}
			streamReader.Close();
			streamReader.Dispose();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void BCrearE5_Click(object sender, EventArgs e)
	{
		DGVElemento5.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementos1L ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVElemento5.Rows.Add(oleDbDataReader["codigo"].ToString(), oleDbDataReader["nombre"].ToString(), oleDbDataReader["codigo"].ToString() + "00", 0, "-");
				}
			}
		}
		DGVElemento5.ReadOnly = false;
		BCrearE5.Visible = false;
		BModificarE5.Visible = false;
		BAceptarE5.Visible = true;
		BCancelarE5.Visible = true;
	}

	private void BModificarE5_Click(object sender, EventArgs e)
	{
		DGVElemento5.ReadOnly = false;
		BCrearE5.Visible = false;
		BModificarE5.Visible = false;
		BAceptarE5.Visible = true;
		BCancelarE5.Visible = true;
	}

	private void BAceptarE5_Click(object sender, EventArgs e)
	{
		string text = "procedencias.lab";
		string text2 = default;
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			text2 = "c:\\nobel1.0\\data";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			text2 = "c:\\neolab2.0\\data";
		}
		StreamWriter streamWriter = new StreamWriter(text2 + "\\" + text);
		checked
		{
			int num = DGVElemento5.Rows.Count - 2;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				string value = DGVElemento5.Rows[num2].Cells[0].Value.ToString() + ";" + DGVElemento5.Rows[num2].Cells[1].Value.ToString() + ";" + DGVElemento5.Rows[num2].Cells[2].Value.ToString() + ";" + DGVElemento5.Rows[num2].Cells[3].Value.ToString();
				if (Operators.ConditionalCompareObjectEqual(DGVElemento5.Rows[num2].Cells[2].Value, "", TextCompare: false))
				{
					DGVElemento5.Rows[num2].Cells[2].Value = Operators.ConcatenateObject(DGVElemento5.Rows[num2].Cells[0].Value, "00");
				}
				if (DGVElemento5.Rows[num2].Visible)
				{
					streamWriter.WriteLine(value);
				}
				num2++;
			}
			streamWriter.Flush();
			streamWriter.Close();
			streamWriter.Dispose();
			try
			{
				if (servidorlab.Contains("10.10.1.31"))
				{
					((ServerComputer)MyProject.Computer).Network.UploadFile(text2 + "\\" + text, "ftp://" + ipftp + "/" + text, usuarioftp, claveftp, false, 10000, UICancelOption.DoNothing);
				}
				else
				{
					((ServerComputer)MyProject.Computer).Network.UploadFile(text2 + "\\" + text, "ftp://" + ipftp + subd + "/data/" + text, usuarioftp, claveftp, false, 10000, UICancelOption.DoNothing);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(ex2.Message, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
			DGVElemento5.ReadOnly = true;
			if (DGVElemento5.Rows.Count < 2)
			{
				BCrearE5.Visible = true;
			}
			else
			{
				BCrearE5.Visible = false;
			}
			if (DGVElemento5.Rows.Count < 2)
			{
				BModificarE5.Visible = false;
			}
			else
			{
				BModificarE5.Visible = true;
			}
			BAceptarE5.Visible = false;
			BCancelarE5.Visible = false;
			Hide();
		}
	}

	private void BCancelarE5_Click(object sender, EventArgs e)
	{
		DGVElemento5.ReadOnly = true;
		if (DGVElemento5.Rows.Count < 2)
		{
			BCrearE5.Visible = true;
		}
		else
		{
			BCrearE5.Visible = false;
		}
		if (DGVElemento5.Rows.Count < 2)
		{
			BModificarE5.Visible = false;
		}
		else
		{
			BModificarE5.Visible = true;
		}
		BAceptarE5.Visible = false;
		BCancelarE5.Visible = false;
		Hide();
	}

	private void DGVElemento5_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (BAceptarE5.Visible && e.ColumnIndex == 4)
		{
			DGVElemento5.Rows[e.RowIndex].Visible = false;
		}
	}
}
