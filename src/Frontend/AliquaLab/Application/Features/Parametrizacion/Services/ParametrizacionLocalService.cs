using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Parametrizacion.Dtos;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.Parametrizacion.Services;

/// <summary>
/// Reglas de <c>Menu52_ParametrizacionLocal</c>. No se portan el cambio o desconexión de base de datos (escribía la
/// clave en un archivo), la limpieza de carpetas y datos, la renumeración de estaciones, la creación de parámetros
/// globales ni el cambio de la impresora predeterminada de Windows.
/// </summary>
public sealed class ParametrizacionLocalService : IParametrizacionLocalService
{
    private const int MaxPrinterName = 50;
    private const int MaxFunction = 10;
    private const int MaxPrinterPort = 50;
    private const int MaxTestNumber = 15;

    /// <summary>Módulos que la ventana ofrece como ingreso predeterminado de la estación.</summary>
    private static readonly int[] StartupModules = [0, 11, 12, 21, 22, 23, 41, 42, 43, 44];

    private readonly IParametrizacionLocalData _data;
    private readonly IPrinterService _printers;
    private readonly ILabelPrinter _labels;
    private readonly ISerialPortCatalog _serialPorts;
    private readonly ICurrentSession _session;
    private readonly IAuthorizationService _authorization;
    private readonly ClinicalCalendar _calendar;
    private readonly TimeProvider _timeProvider;
    private readonly IValidator<NuevaEstacion> _newStationValidator;
    private readonly IValidator<RegistroEstacion> _registrationValidator;
    private readonly IValidator<PuertoEtiquetas> _labelPortValidator;
    private readonly IValidator<PuertoRecibos> _receiptPortValidator;
    private readonly IValidator<ComportamientoEstacion> _behaviorValidator;
    private readonly ILogger<ParametrizacionLocalService> _logger;

    public ParametrizacionLocalService(
        IParametrizacionLocalData data,
        IPrinterService printers,
        ILabelPrinter labels,
        ISerialPortCatalog serialPorts,
        ICurrentSession session,
        IAuthorizationService authorization,
        ClinicalCalendar calendar,
        TimeProvider timeProvider,
        IValidator<NuevaEstacion> newStationValidator,
        IValidator<RegistroEstacion> registrationValidator,
        IValidator<PuertoEtiquetas> labelPortValidator,
        IValidator<PuertoRecibos> receiptPortValidator,
        IValidator<ComportamientoEstacion> behaviorValidator,
        ILogger<ParametrizacionLocalService> logger)
    {
        _data = data;
        _printers = printers;
        _labels = labels;
        _serialPorts = serialPorts;
        _session = session;
        _authorization = authorization;
        _calendar = calendar;
        _timeProvider = timeProvider;
        _newStationValidator = newStationValidator;
        _registrationValidator = registrationValidator;
        _labelPortValidator = labelPortValidator;
        _receiptPortValidator = receiptPortValidator;
        _behaviorValidator = behaviorValidator;
        _logger = logger;
    }

    public async Task<OpcionesLocales> GetOptionsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return new OpcionesLocales(
            _session.Current?.Station ?? string.Empty,
            await _data.GetLocalStationsAsync(cancellationToken),
            await _data.GetOriginsAsync(cancellationToken),
            await _data.GetLabelFormatsAsync(cancellationToken),
            _serialPorts.GetPortNames());
    }

    public async Task<EstacionLocal> GetStationAsync(string station, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return await _data.FindLocalStationAsync(station, cancellationToken) ?? throw StationNotFound();
    }

    public async Task CreateStationAsync(NuevaEstacion station, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _newStationValidator.ValidateRequestAsync(station, cancellationToken);

        var trimmed = station with { Nombre = station.Nombre.Trim(), Descripcion = station.Descripcion.Trim() };

        if (!await _data.CreateStationAsync(trimmed, cancellationToken))
        {
            throw new ConflictException("Este número de estación ya está definido.");
        }

        Log("Estación creada", station.Codigo);
    }

    public async Task SaveRegistrationAsync(
        string station, RegistroEstacion registration, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _registrationValidator.ValidateRequestAsync(registration, cancellationToken);

        // Como el legacy: sin procedencia no hay dedicación parcial.
        var value = registration.Dedicado.Length == 0 ? registration with { Parcial = 0 } : registration;
        EnsureFound(await _data.UpdateRegistrationAsync(station, value, cancellationToken));
        Log("Registro de estación modificado", station);
    }

    public async Task SaveLabelPortAsync(
        string station, PuertoEtiquetas labels, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _labelPortValidator.ValidateRequestAsync(labels, cancellationToken);
        EnsureFound(await _data.UpdateLabelPortAsync(station, labels, cancellationToken));
        Log("Impresora de etiquetas modificada", station);
    }

    public async Task SaveReceiptPortAsync(
        string station, PuertoRecibos receipts, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _receiptPortValidator.ValidateRequestAsync(receipts, cancellationToken);
        EnsureFound(await _data.UpdateReceiptPortAsync(station, receipts, cancellationToken));
        Log("Impresora de recibos modificada", station);
    }

    public async Task SaveBehaviorAsync(
        string station, ComportamientoEstacion behavior, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _behaviorValidator.ValidateRequestAsync(behavior, cancellationToken);
        EnsureFound(await _data.UpdateBehaviorAsync(station, behavior, cancellationToken));
        Log("Comportamiento de estación modificado", station);
    }

    public async Task SaveStartupModuleAsync(
        string station, int module, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (!StartupModules.Contains(module))
        {
            throw Invalid(nameof(module), "Ingreso predeterminado desconocido.");
        }

        EnsureFound(await _data.UpdateStartupModuleAsync(station, module, cancellationToken));
        Log("Ingreso predeterminado modificado", station);
    }

    public async Task<IReadOnlyList<ImpresoraEstacion>> GetPrintersAsync(
        string station, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        var assignments = await _data.GetPrinterAssignmentsAsync(station, cancellationToken);
        var defaultPrinter = _printers.GetDefaultPrinter();

        return _printers.GetPrinters()
            .Select(name =>
            {
                var assigned = Find(assignments, name);

                return new ImpresoraEstacion(
                    name,
                    assigned?.Funcion ?? string.Empty,
                    assigned?.Puerto ?? string.Empty,
                    string.Equals(name, defaultPrinter, StringComparison.OrdinalIgnoreCase));
            })
            .ToList();
    }

    public async Task SavePrintersAsync(
        string station, IReadOnlyList<AsignacionImpresora> printers, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(printers);

        if (await _data.FindLocalStationAsync(station, cancellationToken) is null)
        {
            throw StationNotFound();
        }

        var stored = await _data.GetPrinterAssignmentsAsync(station, cancellationToken);
        var changed = printers
            .Select(p => new AsignacionImpresora(p.Nombre, p.Funcion.Trim(), p.Puerto.Trim()))
            .Where(p => Find(stored, p.Nombre) is { } old
                ? old.Funcion != p.Funcion || old.Puerto != p.Puerto
                : p.Funcion.Length > 0 || p.Puerto.Length > 0)
            .ToList();

        if (changed.Any(p => p.Nombre.Length > MaxPrinterName))
        {
            throw Invalid(nameof(printers), "La base admite nombres de impresora de hasta 50 caracteres.");
        }

        if (changed.Any(p => p.Funcion.Length > MaxFunction || p.Puerto.Length > MaxPrinterPort))
        {
            throw Invalid(nameof(printers), "La función admite 10 caracteres y el puerto 50.");
        }

        if (changed.Count > 0)
        {
            await _data.SavePrinterAssignmentsAsync(station, changed, cancellationToken);
            Log("Impresoras modificadas", station);
        }
    }

    public async Task PrintTestPageAsync(
        string printer, string? outputFile, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        // Sin impresora indicada se usaría la predeterminada: aquí hay que elegirla.
        if (string.IsNullOrWhiteSpace(printer))
        {
            throw Invalid(nameof(printer), "Seleccione una impresora.");
        }

        var now = _calendar.ToClinicalTime(_timeProvider.GetUtcNow());
        var font = new TextFont("Arial", 12);
        var page = new DocumentPage(
        [
            new TextElement(72, 72, "AliquaLab - Página de prueba", new TextFont("Arial", 16, Bold: true)),
            new TextElement(72, 108, "Impresora: " + printer, font),
            new TextElement(72, 126, now.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture), font),
            new LineElement(72, 150, 540, 150),
        ]);

        await _printers.PrintAsync(
            new PrintableDocument("Página de prueba", PageSize.Letter, [page]),
            new PrintOptions(printer, OutputFile: string.IsNullOrWhiteSpace(outputFile) ? null : outputFile.Trim()),
            cancellationToken);
    }

    public async Task PrintTestLabelAsync(
        string station, string number, bool barcodeOnly, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        var value = number?.Trim() ?? string.Empty;

        if (value.Length is 0 or > MaxTestNumber || !value.All(char.IsAsciiDigit))
        {
            throw Invalid(nameof(number), "El número de la etiqueta de prueba admite de 1 a 15 dígitos.");
        }

        var fields = new Dictionary<LabelField, string>();

        if (!barcodeOnly)
        {
            // Textos de muestra del legacy: ningún dato de paciente.
            fields[LabelField.Procedencia] = "procedencia";
            fields[LabelField.Sexo] = "sexo";
            fields[LabelField.Edad] = "edad";
            fields[LabelField.Fecha] = _calendar.Today(_timeProvider)
                .ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
            fields[LabelField.Folio] = value;
            fields[LabelField.NombrePaciente] = "nombre de paciente";
            fields[LabelField.Cedula] = "cedula";
            fields[LabelField.TipoMuestra] = "tipo";
            fields[LabelField.SubtipoMuestra] = "subtipo";
            fields[LabelField.Examenes] = "examenes";
        }

        await _labels.PrintAsync(station, [new LabelContent(fields, new LabelBarcode(value))], cancellationToken);
    }

    private static AsignacionImpresora? Find(IReadOnlyList<AsignacionImpresora> assignments, string name) =>
        assignments.FirstOrDefault(a => string.Equals(a.Nombre, name, StringComparison.OrdinalIgnoreCase));

    private static void EnsureFound(bool found)
    {
        if (!found)
        {
            throw StationNotFound();
        }
    }

    private static NotFoundException StationNotFound() => new("La estación no existe.");

    private static ValidationException Invalid(string property, string message) =>
        new([new ValidationError(property, message)]);

    private void EnsureAccess() => _authorization.EnsureCanAccess(Modulo.ParametrizacionLocal);

    private void Log(string action, string station) => _logger.LogInformation(
        "{Action} ({Station}) por {Actor}.", action, station, _session.Current?.User.Codigo);
}
