using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepwsintegraciones2;

[Serializable]
[DebuggerStepThrough]
[XmlType(Namespace = "http://Laboratorio.Saydex.cl")]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
public class TypeExamen
{
	private string codigoFonasaField;

	private string codigoLOINCField;

	private string nombreExamenField;

	private int numeroExamenRayenField;

	private string observacionField;

	private bool urgenteField;

	private bool urgenteFieldSpecified;

	[XmlElement(IsNullable = true)]
	public string CodigoFonasa
	{
		get
		{
			return codigoFonasaField;
		}
		set
		{
			codigoFonasaField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string CodigoLOINC
	{
		get
		{
			return codigoLOINCField;
		}
		set
		{
			codigoLOINCField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string NombreExamen
	{
		get
		{
			return nombreExamenField;
		}
		set
		{
			nombreExamenField = value;
		}
	}

	public int NumeroExamenRayen
	{
		get
		{
			return numeroExamenRayenField;
		}
		set
		{
			numeroExamenRayenField = value;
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

	public bool Urgente
	{
		get
		{
			return urgenteField;
		}
		set
		{
			urgenteField = value;
		}
	}

	[XmlIgnore]
	public bool UrgenteSpecified
	{
		get
		{
			return urgenteFieldSpecified;
		}
		set
		{
			urgenteFieldSpecified = value;
		}
	}

	[DebuggerNonUserCode]
	public TypeExamen()
	{
	}
}
