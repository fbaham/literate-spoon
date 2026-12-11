using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using Dapper;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Infrastructure.Data.Features.Ordenes;

/// <summary>Espera máxima y frecuencia de reintento de la marca de bloqueo del legacy.</summary>
public sealed record OrdenLockOptions(TimeSpan Timeout, TimeSpan RetryDelay)
{
    public static readonly OrdenLockOptions Default = new(TimeSpan.FromSeconds(15), TimeSpan.FromMilliseconds(100));
}

/// <summary>
/// Marca de bloqueo con la que Neolab coordina el ingreso de órdenes: <c>parametrosgloL.bloqueo</c> (tipo 1, global) o
/// <c>elementos1L.bloqueo</c> (tipo 2, por procedencia). Se toma con un único <c>UPDATE</c> condicionado, confirmado
/// de inmediato para que las demás estaciones la vean, y se libera al desechar el objeto. Nunca se fuerza la de otro.
/// </summary>
internal sealed class LegacyOrderMark : IAsyncDisposable
{
    private const int Global = 1;
    private const int ByOrigin = 2;
    private const int ReleaseAttempts = 3;

    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ILogger _logger;
    private readonly string? _releaseSql;
    private readonly string _origin;

    private LegacyOrderMark(IDbConnectionFactory connectionFactory, ILogger logger, string? releaseSql, string origin)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
        _releaseSql = releaseSql;
        _origin = origin;
    }

    /// <param name="type">Valor de <c>parametrosgloL.tipobloqueo</c>; si no es 1 ni 2 no hay marca que tomar.</param>
    public static async Task<LegacyOrderMark> AcquireAsync(
        IDbConnectionFactory connectionFactory,
        ILogger logger,
        int type,
        string origin,
        OrdenLockOptions options,
        CancellationToken cancellationToken)
    {
        if (type is not (Global or ByOrigin))
        {
            return new LegacyOrderMark(connectionFactory, logger, null, origin);
        }

        var table = type == Global ? "[dbo].[parametrosgloL]" : "[dbo].[elementos1L]";
        var filter = type == Global ? "1 = 1" : "codigo = @origin";
        var acquire = $"UPDATE {table} SET bloqueo = 1 WHERE {filter} AND ISNULL(bloqueo, 0) = 0";
        var started = TimeProvider.System.GetTimestamp();

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            await using (var connection = await connectionFactory.OpenAsync(cancellationToken))
            {
                // Sin token: una cancelación a mitad del UPDATE podría dejar la marca tomada y sin dueño.
                if (await connection.ExecuteAsync(acquire, new { origin }) > 0)
                {
                    return new LegacyOrderMark(
                        connectionFactory, logger, $"UPDATE {table} SET bloqueo = 0 WHERE {filter}", origin);
                }

                var exists = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                    $"SELECT COUNT(*) FROM {table} WHERE {filter}",
                    new { origin },
                    cancellationToken: cancellationToken));

                if (exists == 0)
                {
                    throw new ConflictException(type == Global
                        ? "No existe la parametrización global."
                        : "La procedencia de la orden no existe; no se puede bloquear su numeración.");
                }
            }

            if (TimeProvider.System.GetElapsedTime(started) >= options.Timeout)
            {
                throw new ConflictException(
                    "La numeración de órdenes está bloqueada por otra estación. Intente nuevamente en unos momentos.");
            }

            await Task.Delay(options.RetryDelay, cancellationToken);
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_releaseSql is null)
        {
            return;
        }

        // No lanza: puede correr después del commit, y un error aquí haría creer que la orden no se grabó.
        for (var attempt = 1; attempt <= ReleaseAttempts; attempt++)
        {
            try
            {
                await using var connection = await _connectionFactory.OpenAsync(CancellationToken.None);
                await connection.ExecuteAsync(_releaseSql, new { origin = _origin });
                return;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "No se pudo liberar la marca de bloqueo de órdenes (intento {Attempt}).", attempt);

                if (attempt < ReleaseAttempts)
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(500));
                }
            }
        }
    }
}
