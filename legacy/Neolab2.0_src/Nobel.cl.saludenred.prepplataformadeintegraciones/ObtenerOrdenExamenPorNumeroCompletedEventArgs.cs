using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Nobel.cl.saludenred.prepplataformadeintegraciones;

[GeneratedCode("System.Web.Services", "2.0.50727.9031")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class ObtenerOrdenExamenPorNumeroCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public RespuestaObtenerOrdenPorNumero Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (RespuestaObtenerOrdenPorNumero)results[0];
		}
	}

	internal ObtenerOrdenExamenPorNumeroCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
