using AliquaLab.Application.Common.Interfaces;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Labels;

/// <summary>Formato y cola de etiquetas sobre <c>labocenter</c>, con SQL parametrizado.</summary>
public sealed class LabelData : ILabelData
{
    private const int CommandColumns = 15;

    private static readonly string InsertSql =
        $"""
        INSERT INTO [dbo].[etiquetasL] ({string.Join(", ", Enumerable.Range(1, CommandColumns).Select(i => $"cmd{i}"))}, n, procedencia)
        VALUES ({string.Join(", ", Enumerable.Range(1, CommandColumns).Select(i => $"@cmd{i}"))}, @n, @queueName)
        """;

    private readonly IDbConnectionFactory _connectionFactory;

    public LabelData(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<LabelStationSettings?> FindStationSettingsAsync(
        string station, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var row = await connection.QueryFirstOrDefaultAsync<StationRow>(new CommandDefinition(
            "SELECT TOP (1) puerto, formato, ancho, margen1 FROM [dbo].[parametroslocL] WHERE estacion = @station AND red = 1",
            new { station },
            cancellationToken: cancellationToken));

        return row is null
            ? null
            : new LabelStationSettings(row.Puerto ?? string.Empty, row.Formato ?? 0, row.Margen1 ?? 0, row.Ancho ?? 0);
    }

    public async Task<IReadOnlyList<LabelElement>> GetElementsAsync(int format, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<ElementRow>(new CommandDefinition(
            """
            SELECT elemento, numero, habilitado, tipo, formato, posicionx, posiciony
            FROM [dbo].[elementosinfL]
            WHERE seccion = N'B' AND conjunto = @format
            ORDER BY elemento
            """,
            new { format },
            cancellationToken: cancellationToken));

        return rows
            .Select(r => new LabelElement(
                r.Elemento ?? 0,
                r.Numero ?? 0,
                r.Habilitado == 1,
                r.Tipo ?? string.Empty,
                r.Formato ?? string.Empty,
                r.Posicionx ?? 0,
                r.Posiciony ?? 0))
            .ToList();
    }

    public async Task EnqueueAsync(
        IReadOnlyList<QueuedLabel> labels, string queueName, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        foreach (var label in labels)
        {
            var parameters = new DynamicParameters();

            // Las columnas sin comando quedan vacías, como en el legacy.
            for (var i = 0; i < CommandColumns; i++)
            {
                parameters.Add($"cmd{i + 1}", i < label.Commands.Count ? label.Commands[i] : string.Empty);
            }

            parameters.Add("n", label.Number);
            parameters.Add("queueName", queueName);

            await connection.ExecuteAsync(new CommandDefinition(
                InsertSql, parameters, transaction, cancellationToken: cancellationToken));
        }

        await transaction.CommitAsync(cancellationToken);
    }

    private sealed class StationRow
    {
        public string? Puerto { get; set; }

        public short? Formato { get; set; }

        public int? Ancho { get; set; }

        public short? Margen1 { get; set; }
    }

    private sealed class ElementRow
    {
        public short? Elemento { get; set; }

        public short? Numero { get; set; }

        public short? Habilitado { get; set; }

        public string? Tipo { get; set; }

        public string? Formato { get; set; }

        public short? Posicionx { get; set; }

        public short? Posiciony { get; set; }
    }
}
