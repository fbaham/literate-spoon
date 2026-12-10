using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.RayenWebReferencePruebas;

[Serializable]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
[DesignerCategory("code")]
[XmlType(Namespace = "http://Laboratorio.Saydex.cl")]
[DebuggerStepThrough]
public class RespuestaObtenerOrdenPorPaciente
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
	public RespuestaObtenerOrdenPorPaciente()
	{
	}
}
