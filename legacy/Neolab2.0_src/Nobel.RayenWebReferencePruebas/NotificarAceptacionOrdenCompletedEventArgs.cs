using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Nobel.RayenWebReferencePruebas;

[GeneratedCode("System.Web.Services", "2.0.50727.9031")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class NotificarAceptacionOrdenCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public RespuestaNotificarAceptacionOrden Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (RespuestaNotificarAceptacionOrden)results[0];
		}
	}

	internal NotificarAceptacionOrdenCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
