using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;

namespace Nobel.cl.gov.hospitalcastro.serviciowebbklab;

[WebServiceBinding(Name = "procesosbklabSoap", Namespace = "http://tempuri.org/")]
[DebuggerStepThrough]
[GeneratedCode("System.Web.Services", "2.0.50727.9031")]
[DesignerCategory("code")]
public class procesosbklab : SoapHttpClientProtocol
{
	private static ArrayList __ENCList = new ArrayList();

	private SendOrPostCallback enviararchivoexamenOperationCompleted;

	private SendOrPostCallback recibearchivoexamenOperationCompleted;

	private bool useDefaultCredentialsSetExplicitly;

	public new string Url
	{
		get
		{
			return base.Url;
		}
		set
		{
			if ((IsLocalFileSystemWebService(base.Url) && !useDefaultCredentialsSetExplicitly && !IsLocalFileSystemWebService(value)) ? true : false)
			{
				base.UseDefaultCredentials = false;
			}
			base.Url = value;
		}
	}

	public new bool UseDefaultCredentials
	{
		get
		{
			return base.UseDefaultCredentials;
		}
		set
		{
			base.UseDefaultCredentials = value;
			useDefaultCredentialsSetExplicitly = true;
		}
	}

	[method: DebuggerNonUserCode]
	public event enviararchivoexamenCompletedEventHandler enviararchivoexamenCompleted;

	[method: DebuggerNonUserCode]
	public event recibearchivoexamenCompletedEventHandler recibearchivoexamenCompleted;

	public procesosbklab()
	{
		__ENCList.Add(new WeakReference(this));
		Url = MySettings.Default.Nobel_cl_gov_hospitalcastro_serviciowebbklab_procesosbklab;
		if (IsLocalFileSystemWebService(Url))
		{
			UseDefaultCredentials = true;
			useDefaultCredentialsSetExplicitly = false;
		}
		else
		{
			useDefaultCredentialsSetExplicitly = true;
		}
	}

	[SoapDocumentMethod("http://tempuri.org/enviararchivoexamen", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string enviararchivoexamen(string xdenominacionarchivo, string archivotexto)
	{
		object[] array = Invoke("enviararchivoexamen", new object[2] { xdenominacionarchivo, archivotexto });
		return Conversions.ToString(array[0]);
	}

	public void enviararchivoexamenAsync(string xdenominacionarchivo, string archivotexto)
	{
		enviararchivoexamenAsync(xdenominacionarchivo, archivotexto, null);
	}

	public void enviararchivoexamenAsync(string xdenominacionarchivo, string archivotexto, object userState)
	{
		if (enviararchivoexamenOperationCompleted == null)
		{
			enviararchivoexamenOperationCompleted = OnenviararchivoexamenOperationCompleted;
		}
		InvokeAsync("enviararchivoexamen", new object[2] { xdenominacionarchivo, archivotexto }, enviararchivoexamenOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnenviararchivoexamenOperationCompleted(object arg)
	{
		if (enviararchivoexamenCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			enviararchivoexamenCompleted?.Invoke(this, new enviararchivoexamenCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/recibearchivoexamen", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataSet recibearchivoexamen(string xdenominacionarchivo, string xfecha)
	{
		object[] array = Invoke("recibearchivoexamen", new object[2] { xdenominacionarchivo, xfecha });
		return (DataSet)array[0];
	}

	public void recibearchivoexamenAsync(string xdenominacionarchivo, string xfecha)
	{
		recibearchivoexamenAsync(xdenominacionarchivo, xfecha, null);
	}

	public void recibearchivoexamenAsync(string xdenominacionarchivo, string xfecha, object userState)
	{
		if (recibearchivoexamenOperationCompleted == null)
		{
			recibearchivoexamenOperationCompleted = OnrecibearchivoexamenOperationCompleted;
		}
		InvokeAsync("recibearchivoexamen", new object[2] { xdenominacionarchivo, xfecha }, recibearchivoexamenOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnrecibearchivoexamenOperationCompleted(object arg)
	{
		if (recibearchivoexamenCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			recibearchivoexamenCompleted?.Invoke(this, new recibearchivoexamenCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(RuntimeHelpers.GetObjectValue(userState));
	}

	private bool IsLocalFileSystemWebService(string url)
	{
		if (url == null || (((object)url == string.Empty) ? true : false))
		{
			return false;
		}
		Uri uri = new Uri(url);
		if ((uri.Port >= 1024 && string.Compare(uri.Host, "localHost", StringComparison.OrdinalIgnoreCase) == 0) ? true : false)
		{
			return true;
		}
		return false;
	}
}
