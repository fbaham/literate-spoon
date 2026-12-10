using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepplataformadeintegraciones;

[Serializable]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
[XmlType(Namespace = "http://Laboratorio.RayenSalud.cl")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class TypePaciente
{
	private string fechaNacimientoField;

	private TypeInfAdicPac[] informacionAdicionalPacienteField;

	private string nombresField;

	private string numeroIdentificacionField;

	private int praisField;

	private TypePrevision previsionField;

	private string primerApellidoField;

	private string runField;

	private string runResponsableField;

	private string segundoApellidoField;

	private int sexoField;

	private string telefonoMovilField;

	private string telefonoResidencialField;

	private int tipoIdentificacionField;

	[XmlElement(IsNullable = true)]
	public string FechaNacimiento
	{
		get
		{
			return fechaNacimientoField;
		}
		set
		{
			fechaNacimientoField = value;
		}
	}

	[XmlArray(IsNullable = true)]
	public TypeInfAdicPac[] InformacionAdicionalPaciente
	{
		get
		{
			return informacionAdicionalPacienteField;
		}
		set
		{
			informacionAdicionalPacienteField = value;
		}
	}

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
	public string NumeroIdentificacion
	{
		get
		{
			return numeroIdentificacionField;
		}
		set
		{
			numeroIdentificacionField = value;
		}
	}

	public int Prais
	{
		get
		{
			return praisField;
		}
		set
		{
			praisField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public TypePrevision Prevision
	{
		get
		{
			return previsionField;
		}
		set
		{
			previsionField = value;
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
	public string RunResponsable
	{
		get
		{
			return runResponsableField;
		}
		set
		{
			runResponsableField = value;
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

	public int Sexo
	{
		get
		{
			return sexoField;
		}
		set
		{
			sexoField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string TelefonoMovil
	{
		get
		{
			return telefonoMovilField;
		}
		set
		{
			telefonoMovilField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string TelefonoResidencial
	{
		get
		{
			return telefonoResidencialField;
		}
		set
		{
			telefonoResidencialField = value;
		}
	}

	public int TipoIdentificacion
	{
		get
		{
			return tipoIdentificacionField;
		}
		set
		{
			tipoIdentificacionField = value;
		}
	}

	[DebuggerNonUserCode]
	public TypePaciente()
	{
	}
}
