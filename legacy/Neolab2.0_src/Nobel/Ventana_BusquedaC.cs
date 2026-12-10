using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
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
public class Ventana_BusquedaC : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("DGVPacientes")]
	private DataGridView _DGVPacientes;

	[AccessedThroughProperty("TBNombreS")]
	private TextBox _TBNombreS;

	[AccessedThroughProperty("TBId")]
	private TextBox _TBId;

	[AccessedThroughProperty("TBOk")]
	private TextBox _TBOk;

	[AccessedThroughProperty("TBCedula")]
	private TextBox _TBCedula;

	[AccessedThroughProperty("TBCedulaS")]
	private TextBox _TBCedulaS;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("DGVRuts")]
	private DataGridView _DGVRuts;

	private string servidorlab;

	private string perfil;

	private bool proceso;

	private BindingSource BindingSourceSel;

	internal virtual DataGridView DGVPacientes
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVPacientes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVPacientes != null)
			{
				_DGVPacientes.CellContentClick -= DGVPacientes_CellContentClick;
			}
			_DGVPacientes = value;
			if (_DGVPacientes != null)
			{
				_DGVPacientes.CellContentClick += DGVPacientes_CellContentClick;
			}
		}
	}

	internal virtual TextBox TBNombreS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombreS = value;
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

	internal virtual TextBox TBCedulaS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCedulaS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCedulaS = value;
		}
	}

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
		}
	}

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
		}
	}

	internal virtual DataGridView DGVRuts
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVRuts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVRuts != null)
			{
				_DGVRuts.CellContentClick -= DGVRuts_CellContentClick;
			}
			_DGVRuts = value;
			if (_DGVRuts != null)
			{
				_DGVRuts.CellContentClick += DGVRuts_CellContentClick;
			}
		}
	}

	public Ventana_BusquedaC()
	{
		Load += VentanaBusquedaC_Load;
		Activated += Ventana_Busqueda_Activated;
		__ENCList.Add(new WeakReference(this));
		BindingSourceSel = new BindingSource();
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
		this._DGVPacientes = new System.Windows.Forms.DataGridView();
		this._DGVPacientes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVPacientes_CellContentClick);
		this.TBNombreS = new System.Windows.Forms.TextBox();
		this.TBId = new System.Windows.Forms.TextBox();
		this.TBOk = new System.Windows.Forms.TextBox();
		this.TBCedula = new System.Windows.Forms.TextBox();
		this.TBCedulaS = new System.Windows.Forms.TextBox();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this._DGVRuts = new System.Windows.Forms.DataGridView();
		this._DGVRuts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVRuts_CellContentClick);
		((System.ComponentModel.ISupportInitialize)this._DGVPacientes).BeginInit();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.TabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVRuts).BeginInit();
		this.SuspendLayout();
		this._DGVPacientes.AllowUserToAddRows = false;
		this._DGVPacientes.AllowUserToDeleteRows = false;
		this._DGVPacientes.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVPacientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVPacientes = this._DGVPacientes;
		System.Drawing.Point location = new System.Drawing.Point(11, 20);
		dGVPacientes.Location = location;
		this._DGVPacientes.Name = "DGVPacientes";
		this._DGVPacientes.ReadOnly = true;
		this._DGVPacientes.RowHeadersVisible = false;
		this._DGVPacientes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVPacientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVPacientes2 = this._DGVPacientes;
		System.Drawing.Size size = new System.Drawing.Size(499, 199);
		dGVPacientes2.Size = size;
		this._DGVPacientes.TabIndex = 53;
		System.Windows.Forms.TextBox tBNombreS = this.TBNombreS;
		location = new System.Drawing.Point(107, 305);
		tBNombreS.Location = location;
		this.TBNombreS.Name = "TBNombreS";
		System.Windows.Forms.TextBox tBNombreS2 = this.TBNombreS;
		size = new System.Drawing.Size(116, 21);
		tBNombreS2.Size = size;
		this.TBNombreS.TabIndex = 60;
		this.TBNombreS.Visible = false;
		System.Windows.Forms.TextBox tBId = this.TBId;
		location = new System.Drawing.Point(24, 305);
		tBId.Location = location;
		this.TBId.Name = "TBId";
		System.Windows.Forms.TextBox tBId2 = this.TBId;
		size = new System.Drawing.Size(67, 21);
		tBId2.Size = size;
		this.TBId.TabIndex = 59;
		this.TBId.Visible = false;
		System.Windows.Forms.TextBox tBOk = this.TBOk;
		location = new System.Drawing.Point(494, 305);
		tBOk.Location = location;
		this.TBOk.Name = "TBOk";
		System.Windows.Forms.TextBox tBOk2 = this.TBOk;
		size = new System.Drawing.Size(38, 21);
		tBOk2.Size = size;
		this.TBOk.TabIndex = 58;
		this.TBOk.Visible = false;
		this.TBCedula.BackColor = System.Drawing.SystemColors.Control;
		this.TBCedula.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCedula.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCedula = this.TBCedula;
		location = new System.Drawing.Point(224, 12);
		tBCedula.Location = location;
		this.TBCedula.MaxLength = 50;
		this.TBCedula.Name = "TBCedula";
		this.TBCedula.ReadOnly = true;
		System.Windows.Forms.TextBox tBCedula2 = this.TBCedula;
		size = new System.Drawing.Size(131, 23);
		tBCedula2.Size = size;
		this.TBCedula.TabIndex = 61;
		System.Windows.Forms.TextBox tBCedulaS = this.TBCedulaS;
		location = new System.Drawing.Point(230, 305);
		tBCedulaS.Location = location;
		this.TBCedulaS.Name = "TBCedulaS";
		System.Windows.Forms.TextBox tBCedulaS2 = this.TBCedulaS;
		size = new System.Drawing.Size(116, 21);
		tBCedulaS2.Size = size;
		this.TBCedulaS.TabIndex = 62;
		this.TBCedulaS.Visible = false;
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(18, 41);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(528, 262);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 63;
		this.TabPage1.Controls.Add(this._DGVPacientes);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(520, 236);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Pacientes";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.TabPage2.Controls.Add(this._DGVRuts);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(520, 236);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Válidos";
		this.TabPage2.UseVisualStyleBackColor = true;
		this._DGVRuts.AllowUserToAddRows = false;
		this._DGVRuts.AllowUserToDeleteRows = false;
		this._DGVRuts.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVRuts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVRuts = this._DGVRuts;
		location = new System.Drawing.Point(156, 19);
		dGVRuts.Location = location;
		this._DGVRuts.Name = "DGVRuts";
		this._DGVRuts.ReadOnly = true;
		this._DGVRuts.RowHeadersVisible = false;
		this._DGVRuts.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVRuts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVRuts2 = this._DGVRuts;
		size = new System.Drawing.Size(223, 199);
		dGVRuts2.Size = size;
		this._DGVRuts.TabIndex = 54;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(564, 330);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.Controls.Add(this.TBCedulaS);
		this.Controls.Add(this.TBCedula);
		this.Controls.Add(this.TBNombreS);
		this.Controls.Add(this.TBId);
		this.Controls.Add(this.TBOk);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_BusquedaC";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Búsqueda por Cédula";
		((System.ComponentModel.ISupportInitialize)this._DGVPacientes).EndInit();
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._DGVRuts).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void VentanaBusquedaC_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		FijarColumnas();
		proceso = false;
		DGVPacientes.Focus();
	}

	private void Ventana_Busqueda_Activated(object sender, EventArgs e)
	{
		BuscarPacientes();
		DGVPacientes.Focus();
	}

	public void FijarColumnas()
	{
		DGVRuts.Columns.Clear();
		DGVRuts.Columns.Add("rut", "rut");
		DGVRuts.Columns[0].Width = 125;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "Seleccionar";
		dataGridViewButtonColumn.HeaderText = "";
		DGVRuts.Columns.Add(dataGridViewButtonColumn);
		DGVRuts.Columns[1].Width = 80;
		DGVRuts.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
	}

	public void CompletarColumnas()
	{
		DGVPacientes.Columns[0].Width = 100;
		DGVPacientes.Columns[1].Width = 298;
		DGVPacientes.Columns[2].Visible = false;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "Seleccionar";
		dataGridViewButtonColumn.HeaderText = "";
		DGVPacientes.Columns.Add(dataGridViewButtonColumn);
		DGVPacientes.Columns[3].Width = 80;
		DGVPacientes.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		DGVPacientes.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
	}

	public void BuscarPacientes()
	{
		string text = TBCedula.Text;
		int[] array = new int[13];
		string sDest = text;
		string text2 = "";
		int num = 0;
		int length = text.Length;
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
				if ((Operators.CompareString(Strings.Mid(text, num2, 1), "?", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(text, num2, 1), "*", TextCompare: false) == 0))
				{
					array[num] = num2;
					num++;
				}
				num2++;
			}
			DGVRuts.Rows.Clear();
			switch (num)
			{
			case 1:
			{
				int num75 = 0;
				while (!((num75 == 10) & (array[0] != 12)))
				{
					if (num75 == 10)
					{
						StringType.MidStmtStr(ref sDest, array[0], 1, "K");
					}
					else
					{
						StringType.MidStmtStr(ref sDest, array[0], 1, num75.ToString());
					}
					if (Operators.CompareString(Class4.DigitoVerificador(sDest), Strings.Mid(sDest, 12, 1), TextCompare: false) == 0)
					{
						text2 = text2 + "cedula= '" + sDest + "' OR ";
						DGVRuts.Rows.Add(sDest, "Seleccionar");
					}
					num75++;
					int num76 = num75;
					int num4 = 10;
					if (num76 > num4)
					{
						break;
					}
				}
				break;
			}
			case 2:
			{
				int num43 = 0;
				int num46;
				int num4;
				do
				{
					StringType.MidStmtStr(ref sDest, array[0], 1, num43.ToString());
					int num44 = 0;
					while (!((num44 == 10) & (array[1] != 12)))
					{
						if (num44 == 10)
						{
							StringType.MidStmtStr(ref sDest, array[1], 1, "K");
						}
						else
						{
							StringType.MidStmtStr(ref sDest, array[1], 1, num44.ToString());
						}
						if (Operators.CompareString(Class4.DigitoVerificador(sDest), Strings.Mid(sDest, 12, 1), TextCompare: false) == 0)
						{
							text2 = text2 + "cedula= '" + sDest + "' OR ";
							DGVRuts.Rows.Add(sDest, "Seleccionar");
						}
						num44++;
						int num45 = num44;
						num4 = 10;
						if (num45 > num4)
						{
							break;
						}
					}
					num43++;
					num46 = num43;
					num4 = 9;
				}
				while (num46 <= num4);
				break;
			}
			case 3:
			{
				int num59 = 0;
				int num64;
				int num4;
				do
				{
					StringType.MidStmtStr(ref sDest, array[0], 1, num59.ToString());
					int num60 = 0;
					int num63;
					do
					{
						StringType.MidStmtStr(ref sDest, array[1], 1, num60.ToString());
						int num61 = 0;
						while (!((num61 == 10) & (array[2] != 12)))
						{
							if (num61 == 10)
							{
								StringType.MidStmtStr(ref sDest, array[2], 1, "K");
							}
							else
							{
								StringType.MidStmtStr(ref sDest, array[2], 1, num61.ToString());
							}
							if (Operators.CompareString(Class4.DigitoVerificador(sDest), Strings.Mid(sDest, 12, 1), TextCompare: false) == 0)
							{
								text2 = text2 + "cedula= '" + sDest + "' OR ";
								DGVRuts.Rows.Add(sDest, "Seleccionar");
							}
							num61++;
							int num62 = num61;
							num4 = 10;
							if (num62 > num4)
							{
								break;
							}
						}
						num60++;
						num63 = num60;
						num4 = 9;
					}
					while (num63 <= num4);
					num59++;
					num64 = num59;
					num4 = 9;
				}
				while (num64 <= num4);
				break;
			}
			case 4:
			{
				int num21 = 0;
				int num28;
				int num4;
				do
				{
					StringType.MidStmtStr(ref sDest, array[0], 1, num21.ToString());
					int num22 = 0;
					int num27;
					do
					{
						StringType.MidStmtStr(ref sDest, array[1], 1, num22.ToString());
						int num23 = 0;
						int num26;
						do
						{
							StringType.MidStmtStr(ref sDest, array[2], 1, num23.ToString());
							int num24 = 0;
							while (!((num24 == 10) & (array[3] != 12)))
							{
								if (num24 == 10)
								{
									StringType.MidStmtStr(ref sDest, array[3], 1, "K");
								}
								else
								{
									StringType.MidStmtStr(ref sDest, array[3], 1, num24.ToString());
								}
								if (Operators.CompareString(Class4.DigitoVerificador(sDest), Strings.Mid(sDest, 12, 1), TextCompare: false) == 0)
								{
									text2 = text2 + "cedula= '" + sDest + "' OR ";
									DGVRuts.Rows.Add(sDest, "Seleccionar");
								}
								num24++;
								int num25 = num24;
								num4 = 10;
								if (num25 > num4)
								{
									break;
								}
							}
							num23++;
							num26 = num23;
							num4 = 9;
						}
						while (num26 <= num4);
						num22++;
						num27 = num22;
						num4 = 9;
					}
					while (num27 <= num4);
					num21++;
					num28 = num21;
					num4 = 9;
				}
				while (num28 <= num4);
				break;
			}
			case 5:
			{
				int num65 = 0;
				int num74;
				int num4;
				do
				{
					StringType.MidStmtStr(ref sDest, array[0], 1, num65.ToString());
					int num66 = 0;
					int num73;
					do
					{
						StringType.MidStmtStr(ref sDest, array[1], 1, num66.ToString());
						int num67 = 0;
						int num72;
						do
						{
							StringType.MidStmtStr(ref sDest, array[2], 1, num67.ToString());
							int num68 = 0;
							int num71;
							do
							{
								StringType.MidStmtStr(ref sDest, array[3], 1, num68.ToString());
								int num69 = 0;
								while (!((num69 == 10) & (array[4] != 12)))
								{
									if (num69 == 10)
									{
										StringType.MidStmtStr(ref sDest, array[4], 1, "K");
									}
									else
									{
										StringType.MidStmtStr(ref sDest, array[4], 1, num69.ToString());
									}
									if (Operators.CompareString(Class4.DigitoVerificador(sDest), Strings.Mid(sDest, 12, 1), TextCompare: false) == 0)
									{
										text2 = text2 + "cedula= '" + sDest + "' OR ";
										DGVRuts.Rows.Add(sDest, "Seleccionar");
									}
									num69++;
									int num70 = num69;
									num4 = 10;
									if (num70 > num4)
									{
										break;
									}
								}
								num68++;
								num71 = num68;
								num4 = 9;
							}
							while (num71 <= num4);
							num67++;
							num72 = num67;
							num4 = 9;
						}
						while (num72 <= num4);
						num66++;
						num73 = num66;
						num4 = 9;
					}
					while (num73 <= num4);
					num65++;
					num74 = num65;
					num4 = 9;
				}
				while (num74 <= num4);
				break;
			}
			case 6:
			{
				int num47 = 0;
				int num58;
				int num4;
				do
				{
					StringType.MidStmtStr(ref sDest, array[0], 1, num47.ToString());
					int num48 = 0;
					int num57;
					do
					{
						StringType.MidStmtStr(ref sDest, array[1], 1, num48.ToString());
						int num49 = 0;
						int num56;
						do
						{
							StringType.MidStmtStr(ref sDest, array[2], 1, num49.ToString());
							int num50 = 0;
							int num55;
							do
							{
								StringType.MidStmtStr(ref sDest, array[3], 1, num50.ToString());
								int num51 = 0;
								int num54;
								do
								{
									StringType.MidStmtStr(ref sDest, array[4], 1, num51.ToString());
									int num52 = 0;
									while (!((num52 == 10) & (array[5] != 12)))
									{
										if (num52 == 10)
										{
											StringType.MidStmtStr(ref sDest, array[5], 1, "K");
										}
										else
										{
											StringType.MidStmtStr(ref sDest, array[5], 1, num52.ToString());
										}
										if (Operators.CompareString(Class4.DigitoVerificador(sDest), Strings.Mid(sDest, 12, 1), TextCompare: false) == 0)
										{
											text2 = text2 + "cedula= '" + sDest + "' OR ";
											DGVRuts.Rows.Add(sDest, "Seleccionar");
										}
										num52++;
										int num53 = num52;
										num4 = 10;
										if (num53 > num4)
										{
											break;
										}
									}
									num51++;
									num54 = num51;
									num4 = 9;
								}
								while (num54 <= num4);
								num50++;
								num55 = num50;
								num4 = 9;
							}
							while (num55 <= num4);
							num49++;
							num56 = num49;
							num4 = 9;
						}
						while (num56 <= num4);
						num48++;
						num57 = num48;
						num4 = 9;
					}
					while (num57 <= num4);
					num47++;
					num58 = num47;
					num4 = 9;
				}
				while (num58 <= num4);
				break;
			}
			case 7:
			{
				int num29 = 0;
				int num42;
				int num4;
				do
				{
					StringType.MidStmtStr(ref sDest, array[0], 1, num29.ToString());
					int num30 = 0;
					int num41;
					do
					{
						StringType.MidStmtStr(ref sDest, array[1], 1, num30.ToString());
						int num31 = 0;
						int num40;
						do
						{
							StringType.MidStmtStr(ref sDest, array[2], 1, num31.ToString());
							int num32 = 0;
							int num39;
							do
							{
								StringType.MidStmtStr(ref sDest, array[3], 1, num32.ToString());
								int num33 = 0;
								int num38;
								do
								{
									StringType.MidStmtStr(ref sDest, array[4], 1, num33.ToString());
									int num34 = 0;
									int num37;
									do
									{
										StringType.MidStmtStr(ref sDest, array[5], 1, num34.ToString());
										int num35 = 0;
										while (!((num35 == 10) & (array[6] != 12)))
										{
											if (num35 == 10)
											{
												StringType.MidStmtStr(ref sDest, array[6], 1, "K");
											}
											else
											{
												StringType.MidStmtStr(ref sDest, array[6], 1, num35.ToString());
											}
											if (Operators.CompareString(Class4.DigitoVerificador(sDest), Strings.Mid(sDest, 12, 1), TextCompare: false) == 0)
											{
												text2 = text2 + "cedula= '" + sDest + "' OR ";
												DGVRuts.Rows.Add(sDest, "Seleccionar");
											}
											num35++;
											int num36 = num35;
											num4 = 10;
											if (num36 > num4)
											{
												break;
											}
										}
										num34++;
										num37 = num34;
										num4 = 9;
									}
									while (num37 <= num4);
									num33++;
									num38 = num33;
									num4 = 9;
								}
								while (num38 <= num4);
								num32++;
								num39 = num32;
								num4 = 9;
							}
							while (num39 <= num4);
							num31++;
							num40 = num31;
							num4 = 9;
						}
						while (num40 <= num4);
						num30++;
						num41 = num30;
						num4 = 9;
					}
					while (num41 <= num4);
					num29++;
					num42 = num29;
					num4 = 9;
				}
				while (num42 <= num4);
				break;
			}
			case 8:
			{
				int num5 = 0;
				int num20;
				int num4;
				do
				{
					StringType.MidStmtStr(ref sDest, array[0], 1, num5.ToString());
					int num6 = 0;
					int num19;
					do
					{
						StringType.MidStmtStr(ref sDest, array[1], 1, num6.ToString());
						int num7 = 0;
						int num18;
						do
						{
							StringType.MidStmtStr(ref sDest, array[2], 1, num7.ToString());
							int num8 = 0;
							int num17;
							do
							{
								StringType.MidStmtStr(ref sDest, array[3], 1, num8.ToString());
								int num9 = 0;
								int num16;
								do
								{
									StringType.MidStmtStr(ref sDest, array[4], 1, num9.ToString());
									int num10 = 0;
									int num15;
									do
									{
										StringType.MidStmtStr(ref sDest, array[5], 1, num10.ToString());
										int num11 = 0;
										int num14;
										do
										{
											StringType.MidStmtStr(ref sDest, array[6], 1, num11.ToString());
											int num12 = 0;
											while (!((num12 == 10) & (array[7] != 12)))
											{
												if (num12 == 10)
												{
													StringType.MidStmtStr(ref sDest, array[7], 1, "K");
												}
												else
												{
													StringType.MidStmtStr(ref sDest, array[7], 1, num12.ToString());
												}
												if (Operators.CompareString(Class4.DigitoVerificador(sDest), Strings.Mid(sDest, 12, 1), TextCompare: false) == 0)
												{
													text2 = text2 + "cedula= '" + sDest + "' OR ";
													DGVRuts.Rows.Add(sDest, "Seleccionar");
												}
												num12++;
												int num13 = num12;
												num4 = 10;
												if (num13 > num4)
												{
													break;
												}
											}
											num11++;
											num14 = num11;
											num4 = 9;
										}
										while (num14 <= num4);
										num10++;
										num15 = num10;
										num4 = 9;
									}
									while (num15 <= num4);
									num9++;
									num16 = num9;
									num4 = 9;
								}
								while (num16 <= num4);
								num8++;
								num17 = num8;
								num4 = 9;
							}
							while (num17 <= num4);
							num7++;
							num18 = num7;
							num4 = 9;
						}
						while (num18 <= num4);
						num6++;
						num19 = num6;
						num4 = 9;
					}
					while (num19 <= num4);
					num5++;
					num20 = num5;
					num4 = 9;
				}
				while (num20 <= num4);
				break;
			}
			}
			if (text2.Length <= 4)
			{
				return;
			}
			text2 = Strings.Left(text2, text2.Length - 3);
			string selectCommandText = "SELECT cedula, nombre, id FROM pacientesL WHERE " + text2 + " ORDER BY cedula";
			using OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(selectCommandText, oleDbConnection);
			DataTable dataTable = new DataTable();
			oleDbDataAdapter.Fill(dataTable);
			BindingSourceSel.DataSource = dataTable;
			DGVPacientes.Columns.Clear();
			DGVPacientes.DataSource = RuntimeHelpers.GetObjectValue(BindingSourceSel.DataSource);
			CompletarColumnas();
			int num77 = DGVPacientes.Rows.Count - 1;
			int num78 = 0;
			while (true)
			{
				int num79 = num78;
				int num4 = num77;
				if (num79 <= num4)
				{
					DGVPacientes.Rows[num78].Cells[3].Value = "Seleccionar";
					num78++;
					continue;
				}
				break;
			}
		}
	}

	private void DGVPacientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 3)
		{
			TBId.Text = Conversions.ToString(DGVPacientes.Rows[DGVPacientes.CurrentRow.Index].Cells[2].Value);
			TBNombreS.Text = Conversions.ToString(DGVPacientes.Rows[DGVPacientes.CurrentRow.Index].Cells[1].Value);
			if (Versioned.IsNumeric(TBId.Text))
			{
				TBOk.Text = "ok";
			}
			TBCedulaS.Text = Conversions.ToString(DGVPacientes.Rows[DGVPacientes.CurrentRow.Index].Cells[0].Value);
			Hide();
		}
	}

	private void DGVRuts_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 1)
		{
			TBId.Text = "";
			TBNombreS.Text = "";
			if (Versioned.IsNumeric(TBId.Text))
			{
				TBOk.Text = "ok";
			}
			TBCedulaS.Text = Conversions.ToString(DGVRuts.Rows[DGVRuts.CurrentRow.Index].Cells[0].Value);
			Hide();
		}
	}
}
