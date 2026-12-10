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
using System.Xml.Serialization;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;

namespace Nobel.cl.exameneshsantabarbara.www.ei;

[GeneratedCode("System.Web.Services", "2.0.50727.9031")]
[WebServiceBinding(Name = "EnvioInformesSoap", Namespace = "http://www.exameneshsantabarbara.cl/")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class EnvioInformes : SoapHttpClientProtocol
{
	private static ArrayList __ENCList = new ArrayList();

	private SendOrPostCallback InformeDesdeLabOperationCompleted;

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
	public event InformeDesdeLabCompletedEventHandler InformeDesdeLabCompleted;

	public EnvioInformes()
	{
		__ENCList.Add(new WeakReference(this));
		Url = MySettings.Default.Nobel_cl_exameneshsantabarbara_www_ei_EnvioInformes;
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

	[SoapDocumentMethod("http://www.exameneshsantabarbara.cl/InformeDesdeLab", RequestNamespace = "http://www.exameneshsantabarbara.cl/", ResponseNamespace = "http://www.exameneshsantabarbara.cl/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public int InformeDesdeLab(string subdominio, string archivo, [XmlElement(DataType = "base64Binary")] byte[] contenido)
	{
		object[] array = Invoke("InformeDesdeLab", new object[3] { subdominio, archivo, contenido });
		return Conversions.ToInteger(array[0]);
	}

	public void InformeDesdeLabAsync(string subdominio, string archivo, byte[] contenido)
	{
		InformeDesdeLabAsync(subdominio, archivo, contenido, null);
	}

	public void InformeDesdeLabAsync(string subdominio, string archivo, byte[] contenido, object userState)
	{
		if (InformeDesdeLabOperationCompleted == null)
		{
			InformeDesdeLabOperationCompleted = OnInformeDesdeLabOperationCompleted;
		}
		InvokeAsync("InformeDesdeLab", new object[3] { subdominio, archivo, contenido }, InformeDesdeLabOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnInformeDesdeLabOperationCompleted(object arg)
	{
		if (InformeDesdeLabCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			InformeDesdeLabCompleted?.Invoke(this, new InformeDesdeLabCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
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
