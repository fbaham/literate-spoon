using System.Data;
using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Equipos.Dtos;
using AliquaLab.Application.Features.Equipos.Services;
using AliquaLab.Domain.ValueObjects;
using AliquaLab.Infrastructure.Data.Legacy;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Equipos;

/// <summary>
/// <c>instanciaslogLAAAAMM</c>, <c>ordenesL</c>, <c>peticionesLAAAAMM</c> y <c>logsLAAAAMM</c>, con SQL
/// parametrizado.
/// </summary>
public sealed class EquipoCommunicationData : IEquipoCommunicationData
{
    private const int MaxResults = 50;

    // Marcas de que el resultado ya se validó o salió del laboratorio; no todos los meses tienen todas.
    private static readonly string[] ClosedTextColumns = ["fvalidacion", "validador"];
    private static readonly string[] ClosedFlagColumns = ["impreso", "transmitido", "enviado"];

    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IMonthlyTableResolver _tables;
    private readonly LegacySchemaCatalog _schema;

    public EquipoCommunicationData(
        IDbConnectionFactory connectionFactory, IMonthlyTableResolver tables, LegacySchemaCatalog schema)
    {
        _connectionFactory = connectionFactory;
        _tables = tables;
        _schema = schema;
    }

    public async Task AppendLogAsync(TramaPendiente frame, CancellationToken cancellationToken = default)
    {
        var table = await _tables.ResolveAsync(
            TablaMensual.InstanciasLog, PeriodoMensual.From(DateOnly.FromDateTime(frame.Recibida)), cancellationToken);
        var date = frame.Recibida.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        for (var row = 0; row * EquipoCommunicationService.RowLength < frame.Datos.Length; row++)
        {
            var start = row * EquipoCommunicationService.RowLength;
            var length = Math.Min(EquipoCommunicationService.RowLength, frame.Datos.Length - start);

            // Un reintento después de grabar (p. ej. se cortó antes de sacarla de la cola) no duplica la fila.
            await connection.ExecuteAsync(new CommandDefinition(
                $"""
                INSERT INTO {table.SqlName} (fecha, linea, unico, instancia, agente, accion, registro, secuencia)
                SELECT @Fecha, @Linea, 0, @Instancia, @Agente, N'Recepción', @Registro, @Secuencia
                WHERE NOT EXISTS (
                    SELECT 1 FROM {table.SqlName} WITH (UPDLOCK, HOLDLOCK)
                    WHERE instancia = @Instancia AND fecha = @Fecha AND secuencia = @Secuencia AND agente = @Agente
                        AND registro = @Registro)
                """,
                new
                {
                    Fecha = date,
                    Linea = row + 1,
                    frame.Instancia,
                    Agente = EntradaRegistro.AgentePropio,
                    Registro = frame.Datos.Substring(start, length),
                    Secuencia = frame.Secuencia + row,
                },
                transaction,
                cancellationToken: cancellationToken));
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<EntradaRegistro>> GetLogAsync(
        int instance, DateOnly date, CancellationToken cancellationToken = default)
    {
        MonthlyTable table;

        try
        {
            table = await _tables.ResolveAsync(TablaMensual.InstanciasLog, PeriodoMensual.From(date), cancellationToken);
        }
        catch (NotFoundException)
        {
            return [];
        }

        var columns = await _schema.GetColumnsAsync(table.Name, cancellationToken);
        var sequence = Has(columns, "secuencia") ? "CAST(ISNULL(secuencia, 0) AS int)" : "0";
        var agent = Has(columns, "agente") ? "ISNULL(agente, '')" : "''";
        var day = date.ToString("yyyyMMdd", CultureInfo.InvariantCulture);

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(string Fecha, int Secuencia, string Agente, string Registro)>(
            new CommandDefinition(
                $"""
                SELECT ISNULL(fecha, ''), {sequence}, {agent}, ISNULL(registro, '')
                FROM {table.SqlName}
                WHERE instancia = @instance AND fecha >= @from AND fecha <= @to
                ORDER BY fecha, 2
                """,
                new { instance, from = day + "000000", to = day + "235959" },
                cancellationToken: cancellationToken));

        return rows.Select(r => new EntradaRegistro(r.Fecha, r.Secuencia, r.Agente, r.Registro)).ToList();
    }

    public async Task<IReadOnlyList<MapeoEquipo>> GetMappingsAsync(
        int instance, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        // Sin filtrar por estación: la configuración graba '00' y los intérpretes del legacy tampoco la filtran.
        var rows = await connection.QueryAsync<(int Linea, string IdTecnica, string Codigo, string Examen,
            string Formato, string Categoria, bool Habilitado)>(new CommandDefinition(
            """
            SELECT CAST(ISNULL(linea, 0) AS int), ISNULL(idtec, ''), ISNULL(codigo, ''), ISNULL(examen, ''),
                ISNULL(formato, ''), ISNULL(categoria, ''), CAST(CASE WHEN habilitado = 1 THEN 1 ELSE 0 END AS bit)
            FROM [dbo].[instanciasdetL] WHERE instancia = @instance ORDER BY linea
            """,
            new { instance },
            cancellationToken: cancellationToken));

        return rows.Select(r => new MapeoEquipo(
            r.Linea, r.IdTecnica, r.Codigo, r.Examen, r.Formato, r.Categoria, r.Habilitado)).ToList();
    }

    public async Task<string> GetOrderNumberingAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<string?>(new CommandDefinition(
            "SELECT TOP (1) orden FROM [dbo].[parametrosgloL]", cancellationToken: cancellationToken)) ?? string.Empty;
    }

    public async Task<IReadOnlyList<OrdenEncontrada>> FindOrdersAsync(
        string numbering, long number, DateOnly date, CancellationToken cancellationToken = default)
    {
        var filter = numbering switch
        {
            "ganual" => "ganual = @number AND aa = @Year",
            "gmensual" => "gmensual = @number AND mm = @Month AND aa = @Year",
            "gdiario" => "gdiario = @number AND dd = @Day AND mm = @Month AND aa = @Year",
            "gunico" => "gunico = @number",
            "anual" => "anual = @number AND aa = @Year",
            "mensual" => "mensual = @number AND mm = @Month AND aa = @Year",
            "diario" => "diario = @number AND dd = @Day AND mm = @Month AND aa = @Year",
            "unico" => "unico = @number",
            _ => null,
        };

        if (filter is null)
        {
            return [];
        }

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(long Unico, string Tabla)>(new CommandDefinition(
            $"SELECT TOP (2) unico, ISNULL(tabla, '') FROM [dbo].[ordenesL] WHERE {filter}",
            new { number, date.Year, date.Month, date.Day },
            cancellationToken: cancellationToken));

        return rows.Select(r => new OrdenEncontrada(r.Unico, r.Tabla.Trim())).ToList();
    }

    public async Task<IReadOnlyList<PeticionEquipo>> GetRequestsAsync(
        string table, long order, CancellationToken cancellationToken = default)
    {
        var requests = await ResolveAsync(TablaMensual.Peticiones, table, cancellationToken);

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = (await connection.QueryAsync(new CommandDefinition(
                $"""
                SELECT * FROM {requests.SqlName}
                WHERE unico = @order AND ISNULL(estado, '') <> N'Eliminado' ORDER BY linea
                """,
                new { order },
                cancellationToken: cancellationToken)))
            .Select(r => new Dictionary<string, object?>(
                (IDictionary<string, object?>)r, StringComparer.OrdinalIgnoreCase))
            .ToList();

        var exams = (await connection.QueryAsync<(string Codigo, string Sigla, int Comunicable)>(new CommandDefinition(
                $"""
                SELECT codigo, ISNULL(sigla, ''), CAST(ISNULL(comunicable, 0) AS int) FROM [dbo].[examenesdefL]
                WHERE codigo IN (SELECT examen FROM {requests.SqlName} WHERE unico = @order)
                """,
                new { order },
                cancellationToken: cancellationToken)))
            .GroupBy(e => e.Codigo.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        return rows.Select(row =>
        {
            var exam = Text(row, "examen").Trim();
            var found = exams.TryGetValue(exam, out var definition);
            var lines = Math.Clamp((int)Number(row, "lineas"), 0, MaxResults);

            return new PeticionEquipo(
                (int)Number(row, "linea"),
                exam,
                found ? definition.Sigla : string.Empty,
                Text(row, "estado").Trim(),
                ClosedTextColumns.Any(c => Text(row, c).Trim() is not ("" or "0"))
                    || ClosedFlagColumns.Any(c => Number(row, c) > 0),
                found && definition.Comunicable == 1,
                Enumerable.Range(1, lines)
                    .Select(n => Text(row, "resultado" + n.ToString(CultureInfo.InvariantCulture)))
                    .ToList());
        }).ToList();
    }

    public async Task<bool> ApplyResultAsync(
        CambioResultado change, AuditoriaCarga audit, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(change.Posicion, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(change.Posicion, MaxResults);

        var requests = await ResolveAsync(TablaMensual.Peticiones, change.Tabla, cancellationToken);
        var logs = await ResolveAsync(TablaMensual.Logs, change.Tabla, cancellationToken);
        var columns = await _schema.GetColumnsAsync(requests.Name, cancellationToken);
        var column = "resultado" + change.Posicion.ToString(CultureInfo.InvariantCulture);
        var stillOpen = string.Concat(
            ClosedTextColumns.Where(c => Has(columns, c)).Select(c => $" AND LTRIM(ISNULL({c}, '')) IN ('', '0')")
                .Concat(ClosedFlagColumns.Where(c => Has(columns, c)).Select(c => $" AND ISNULL({c}, 0) <= 0")));

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        // La condición se evalúa al escribir: si otro usuario validó o cambió el resultado, no se toca.
        var updated = await connection.ExecuteAsync(new CommandDefinition(
            $"""
            UPDATE {requests.SqlName} SET {column} = @Nuevo, estado = N'Recibido'
            WHERE unico = @Unico AND linea = @Linea AND estado IN @states
                AND ISNULL({column}, '') = @Anterior COLLATE Latin1_General_BIN2{stillOpen}
            """,
            new { change.Nuevo, change.Unico, change.Linea, change.Anterior, states = EquipoCommunicationService.OpenStates },
            transaction,
            cancellationToken: cancellationToken));

        if (updated != 1)
        {
            await transaction.RollbackAsync(cancellationToken);
            return false;
        }

        await connection.ExecuteAsync(new CommandDefinition(
            $"""
            INSERT INTO {logs.SqlName} (fecha, accion, detalle, unico, linea, usuario, estacion)
            VALUES (@Fecha, N'Reenvío desde Registro', LEFT(@Detalle, 500), @Unico, @Linea, LEFT(@Usuario, 5),
                LEFT(@Estacion, 5))
            """,
            new { audit.Fecha, audit.Detalle, change.Unico, change.Linea, audit.Usuario, audit.Estacion },
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    private async Task<MonthlyTable> ResolveAsync(
        TablaMensual table, string suffix, CancellationToken cancellationToken)
    {
        return PeriodoMensual.TryParseTableSuffix(suffix, out var period)
            ? await _tables.ResolveAsync(table, period, cancellationToken)
            : throw new NotFoundException("La orden no indica un período válido.");
    }

    private static bool Has(IReadOnlyList<string> columns, string name) =>
        columns.Contains(name, StringComparer.OrdinalIgnoreCase);

    private static string Text(Dictionary<string, object?> row, string column) =>
        row.TryGetValue(column, out var value) ? Convert.ToString(value, CultureInfo.InvariantCulture) ?? "" : "";

    private static long Number(Dictionary<string, object?> row, string column) =>
        row.TryGetValue(column, out var value) && value is not null
            ? Convert.ToInt64(value, CultureInfo.InvariantCulture)
            : 0;
}
