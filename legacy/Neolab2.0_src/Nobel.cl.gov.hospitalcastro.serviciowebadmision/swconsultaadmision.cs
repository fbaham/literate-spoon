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
using Nobel.My;

namespace Nobel.cl.gov.hospitalcastro.serviciowebadmision;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "2.0.50727.9031")]
[WebServiceBinding(Name = "swconsultaadmisionSoap", Namespace = "http://tempuri.org/")]
public class swconsultaadmision : SoapHttpClientProtocol
{
	private static ArrayList __ENCList = new ArrayList();

	private SendOrPostCallback cuentacorrienteOperationCompleted;

	private SendOrPostCallback historiaOperationCompleted;

	private SendOrPostCallback protocolooperatorioOperationCompleted;

	private SendOrPostCallback protocolopartoOperationCompleted;

	private SendOrPostCallback PrintingEpicrisisOperationCompleted;

	private SendOrPostCallback PrintingTrasladoOperationCompleted;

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
	public event cuentacorrienteCompletedEventHandler cuentacorrienteCompleted;

	[method: DebuggerNonUserCode]
	public event historiaCompletedEventHandler historiaCompleted;

	[method: DebuggerNonUserCode]
	public event protocolooperatorioCompletedEventHandler protocolooperatorioCompleted;

	[method: DebuggerNonUserCode]
	public event protocolopartoCompletedEventHandler protocolopartoCompleted;

	[method: DebuggerNonUserCode]
	public event PrintingEpicrisisCompletedEventHandler PrintingEpicrisisCompleted;

	[method: DebuggerNonUserCode]
	public event PrintingTrasladoCompletedEventHandler PrintingTrasladoCompleted;

	public swconsultaadmision()
	{
		__ENCList.Add(new WeakReference(this));
		Url = MySettings.Default.Nobel_cl_gov_hospitalcastro_serviciowebadmision_swconsultaadmision;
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

	[SoapDocumentMethod("http://tempuri.org/cuentacorriente", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataSet cuentacorriente(string vcuentacorriente, string vusuario, string vipdireccion, string vsistema)
	{
		object[] array = Invoke("cuentacorriente", new object[4] { vcuentacorriente, vusuario, vipdireccion, vsistema });
		return (DataSet)array[0];
	}

	public void cuentacorrienteAsync(string vcuentacorriente, string vusuario, string vipdireccion, string vsistema)
	{
		cuentacorrienteAsync(vcuentacorriente, vusuario, vipdireccion, vsistema, null);
	}

	public void cuentacorrienteAsync(string vcuentacorriente, string vusuario, string vipdireccion, string vsistema, object userState)
	{
		if (cuentacorrienteOperationCompleted == null)
		{
			cuentacorrienteOperationCompleted = OncuentacorrienteOperationCompleted;
		}
		InvokeAsync("cuentacorriente", new object[4] { vcuentacorriente, vusuario, vipdireccion, vsistema }, cuentacorrienteOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OncuentacorrienteOperationCompleted(object arg)
	{
		if (cuentacorrienteCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			cuentacorrienteCompleted?.Invoke(this, new cuentacorrienteCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/historia", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataSet historia(string rut)
	{
		object[] array = Invoke("historia", new object[1] { rut });
		return (DataSet)array[0];
	}

	public void historiaAsync(string rut)
	{
		historiaAsync(rut, null);
	}

	public void historiaAsync(string rut, object userState)
	{
		if (historiaOperationCompleted == null)
		{
			historiaOperationCompleted = OnhistoriaOperationCompleted;
		}
		InvokeAsync("historia", new object[1] { rut }, historiaOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnhistoriaOperationCompleted(object arg)
	{
		if (historiaCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			historiaCompleted?.Invoke(this, new historiaCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/protocolooperatorio", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataSet protocolooperatorio(string vcuentacorriente)
	{
		object[] array = Invoke("protocolooperatorio", new object[1] { vcuentacorriente });
		return (DataSet)array[0];
	}

	public void protocolooperatorioAsync(string vcuentacorriente)
	{
		protocolooperatorioAsync(vcuentacorriente, null);
	}

	public void protocolooperatorioAsync(string vcuentacorriente, object userState)
	{
		if (protocolooperatorioOperationCompleted == null)
		{
			protocolooperatorioOperationCompleted = OnprotocolooperatorioOperationCompleted;
		}
		InvokeAsync("protocolooperatorio", new object[1] { vcuentacorriente }, protocolooperatorioOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnprotocolooperatorioOperationCompleted(object arg)
	{
		if (protocolooperatorioCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			protocolooperatorioCompleted?.Invoke(this, new protocolooperatorioCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/protocoloparto", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public DataSet protocoloparto(string vcuentacorriente)
	{
		object[] array = Invoke("protocoloparto", new object[1] { vcuentacorriente });
		return (DataSet)array[0];
	}

	public void protocolopartoAsync(string vcuentacorriente)
	{
		protocolopartoAsync(vcuentacorriente, null);
	}

	public void protocolopartoAsync(string vcuentacorriente, object userState)
	{
		if (protocolopartoOperationCompleted == null)
		{
			protocolopartoOperationCompleted = OnprotocolopartoOperationCompleted;
		}
		InvokeAsync("protocoloparto", new object[1] { vcuentacorriente }, protocolopartoOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnprotocolopartoOperationCompleted(object arg)
	{
		if (protocolopartoCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			protocolopartoCompleted?.Invoke(this, new protocolopartoCompletedEventArgs(e.Results, e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/PrintingEpicrisis", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void PrintingEpicrisis(string txtfolio, int txtusuario_id, int txtidorganizacion, string txtnombreimpresora, int txtnumerocopias)
	{
		Invoke("PrintingEpicrisis", new object[5] { txtfolio, txtusuario_id, txtidorganizacion, txtnombreimpresora, txtnumerocopias });
	}

	public void PrintingEpicrisisAsync(string txtfolio, int txtusuario_id, int txtidorganizacion, string txtnombreimpresora, int txtnumerocopias)
	{
		PrintingEpicrisisAsync(txtfolio, txtusuario_id, txtidorganizacion, txtnombreimpresora, txtnumerocopias, null);
	}

	public void PrintingEpicrisisAsync(string txtfolio, int txtusuario_id, int txtidorganizacion, string txtnombreimpresora, int txtnumerocopias, object userState)
	{
		if (PrintingEpicrisisOperationCompleted == null)
		{
			PrintingEpicrisisOperationCompleted = OnPrintingEpicrisisOperationCompleted;
		}
		InvokeAsync("PrintingEpicrisis", new object[5] { txtfolio, txtusuario_id, txtidorganizacion, txtnombreimpresora, txtnumerocopias }, PrintingEpicrisisOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnPrintingEpicrisisOperationCompleted(object arg)
	{
		if (PrintingEpicrisisCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			PrintingEpicrisisCompleted?.Invoke(this, new AsyncCompletedEventArgs(e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
		}
	}

	[SoapDocumentMethod("http://tempuri.org/PrintingTraslado", RequestNamespace = "http://tempuri.org/", ResponseNamespace = "http://tempuri.org/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void PrintingTraslado(string txtfolio, int txtusuario_id, int txtidorganizacion, string txtnombreimpresora, int txtnumerocopias)
	{
		Invoke("PrintingTraslado", new object[5] { txtfolio, txtusuario_id, txtidorganizacion, txtnombreimpresora, txtnumerocopias });
	}

	public void PrintingTrasladoAsync(string txtfolio, int txtusuario_id, int txtidorganizacion, string txtnombreimpresora, int txtnumerocopias)
	{
		PrintingTrasladoAsync(txtfolio, txtusuario_id, txtidorganizacion, txtnombreimpresora, txtnumerocopias, null);
	}

	public void PrintingTrasladoAsync(string txtfolio, int txtusuario_id, int txtidorganizacion, string txtnombreimpresora, int txtnumerocopias, object userState)
	{
		if (PrintingTrasladoOperationCompleted == null)
		{
			PrintingTrasladoOperationCompleted = OnPrintingTrasladoOperationCompleted;
		}
		InvokeAsync("PrintingTraslado", new object[5] { txtfolio, txtusuario_id, txtidorganizacion, txtnombreimpresora, txtnumerocopias }, PrintingTrasladoOperationCompleted, RuntimeHelpers.GetObjectValue(userState));
	}

	private void OnPrintingTrasladoOperationCompleted(object arg)
	{
		if (PrintingTrasladoCompleted != null)
		{
			InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
			PrintingTrasladoCompleted?.Invoke(this, new AsyncCompletedEventArgs(e.Error, e.Cancelled, RuntimeHelpers.GetObjectValue(e.UserState)));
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
