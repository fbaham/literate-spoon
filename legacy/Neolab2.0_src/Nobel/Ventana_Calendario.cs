using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_Calendario : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("MCal")]
	private MonthCalendar _MCal;

	[AccessedThroughProperty("TBFecha")]
	private TextBox _TBFecha;

	internal virtual MonthCalendar MCal
	{
		[DebuggerNonUserCode]
		get
		{
			return _MCal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_MCal != null)
			{
				_MCal.DateSelected -= MCal_DateSelected;
			}
			_MCal = value;
			if (_MCal != null)
			{
				_MCal.DateSelected += MCal_DateSelected;
			}
		}
	}

	internal virtual TextBox TBFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFecha = value;
		}
	}

	[DebuggerNonUserCode]
	public Ventana_Calendario()
	{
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
		this._MCal = new System.Windows.Forms.MonthCalendar();
		this._MCal.DateSelected += new System.Windows.Forms.DateRangeEventHandler(this.MCal_DateSelected);
		this.TBFecha = new System.Windows.Forms.TextBox();
		this.SuspendLayout();
		System.Windows.Forms.MonthCalendar mCal = this._MCal;
		System.Drawing.Point location = new System.Drawing.Point(39, 45);
		mCal.Location = location;
		this._MCal.Name = "MCal";
		this._MCal.TabIndex = 0;
		System.Windows.Forms.TextBox tBFecha = this.TBFecha;
		location = new System.Drawing.Point(122, 228);
		tBFecha.Location = location;
		this.TBFecha.Name = "TBFecha";
		System.Windows.Forms.TextBox tBFecha2 = this.TBFecha;
		System.Drawing.Size size = new System.Drawing.Size(75, 21);
		tBFecha2.Size = size;
		this.TBFecha.TabIndex = 1;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(331, 261);
		this.ClientSize = size;
		this.Controls.Add(this.TBFecha);
		this.Controls.Add(this._MCal);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Calendario";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Calendario";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void MCal_DateSelected(object sender, DateRangeEventArgs e)
	{
		TBFecha.Text = e.Start.ToShortDateString();
		Hide();
	}
}
