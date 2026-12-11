using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.ControlCalidad.Dtos;
using AliquaLab.Domain.Common;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Services;
using AliquaLab.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.ControlCalidad.Services;

/// <summary>
/// Reglas de <c>Menu44_ControldeCalidad</c> y de las ventanas Lotes, Controles, Límites, Sesgos, Perfiles y Números de
/// controles. Lo que no se porta a propósito: borrar un lote entero, borrar todos los resultados de un lote en una fecha
/// y el borrado de definiciones al corregir el número de un lote (ver <see cref="IControlCalidadService.RenameLoteAsync"/>).
/// La ventana de reglas es solo texto informativo y no tiene lógica.
/// </summary>
public sealed partial class ControlCalidadService : IControlCalidadService
{
    private const string DefaultLevel = "Normal";

    private readonly IControlCalidadData _data;
    private readonly ILookupService _lookup;
    private readonly ILabelPrinter _printer;
    private readonly ICurrentSession _session;
    private readonly IAuthorizationService _authorization;
    private readonly TimeProvider _timeProvider;
    private readonly ClinicalCalendar _calendar;
    private readonly ILogger<ControlCalidadService> _logger;

    public ControlCalidadService(
        IControlCalidadData data,
        ILookupService lookup,
        ILabelPrinter printer,
        ICurrentSession session,
        IAuthorizationService authorization,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        ILogger<ControlCalidadService> logger)
    {
        _data = data;
        _lookup = lookup;
        _printer = printer;
        _session = session;
        _authorization = authorization;
        _timeProvider = timeProvider;
        _calendar = calendar;
        _logger = logger;
    }

    public Task<IReadOnlyList<LookupItem>> GetSectionsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return _data.ListSectionsAsync(cancellationToken);
    }

    public Task<IReadOnlyList<ExamenControlable>> GetExamsAsync(string? section = null, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return _data.ListControllableExamsAsync(string.IsNullOrWhiteSpace(section) ? null : section.Trim(), cancellationToken);
    }

    public Task<IReadOnlyList<string>> GetLotesAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return _data.ListLoteNamesAsync(cancellationToken);
    }

    public Task<IReadOnlyList<(string Lote, string Alias)>> GetLoteAliasesAsync(
        string? exam = null, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return _data.ListLoteAliasesAsync(string.IsNullOrWhiteSpace(exam) ? null : exam.Trim(), cancellationToken);
    }

    // Lotes

    public async Task<IReadOnlyList<LoteDto>> GetLoteDefinitionsAsync(
        LoteFiltro filter, string? lote = null, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (filter == LoteFiltro.PorLote && string.IsNullOrWhiteSpace(lote))
        {
            throw Invalid(nameof(lote), "Indique el lote.");
        }

        var rows = await _data.ListLoteDefinitionsAsync(filter, lote?.Trim(), cancellationToken);
        return await ToLoteDtosAsync(rows, cancellationToken);
    }

    public async Task<IReadOnlyList<LoteDto>> GetLoteExamsAsync(string lote, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (string.IsNullOrWhiteSpace(lote))
        {
            throw Invalid(nameof(lote), "Indique el lote.");
        }

        var rows = await _data.ListLoteExamsAsync(lote.Trim(), cancellationToken);
        return await ToLoteDtosAsync(rows, cancellationToken);
    }

    public async Task SaveLoteExamAsync(LoteExamenInput input, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(input);

        var errors = new List<ValidationError>();
        string lote = input.Lote.Trim();
        string exam = input.Examen.Trim();
        string level = LevelOrDefault(input.Nivel);

        Require(errors, nameof(input.Lote), lote, "Ingrese el lote.", 25);
        Require(errors, nameof(input.Examen), exam, "Seleccione el examen.", 15);
        MaxLength(errors, nameof(input.Nivel), level, 15);
        MaxLength(errors, nameof(input.Seccion), input.Seccion.Trim(), 5);
        MaxLength(errors, nameof(input.Tecnica), input.Tecnica.Trim(), 5);
        Numbers(errors, input.Inferior, input.Superior, input.Media, input.Desviacion);
        Throw(errors);

        var (mean, deviation) = DeriveMeanAndDeviation(input.Inferior, input.Superior, input.Media, input.Desviacion);

        var definition = new LoteControl
        {
            Lote = lote,
            Alias = lote,
            Examen = exam,
            Nivel = level,
            Habilitado = input.Habilitado,
            Vencimiento = ExpirationText(input.Vencimiento),
            Inferior = input.Inferior.Trim(),
            Superior = input.Superior.Trim(),
            Media = mean,
            Desviacion = deviation,
            Seccion = input.Seccion.Trim(),
            Tecnica = input.Tecnica.Trim(),
        };

        await _data.SaveLoteExamAsync(definition, Today(), cancellationToken);
        _logger.LogInformation("Control de calidad: examen {Exam} del lote {Lote} grabado por {Actor}.", exam, lote, ActorCode());
    }

    public async Task SaveLoteGroupAsync(LoteGrupoInput input, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(input);

        var errors = new List<ValidationError>();
        string lote = input.Lote.Trim();
        string alias = input.Alias.Trim().Length == 0 ? lote : input.Alias.Trim();
        string level = LevelOrDefault(input.Nivel);

        Require(errors, nameof(input.Lote), lote, "Ingrese el lote.", 25);
        MaxLength(errors, nameof(input.Alias), alias, 25);
        MaxLength(errors, nameof(input.Nivel), level, 15);
        MaxLength(errors, nameof(input.Seccion), input.Seccion.Trim(), 5);

        if (input.Examenes.Count == 0 && input.Quitar.Count == 0)
        {
            errors.Add(new ValidationError(nameof(input.Examenes), "Agregue al menos un examen al lote."));
        }

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var exams = new List<LoteControl>();

        foreach (var row in input.Examenes)
        {
            string code = row.Examen.Trim();

            if (code.Length == 0 || code.Length > 15)
            {
                errors.Add(new ValidationError(nameof(input.Examenes), "Hay un examen sin código o con un código demasiado largo."));
                continue;
            }

            if (!seen.Add(code))
            {
                errors.Add(new ValidationError(nameof(input.Examenes), "Un examen está repetido en el lote."));
                continue;
            }

            MaxLength(errors, nameof(input.Examenes), row.Tecnica.Trim(), 5);
            Numbers(errors, row.Inferior, row.Superior, row.Media, row.Desviacion);

            var (mean, deviation) = DeriveMeanAndDeviation(row.Inferior, row.Superior, row.Media, row.Desviacion);
            exams.Add(new LoteControl
            {
                Examen = code,
                Tecnica = row.Tecnica.Trim(),
                Inferior = row.Inferior.Trim(),
                Superior = row.Superior.Trim(),
                Media = mean,
                Desviacion = deviation,
            });
        }

        Throw(errors);

        var group = new LoteGrupoGuardado
        {
            Lote = lote,
            Alias = alias,
            Nivel = level,
            Seccion = input.Seccion.Trim(),
            Vencimiento = ExpirationText(input.Vencimiento),
            Habilitado = input.Habilitado,
            Fecha = Today(),
            Nuevo = input.Nuevo,
            Examenes = exams,
            Quitar = input.Quitar.Select(c => c.Trim()).Where(c => c.Length > 0 && !seen.Contains(c)).Distinct().ToList(),
        };

        await _data.SaveLoteGroupAsync(group, cancellationToken);
        _logger.LogInformation("Control de calidad: lote {Lote} grabado por {Actor}.", lote, ActorCode());
    }

    public async Task DeleteLoteExamAsync(string exam, string lote, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        RequireKey(exam, lote);

        await _data.DeleteLoteExamAsync(exam.Trim(), lote.Trim(), cancellationToken);
        _logger.LogInformation("Control de calidad: examen {Exam} quitado del lote {Lote} por {Actor}.", exam.Trim(), lote.Trim(), ActorCode());
    }

    public async Task RenameLoteAsync(string lote, string newLote, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var errors = new List<ValidationError>();
        Require(errors, nameof(lote), lote.Trim(), "Indique el lote.", 25);
        Require(errors, nameof(newLote), newLote.Trim(), "Indique el número nuevo del lote.", 25);
        Throw(errors);

        if (string.Equals(lote.Trim(), newLote.Trim(), StringComparison.Ordinal))
        {
            return;
        }

        await _data.RenameLoteAsync(lote.Trim(), newLote.Trim(), cancellationToken);
        _logger.LogInformation("Control de calidad: lote {Lote} renumerado a {NewLote} por {Actor}.", lote.Trim(), newLote.Trim(), ActorCode());
    }

    // Mediciones

    public async Task<IReadOnlyList<MedicionDto>> GetMeasurementsAsync(
        DateOnly from,
        DateOnly to,
        MedicionFiltro filter,
        string? exam = null,
        string? lote = null,
        CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (to < from)
        {
            throw Invalid(nameof(to), "La fecha final no puede ser anterior a la inicial.");
        }

        if (filter == MedicionFiltro.PorExamen && string.IsNullOrWhiteSpace(exam))
        {
            throw Invalid(nameof(exam), "Seleccione el examen.");
        }

        if (filter == MedicionFiltro.PorLote && string.IsNullOrWhiteSpace(lote))
        {
            throw Invalid(nameof(lote), "Indique el lote.");
        }

        var rows = await _data.ListMeasurementsAsync(
            FechaLegacy.ToAbsoluteDate(from), FechaLegacy.ToAbsoluteDate(to), filter, exam?.Trim(), lote?.Trim(), cancellationToken);

        return await ToMeasurementDtosAsync(rows, cancellationToken);
    }

    public async Task<MedicionDto?> GetMeasurementAsync(MedicionClave key, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(key);

        var row = await _data.FindMeasurementAsync(
            FechaLegacy.ToAbsoluteDate(key.Fecha), key.Lote.Trim(), key.Examen.Trim(), key.Linea, cancellationToken);

        return row is null ? null : (await ToMeasurementDtosAsync([row], cancellationToken))[0];
    }

    public async Task<int> SaveMeasurementAsync(MedicionInput input, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(input);

        var errors = new List<ValidationError>();
        string lote = input.Lote.Trim();
        string exam = input.Examen.Trim();

        Require(errors, nameof(input.Lote), lote, "Ingrese el lote.", 25);
        Require(errors, nameof(input.Examen), exam, "Seleccione el examen.", 15);
        Require(errors, nameof(input.Valor), input.Valor.Trim(), "Ingrese el valor.", 10);
        MaxLength(errors, nameof(input.Obs), input.Obs.Trim(), 50);
        ValidateDate(errors, nameof(input.Fecha), input.Fecha);

        if (input.Linea is < 1 or > short.MaxValue)
        {
            errors.Add(new ValidationError(nameof(input.Linea), "La línea no es válida."));
        }

        Throw(errors);

        int line = await _data.SaveMeasurementAsync(
            new MedicionControl
            {
                Fecha = FechaLegacy.ToAbsoluteDate(input.Fecha),
                Lote = lote,
                Examen = exam,
                Linea = input.Linea ?? 0,
                Valor = input.Valor.Trim(),
                Obs = input.Obs.Trim(),
                Habilitado = input.Habilitado,
            },
            cancellationToken);

        _logger.LogInformation("Control de calidad: resultado de {Exam} del lote {Lote} grabado por {Actor}.", exam, lote, ActorCode());
        return line;
    }

    public async Task DeleteMeasurementAsync(MedicionClave key, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(key);
        RequireKey(key.Examen, key.Lote);

        await _data.DeleteMeasurementAsync(
            FechaLegacy.ToAbsoluteDate(key.Fecha), key.Lote.Trim(), key.Examen.Trim(), key.Linea, cancellationToken);

        _logger.LogInformation("Control de calidad: resultado de {Exam} del lote {Lote} eliminado por {Actor}.", key.Examen.Trim(), key.Lote.Trim(), ActorCode());
    }

    public async Task<DiaControlDto> GetDayAsync(string lote, DateOnly date, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (string.IsNullOrWhiteSpace(lote))
        {
            throw Invalid(nameof(lote), "Indique el lote.");
        }

        string key = lote.Trim();
        var rows = await _data.ListDayAsync(key, FechaLegacy.ToAbsoluteDate(date), cancellationToken);
        var definitions = await _data.ListLoteExamsAsync(key, cancellationToken);
        string level = definitions.Count > 0 ? definitions[0].Nivel : string.Empty;
        string section = definitions.Count > 0 ? definitions[0].Seccion : string.Empty;

        var result = new List<DiaControlFilaDto>();

        if (rows.Count > 0)
        {
            foreach (var row in rows)
            {
                result.Add(new DiaControlFilaDto(
                    row.Examen, await ExamNameAsync(row.Examen, cancellationToken), row.Linea, row.Valor, row.Obs, row.Habilitado));
            }
        }
        else
        {
            foreach (var definition in definitions)
            {
                result.Add(new DiaControlFilaDto(
                    definition.Examen, await ExamNameAsync(definition.Examen, cancellationToken), 1, string.Empty, string.Empty, true));
            }
        }

        return new DiaControlDto(key, date, level, section, rows.Count > 0, result);
    }

    public async Task SaveDayAsync(DiaControlInput input, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(input);

        var errors = new List<ValidationError>();
        string lote = input.Lote.Trim();

        Require(errors, nameof(input.Lote), lote, "Ingrese el lote.", 25);
        ValidateDate(errors, nameof(input.Fecha), input.Fecha);
        MaxLength(errors, nameof(input.Nivel), input.Nivel.Trim(), 15);
        MaxLength(errors, nameof(input.Seccion), input.Seccion.Trim(), 5);

        if (input.Filas.Count == 0)
        {
            errors.Add(new ValidationError(nameof(input.Filas), "Ingrese al menos un resultado."));
        }

        var seen = new HashSet<(string, int)>();
        var rows = new List<DiaControlFila>();

        foreach (var row in input.Filas)
        {
            string exam = row.Examen.Trim();
            int line = row.Linea <= 0 ? 1 : row.Linea;

            if (exam.Length == 0 || exam.Length > 15)
            {
                errors.Add(new ValidationError(nameof(input.Filas), "Hay un resultado sin examen."));
                continue;
            }

            if (!row.Eliminar)
            {
                if (row.Valor.Trim().Length == 0 || row.Valor.Trim().Length > 10)
                {
                    errors.Add(new ValidationError(nameof(input.Filas), "Hay un resultado sin valor o con un valor demasiado largo."));
                    continue;
                }

                MaxLength(errors, nameof(input.Filas), row.Obs.Trim(), 50);

                if (!seen.Add((exam.ToUpperInvariant(), line)))
                {
                    errors.Add(new ValidationError(nameof(input.Filas), "Un examen está repetido con la misma línea."));
                    continue;
                }
            }

            string name = await ExamNameAsync(exam, cancellationToken);
            rows.Add(new DiaControlFila(exam, line, row.Valor.Trim(), row.Obs.Trim(), row.Habilitado, name.Length > 0 ? name[..1] : string.Empty, row.Eliminar));
        }

        Throw(errors);

        string level = input.Nivel.Trim();
        if (level.Length == 0)
        {
            level = await _data.FindLoteLevelAsync(lote, cancellationToken);
        }

        await _data.SaveDayAsync(
            new DiaControlGuardado
            {
                Lote = lote,
                Fecha = FechaLegacy.ToAbsoluteDate(input.Fecha),
                Hora = (input.Hora.Hour * 100) + input.Hora.Minute,
                Nivel = LevelOrDefault(level),
                Seccion = input.Seccion.Trim(),
                Nuevo = input.Nuevo,
                FechaDefinicion = Today(),
                Filas = rows,
            },
            cancellationToken);

        _logger.LogInformation("Control de calidad: resultados del lote {Lote} del {Date} grabados por {Actor}.", lote, input.Fecha, ActorCode());
    }

    // Estadística

    public async Task<IReadOnlyList<SerieDto>> GetSeriesBySectionAsync(
        string section, DateOnly from, DateOnly to, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (string.IsNullOrWhiteSpace(section))
        {
            throw Invalid(nameof(section), "Seleccione la sección.");
        }

        ValidateRange(from, to);

        var series = await _data.ListSeriesBySectionAsync(
            section.Trim(), FechaLegacy.ToAbsoluteDate(from), FechaLegacy.ToAbsoluteDate(to), cancellationToken);

        return await ToSeriesDtosAsync(series, cancellationToken);
    }

    public async Task<IReadOnlyList<SerieDto>> GetSeriesByLoteAsync(
        string aliasOrLote, DateOnly from, DateOnly to, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (string.IsNullOrWhiteSpace(aliasOrLote))
        {
            throw Invalid(nameof(aliasOrLote), "Seleccione el lote.");
        }

        ValidateRange(from, to);

        string lote = await _data.FindLoteByAliasAsync(aliasOrLote.Trim(), cancellationToken) ?? aliasOrLote.Trim();
        var series = await _data.ListSeriesByLoteAsync(
            lote, FechaLegacy.ToAbsoluteDate(from), FechaLegacy.ToAbsoluteDate(to), cancellationToken);

        return await ToSeriesDtosAsync(series, cancellationToken);
    }

    public async Task<RangoMedicionesDto> GetMeasurementRangeAsync(
        string exam, string lote, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        RequireKey(exam, lote);

        var (first, last) = await _data.FindMeasurementRangeAsync(exam.Trim(), lote.Trim(), cancellationToken);
        return new RangoMedicionesDto(ToDate(first), ToDate(last));
    }

    public async Task<IReadOnlyList<string>> GetLimitNamesAsync(string exam, string lote, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        RequireKey(exam, lote);

        var definition = await _data.FindLoteDefinitionAsync(exam.Trim(), lote.Trim(), cancellationToken);
        return definition?.Limites.Select(l => l.Nombre).ToList() ?? [];
    }

    public async Task<AnalisisDto> AnalyzeAsync(AnalisisRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(request);

        var errors = new List<ValidationError>();
        string exam = request.Examen.Trim();
        string lote = request.Lote.Trim();

        Require(errors, nameof(request.Examen), exam, "Seleccione el examen.", 15);
        Require(errors, nameof(request.Lote), lote, "Seleccione el lote.", 25);

        if (request.Hasta < request.Desde)
        {
            errors.Add(new ValidationError(nameof(request.Hasta), "La fecha final no puede ser anterior a la inicial."));
        }

        if (!Enum.IsDefined(request.Agrupacion) || !Enum.IsDefined(request.Referencia))
        {
            errors.Add(new ValidationError(nameof(request.Agrupacion), "La agrupación o la referencia no son válidas."));
        }

        Throw(errors);

        var definition = await _data.FindLoteDefinitionAsync(exam, lote, cancellationToken)
            ?? throw new NotFoundException("El examen no está definido en el lote.");

        int from = FechaLegacy.ToAbsoluteDate(request.Desde);
        int to = FechaLegacy.ToAbsoluteDate(request.Hasta);
        var preference = await ReadPreferenceAsync(cancellationToken);

        var limit = SelectLimit(definition, request.Limite);
        var measurements = await _data.ListEnabledMeasurementsAsync(exam, lote, from, to, cancellationToken);
        var bias = await _data.FindBiasAsync(exam, from, cancellationToken);
        var variation = await _data.FindReferenceAsync(exam, cancellationToken);

        var statistics = ControlCalidadEstadistica.Analyze(new EstadisticaControlInput
        {
            Mediciones = measurements,
            Agrupacion = request.Agrupacion,
            Referencia = request.Referencia,
            Preferencia = preference,
            MediaProveedor = definition.Media,
            DesviacionProveedor = definition.Desviacion,
            MediaLimite = limit?.Media,
            DesviacionLimite = limit?.Desviacion,
            Variacion = variation,
            Sesgo = bias?.Valor,
        });

        return new AnalisisDto(
            exam,
            await ExamNameAsync(exam, cancellationToken),
            lote,
            definition.Alias,
            definition.Nivel,
            limit?.Nombre ?? string.Empty,
            preference,
            statistics);
    }

    public async Task ReviewAsync(
        string exam, string lote, IReadOnlyList<RevisionMedicionInput> changes, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        RequireKey(exam, lote);
        ArgumentNullException.ThrowIfNull(changes);

        var relevant = changes
            .Where(c => c.Eliminar || c.Deshabilitar)
            .Select(c => new RevisionMedicion(FechaLegacy.ToAbsoluteDate(c.Fecha), c.Linea, c.Eliminar, c.Deshabilitar))
            .ToList();

        if (relevant.Count == 0)
        {
            return;
        }

        await _data.ReviewAsync(lote.Trim(), exam.Trim(), relevant, cancellationToken);
        _logger.LogInformation(
            "Control de calidad: {Count} resultado(s) de {Exam} del lote {Lote} revisados por {Actor}.",
            relevant.Count,
            exam.Trim(),
            lote.Trim(),
            ActorCode());
    }

    private static LimiteControl? SelectLimit(LoteControl definition, string? name)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            return definition.Limites.FirstOrDefault(l => string.Equals(l.Nombre, name.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        return definition.Predeterminado > 0
            ? definition.Limites.FirstOrDefault(l => l.Indice == definition.Predeterminado)
            : null;
    }

    private async Task<PreferenciaControl> ReadPreferenceAsync(CancellationToken cancellationToken)
    {
        return PreferenciaControl.FromCodigo(await _data.GetPreferenceAsync(cancellationToken));
    }

    private async Task<IReadOnlyList<SerieDto>> ToSeriesDtosAsync(IReadOnlyList<SerieControl> series, CancellationToken cancellationToken)
    {
        var aliases = (await _data.ListLoteAliasesAsync(null, cancellationToken))
            .GroupBy(a => a.Lote, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Alias, StringComparer.OrdinalIgnoreCase);

        var result = new List<SerieDto>(series.Count);
        foreach (var s in series)
        {
            result.Add(new SerieDto(
                s.Examen,
                await ExamNameAsync(s.Examen, cancellationToken),
                s.Nivel,
                s.Lote,
                aliases.GetValueOrDefault(s.Lote, string.Empty),
                s.Seccion,
                s.Tecnica));
        }

        return result;
    }

    private async Task<IReadOnlyList<LoteDto>> ToLoteDtosAsync(IReadOnlyList<LoteControl> rows, CancellationToken cancellationToken)
    {
        var result = new List<LoteDto>(rows.Count);

        foreach (var r in rows)
        {
            result.Add(new LoteDto(
                r.Lote,
                r.Alias,
                r.Examen,
                await ExamNameAsync(r.Examen, cancellationToken),
                r.Nivel,
                r.Habilitado,
                r.Vencimiento,
                r.Inferior,
                r.Superior,
                r.Media,
                r.Desviacion,
                r.Seccion,
                r.Seccion.Length == 0 ? string.Empty : await _lookup.GetNameAsync(Domain.Enums.TipoElemento.Seccion, r.Seccion, CampoLookup.Nombre, cancellationToken),
                r.Tecnica));
        }

        return result;
    }

    private async Task<IReadOnlyList<MedicionDto>> ToMeasurementDtosAsync(
        IReadOnlyList<MedicionControl> rows, CancellationToken cancellationToken)
    {
        var result = new List<MedicionDto>(rows.Count);

        foreach (var r in rows)
        {
            result.Add(new MedicionDto(
                ToDate(r.Fecha) ?? default,
                r.Lote,
                r.Examen,
                await ExamNameAsync(r.Examen, cancellationToken),
                r.Nivel,
                r.Linea,
                r.Valor,
                r.Obs,
                r.Habilitado));
        }

        return result;
    }

    /// <summary>Nombre compacto del examen, o el nombre si no tiene; vacío si no existe.</summary>
    private async Task<string> ExamNameAsync(string code, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return string.Empty;
        }

        string name = await _lookup.GetNameAsync(Catalogo.Examen, code, CampoLookup.Compacto, cancellationToken);
        return name.Length > 0 ? name : await _lookup.GetNameAsync(Catalogo.Examen, code, CampoLookup.Nombre, cancellationToken);
    }

    private int Today()
    {
        return FechaLegacy.ToAbsoluteDate(_calendar.Today(_timeProvider));
    }

    private static DateOnly? ToDate(int? value)
    {
        return value is { } v && FechaLegacy.TryParseAbsoluteDate(v, out var date) ? date : null;
    }

    private static string ExpirationText(DateOnly? date)
    {
        return date is { } d ? FechaLegacy.ToAbsoluteDate(d).ToString(System.Globalization.CultureInfo.InvariantCulture) : string.Empty;
    }

    private static string LevelOrDefault(string? level)
    {
        return string.IsNullOrWhiteSpace(level) ? DefaultLevel : level.Trim();
    }

    /// <summary>
    /// Si no se escribieron la media ni la desviación pero sí los dos límites, se calculan como en <c>Ventana_Lotes</c>:
    /// la media de los límites y la desviación de dos valores, con 3 decimales.
    /// </summary>
    private static (string Mean, string Deviation) DeriveMeanAndDeviation(string lower, string upper, string mean, string deviation)
    {
        string m = mean.Trim();
        string d = deviation.Trim();

        if (m.Length == 0 && d.Length == 0 && IsNumber(lower) && IsNumber(upper))
        {
            m = ControlCalidadEstadistica.Format((ControlCalidadEstadistica.Val(lower) + ControlCalidadEstadistica.Val(upper)) / 2.0, 3);
            d = ControlCalidadEstadistica.Desviacion2P(lower, upper, 3);
        }

        return (m, d);
    }

    private static bool IsNumber(string? text)
    {
        return !string.IsNullOrWhiteSpace(text) && LegacyText.TryParseNumeric(text, out _);
    }

    private static void Numbers(List<ValidationError> errors, params string[] values)
    {
        foreach (string value in values)
        {
            if (value.Trim().Length > 10)
            {
                errors.Add(new ValidationError("Valor", "Los límites, la media y la desviación admiten hasta 10 caracteres."));
                return;
            }
        }
    }

    private static void ValidateDate(List<ValidationError> errors, string property, DateOnly date)
    {
        if (date.Year is < 1900 or > 2999)
        {
            errors.Add(new ValidationError(property, "La fecha no es válida."));
        }
    }

    private static void ValidateRange(DateOnly from, DateOnly to)
    {
        if (to < from)
        {
            throw Invalid(nameof(to), "La fecha final no puede ser anterior a la inicial.");
        }
    }

    private static void RequireKey(string? exam, string? lote)
    {
        var errors = new List<ValidationError>();
        Require(errors, nameof(exam), exam?.Trim() ?? string.Empty, "Seleccione el examen.", 15);
        Require(errors, nameof(lote), lote?.Trim() ?? string.Empty, "Indique el lote.", 25);
        Throw(errors);
    }

    private static void Require(List<ValidationError> errors, string property, string value, string message, int maxLength)
    {
        if (value.Length == 0)
        {
            errors.Add(new ValidationError(property, message));
        }
        else if (value.Length > maxLength)
        {
            errors.Add(new ValidationError(property, $"Admite hasta {maxLength} caracteres."));
        }
    }

    private static void MaxLength(List<ValidationError> errors, string property, string value, int maxLength)
    {
        if (value.Length > maxLength)
        {
            errors.Add(new ValidationError(property, $"Admite hasta {maxLength} caracteres."));
        }
    }

    private static void Throw(List<ValidationError> errors)
    {
        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }
    }

    private static ValidationException Invalid(string property, string message)
    {
        return new ValidationException([new ValidationError(property, message)]);
    }

    private string ActorCode()
    {
        return _session.Current?.User.Codigo ?? string.Empty;
    }

    private void EnsureAccess()
    {
        _authorization.EnsureCanAccess(Modulo.ControlCalidad);
    }
}
