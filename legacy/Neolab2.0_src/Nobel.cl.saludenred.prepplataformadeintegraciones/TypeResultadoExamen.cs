using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepplataformadeintegraciones;

[Serializable]
[DesignerCategory("code")]
[XmlType(Namespace = "http://Laboratorio.RayenSalud.cl")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
public class TypeResultadoExamen
{
	private string codigoExamenLOINCField;

	private string descripcionExamenSolicitadoField;

	private string fechaAutorizacionExamenField;

	private string fechaHoraTomaExamenField;

	private string fechaValidacionExamenField;

	private TypeInfAdic[] informacionAdicionalExamenField;

	private string nombreExamenField;

	private TypeProfesional profesionalAutorizaExamenField;

	private TypeProfesional profesionalValidaExamenField;

	private TypeResultadoPrueba[] resultadosPruebasField;

	private int tipoResultadoField;

	[XmlElement(IsNullable = true)]
	public string CodigoExamenLOINC
	{
		get
		{
			return codigoExamenLOINCField;
		}
		set
		{
			codigoExamenLOINCField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string DescripcionExamenSolicitado
	{
		get
		{
			return descripcionExamenSolicitadoField;
		}
		set
		{
			descripcionExamenSolicitadoField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string FechaAutorizacionExamen
	{
		get
		{
			return fechaAutorizacionExamenField;
		}
		set
		{
			fechaAutorizacionExamenField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string FechaHoraTomaExamen
	{
		get
		{
			return fechaHoraTomaExamenField;
		}
		set
		{
			fechaHoraTomaExamenField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string FechaValidacionExamen
	{
		get
		{
			return fechaValidacionExamenField;
		}
		set
		{
			fechaValidacionExamenField = value;
		}
	}

	[XmlArray(IsNullable = true)]
	public TypeInfAdic[] InformacionAdicionalExamen
	{
		get
		{
			return informacionAdicionalExamenField;
		}
		set
		{
			informacionAdicionalExamenField = value;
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

	[XmlElement(IsNullable = true)]
	public TypeProfesional ProfesionalAutorizaExamen
	{
		get
		{
			return profesionalAutorizaExamenField;
		}
		set
		{
			profesionalAutorizaExamenField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public TypeProfesional ProfesionalValidaExamen
	{
		get
		{
			return profesionalValidaExamenField;
		}
		set
		{
			profesionalValidaExamenField = value;
		}
	}

	[XmlArray(IsNullable = true)]
	public TypeResultadoPrueba[] ResultadosPruebas
	{
		get
		{
			return resultadosPruebasField;
		}
		set
		{
			resultadosPruebasField = value;
		}
	}

	public int TipoResultado
	{
		get
		{
			return tipoResultadoField;
		}
		set
		{
			tipoResultadoField = value;
		}
	}

	[DebuggerNonUserCode]
	public TypeResultadoExamen()
	{
	}
}
