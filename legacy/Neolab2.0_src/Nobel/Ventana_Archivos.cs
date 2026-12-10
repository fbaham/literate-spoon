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
public class Ventana_Archivos : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("TreeView1")]
	private TreeView _TreeView1;

	[AccessedThroughProperty("ListBox1")]
	private ListBox _ListBox1;

	[AccessedThroughProperty("TBImagen")]
	private TextBox _TBImagen;

	[AccessedThroughProperty("TBRuta")]
	private TextBox _TBRuta;

	[AccessedThroughProperty("TBOk")]
	private TextBox _TBOk;

	[AccessedThroughProperty("TBTipo")]
	private TextBox _TBTipo;

	private string[] petterns;

	private string[] sExtension;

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

	internal virtual TextBox TBTipo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBTipo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBTipo = value;
		}
	}

	public Ventana_Archivos()
	{
		Load += VentanaArchivos_Load;
		__ENCList.Add(new WeakReference(this));
		petterns = new string[1];
		sExtension = new string[1];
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
		this.TBNombre = new System.Windows.Forms.TextBox();
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this._TreeView1 = new System.Windows.Forms.TreeView();
		this._TreeView1.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.TreeView1_NodeMouseClick);
		this._ListBox1 = new System.Windows.Forms.ListBox();
		this._ListBox1.SelectedIndexChanged += new System.EventHandler(this.ListBox1_SelectedIndexChanged);
		this.TBImagen = new System.Windows.Forms.TextBox();
		this.TBRuta = new System.Windows.Forms.TextBox();
		this.TBOk = new System.Windows.Forms.TextBox();
		this.TBTipo = new System.Windows.Forms.TextBox();
		this.SuspendLayout();
		this.TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		System.Drawing.Point location = new System.Drawing.Point(38, 335);
		tBNombre.Location = location;
		this.TBNombre.MaxLength = 50;
		this.TBNombre.Name = "TBNombre";
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		System.Drawing.Size size = new System.Drawing.Size(303, 23);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 51;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(143, 369);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(93, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 49;
		this._BAceptar.Text = "Seleccionar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._TreeView1.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._TreeView1.HotTracking = true;
		System.Windows.Forms.TreeView treeView = this._TreeView1;
		location = new System.Drawing.Point(38, 12);
		treeView.Location = location;
		this._TreeView1.Name = "TreeView1";
		this._TreeView1.ShowPlusMinus = false;
		System.Windows.Forms.TreeView treeView2 = this._TreeView1;
		size = new System.Drawing.Size(303, 134);
		treeView2.Size = size;
		this._TreeView1.TabIndex = 45;
		this._ListBox1.FormattingEnabled = true;
		System.Windows.Forms.ListBox listBox = this._ListBox1;
		location = new System.Drawing.Point(38, 153);
		listBox.Location = location;
		this._ListBox1.Name = "ListBox1";
		System.Windows.Forms.ListBox listBox2 = this._ListBox1;
		size = new System.Drawing.Size(303, 173);
		listBox2.Size = size;
		this._ListBox1.TabIndex = 43;
		System.Windows.Forms.TextBox tBImagen = this.TBImagen;
		location = new System.Drawing.Point(242, 364);
		tBImagen.Location = location;
		this.TBImagen.Name = "TBImagen";
		System.Windows.Forms.TextBox tBImagen2 = this.TBImagen;
		size = new System.Drawing.Size(122, 21);
		tBImagen2.Size = size;
		this.TBImagen.TabIndex = 47;
		this.TBImagen.Visible = false;
		System.Windows.Forms.TextBox tBRuta = this.TBRuta;
		location = new System.Drawing.Point(45, 364);
		tBRuta.Location = location;
		this.TBRuta.Name = "TBRuta";
		System.Windows.Forms.TextBox tBRuta2 = this.TBRuta;
		size = new System.Drawing.Size(188, 21);
		tBRuta2.Size = size;
		this.TBRuta.TabIndex = 46;
		this.TBRuta.Visible = false;
		System.Windows.Forms.TextBox tBOk = this.TBOk;
		location = new System.Drawing.Point(8, 364);
		tBOk.Location = location;
		this.TBOk.Name = "TBOk";
		System.Windows.Forms.TextBox tBOk2 = this.TBOk;
		size = new System.Drawing.Size(31, 21);
		tBOk2.Size = size;
		this.TBOk.TabIndex = 48;
		this.TBOk.Visible = false;
		System.Windows.Forms.TextBox tBTipo = this.TBTipo;
		location = new System.Drawing.Point(8, 335);
		tBTipo.Location = location;
		this.TBTipo.Name = "TBTipo";
		System.Windows.Forms.TextBox tBTipo2 = this.TBTipo;
		size = new System.Drawing.Size(31, 21);
		tBTipo2.Size = size;
		this.TBTipo.TabIndex = 52;
		this.TBTipo.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(373, 401);
		this.ClientSize = size;
		this.Controls.Add(this.TBTipo);
		this.Controls.Add(this.TBNombre);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this._TreeView1);
		this.Controls.Add(this._ListBox1);
		this.Controls.Add(this.TBImagen);
		this.Controls.Add(this.TBRuta);
		this.Controls.Add(this.TBOk);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Archivos";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Archivos]";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void VentanaArchivos_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBTipo.Text, "", TextCompare: false) == 0)
		{
			petterns[0] = "*.xls";
			sExtension[0] = "*.xls";
		}
		if (Operators.CompareString(TBTipo.Text, "xls", TextCompare: false) == 0)
		{
			petterns[0] = "*.xls";
			sExtension[0] = "*.xls";
		}
		if (Operators.CompareString(TBTipo.Text, "lab", TextCompare: false) == 0)
		{
			petterns[0] = "*.lab";
			sExtension[0] = "*.lab";
		}
		if (Operators.CompareString(TBTipo.Text, "txt", TextCompare: false) == 0)
		{
			petterns[0] = "*.txt";
			sExtension[0] = "*.txt";
		}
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
				lbox.Items.Add(item.Substring(checked(item.LastIndexOf('\\') + 1)));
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
			listar_archivos(e.Node.Tag.ToString(), ListBox1);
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
}
