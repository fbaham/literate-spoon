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
public class TypeResultadoPrueba
{
	private string alertaFueraDeRangoField;

	private string codigoPruebaLOINCField;

	private TypeInfAdic[] informacionAdicionalPruebaField;

	private string nombrePruebaField;

	private string unidadResultadoField;

	private string valorMaximoReferenciaField;

	private string valorMinimoReferenciaField;

	private string valorResultadoField;

	[XmlElement(IsNullable = true)]
	public string AlertaFueraDeRango
	{
		get
		{
			return alertaFueraDeRangoField;
		}
		set
		{
			alertaFueraDeRangoField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string CodigoPruebaLOINC
	{
		get
		{
			return codigoPruebaLOINCField;
		}
		set
		{
			codigoPruebaLOINCField = value;
		}
	}

	[XmlArray(IsNullable = true)]
	public TypeInfAdic[] InformacionAdicionalPrueba
	{
		get
		{
			return informacionAdicionalPruebaField;
		}
		set
		{
			informacionAdicionalPruebaField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string NombrePrueba
	{
		get
		{
			return nombrePruebaField;
		}
		set
		{
			nombrePruebaField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string UnidadResultado
	{
		get
		{
			return unidadResultadoField;
		}
		set
		{
			unidadResultadoField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string ValorMaximoReferencia
	{
		get
		{
			return valorMaximoReferenciaField;
		}
		set
		{
			valorMaximoReferenciaField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string ValorMinimoReferencia
	{
		get
		{
			return valorMinimoReferenciaField;
		}
		set
		{
			valorMinimoReferenciaField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string ValorResultado
	{
		get
		{
			return valorResultadoField;
		}
		set
		{
			valorResultadoField = value;
		}
	}

	[DebuggerNonUserCode]
	public TypeResultadoPrueba()
	{
	}
}
