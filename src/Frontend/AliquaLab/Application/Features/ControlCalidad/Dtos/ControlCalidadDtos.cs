using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Services;

namespace AliquaLab.Application.Features.ControlCalidad.Dtos;

/// <summary>Definición de un examen en un lote (pestaña individual de <c>Ventana_Lotes</c>).</summary>
public sealed record LoteExamenInput
{
    public string Lote { get; init; } = string.Empty;

    /// <summary>Código del examen.</summary>
    public string Examen { get; init; } = string.Empty;

    /// <summary>Si queda vacío se usa "Normal".</summary>
    public string Nivel { get; init; } = string.Empty;

    public bool Habilitado { get; init; } = true;

    public DateOnly? Vencimiento { get; init; }

    public string Inferior { get; init; } = string.Empty;

    public string Superior { get; init; } = string.Empty;

    public string Media { get; init; } = string.Empty;

    public string Desviacion { get; init; } = string.Empty;

    /// <summary>Código de la sección.</summary>
    public string Seccion { get; init; } = string.Empty;

    public string Tecnica { get; init; } = string.Empty;
}

/// <param name="Examen">Código del examen.</param>
public sealed record LoteGrupoExamen(string Examen, string Tecnica, string Inferior, string Superior, string Media, string Desviacion);

/// <summary>Un lote con todos sus exámenes (pestaña por lote de <c>Ventana_Lotes</c>).</summary>
public sealed record LoteGrupoInput
{
    public string Lote { get; init; } = string.Empty;

    /// <summary>Si queda vacío se usa el número de lote.</summary>
    public string Alias { get; init; } = string.Empty;

    /// <summary>Si queda vacío se usa "Normal".</summary>
    public string Nivel { get; init; } = string.Empty;

    /// <summary>Código de la sección.</summary>
    public string Seccion { get; init; } = string.Empty;

    public DateOnly? Vencimiento { get; init; }

    public bool Habilitado { get; init; } = true;

    /// <summary>El lote aún no debe existir.</summary>
    public bool Nuevo { get; init; }

    public IReadOnlyList<LoteGrupoExamen> Examenes { get; init; } = [];

    /// <summary>Códigos de examen que se quitan de un lote existente.</summary>
    public IReadOnlyList<string> Quitar { get; init; } = [];
}

/// <summary>Definición de un lote para mostrar.</summary>
public sealed record LoteDto(
    string Lote,
    string Alias,
    string Examen,
    string ExamenNombre,
    string Nivel,
    bool Habilitado,
    string Vencimiento,
    string Inferior,
    string Superior,
    string Media,
    string Desviacion,
    string Seccion,
    string SeccionNombre,
    string Tecnica);

/// <summary>Medición para mostrar.</summary>
public sealed record MedicionDto(
    DateOnly Fecha,
    string Lote,
    string Examen,
    string ExamenNombre,
    string Nivel,
    int Linea,
    string Valor,
    string Obs,
    bool Habilitado);

/// <summary>Medición que se ingresa o modifica (pestaña individual de <c>Ventana_Controles</c>).</summary>
public sealed record MedicionInput
{
    public DateOnly Fecha { get; init; }

    public string Lote { get; init; } = string.Empty;

    /// <summary>Código del examen.</summary>
    public string Examen { get; init; } = string.Empty;

    /// <summary>Sin línea, se toma la siguiente del día, examen y lote.</summary>
    public int? Linea { get; init; }

    public string Valor { get; init; } = string.Empty;

    public string Obs { get; init; } = string.Empty;

    public bool Habilitado { get; init; } = true;
}

public sealed record MedicionClave(DateOnly Fecha, string Lote, string Examen, int Linea);

/// <summary>Resultado de un examen en la pestaña por lote de <c>Ventana_Controles</c>.</summary>
public sealed record DiaControlFilaDto(string Examen, string ExamenNombre, int Linea, string Valor, string Obs, bool Habilitado);

/// <summary>Resultados de un lote en una fecha; si no hay ninguno, una fila vacía por cada examen del lote.</summary>
public sealed record DiaControlDto(string Lote, DateOnly Fecha, string Nivel, string Seccion, bool Existente, IReadOnlyList<DiaControlFilaDto> Filas);

public sealed record DiaControlFilaInput(string Examen, int Linea, string Valor, string Obs, bool Habilitado, bool Eliminar = false);

/// <summary>Resultados de un lote en un día.</summary>
public sealed record DiaControlInput
{
    public string Lote { get; init; } = string.Empty;

    public DateOnly Fecha { get; init; }

    /// <summary>Hora de los resultados; se graba como <c>HHMM</c>.</summary>
    public TimeOnly Hora { get; init; }

    /// <summary>Si queda vacío se usa "Normal".</summary>
    public string Nivel { get; init; } = string.Empty;

    /// <summary>Código de la sección, para los exámenes que aún no están definidos en el lote.</summary>
    public string Seccion { get; init; } = string.Empty;

    /// <summary>Resultados nuevos: el lote no puede tener ya resultados ese día.</summary>
    public bool Nuevo { get; init; }

    public IReadOnlyList<DiaControlFilaInput> Filas { get; init; } = [];
}

/// <summary>Cambio de una medición al revisar una serie (<see cref="RevisionMedicionInput.Eliminar"/> tiene prioridad sobre deshabilitar).</summary>
public sealed record RevisionMedicionInput(DateOnly Fecha, int Linea, bool Eliminar, bool Deshabilitar);

/// <summary>Límite con nombre de una definición (una fila de <c>Ventana_Limites</c>).</summary>
public sealed record LimiteDto(
    int Indice,
    string Lote,
    string Examen,
    string ExamenNombre,
    string Nivel,
    string Nombre,
    string Inferior,
    string Superior,
    string Media,
    string Desviacion,
    string Vencimiento,
    int Predeterminado,
    string Tecnica)
{
    /// <summary>La ranura es la predeterminada (el legacy marcaba "predeterminado" solo si valía 1, aunque la ranura fuera otra).</summary>
    public bool EsPredeterminado => Predeterminado == Indice;
}

/// <summary>Límite que se graba (<c>Ventana_Limites.BAceptar</c>).</summary>
public sealed record LimiteInput
{
    public string Lote { get; init; } = string.Empty;

    /// <summary>Código del examen.</summary>
    public string Examen { get; init; } = string.Empty;

    /// <summary>Ranura de 1 a 10; sin valor, la 1.</summary>
    public int? Indice { get; init; }

    /// <summary>Primer día de las mediciones con que se calculó; va en el nombre.</summary>
    public DateOnly Desde { get; init; }

    public DateOnly Hasta { get; init; }

    /// <summary>Cantidad de muestras, para el nombre; si no es un número se usa 00.</summary>
    public string? Muestras { get; init; }

    public string Sigla { get; init; } = string.Empty;

    public string Inferior { get; init; } = string.Empty;

    public string Superior { get; init; } = string.Empty;

    public string Media { get; init; } = string.Empty;

    public string Desviacion { get; init; } = string.Empty;

    /// <summary>Deja la ranura como la predeterminada de la definición.</summary>
    public bool Predeterminado { get; init; } = true;
}

/// <summary>Cómo se calcula un límite nuevo a partir de las mediciones.</summary>
public enum CalculoLimite
{
    /// <summary>Media, desviación y límites superior e inferior (<c>BCalcular</c>).</summary>
    Completo,

    /// <summary>Solo media y desviación (<c>BCalcularM</c>).</summary>
    MediaDesviacion,
}

/// <summary>Límite calculado y las mediciones habilitadas con que se calculó.</summary>
public sealed record CalculoLimiteResult(LimiteCalculado? Calculo, IReadOnlyList<MedicionDto> Mediciones);

public sealed record SesgoDto(string Examen, string ExamenNombre, DateOnly FechaInicio, string Valor, string Obs);

public sealed record SesgoInput(string Examen, DateOnly FechaInicio, string Valor, string Obs);

public sealed record ReferenciaDto(string Examen, string ExamenNombre, string CvaMax, string ErrorMax, string CvbMin, string CvbMax);

/// <summary>Serie para la estadística: un examen y un lote con mediciones en el período.</summary>
public sealed record SerieDto(string Examen, string ExamenNombre, string Nivel, string Lote, string Alias, string Seccion, string Tecnica);

/// <summary>Qué estadística se pide.</summary>
public sealed record AnalisisRequest
{
    /// <summary>Código del examen.</summary>
    public string Examen { get; init; } = string.Empty;

    /// <summary>Número de lote (no el alias).</summary>
    public string Lote { get; init; } = string.Empty;

    public DateOnly Desde { get; init; }

    public DateOnly Hasta { get; init; }

    public AgrupacionDiaria Agrupacion { get; init; } = AgrupacionDiaria.Todas;

    /// <summary>Con qué media y desviación se evalúan las reglas.</summary>
    public ReferenciaEstadistica Referencia { get; init; } = ReferenciaEstadistica.Proveedor;

    /// <summary>Nombre del límite fijo; vacío usa el predeterminado de la definición.</summary>
    public string? Limite { get; init; }
}

public sealed record AnalisisDto(
    string Examen,
    string ExamenNombre,
    string Lote,
    string Alias,
    string Nivel,
    string Limite,
    PreferenciaControl Preferencia,
    EstadisticaControl Estadistica);

/// <summary>Rango de fechas con mediciones de una serie.</summary>
public sealed record RangoMedicionesDto(DateOnly? Primera, DateOnly? Ultima);

public sealed record PerfilControlDto(string Codigo, string Nombre, IReadOnlyList<LookupItemExamen> Examenes);

public sealed record LookupItemExamen(string Codigo, string Nombre);

public sealed record PerfilControlInput(string? Codigo, string Nombre, IReadOnlyList<string> Examenes);

public sealed record EtiquetaControlDto(string Codigo, string Perfil, string PerfilNombre, string Nivel, string CodigoBarra);

/// <summary>Etiqueta de un lote para un perfil; el código de barras son el prefijo del nivel y el número de lote.</summary>
public sealed record EtiquetaControlInput(string? Codigo, string Perfil, string Nivel, string CodigoBarra);

/// <summary>Sugerencia de código de barras para un lote numérico.</summary>
public sealed record SugerenciaEtiquetaDto(string Nivel, string? Prefijo, string Lote);

/// <summary>Números de control de un equipo.</summary>
public sealed record NumeracionControlDto(
    int Instancia,
    string InstanciaNombre,
    string Analizador,
    int Numero,
    string Control1,
    string Control2,
    string Control3,
    string Perfil,
    string PerfilNombre);

public sealed record NumeracionControlInput(int Instancia, string Control1, string Control2, string Control3, string Perfil);
