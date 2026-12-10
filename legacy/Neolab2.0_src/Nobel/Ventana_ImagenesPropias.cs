using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_ImagenesPropias : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("BJpg")]
	private Button _BJpg;

	[AccessedThroughProperty("TBId")]
	private TextBox _TBId;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("BAnterior")]
	private Button _BAnterior;

	[AccessedThroughProperty("PBImagen")]
	private PictureBox _PBImagen;

	[AccessedThroughProperty("BSgte")]
	private Button _BSgte;

	[AccessedThroughProperty("BBuscar")]
	private Button _BBuscar;

	[AccessedThroughProperty("BRecopilar")]
	private Button _BRecopilar;

	[AccessedThroughProperty("BEliminar")]
	private Button _BEliminar;

	private string servidorlab;

	private int[] imagenes;

	private int n;

	private int pos;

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

	internal virtual Button BJpg
	{
		[DebuggerNonUserCode]
		get
		{
			return _BJpg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BJpg != null)
			{
				_BJpg.Click -= BJpg_Click;
			}
			_BJpg = value;
			if (_BJpg != null)
			{
				_BJpg.Click += BJpg_Click;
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

	internal virtual PictureBox PBImagen
	{
		[DebuggerNonUserCode]
		get
		{
			return _PBImagen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PBImagen = value;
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

	internal virtual Button BBuscar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBuscar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBuscar != null)
			{
				_BBuscar.Click -= BBuscar_Click;
			}
			_BBuscar = value;
			if (_BBuscar != null)
			{
				_BBuscar.Click += BBuscar_Click;
			}
		}
	}

	internal virtual Button BRecopilar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRecopilar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRecopilar != null)
			{
				_BRecopilar.Click -= BRecopilar_Click;
			}
			_BRecopilar = value;
			if (_BRecopilar != null)
			{
				_BRecopilar.Click += BRecopilar_Click;
			}
		}
	}

	internal virtual Button BEliminar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminar != null)
			{
				_BEliminar.Click -= BEliminar_Click;
			}
			_BEliminar = value;
			if (_BEliminar != null)
			{
				_BEliminar.Click += BEliminar_Click;
			}
		}
	}

	[DebuggerNonUserCode]
	public Ventana_ImagenesPropias()
	{
		Load += ConfiguracionLocal_Load;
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.PBImagen = new System.Windows.Forms.PictureBox();
		this._BJpg = new System.Windows.Forms.Button();
		this._BJpg.Click += new System.EventHandler(this.BJpg_Click);
		this.TBId = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this._BAnterior = new System.Windows.Forms.Button();
		this._BAnterior.Click += new System.EventHandler(this.BAnterior_Click);
		this._BSgte = new System.Windows.Forms.Button();
		this._BSgte.Click += new System.EventHandler(this.BSgte_Click);
		this._BBuscar = new System.Windows.Forms.Button();
		this._BBuscar.Click += new System.EventHandler(this.BBuscar_Click);
		this._BRecopilar = new System.Windows.Forms.Button();
		this._BRecopilar.Click += new System.EventHandler(this.BRecopilar_Click);
		this._BEliminar = new System.Windows.Forms.Button();
		this._BEliminar.Click += new System.EventHandler(this.BEliminar_Click);
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PBImagen).BeginInit();
		this.SuspendLayout();
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this.PBImagen);
		this.GroupBox1.Enabled = false;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(83, 65);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(270, 199);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 41;
		this.GroupBox1.TabStop = false;
		this.PBImagen.BackColor = System.Drawing.Color.WhiteSmoke;
		this.PBImagen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.PictureBox pBImagen = this.PBImagen;
		location = new System.Drawing.Point(19, 20);
		pBImagen.Location = location;
		this.PBImagen.Name = "PBImagen";
		System.Windows.Forms.PictureBox pBImagen2 = this.PBImagen;
		size = new System.Drawing.Size(232, 163);
		pBImagen2.Size = size;
		this.PBImagen.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PBImagen.TabIndex = 26;
		this.PBImagen.TabStop = false;
		this._BJpg.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bJpg = this._BJpg;
		location = new System.Drawing.Point(102, 270);
		bJpg.Location = location;
		this._BJpg.Name = "BJpg";
		System.Windows.Forms.Button bJpg2 = this._BJpg;
		size = new System.Drawing.Size(74, 23);
		bJpg2.Size = size;
		this._BJpg.TabIndex = 157;
		this._BJpg.Text = "Crear JPG";
		this._BJpg.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBId = this.TBId;
		location = new System.Drawing.Point(172, 12);
		tBId.Location = location;
		this.TBId.Name = "TBId";
		this.TBId.ReadOnly = true;
		System.Windows.Forms.TextBox tBId2 = this.TBId;
		size = new System.Drawing.Size(57, 21);
		tBId2.Size = size;
		this.TBId.TabIndex = 102;
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(147, 15);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(19, 13);
		label2.Size = size;
		this.Label2.TabIndex = 101;
		this.Label2.Text = "Id";
		this._BAnterior.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bAnterior = this._BAnterior;
		location = new System.Drawing.Point(171, 39);
		bAnterior.Location = location;
		this._BAnterior.Name = "BAnterior";
		System.Windows.Forms.Button bAnterior2 = this._BAnterior;
		size = new System.Drawing.Size(28, 25);
		bAnterior2.Size = size;
		this._BAnterior.TabIndex = 49;
		this._BAnterior.Text = "<";
		this._BAnterior.UseVisualStyleBackColor = true;
		this._BSgte.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bSgte = this._BSgte;
		location = new System.Drawing.Point(202, 39);
		bSgte.Location = location;
		this._BSgte.Name = "BSgte";
		System.Windows.Forms.Button bSgte2 = this._BSgte;
		size = new System.Drawing.Size(28, 25);
		bSgte2.Size = size;
		this._BSgte.TabIndex = 158;
		this._BSgte.Text = ">";
		this._BSgte.UseVisualStyleBackColor = true;
		this._BBuscar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bBuscar = this._BBuscar;
		location = new System.Drawing.Point(235, 11);
		bBuscar.Location = location;
		this._BBuscar.Name = "BBuscar";
		System.Windows.Forms.Button bBuscar2 = this._BBuscar;
		size = new System.Drawing.Size(57, 23);
		bBuscar2.Size = size;
		this._BBuscar.TabIndex = 159;
		this._BBuscar.Text = "Buscar";
		this._BBuscar.UseVisualStyleBackColor = true;
		this._BRecopilar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRecopilar = this._BRecopilar;
		location = new System.Drawing.Point(182, 270);
		bRecopilar.Location = location;
		this._BRecopilar.Name = "BRecopilar";
		System.Windows.Forms.Button bRecopilar2 = this._BRecopilar;
		size = new System.Drawing.Size(74, 23);
		bRecopilar2.Size = size;
		this._BRecopilar.TabIndex = 160;
		this._BRecopilar.Text = "Recopilar";
		this._BRecopilar.UseVisualStyleBackColor = true;
		this._BEliminar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bEliminar = this._BEliminar;
		location = new System.Drawing.Point(260, 270);
		bEliminar.Location = location;
		this._BEliminar.Name = "BEliminar";
		System.Windows.Forms.Button bEliminar2 = this._BEliminar;
		size = new System.Drawing.Size(74, 23);
		bEliminar2.Size = size;
		this._BEliminar.TabIndex = 161;
		this._BEliminar.Text = "Eliminar";
		this._BEliminar.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(440, 313);
		this.ClientSize = size;
		this.Controls.Add(this._BEliminar);
		this.Controls.Add(this._BRecopilar);
		this.Controls.Add(this._BBuscar);
		this.Controls.Add(this._BSgte);
		this.Controls.Add(this._BJpg);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.TBId);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this._BAnterior);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_ImagenesPropias";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Imágenes en el Sistema";
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.PBImagen).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ConfiguracionLocal_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		LeerImagenes();
		MostrarImagen(imagenes[pos]);
	}

	public void LeerImagenes()
	{
		n = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT id FROM imagenesL ORDER BY id", oleDbConnection);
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
						imagenes = (int[])Utils.CopyArray(imagenes, new int[n + 1]);
						imagenes[n] = Conversions.ToInteger(oleDbDataReader["id"]);
						n++;
					}
				}
			}
			pos = 0;
		}
	}

	public void MostrarImagen(int id)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT imagen FROM imagenesL WHERE id= " + Conversions.ToString(id), oleDbConnection);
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
					PBImagen.Image = Image.FromStream(stream);
				}
				else
				{
					PBImagen.Image = null;
				}
			}
			else
			{
				PBImagen.Image = null;
			}
		}
	}

	private void BJpg_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			PBImagen.Image.Save("C:\\nobel1.0\\imagenes\\imagen.jpg", ImageFormat.Jpeg);
			MessageBox.Show("archivo 'imagen.jpg' creado en carpeta c:\\nobel1.0\\imagenes", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			PBImagen.Image.Save("C:\\neolab2.0\\imagenes\\imagen.jpg", ImageFormat.Jpeg);
			MessageBox.Show("archivo 'imagen.jpg' creado en carpeta c:\\neolab2.0\\imagenes", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void BSgte_Click(object sender, EventArgs e)
	{
		checked
		{
			if (pos < n - 1)
			{
				pos++;
				TBId.Text = imagenes[pos].ToString();
				MostrarImagen(imagenes[pos]);
			}
		}
	}

	private void BAnterior_Click(object sender, EventArgs e)
	{
		checked
		{
			if (pos > 0)
			{
				pos--;
				TBId.Text = imagenes[pos].ToString();
				MostrarImagen(imagenes[pos]);
			}
		}
	}

	private void BBuscar_Click(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBId.Text))
		{
			int num = Array.IndexOf(imagenes, TBId.Text);
			if (num > -1)
			{
				pos = num;
				MostrarImagen(imagenes[pos]);
			}
			else
			{
				TBId.Text = imagenes[pos].ToString();
			}
		}
	}

	private void BRecopilar_Click(object sender, EventArgs e)
	{
		string text = "";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT conjunto FROM elementosinfL WHERE ubicacion= '#" + TBId.Text + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					text = text + oleDbDataReader["conjunto"].ToString() + "; ";
				}
			}
		}
		if (text.Length > 0)
		{
			text = "Imagen " + TBId.Text + " es utilizada en formatos: " + text;
		}
		string text2 = "";
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT nombre FROM usuariosL WHERE ubicacion= '#" + TBId.Text + "'", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				while (oleDbDataReader2.Read())
				{
					text2 = text2 + oleDbDataReader2["nombre"].ToString() + "; ";
				}
			}
		}
		if (text2.Length > 0)
		{
			text2 = "Imagen " + TBId.Text + " es utilizada por usuarios: " + text2;
		}
		if ((text.Length > 0) & (text2.Length > 0))
		{
			MessageBox.Show(text + "\r\ny además,\r\n" + text2, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		if ((text.Length > 0) & (text2.Length == 0))
		{
			MessageBox.Show(text, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		if ((text.Length == 0) & (text2.Length > 0))
		{
			MessageBox.Show(text2, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		if ((text.Length == 0) & (text2.Length == 0))
		{
			MessageBox.Show("Imagen " + TBId.Text + " no es utilizada!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void BEliminar_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("eliminar Imagen " + TBId.Text + " definitivamente?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM imagenesL WHERE id= " + TBId.Text, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerImagenes();
			MostrarImagen(imagenes[pos]);
		}
	}
}
