using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepwsintegraciones;

[Serializable]
[XmlType(Namespace = "http://Laboratorio.Saydex.cl")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
public class ParametroObtenerOrdenesXFecha
{
	private string fechaInicioField;

	private string fechaTerminoField;

	private TypeParametroBaseConsulta parametroBaseConsultaField;

	[XmlElement(IsNullable = true)]
	public string FechaInicio
	{
		get
		{
			return fechaInicioField;
		}
		set
		{
			fechaInicioField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string FechaTermino
	{
		get
		{
			return fechaTerminoField;
		}
		set
		{
			fechaTerminoField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public TypeParametroBaseConsulta ParametroBaseConsulta
	{
		get
		{
			return parametroBaseConsultaField;
		}
		set
		{
			parametroBaseConsultaField = value;
		}
	}

	[DebuggerNonUserCode]
	public ParametroObtenerOrdenesXFecha()
	{
	}
}
