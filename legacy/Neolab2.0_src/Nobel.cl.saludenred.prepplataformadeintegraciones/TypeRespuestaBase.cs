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
public class TypeRespuestaBase
{
	private string descripcionField;

	private int estatusField;

	[XmlElement(IsNullable = true)]
	public string Descripcion
	{
		get
		{
			return descripcionField;
		}
		set
		{
			descripcionField = value;
		}
	}

	public int Estatus
	{
		get
		{
			return estatusField;
		}
		set
		{
			estatusField = value;
		}
	}

	[DebuggerNonUserCode]
	public TypeRespuestaBase()
	{
	}
}
