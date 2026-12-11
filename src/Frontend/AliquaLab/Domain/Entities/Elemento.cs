namespace AliquaLab.Domain.Entities;

/// <summary>Datos comunes de un elemento (<c>elementos1L</c> y <c>elementosdetL</c>).</summary>
public record Elemento
{
    public string Codigo { get; init; } = string.Empty;

    public string Nombre { get; init; } = string.Empty;

    /// <summary>Identificación o descripción corta (<c>compacto</c>).</summary>
    public string Compacto { get; init; } = string.Empty;

    public bool Habilitado { get; init; }
}

/// <summary>Elemento 1, el centro o procedencia (<c>elementos1L</c>), con la configuración de <c>Menu61</c>.</summary>
public sealed record Centro : Elemento
{
    /// <summary>En el legacy se guarda en la columna <c>sigla</c>.</summary>
    public bool SoloIngresoRemoto { get; init; }

    public bool Selecto { get; init; }

    public bool Apartado { get; init; }

    /// <summary><c>inicial</c>.</summary>
    public int CorrelativoBase { get; init; }

    /// <summary><c>cupo</c>.</summary>
    public int Rango { get; init; }

    /// <summary><c>alternativa</c>.</summary>
    public int Salto { get; init; }

    /// <summary>Formato de informe propio; 0 usa el global.</summary>
    public int Formato { get; init; }

    /// <summary>Formato web propio; 0 usa el global.</summary>
    public int FormatoWeb { get; init; }

    public ModoPendientesWeb PendientesCopia1 { get; init; }

    public ModoPendientesWeb PendientesCopia2 { get; init; }

    public bool UsaCopia2Web { get; init; }

    /// <summary>La copia 2 web excluye los exámenes restrictivos.</summary>
    public bool ExcluyeRestrictivos { get; init; }

    /// <summary>A qué prestaciones alcanza el centro (<c>grupo</c>).</summary>
    public AlcancePrestaciones Alcance { get; init; }

    /// <summary>Códigos de examen de <see cref="Alcance"/> (<c>asociado1</c> a <c>asociado50</c>).</summary>
    public IReadOnlyList<string> Examenes { get; init; } = [];
}

/// <summary>El valor es el dígito que se guarda en <c>comportamientoweb</c>.</summary>
public enum ModoPendientesWeb
{
    NoInformar = 0,
    PrimeraPagina = 1,
    UltimaPagina = 2,
    ArchivoAparte = 3,
    EnviarEnCero = 4,
    ComoResultado = 5,
}

/// <summary>El valor es el que se guarda en <c>elementos1L.grupo</c>.</summary>
public enum AlcancePrestaciones
{
    Todas = 0,
    TodasMenosLasMarcadas = 1,
    SoloLasMarcadas = 2,
}

/// <summary>Para qué se usan las prestaciones asociadas (<c>elementosdefL.asociados</c>).</summary>
public enum UsoAsociados
{
    SinDefinir,
    Ingreso,
    Etiquetas,
    Recepcion,
}

/// <summary>Nombre que el laboratorio le da a un tipo de elemento (<c>elementosdefL</c>).</summary>
public sealed record DefinicionElemento(string Nombre, string Plural, UsoAsociados Asociados);

/// <summary>Agrupación de centros (<c>agrupacionesL</c> con <c>numero = 1</c>).</summary>
public sealed record AgrupacionCentros
{
    /// <summary>Lo asigna el sistema al crear la agrupación.</summary>
    public string Codigo { get; init; } = string.Empty;

    public string Nombre { get; init; } = string.Empty;

    /// <summary>Se guarda en la columna <c>asociado</c>.</summary>
    public string Cupos { get; init; } = string.Empty;

    /// <summary>Se guarda en la columna <c>subcarpeta</c>.</summary>
    public string Ubicacion { get; init; } = string.Empty;

    /// <summary>Códigos de los centros (<c>contenido</c>, de a 5 caracteres).</summary>
    public IReadOnlyList<string> Centros { get; init; } = [];
}
