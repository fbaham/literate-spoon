using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepplataformadeintegraciones;

[Serializable]
[XmlType(Namespace = "http://Laboratorio.RayenSalud.cl")]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
[DebuggerStepThrough]
[DesignerCategory("code")]
public class TypeDiagnostico
{
	private string codigoDiagnosticoField;

	private string descripcionDiagnosticoField;

	private string observacionField;

	[XmlElement(IsNullable = true)]
	public string CodigoDiagnostico
	{
		get
		{
			return codigoDiagnosticoField;
		}
		set
		{
			codigoDiagnosticoField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string DescripcionDiagnostico
	{
		get
		{
			return descripcionDiagnosticoField;
		}
		set
		{
			descripcionDiagnosticoField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string Observacion
	{
		get
		{
			return observacionField;
		}
		set
		{
			observacionField = value;
		}
	}

	[DebuggerNonUserCode]
	public TypeDiagnostico()
	{
	}
}
