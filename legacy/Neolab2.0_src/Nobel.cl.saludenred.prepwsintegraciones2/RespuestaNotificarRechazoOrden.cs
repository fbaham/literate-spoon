using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepwsintegraciones2;

[Serializable]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
[XmlType(Namespace = "http://Laboratorio.Saydex.cl")]
[DebuggerStepThrough]
public class RespuestaNotificarRechazoOrden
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
	public RespuestaNotificarRechazoOrden()
	{
	}
}
