using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

namespace Nobel;

public class Class1
{
	private delegate void deleg_Valor(double x);

	private static ArrayList __ENCList = new ArrayList();

	private System.Threading.Timer tmr;

	[AccessedThroughProperty("mForm")]
	private Form _mForm;

	private bool mAccion;

	private int mIntervalo;

	private float mMaxTransparencia;

	protected virtual Form mForm
	{
		[DebuggerNonUserCode]
		get
		{
			return _mForm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_mForm != null)
			{
				_mForm.FormClosing -= mform_FormClosing;
				_mForm.Shown -= mForm_Shown;
				_mForm.Load -= mForm_Load;
			}
			_mForm = value;
			if (_mForm != null)
			{
				_mForm.FormClosing += mform_FormClosing;
				_mForm.Shown += mForm_Shown;
				_mForm.Load += mForm_Load;
			}
		}
	}

	[DebuggerNonUserCode]
	public Class1()
	{
		__ENCList.Add(new WeakReference(this));
	}

	private void Transparencia(double x)
	{
		switch (mAccion)
		{
		case true:
			if (mForm.Opacity >= (double)mMaxTransparencia)
			{
				tmr.Dispose();
			}
			else
			{
				mForm.Opacity += x;
			}
			break;
		case false:
			if (mForm.Opacity <= 0.0)
			{
				mForm.Close();
				tmr.Dispose();
			}
			else
			{
				mForm.Opacity -= x;
			}
			break;
		}
	}

	public void Comenzar(Form frm, float MaxTransparencia = 1f, int Intervalo = 50)
	{
		if (mForm == null)
		{
			mForm = frm;
			mForm.Opacity = 0.0;
			mMaxTransparencia = MaxTransparencia;
			mIntervalo = Intervalo;
		}
	}

	private void aplicar_Fade(bool Accion)
	{
		if (tmr != null)
		{
			tmr.Dispose();
			tmr = null;
		}
		mAccion = Accion;
		tmr = new System.Threading.Timer(TimerEvent, null, 0, mIntervalo);
	}

	private void TimerEvent(object o)
	{
		if (mForm.IsHandleCreated)
		{
			mForm.BeginInvoke(new deleg_Valor(Transparencia), 0.05);
		}
	}

	private void mForm_Load(object sender, EventArgs e)
	{
		mForm.Opacity = 0.0;
	}

	private void mForm_Shown(object sender, EventArgs e)
	{
		aplicar_Fade(Accion: true);
	}

	private void mform_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (mForm.Opacity != 0.0)
		{
			e.Cancel = true;
			aplicar_Fade(Accion: false);
		}
	}

	protected virtual void Finalize()
	{
		base.Finalize();
		if (mForm != null)
		{
			mForm = null;
		}
	}
}
