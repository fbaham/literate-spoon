using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Features.Recepcion.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.ValueObjects;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Orden de un día de atención, con lo que necesita la recepción.</summary>
/// <param name="Peticiones">Solo traen línea, examen, estado y etiquetas.</param>
public sealed record OrdenDelDia(
    long Unico,
    long Numero,
    PeriodoMensual Periodo,
    string Procedencia,
    string IdPaciente,
    IReadOnlyList<Peticion> Peticiones);

/// <summary>Registro de ingreso o recepción de un examen (<c>logsL</c>).</summary>
public sealed record RegistroMuestra(long Unico, int Linea, string Accion, string Detalle);

/// <summary>Un tubo a registrar y los exámenes que van en él.</summary>
public sealed record TuboAGrabar(string CodigoBarras, string Condicion, IReadOnlyList<int> Lineas);

/// <param name="Tubos">Tubos leídos de una orden.</param>
/// <param name="Etiquetas">Texto de <c>etiquetas</c> para los exámenes que todavía no las tienen grabadas.</param>
/// <param name="AgregarComentario">Agregar el comentario de la sección en los rechazos.</param>
/// <param name="Momento">Fecha y hora clínica de la recepción.</param>
/// <param name="Usuario">Código del usuario.</param>
/// <param name="Estacion">Código de la estación.</param>
public sealed record GrabacionRecepcion(
    IReadOnlyList<TuboAGrabar> Tubos,
    IReadOnlyDictionary<int, string> Etiquetas,
    bool AgregarComentario,
    DateTime Momento,
    string Usuario,
    string Estacion);

/// <summary>Consultas y grabación de la recepción de muestras.</summary>
public interface IRecepcionData
{
    /// <summary>Órdenes atendidas ese día; <paramref name="numbering"/> define el número visible.</summary>
    /// <exception cref="Exceptions.ConflictException">La base usa índices anuales de órdenes.</exception>
    Task<IReadOnlyList<OrdenDelDia>> GetDayOrdersAsync(
        string numbering, DateOnly date, CancellationToken cancellationToken = default);

    /// <summary>Ingresos y recepciones de las órdenes, lo más reciente primero.</summary>
    Task<IReadOnlyList<RegistroMuestra>> GetSampleLogsAsync(
        PeriodoMensual period, IReadOnlyCollection<long> orders, CancellationToken cancellationToken = default);

    /// <summary>Cuáles de esos exámenes se recepcionan (<c>examenesdefL.recepcionable</c>).</summary>
    Task<IReadOnlyCollection<string>> GetReceivableExamsAsync(
        IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LookupItem>> GetCentersAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LookupItem>> GetCenterGroupsAsync(CancellationToken cancellationToken = default);

    /// <summary>Códigos de los centros de una agrupación; vacío si no existe.</summary>
    Task<IReadOnlyList<string>> GetGroupCentersAsync(string group, CancellationToken cancellationToken = default);

    /// <summary>La conexión web está activa (<c>parametrosgloL.web</c>).</summary>
    Task<bool> IsWebEnabledAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Registra las recepciones de una orden en una sola transacción y respetando la marca de bloqueo del legacy. No
    /// toca exámenes validados, revisados o eliminados, ni resultados existentes. Repetir la misma condición sobre un
    /// tubo no vuelve a grabar nada.
    /// </summary>
    /// <exception cref="Exceptions.ConflictException">La etiqueta de un examen cambió desde que se leyó.</exception>
    Task<ResultadoRecepcion> SaveReceptionAsync(
        PeriodoMensual period,
        long unico,
        string origin,
        GrabacionRecepcion reception,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CondicionDto>> GetConditionsAsync(CancellationToken cancellationToken = default);

    /// <summary><c>false</c> si el código ya existe.</summary>
    Task<bool> CreateConditionAsync(CondicionDto condition, CancellationToken cancellationToken = default);

    /// <summary><c>false</c> si no existe.</summary>
    Task<bool> UpdateConditionAsync(CondicionDto condition, CancellationToken cancellationToken = default);

    /// <summary><c>false</c> si no existe.</summary>
    Task<bool> DeleteConditionAsync(string code, CancellationToken cancellationToken = default);
}
