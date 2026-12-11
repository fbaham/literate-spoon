using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.ControlCalidad.Dtos;
using AliquaLab.Domain.Common;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Services;
using AliquaLab.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Application.Features.ControlCalidad.Services;

/// <summary>Límites, sesgos, variaciones, preferencia, perfiles, etiquetas y numeración.</summary>
public sealed partial class ControlCalidadService
{
    public async Task<PreferenciaControl> GetPreferenceAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        return await ReadPreferenceAsync(cancellationToken);
    }

    public async Task SavePreferenceAsync(PreferenciaControl preference, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (!preference.IsValid)
        {
            throw Invalid(nameof(preference), "Elija 1, 2 o 3 desviaciones y 2 o 3 decimales.");
        }

        await _data.SavePreferenceAsync(preference.Codigo, cancellationToken);
        _logger.LogInformation("Control de calidad: preferencia {Code} grabada por {Actor}.", preference.Codigo, ActorCode());
    }

    public async Task<IReadOnlyList<LimiteDto>> GetLimitsAsync(string? exam = null, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var definitions = await _data.ListDefinitionsAsync(string.IsNullOrWhiteSpace(exam) ? null : exam.Trim(), cancellationToken);
        var result = new List<LimiteDto>();

        foreach (var definition in definitions)
        {
            if (definition.Limites.Count == 0)
            {
                continue;
            }

            string name = await ExamNameAsync(definition.Examen, cancellationToken);

            foreach (var limit in definition.Limites)
            {
                result.Add(new LimiteDto(
                    limit.Indice,
                    definition.Lote,
                    definition.Examen,
                    name,
                    definition.Nivel,
                    limit.Nombre,
                    limit.Inferior,
                    limit.Superior,
                    limit.Media,
                    limit.Desviacion,
                    definition.Vencimiento,
                    definition.Predeterminado,
                    definition.Tecnica));
            }
        }

        return result;
    }

    public async Task<DateOnly?> GetLimitStartAsync(string exam, string lote, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        RequireKey(exam, lote);

        var days = await _data.ListEnabledDaysAsync(exam.Trim(), lote.Trim(), cancellationToken);
        return days.Count == 0 ? null : ToDate(days[0]);
    }

    public async Task<TerminoLimite> GetLimitEndAsync(
        string exam, string lote, DateOnly start, int samples, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        RequireKey(exam, lote);

        if (samples < 1 || samples > 99)
        {
            throw Invalid(nameof(samples), "La cantidad de muestras debe estar entre 1 y 99.");
        }

        var days = await _data.ListEnabledDaysAsync(exam.Trim(), lote.Trim(), cancellationToken);
        return ControlCalidadEstadistica.FindEndDate(days, FechaLegacy.ToAbsoluteDate(start), samples);
    }

    public async Task<CalculoLimiteResult> CalculateLimitAsync(
        string exam, string lote, DateOnly from, DateOnly to, CalculoLimite mode, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        RequireKey(exam, lote);
        ValidateRange(from, to);

        var preference = await ReadPreferenceAsync(cancellationToken);
        var rows = await _data.ListEnabledMeasurementsAsync(
            exam.Trim(), lote.Trim(), FechaLegacy.ToAbsoluteDate(from), FechaLegacy.ToAbsoluteDate(to), cancellationToken);

        var values = rows.Select(r => r.Valor).ToList();
        var calculation = mode == CalculoLimite.Completo
            ? ControlCalidadEstadistica.CalculateLimits(values, preference.Sigmas, preference.Decimales)
            : ControlCalidadEstadistica.CalculateMeanAndDeviation(values, preference.Decimales);

        return new CalculoLimiteResult(calculation, await ToMeasurementDtosAsync(rows, cancellationToken));
    }

    public async Task<(string Superior, string Inferior)?> CalculateLimitsFromMeanAsync(
        string? media, string? desviacion, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var preference = await ReadPreferenceAsync(cancellationToken);
        return ControlCalidadEstadistica.LimitsFromMeanAndDeviation(media, desviacion, preference.Sigmas, preference.Decimales);
    }

    public async Task SaveLimitAsync(LimiteInput input, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(input);

        var errors = new List<ValidationError>();
        string lote = input.Lote.Trim();
        string exam = input.Examen.Trim();
        int index = input.Indice ?? 1;

        Require(errors, nameof(input.Lote), lote, "Ingrese el lote.", 25);
        Require(errors, nameof(input.Examen), exam, "Seleccione el examen.", 15);

        if (index is < 1 or > LoteControl.MaxLimites)
        {
            errors.Add(new ValidationError(nameof(input.Indice), "El límite debe estar entre 1 y 10."));
        }

        if (input.Hasta < input.Desde)
        {
            errors.Add(new ValidationError(nameof(input.Hasta), "La fecha final no puede ser anterior a la inicial."));
        }

        Numbers(errors, input.Inferior, input.Superior, input.Media, input.Desviacion);
        Throw(errors);

        string name = ControlCalidadEstadistica.NombreLimite(input.Muestras, input.Sigla.Trim(), input.Desde, input.Hasta);

        if (name.Length > 50)
        {
            throw Invalid(nameof(input.Sigla), "El nombre del límite excede los 50 caracteres; use una sigla más corta.");
        }

        await _data.SaveLimitAsync(
            exam,
            lote,
            new LimiteControl
            {
                Indice = index,
                Nombre = name,
                Inferior = input.Inferior.Trim(),
                Superior = input.Superior.Trim(),
                Media = input.Media.Trim(),
                Desviacion = input.Desviacion.Trim(),
            },
            input.Predeterminado,
            cancellationToken);

        _logger.LogInformation("Control de calidad: límite {Index} de {Exam} del lote {Lote} grabado por {Actor}.", index, exam, lote, ActorCode());
    }

    public async Task DeleteLimitAsync(string exam, string lote, int index, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        RequireKey(exam, lote);

        if (index is < 1 or > LoteControl.MaxLimites)
        {
            throw Invalid(nameof(index), "El límite debe estar entre 1 y 10.");
        }

        await _data.ClearLimitAsync(exam.Trim(), lote.Trim(), index, cancellationToken);
        _logger.LogInformation("Control de calidad: límite {Index} de {Exam} del lote {Lote} eliminado por {Actor}.", index, exam.Trim(), lote.Trim(), ActorCode());
    }

    public async Task<IReadOnlyList<SesgoDto>> GetBiasesAsync(string? exam = null, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var rows = await _data.ListBiasesAsync(string.IsNullOrWhiteSpace(exam) ? null : exam.Trim(), cancellationToken);
        var result = new List<SesgoDto>(rows.Count);

        foreach (var r in rows)
        {
            result.Add(new SesgoDto(r.Examen, await ExamNameAsync(r.Examen, cancellationToken), ToDate(r.FechaInicio) ?? default, r.Valor, r.Obs));
        }

        return result;
    }

    public async Task SaveBiasAsync(SesgoInput input, DateOnly? previousStart = null, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(input);

        var errors = new List<ValidationError>();
        string exam = input.Examen.Trim();

        Require(errors, nameof(input.Examen), exam, "Seleccione el examen.", 15);
        Require(errors, nameof(input.Valor), input.Valor.Trim(), "Ingrese el sesgo.", 15);
        MaxLength(errors, nameof(input.Obs), input.Obs.Trim(), 50);
        ValidateDate(errors, nameof(input.FechaInicio), input.FechaInicio);
        Throw(errors);

        await _data.SaveBiasAsync(
            new SesgoControl
            {
                Examen = exam,
                FechaInicio = FechaLegacy.ToAbsoluteDate(input.FechaInicio),
                Valor = input.Valor.Trim(),
                Obs = input.Obs.Trim(),
            },
            previousStart is { } p ? FechaLegacy.ToAbsoluteDate(p) : null,
            cancellationToken);

        _logger.LogInformation("Control de calidad: sesgo de {Exam} grabado por {Actor}.", exam, ActorCode());
    }

    public async Task DeleteBiasAsync(string exam, DateOnly start, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (string.IsNullOrWhiteSpace(exam))
        {
            throw Invalid(nameof(exam), "Seleccione el examen.");
        }

        await _data.DeleteBiasAsync(exam.Trim(), FechaLegacy.ToAbsoluteDate(start), cancellationToken);
        _logger.LogInformation("Control de calidad: sesgo de {Exam} eliminado por {Actor}.", exam.Trim(), ActorCode());
    }

    public async Task<IReadOnlyList<ReferenciaDto>> GetReferencesAsync(string? exam = null, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var rows = await _data.ListReferencesAsync(string.IsNullOrWhiteSpace(exam) ? null : exam.Trim(), cancellationToken);
        var result = new List<ReferenciaDto>(rows.Count);

        foreach (var r in rows)
        {
            result.Add(new ReferenciaDto(r.Examen, await ExamNameAsync(r.Examen, cancellationToken), r.CvaMax, r.ErrorMax, r.CvbMin, r.CvbMax));
        }

        return result;
    }

    public async Task SaveReferenceAsync(ReferenciaVariacion reference, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(reference);

        var errors = new List<ValidationError>();
        string exam = reference.Examen.Trim();

        Require(errors, nameof(reference.Examen), exam, "Seleccione el examen.", 15);
        MaxLength(errors, nameof(reference.CvaMax), reference.CvaMax.Trim(), 5);
        MaxLength(errors, nameof(reference.ErrorMax), reference.ErrorMax.Trim(), 5);
        MaxLength(errors, nameof(reference.CvbMin), reference.CvbMin.Trim(), 5);
        MaxLength(errors, nameof(reference.CvbMax), reference.CvbMax.Trim(), 5);
        Throw(errors);

        await _data.SaveReferenceAsync(
            new ReferenciaVariacion
            {
                Examen = exam,
                CvaMax = reference.CvaMax.Trim(),
                ErrorMax = reference.ErrorMax.Trim(),
                CvbMin = reference.CvbMin.Trim(),
                CvbMax = reference.CvbMax.Trim(),
            },
            cancellationToken);

        _logger.LogInformation("Control de calidad: variación aceptada de {Exam} grabada por {Actor}.", exam, ActorCode());
    }

    public async Task DeleteReferenceAsync(string exam, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (string.IsNullOrWhiteSpace(exam))
        {
            throw Invalid(nameof(exam), "Seleccione el examen.");
        }

        await _data.DeleteReferenceAsync(exam.Trim(), cancellationToken);
        _logger.LogInformation("Control de calidad: variación aceptada de {Exam} eliminada por {Actor}.", exam.Trim(), ActorCode());
    }

    // Perfiles, etiquetas y numeración

    public async Task<IReadOnlyList<PerfilControlDto>> GetProfilesAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var profiles = await _data.ListProfilesAsync(cancellationToken);
        var result = new List<PerfilControlDto>(profiles.Count);

        foreach (var p in profiles)
        {
            var exams = new List<LookupItemExamen>(p.Examenes.Count);
            foreach (string code in p.Examenes)
            {
                exams.Add(new LookupItemExamen(code, await ExamNameAsync(code, cancellationToken)));
            }

            result.Add(new PerfilControlDto(p.Codigo, p.Nombre, exams));
        }

        return result;
    }

    public async Task<string> SaveProfileAsync(PerfilControlInput input, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(input);

        var errors = new List<ValidationError>();
        string name = input.Nombre.Trim();

        Require(errors, nameof(input.Nombre), name, "Ingrese el nombre del perfil.", 50);

        var exams = input.Examenes.Select(e => e.Trim()).Where(e => e.Length > 0).ToList();

        if (exams.Count == 0)
        {
            errors.Add(new ValidationError(nameof(input.Examenes), "Seleccione al menos un examen."));
        }

        if (exams.Count > PerfilControl.MaxExamenes)
        {
            errors.Add(new ValidationError(nameof(input.Examenes), $"Un perfil admite hasta {PerfilControl.MaxExamenes} exámenes."));
        }

        if (exams.Any(e => e.Length > 15))
        {
            errors.Add(new ValidationError(nameof(input.Examenes), "Hay un código de examen demasiado largo."));
        }

        if (exams.Distinct(StringComparer.OrdinalIgnoreCase).Count() != exams.Count)
        {
            errors.Add(new ValidationError(nameof(input.Examenes), "Hay exámenes repetidos en el perfil."));
        }

        Throw(errors);

        string code = await _data.SaveProfileAsync(
            new PerfilControlGuardado(string.IsNullOrWhiteSpace(input.Codigo) ? null : input.Codigo.Trim(), name, exams), cancellationToken);

        _logger.LogInformation("Control de calidad: perfil {Code} grabado por {Actor}.", code, ActorCode());
        return code;
    }

    public async Task DeleteProfileAsync(string code, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (string.IsNullOrWhiteSpace(code))
        {
            throw Invalid(nameof(code), "Seleccione el perfil.");
        }

        await _data.DeleteProfileAsync(code.Trim(), cancellationToken);
        _logger.LogInformation("Control de calidad: perfil {Code} eliminado por {Actor}.", code.Trim(), ActorCode());
    }

    public async Task<IReadOnlyList<EtiquetaControlDto>> GetLabelsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var labels = await _data.ListLabelsAsync(cancellationToken);
        var profiles = (await _data.ListProfilesAsync(cancellationToken)).ToDictionary(p => p.Codigo, p => p.Nombre, StringComparer.OrdinalIgnoreCase);

        return labels
            .Select(l => new EtiquetaControlDto(l.Codigo, l.Perfil, profiles.GetValueOrDefault(l.Perfil, string.Empty), l.Nivel, l.CodigoBarra))
            .ToList();
    }

    public async Task<SugerenciaEtiquetaDto?> SuggestLabelAsync(string lote, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        string key = lote?.Trim() ?? string.Empty;

        if (key.Length == 0 || key.Length > 6 || !LegacyText.AllAsciiDigits(key))
        {
            return null;
        }

        string level = await _data.FindLoteLevelAsync(key, cancellationToken);

        return new SugerenciaEtiquetaDto(
            level,
            ControlCalidadEstadistica.PrefijoCodigoBarra(level),
            int.Parse(key, System.Globalization.CultureInfo.InvariantCulture).ToString("000000", System.Globalization.CultureInfo.InvariantCulture));
    }

    public async Task<string> SaveLabelAsync(EtiquetaControlInput input, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(input);

        var errors = new List<ValidationError>();
        string profile = input.Perfil.Trim();
        string barcode = input.CodigoBarra.Trim();

        Require(errors, nameof(input.Perfil), profile, "Seleccione el perfil.", 5);
        Require(errors, nameof(input.CodigoBarra), barcode, "Ingrese el lote.", 10);
        MaxLength(errors, nameof(input.Nivel), input.Nivel.Trim(), 15);

        if (barcode.Length > 0 && !barcode.All(c => LegacyText.IsAsciiDigit(c)))
        {
            errors.Add(new ValidationError(nameof(input.CodigoBarra), "El código de barras solo admite dígitos."));
        }

        Throw(errors);

        string code = await _data.SaveLabelAsync(
            new EtiquetaControl
            {
                Codigo = input.Codigo?.Trim() ?? string.Empty,
                Perfil = profile,
                Nivel = input.Nivel.Trim(),
                CodigoBarra = barcode,
            },
            cancellationToken);

        _logger.LogInformation("Control de calidad: etiqueta {Code} grabada por {Actor}.", code, ActorCode());
        return code;
    }

    public async Task DeleteLabelAsync(string code, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (string.IsNullOrWhiteSpace(code))
        {
            throw Invalid(nameof(code), "Seleccione la etiqueta.");
        }

        await _data.DeleteLabelAsync(code.Trim(), cancellationToken);
        _logger.LogInformation("Control de calidad: etiqueta {Code} eliminada por {Actor}.", code.Trim(), ActorCode());
    }

    public async Task PrintLabelAsync(string station, string labelCode, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (string.IsNullOrWhiteSpace(labelCode))
        {
            throw Invalid(nameof(labelCode), "Seleccione la etiqueta.");
        }

        var label = (await _data.ListLabelsAsync(cancellationToken))
            .FirstOrDefault(l => string.Equals(l.Codigo, labelCode.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new NotFoundException("No se encontró la etiqueta. Actualice la pantalla.");

        string profileName = (await _data.ListProfilesAsync(cancellationToken))
            .FirstOrDefault(p => string.Equals(p.Codigo, label.Perfil, StringComparison.OrdinalIgnoreCase))?.Nombre ?? label.Perfil;

        // El código de barras lleva 2 dígitos de prefijo del nivel y 6 del lote; el texto, el perfil y el lote.
        string loteText = label.CodigoBarra.Length > 2 ? label.CodigoBarra[2..] : label.CodigoBarra;

        await _printer.PrintAsync(
            station,
            [
                new LabelContent(
                    new Dictionary<LabelField, string> { [LabelField.NombrePaciente] = $"{profileName} {loteText}" },
                    new LabelBarcode(label.CodigoBarra)),
            ],
            cancellationToken);

        _logger.LogInformation("Control de calidad: etiqueta {Code} impresa por {Actor}.", label.Codigo, ActorCode());
    }

    public async Task<IReadOnlyList<NumeracionControlDto>> GetNumberingAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        var rows = await _data.ListNumberingAsync(cancellationToken);
        var profiles = (await _data.ListProfilesAsync(cancellationToken)).ToDictionary(p => p.Codigo, p => p.Nombre, StringComparer.OrdinalIgnoreCase);

        return rows
            .Select(r => new NumeracionControlDto(
                r.Instancia,
                ControlCalidadEstadistica.NombreInstancia(r.Instancia),
                r.Analizador,
                r.Numero,
                r.Control1,
                r.Control2,
                r.Control3,
                r.Perfil,
                profiles.GetValueOrDefault(r.Perfil, string.Empty)))
            .ToList();
    }

    public async Task SaveNumberingAsync(NumeracionControlInput input, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(input);

        var errors = new List<ValidationError>();

        MaxLength(errors, nameof(input.Control1), input.Control1.Trim(), 10);
        MaxLength(errors, nameof(input.Control2), input.Control2.Trim(), 10);
        MaxLength(errors, nameof(input.Control3), input.Control3.Trim(), 10);
        MaxLength(errors, nameof(input.Perfil), input.Perfil.Trim(), 5);
        Throw(errors);

        string profile = input.Perfil.Trim();

        if (profile.Length > 0
            && !(await _data.ListProfilesAsync(cancellationToken)).Any(p => string.Equals(p.Codigo, profile, StringComparison.OrdinalIgnoreCase)))
        {
            throw Invalid(nameof(input.Perfil), "El perfil de controles no existe.");
        }

        await _data.SaveNumberingAsync(
            new NumeracionControl
            {
                Instancia = input.Instancia,
                Control1 = input.Control1.Trim(),
                Control2 = input.Control2.Trim(),
                Control3 = input.Control3.Trim(),
                Perfil = profile,
            },
            cancellationToken);

        _logger.LogInformation("Control de calidad: numeración de la instancia {Instance} grabada por {Actor}.", input.Instancia, ActorCode());
    }

    public async Task PrintNumberLabelAsync(
        string station, int control, string number, string profileName, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        string digits = number?.Trim() ?? string.Empty;

        if (control is < 1 or > 3)
        {
            throw Invalid(nameof(control), "El control debe ser 1, 2 o 3.");
        }

        if (digits.Length == 0 || digits.Length > 6 || !LegacyText.AllAsciiDigits(digits))
        {
            throw Invalid(nameof(number), "El número de control debe tener hasta 6 dígitos.");
        }

        string barcode = "0" + control.ToString(System.Globalization.CultureInfo.InvariantCulture)
            + int.Parse(digits, System.Globalization.CultureInfo.InvariantCulture).ToString("000000", System.Globalization.CultureInfo.InvariantCulture);

        await _printer.PrintAsync(
            station,
            [
                new LabelContent(
                    new Dictionary<LabelField, string> { [LabelField.NombrePaciente] = profileName?.Trim() ?? string.Empty },
                    new LabelBarcode(barcode)),
            ],
            cancellationToken);

        _logger.LogInformation("Control de calidad: etiqueta del control {Control} impresa por {Actor}.", control, ActorCode());
    }
}
