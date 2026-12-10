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
public class RespuestaObtenerOrdenesXFecha
{
	private int[] numerosOrdenField;

	private TypeRespuestaBase respuestaBaseField;

	[XmlArrayItem(Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays", IsNullable = false)]
	[XmlArray(IsNullable = true)]
	public int[] NumerosOrden
	{
		get
		{
			return numerosOrdenField;
		}
		set
		{
			numerosOrdenField = value;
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
	public RespuestaObtenerOrdenesXFecha()
	{
	}
}
