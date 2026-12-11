using System.Globalization;
using System.Text;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Intercambios.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.Intercambios.Services;

/// <summary>
/// Reglas de <c>Menu33_Intercambios</c> que no destruyen datos: exportar definiciones a una carpeta e incorporar
/// prestaciones, pacientes y elementos desde planillas.
/// </summary>
/// <remarks>
/// No se migran los intercambios con la base web ni la importación desde carpeta: el legacy borraba tablas completas
/// (del destino o locales) antes de volver a insertarlas. Al importar, lo que ya existe no se toca.
/// </remarks>
public sealed class IntercambioService : IIntercambioService
{
    private const int ExamCodeLength = 7;
    private const int ElementCodeLength = 5;

    private readonly IIntercambioData _data;
    private readonly ITransferenciaData _transfers;
    private readonly IPacienteData _patients;
    private readonly ISpreadsheetService _spreadsheets;
    private readonly IAuthorizationService _authorization;
    private readonly ICurrentSession _session;
    private readonly TimeProvider _timeProvider;
    private readonly ClinicalCalendar _calendar;
    private readonly ILogger<IntercambioService> _logger;

    public IntercambioService(
        IIntercambioData data,
        ITransferenciaData transfers,
        IPacienteData patients,
        ISpreadsheetService spreadsheets,
        IAuthorizationService authorization,
        ICurrentSession session,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        ILogger<IntercambioService> logger)
    {
        _data = data;
        _transfers = transfers;
        _patients = patients;
        _spreadsheets = spreadsheets;
        _authorization = authorization;
        _session = session;
        _timeProvider = timeProvider;
        _calendar = calendar;
        _logger = logger;
    }

    /// <summary>El legacy habilita "Importar" con el atributo de respaldos (posición 29 del perfil).</summary>
    public bool CanImport => _authorization.CanAccess(Modulo.Intercambios)
        && _authorization.HasPermission(Permission.RespaldosGeneracion);

    public async Task<IReadOnlyList<string>> ExportAsync(
        IReadOnlyCollection<CategoriaExportacion> categories,
        string folder,
        CancellationToken cancellationToken = default)
    {
        _authorization.EnsureCanAccess(Modulo.Intercambios);
        ArgumentNullException.ThrowIfNull(categories);

        if (categories.Count == 0)
        {
            throw Invalid("Marque al menos un tipo de definición.");
        }

        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
        {
            throw Invalid("Indique una carpeta existente.");
        }

        var written = new List<string>();

        foreach (var category in categories.Distinct().Order())
        {
            foreach (var file in await _data.ReadAsync(category, cancellationToken))
            {
                // Como el legacy, un archivo sin registros no se escribe.
                if (file.Filas.Count == 0)
                {
                    continue;
                }

                var lines = file.Filas.Select(row => string.Join(';', row.Select(Flatten)));

                try
                {
                    await File.WriteAllLinesAsync(
                        Path.Combine(folder, file.Nombre), lines, new UTF8Encoding(false), cancellationToken);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    throw new ConflictException($"No se pudo escribir {file.Nombre} en la carpeta indicada.");
                }

                written.Add(file.Nombre);
            }
        }

        _logger.LogInformation("Intercambio: {Count} archivos de definiciones exportados.", written.Count);

        return written;
    }

    public async Task<ResultadoImportacion> ImportAsync(
        CategoriaImportacion category, string path, CancellationToken cancellationToken = default)
    {
        if (!CanImport)
        {
            throw new ForbiddenAccessException("No tiene permiso para importar.");
        }

        if (string.IsNullOrWhiteSpace(path))
        {
            throw Invalid("Falta indicar el archivo de origen.");
        }

        var table = await _spreadsheets.ImportAsync(path, "Hoja1", cancellationToken);
        var added = 0;
        var existing = 0;
        var invalid = new List<int>();

        for (var row = 0; row < table.Rows.Count; row++)
        {
            var current = row;
            string Cell(int column) => table.GetText(current, column).Trim();

            var outcome = category switch
            {
                CategoriaImportacion.Prestaciones => await ImportExamAsync(Cell(0), Cell(1), cancellationToken),
                CategoriaImportacion.Pacientes => await ImportPatientAsync(Cell, cancellationToken),
                CategoriaImportacion.Elemento2 => await ImportElementAsync(2, Cell(0), Cell(1), cancellationToken),
                CategoriaImportacion.Elemento7 => await ImportElementAsync(
                    7, PadCode(Cell(0)), Cell(1), cancellationToken),
                _ => throw Invalid("Tipo de importación desconocido."),
            };

            switch (outcome)
            {
                case true:
                    added++;
                    break;
                case false:
                    existing++;
                    break;
                default:
                    invalid.Add(table.HeaderRowNumber + 1 + row);
                    break;
            }
        }

        _logger.LogInformation(
            "Intercambio: importación de {Category}: {Added} nuevos, {Existing} existentes, {Invalid} inválidos.",
            category, added, existing, invalid.Count);

        return new ResultadoImportacion(added, existing, invalid);
    }

    private static ValidationException Invalid(string message)
    {
        return new ValidationException([new ValidationError("Intercambio", message)]);
    }

    private static string Flatten(string value)
    {
        // Un registro por línea: un salto dentro de un texto partiría el registro.
        return value.Replace("\r", " ", StringComparison.Ordinal).Replace("\n", " ", StringComparison.Ordinal);
    }

    private static string Left(string text, int length)
    {
        return text.Length > length ? text[..length] : text;
    }

    private static string PadCode(string code)
    {
        return int.TryParse(code, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
            ? number.ToString("00000", CultureInfo.InvariantCulture)
            : code;
    }

    private static string BirthDate(string text, string age)
    {
        string[] formats = ["yyyy-MM-dd", "yyyy-MM-dd HH:mm:ss", "dd.MM.yyyy", "dd-MM-yyyy", "dd/MM/yyyy", "d/M/yyyy"];

        if (!DateTime.TryParseExact(text, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            || (date.Year < 1900 && age.Length > 0))
        {
            return string.Empty;
        }

        return date.ToString("dd'.'MM'.'yyyy", CultureInfo.InvariantCulture);
    }

    /// <summary>Deducción del legacy: la letra con que termina el primer nombre (A femenino, O masculino).</summary>
    private static string SexFromName(string name)
    {
        var space = name.IndexOf(' ');

        return space < 1 ? string.Empty : char.ToUpperInvariant(name[space - 1]) switch
        {
            'A' => "Femenino",
            'O' => "Masculino",
            _ => string.Empty,
        };
    }

    /// <returns><c>true</c> creado, <c>false</c> ya existía, <c>null</c> fila inválida.</returns>
    private async Task<bool?> ImportExamAsync(string code, string name, CancellationToken cancellationToken)
    {
        if (code.Length != ExamCodeLength || !code.All(char.IsAsciiDigit) || name.Length == 0)
        {
            return null;
        }

        return await _data.CreateExamAsync(code, Left(name, 50), cancellationToken);
    }

    private async Task<bool?> ImportElementAsync(
        int number, string code, string name, CancellationToken cancellationToken)
    {
        if (code.Length is 0 or > ElementCodeLength || name.Length == 0)
        {
            return null;
        }

        return await _data.CreateElementAsync(number, code, Left(name, 100), cancellationToken);
    }

    /// <summary>
    /// Columnas del legacy (base 0): 1 cédula, 2 nombre completo, 3 fono, 4 fecha de nacimiento, 5 edad, 8 dirección.
    /// </summary>
    private async Task<bool?> ImportPatientAsync(Func<int, string> cell, CancellationToken cancellationToken)
    {
        var raw = cell(1);
        var document = raw is "" or "0" ? string.Empty : Rut.ToLegacyFormat(raw);
        var fullName = cell(2);
        var name = NombrePersona.ToFiltered(Left(fullName, 50));

        if (name.Length == 0 || document.Length > Paciente.LargoDocumento)
        {
            return null;
        }

        var age = cell(5);
        var birth = BirthDate(cell(4), age);

        // Sin documento, la identidad es nombre y fecha de nacimiento: así repetir la planilla no duplica.
        if (document.Length == 0
            && await _transfers.FindUndocumentedPatientAsync(name, birth, cancellationToken) is not null)
        {
            return false;
        }

        var parameters = await _patients.GetParametersAsync(cancellationToken);
        var station = parameters.NumeracionPorEstacion ? _session.Current?.Station ?? string.Empty : string.Empty;
        var created = await _patients.InsertAsync(
            [
                new Paciente
                {
                    Cedula = document,
                    Nombre = name,
                    Sexo = SexFromName(fullName),
                    FechaNacimiento = birth,
                    Edad = Left(age, 20),
                    Elemento11 = Left(cell(3), 50),
                    Elemento12 = Left(cell(8), 50),
                    FechaIngreso = _calendar.Today(_timeProvider)
                        .ToString("dd'.'MM'.'yyyy", CultureInfo.InvariantCulture),
                },
            ],
            station,
            cancellationToken);

        return created[0] is not null;
    }
}
