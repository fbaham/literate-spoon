#define DEBUG
using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_Rutas : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("TreeView1")]
	private TreeView _TreeView1;

	[AccessedThroughProperty("TBRuta")]
	private TextBox _TBRuta;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("TBOk")]
	private TextBox _TBOk;

	private string[] petterns;

	private string[] sExtension;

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

	public Ventana_Rutas()
	{
		Load += VentanaRutas_Load;
		__ENCList.Add(new WeakReference(this));
		petterns = new string[1] { "*.xls" };
		sExtension = new string[1] { "*.xls" };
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
		this._TreeView1 = new System.Windows.Forms.TreeView();
		this._TreeView1.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.TreeView1_NodeMouseClick);
		this.TBRuta = new System.Windows.Forms.TextBox();
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this.TBOk = new System.Windows.Forms.TextBox();
		this.SuspendLayout();
		this._TreeView1.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._TreeView1.HotTracking = true;
		System.Windows.Forms.TreeView treeView = this._TreeView1;
		System.Drawing.Point location = new System.Drawing.Point(12, 7);
		treeView.Location = location;
		this._TreeView1.Name = "TreeView1";
		this._TreeView1.ShowPlusMinus = false;
		System.Windows.Forms.TreeView treeView2 = this._TreeView1;
		System.Drawing.Size size = new System.Drawing.Size(303, 160);
		treeView2.Size = size;
		this._TreeView1.TabIndex = 46;
		this.TBRuta.BackColor = System.Drawing.SystemColors.Control;
		this.TBRuta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBRuta.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBRuta = this.TBRuta;
		location = new System.Drawing.Point(12, 171);
		tBRuta.Location = location;
		this.TBRuta.MaxLength = 50;
		this.TBRuta.Name = "TBRuta";
		System.Windows.Forms.TextBox tBRuta2 = this.TBRuta;
		size = new System.Drawing.Size(303, 23);
		tBRuta2.Size = size;
		this.TBRuta.TabIndex = 53;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(117, 198);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(93, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 52;
		this._BAceptar.Text = "Seleccionar";
		this._BAceptar.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox tBOk = this.TBOk;
		location = new System.Drawing.Point(12, 201);
		tBOk.Location = location;
		this.TBOk.Name = "TBOk";
		System.Windows.Forms.TextBox tBOk2 = this.TBOk;
		size = new System.Drawing.Size(31, 21);
		tBOk2.Size = size;
		this.TBOk.TabIndex = 54;
		this.TBOk.Visible = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(331, 230);
		this.ClientSize = size;
		this.Controls.Add(this.TBOk);
		this.Controls.Add(this.TBRuta);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this._TreeView1);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Rutas";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Ruta de Archivos";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void VentanaRutas_Load(object sender, EventArgs e)
	{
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

	private void TreeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
	{
		if (Operators.CompareString(e.Node.Tag.ToString(), TreeView1.Tag.ToString(), TextCompare: false) != 0)
		{
			Cargar_treeview(e.Node);
			TBRuta.Text = e.Node.Tag.ToString();
		}
		if (!e.Node.IsExpanded)
		{
			e.Node.Expand();
		}
		TreeView1.Tag = e.Node.Tag.ToString();
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		TBOk.Text = "ok";
		Hide();
	}
}
