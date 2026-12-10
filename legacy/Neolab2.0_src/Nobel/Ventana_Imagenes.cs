#define DEBUG
using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
public class Ventana_Imagenes : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("ListBox1")]
	private ListBox _ListBox1;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("TreeView1")]
	private TreeView _TreeView1;

	[AccessedThroughProperty("TBRuta")]
	private TextBox _TBRuta;

	[AccessedThroughProperty("TBImagen")]
	private TextBox _TBImagen;

	[AccessedThroughProperty("TBOk")]
	private TextBox _TBOk;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	private Image.GetThumbnailImageAbort CallBack;

	private string[] petterns;

	private string[] sExtension;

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
			_Button1 = value;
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

	internal virtual PictureBox PictureBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox1 = value;
		}
	}

	internal virtual TreeView TreeView1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TreeView1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TreeView1 != null)
			{
				_TreeView1.NodeMouseClick -= TreeView1_NodeMouseClick;
			}
			_TreeView1 = value;
			if (_TreeView1 != null)
			{
				_TreeView1.NodeMouseClick += TreeView1_NodeMouseClick;
			}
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

	internal virtual TextBox TBImagen
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBImagen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBImagen = value;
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

	public Ventana_Imagenes()
	{
		Load += VentanaImagenes_Load;
		FormClosing += Me_FormClosing;
		__ENCList.Add(new WeakReference(this));
		CallBack = MycallBack;
		petterns = new string[5] { "*.png", "*.jpg", "*.bmp", "*.gif", "*.ico" };
		sExtension = new string[9] { "*.jpg", "*.bmp", "*.png", "*.ico", "*.gif", "*.wmf", "*.jpeg", "*.tif", "*.psd" };
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.Button1 = new System.Windows.Forms.Button();
		this._ListBox1 = new System.Windows.Forms.ListBox();
		this._ListBox1.SelectedIndexChanged += new System.EventHandler(this.ListBox1_SelectedIndexChanged);
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this._TreeView1 = new System.Windows.Forms.TreeView();
		this._TreeView1.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.TreeView1_NodeMouseClick);
		this.TBRuta = new System.Windows.Forms.TextBox();
		this.TBImagen = new System.Windows.Forms.TextBox();
		this.TBOk = new System.Windows.Forms.TextBox();
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this.TBNombre = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.Button1;
		System.Drawing.Point location = new System.Drawing.Point(3, 507);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		System.Drawing.Size size = new System.Drawing.Size(85, 24);
		button2.Size = size;
		this.Button1.TabIndex = 0;
		this.Button1.Text = "Button1";
		this.Button1.UseVisualStyleBackColor = true;
		this.Button1.Visible = false;
		this._ListBox1.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox = this._ListBox1;
		location = new System.Drawing.Point(33, 153);
		listBox.Location = location;
		this._ListBox1.Name = "ListBox1";
		System.Windows.Forms.ListBox listBox2 = this._ListBox1;
		size = new System.Drawing.Size(303, 173);
		listBox2.Size = size;
		this._ListBox1.TabIndex = 1;
		this.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(110, 374);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		size = new System.Drawing.Size(151, 121);
		pictureBox2.Size = size;
		this.PictureBox1.TabIndex = 2;
		this.PictureBox1.TabStop = false;
		this._TreeView1.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._TreeView1.HotTracking = true;
		System.Windows.Forms.TreeView treeView = this._TreeView1;
		location = new System.Drawing.Point(33, 12);
		treeView.Location = location;
		this._TreeView1.Name = "TreeView1";
		this._TreeView1.ShowPlusMinus = false;
		System.Windows.Forms.TreeView treeView2 = this._TreeView1;
		size = new System.Drawing.Size(303, 134);
		treeView2.Size = size;
		this._TreeView1.TabIndex = 4;
		System.Windows.Forms.TextBox tBRuta = this.TBRuta;
		location = new System.Drawing.Point(3, 374);
		tBRuta.Location = location;
		this.TBRuta.Name = "TBRuta";
		System.Windows.Forms.TextBox tBRuta2 = this.TBRuta;
		size = new System.Drawing.Size(188, 21);
		tBRuta2.Size = size;
		this.TBRuta.TabIndex = 5;
		this.TBRuta.Visible = false;
		System.Windows.Forms.TextBox tBImagen = this.TBImagen;
		location = new System.Drawing.Point(3, 391);
		tBImagen.Location = location;
		this.TBImagen.Name = "TBImagen";
		System.Windows.Forms.TextBox tBImagen2 = this.TBImagen;
		size = new System.Drawing.Size(122, 21);
		tBImagen2.Size = size;
		this.TBImagen.TabIndex = 6;
		this.TBImagen.Visible = false;
		System.Windows.Forms.TextBox tBOk = this.TBOk;
		location = new System.Drawing.Point(3, 355);
		tBOk.Location = location;
		this.TBOk.Name = "TBOk";
		System.Windows.Forms.TextBox tBOk2 = this.TBOk;
		size = new System.Drawing.Size(31, 21);
		tBOk2.Size = size;
		this.TBOk.TabIndex = 7;
		this.TBOk.Visible = false;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(266, 507);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(93, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 40;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		this._BCancelar.Visible = false;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(141, 507);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(93, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 39;
		this._BAceptar.Text = "Seleccionar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this.TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		location = new System.Drawing.Point(33, 335);
		tBNombre.Location = location;
		this.TBNombre.MaxLength = 50;
		this.TBNombre.Name = "TBNombre";
		this.TBNombre.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		size = new System.Drawing.Size(303, 23);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 41;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(373, 543);
		this.ClientSize = size;
		this.Controls.Add(this.TBNombre);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this._TreeView1);
		this.Controls.Add(this.PictureBox1);
		this.Controls.Add(this._ListBox1);
		this.Controls.Add(this.Button1);
		this.Controls.Add(this.TBImagen);
		this.Controls.Add(this.TBRuta);
		this.Controls.Add(this.TBOk);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "Ventana_Imagenes";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Imágenes]";
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void VentanaImagenes_Load(object sender, EventArgs e)
	{
		PictureBox pictureBox = PictureBox1;
		pictureBox.BackColor = Color.Black;
		pictureBox.SizeMode = PictureBoxSizeMode.CenterImage;
		pictureBox = null;
		TreeView treeView = TreeView1;
		treeView.HotTracking = true;
		treeView.ShowPlusMinus = false;
		treeView.ShowRootLines = true;
		treeView.ShowLines = true;
		treeView.Tag = "";
		treeView.Sort();
		treeView = null;
		Cargar_Drives();
	}

	private void Me_FormClosing(object sender, FormClosingEventArgs e)
	{
	}

	private void Cargar_treeview(TreeNode n)
	{
		if (n != null)
		{
			n.Nodes.Clear();
			string folderPath = n.Tag.ToString();
			AddAllFolders(n, folderPath);
		}
	}

	private void AddAllFolders(TreeNode TNode, string FolderPath)
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			string[] directories = Directory.GetDirectories(FolderPath);
			foreach (string text in directories)
			{
				TreeNode treeNode = TNode.Nodes.Add(text.Substring(checked(text.LastIndexOf('\\') + 1)));
				TreeNode treeNode2 = treeNode;
				treeNode2.Tag = text;
				treeNode2.ImageIndex = 1;
				treeNode2.SelectedImageIndex = 2;
				treeNode2 = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Information.Err().Number != 57)
			{
				Interaction.MsgBox(ex2.Message.ToString());
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void Cargar_Drives()
	{
		try
		{
			DriveInfo[] drives = DriveInfo.GetDrives();
			foreach (DriveInfo driveInfo in drives)
			{
				TreeNode treeNode = TreeView1.Nodes.Add(driveInfo.Name.ToString());
				int num = 0;
				num = (int)driveInfo.DriveType switch
				{
					5 => 3, 
					2 => 4, 
					4 => 5, 
					_ => 0, 
				};
				TreeNode treeNode2 = treeNode;
				treeNode2.ImageIndex = num;
				treeNode2.SelectedImageIndex = num;
				treeNode2.Tag = driveInfo.Name.ToString();
				treeNode2 = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Debug.Print(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void buscar_listar_imagenes_lb(string sPath, ListBox lb, Microsoft.VisualBasic.FileIO.SearchOption Nivel = Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly)
	{
		if (!Directory.Exists(sPath))
		{
			return;
		}
		try
		{
			Cursor = Cursors.WaitCursor;
			lb.Items.Clear();
			foreach (string file in ((ServerComputer)MyProject.Computer).FileSystem.GetFiles(sPath, Nivel, sExtension))
			{
				string text = Path.GetExtension(file).ToString();
				string text2 = File.GetLastWriteTime(file).ToString();
				ListBox listBox = lb;
				listBox.Items.Add(file.Substring(checked(file.LastIndexOf('\\') + 1)));
				listBox = null;
			}
		}
		catch (AccessViolationException ex)
		{
			ProjectData.SetProjectError(ex);
			AccessViolationException ex2 = ex;
			Debug.Print(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			Debug.Print(ex4.Message.ToString());
			ProjectData.ClearProjectError();
		}
		finally
		{
			PictureBox1.ImageLocation = null;
			Cursor = Cursors.Default;
		}
	}

	private void buscar(string sPath)
	{
		string[] directories = Directory.GetDirectories(sPath);
		string[] array = directories;
		foreach (string sPath2 in array)
		{
			try
			{
				buscar(sPath2);
				listar_archivos(sPath2, ListBox1);
			}
			catch (UnauthorizedAccessException ex)
			{
				ProjectData.SetProjectError(ex);
				UnauthorizedAccessException ex2 = ex;
				Debug.Print(ex2.Message.ToString());
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				Debug.Print(ex4.Message.ToString());
				ProjectData.ClearProjectError();
			}
		}
	}

	private void listar_archivos(string sPath, ListBox lbox)
	{
		try
		{
			ReadOnlyCollection<string> files = ((ServerComputer)MyProject.Computer).FileSystem.GetFiles(sPath, Microsoft.VisualBasic.FileIO.SearchOption.SearchTopLevelOnly, petterns);
			foreach (string item in files)
			{
				lbox.Items.Add(item);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Debug.Print(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void TreeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
	{
		if (Operators.CompareString(e.Node.Tag.ToString(), TreeView1.Tag.ToString(), TextCompare: false) != 0)
		{
			Cargar_treeview(e.Node);
			buscar_listar_imagenes_lb(e.Node.Tag.ToString(), ListBox1);
			TBRuta.Text = e.Node.Tag.ToString();
		}
		if (!e.Node.IsExpanded)
		{
			e.Node.Expand();
		}
		TreeView1.Tag = e.Node.Tag.ToString();
	}

	private void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			string text = ListBox1.SelectedItem.ToString();
			TBImagen.Text = text;
			text = TBRuta.Text + "\\" + text;
			TBNombre.Text = text;
			int ancho = PictureBox1.Width;
			int alto = PictureBox1.Height;
			PictureBox pictureBox = PictureBox1;
			pictureBox.Image = get_Thumbnail_Image(text, ancho, alto);
			pictureBox = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Debug.Print(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		TBOk.Text = "ok";
		Hide();
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		TBOk.Text = "";
		Dispose();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		FolderBrowserDialog folderBrowserDialog2 = folderBrowserDialog;
		if (folderBrowserDialog2.ShowDialog() == DialogResult.OK)
		{
			folderBrowserDialog2 = null;
			ListBox1.Items.Clear();
			Cursor = Cursors.WaitCursor;
			Application.DoEvents();
			if (Directory.GetDirectories(folderBrowserDialog.SelectedPath).Length == 0)
			{
				listar_archivos(folderBrowserDialog.SelectedPath, ListBox1);
			}
			else
			{
				buscar(folderBrowserDialog.SelectedPath);
			}
			Cursor = Cursors.Default;
		}
	}

	private Image get_Thumbnail_Image(string sPath, int Ancho, int Alto)
	{
		try
		{
			Image image = Image.FromFile(sPath.ToString());
			double num = (double)Ancho / (double)image.Width;
			double num2 = (double)Alto / (double)image.Height;
			double num3 = ((!(num2 >= num)) ? num2 : num);
			if ((image.Width < Ancho) & (image.Height < Alto))
			{
				num3 = 1.0;
			}
			return checked(image.GetThumbnailImage((int)Math.Round((double)image.Width * num3), (int)Math.Round((double)image.Height * num3), CallBack, IntPtr.Zero));
		}
		catch (OutOfMemoryException ex)
		{
			ProjectData.SetProjectError(ex);
			OutOfMemoryException ex2 = ex;
			Debug.Print(ex2.Message);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	public bool MycallBack()
	{
		return false;
	}
}
