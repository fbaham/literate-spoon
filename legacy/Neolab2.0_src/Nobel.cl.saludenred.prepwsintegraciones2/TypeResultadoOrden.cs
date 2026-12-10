using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Nobel.cl.saludenred.prepwsintegraciones2;

[Serializable]
[XmlType(Namespace = "http://Laboratorio.Saydex.cl")]
[DebuggerStepThrough]
[GeneratedCode("System.Xml", "2.0.50727.9031")]
[DesignerCategory("code")]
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
