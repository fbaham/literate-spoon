using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Workstation.Dtos;
using AliquaLab.Infrastructure.Data.Legacy;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Workstation;

/// <summary>Estación y parámetros sobre <c>labocenter</c>, con SQL parametrizado y solo de lectura.</summary>
public sealed class WorkstationData : IWorkstationData
{
    private const string GlobalTable = "parametrosgloL";

    /// <summary>Columnas de <c>parametrosgloL</c> (de más de cien) que usa la aplicación.</summary>
    private static readonly string[] GlobalColumns = ["laboratorio", "servidor", "alcance"];

    private readonly IDbConnectionFactory _connectionFactory;
    private readonly LegacySchemaCatalog _catalog;

    public WorkstationData(IDbConnectionFactory connectionFactory, LegacySchemaCatalog catalog)
    {
        _connectionFactory = connectionFactory;
        _catalog = catalog;
    }

    public async Task<string?> FindStationCodeAsync(string hostName, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<string?>(new CommandDefinition(
            "SELECT TOP (1) estacion FROM [dbo].[parametroslocL] WHERE nombre = @hostName AND red = 1 ORDER BY estacion",
            new { hostName },
            cancellationToken: cancellationToken));
    }

    public async Task<string?> FindStationInteractionAsync(string station, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<string?>(new CommandDefinition(
            "SELECT TOP (1) interaccion FROM [dbo].[parametroslocL] WHERE estacion = @station AND red = 1",
            new { station },
            cancellationToken: cancellationToken));
    }

    public async Task<GlobalParameters?> FindGlobalParametersAsync(CancellationToken cancellationToken = default)
    {
        // Las instalaciones antiguas pueden no tener todas las columnas.
        var columns = await _catalog.BuildSelectListAsync(GlobalTable, GlobalColumns, cancellationToken);

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var row = await connection.QueryFirstOrDefaultAsync<GlobalRow>(new CommandDefinition(
            $"SELECT TOP (1) {columns} FROM [dbo].[{GlobalTable}]",
            cancellationToken: cancellationToken));

        return row is null
            ? null
            : new GlobalParameters(row.Laboratorio ?? string.Empty, row.Servidor ?? string.Empty, row.Alcance == 1);
    }

    public async Task<int?> FindUserStartupModuleAsync(string userCode, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<short?>(new CommandDefinition(
            "SELECT TOP (1) predeterminado FROM [dbo].[usuariosL] WHERE codigo = @userCode",
            new { userCode },
            cancellationToken: cancellationToken));
    }

    public async Task<string> GetDatabaseServerNameAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        // Solo el servidor: la cadena de conexión no sale de Infrastructure.
        return connection.DataSource;
    }

    private sealed class GlobalRow
    {
        public string? Laboratorio { get; set; }

        public string? Servidor { get; set; }

        public short? Alcance { get; set; }
    }
}
