using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepplataformadeintegraciones;

[Serializable]
[XmlType(Namespace = "http://Laboratorio.RayenSalud.cl")]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class RespuestaNotificarResultados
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
	public RespuestaNotificarResultados()
	{
	}
}
