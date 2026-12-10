using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepwsintegraciones2;

[Serializable]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
[XmlType(Namespace = "http://Laboratorio.Saydex.cl")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class RespuestaObtenerOrdenPorNumero
{
	private TypeOrden[] ordenesField;

	private TypeRespuestaBase respuestaBaseField;

	[XmlArray(IsNullable = true)]
	public TypeOrden[] Ordenes
	{
		get
		{
			return ordenesField;
		}
		set
		{
			ordenesField = value;
		}
	}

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
	public RespuestaObtenerOrdenPorNumero()
	{
	}
}
