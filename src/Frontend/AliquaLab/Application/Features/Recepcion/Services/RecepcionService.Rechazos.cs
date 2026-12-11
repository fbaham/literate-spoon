using System.Globalization;
using System.Text;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Recepcion.Dtos;
using AliquaLab.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Application.Features.Recepcion.Services;

// Envío de rechazos al servidor web (Menu22_Recepcion.SubirRechazosFtp).
public sealed partial class RecepcionService
{
    private const string FtpDestination = "web";
    private const string RemoteFolder = "data";

    public async Task<int> SendRejectionsAsync(
        RecepcionFiltro filter, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (!_authorization.HasPermission(Permission.WebEnvioResultados))
        {
            throw new ForbiddenAccessException("No tiene permiso para enviar datos a la web.");
        }

        if (!await _data.IsWebEnabledAsync(cancellationToken))
        {
            throw new ConflictException("La conexión web no está activa en la parametrización del sistema.");
        }

        var rejected = (await LoadDayAsync(filter, cancellationToken))
            .Where(t => t.Dto.Condicion.Length > 0 && !CondicionMuestra.EsAceptada(t.Dto.Condicion))
            .ToList();

        if (rejected.Count == 0)
        {
            return 0;
        }

        var date = filter.Fecha.ToString("dd'.'MM'.'yyyy", CultureInfo.InvariantCulture);
        var text = new StringBuilder();

        foreach (var (tube, order) in rejected)
        {
            var patient = await _patients.GetAsync(order.IdPaciente, cancellationToken);
            string[] fields =
            [
                date,
                tube.Numero.ToString(CultureInfo.InvariantCulture),
                patient.Cedula,
                patient.Nombre,
                $"Tubo {tube.CodigoBarras} {tube.Contenido}",
                tube.Condicion,
                order.Procedencia,
            ];
            text.Append(string.Join(';', fields.Select(Field))).Append("\r\n");
        }

        var name = $"Rechazos({filter.Fecha.ToString("ddMMyy", CultureInfo.InvariantCulture)}).lab";
        // Lleva datos de pacientes: carpeta temporal propia, que se borra siempre.
        var directory = Directory.CreateTempSubdirectory("aliqualab-");

        try
        {
            var path = Path.Combine(directory.FullName, name);
            await File.WriteAllTextAsync(path, text.ToString(), cancellationToken);
            await _files.UploadAsync(
                FtpDestination, path, $"{RemoteFolder}/{name}", cancellationToken: cancellationToken);
        }
        finally
        {
            try
            {
                directory.Delete(recursive: true);
            }
            catch (IOException exception)
            {
                _logger.LogWarning(exception, "No se pudo borrar el archivo temporal de rechazos.");
            }
        }

        _logger.LogInformation("Enviadas {Count} muestras rechazadas.", rejected.Count);

        return rejected.Count;
    }

    /// <summary>El archivo separa campos con punto y coma y registros con saltos de línea.</summary>
    private static string Field(string value)
    {
        return value.Replace(';', ',').ReplaceLineEndings(" ");
    }
}
