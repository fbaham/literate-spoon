using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepwsintegraciones;

[Serializable]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
[DesignerCategory("code")]
[DebuggerStepThrough]
[XmlType(Namespace = "http://Laboratorio.Saydex.cl")]
public class ParametroNotificarRechazoOrden
{
	private string[] examenesRechazadosField;

	private int numeroOrdenField;

	private TypeParametroBaseConsulta parametroBaseConsultaField;

	[XmlArray(IsNullable = true)]
	[XmlArrayItem(Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays")]
	public string[] ExamenesRechazados
	{
		get
		{
			return examenesRechazadosField;
		}
		set
		{
			examenesRechazadosField = value;
		}
	}

	public int NumeroOrden
	{
		get
		{
			return numeroOrdenField;
		}
		set
		{
			numeroOrdenField = value;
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
	public ParametroNotificarRechazoOrden()
	{
	}
}
