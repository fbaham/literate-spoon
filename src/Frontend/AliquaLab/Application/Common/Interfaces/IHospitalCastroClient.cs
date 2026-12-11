namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Servicios web del Hospital de Castro: admisión, laboratorio BK y certificado FONASA
/// (<c>Integrations:HospitalCastro</c>).
/// </summary>
/// <remarks>
/// Todas las operaciones lanzan <see cref="Exceptions.NotFoundException"/> si el servicio no está configurado,
/// <see cref="Exceptions.ValidationException"/> si los datos no se pueden enviar y
/// <see cref="Exceptions.ConflictException"/> si no responde o responde un error. Las filas devueltas son columna →
/// valor (sin distinguir mayúsculas); una columna nula no aparece.
/// </remarks>
public interface IHospitalCastroClient
{
    /// <summary><c>cuentacorriente</c>: datos del paciente de una cuenta corriente. Es lectura: se reintenta.</summary>
    Task<IReadOnlyList<IReadOnlyDictionary<string, string>>> GetCurrentAccountAsync(
        string accountNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// <c>recibearchivoexamen</c>: archivos de exámenes de una fecha, cada uno en la columna <c>archivo</c>. No se sabe
    /// si la consulta los marca como entregados, por lo que no se reintenta.
    /// </summary>
    Task<IReadOnlyList<IReadOnlyDictionary<string, string>>> FetchExamFilesAsync(
        string fileName, string date, CancellationToken cancellationToken = default);

    /// <summary><c>enviararchivoexamen</c>. Devuelve la respuesta del servidor. No se reintenta.</summary>
    Task<string> SendExamFileAsync(string fileName, string contents, CancellationToken cancellationToken = default);

    /// <summary><c>ServicioCertificadorFonasaHC</c>. Emite un certificado, por lo que no se reintenta.</summary>
    /// <param name="rut">RUT sin puntos ni dígito verificador.</param>
    /// <param name="checkDigit">Dígito verificador.</param>
    /// <param name="cancellationToken">Cancelación.</param>
    Task<FonasaCertificate> CertifyFonasaAsync(
        int rut, string checkDigit, CancellationToken cancellationToken = default);
}

/// <summary>Campos del certificado FONASA por bloque (nombre del elemento → valor).</summary>
public sealed class FonasaCertificate
{
    /// <summary>Bloque <c>beneficiarioTO</c> (nombres, apell1, fechaNacimiento, genero, direccion, desComuna…).</summary>
    public required IReadOnlyDictionary<string, string> Beneficiary { get; init; }

    /// <summary>Bloque <c>afiliadoTO</c> (rutafili, dgvafili, tramo, nombres…).</summary>
    public required IReadOnlyDictionary<string, string> Affiliate { get; init; }

    /// <summary>Bloque <c>replyTO</c>.</summary>
    public required IReadOnlyDictionary<string, string> Reply { get; init; }

    /// <summary>Campos fuera de los bloques anteriores.</summary>
    public required IReadOnlyDictionary<string, string> Other { get; init; }
}
