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
using Nobel.My;

namespace Nobel.cl.saludenred.prepplataformadeintegraciones;

[WebServiceBinding(Name = "LaboratorioBasicHttpBinding", Namespace = "http://tempuri.org/")]
[GeneratedCode("System.Web.Services", "2.0.50727.9031")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class Laboratorio : SoapHttpClientProtocol
{
	private static ArrayList __ENCList = new ArrayList();

	private SendOrPostCallback ObtenerOrdenExamenPorNumeroOperationCompleted;

	private SendOrPostCallback NotificarResultadosOperationCompleted;

	private SendOrPostCallback ObtenerOrdenesXFechaOperationCompleted;

	private SendOrPostCallback ObtenerOrdenExamenPorPacienteOperationCompleted;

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
	public event ObtenerOrdenExamenPorNumeroCompletedEventHandler ObtenerOrdenExamenPorNumeroCompleted;

	[method: DebuggerNonUserCode]
	public event NotificarResultadosCompletedEventHandler NotificarResultadosCompleted;

	[method: DebuggerNonUserCode]
	public event ObtenerOrdenesXFechaCompletedEventHandler ObtenerOrdenesXFechaCompleted;

	[method: DebuggerNonUserCode]
	public event ObtenerOrdenExamenPorPacienteCompletedEventHandler ObtenerOrdenExamenPorPacienteCompleted;

	public Laboratorio()
	{
		__ENCList.Add(new WeakReference(this));
		Url = MySettings.Default.Nobel_cl_saludenred_prepplataformadeintegraciones_Laboratorio;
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

	[SoapDocumentMethod("http://tempuri.org/ILaboratorio/ObtenerOrdenExamenPorNumero", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public RespuestaObtenerOrdenPorNumero ObtenerOrdenExamenPorNumero([XmlElement(IsNullable = true)] ParametroObtenerOrdenPorNumero parametro)
	{
		object[] array = Invoke("ObtenerOrdenExamenPorNumero", new object[1] { parametro });
		return (RespuestaObtenerOrdenPorNumero)array[0];
	}

	public void ObtenerOrdenExamenPorNumeroAsync(ParametroObtenerOrdenPorNumero parametro)
	{
		ObtenerOrdenExamenPorNumeroAsync(parametro, null);
	}

	public void ObtenerOrdenExamenPorNumeroAsync(ParametroObtenerOrdenPorNumero parametro, object userState)
	{
		if (ObtenerOrdenExamenPorNumeroOperationCompleted == null)
		{
			ObtenerOrdenExamenPorNumeroOperationCompleted = OnObtenerOrdenExamenPorNumeroOperationCompleted;
		}
		InvokeAsync("ObtenerOrdenExamenPorNumero", new object[1] { parametro }, ObtenerOrdenExamenPorNumeroOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnObtenerOrdenExamenPorNumeroOperationCompleted(object arg)
	{
		if (ObtenerOrdenExamenPorNumeroCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			ObtenerOrdenExamenPorNumeroCompleted?.Invoke(this, new ObtenerOrdenExamenPorNumeroCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/ILaboratorio/NotificarResultados", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public RespuestaNotificarResultados NotificarResultados([XmlElement(IsNullable = true)] ParametroNotificarResultados parametro)
	{
		object[] array = Invoke("NotificarResultados", new object[1] { parametro });
		return (RespuestaNotificarResultados)array[0];
	}

	public void NotificarResultadosAsync(ParametroNotificarResultados parametro)
	{
		NotificarResultadosAsync(parametro, null);
	}

	public void NotificarResultadosAsync(ParametroNotificarResultados parametro, object userState)
	{
		if (NotificarResultadosOperationCompleted == null)
		{
			NotificarResultadosOperationCompleted = OnNotificarResultadosOperationCompleted;
		}
		InvokeAsync("NotificarResultados", new object[1] { parametro }, NotificarResultadosOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnNotificarResultadosOperationCompleted(object arg)
	{
		if (NotificarResultadosCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			NotificarResultadosCompleted?.Invoke(this, new NotificarResultadosCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/ILaboratorio/ObtenerOrdenesXFecha", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public RespuestaObtenerOrdenesXFecha ObtenerOrdenesXFecha([XmlElement(IsNullable = true)] ParametroObtenerOrdenesXFecha parametro)
	{
		object[] array = Invoke("ObtenerOrdenesXFecha", new object[1] { parametro });
		return (RespuestaObtenerOrdenesXFecha)array[0];
	}

	public void ObtenerOrdenesXFechaAsync(ParametroObtenerOrdenesXFecha parametro)
	{
		ObtenerOrdenesXFechaAsync(parametro, null);
	}

	public void ObtenerOrdenesXFechaAsync(ParametroObtenerOrdenesXFecha parametro, object userState)
	{
		if (ObtenerOrdenesXFechaOperationCompleted == null)
		{
			ObtenerOrdenesXFechaOperationCompleted = OnObtenerOrdenesXFechaOperationCompleted;
		}
		InvokeAsync("ObtenerOrdenesXFecha", new object[1] { parametro }, ObtenerOrdenesXFechaOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnObtenerOrdenesXFechaOperationCompleted(object arg)
	{
		if (ObtenerOrdenesXFechaCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			ObtenerOrdenesXFechaCompleted?.Invoke(this, new ObtenerOrdenesXFechaCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/ILaboratorio/ObtenerOrdenExamenPorPaciente", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public RespuestaObtenerOrdenPorPaciente ObtenerOrdenExamenPorPaciente([XmlElement(IsNullable = true)] ParametroObtenerOrdenPorPaciente parametro)
	{
		object[] array = Invoke("ObtenerOrdenExamenPorPaciente", new object[1] { parametro });
		return (RespuestaObtenerOrdenPorPaciente)array[0];
	}

	public void ObtenerOrdenExamenPorPacienteAsync(ParametroObtenerOrdenPorPaciente parametro)
	{
		ObtenerOrdenExamenPorPacienteAsync(parametro, null);
	}

	public void ObtenerOrdenExamenPorPacienteAsync(ParametroObtenerOrdenPorPaciente parametro, object userState)
	{
		if (ObtenerOrdenExamenPorPacienteOperationCompleted == null)
		{
			ObtenerOrdenExamenPorPacienteOperationCompleted = OnObtenerOrdenExamenPorPacienteOperationCompleted;
		}
		InvokeAsync("ObtenerOrdenExamenPorPaciente", new object[1] { parametro }, ObtenerOrdenExamenPorPacienteOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnObtenerOrdenExamenPorPacienteOperationCompleted(object arg)
	{
		if (ObtenerOrdenExamenPorPacienteCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			ObtenerOrdenExamenPorPacienteCompleted?.Invoke(this, new ObtenerOrdenExamenPorPacienteCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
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
