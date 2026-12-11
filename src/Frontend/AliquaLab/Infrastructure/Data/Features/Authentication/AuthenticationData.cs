using System.Data;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Domain.Entities;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Authentication;

/// <summary>Usuarios e ingresos sobre <c>labocenter</c>, con SQL parametrizado.</summary>
public sealed class AuthenticationData : IAuthenticationData
{
    private readonly IDbConnectionFactory _connectionFactory;

    public AuthenticationData(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<UserCredentials?> FindUserByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        // La tabla no tiene clave única: con nombres repetidos no se puede saber quién ingresa.
        var rows = (await connection.QueryAsync<UserRow>(new CommandDefinition(
            """
            SELECT TOP (2) codigo AS Code, nombre AS Name, acceso AS Password, perfil AS Profile,
                   admin AS AdminLevel, habilitado AS Enabled, funcion AS Role, correo AS Email
            FROM [dbo].[usuariosL]
            WHERE nombre = @name
            """,
            new { name },
            cancellationToken: cancellationToken))).AsList();

        if (rows.Count != 1)
        {
            return null;
        }

        var row = rows[0];

        return new UserCredentials
        {
            User = new Usuario
            {
                Codigo = row.Code ?? string.Empty,
                Nombre = row.Name ?? string.Empty,
                Perfil = row.Profile ?? string.Empty,
                Habilitado = row.Enabled == 1,
                Funcion = row.Role ?? string.Empty,
                Correo = row.Email ?? string.Empty,
                NivelAdministrador = row.AdminLevel ?? 0,
            },
            StoredPassword = row.Password ?? string.Empty,
        };
    }

    public async Task<string?> FindUserCodeAsync(string name, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<string?>(new CommandDefinition(
            "SELECT TOP (1) codigo FROM [dbo].[usuariosL] WHERE nombre = @name ORDER BY codigo",
            new { name },
            cancellationToken: cancellationToken));
    }

    public async Task<long> RegisterSignInAsync(
        string timestamp, string station, string userCode, string version, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        // ingresosL no tiene índices: se bloquea la tabla hasta el commit para no repetir el número de sesión.
        // La primera sesión de una estación es la 0, como en el legacy.
        var session = await connection.ExecuteScalarAsync<long>(new CommandDefinition(
            """
            SELECT ISNULL(MAX(sesion) + 1, 0)
            FROM [dbo].[ingresosL] WITH (TABLOCK, UPDLOCK, HOLDLOCK)
            WHERE estacion = @station
            """,
            new { station },
            transaction,
            cancellationToken: cancellationToken));

        await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO [dbo].[ingresosL] (fechahora, estacion, usuario, version, sesion, condicion, estado, cierre)
            VALUES (@timestamp, @station, @userCode, @version, @session, 1, 0, 0)
            """,
            new { timestamp, station, userCode, version, session },
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);

        return session;
    }

    public async Task CloseSessionAsync(string station, long session, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        await connection.ExecuteAsync(new CommandDefinition(
            "UPDATE [dbo].[ingresosL] SET condicion = 2 WHERE estacion = @station AND sesion = @session",
            new { station, session },
            cancellationToken: cancellationToken));
    }

    public async Task<bool> IsClosureRequestedAsync(string station, long session, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.ExecuteScalarAsync<bool>(new CommandDefinition(
            """
            SELECT CAST(CASE WHEN EXISTS (
                SELECT 1 FROM [dbo].[ingresosL]
                WHERE estacion = @station AND sesion = @session AND condicion = 1 AND cierre = 1)
            THEN 1 ELSE 0 END AS bit)
            """,
            new { station, session },
            cancellationToken: cancellationToken));
    }

    public async Task<string?> FindLastSignInAsync(string station, string userCode, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<string?>(new CommandDefinition(
            """
            SELECT TOP (1) fechahora FROM [dbo].[ingresosL]
            WHERE estacion = @station AND usuario = @userCode
            ORDER BY fechahora DESC
            """,
            new { station, userCode },
            cancellationToken: cancellationToken));
    }

    private sealed class UserRow
    {
        public string? Code { get; set; }

        public string? Name { get; set; }

        public string? Password { get; set; }

        public string? Profile { get; set; }

        public short? AdminLevel { get; set; }

        public short? Enabled { get; set; }

        public string? Role { get; set; }

        public string? Email { get; set; }
    }
}
