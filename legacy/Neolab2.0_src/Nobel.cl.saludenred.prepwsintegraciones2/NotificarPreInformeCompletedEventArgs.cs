using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Nobel.cl.saludenred.prepwsintegraciones2;

[DebuggerStepThrough]
[GeneratedCode("System.Web.Services", "2.0.50727.9031")]
[DesignerCategory("code")]
public class NotificarPreInformeCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public RespuestaNotificarPreInforme Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (RespuestaNotificarPreInforme)results[0];
		}
	}

	internal NotificarPreInformeCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
