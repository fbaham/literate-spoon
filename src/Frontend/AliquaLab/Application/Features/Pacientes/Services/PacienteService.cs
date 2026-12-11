using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Pacientes.Dtos;
using AliquaLab.Application.Features.Pacientes.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.ValueObjects;
using FluentValidation;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.Pacientes.Services;

/// <summary>
/// Pacientes con las reglas de <c>Menu67_Pacientes</c>, <c>Ventana_ActualizarPaciente</c>,
/// <c>Ventana_BusquedaS/C</c> y <c>Ventana_HistoricoPaciente</c>.
/// </summary>
public sealed class PacienteService : IPacienteService
{
    private const int ImportBatchSize = 500;
    private const int ImportColumns = 7;
    private const string DuplicateDocument = "Ya existe un paciente con ese documento.";
    private const string InvalidRut = "El RUT no es válido.";

    private readonly IPacienteData _data;
    private readonly ILookupService _lookups;
    private readonly ICurrentSession _session;
    private readonly IAuthorizationService _authorization;
    private readonly IValidator<PacienteInput> _inputValidator;
    private readonly IValidator<PacienteSearchRequest> _searchValidator;
    private readonly TimeProvider _timeProvider;
    private readonly ClinicalCalendar _calendar;

    public PacienteService(
        IPacienteData data,
        ILookupService lookups,
        ICurrentSession session,
        IAuthorizationService authorization,
        IValidator<PacienteInput> inputValidator,
        IValidator<PacienteSearchRequest> searchValidator,
        TimeProvider timeProvider,
        ClinicalCalendar calendar)
    {
        _data = data;
        _lookups = lookups;
        _session = session;
        _authorization = authorization;
        _inputValidator = inputValidator;
        _searchValidator = searchValidator;
        _timeProvider = timeProvider;
        _calendar = calendar;
    }

    public async Task<PacienteFormSettings> GetFormSettingsAsync(CancellationToken cancellationToken = default)
    {
        EnsureSignedIn();

        var parameters = await _data.GetParametersAsync(cancellationToken);
        var fields = await _data.GetFieldsAsync(cancellationToken);

        return new PacienteFormSettings
        {
            ValidaRut = parameters.ValidaRut,
            CedulaObligatoria = parameters.CedulaObligatoria,
            SexoObligatorio = parameters.SexoObligatorio,
            EdadObligatoria = parameters.EdadObligatoria,
            CamposAdicionales = fields
                .OrderBy(f => f.Position)
                .Select(f => new CampoAdicionalDto(f.Number, f.Label, f.Position))
                .ToList(),
        };
    }

    public async Task<PaginatedList<PacienteListItemDto>> SearchAsync(
        PacienteSearchRequest request, CancellationToken cancellationToken = default)
    {
        EnsureSignedIn();
        await _searchValidator.ValidateRequestAsync(request, cancellationToken);

        var (items, total) = await _data.SearchAsync(
            ToFilter(request), (request.PageNumber - 1) * request.PageSize, request.PageSize, cancellationToken);

        var page = items
            .Select(p => new PacienteListItemDto
            {
                Id = p.Id,
                Cedula = p.Cedula,
                Pasaporte = p.Pasaporte,
                Nombre = p.Nombre,
                Sexo = p.Sexo,
                FechaNacimiento = p.FechaNacimiento,
            })
            .ToList();

        return PaginatedList<PacienteListItemDto>.Create(page, total, request.PageNumber, request.PageSize);
    }

    public async Task<PacienteDto> GetAsync(string id, CancellationToken cancellationToken = default)
    {
        EnsureSignedIn();

        return ToDto(await FindRequiredAsync(id, cancellationToken));
    }

    public async Task<PacienteDto?> FindByDocumentAsync(string? documento, CancellationToken cancellationToken = default)
    {
        EnsureSignedIn();

        if (string.IsNullOrWhiteSpace(documento))
        {
            return null;
        }

        foreach (var candidate in DocumentCandidates(documento))
        {
            if (await _data.FindByDocumentAsync(candidate, cancellationToken) is { } patient)
            {
                return ToDto(patient);
            }
        }

        return null;
    }

    public async Task<string> CreateAsync(PacienteInput input, CancellationToken cancellationToken = default)
    {
        EnsureAny(Permission.Pacientes, Permission.OrdenesIngreso, Permission.CitacionesIngreso);
        await _inputValidator.ValidateRequestAsync(input, cancellationToken);

        var parameters = await _data.GetParametersAsync(cancellationToken);
        EnsureRequiredFields(input, parameters);
        var document = NormalizeDocument(input.Cedula, parameters.ValidaRut);
        var groups = await _data.GetAgeGroupsAsync(cancellationToken);

        var patient = ToPatient(input, string.Empty, document, groups, _calendar.Today(_timeProvider));
        var ids = await _data.InsertAsync([patient], SequenceStation(parameters), cancellationToken);

        return ids[0] ?? throw new ConflictException(DuplicateDocument);
    }

    public async Task UpdateAsync(string id, PacienteInput input, CancellationToken cancellationToken = default)
    {
        EnsureAny(Permission.Pacientes, Permission.OrdenesModificacionPaciente, Permission.CitacionesIngreso);
        await _inputValidator.ValidateRequestAsync(input, cancellationToken);

        var parameters = await _data.GetParametersAsync(cancellationToken);
        EnsureRequiredFields(input, parameters);
        var current = await FindRequiredAsync(id, cancellationToken);

        var unchanged = string.Equals(input.Cedula.Trim(), current.Cedula.Trim(), StringComparison.OrdinalIgnoreCase);
        var document = unchanged ? current.Cedula : NormalizeDocument(input.Cedula, parameters.ValidaRut);
        var groups = await _data.GetAgeGroupsAsync(cancellationToken);

        var patient = ToPatient(input, current.Id, document, groups, _calendar.Today(_timeProvider));

        await _data.UpdateAsync(KeepUnreadableBirthText(patient, input, current), cancellationToken);
    }

    public async Task<PacienteImportResult> ImportAsync(
        SpreadsheetTable table, FormatoNombre formato, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(table);
        EnsureAny(Permission.Pacientes);

        if (!Enum.IsDefined(formato))
        {
            throw Invalid(nameof(formato), "El formato de nombre no es válido.");
        }

        if (table.Headers.Count < ImportColumns)
        {
            throw Invalid(
                nameof(table),
                "La planilla debe tener las columnas cédula, dígito verificador, nombres, apellido paterno, " +
                "apellido materno, sexo y fecha de nacimiento.");
        }

        var parameters = await _data.GetParametersAsync(cancellationToken);
        var groups = await _data.GetAgeGroupsAsync(cancellationToken);
        var today = _calendar.Today(_timeProvider);

        var read = 0;
        var rejected = new List<FilaRechazada>();
        var patients = new List<Paciente>();

        for (var row = 0; row < table.Rows.Count; row++)
        {
            var cells = Enumerable.Range(0, ImportColumns).Select(column => table.GetText(row, column).Trim()).ToArray();

            if (cells.All(cell => cell.Length == 0))
            {
                continue;
            }

            read++;
            var number = table.HeaderRowNumber + 1 + row;
            var name = ImportName(formato, cells[2], cells[3], cells[4]);

            if (name.Length == 0)
            {
                rejected.Add(new FilaRechazada(number, "Falta el nombre."));
                continue;
            }

            var document = string.Empty;

            if (cells[0].Length > 0
                && !Paciente.TryNormalizarDocumento(cells[0] + cells[1], parameters.ValidaRut, out document))
            {
                rejected.Add(new FilaRechazada(number, InvalidRut));
                continue;
            }

            var birth = ImportDate(table, row, 6);

            if (birth > today)
            {
                birth = null;
            }

            var input = new PacienteInput { Nombre = name, Sexo = ImportSex(cells[5]), FechaNacimiento = birth };
            patients.Add(ToPatient(input, string.Empty, document, groups, today));
        }

        var created = 0;

        foreach (var batch in patients.Chunk(ImportBatchSize))
        {
            var ids = await _data.InsertAsync(batch, SequenceStation(parameters), cancellationToken);
            created += ids.Count(id => id is not null);
        }

        return new PacienteImportResult(read, created, patients.Count - created, rejected);
    }

    public async Task<PaginatedList<HistorialOrdenDto>> GetHistoryAsync(
        string id, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        EnsureAny(Permission.HistoricoPaciente);

        if (pageNumber is < 1 or > 100_000 || pageSize is < 1 or > PacienteSearchRequestValidator.MaxPageSize)
        {
            throw Invalid(nameof(pageSize), "La página solicitada no es válida.");
        }

        var patient = await FindRequiredAsync(id, cancellationToken);
        var parameters = await _data.GetParametersAsync(cancellationToken);
        var (orders, total) = await _data.GetOrdersAsync(
            patient.Id, parameters.NumeracionOrden, (pageNumber - 1) * pageSize, pageSize, cancellationToken);

        var details = new Dictionary<string, PacienteOrderDetail>(StringComparer.Ordinal);

        foreach (var period in orders.GroupBy(o => o.Period, StringComparer.Ordinal))
        {
            details[period.Key] = await _data.GetOrderDetailAsync(
                period.Key, period.Select(o => o.Unico).ToList(), cancellationToken);
        }

        var page = new List<HistorialOrdenDto>(orders.Count);

        foreach (var order in orders)
        {
            var detail = details[order.Period];
            var exams = new List<HistorialExamenDto>();

            foreach (var exam in detail.Exams.Where(e => e.Unico == order.Unico))
            {
                exams.Add(new HistorialExamenDto(
                    exam.Code,
                    await ExamNameAsync(exam.Code, cancellationToken),
                    exam.Status,
                    await ResultsAsync(exam.Results, cancellationToken)));
            }

            page.Add(new HistorialOrdenDto
            {
                Unico = order.Unico,
                Numero = order.Numero,
                Fecha = ToDate(order.Year, order.Month, order.Day),
                Periodo = order.Period,
                Cuenta = detail.Accounts.GetValueOrDefault(order.Unico, string.Empty),
                Examenes = exams,
            });
        }

        return PaginatedList<HistorialOrdenDto>.Create(page, total, pageNumber, pageSize);
    }

    private static PacienteFilter ToFilter(PacienteSearchRequest request)
    {
        IReadOnlyList<string> documents = [];
        string? pattern = null;

        if (!string.IsNullOrWhiteSpace(request.Documento))
        {
            if (request.Documento.Contains('?'))
            {
                pattern = DocumentPattern(request.Documento);
            }
            else
            {
                documents = DocumentCandidates(request.Documento);
            }
        }

        var words = (request.Nombre ?? string.Empty).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var prefix = request.NombreDesdeElInicio && words.Length > 0 ? string.Join(' ', words) : null;
        var passport = string.IsNullOrWhiteSpace(request.Pasaporte) ? null : request.Pasaporte.Trim();

        return new PacienteFilter(documents, pattern, prefix is null ? words : [], prefix, passport);
    }

    /// <summary>Formas en que el documento escrito puede estar guardado: formato legacy o pasaporte, y tal cual.</summary>
    private static List<string> DocumentCandidates(string text)
    {
        var raw = text.Trim().ToUpperInvariant();
        var formatted = raw.EndsWith('P') ? raw[..^1].TrimEnd('-') + "-P" : Rut.ToLegacyFormat(raw);

        return formatted == raw ? [raw] : [formatted, raw];
    }

    /// <summary><c>NN.NNN.NNN-D</c> con '_' donde se escribió '?'. Lo demás que no sea dígito o 'K' se descarta.</summary>
    private static string DocumentPattern(string text)
    {
        var characters = new string(text.ToUpperInvariant()
            .Where(c => char.IsAsciiDigit(c) || c is 'K' or '?')
            .Select(c => c == '?' ? '_' : c)
            .ToArray());
        var padded = characters.PadLeft(9, '0')[^9..];

        return $"{padded[..2]}.{padded[2..5]}.{padded[5..8]}-{padded[8]}";
    }

    private static string NormalizeDocument(string text, bool validateRut)
    {
        return Paciente.TryNormalizarDocumento(text, validateRut, out var document)
            ? document
            : throw Invalid(nameof(PacienteInput.Cedula), validateRut ? InvalidRut : "El documento no es válido.");
    }

    private static void EnsureRequiredFields(PacienteInput input, PacienteParameters parameters)
    {
        var errors = new List<ValidationError>();

        if (parameters.CedulaObligatoria && string.IsNullOrWhiteSpace(input.Cedula))
        {
            errors.Add(new ValidationError(nameof(PacienteInput.Cedula), "Debe indicar el documento."));
        }

        if (parameters.SexoObligatorio && string.IsNullOrWhiteSpace(input.Sexo))
        {
            errors.Add(new ValidationError(nameof(PacienteInput.Sexo), "Debe indicar el sexo."));
        }

        if (parameters.EdadObligatoria && input.FechaNacimiento is null && string.IsNullOrWhiteSpace(input.Edad))
        {
            errors.Add(new ValidationError(nameof(PacienteInput.Edad), "Debe indicar la fecha de nacimiento o la edad."));
        }

        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }
    }

    private static Paciente ToPatient(
        PacienteInput input, string id, string document, IReadOnlyList<AgeGroup> groups, DateOnly today)
    {
        var birthText = input.FechaNacimiento is { } birth ? FechaLegacy.ToReadable(birth) : string.Empty;
        var age = input.FechaNacimiento is { } date ? Edad.Between(date, today).Describe() : input.Edad.Trim();

        return new Paciente
        {
            Id = id,
            Cedula = document,
            Pasaporte = input.Pasaporte.Trim(),
            Nombre = input.Nombre.Trim(),
            Sexo = input.Sexo.Trim(),
            FechaNacimiento = birthText,
            Edad = age,
            GrupoEtario = AgeGroupOf(groups, Edad.DaysLived(birthText, age, today)),
            Elemento11 = input.Elemento11.Trim(),
            Elemento12 = input.Elemento12.Trim(),
            Elemento13 = input.Elemento13.Trim(),
            Elemento14 = input.Elemento14.Trim(),
            Elemento15 = input.Elemento15.Trim(),
            FechaIngreso = FechaLegacy.ToReadable(today),
        };
    }

    /// <summary>
    /// Un texto antiguo en <c>fnacimiento</c> que no se puede interpretar llega a la pantalla como "sin fecha":
    /// si no se indica una nueva, se conserva tal cual (y su grupo etario si no se puede recalcular).
    /// </summary>
    private static Paciente KeepUnreadableBirthText(Paciente updated, PacienteInput input, Paciente current)
    {
        if (input.FechaNacimiento is not null
            || string.IsNullOrWhiteSpace(current.FechaNacimiento)
            || FechaLegacy.TryParse(current.FechaNacimiento, out _))
        {
            return updated;
        }

        return new Paciente
        {
            Id = updated.Id,
            Cedula = updated.Cedula,
            Pasaporte = updated.Pasaporte,
            Nombre = updated.Nombre,
            Sexo = updated.Sexo,
            FechaNacimiento = current.FechaNacimiento,
            Edad = updated.Edad,
            GrupoEtario = updated.GrupoEtario.Length > 0 ? updated.GrupoEtario : current.GrupoEtario,
            Elemento11 = updated.Elemento11,
            Elemento12 = updated.Elemento12,
            Elemento13 = updated.Elemento13,
            Elemento14 = updated.Elemento14,
            Elemento15 = updated.Elemento15,
            FechaIngreso = updated.FechaIngreso,
        };
    }

    /// <summary><c>GrupoDe</c>: primer grupo cuyo rango (convertido a días) contiene los días cumplidos.</summary>
    private static string AgeGroupOf(IReadOnlyList<AgeGroup> groups, int days)
    {
        if (days < 0)
        {
            return string.Empty;
        }

        foreach (var group in groups)
        {
            var factor = group.Unit switch
            {
                "semanas" => 7,
                "meses" => 30,
                "años" => 365,
                _ => 1,
            };

            if (days >= group.From * factor && days <= group.To * factor)
            {
                return group.Code;
            }
        }

        return string.Empty;
    }

    private static string ImportName(FormatoNombre format, string names, string surname1, string surname2)
    {
        if ((names + surname1 + surname2).Length == 0)
        {
            return string.Empty;
        }

        var text = format switch
        {
            FormatoNombre.NombresApellidos => $"{names} {surname1} {surname2}",
            FormatoNombre.ApellidosNombres => $"{surname1} {surname2} {names}",
            FormatoNombre.ApellidosComaNombres => $"{surname1} {surname2}, {names}",
            _ => names,
        };

        text = text.ToUpperInvariant().Replace('\'', ' ').Trim();

        return text.Length > 50 ? text[..50].TrimEnd() : text;
    }

    private static string ImportSex(string text)
    {
        return text.ToLowerInvariant() switch
        {
            "masculino" or "hombre" or "1" => "Masculino",
            "femenino" or "mujer" or "2" => "Femenino",
            _ => string.Empty,
        };
    }

    private static DateOnly? ImportDate(SpreadsheetTable table, int row, int column)
    {
        var values = table.Rows[row];

        if (column < values.Count && values[column] is DateTime cell)
        {
            return cell.Year >= 1850 ? DateOnly.FromDateTime(cell) : null;
        }

        var text = table.GetText(row, column).Trim();

        return FechaLegacy.TryParse(text, out var date)
            || DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date)
                ? date.Year >= 1850 ? date : null
                : null;
    }

    private static DateOnly? ToDate(int year, int month, int day)
    {
        return year is >= 1 and <= 9999 && month is >= 1 and <= 12 && day >= 1 && day <= DateTime.DaysInMonth(year, month)
            ? new DateOnly(year, month, day)
            : null;
    }

    private static ValidationException Invalid(string property, string message)
    {
        return new ValidationException([new ValidationError(property, message)]);
    }

    private PacienteDto ToDto(Paciente p)
    {
        DateOnly? birth = FechaLegacy.TryParse(p.FechaNacimiento, out var date) ? date : null;

        return new PacienteDto
        {
            Id = p.Id,
            Cedula = p.Cedula,
            Pasaporte = p.Pasaporte,
            Nombre = p.Nombre,
            Sexo = p.Sexo,
            FechaNacimiento = birth,
            Edad = birth is { } value ? Edad.Between(value, _calendar.Today(_timeProvider)).Describe() : p.Edad,
            GrupoEtario = p.GrupoEtario,
            Elemento11 = p.Elemento11,
            Elemento12 = p.Elemento12,
            Elemento13 = p.Elemento13,
            Elemento14 = p.Elemento14,
            Elemento15 = p.Elemento15,
            FechaIngreso = p.FechaIngreso,
        };
    }

    private async Task<Paciente> FindRequiredAsync(string id, CancellationToken cancellationToken)
    {
        var patient = string.IsNullOrWhiteSpace(id) ? null : await _data.FindAsync(id.Trim(), cancellationToken);

        return patient ?? throw new NotFoundException("No se encontró el paciente.");
    }

    private async Task<string> ExamNameAsync(string code, CancellationToken cancellationToken)
    {
        var name = await _lookups.GetNameAsync(Catalogo.Examen, code, CampoLookup.Compacto, cancellationToken);

        return name.Length > 0 ? name : code;
    }

    /// <summary>Cada línea es texto separado por '|': el tercer segmento es el código y el cuarto el valor.</summary>
    private async Task<IReadOnlyList<HistorialResultadoDto>> ResultsAsync(
        IReadOnlyList<string> lines, CancellationToken cancellationToken)
    {
        var results = new List<HistorialResultadoDto>();

        foreach (var line in lines)
        {
            var parts = line.Split('|');

            if (parts.Length < 4)
            {
                continue;
            }

            var code = parts[2].Trim();
            results.Add(new HistorialResultadoDto(code, await ExamNameAsync(code, cancellationToken), parts[3]));
        }

        return results;
    }

    private string SequenceStation(PacienteParameters parameters)
    {
        return parameters.NumeracionPorEstacion ? _session.Current?.Station ?? string.Empty : string.Empty;
    }

    private void EnsureSignedIn()
    {
        if (_session.Current is null)
        {
            throw new ForbiddenAccessException("Debe iniciar sesión.");
        }
    }

    private void EnsureAny(params Permission[] permissions)
    {
        if (!permissions.Any(_authorization.HasPermission))
        {
            throw new ForbiddenAccessException();
        }
    }
}
