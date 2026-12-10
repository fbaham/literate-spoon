using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepwsintegraciones2;

[Serializable]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
[XmlType(Namespace = "http://Laboratorio.Saydex.cl")]
[DebuggerStepThrough]
public class TypeInfAdicPac
{
	private string nombreField;

	private string valorField;

	[XmlElement(IsNullable = true)]
	public string Nombre
	{
		get
		{
			return nombreField;
		}
		set
		{
			nombreField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string Valor
	{
		get
		{
			return valorField;
		}
		set
		{
			valorField = value;
		}
	}

	[DebuggerNonUserCode]
	public TypeInfAdicPac()
	{
	}
}
