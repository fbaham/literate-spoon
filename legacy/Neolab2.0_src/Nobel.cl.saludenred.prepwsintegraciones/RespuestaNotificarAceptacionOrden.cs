using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepwsintegraciones;

[Serializable]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
[DesignerCategory("code")]
[XmlType(Namespace = "http://Laboratorio.Saydex.cl")]
[DebuggerStepThrough]
public class RespuestaNotificarAceptacionOrden
{
	private TypeRespuestaBase respuestaBaseField;

	[XmlElement(IsNullable = true)]
	public TypeRespuestaBase RespuestaBase
	{
		get
		{
			return respuestaBaseField;
		}
		set
		{
			respuestaBaseField = value;
		}
	}

	[DebuggerNonUserCode]
	public RespuestaNotificarAceptacionOrden()
	{
	}
}
