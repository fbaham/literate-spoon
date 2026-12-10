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
public class TypeParametroBaseConsulta
{
	private string codigoEstablecimientoConsultaField;

	private string fechaHoraMensajeField;

	private string idSitioInformaField;

	private string idSoftwareInformaField;

	private string tipoMensajeField;

	private string versionSoftwareInformaField;

	[XmlElement(IsNullable = true)]
	public string CodigoEstablecimientoConsulta
	{
		get
		{
			return codigoEstablecimientoConsultaField;
		}
		set
		{
			codigoEstablecimientoConsultaField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string FechaHoraMensaje
	{
		get
		{
			return fechaHoraMensajeField;
		}
		set
		{
			fechaHoraMensajeField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string IdSitioInforma
	{
		get
		{
			return idSitioInformaField;
		}
		set
		{
			idSitioInformaField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string IdSoftwareInforma
	{
		get
		{
			return idSoftwareInformaField;
		}
		set
		{
			idSoftwareInformaField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string TipoMensaje
	{
		get
		{
			return tipoMensajeField;
		}
		set
		{
			tipoMensajeField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string VersionSoftwareInforma
	{
		get
		{
			return versionSoftwareInformaField;
		}
		set
		{
			versionSoftwareInformaField = value;
		}
	}

	[DebuggerNonUserCode]
	public TypeParametroBaseConsulta()
	{
	}
}
