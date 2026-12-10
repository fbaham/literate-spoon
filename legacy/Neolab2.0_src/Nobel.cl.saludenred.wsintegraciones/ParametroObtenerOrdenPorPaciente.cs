using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.wsintegraciones;

[Serializable]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
[XmlType(Namespace = "http://Laboratorio.Saydex.cl")]
[DesignerCategory("code")]
[DebuggerStepThrough]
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
