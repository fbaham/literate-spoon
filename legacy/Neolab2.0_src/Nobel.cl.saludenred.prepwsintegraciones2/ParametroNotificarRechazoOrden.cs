using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepwsintegraciones2;

[Serializable]
[XmlType(Namespace = "http://Laboratorio.Saydex.cl")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
[DesignerCategory("code")]
public class ParametroNotificarRechazoOrden
{
	private string[] examenesRechazadosField;

	private int numeroOrdenField;

	private TypeParametroBaseConsulta parametroBaseConsultaField;

	[XmlArrayItem(Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays")]
	[XmlArray(IsNullable = true)]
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
