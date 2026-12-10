using AliquaLab.Application.Common.Interfaces;
using Dapper;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Infrastructure.Data;

/// <summary>Resultado del chequeo de inicio; <see cref="UserMessage"/> es seguro de mostrar al usuario.</summary>
public sealed record DatabaseHealthResult(bool IsHealthy, string UserMessage);

/// <summary>Verifica la conexión (SELECT 1) y la existencia de la tabla parametrosgloL, sin leer datos.</summary>
public sealed class DatabaseHealthCheck
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ILogger<DatabaseHealthCheck> _logger;

    public DatabaseHealthCheck(IDbConnectionFactory connectionFactory, ILogger<DatabaseHealthCheck> logger)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
    }

    public async Task<DatabaseHealthResult> CheckAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

            await connection.ExecuteScalarAsync<int>(new CommandDefinition("SELECT 1", cancellationToken: cancellationToken));

            var tableCount = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                "SELECT COUNT(*) FROM sys.tables WHERE name = @name",
                new { name = "parametrosgloL" },
                cancellationToken: cancellationToken));

            if (tableCount == 0)
            {
                _logger.LogError("La base de datos no contiene la tabla requerida parametrosgloL");
                return new DatabaseHealthResult(
                    false,
                    "La base de datos configurada no corresponde al laboratorio (falta la tabla de parámetros). Revise el nombre de la base de datos.");
            }

            _logger.LogInformation("Conexión a la base de datos OK");
            return new DatabaseHealthResult(true, "Conexión a la base de datos OK");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            // Se registra la excepción (los mensajes de SqlClient no incluyen la clave) y nunca la cadena de conexión.
            _logger.LogError(ex, "No se pudo conectar a la base de datos");
            return new DatabaseHealthResult(
                false,
                "No se pudo conectar a la base de datos del laboratorio. Verifique que el servidor esté disponible y que las credenciales sean correctas, o contacte a soporte.");
        }
    }
}