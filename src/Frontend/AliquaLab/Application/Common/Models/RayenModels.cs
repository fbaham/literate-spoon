namespace AliquaLab.Application.Common.Models;

// Contrato del servicio Laboratorio de Rayen / Salud en Red. Los nombres de las clases y propiedades son los nombres XML
// y el orden de declaración es el orden en que se envían: no renombrar ni reordenar.
// Llevan datos de pacientes: son clases y no records para que ToString() no los exponga.

public sealed class TypeParametroBaseConsulta
{
    public string? CodigoEstablecimientoConsulta { get; init; }
    public string? FechaHoraMensaje { get; init; }
    public string? IdSitioInforma { get; init; }
    public string? IdSoftwareInforma { get; init; }
    public string? TipoMensaje { get; init; }
    public string? VersionSoftwareInforma { get; init; }
}

public sealed class TypeRespuestaBase
{
    public string? Descripcion { get; init; }
    public int Estatus { get; init; }
}

public sealed class TypeDiagnostico
{
    public string? CodigoDiagnostico { get; init; }
    public string? DescripcionDiagnostico { get; init; }
    public string? Observacion { get; init; }
}

public sealed class TypeExamen
{
    public string? CodigoFonasa { get; init; }
    public string? CodigoLOINC { get; init; }
    public string? NombreExamen { get; init; }
    public int NumeroExamenRayen { get; init; }
    public string? Observacion { get; init; }
    public bool? Urgente { get; init; }
}

public sealed class TypeInfAdic
{
    public string? Nombre { get; init; }
    public string? Valor { get; init; }
}

public sealed class TypeInfAdicPac
{
    public string? Nombre { get; init; }
    public string? Valor { get; init; }
}

public sealed class TypePrevision
{
    public string? ConvenioPrevisional { get; init; }
    public string? InstitucionPrevisional { get; init; }
    public string? TipoBeneficiario { get; init; }
}

public sealed class TypeProfesional
{
    public string? Nombres { get; init; }
    public string? PrimerApellido { get; init; }
    public string? Run { get; init; }
    public string? SegundoApellido { get; init; }
    public string? TipoProfesional { get; init; }
}

public sealed class TypePaciente
{
    public string? FechaNacimiento { get; init; }
    public IReadOnlyList<TypeInfAdicPac>? InformacionAdicionalPaciente { get; init; }
    public string? Nombres { get; init; }
    public string? NumeroIdentificacion { get; init; }
    public int Prais { get; init; }
    public TypePrevision? Prevision { get; init; }
    public string? PrimerApellido { get; init; }
    public string? Run { get; init; }
    public string? RunResponsable { get; init; }
    public string? SegundoApellido { get; init; }
    public int Sexo { get; init; }
    public string? TelefonoMovil { get; init; }
    public string? TelefonoResidencial { get; init; }
    public int TipoIdentificacion { get; init; }
}

public sealed class TypeOrden
{
    public string? CodigoDeisEstablecimiento { get; init; }
    public TypeDiagnostico? Diagnostico { get; init; }
    public IReadOnlyList<TypeExamen>? Examenes { get; init; }
    public string? FechaHoraRegistro { get; init; }
    public string? NombreEstablecimiento { get; init; }
    public int NumeroOrden { get; init; }
    public TypePaciente? Paciente { get; init; }
    public TypeProfesional? ProfesionalSolicita { get; init; }
}

public sealed class TypeResultadoPrueba
{
    public string? AlertaFueraDeRango { get; init; }
    public string? CodigoPruebaLOINC { get; init; }
    public IReadOnlyList<TypeInfAdic>? InformacionAdicionalPrueba { get; init; }
    public string? NombrePrueba { get; init; }
    public string? UnidadResultado { get; init; }
    public string? ValorMaximoReferencia { get; init; }
    public string? ValorMinimoReferencia { get; init; }
    public string? ValorResultado { get; init; }
}

public sealed class TypeResultadoExamen
{
    public string? CodigoExamenLOINC { get; init; }
    public string? DescripcionExamenSolicitado { get; init; }
    public string? FechaAutorizacionExamen { get; init; }

    /// <summary>No existe en los contratos antiguos; se omite según la configuración del ambiente.</summary>
    public string? FechaHoraTomaExamen { get; init; }

    public string? FechaValidacionExamen { get; init; }
    public IReadOnlyList<TypeInfAdic>? InformacionAdicionalExamen { get; init; }
    public string? NombreExamen { get; init; }
    public TypeProfesional? ProfesionalAutorizaExamen { get; init; }
    public TypeProfesional? ProfesionalValidaExamen { get; init; }
    public IReadOnlyList<TypeResultadoPrueba>? ResultadosPruebas { get; init; }
    public int TipoResultado { get; init; }
}

public sealed class TypeResultadoOrden
{
    public string? FechaHoraEnvio { get; init; }
    public int NumeroOrden { get; init; }
    public TypePaciente? Paciente { get; init; }
    public TypeProfesional? ProfesionalSolicita { get; init; }
    public IReadOnlyList<TypeResultadoExamen>? ResultadoExamenes { get; init; }
}

public sealed class ParametroObtenerOrdenPorNumero
{
    public int NumeroOrden { get; init; }
    public TypeParametroBaseConsulta? ParametroBaseConsulta { get; init; }
}

public sealed class ParametroObtenerOrdenPorPaciente
{
    public string? Identificacion { get; init; }
    public TypeParametroBaseConsulta? ParametroBaseConsulta { get; init; }
    public int TipoIdentificacion { get; init; }
}

public sealed class ParametroObtenerOrdenesXFecha
{
    public string? FechaInicio { get; init; }
    public string? FechaTermino { get; init; }
    public TypeParametroBaseConsulta? ParametroBaseConsulta { get; init; }
}

public sealed class ParametroNotificarAceptacionOrden
{
    public IReadOnlyList<string>? ExamenesAceptados { get; init; }
    public int NumeroOrden { get; init; }
    public TypeParametroBaseConsulta? ParametroBaseConsulta { get; init; }
}

public sealed class ParametroNotificarRechazoOrden
{
    public IReadOnlyList<string>? ExamenesRechazados { get; init; }
    public int NumeroOrden { get; init; }
    public TypeParametroBaseConsulta? ParametroBaseConsulta { get; init; }
}

public sealed class ParametroNotificarPreInforme
{
    public TypeParametroBaseConsulta? ParametroBaseConsulta { get; init; }
    public TypeResultadoOrden? ResultadosOrden { get; init; }
}

public sealed class ParametroNotificarResultados
{
    public TypeParametroBaseConsulta? ParametroBaseConsulta { get; init; }
    public TypeResultadoOrden? ResultadosOrden { get; init; }
}

public sealed class RespuestaObtenerOrdenPorNumero
{
    public IReadOnlyList<TypeOrden>? Ordenes { get; init; }
    public TypeRespuestaBase RespuestaBase { get; init; } = new();
}

public sealed class RespuestaObtenerOrdenPorPaciente
{
    public IReadOnlyList<TypeOrden>? Ordenes { get; init; }
    public TypeRespuestaBase RespuestaBase { get; init; } = new();
}

public sealed class RespuestaObtenerOrdenesXFecha
{
    public IReadOnlyList<int>? NumerosOrden { get; init; }
    public TypeRespuestaBase RespuestaBase { get; init; } = new();
}

public sealed class RespuestaNotificarAceptacionOrden
{
    public TypeRespuestaBase RespuestaBase { get; init; } = new();
}

public sealed class RespuestaNotificarRechazoOrden
{
    public TypeRespuestaBase RespuestaBase { get; init; } = new();
}

public sealed class RespuestaNotificarPreInforme
{
    public TypeRespuestaBase RespuestaBase { get; init; } = new();
}

public sealed class RespuestaNotificarResultados
{
    public TypeRespuestaBase RespuestaBase { get; init; } = new();
}
