using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Nobel.cl.exameneslabplaza.www.il;

[DebuggerStepThrough]
[GeneratedCode("System.Web.Services", "2.0.50727.9031")]
[DesignerCategory("code")]
public class TraerDesdeLabCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public string[] Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (string[])results[0];
		}
	}

	internal TraerDesdeLabCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, RuntimeHelpers.GetObjectValue(userState))
	{
		this.results = results;
	}
}
