using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepplataformadeintegraciones;

[Serializable]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
[DesignerCategory("code")]
[DebuggerStepThrough]
[XmlType(Namespace = "http://Laboratorio.RayenSalud.cl")]
public class TypeOrden
{
	private string codigoDeisEstablecimientoField;

	private TypeDiagnostico diagnosticoField;

	private TypeExamen[] examenesField;

	private string fechaHoraRegistroField;

	private string nombreEstablecimientoField;

	private int numeroOrdenField;

	private TypePaciente pacienteField;

	private TypeProfesional profesionalSolicitaField;

	[XmlElement(IsNullable = true)]
	public string CodigoDeisEstablecimiento
	{
		get
		{
			return codigoDeisEstablecimientoField;
		}
		set
		{
			codigoDeisEstablecimientoField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public TypeDiagnostico Diagnostico
	{
		get
		{
			return diagnosticoField;
		}
		set
		{
			diagnosticoField = value;
		}
	}

	[XmlArray(IsNullable = true)]
	public TypeExamen[] Examenes
	{
		get
		{
			return examenesField;
		}
		set
		{
			examenesField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string FechaHoraRegistro
	{
		get
		{
			return fechaHoraRegistroField;
		}
		set
		{
			fechaHoraRegistroField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string NombreEstablecimiento
	{
		get
		{
			return nombreEstablecimientoField;
		}
		set
		{
			nombreEstablecimientoField = value;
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
	public TypePaciente Paciente
	{
		get
		{
			return pacienteField;
		}
		set
		{
			pacienteField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public TypeProfesional ProfesionalSolicita
	{
		get
		{
			return profesionalSolicitaField;
		}
		set
		{
			profesionalSolicitaField = value;
		}
	}

	[DebuggerNonUserCode]
	public TypeOrden()
	{
	}
}
