using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Parámetros de <c>parametrosgloL</c> que afectan a los pacientes.</summary>
/// <param name="ValidaRut">Exigir dígito verificador correcto.</param>
/// <param name="NumeracionPorEstacion">Cada estación tiene su propio correlativo de pacientes.</param>
/// <param name="NumeracionOrden">Correlativo que identifica las órdenes (<c>diario</c>, <c>mensual</c>, ...).</param>
public sealed record PacienteParameters(
    bool ValidaRut,
    bool CedulaObligatoria,
    bool SexoObligatorio,
    bool EdadObligatoria,
    bool NumeracionPorEstacion,
    string NumeracionOrden);

/// <summary>Grupo etario (<c>elementosdetL</c>, número 45).</summary>
public sealed record AgeGroup(string Code, long From, long To, string Unit);

/// <summary>Definición de uno de los campos adicionales del paciente.</summary>
public sealed record PacienteField(int Number, string Label, int Position);

/// <summary>Criterios ya normalizados. Las listas vacías o los nulos no filtran.</summary>
/// <param name="Documents">El documento debe ser alguno de estos.</param>
/// <param name="DocumentPattern">Patrón del documento, con '_' por cada carácter desconocido.</param>
/// <param name="NameWords">Palabras que el nombre debe contener.</param>
/// <param name="NamePrefix">Texto con el que el nombre debe comenzar.</param>
/// <param name="Passport">Pasaporte (columna propia o documento terminado en <c>-P</c>).</param>
public sealed record PacienteFilter(
    IReadOnlyList<string> Documents,
    string? DocumentPattern,
    IReadOnlyList<string> NameWords,
    string? NamePrefix,
    string? Passport);

/// <summary>Orden de un paciente según el índice general <c>ordenesL</c>.</summary>
public sealed record PacienteOrder(long Unico, long Numero, int Day, int Month, int Year, string Period);

/// <summary>Examen de una orden; <paramref name="Results"/> trae las líneas <c>resultadoN</c> sin interpretar.</summary>
public sealed record PacienteOrderExam(long Unico, string Code, string Status, IReadOnlyList<string> Results);

/// <summary>Detalle mensual de un grupo de órdenes: cuentas por número interno y exámenes.</summary>
public sealed record PacienteOrderDetail(
    IReadOnlyDictionary<long, string> Accounts, IReadOnlyList<PacienteOrderExam> Exams);

/// <summary>Acceso a datos de pacientes.</summary>
public interface IPacienteData
{
    /// <summary>Parámetros del laboratorio; si no hay fila, se valida el RUT y nada más es obligatorio.</summary>
    Task<PacienteParameters> GetParametersAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PacienteField>> GetFieldsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AgeGroup>> GetAgeGroupsAsync(CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Paciente> Items, int TotalCount)> SearchAsync(
        PacienteFilter filter, int skip, int take, CancellationToken cancellationToken = default);

    Task<Paciente?> FindAsync(string id, CancellationToken cancellationToken = default);

    Task<Paciente?> FindByDocumentAsync(string document, CancellationToken cancellationToken = default);

    /// <summary>
    /// Graba los pacientes en una sola transacción, asignando identificadores desde <c>correlativosL</c>. Omite los
    /// que tienen un documento ya registrado o repetido en la lista. Devuelve un elemento por paciente, en el mismo
    /// orden: el identificador asignado o <c>null</c> si se omitió.
    /// </summary>
    /// <param name="station">Estación dueña del correlativo; vacío para el correlativo general.</param>
    Task<IReadOnlyList<string?>> InsertAsync(
        IReadOnlyList<Paciente> patients, string station, CancellationToken cancellationToken = default);

    /// <summary>
    /// Modifica el paciente <see cref="Paciente.Id"/> en una transacción, sin tocar la fecha de ingreso. Lanza
    /// <see cref="Exceptions.NotFoundException"/> si no existe y <see cref="Exceptions.ConflictException"/> si otro
    /// paciente tiene el documento nuevo o el identificador está repetido.
    /// </summary>
    Task UpdateAsync(Paciente patient, CancellationToken cancellationToken = default);

    /// <param name="numbering">Correlativo que se devuelve como número de la orden.</param>
    Task<(IReadOnlyList<PacienteOrder> Items, int TotalCount)> GetOrdersAsync(
        string patientId, string numbering, int skip, int take, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cuentas y exámenes no eliminados de las órdenes indicadas, todas del mismo período. Un período sin tablas
    /// devuelve vacío.
    /// </summary>
    Task<PacienteOrderDetail> GetOrderDetailAsync(
        string period, IReadOnlyList<long> orders, CancellationToken cancellationToken = default);
}
