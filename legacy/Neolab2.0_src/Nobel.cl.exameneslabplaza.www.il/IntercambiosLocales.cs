using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;

namespace Nobel.cl.exameneslabplaza.www.il;

[WebServiceBinding(Name = "IntercambiosLocalesSoap", Namespace = "http://www.exameneslabplaza.cl/")]
[DebuggerStepThrough]
[GeneratedCode("System.Web.Services", "2.0.50727.9031")]
[DesignerCategory("code")]
public class IntercambiosLocales : SoapHttpClientProtocol
{
	private static ArrayList __ENCList = new ArrayList();

	private SendOrPostCallback EnviarDatosLabOperationCompleted;

	private SendOrPostCallback TraerDatosLabOperationCompleted;

	private SendOrPostCallback EnviarDesdeLabOperationCompleted;

	private SendOrPostCallback TraerDesdeLabOperationCompleted;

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
	public event EnviarDatosLabCompletedEventHandler EnviarDatosLabCompleted;

	[method: DebuggerNonUserCode]
	public event TraerDatosLabCompletedEventHandler TraerDatosLabCompleted;

	[method: DebuggerNonUserCode]
	public event EnviarDesdeLabCompletedEventHandler EnviarDesdeLabCompleted;

	[method: DebuggerNonUserCode]
	public event TraerDesdeLabCompletedEventHandler TraerDesdeLabCompleted;

	public IntercambiosLocales()
	{
		__ENCList.Add(new WeakReference(this));
		Url = MySettings.Default.Nobel_cl_exameneslabplaza_www_il_IntercambiosLocales;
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

	[SoapDocumentMethod("http://www.exameneslabplaza.cl/EnviarDatosLab", RequestNamespace = "http://www.exameneslabplaza.cl/", ResponseNamespace = "http://www.exameneslabplaza.cl/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public int EnviarDatosLab(string contenidos)
	{
		object[] array = Invoke("EnviarDatosLab", new object[1] { contenidos });
		return Conversions.ToInteger(array[0]);
	}

	public void EnviarDatosLabAsync(string contenidos)
	{
		EnviarDatosLabAsync(contenidos, null);
	}

	public void EnviarDatosLabAsync(string contenidos, object userState)
	{
		if (EnviarDatosLabOperationCompleted == null)
		{
			EnviarDatosLabOperationCompleted = OnEnviarDatosLabOperationCompleted;
		}
		InvokeAsync("EnviarDatosLab", new object[1] { contenidos }, EnviarDatosLabOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnEnviarDatosLabOperationCompleted(object arg)
	{
		if (EnviarDatosLabCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			EnviarDatosLabCompleted?.Invoke(this, new EnviarDatosLabCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.exameneslabplaza.cl/TraerDatosLab", RequestNamespace = "http://www.exameneslabplaza.cl/", ResponseNamespace = "http://www.exameneslabplaza.cl/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string TraerDatosLab(string contenidos)
	{
		object[] array = Invoke("TraerDatosLab", new object[1] { contenidos });
		return Conversions.ToString(array[0]);
	}

	public void TraerDatosLabAsync(string contenidos)
	{
		TraerDatosLabAsync(contenidos, null);
	}

	public void TraerDatosLabAsync(string contenidos, object userState)
	{
		if (TraerDatosLabOperationCompleted == null)
		{
			TraerDatosLabOperationCompleted = OnTraerDatosLabOperationCompleted;
		}
		InvokeAsync("TraerDatosLab", new object[1] { contenidos }, TraerDatosLabOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnTraerDatosLabOperationCompleted(object arg)
	{
		if (TraerDatosLabCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			TraerDatosLabCompleted?.Invoke(this, new TraerDatosLabCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.exameneslabplaza.cl/EnviarDesdeLab", RequestNamespace = "http://www.exameneslabplaza.cl/", ResponseNamespace = "http://www.exameneslabplaza.cl/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public int EnviarDesdeLab(string subdominio, string archivo, string[] contenido)
	{
		object[] array = Invoke("EnviarDesdeLab", new object[3] { subdominio, archivo, contenido });
		return Conversions.ToInteger(array[0]);
	}

	public void EnviarDesdeLabAsync(string subdominio, string archivo, string[] contenido)
	{
		EnviarDesdeLabAsync(subdominio, archivo, contenido, null);
	}

	public void EnviarDesdeLabAsync(string subdominio, string archivo, string[] contenido, object userState)
	{
		if (EnviarDesdeLabOperationCompleted == null)
		{
			EnviarDesdeLabOperationCompleted = OnEnviarDesdeLabOperationCompleted;
		}
		InvokeAsync("EnviarDesdeLab", new object[3] { subdominio, archivo, contenido }, EnviarDesdeLabOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnEnviarDesdeLabOperationCompleted(object arg)
	{
		if (EnviarDesdeLabCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			EnviarDesdeLabCompleted?.Invoke(this, new EnviarDesdeLabCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://www.exameneslabplaza.cl/TraerDesdeLab", RequestNamespace = "http://www.exameneslabplaza.cl/", ResponseNamespace = "http://www.exameneslabplaza.cl/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string[] TraerDesdeLab(string subdominio, string archivo)
	{
		object[] array = Invoke("TraerDesdeLab", new object[2] { subdominio, archivo });
		return (string[])array[0];
	}

	public void TraerDesdeLabAsync(string subdominio, string archivo)
	{
		TraerDesdeLabAsync(subdominio, archivo, null);
	}

	public void TraerDesdeLabAsync(string subdominio, string archivo, object userState)
	{
		if (TraerDesdeLabOperationCompleted == null)
		{
			TraerDesdeLabOperationCompleted = OnTraerDesdeLabOperationCompleted;
		}
		InvokeAsync("TraerDesdeLab", new object[2] { subdominio, archivo }, TraerDesdeLabOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnTraerDesdeLabOperationCompleted(object arg)
	{
		if (TraerDesdeLabCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			TraerDesdeLabCompleted?.Invoke(this, new TraerDesdeLabCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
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
