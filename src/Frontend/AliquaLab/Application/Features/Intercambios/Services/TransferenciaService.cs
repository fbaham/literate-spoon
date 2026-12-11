using System.Text;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Intercambios.Dtos;
using AliquaLab.Domain.Entities;
using Microsoft.Extensions.Logging;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.Intercambios.Services;

/// <summary>
/// Reglas de <c>Menu31_Transferencias</c>: seleccionar órdenes, escribirlas en <c>ordenes.txt</c> e incorporar ese
/// archivo en otra base.
/// </summary>
/// <remarks>
/// A diferencia del legacy: una orden que ya existe nunca se modifica (en cualquier numeración, no solo en las
/// mensual y anual por centro); un documento que pertenece a un paciente con otro nombre rechaza la orden en lugar de
/// duplicar el documento; y cada orden se graba completa o nada.
/// </remarks>
public sealed class TransferenciaService : ITransferenciaService
{
    private readonly ITransferenciaData _data;
    private readonly IRecepcionData _centers;
    private readonly IPacienteData _patients;
    private readonly IAuthorizationService _authorization;
    private readonly ICurrentSession _session;
    private readonly ILogger<TransferenciaService> _logger;

    public TransferenciaService(
        ITransferenciaData data,
        IRecepcionData centers,
        IPacienteData patients,
        IAuthorizationService authorization,
        ICurrentSession session,
        ILogger<TransferenciaService> logger)
    {
        _data = data;
        _centers = centers;
        _patients = patients;
        _authorization = authorization;
        _session = session;
        _logger = logger;
    }

    public Task<IReadOnlyList<LookupItem>> GetCentersAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return _centers.GetCentersAsync(cancellationToken);
    }

    public Task<IReadOnlyList<OrdenTransferible>> ListAsync(
        TransferenciaFiltro filter, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(filter);

        var from = filter.NumeroDesde ?? filter.NumeroHasta;
        var to = filter.NumeroHasta ?? filter.NumeroDesde;

        if (filter.Desde > filter.Hasta || from > to)
        {
            throw Invalid("El inicio del rango es posterior al final.");
        }

        return _data.ListAsync(filter with { NumeroDesde = from, NumeroHasta = to }, cancellationToken);
    }

    public async Task<int> ExportAsync(
        IReadOnlyList<OrdenTransferible> orders, string folder, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ArgumentNullException.ThrowIfNull(orders);
        EnsureFolder(folder);

        if (orders.Count == 0)
        {
            throw Invalid("No hay órdenes seleccionadas.");
        }

        var data = await _data.ReadAsync(orders, cancellationToken);
        var lines = TransferenciaArchivo.Write(data);
        var path = Path.Combine(folder, TransferenciaArchivo.FileName);
        var temporary = path + ".tmp";

        try
        {
            // Se escribe aparte y se reemplaza al final: un corte no deja un archivo a medias.
            await File.WriteAllLinesAsync(temporary, lines, new UTF8Encoding(false), cancellationToken);
            File.Move(temporary, path, overwrite: true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new ConflictException("No se pudo escribir el archivo en la carpeta indicada.");
        }
        finally
        {
            if (File.Exists(temporary))
            {
                File.Delete(temporary);
            }
        }

        _logger.LogInformation("Transferencia: {Count} órdenes exportadas.", data.Count);

        return data.Count;
    }

    public async Task<ResultadoTransferencia> ImportAsync(
        string folder, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        EnsureFolder(folder);
        var path = Path.Combine(folder, TransferenciaArchivo.FileName);

        if (!File.Exists(path))
        {
            throw new NotFoundException($"No existe el archivo {TransferenciaArchivo.FileName} en la carpeta indicada.");
        }

        string[] lines;

        try
        {
            lines = await File.ReadAllLinesAsync(path, cancellationToken);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new ConflictException("No se pudo leer el archivo.");
        }

        var orders = TransferenciaArchivo.Read(lines);
        var byStation = (await _patients.GetParametersAsync(cancellationToken)).NumeracionPorEstacion;
        var station = _session.Current?.Station ?? string.Empty;
        var imported = 0;
        var existing = 0;
        var rejected = new List<string>();

        for (var i = 0; i < orders.Count; i++)
        {
            var order = orders[i];

            try
            {
                // Se pregunta antes de crear el paciente: una orden repetida no deja nada nuevo.
                if (await _data.ExistsAsync(order, cancellationToken))
                {
                    existing++;
                    continue;
                }

                var patient = await ResolvePatientAsync(
                    order.Paciente, byStation ? station : string.Empty, cancellationToken);

                if (await _data.InsertAsync(order, patient, station, cancellationToken))
                {
                    imported++;
                }
                else
                {
                    existing++;
                }
            }
            catch (Exception exception) when (exception is ConflictException or NotFoundException)
            {
                rejected.Add($"Orden {i + 1} del archivo: {exception.Message}");
            }
        }

        _logger.LogInformation(
            "Transferencia: {Imported} órdenes importadas, {Existing} existentes, {Rejected} rechazadas.",
            imported, existing, rejected.Count);

        return new ResultadoTransferencia(imported, existing, rejected);
    }

    private static ValidationException Invalid(string message)
    {
        return new ValidationException([new ValidationError("Transferencia", message)]);
    }

    private static void EnsureFolder(string folder)
    {
        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
        {
            throw Invalid("Indique una carpeta existente.");
        }
    }

    /// <summary>Número del paciente en esta base; lo crea si no está.</summary>
    private async Task<string> ResolvePatientAsync(
        IReadOnlyDictionary<string, string> row, string station, CancellationToken cancellationToken)
    {
        string Of(string field) => row.GetValueOrDefault(field, string.Empty);

        var document = Of("cedula");
        var name = Of("nombre");

        if (name.Length == 0)
        {
            throw new ConflictException("El paciente no tiene nombre.");
        }

        if (document.Length == 0)
        {
            var found = await _data.FindUndocumentedPatientAsync(name, Of("fnacimiento"), cancellationToken);

            if (found is not null)
            {
                return found;
            }
        }
        else if (await _patients.FindByDocumentAsync(document, cancellationToken) is { } patient)
        {
            return string.Equals(patient.Nombre.Trim(), name.Trim(), StringComparison.CurrentCultureIgnoreCase)
                ? patient.Id
                : throw new ConflictException("El documento ya pertenece a un paciente con otro nombre.");
        }

        var created = await _patients.InsertAsync(
            [
                new Paciente
                {
                    Cedula = document,
                    Nombre = name,
                    Sexo = Of("sexo"),
                    FechaNacimiento = Of("fnacimiento"),
                    Edad = Of("edad"),
                    Elemento11 = Of("elemento11"),
                    Elemento12 = Of("elemento12"),
                    Elemento13 = Of("elemento13"),
                    Elemento14 = Of("elemento14"),
                    Elemento15 = Of("elemento15"),
                    FechaIngreso = Of("fingreso"),
                },
            ],
            station,
            cancellationToken);

        return created[0]
            ?? throw new ConflictException("El paciente se registró desde otra estación; vuelva a importar.");
    }

    private void EnsureAccess()
    {
        _authorization.EnsureCanAccess(Modulo.Transferencias);
    }
}
