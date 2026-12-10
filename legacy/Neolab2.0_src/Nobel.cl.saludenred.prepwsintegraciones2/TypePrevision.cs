using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepwsintegraciones2;

[Serializable]
[XmlType(Namespace = "http://Laboratorio.Saydex.cl")]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class TypePrevision
{
	private string convenioPrevisionalField;

	private string institucionPrevisionalField;

	private string tipoBeneficiarioField;

	[XmlElement(IsNullable = true)]
	public string ConvenioPrevisional
	{
		get
		{
			return convenioPrevisionalField;
		}
		set
		{
			convenioPrevisionalField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string InstitucionPrevisional
	{
		get
		{
			return institucionPrevisionalField;
		}
		set
		{
			institucionPrevisionalField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string TipoBeneficiario
	{
		get
		{
			return tipoBeneficiarioField;
		}
		set
		{
			tipoBeneficiarioField = value;
		}
	}

	[DebuggerNonUserCode]
	public TypePrevision()
	{
	}
}
