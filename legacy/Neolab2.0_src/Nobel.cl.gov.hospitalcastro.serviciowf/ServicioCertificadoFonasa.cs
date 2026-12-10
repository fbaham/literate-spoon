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

namespace Nobel.cl.gov.hospitalcastro.serviciowf;

[WebServiceBinding(Name = "ServicioCertificadoFonasaSoap", Namespace = "http://serviciowf.hospitalcastro.gov.cl/")]
[DesignerCategory("code")]
[DebuggerStepThrough]
[GeneratedCode("System.Web.Services", "2.0.50727.9031")]
public class ServicioCertificadoFonasa : SoapHttpClientProtocol
{
	private static ArrayList __ENCList = new ArrayList();

	private SendOrPostCallback ServicioCertificadorFonasaHCOperationCompleted;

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
	public event ServicioCertificadorFonasaHCCompletedEventHandler ServicioCertificadorFonasaHCCompleted;

	public ServicioCertificadoFonasa()
	{
		__ENCList.Add(new WeakReference(this));
		Url = MySettings.Default.Nobel_cl_gov_hospitalcastro_serviciowf_ServicioCertificadoFonasa;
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

	[SoapDocumentMethod("http://serviciowf.hospitalcastro.gov.cl/ServicioCertificadorFonasaHC", RequestNamespace = "http://serviciowf.hospitalcastro.gov.cl/", ResponseNamespace = "http://serviciowf.hospitalcastro.gov.cl/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string ServicioCertificadorFonasaHC(int rut, string dv)
	{
		object[] array = Invoke("ServicioCertificadorFonasaHC", new object[2] { rut, dv });
		return Conversions.ToString(array[0]);
	}

	public void ServicioCertificadorFonasaHCAsync(int rut, string dv)
	{
		ServicioCertificadorFonasaHCAsync(rut, dv, null);
	}

	public void ServicioCertificadorFonasaHCAsync(int rut, string dv, object userState)
	{
		if (ServicioCertificadorFonasaHCOperationCompleted == null)
		{
			ServicioCertificadorFonasaHCOperationCompleted = OnServicioCertificadorFonasaHCOperationCompleted;
		}
		InvokeAsync("ServicioCertificadorFonasaHC", new object[2] { rut, dv }, ServicioCertificadorFonasaHCOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnServicioCertificadorFonasaHCOperationCompleted(object arg)
	{
		if (ServicioCertificadorFonasaHCCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			ServicioCertificadorFonasaHCCompleted?.Invoke(this, new ServicioCertificadorFonasaHCCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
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
