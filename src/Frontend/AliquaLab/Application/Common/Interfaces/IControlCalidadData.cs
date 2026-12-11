using AliquaLab.Application.Common.Models;
using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Qué definiciones de lote se leen.</summary>
public enum LoteFiltro
{
    Todos,
    Habilitados,
    PorLote,
}

/// <summary>Cómo se eligen las mediciones que se listan.</summary>
public enum MedicionFiltro
{
    Todas,
    PorExamen,
    PorLote,
}

/// <summary>Examen que se puede controlar (<c>examenesdefL.controlable = 1</c>).</summary>
public sealed record ExamenControlable(string Codigo, string Nombre, string Compacto);

/// <summary>Serie con mediciones en un período: un examen y un lote.</summary>
public sealed record SerieControl(string Examen, string Nivel, string Lote, string Seccion, string Tecnica);

/// <summary>Cambio sobre una medición al revisar una serie: se elimina o se deshabilita (nunca se vuelve a habilitar).</summary>
public sealed record RevisionMedicion(int Fecha, int Linea, bool Eliminar, bool Deshabilitar);

/// <summary>Lo que se graba al guardar los exámenes de un lote.</summary>
public sealed record LoteGrupoGuardado
{
    public string Lote { get; init; } = string.Empty;

    public string Alias { get; init; } = string.Empty;

    public string Nivel { get; init; } = string.Empty;

    public string Seccion { get; init; } = string.Empty;

    public string Vencimiento { get; init; } = string.Empty;

    public bool Habilitado { get; init; }

    /// <summary>Fecha de creación <c>AAAAMMDD</c> para los exámenes nuevos.</summary>
    public int Fecha { get; init; }

    /// <summary>El lote no debe existir.</summary>
    public bool Nuevo { get; init; }

    /// <summary>Un examen por fila: código, sigla, inferior, superior, media y desviación.</summary>
    public IReadOnlyList<LoteControl> Examenes { get; init; } = [];

    /// <summary>Códigos de examen que se quitan del lote.</summary>
    public IReadOnlyList<string> Quitar { get; init; } = [];
}

/// <summary>Resultado de un examen en una fecha para un lote.</summary>
public sealed record DiaControlGuardado
{
    public string Lote { get; init; } = string.Empty;

    public int Fecha { get; init; }

    public int Hora { get; init; }

    public string Nivel { get; init; } = string.Empty;

    public string Seccion { get; init; } = string.Empty;

    /// <summary>Si es verdadero el lote no puede tener ya resultados ese día.</summary>
    public bool Nuevo { get; init; }

    /// <summary>Fecha de creación <c>AAAAMMDD</c> para los exámenes que aún no están definidos en el lote.</summary>
    public int FechaDefinicion { get; init; }

    public IReadOnlyList<DiaControlFila> Filas { get; init; } = [];
}

/// <param name="Examen">Código del examen.</param>
/// <param name="Tecnica">Sigla de la definición si hay que crearla (la primera letra del examen en el legacy).</param>
/// <param name="Eliminar">Quita la medición (solo cuando no es <see cref="DiaControlGuardado.Nuevo"/>).</param>
public sealed record DiaControlFila(
    string Examen, int Linea, string Valor, string Obs, bool Habilitado, string Tecnica, bool Eliminar);

/// <summary>Perfil de controles que se guarda.</summary>
public sealed record PerfilControlGuardado(string? Codigo, string Nombre, IReadOnlyList<string> Examenes);

/// <summary>Datos de <c>controlesdefL</c>, <c>controlesdetL</c>, <c>controlesrefL</c>, <c>controlesgruL</c>, los perfiles de control de <c>examenesgruL</c> y la numeración de <c>instanciasdefL</c>.</summary>
/// <remarks>Las tablas no tienen claves: cada método asume lo que dice y, si una fila está repetida, las escrituras afectan a todas las copias.</remarks>
public interface IControlCalidadData
{
    /// <summary>Secciones habilitadas para controlar (<c>elementosdetL</c>, elemento 2 con <c>selecto = 1</c>), por nombre.</summary>
    Task<IReadOnlyList<LookupItem>> ListSectionsAsync(CancellationToken cancellationToken = default);

    /// <summary>Exámenes controlables, por nombre; con sección solo los de ella.</summary>
    Task<IReadOnlyList<ExamenControlable>> ListControllableExamsAsync(string? section, CancellationToken cancellationToken = default);

    /// <summary>Números de lote sin repetir, del más reciente al más antiguo.</summary>
    Task<IReadOnlyList<string>> ListLoteNamesAsync(CancellationToken cancellationToken = default);

    /// <summary>Lotes con alias asignado, filtrados por examen si se indica (<c>LeerAlias</c>); un par por lote.</summary>
    Task<IReadOnlyList<(string Lote, string Alias)>> ListLoteAliasesAsync(string? exam, CancellationToken cancellationToken = default);

    /// <summary>Definiciones de lote. Por lote ordena por fecha; si no, del más reciente al más antiguo.</summary>
    Task<IReadOnlyList<LoteControl>> ListLoteDefinitionsAsync(LoteFiltro filter, string? lote, CancellationToken cancellationToken = default);

    /// <summary>Definiciones de un lote ordenadas por sigla de la técnica.</summary>
    Task<IReadOnlyList<LoteControl>> ListLoteExamsAsync(string lote, CancellationToken cancellationToken = default);

    /// <summary>Definiciones con límites: todas o las de un examen, ordenadas por fecha, lote, examen y nivel.</summary>
    Task<IReadOnlyList<LoteControl>> ListDefinitionsAsync(string? exam, CancellationToken cancellationToken = default);

    Task<LoteControl?> FindLoteDefinitionAsync(string exam, string lote, CancellationToken cancellationToken = default);

    /// <summary>Lote cuyo alias es <paramref name="alias"/>; nulo si no hay.</summary>
    Task<string?> FindLoteByAliasAsync(string alias, CancellationToken cancellationToken = default);

    /// <summary>Nivel de la primera definición del lote; vacío si no existe.</summary>
    Task<string> FindLoteLevelAsync(string lote, CancellationToken cancellationToken = default);

    /// <summary>Crea o modifica la definición de un examen en un lote (por examen y lote).</summary>
    Task SaveLoteExamAsync(LoteControl definition, int creationDate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Guarda los exámenes de un lote en una transacción: crea los nuevos, modifica los que ya están y quita los
    /// indicados.
    /// </summary>
    /// <exception cref="Exceptions.ConflictException">El lote ya existe (si es nuevo) o el alias es de otro lote.</exception>
    Task SaveLoteGroupAsync(LoteGrupoGuardado group, CancellationToken cancellationToken = default);

    /// <summary>Quita un examen de un lote (la definición; las mediciones quedan).</summary>
    /// <exception cref="Exceptions.NotFoundException">No existe.</exception>
    Task DeleteLoteExamAsync(string exam, string lote, CancellationToken cancellationToken = default);

    /// <summary>Cambia el número de un lote en sus definiciones y mediciones.</summary>
    /// <exception cref="Exceptions.NotFoundException">El lote no existe.</exception>
    /// <exception cref="Exceptions.ConflictException">El nuevo número ya existe.</exception>
    Task RenameLoteAsync(string lote, string newLote, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MedicionControl>> ListMeasurementsAsync(
        int from, int to, MedicionFiltro filter, string? exam, string? lote, CancellationToken cancellationToken = default);

    Task<MedicionControl?> FindMeasurementAsync(int date, string lote, string exam, int line, CancellationToken cancellationToken = default);

    /// <summary>
    /// Crea o modifica una medición. Con línea 0 toma la siguiente del día, examen y lote. Devuelve la línea.
    /// </summary>
    Task<int> SaveMeasurementAsync(MedicionControl measurement, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">No existe.</exception>
    Task DeleteMeasurementAsync(int date, string lote, string exam, int line, CancellationToken cancellationToken = default);

    /// <summary>Mediciones del lote en una fecha, por examen y línea.</summary>
    Task<IReadOnlyList<MedicionControl>> ListDayAsync(string lote, int date, CancellationToken cancellationToken = default);

    /// <summary>Graba los resultados de un lote en un día en una transacción.</summary>
    /// <exception cref="Exceptions.ConflictException">El lote ya tiene resultados ese día (si es nuevo).</exception>
    Task SaveDayAsync(DiaControlGuardado day, CancellationToken cancellationToken = default);

    /// <summary>Elimina o deshabilita mediciones de una serie en una transacción.</summary>
    Task ReviewAsync(string lote, string exam, IReadOnlyList<RevisionMedicion> changes, CancellationToken cancellationToken = default);

    /// <summary>Mediciones habilitadas de la serie entre dos fechas, por fecha y línea.</summary>
    Task<IReadOnlyList<MedicionControl>> ListEnabledMeasurementsAsync(
        string exam, string lote, int from, int to, CancellationToken cancellationToken = default);

    /// <summary>Fechas con mediciones habilitadas de la serie, sin repetir y ascendentes.</summary>
    Task<IReadOnlyList<int>> ListEnabledDaysAsync(string exam, string lote, CancellationToken cancellationToken = default);

    /// <summary>Primera y última fecha con mediciones de la serie, estén o no habilitadas.</summary>
    Task<(int? First, int? Last)> FindMeasurementRangeAsync(string exam, string lote, CancellationToken cancellationToken = default);

    /// <summary>Series de una sección con mediciones en el período (lotes habilitados).</summary>
    Task<IReadOnlyList<SerieControl>> ListSeriesBySectionAsync(string section, int from, int to, CancellationToken cancellationToken = default);

    /// <summary>Series de un lote con mediciones en el período (definiciones habilitadas).</summary>
    Task<IReadOnlyList<SerieControl>> ListSeriesByLoteAsync(string lote, int from, int to, CancellationToken cancellationToken = default);

    /// <summary>Graba una ranura de límite; con <paramref name="makeDefault"/> la deja como predeterminada.</summary>
    /// <exception cref="Exceptions.NotFoundException">No existe la definición del lote.</exception>
    Task SaveLimitAsync(string exam, string lote, LimiteControl limit, bool makeDefault, CancellationToken cancellationToken = default);

    /// <summary>Vacía una ranura de límite. No cambia cuál es la predeterminada.</summary>
    Task ClearLimitAsync(string exam, string lote, int index, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SesgoControl>> ListBiasesAsync(string? exam, CancellationToken cancellationToken = default);

    /// <summary>Sesgo vigente a la fecha: el de mayor fecha de inicio que no la supere.</summary>
    Task<SesgoControl?> FindBiasAsync(string exam, int date, CancellationToken cancellationToken = default);

    /// <summary>Crea un sesgo, o modifica el que empieza en <paramref name="previousStart"/>.</summary>
    /// <exception cref="Exceptions.NotFoundException">No existe el que se modifica.</exception>
    /// <exception cref="Exceptions.ConflictException">Ya hay otro que empieza ese día.</exception>
    Task SaveBiasAsync(SesgoControl bias, int? previousStart, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">No existe.</exception>
    Task DeleteBiasAsync(string exam, int start, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ReferenciaVariacion>> ListReferencesAsync(string? exam, CancellationToken cancellationToken = default);

    Task<ReferenciaVariacion?> FindReferenceAsync(string exam, CancellationToken cancellationToken = default);

    /// <summary>Crea o modifica la variación aceptada del examen.</summary>
    Task SaveReferenceAsync(ReferenciaVariacion reference, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">No existe.</exception>
    Task DeleteReferenceAsync(string exam, CancellationToken cancellationToken = default);

    /// <summary><c>parametrosgloL.preferencia</c>; nulo si no hay fila o no tiene valor.</summary>
    Task<int?> GetPreferenceAsync(CancellationToken cancellationToken = default);

    Task SavePreferenceAsync(int code, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PerfilControl>> ListProfilesAsync(CancellationToken cancellationToken = default);

    /// <summary>Crea (sin código) o modifica un perfil de controles. Devuelve el código.</summary>
    /// <exception cref="Exceptions.ConflictException">El nombre ya lo usa otro perfil.</exception>
    /// <exception cref="Exceptions.NotFoundException">No existe el perfil que se modifica.</exception>
    Task<string> SaveProfileAsync(PerfilControlGuardado profile, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">No existe.</exception>
    Task DeleteProfileAsync(string code, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EtiquetaControl>> ListLabelsAsync(CancellationToken cancellationToken = default);

    /// <summary>Crea (sin código) o modifica una etiqueta. Devuelve el código.</summary>
    /// <exception cref="Exceptions.NotFoundException">No existe la etiqueta que se modifica.</exception>
    Task<string> SaveLabelAsync(EtiquetaControl label, CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">No existe.</exception>
    Task DeleteLabelAsync(string code, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<NumeracionControl>> ListNumberingAsync(CancellationToken cancellationToken = default);

    /// <exception cref="Exceptions.NotFoundException">No existe la instancia.</exception>
    Task SaveNumberingAsync(NumeracionControl numbering, CancellationToken cancellationToken = default);
}
