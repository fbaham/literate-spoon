using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepplataformadeintegraciones;

[Serializable]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
[DebuggerStepThrough]
[XmlType(Namespace = "http://Laboratorio.RayenSalud.cl")]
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
