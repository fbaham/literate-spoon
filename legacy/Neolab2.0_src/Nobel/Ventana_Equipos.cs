using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_Equipos : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	[AccessedThroughProperty("BModificarI")]
	private Button _BModificarI;

	[AccessedThroughProperty("DGVEquipos")]
	private DataGridView _DGVEquipos;

	[AccessedThroughProperty("BCrearI")]
	private Button _BCrearI;

	[AccessedThroughProperty("BEliminarI")]
	private Button _BEliminarI;

	[AccessedThroughProperty("BCancelarI")]
	private Button _BCancelarI;

	[AccessedThroughProperty("BAceptarI")]
	private Button _BAceptarI;

	[AccessedThroughProperty("BCerrar")]
	private Button _BCerrar;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBSigla")]
	private TextBox _TBSigla;

	private string servidorlab;

	private string perfil;

	private string nombre;

	private bool proceso;

	private bool nuevo;

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
		}
	}

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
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

	internal virtual Button BModificarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarI != null)
			{
				_BModificarI.Click -= BModificarI_Click;
			}
			_BModificarI = value;
			if (_BModificarI != null)
			{
				_BModificarI.Click += BModificarI_Click;
			}
		}
	}

	internal virtual DataGridView DGVEquipos
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVEquipos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVEquipos != null)
			{
				_DGVEquipos.CurrentCellChanged -= DGVEquipos_CurrentCellChanged;
			}
			_DGVEquipos = value;
			if (_DGVEquipos != null)
			{
				_DGVEquipos.CurrentCellChanged += DGVEquipos_CurrentCellChanged;
			}
		}
	}

	internal virtual Button BCrearI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrearI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrearI != null)
			{
				_BCrearI.Click -= BCrearI_Click;
			}
			_BCrearI = value;
			if (_BCrearI != null)
			{
				_BCrearI.Click += BCrearI_Click;
			}
		}
	}

	internal virtual Button BEliminarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminarI != null)
			{
				_BEliminarI.Click -= BEliminarI_Click;
			}
			_BEliminarI = value;
			if (_BEliminarI != null)
			{
				_BEliminarI.Click += BEliminarI_Click;
			}
		}
	}

	internal virtual Button BCancelarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarI != null)
			{
				_BCancelarI.Click -= BCancelarI_Click;
			}
			_BCancelarI = value;
			if (_BCancelarI != null)
			{
				_BCancelarI.Click += BCancelarI_Click;
			}
		}
	}

	internal virtual Button BAceptarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarI != null)
			{
				_BAceptarI.Click -= BAceptarI_Click;
			}
			_BAceptarI = value;
			if (_BAceptarI != null)
			{
				_BAceptarI.Click += BAceptarI_Click;
			}
		}
	}

	internal virtual Button BCerrar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCerrar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCerrar != null)
			{
				_BCerrar.Click -= BCerrar_Click;
			}
			_BCerrar = value;
			if (_BCerrar != null)
			{
				_BCerrar.Click += BCerrar_Click;
			}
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

	internal virtual TextBox TBSigla
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSigla;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSigla = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_Equipos()
	{
		Load += DefinicionesCon_Load;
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
		this.Panel3 = new System.Windows.Forms.Panel();
		this.Label14 = new System.Windows.Forms.Label();
		this.TBNombre = new System.Windows.Forms.TextBox();
		this._BModificarI = new System.Windows.Forms.Button();
		this._BModificarI.Click += new System.EventHandler(this.BModificarI_Click);
		this._DGVEquipos = new System.Windows.Forms.DataGridView();
		this._DGVEquipos.CurrentCellChanged += new System.EventHandler(this.DGVEquipos_CurrentCellChanged);
		this._BCrearI = new System.Windows.Forms.Button();
		this._BCrearI.Click += new System.EventHandler(this.BCrearI_Click);
		this._BEliminarI = new System.Windows.Forms.Button();
		this._BEliminarI.Click += new System.EventHandler(this.BEliminarI_Click);
		this._BCancelarI = new System.Windows.Forms.Button();
		this._BCancelarI.Click += new System.EventHandler(this.BCancelarI_Click);
		this._BAceptarI = new System.Windows.Forms.Button();
		this._BAceptarI.Click += new System.EventHandler(this.BAceptarI_Click);
		this._BCerrar = new System.Windows.Forms.Button();
		this._BCerrar.Click += new System.EventHandler(this.BCerrar_Click);
		this.Label1 = new System.Windows.Forms.Label();
		this.TBSigla = new System.Windows.Forms.TextBox();
		this.Panel3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVEquipos).BeginInit();
		this.SuspendLayout();
		this.Panel3.BackColor = System.Drawing.Color.Transparent;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this.Label1);
		this.Panel3.Controls.Add(this.TBSigla);
		this.Panel3.Controls.Add(this.Label14);
		this.Panel3.Controls.Add(this.TBNombre);
		this.Panel3.Controls.Add(this._BModificarI);
		this.Panel3.Controls.Add(this._DGVEquipos);
		this.Panel3.Controls.Add(this._BCrearI);
		this.Panel3.Controls.Add(this._BEliminarI);
		this.Panel3.Controls.Add(this._BCancelarI);
		this.Panel3.Controls.Add(this._BAceptarI);
		System.Windows.Forms.Panel panel = this.Panel3;
		System.Drawing.Point location = new System.Drawing.Point(12, 12);
		panel.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel2 = this.Panel3;
		System.Drawing.Size size = new System.Drawing.Size(309, 239);
		panel2.Size = size;
		this.Panel3.TabIndex = 51;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label = this.Label14;
		location = new System.Drawing.Point(11, 13);
		label.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label2 = this.Label14;
		size = new System.Drawing.Size(52, 13);
		label2.Size = size;
		this.Label14.TabIndex = 67;
		this.Label14.Text = "Nombre";
		this.TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		location = new System.Drawing.Point(71, 9);
		tBNombre.Location = location;
		this.TBNombre.MaxLength = 50;
		this.TBNombre.Name = "TBNombre";
		this.TBNombre.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		size = new System.Drawing.Size(197, 23);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 66;
		System.Windows.Forms.Button bModificarI = this._BModificarI;
		location = new System.Drawing.Point(85, 205);
		bModificarI.Location = location;
		this._BModificarI.Name = "BModificarI";
		System.Windows.Forms.Button bModificarI2 = this._BModificarI;
		size = new System.Drawing.Size(67, 24);
		bModificarI2.Size = size;
		this._BModificarI.TabIndex = 61;
		this._BModificarI.Text = "Modificar";
		this._BModificarI.UseVisualStyleBackColor = true;
		this._DGVEquipos.AllowUserToAddRows = false;
		this._DGVEquipos.AllowUserToDeleteRows = false;
		this._DGVEquipos.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVEquipos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVEquipos = this._DGVEquipos;
		location = new System.Drawing.Point(32, 63);
		dGVEquipos.Location = location;
		this._DGVEquipos.Name = "DGVEquipos";
		this._DGVEquipos.ReadOnly = true;
		this._DGVEquipos.RowHeadersWidth = 24;
		System.Windows.Forms.DataGridView dGVEquipos2 = this._DGVEquipos;
		size = new System.Drawing.Size(243, 132);
		dGVEquipos2.Size = size;
		this._DGVEquipos.TabIndex = 59;
		System.Windows.Forms.Button bCrearI = this._BCrearI;
		location = new System.Drawing.Point(12, 205);
		bCrearI.Location = location;
		this._BCrearI.Name = "BCrearI";
		System.Windows.Forms.Button bCrearI2 = this._BCrearI;
		size = new System.Drawing.Size(67, 24);
		bCrearI2.Size = size;
		this._BCrearI.TabIndex = 58;
		this._BCrearI.Text = "Crear";
		this._BCrearI.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminarI = this._BEliminarI;
		location = new System.Drawing.Point(158, 205);
		bEliminarI.Location = location;
		this._BEliminarI.Name = "BEliminarI";
		System.Windows.Forms.Button bEliminarI2 = this._BEliminarI;
		size = new System.Drawing.Size(67, 24);
		bEliminarI2.Size = size;
		this._BEliminarI.TabIndex = 62;
		this._BEliminarI.Text = "Eliminar";
		this._BEliminarI.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarI = this._BCancelarI;
		location = new System.Drawing.Point(230, 205);
		bCancelarI.Location = location;
		this._BCancelarI.Name = "BCancelarI";
		System.Windows.Forms.Button bCancelarI2 = this._BCancelarI;
		size = new System.Drawing.Size(67, 24);
		bCancelarI2.Size = size;
		this._BCancelarI.TabIndex = 57;
		this._BCancelarI.Text = "Cancelar";
		this._BCancelarI.UseVisualStyleBackColor = true;
		this._BCancelarI.Visible = false;
		System.Windows.Forms.Button bAceptarI = this._BAceptarI;
		location = new System.Drawing.Point(158, 205);
		bAceptarI.Location = location;
		this._BAceptarI.Name = "BAceptarI";
		System.Windows.Forms.Button bAceptarI2 = this._BAceptarI;
		size = new System.Drawing.Size(67, 24);
		bAceptarI2.Size = size;
		this._BAceptarI.TabIndex = 56;
		this._BAceptarI.Text = "Aceptar";
		this._BAceptarI.UseVisualStyleBackColor = true;
		this._BAceptarI.Visible = false;
		System.Windows.Forms.Button bCerrar = this._BCerrar;
		location = new System.Drawing.Point(137, 257);
		bCerrar.Location = location;
		this._BCerrar.Name = "BCerrar";
		System.Windows.Forms.Button bCerrar2 = this._BCerrar;
		size = new System.Drawing.Size(67, 24);
		bCerrar2.Size = size;
		this._BCerrar.TabIndex = 59;
		this._BCerrar.Text = "Volver";
		this._BCerrar.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(29, 39);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(35, 13);
		label4.Size = size;
		this.Label1.TabIndex = 69;
		this.Label1.Text = "Sigla";
		this.TBSigla.BackColor = System.Drawing.SystemColors.Control;
		this.TBSigla.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSigla.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSigla = this.TBSigla;
		location = new System.Drawing.Point(71, 35);
		tBSigla.Location = location;
		this.TBSigla.MaxLength = 5;
		this.TBSigla.Name = "TBSigla";
		this.TBSigla.ReadOnly = true;
		System.Windows.Forms.TextBox tBSigla2 = this.TBSigla;
		size = new System.Drawing.Size(66, 23);
		tBSigla2.Size = size;
		this.TBSigla.TabIndex = 68;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(334, 285);
		this.ClientSize = size;
		this.Controls.Add(this._BCerrar);
		this.Controls.Add(this.Panel3);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Equipos";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Analizadores";
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVEquipos).EndInit();
		this.ResumeLayout(false);
	}

	private void DefinicionesCon_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		FijarColumnas();
		LeerEquipos();
	}

	private void BCrearI_Click(object sender, EventArgs e)
	{
		nombre = "";
		DesHabilitarBotonesI();
		proceso = true;
		LimpiarTextos();
		HabilitarTextosI();
		TBNombre.Focus();
	}

	private void BModificarI_Click(object sender, EventArgs e)
	{
		nombre = TBNombre.Text;
		DesHabilitarBotonesI();
		proceso = true;
		HabilitarTextosI();
		TBNombre.Focus();
	}

	private void BEliminarI_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar ", DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[0].Value), "?")), "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			proceso = true;
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("DELETE FROM analizadoresL WHERE nombre= '", DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[0].Value), "'"));
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerEquipos();
			proceso = false;
		}
	}

	private void BAceptarI_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBNombre.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("el Nombre no puede quedar en blanco", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBNombre.Focus();
			return;
		}
		string cmdText = ((Operators.CompareString(nombre, "", TextCompare: false) != 0) ? ("UPDATE analizadoresL SET nombre= '" + TBNombre.Text + "', sigla= '" + TBSigla.Text + "' WHERE nombre= '" + nombre + "'") : ("INSERT INTO analizadoresL (nombre, sigla) VALUES ('" + TBNombre.Text + "', '" + TBSigla.Text + "')"));
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		oleDbConnection.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		LeerEquipos();
		HabilitarBotonesI();
		DesHabilitarTextosI();
		proceso = false;
	}

	private void BCancelarI_Click(object sender, EventArgs e)
	{
		HabilitarBotonesI();
		DesHabilitarTextosI();
		proceso = false;
	}

	private void BCerrar_Click(object sender, EventArgs e)
	{
		Hide();
	}

	private void DGVEquipos_CurrentCellChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			TBNombre.Text = Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[0].Value);
			TBSigla.Text = Conversions.ToString(DGVEquipos.Rows[DGVEquipos.CurrentRow.Index].Cells[1].Value);
		}
	}

	public void FijarColumnas()
	{
		DataGridView dGVEquipos = DGVEquipos;
		dGVEquipos.Columns.Clear();
		dGVEquipos.Columns.Add("Nombre", "Nombre");
		dGVEquipos.Columns[0].Width = 150;
		dGVEquipos.Columns.Add("Sigla", "Sigla");
		dGVEquipos.Columns[1].Width = 50;
		dGVEquipos = null;
	}

	public void LeerEquipos()
	{
		DGVEquipos.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM analizadoresL ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVEquipos.Rows.Add(oleDbDataReader["nombre"].ToString(), oleDbDataReader["sigla"].ToString());
				}
			}
		}
	}

	private void DesHabilitarBotonesI()
	{
		BCrearI.Visible = false;
		BModificarI.Visible = false;
		BEliminarI.Visible = false;
		BAceptarI.Visible = true;
		BCancelarI.Visible = true;
	}

	private void HabilitarBotonesI()
	{
		BCrearI.Visible = true;
		BModificarI.Visible = true;
		BEliminarI.Visible = true;
		BAceptarI.Visible = false;
		BCancelarI.Visible = false;
	}

	private void DesHabilitarTextosI()
	{
		TBNombre.ReadOnly = true;
		TBSigla.ReadOnly = true;
	}

	private void HabilitarTextosI()
	{
		TBNombre.ReadOnly = false;
		TBSigla.ReadOnly = false;
	}

	public void LimpiarTextos()
	{
		TBNombre.Text = "";
		TBSigla.Text = "";
	}
}
