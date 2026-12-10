using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Nobel.cl.saludenred.prepplataformadeintegraciones;

[DesignerCategory("code")]
[DebuggerStepThrough]
[GeneratedCode("System.Web.Services", "2.0.50727.9031")]
public class NotificarResultadosCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public RespuestaNotificarResultados Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (RespuestaNotificarResultados)results[0];
		}
	}

	internal NotificarResultadosCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
