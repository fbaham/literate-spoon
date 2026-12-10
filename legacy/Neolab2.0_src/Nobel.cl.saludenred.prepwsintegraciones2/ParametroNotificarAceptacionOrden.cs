using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepwsintegraciones2;

[Serializable]
[XmlType(Namespace = "http://Laboratorio.Saydex.cl")]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
[DebuggerStepThrough]
[DesignerCategory("code")]
public class ParametroNotificarAceptacionOrden
{
	private string[] examenesAceptadosField;

	private int numeroOrdenField;

	private TypeParametroBaseConsulta parametroBaseConsultaField;

	[XmlArrayItem(Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays")]
	[XmlArray(IsNullable = true)]
	public string[] ExamenesAceptados
	{
		get
		{
			return examenesAceptadosField;
		}
		set
		{
			examenesAceptadosField = value;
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
	public ParametroNotificarAceptacionOrden()
	{
	}
}
