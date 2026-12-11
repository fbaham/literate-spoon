using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.ValueObjects;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Datos de la estación que intervienen en la numeración de una orden nueva.</summary>
/// <param name="Estacion">Código de la estación; se usa cuando la numeración interna es por estación.</param>
/// <param name="Externo">Número externo (columna <c>externo</c> del índice).</param>
/// <param name="Manual">Número digitado a mano (columna <c>manual</c> del índice).</param>
public sealed record SolicitudNumeracion(string Estacion = "", long Externo = 0, long Manual = 0);

/// <summary>Resultados a grabar en una petición.</summary>
/// <param name="Resultados">Solo se escriben las líneas incluidas; las demás no se tocan.</param>
/// <param name="Estado">Estado nuevo; <c>null</c> conserva el actual.</param>
/// <param name="Validador">Código del validador; <c>null</c> conserva el actual.</param>
/// <param name="FechaValidacion">Fecha de validación en texto legacy; <c>null</c> conserva la actual.</param>
/// <param name="PermitirValidados">Debe pedirse para modificar un examen ya validado o revisado.</param>
public sealed record GrabacionResultados(
    IReadOnlyList<ResultadoExamen> Resultados,
    string? Estado = null,
    string? Validador = null,
    string? FechaValidacion = null,
    bool PermitirValidados = false);

/// <summary>
/// Órdenes y peticiones. Cada escritura es una sola transacción y solo toca las columnas que el modelo conoce.
/// </summary>
public interface IOrdenData
{
    /// <summary>Mes de la orden según el índice <c>ordenesL</c>; <c>null</c> si no está.</summary>
    Task<PeriodoMensual?> FindPeriodAsync(long unico, CancellationToken cancellationToken = default);

    /// <summary>Orden con sus peticiones (incluidas las eliminadas); <c>null</c> si no existe.</summary>
    Task<Orden?> GetAsync(PeriodoMensual period, long unico, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asigna los correlativos y graba índice, orden y peticiones. Devuelve la orden con sus números. Respeta la marca
    /// de bloqueo del legacy; lanza <see cref="ConflictException"/> si otra estación no la libera a tiempo y
    /// <see cref="NotFoundException"/> si no existen las tablas del mes.
    /// </summary>
    Task<Orden> CreateAsync(Orden orden, SolicitudNumeracion numeracion, CancellationToken cancellationToken = default);

    /// <summary>
    /// Modifica elementos (solo los incluidos), cuenta, observación y urgencia. No cambia números, paciente, estado
    /// ni contadores.
    /// </summary>
    Task UpdateAsync(Orden orden, CancellationToken cancellationToken = default);

    /// <summary>
    /// Modifica los datos administrativos de una petición (observación, muestra, valores de pago, registro, etiquetas y
    /// condición). No cambia examen, estado ni resultados.
    /// </summary>
    Task UpdatePeticionAsync(PeriodoMensual period, Peticion peticion, CancellationToken cancellationToken = default);

    /// <summary>
    /// Graba resultados y, si cambia el estado, recalcula el contador de validados de la orden. Lanza
    /// <see cref="ConflictException"/> si el examen está validado y no se pidió modificarlo.
    /// </summary>
    Task SaveResultadosAsync(
        PeriodoMensual period,
        long unico,
        int linea,
        GrabacionResultados grabacion,
        CancellationToken cancellationToken = default);
}
