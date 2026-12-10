using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Nobel.cl.saludenred.prepwsintegraciones2;

[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "2.0.50727.9031")]
[DebuggerStepThrough]
public class NotificarRechazoOrdenCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public RespuestaNotificarRechazoOrden Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (RespuestaNotificarRechazoOrden)results[0];
		}
	}

	internal NotificarRechazoOrdenCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
