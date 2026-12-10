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
using AxAcroPDFLib;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;
using Microsoft.VisualBasic.FileIO;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_PdfsBK : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("AxAcroPDF1")]
	private AxAcroPDF _AxAcroPDF1;

	[AccessedThroughProperty("ListBox1")]
	private ListBox _ListBox1;

	[AccessedThroughProperty("DGVSeleccion")]
	private DataGridView _DGVSeleccion;

	[AccessedThroughProperty("BCancelarE1G")]
	private Button _BCancelarE1G;

	[AccessedThroughProperty("BAceptarE1G")]
	private Button _BAceptarE1G;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBIdPac")]
	private TextBox _TBIdPac;

	[AccessedThroughProperty("BNombre")]
	private Button _BNombre;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	[AccessedThroughProperty("TBCedula")]
	private TextBox _TBCedula;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	private string[] petterns;

	private string servidorlab;

	private string ruta;

	private string ncorrel;

	private string especifico;

	private string ipftp;

	private string subdominioftp;

	private string usuarioftp;

	private string claveftp;

	internal virtual AxAcroPDF AxAcroPDF1
	{
		[DebuggerNonUserCode]
		get
		{
			return _AxAcroPDF1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_AxAcroPDF1 = value;
		}
	}

	internal virtual ListBox ListBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ListBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_ListBox1 != null)
			{
				_ListBox1.SelectedIndexChanged -= ListBox1_SelectedIndexChanged;
			}
			_ListBox1 = value;
			if (_ListBox1 != null)
			{
				_ListBox1.SelectedIndexChanged += ListBox1_SelectedIndexChanged;
			}
		}
	}

	internal virtual DataGridView DGVSeleccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVSeleccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVSeleccion != null)
			{
				_DGVSeleccion.CellContentClick -= DGVSeleccion_CellContentClick;
			}
			_DGVSeleccion = value;
			if (_DGVSeleccion != null)
			{
				_DGVSeleccion.CellContentClick += DGVSeleccion_CellContentClick;
			}
		}
	}

	internal virtual Button BCancelarE1G
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE1G;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BCancelarE1G = value;
		}
	}

	internal virtual Button BAceptarE1G
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE1G;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAceptarE1G = value;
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

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button1 != null)
			{
				_Button1.Click -= Button1_Click;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += Button1_Click;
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

	internal virtual TextBox TBIdPac
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIdPac;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIdPac = value;
		}
	}

	internal virtual Button BNombre
	{
		[DebuggerNonUserCode]
		get
		{
			return _BNombre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BNombre != null)
			{
				_BNombre.Click -= BNombre_Click;
			}
			_BNombre = value;
			if (_BNombre != null)
			{
				_BNombre.Click += BNombre_Click;
			}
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

	public Ventana_PdfsBK()
	{
		Load += VentanaPdfs_Load;
		__ENCList.Add(new WeakReference(this));
		petterns = new string[1] { "*.pdf" };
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Ventana_PdfsBK));
		this.AxAcroPDF1 = new AxAcroPDFLib.AxAcroPDF();
		this._ListBox1 = new System.Windows.Forms.ListBox();
		this._ListBox1.SelectedIndexChanged += new System.EventHandler(this.ListBox1_SelectedIndexChanged);
		this._DGVSeleccion = new System.Windows.Forms.DataGridView();
		this._DGVSeleccion.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVSeleccion_CellContentClick);
		this.BCancelarE1G = new System.Windows.Forms.Button();
		this.BAceptarE1G = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this._Button1 = new System.Windows.Forms.Button();
		this._Button1.Click += new System.EventHandler(this.Button1_Click);
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.TBIdPac = new System.Windows.Forms.TextBox();
		this._BNombre = new System.Windows.Forms.Button();
		this._BNombre.Click += new System.EventHandler(this.BNombre_Click);
		this.TBNombre = new System.Windows.Forms.TextBox();
		this.TBCedula = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this.AxAcroPDF1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._DGVSeleccion).BeginInit();
		this.Panel1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.SuspendLayout();
		this.AxAcroPDF1.Enabled = true;
		AxAcroPDFLib.AxAcroPDF axAcroPDF = this.AxAcroPDF1;
		System.Drawing.Point location = new System.Drawing.Point(2, 2);
		axAcroPDF.Location = location;
		this.AxAcroPDF1.Name = "AxAcroPDF1";
		this.AxAcroPDF1.OcxState = (System.Windows.Forms.AxHost.State)resources.GetObject("AxAcroPDF1.OcxState");
		AxAcroPDFLib.AxAcroPDF axAcroPDF2 = this.AxAcroPDF1;
		System.Drawing.Size size = new System.Drawing.Size(505, 622);
		axAcroPDF2.Size = size;
		this.AxAcroPDF1.TabIndex = 222;
		this._ListBox1.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox = this._ListBox1;
		location = new System.Drawing.Point(167, 12);
		listBox.Location = location;
		this._ListBox1.Name = "ListBox1";
		System.Windows.Forms.ListBox listBox2 = this._ListBox1;
		size = new System.Drawing.Size(303, 355);
		listBox2.Size = size;
		this._ListBox1.TabIndex = 223;
		this._DGVSeleccion.AllowUserToAddRows = false;
		this._DGVSeleccion.AllowUserToDeleteRows = false;
		this._DGVSeleccion.AllowUserToResizeRows = false;
		this._DGVSeleccion.BackgroundColor = System.Drawing.Color.Lavender;
		this._DGVSeleccion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVSeleccion = this._DGVSeleccion;
		location = new System.Drawing.Point(12, 468);
		dGVSeleccion.Location = location;
		this._DGVSeleccion.Name = "DGVSeleccion";
		this._DGVSeleccion.RowHeadersWidth = 24;
		this._DGVSeleccion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVSeleccion.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVSeleccion2 = this._DGVSeleccion;
		size = new System.Drawing.Size(458, 222);
		dGVSeleccion2.Size = size;
		this._DGVSeleccion.TabIndex = 224;
		System.Windows.Forms.Button bCancelarE1G = this.BCancelarE1G;
		location = new System.Drawing.Point(557, 666);
		bCancelarE1G.Location = location;
		this.BCancelarE1G.Name = "BCancelarE1G";
		System.Windows.Forms.Button bCancelarE1G2 = this.BCancelarE1G;
		size = new System.Drawing.Size(67, 24);
		bCancelarE1G2.Size = size;
		this.BCancelarE1G.TabIndex = 226;
		this.BCancelarE1G.Text = "Cancelar";
		this.BCancelarE1G.UseVisualStyleBackColor = true;
		this.BCancelarE1G.Visible = false;
		System.Windows.Forms.Button bAceptarE1G = this.BAceptarE1G;
		location = new System.Drawing.Point(484, 666);
		bAceptarE1G.Location = location;
		this.BAceptarE1G.Name = "BAceptarE1G";
		System.Windows.Forms.Button bAceptarE1G2 = this.BAceptarE1G;
		size = new System.Drawing.Size(67, 24);
		bAceptarE1G2.Size = size;
		this.BAceptarE1G.TabIndex = 225;
		this.BAceptarE1G.Text = "Aceptar";
		this.BAceptarE1G.UseVisualStyleBackColor = true;
		this.BAceptarE1G.Visible = false;
		this.Panel1.BackColor = System.Drawing.Color.Transparent;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.AxAcroPDF1);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(484, 12);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(509, 628);
		panel2.Size = size;
		this.Panel1.TabIndex = 227;
		this.GroupBox3.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox3.Controls.Add(this._Button1);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.Controls.Add(this.Label1);
		this.GroupBox3.Controls.Add(this.TBIdPac);
		this.GroupBox3.Controls.Add(this._BNombre);
		this.GroupBox3.Controls.Add(this.TBNombre);
		this.GroupBox3.Controls.Add(this.TBCedula);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(12, 379);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(385, 82);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 229;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Paciente";
		this._Button1.BackColor = System.Drawing.Color.LightYellow;
		this._Button1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this._Button1;
		location = new System.Drawing.Point(191, 19);
		button.Location = location;
		this._Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this._Button1;
		size = new System.Drawing.Size(74, 25);
		button2.Size = size;
		this._Button1.TabIndex = 89;
		this._Button1.Text = "Buscar";
		this._Button1.UseVisualStyleBackColor = false;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(16, 50);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(52, 13);
		label2.Size = size;
		this.Label2.TabIndex = 88;
		this.Label2.Text = "Nombre";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(16, 24);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(47, 13);
		label4.Size = size;
		this.Label1.TabIndex = 87;
		this.Label1.Text = "Cédula";
		System.Windows.Forms.TextBox tBIdPac = this.TBIdPac;
		location = new System.Drawing.Point(295, 20);
		tBIdPac.Location = location;
		this.TBIdPac.Name = "TBIdPac";
		System.Windows.Forms.TextBox tBIdPac2 = this.TBIdPac;
		size = new System.Drawing.Size(63, 21);
		tBIdPac2.Size = size;
		this.TBIdPac.TabIndex = 84;
		this.TBIdPac.Visible = false;
		this._BNombre.BackColor = System.Drawing.Color.LightYellow;
		this._BNombre.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bNombre = this._BNombre;
		location = new System.Drawing.Point(294, 44);
		bNombre.Location = location;
		this._BNombre.Name = "BNombre";
		System.Windows.Forms.Button bNombre2 = this._BNombre;
		size = new System.Drawing.Size(74, 25);
		bNombre2.Size = size;
		this._BNombre.TabIndex = 83;
		this._BNombre.Text = "Buscar";
		this._BNombre.UseVisualStyleBackColor = false;
		this.TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		location = new System.Drawing.Point(76, 45);
		tBNombre.Location = location;
		this.TBNombre.MaxLength = 50;
		this.TBNombre.Name = "TBNombre";
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		size = new System.Drawing.Size(211, 23);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 50;
		this.TBCedula.BackColor = System.Drawing.SystemColors.Control;
		this.TBCedula.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCedula.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCedula = this.TBCedula;
		location = new System.Drawing.Point(76, 20);
		tBCedula.Location = location;
		this.TBCedula.MaxLength = 50;
		this.TBCedula.Name = "TBCedula";
		System.Windows.Forms.TextBox tBCedula2 = this.TBCedula;
		size = new System.Drawing.Size(107, 23);
		tBCedula2.Size = size;
		this.TBCedula.TabIndex = 49;
		this.Label3.AutoSize = true;
		this.Label3.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(106, 14);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(56, 13);
		label6.Size = size;
		this.Label3.TabIndex = 230;
		this.Label3.Text = "Archivos";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.GroupBox3);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.BCancelarE1G);
		this.Controls.Add(this.BAceptarE1G);
		this.Controls.Add(this._DGVSeleccion);
		this.Controls.Add(this._ListBox1);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_PdfsBK";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Asociación de archivos";
		((System.ComponentModel.ISupportInitialize)this.AxAcroPDF1).EndInit();
		((System.ComponentModel.ISupportInitialize)this._DGVSeleccion).EndInit();
		this.Panel1.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void VentanaPdfs_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		LeerParametrizacion();
		FijarColumnas();
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			ruta = "c:\\nobel1.0\\data";
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			ruta = "c:\\neolab2.0\\data";
		}
		ListarArchivos(ruta);
	}

	public void FijarColumnas()
	{
		DataGridView dGVSeleccion = DGVSeleccion;
		dGVSeleccion.Columns.Clear();
		dGVSeleccion.Columns.Add("Fecha", "Fecha");
		dGVSeleccion.Columns[0].Width = 80;
		dGVSeleccion.Columns[0].ReadOnly = true;
		dGVSeleccion.Columns.Add("Orden", "Orden");
		dGVSeleccion.Columns[1].Width = 70;
		dGVSeleccion.Columns[1].ReadOnly = true;
		dGVSeleccion.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
		dGVSeleccion.Columns[1].Visible = false;
		dGVSeleccion.Columns.Add("Cedula", "Cedula");
		dGVSeleccion.Columns[2].Width = 92;
		dGVSeleccion.Columns[2].ReadOnly = true;
		dGVSeleccion.Columns.Add("Nombre", "Nombre");
		dGVSeleccion.Columns[3].Width = 218;
		dGVSeleccion.Columns[3].ReadOnly = true;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "+";
		dataGridViewButtonColumn.HeaderText = "+";
		dGVSeleccion.Columns.Add(dataGridViewButtonColumn);
		dGVSeleccion.Columns[4].Width = 25;
		dGVSeleccion.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVSeleccion.Columns.Add("interno", "interno");
		dGVSeleccion.Columns[5].Visible = false;
		dGVSeleccion.Columns.Add("tabla", "tabla");
		dGVSeleccion.Columns[6].Visible = false;
		dGVSeleccion.Columns.Add("", "");
		dGVSeleccion.Columns[7].Width = 16;
		dGVSeleccion.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
		dGVSeleccion = null;
	}

	public void LeerParametrizacion()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametrosgloL", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				ncorrel = oleDbDataReader["orden"].ToString();
				especifico = oleDbDataReader["especifico"].ToString();
				string[] array = oleDbDataReader["ftpweb"].ToString().Split(';');
				ipftp = array[0];
				subdominioftp = array[1];
				usuarioftp = array[2];
				claveftp = array[3];
			}
		}
	}

	private void ListarArchivos(string sPath)
	{
		ListBox1.Items.Clear();
		try
		{
			ReadOnlyCollection<string> files = ((ServerComputer)MyProject.Computer).FileSystem.GetFiles(sPath, Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, petterns);
			foreach (string item in files)
			{
				string text = item.Substring(checked(item.LastIndexOf('\\') + 1));
				if (Operators.CompareString(Strings.Mid(text, 1, 1), "_", TextCompare: false) != 0)
				{
					ListBox1.Items.Add(text);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void Agregar(int paciente)
	{
		checked
		{
			int num = DateAndTime.Now.Year * 10000 + DateAndTime.Now.Month * 100 + DateAndTime.Now.Day;
			int num2 = num - 100;
			if (Operators.CompareString(Strings.Mid(num2.ToString(), 5, 2), "00", TextCompare: false) == 0)
			{
				num2 -= 8800;
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM ordenesL WHERE idpaciente= " + Conversions.ToString(paciente) + " AND fabsoluta> " + Conversions.ToString(num2) + " ORDER BY fabsoluta DESC", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (!oleDbDataReader.HasRows)
				{
					return;
				}
				int num4 = default;
				while (oleDbDataReader.Read())
				{
					int num3 = Conversions.ToInteger(oleDbDataReader["unico"]);
					switch (ncorrel)
					{
					case "diario":
						num4 = Conversions.ToInteger(oleDbDataReader["diario"]);
						break;
					case "mensual":
						num4 = Conversions.ToInteger(oleDbDataReader["mensual"]);
						break;
					case "anual":
						num4 = Conversions.ToInteger(oleDbDataReader["anual"]);
						break;
					case "unico":
						num4 = Conversions.ToInteger(oleDbDataReader["interno"]);
						break;
					case "gdiario":
						num4 = Conversions.ToInteger(oleDbDataReader["gdiario"]);
						break;
					case "gmensual":
						num4 = Conversions.ToInteger(oleDbDataReader["gmensual"]);
						break;
					case "ganual":
						num4 = Conversions.ToInteger(oleDbDataReader["ganual"]);
						break;
					case "gunico":
						num4 = Conversions.ToInteger(oleDbDataReader["gunico"]);
						break;
					}
					DGVSeleccion.Rows.Add(Class4.FechaLegible(oleDbDataReader["fabsoluta"].ToString()), num4, CedulaDe(paciente), NombrePacienteDe(paciente), "+", num3, oleDbDataReader["tabla"].ToString());
				}
			}
		}
	}

	private void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			string text = ListBox1.SelectedItem.ToString();
			text = ruta + "\\" + text;
			if (!AxAcroPDF1.LoadFile(text))
			{
				Interaction.MsgBox("Ocurrió un error al cargar el archivo", MsgBoxStyle.Information, "Sistema");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		DGVSeleccion.Rows.Clear();
		TBCedula.Text = Class4.RutconFormato(TBCedula.Text);
		int paciente = IdDe("cedula", TBCedula.Text);
		Agregar(paciente);
	}

	private void DGVSeleccion_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex != 4 || MessageBox.Show("asociar archivo " + ListBox1.SelectedItem.ToString() + " a paciente " + DGVSeleccion.Rows[e.RowIndex].Cells[3].Value.ToString() + "?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		string text = "";
		bool flag = true;
		string text2 = Conversions.ToString(DGVSeleccion.Rows[e.RowIndex].Cells[3].Value);
		string str = Conversions.ToString(DGVSeleccion.Rows[e.RowIndex].Cells[2].Value);
		str = Strings.Mid(str, 1, 2) + Strings.Mid(str, 4, 3) + Strings.Mid(str, 8, 3) + Strings.Mid(str, 12, 1);
		string str2 = Conversions.ToString(DGVSeleccion.Rows[e.RowIndex].Cells[0].Value);
		string text3 = "(BK-" + SgteNBK(Conversions.ToString(DGVSeleccion.Rows[e.RowIndex].Cells[6].Value), Conversions.ToInteger(DGVSeleccion.Rows[e.RowIndex].Cells[5].Value)) + ")";
		string text4 = "_" + Strings.Mid(str2, 1, 2) + Strings.Mid(str2, 4, 2) + Strings.Mid(str2, 9, 2) + "_" + text3 + "_";
		string text5 = "";
		if (flag)
		{
			text5 = "20" + Strings.Mid(text4, 6, 2) + Strings.Mid(text4, 4, 2) + "/";
		}
		string text6 = ProcedenciaDe(Conversions.ToString(DGVSeleccion.Rows[e.RowIndex].Cells[6].Value), Conversions.ToInteger(DGVSeleccion.Rows[e.RowIndex].Cells[5].Value));
		string text7 = "";
		int num = 1;
		string text8 = text + "_" + text2 + "_" + str + "_" + text6 + text4 + num + "_.pdf";
		File.Copy(ruta + "\\" + ListBox1.SelectedItem.ToString(), ruta + "\\" + text8, overwrite: true);
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			if (Operators.CompareString(subdominioftp, "", TextCompare: false) == 0)
			{
				((ServerComputer)MyProject.Computer).Network.UploadFile(ruta + "\\" + text8, "ftp://" + ipftp + "/informes/" + text5 + text8, usuarioftp, claveftp, false, 10000, UICancelOption.DoNothing);
			}
			else
			{
				((ServerComputer)MyProject.Computer).Network.UploadFile(ruta + "\\" + text8, "ftp://" + ipftp + "/" + subdominioftp + "/informes/" + text5 + text8, usuarioftp, claveftp, false, 10000, UICancelOption.DoNothing);
			}
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			if (Operators.CompareString(subdominioftp, "", TextCompare: false) == 0)
			{
				((ServerComputer)MyProject.Computer).Network.UploadFile(ruta + "\\" + text8, "ftp://" + ipftp + "/" + text7 + "informes/" + text5 + text8, usuarioftp, claveftp, false, 10000, UICancelOption.DoNothing);
			}
			else
			{
				((ServerComputer)MyProject.Computer).Network.UploadFile(ruta + "\\" + text8, "ftp://" + ipftp + "/" + subdominioftp + "/informes/" + text5 + text8, usuarioftp, claveftp, false, 10000, UICancelOption.DoNothing);
			}
		}
		File.Delete(ruta + "\\" + ListBox1.SelectedItem.ToString());
		TBCedula.Text = "";
		TBNombre.Text = "";
		DGVSeleccion.Rows.Clear();
		ListarArchivos(ruta);
	}

	private void BNombre_Click(object sender, EventArgs e)
	{
		DGVSeleccion.Rows.Clear();
		string[] array = new string[11];
		string text = "";
		int num = 0;
		string text2 = TBNombre.Text + " ";
		int length = text2.Length;
		int num2 = 1;
		checked
		{
			while (true)
			{
				int num3 = num2;
				int num4 = length;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.CompareString(Strings.Mid(text2, num2, 1), " ", TextCompare: false) == 0)
				{
					array[num] = text;
					text = "";
					num++;
				}
				else
				{
					text += Strings.Mid(text2, num2, 1);
				}
				num2++;
			}
			string text3 = "SELECT cedula, nombre, id FROM pacientesL WHERE ";
			int num5 = num - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				text3 = text3 + "nombre LIKE '%" + array[num6] + "%' AND ";
				num6++;
			}
			text3 = Strings.Left(text3, text3.Length - 4);
			text3 += " ORDER BY nombre";
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(text3, oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						Agregar(Conversions.ToInteger(oleDbDataReader["id"].ToString()));
					}
				}
			}
		}
	}

	public int IdDe(string campo, string texto)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT id FROM pacientesL WHERE " + campo + "= '" + texto + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return Conversions.ToInteger(oleDbDataReader["id"]);
			}
			return 0;
		}
	}

	public string CedulaDe(int codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT cedula FROM pacientesL WHERE id= " + Conversions.ToString(codigo), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["cedula"].ToString();
			}
			return string.Empty;
		}
	}

	public string NombrePacienteDe(int codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM pacientesL WHERE id= " + Conversions.ToString(codigo), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["nombre"].ToString();
			}
			return string.Empty;
		}
	}

	public string ProcedenciaDe(string tabla, int interno)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT elemento" + especifico + " FROM ordenesL" + tabla + " WHERE unico= " + Conversions.ToString(interno), oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (!oleDbDataReader.HasRows)
			{
				result = string.Empty;
				return result;
			}
			oleDbDataReader.Read();
			if (Operators.CompareString(especifico, "1", TextCompare: false) == 0)
			{
				result = oleDbDataReader["elemento1"].ToString();
				return result;
			}
			if (Operators.CompareString(especifico, "5", TextCompare: false) == 0)
			{
				result = oleDbDataReader["elemento5"].ToString();
				return result;
			}
			if (Operators.CompareString(especifico, "6", TextCompare: false) == 0)
			{
				result = oleDbDataReader["elemento6"].ToString();
				return result;
			}
			if (Operators.CompareString(especifico, "7", TextCompare: false) == 0)
			{
				result = oleDbDataReader["elemento7"].ToString();
				return result;
			}
			if (Operators.CompareString(especifico, "8", TextCompare: false) == 0)
			{
				result = oleDbDataReader["elemento8"].ToString();
				return result;
			}
			if (Operators.CompareString(especifico, "9", TextCompare: false) == 0)
			{
				result = oleDbDataReader["elemento9"].ToString();
				return result;
			}
			if (Operators.CompareString(especifico, "10", TextCompare: false) == 0)
			{
				result = oleDbDataReader["elemento10"].ToString();
				return result;
			}
			if (Operators.CompareString(especifico, "16", TextCompare: false) == 0)
			{
				result = oleDbDataReader["elemento16"].ToString();
				return result;
			}
		}
		return result;
	}

	public int SgteNBK(string tabla, int interno)
	{
		int num = 1;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT indiceweb2 FROM ordenesL" + tabla + " WHERE unico= " + Conversions.ToString(interno), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				num = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["indiceweb2"])) ? 1 : checked(Conversions.ToInteger(oleDbDataReader["indiceweb2"]) + 1));
			}
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("UPDATE ordenesL" + tabla + " SET indiceweb2= " + Conversions.ToString(num) + " WHERE unico= " + Conversions.ToString(interno), oleDbConnection2);
		oleDbConnection2.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
		oleDbConnection2.Close();
		return num;
	}
}
