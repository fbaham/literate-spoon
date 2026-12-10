using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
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
public class Ventana_ImagenesRes : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("LBox")]
	private ListBox _LBox;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("TBOk")]
	private TextBox _TBOk;

	[AccessedThroughProperty("TBRuta")]
	private TextBox _TBRuta;

	[AccessedThroughProperty("PBRes")]
	private PictureBox _PBRes;

	[AccessedThroughProperty("BAgregar")]
	private Button _BAgregar;

	[AccessedThroughProperty("BAlternar")]
	private Button _BAlternar;

	[AccessedThroughProperty("TBId")]
	private TextBox _TBId;

	private string[] petterns;

	private string servidorlab;

	internal virtual ListBox LBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_LBox != null)
			{
				_LBox.SelectedIndexChanged -= ListBox1_SelectedIndexChanged;
			}
			_LBox = value;
			if (_LBox != null)
			{
				_LBox.SelectedIndexChanged += ListBox1_SelectedIndexChanged;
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

	internal virtual TextBox TBRuta
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBRuta;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBRuta = value;
		}
	}

	internal virtual PictureBox PBRes
	{
		[DebuggerNonUserCode]
		get
		{
			return _PBRes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PBRes = value;
		}
	}

	internal virtual Button BAgregar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAgregar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAgregar != null)
			{
				_BAgregar.Click -= BAgregar_Click;
			}
			_BAgregar = value;
			if (_BAgregar != null)
			{
				_BAgregar.Click += BAgregar_Click;
			}
		}
	}

	internal virtual Button BAlternar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAlternar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAlternar != null)
			{
				_BAlternar.Click -= BAlternar_Click;
			}
			_BAlternar = value;
			if (_BAlternar != null)
			{
				_BAlternar.Click += BAlternar_Click;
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

	public Ventana_ImagenesRes()
	{
		Load += VentanaImagenes_Load;
		Activated += Ventana_ImagenesRes_Activated;
		__ENCList.Add(new WeakReference(this));
		petterns = new string[5] { "*.png", "*.jpg", "*.bmp", "*.gif", "*.ico" };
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
		this._LBox = new System.Windows.Forms.ListBox();
		this._LBox.SelectedIndexChanged += new System.EventHandler(this.ListBox1_SelectedIndexChanged);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this.TBOk = new System.Windows.Forms.TextBox();
		this.TBRuta = new System.Windows.Forms.TextBox();
		this.PBRes = new System.Windows.Forms.PictureBox();
		this._BAgregar = new System.Windows.Forms.Button();
		this._BAgregar.Click += new System.EventHandler(this.BAgregar_Click);
		this._BAlternar = new System.Windows.Forms.Button();
		this._BAlternar.Click += new System.EventHandler(this.BAlternar_Click);
		this.TBId = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this.PBRes).BeginInit();
		this.SuspendLayout();
		this._LBox.FormattingEnabled = true;
		System.Windows.Forms.ListBox lBox = this._LBox;
		System.Drawing.Point location = new System.Drawing.Point(320, 12);
		lBox.Location = location;
		this._LBox.Name = "LBox";
		System.Windows.Forms.ListBox lBox2 = this._LBox;
		System.Drawing.Size size = new System.Drawing.Size(231, 264);
		lBox2.Size = size;
		this._LBox.TabIndex = 2;
		this._LBox.Visible = false;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(458, 284);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(93, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 40;
		this._BAceptar.Text = "Seleccionar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._BAceptar.Visible = false;
		System.Windows.Forms.TextBox tBOk = this.TBOk;
		location = new System.Drawing.Point(61, 285);
		tBOk.Location = location;
		this.TBOk.Name = "TBOk";
		System.Windows.Forms.TextBox tBOk2 = this.TBOk;
		size = new System.Drawing.Size(31, 21);
		tBOk2.Size = size;
		this.TBOk.TabIndex = 41;
		this.TBOk.Visible = false;
		System.Windows.Forms.TextBox tBRuta = this.TBRuta;
		location = new System.Drawing.Point(321, 284);
		tBRuta.Location = location;
		this.TBRuta.Name = "TBRuta";
		System.Windows.Forms.TextBox tBRuta2 = this.TBRuta;
		size = new System.Drawing.Size(90, 21);
		tBRuta2.Size = size;
		this.TBRuta.TabIndex = 42;
		this.TBRuta.Visible = false;
		this.PBRes.BackColor = System.Drawing.Color.WhiteSmoke;
		this.PBRes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.PictureBox pBRes = this.PBRes;
		location = new System.Drawing.Point(22, 12);
		pBRes.Location = location;
		this.PBRes.Name = "PBRes";
		System.Windows.Forms.PictureBox pBRes2 = this.PBRes;
		size = new System.Drawing.Size(286, 264);
		pBRes2.Size = size;
		this.PBRes.TabIndex = 46;
		this.PBRes.TabStop = false;
		System.Windows.Forms.Button bAgregar = this._BAgregar;
		location = new System.Drawing.Point(215, 284);
		bAgregar.Location = location;
		this._BAgregar.Name = "BAgregar";
		System.Windows.Forms.Button bAgregar2 = this._BAgregar;
		size = new System.Drawing.Size(93, 24);
		bAgregar2.Size = size;
		this._BAgregar.TabIndex = 47;
		this._BAgregar.Text = "Agregar";
		this._BAgregar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAlternar = this._BAlternar;
		location = new System.Drawing.Point(22, 284);
		bAlternar.Location = location;
		this._BAlternar.Name = "BAlternar";
		System.Windows.Forms.Button bAlternar2 = this._BAlternar;
		size = new System.Drawing.Size(33, 24);
		bAlternar2.Size = size;
		this._BAlternar.TabIndex = 49;
		this._BAlternar.Text = "><";
		this._BAlternar.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBId = this.TBId;
		location = new System.Drawing.Point(418, 284);
		tBId.Location = location;
		this.TBId.Name = "TBId";
		System.Windows.Forms.TextBox tBId2 = this.TBId;
		size = new System.Drawing.Size(31, 21);
		tBId2.Size = size;
		this.TBId.TabIndex = 50;
		this.TBId.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(573, 315);
		this.ClientSize = size;
		this.Controls.Add(this.TBId);
		this.Controls.Add(this._BAlternar);
		this.Controls.Add(this._BAgregar);
		this.Controls.Add(this.PBRes);
		this.Controls.Add(this.TBRuta);
		this.Controls.Add(this.TBOk);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this._LBox);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_ImagenesRes";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Imagen de Resultado";
		((System.ComponentModel.ISupportInitialize)this.PBRes).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void VentanaImagenes_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
	}

	private void Ventana_ImagenesRes_Activated(object sender, EventArgs e)
	{
		MostrarImagen();
		BAgregar.Visible = true;
		LBox.Visible = false;
		BAceptar.Visible = false;
	}

	public void MostrarImagen()
	{
		if ((Operators.CompareString(Strings.Mid(TBId.Text, 1, 1), "#", TextCompare: false) == 0) & Versioned.IsNumeric(Strings.Mid(TBId.Text, 2)))
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT imagen FROM imagenesL WHERE id= " + Conversions.ToString(Conversions.ToInteger(Strings.Mid(TBId.Text, 2))), oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["imagen"])))
					{
						byte[] buffer = (byte[])oleDbDataReader["imagen"];
						MemoryStream stream = new MemoryStream(buffer);
						PBRes.Image = Image.FromStream(stream);
						BAgregar.Text = "Cambiar";
					}
					else
					{
						PBRes.Image = null;
						BAgregar.Text = "Agregar";
					}
				}
				else
				{
					PBRes.Image = null;
					BAgregar.Text = "Agregar";
				}
				return;
			}
		}
		PBRes.Image = null;
		BAgregar.Text = "Agregar";
	}

	private void BAgregar_Click(object sender, EventArgs e)
	{
		try
		{
			LBox.Items.Clear();
			ReadOnlyCollection<string> files = ((ServerComputer)MyProject.Computer).FileSystem.GetFiles(TBRuta.Text, Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, petterns);
			foreach (string item in files)
			{
				LBox.Items.Add(item.Substring(checked(item.LastIndexOf('\\') + 1)));
			}
			BAgregar.Visible = false;
			LBox.Visible = true;
			BAceptar.Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		try
		{
			string text = LBox.SelectedItem.ToString();
			text = TBRuta.Text + text;
			FileStream stream = new FileStream(text, FileMode.Open);
			PBRes.Image = Image.FromStream(stream);
			int num = SgteCorrelativo("imagen");
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string cmdText = "INSERT INTO imagenesL (id, tipo, descripcion) VALUES (" + Conversions.ToString(num) + ", 'resultado', '')";
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbCommand.ExecuteNonQuery();
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			MemoryStream memoryStream = new MemoryStream();
			PBRes.Image.Save(memoryStream, PBRes.Image.RawFormat);
			byte[] buffer = memoryStream.GetBuffer();
			OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE imagenesL SET imagen = ? WHERE id= " + Conversions.ToString(num), oleDbConnection2);
			oleDbConnection2.Open();
			OleDbCommand oleDbCommand3 = oleDbCommand2;
			oleDbCommand3.Parameters.Add(new OleDbParameter("@img", OleDbType.VarBinary, buffer.Length)).Value = buffer;
			oleDbCommand3.ExecuteNonQuery();
			oleDbCommand3 = null;
			TBId.Text = "#" + num;
			TBOk.Text = "ok";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
		Hide();
	}

	private void BAlternar_Click(object sender, EventArgs e)
	{
		if (PBRes.SizeMode == PictureBoxSizeMode.Normal)
		{
			PBRes.SizeMode = PictureBoxSizeMode.StretchImage;
			BAlternar.Text = "<>";
		}
		else
		{
			PBRes.SizeMode = PictureBoxSizeMode.Normal;
			BAlternar.Text = "><";
		}
	}

	private void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			string text = LBox.SelectedItem.ToString();
			text = TBRuta.Text + text;
			FileStream fileStream = new FileStream(text, FileMode.Open);
			PBRes.Image = Image.FromStream(fileStream);
			fileStream.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public int SgteCorrelativo(string tipo)
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT correlativo FROM correlativosL WHERE tipo= 'I'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				num = checked(Conversions.ToInteger(oleDbDataReader["correlativo"]) + 1);
			}
		}
		string cmdText;
		if (num == 0)
		{
			num = 1;
			cmdText = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('I', " + Conversions.ToString(num) + ", 0, 0, 0, '')";
		}
		else
		{
			cmdText = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'I'";
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
		oleDbConnection2.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
		oleDbConnection2.Close();
		return num;
	}
}
