using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepplataformadeintegraciones;

[Serializable]
[DebuggerStepThrough]
[XmlType(Namespace = "http://Laboratorio.RayenSalud.cl")]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
public class ParametroNotificarResultados
{
	private TypeParametroBaseConsulta parametroBaseConsultaField;

	private TypeResultadoOrden resultadosOrdenField;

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

	[XmlElement(IsNullable = true)]
	public TypeResultadoOrden ResultadosOrden
	{
		get
		{
			return resultadosOrdenField;
		}
		set
		{
			resultadosOrdenField = value;
		}
	}

	[DebuggerNonUserCode]
	public ParametroNotificarResultados()
	{
	}
}
