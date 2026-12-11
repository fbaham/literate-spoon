using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Features.ControlCalidad.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Services;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Control de calidad (<c>Menu44_ControldeCalidad</c> y las ventanas Lotes, Controles, Límites, Sesgos, Perfiles y
/// Números de controles). Todos los métodos exigen acceso al módulo de control de calidad.
/// </summary>
/// <exception cref="Exceptions.ForbiddenAccessException">El usuario no puede abrir el módulo.</exception>
/// <exception cref="Exceptions.ValidationException">Los datos no son válidos.</exception>
public interface IControlCalidadService
{
    // Catálogos

    /// <summary>Secciones habilitadas para controlar.</summary>
    Task<IReadOnlyList<LookupItem>> GetSectionsAsync(CancellationToken cancellationToken = default);

    /// <summary>Exámenes controlables; con sección, solo los de ella.</summary>
    Task<IReadOnlyList<ExamenControlable>> GetExamsAsync(string? section = null, CancellationToken cancellationToken = default);

    /// <summary>Números de lote, del más reciente al más antiguo.</summary>
    Task<IReadOnlyList<string>> GetLotesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lotes con su alias (solo los que tienen uno; la estadística los elige por alias), filtrados por examen si se indica.
    /// </summary>
    Task<IReadOnlyList<(string Lote, string Alias)>> GetLoteAliasesAsync(string? exam = null, CancellationToken cancellationToken = default);

    // Lotes (Ventana_Lotes)

    Task<IReadOnlyList<LoteDto>> GetLoteDefinitionsAsync(LoteFiltro filter, string? lote = null, CancellationToken cancellationToken = default);

    /// <summary>Exámenes de un lote, por sigla.</summary>
    Task<IReadOnlyList<LoteDto>> GetLoteExamsAsync(string lote, CancellationToken cancellationToken = default);

    /// <summary>Crea o modifica un examen de un lote.</summary>
    Task SaveLoteExamAsync(LoteExamenInput input, CancellationToken cancellationToken = default);

    /// <summary>Guarda un lote con sus exámenes en una transacción.</summary>
    /// <exception cref="Exceptions.ConflictException">El lote ya existe (si es nuevo) o el alias es de otro lote.</exception>
    Task SaveLoteGroupAsync(LoteGrupoInput input, CancellationToken cancellationToken = default);

    /// <summary>Quita un examen de un lote (las mediciones quedan).</summary>
    Task DeleteLoteExamAsync(string exam, string lote, CancellationToken cancellationToken = default);

    /// <summary>
    /// Corrige el número de un lote en sus definiciones y mediciones. El legacy, si el número nuevo ya existía, borraba
    /// las definiciones del lote mal numerado; aquí eso es un conflicto.
    /// </summary>
    Task RenameLoteAsync(string lote, string newLote, CancellationToken cancellationToken = default);

    // Mediciones (Ventana_Controles)

    Task<IReadOnlyList<MedicionDto>> GetMeasurementsAsync(
        DateOnly from, DateOnly to, MedicionFiltro filter, string? exam = null, string? lote = null, CancellationToken cancellationToken = default);

    Task<MedicionDto?> GetMeasurementAsync(MedicionClave key, CancellationToken cancellationToken = default);

    /// <summary>Crea o modifica una medición. Devuelve su línea.</summary>
    Task<int> SaveMeasurementAsync(MedicionInput input, CancellationToken cancellationToken = default);

    Task DeleteMeasurementAsync(MedicionClave key, CancellationToken cancellationToken = default);

    /// <summary>Resultados de un lote en una fecha.</summary>
    Task<DiaControlDto> GetDayAsync(string lote, DateOnly date, CancellationToken cancellationToken = default);

    /// <summary>Graba los resultados de un lote en un día; crea la definición de los exámenes que el lote aún no tiene.</summary>
    Task SaveDayAsync(DiaControlInput input, CancellationToken cancellationToken = default);

    // Límites, sesgos y variaciones (Ventana_Limites, Ventana_Sesgos)

    Task<PreferenciaControl> GetPreferenceAsync(CancellationToken cancellationToken = default);

    Task SavePreferenceAsync(PreferenciaControl preference, CancellationToken cancellationToken = default);

    /// <summary>Límites con nombre de todas las definiciones o de las de un examen.</summary>
    Task<IReadOnlyList<LimiteDto>> GetLimitsAsync(string? exam = null, CancellationToken cancellationToken = default);

    /// <summary>Primer día con mediciones de la serie (<c>BInicio</c>); nulo si no hay.</summary>
    Task<DateOnly?> GetLimitStartAsync(string exam, string lote, CancellationToken cancellationToken = default);

    /// <summary>Último día de un límite de <paramref name="samples"/> días desde <paramref name="start"/> (<c>BTermino</c>).</summary>
    Task<TerminoLimite> GetLimitEndAsync(string exam, string lote, DateOnly start, int samples, CancellationToken cancellationToken = default);

    /// <summary>Calcula un límite con las mediciones habilitadas del período (<c>BCalcular</c> y <c>BCalcularM</c>).</summary>
    Task<CalculoLimiteResult> CalculateLimitAsync(
        string exam, string lote, DateOnly from, DateOnly to, CalculoLimite mode, CancellationToken cancellationToken = default);

    /// <summary>Límites a partir de una media y una desviación escritas (<c>BCalcularR</c>), con la preferencia vigente.</summary>
    Task<(string Superior, string Inferior)?> CalculateLimitsFromMeanAsync(
        string? media, string? desviacion, CancellationToken cancellationToken = default);

    /// <summary>Graba un límite con nombre en la ranura indicada de la definición.</summary>
    Task SaveLimitAsync(LimiteInput input, CancellationToken cancellationToken = default);

    Task DeleteLimitAsync(string exam, string lote, int index, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SesgoDto>> GetBiasesAsync(string? exam = null, CancellationToken cancellationToken = default);

    /// <summary>Crea un sesgo, o modifica el que empezaba en <paramref name="previousStart"/>.</summary>
    Task SaveBiasAsync(SesgoInput input, DateOnly? previousStart = null, CancellationToken cancellationToken = default);

    Task DeleteBiasAsync(string exam, DateOnly start, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ReferenciaDto>> GetReferencesAsync(string? exam = null, CancellationToken cancellationToken = default);

    /// <summary>Crea o modifica la variación aceptada (CVA máximo, error máximo, rango biológico) de un examen.</summary>
    Task SaveReferenceAsync(ReferenciaVariacion reference, CancellationToken cancellationToken = default);

    Task DeleteReferenceAsync(string exam, CancellationToken cancellationToken = default);

    // Estadística (Menu44)

    /// <summary>Series de una sección con mediciones en el período (<c>BPreparar</c>, pestaña por sección).</summary>
    Task<IReadOnlyList<SerieDto>> GetSeriesBySectionAsync(string section, DateOnly from, DateOnly to, CancellationToken cancellationToken = default);

    /// <summary>
    /// Series de un lote con mediciones en el período. Se elige por alias, como en el legacy; si ningún lote tiene ese alias
    /// se prueba con el número de lote.
    /// </summary>
    Task<IReadOnlyList<SerieDto>> GetSeriesByLoteAsync(string aliasOrLote, DateOnly from, DateOnly to, CancellationToken cancellationToken = default);

    /// <summary>Rango de fechas con mediciones de una serie (<c>BBuscar</c>).</summary>
    Task<RangoMedicionesDto> GetMeasurementRangeAsync(string exam, string lote, CancellationToken cancellationToken = default);

    /// <summary>Nombres de los límites de la definición (los que no están vacíos).</summary>
    Task<IReadOnlyList<string>> GetLimitNamesAsync(string exam, string lote, CancellationToken cancellationToken = default);

    /// <summary>Estadística de una serie: límites, reglas de Westgard, CuSum, coeficientes de variación y error total.</summary>
    /// <exception cref="Exceptions.NotFoundException">El examen no está definido en el lote.</exception>
    Task<AnalisisDto> AnalyzeAsync(AnalisisRequest request, CancellationToken cancellationToken = default);

    /// <summary>Elimina o deshabilita mediciones de una serie en una transacción (<c>BAceptar</c> de la estadística).</summary>
    Task ReviewAsync(string exam, string lote, IReadOnlyList<RevisionMedicionInput> changes, CancellationToken cancellationToken = default);

    // Perfiles, etiquetas y numeración (Ventana_Perfiles, Ventana_NumerosdeControles)

    Task<IReadOnlyList<PerfilControlDto>> GetProfilesAsync(CancellationToken cancellationToken = default);

    /// <summary>Crea (sin código) o modifica un perfil de controles. Devuelve su código.</summary>
    Task<string> SaveProfileAsync(PerfilControlInput input, CancellationToken cancellationToken = default);

    Task DeleteProfileAsync(string code, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EtiquetaControlDto>> GetLabelsAsync(CancellationToken cancellationToken = default);

    /// <summary>Prefijo y parte de lote del código de barras de un lote numérico.</summary>
    Task<SugerenciaEtiquetaDto?> SuggestLabelAsync(string lote, CancellationToken cancellationToken = default);

    /// <summary>Crea (sin código) o modifica una etiqueta. Devuelve su código.</summary>
    Task<string> SaveLabelAsync(EtiquetaControlInput input, CancellationToken cancellationToken = default);

    Task DeleteLabelAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>Imprime la etiqueta de un lote de un perfil por la impresora de la estación.</summary>
    Task PrintLabelAsync(string station, string labelCode, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<NumeracionControlDto>> GetNumberingAsync(CancellationToken cancellationToken = default);

    Task SaveNumberingAsync(NumeracionControlInput input, CancellationToken cancellationToken = default);

    /// <summary>Imprime la etiqueta del control 1, 2 o 3 de un equipo (prefijo 01, 02 o 03 y 6 dígitos).</summary>
    Task PrintNumberLabelAsync(string station, int control, string number, string profileName, CancellationToken cancellationToken = default);
}
