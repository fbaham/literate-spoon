using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Nobel;

[DesignerGenerated]
public class impresion : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("ptdconfiguracion")]
	private PrintDialog _ptdconfiguracion;

	[AccessedThroughProperty("ptddocumento")]
	private PrintDocument _ptddocumento;

	[AccessedThroughProperty("ppdvista")]
	private PrintPreviewControl _ppdvista;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	private string stringToPrint;

	internal virtual PrintDialog ptdconfiguracion
	{
		[DebuggerNonUserCode]
		get
		{
			return _ptdconfiguracion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ptdconfiguracion = value;
		}
	}

	internal virtual PrintDocument ptddocumento
	{
		[DebuggerNonUserCode]
		get
		{
			return _ptddocumento;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_ptddocumento != null)
			{
				_ptddocumento.PrintPage -= PrintDocument1_PrintPage;
			}
			_ptddocumento = value;
			if (_ptddocumento != null)
			{
				_ptddocumento.PrintPage += PrintDocument1_PrintPage;
			}
		}
	}

	internal virtual PrintPreviewControl ppdvista
	{
		[DebuggerNonUserCode]
		get
		{
			return _ppdvista;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ppdvista = value;
		}
	}

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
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

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button2 != null)
			{
				_Button2.Click -= Button2_Click;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				_Button2.Click += Button2_Click;
			}
		}
	}

	internal virtual Button Button3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button3 != null)
			{
				_Button3.Click -= Button3_Click;
			}
			_Button3 = value;
			if (_Button3 != null)
			{
				_Button3.Click += Button3_Click;
			}
		}
	}

	internal virtual Button Button4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button4 != null)
			{
				_Button4.Click -= btnImprimirSimple_Click;
			}
			_Button4 = value;
			if (_Button4 != null)
			{
				_Button4.Click += btnImprimirSimple_Click;
			}
		}
	}

	[DebuggerNonUserCode]
	public impresion()
	{
		Load += frmDesCaratula_Load;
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
		this.ptdconfiguracion = new System.Windows.Forms.PrintDialog();
		this._ptddocumento = new System.Drawing.Printing.PrintDocument();
		this._ptddocumento.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.PrintDocument1_PrintPage);
		this.ppdvista = new System.Windows.Forms.PrintPreviewControl();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this._Button1 = new System.Windows.Forms.Button();
		this._Button1.Click += new System.EventHandler(this.Button1_Click);
		this._Button2 = new System.Windows.Forms.Button();
		this._Button2.Click += new System.EventHandler(this.Button2_Click);
		this._Button3 = new System.Windows.Forms.Button();
		this._Button3.Click += new System.EventHandler(this.Button3_Click);
		this._Button4 = new System.Windows.Forms.Button();
		this._Button4.Click += new System.EventHandler(this.btnImprimirSimple_Click);
		this.SuspendLayout();
		this.ptdconfiguracion.UseEXDialog = true;
		System.Windows.Forms.PrintPreviewControl printPreviewControl = this.ppdvista;
		System.Drawing.Point location = new System.Drawing.Point(72, 12);
		printPreviewControl.Location = location;
		this.ppdvista.Name = "ppdvista";
		System.Windows.Forms.PrintPreviewControl printPreviewControl2 = this.ppdvista;
		System.Drawing.Size size = new System.Drawing.Size(100, 100);
		printPreviewControl2.Size = size;
		this.ppdvista.TabIndex = 0;
		System.Windows.Forms.TextBox textBox = this.TextBox1;
		location = new System.Drawing.Point(72, 133);
		textBox.Location = location;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox2 = this.TextBox1;
		size = new System.Drawing.Size(130, 20);
		textBox2.Size = size;
		this.TextBox1.TabIndex = 1;
		System.Windows.Forms.Button button = this._Button1;
		location = new System.Drawing.Point(50, 175);
		button.Location = location;
		this._Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this._Button1;
		size = new System.Drawing.Size(72, 19);
		button2.Size = size;
		this._Button1.TabIndex = 2;
		this._Button1.Text = "Button1";
		this._Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this._Button2;
		location = new System.Drawing.Point(50, 200);
		button3.Location = location;
		this._Button2.Name = "Button2";
		System.Windows.Forms.Button button4 = this._Button2;
		size = new System.Drawing.Size(72, 19);
		button4.Size = size;
		this._Button2.TabIndex = 3;
		this._Button2.Text = "Button2";
		this._Button2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this._Button3;
		location = new System.Drawing.Point(50, 225);
		button5.Location = location;
		this._Button3.Name = "Button3";
		System.Windows.Forms.Button button6 = this._Button3;
		size = new System.Drawing.Size(72, 19);
		button6.Size = size;
		this._Button3.TabIndex = 4;
		this._Button3.Text = "Button3";
		this._Button3.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this._Button4;
		location = new System.Drawing.Point(188, 175);
		button7.Location = location;
		this._Button4.Name = "Button4";
		System.Windows.Forms.Button button8 = this._Button4;
		size = new System.Drawing.Size(72, 19);
		button8.Size = size;
		this._Button4.TabIndex = 5;
		this._Button4.Text = "Button4";
		this._Button4.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(291, 262);
		this.ClientSize = size;
		this.Controls.Add(this._Button4);
		this.Controls.Add(this._Button3);
		this.Controls.Add(this._Button2);
		this.Controls.Add(this._Button1);
		this.Controls.Add(this.TextBox1);
		this.Controls.Add(this.ppdvista);
		this.Name = "impresion";
		this.Text = "impresion";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmDesCaratula_Load(object sender, EventArgs e)
	{
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		if (ptdconfiguracion.ShowDialog() == DialogResult.OK)
		{
			ptddocumento.PrinterSettings = ptdconfiguracion.PrinterSettings;
			ptddocumento.Print();
		}
	}

	private void PrintDocument1_PrintPage(object sender, PrintPageEventArgs e)
	{
		e.Graphics.DrawString(TextBox1.Text, new Font("Verdana", 18f, FontStyle.Bold), Brushes.Black, 10f, 10f);
		int num = 1;
		checked
		{
			int num2;
			int num3;
			do
			{
				e.Graphics.DrawString("Ejemplo de linea: " + Conversions.ToString(num), new Font("Tahoma", 10f, FontStyle.Bold), Brushes.Black, 10f, 20 + num * 30);
				num++;
				num2 = num;
				num3 = 10;
			}
			while (num2 <= num3);
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		ReadFile();
		ptddocumento.Print();
	}

	private void ReadFile()
	{
		string text = "etiquetas.txt";
		string text2 = "c:\\nobel1.0\\";
		ptddocumento.DocumentName = text;
		FileStream fileStream = new FileStream(text2 + text, FileMode.Open);
		try
		{
			StreamReader streamReader = new StreamReader(fileStream);
			try
			{
				stringToPrint = streamReader.ReadToEnd();
			}
			finally
			{
				streamReader.Dispose();
			}
		}
		finally
		{
			fileStream.Dispose();
		}
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		ppdvista.Document = ptddocumento;
	}

	private void btnImprimirSimple_Click(object sender, EventArgs e)
	{
		PrintDocument printDocument = new PrintDocument();
		printDocument.PrintPage += print_PrintPage;
		printDocument.Print();
	}

	private void print_PrintPage(object sender, PrintPageEventArgs e)
	{
		float num = e.MarginBounds.Left;
		Font font = new Font("Arial", 24f, FontStyle.Bold);
		float num2 = font.GetHeight(e.Graphics);
		e.Graphics.DrawString("N\n", font, Brushes.Black, num, num2);
		e.Graphics.DrawString("A50,20,0,1,2,1,N,\"LABEL CODE\"\n", font, Brushes.Black, num, num2);
		e.Graphics.DrawString("P\n", font, Brushes.Black, num, num2);
		e.HasMorePages = false;
	}
}
