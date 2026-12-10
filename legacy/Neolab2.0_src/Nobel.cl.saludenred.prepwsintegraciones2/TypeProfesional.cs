using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepwsintegraciones2;

[Serializable]
[DesignerCategory("code")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
[XmlType(Namespace = "http://Laboratorio.Saydex.cl")]
public class TypeProfesional
{
	private string nombresField;

	private string primerApellidoField;

	private string runField;

	private string segundoApellidoField;

	private string tipoProfesionalField;

	[XmlElement(IsNullable = true)]
	public string Nombres
	{
		get
		{
			return nombresField;
		}
		set
		{
			nombresField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string PrimerApellido
	{
		get
		{
			return primerApellidoField;
		}
		set
		{
			primerApellidoField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string Run
	{
		get
		{
			return runField;
		}
		set
		{
			runField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string SegundoApellido
	{
		get
		{
			return segundoApellidoField;
		}
		set
		{
			segundoApellidoField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string TipoProfesional
	{
		get
		{
			return tipoProfesionalField;
		}
		set
		{
			tipoProfesionalField = value;
		}
	}

	[DebuggerNonUserCode]
	public TypeProfesional()
	{
	}
}
