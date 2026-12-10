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
public class TypeResultadoOrden
{
	private string fechaHoraEnvioField;

	private int numeroOrdenField;

	private TypePaciente pacienteField;

	private TypeProfesional profesionalSolicitaField;

	private TypeResultadoExamen[] resultadoExamenesField;

	[XmlElement(IsNullable = true)]
	public string FechaHoraEnvio
	{
		get
		{
			return fechaHoraEnvioField;
		}
		set
		{
			fechaHoraEnvioField = value;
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

	[XmlArray(IsNullable = true)]
	public TypeResultadoExamen[] ResultadoExamenes
	{
		get
		{
			return resultadoExamenesField;
		}
		set
		{
			resultadoExamenesField = value;
		}
	}

	[DebuggerNonUserCode]
	public TypeResultadoOrden()
	{
	}
}
