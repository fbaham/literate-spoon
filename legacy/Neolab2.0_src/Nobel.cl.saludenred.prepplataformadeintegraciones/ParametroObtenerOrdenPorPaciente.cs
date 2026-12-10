using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepplataformadeintegraciones;

[Serializable]
[XmlType(Namespace = "http://Laboratorio.RayenSalud.cl")]
[DesignerCategory("code")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
public class ParametroObtenerOrdenPorPaciente
{
	private string identificacionField;

	private TypeParametroBaseConsulta parametroBaseConsultaField;

	private int tipoIdentificacionField;

	[XmlElement(IsNullable = true)]
	public string Identificacion
	{
		get
		{
			return identificacionField;
		}
		set
		{
			identificacionField = value;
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

	public int TipoIdentificacion
	{
		get
		{
			return tipoIdentificacionField;
		}
		set
		{
			tipoIdentificacionField = value;
		}
	}

	[DebuggerNonUserCode]
	public ParametroObtenerOrdenPorPaciente()
	{
	}
}
