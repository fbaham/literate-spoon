using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Domain.ValueObjects;
using AliquaLab.Infrastructure.Data.Legacy;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Ordenes;

// Toma de muestras (Menu21_TomadeMuestras). Vive aquí para compartir el bloqueo de las demás escrituras de órdenes.
public sealed partial class OrdenData : ITomaMuestrasData
{
    public async Task<ParametrosTomaMuestras> GetParametersAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = (await connection.QueryAsync<(string? Numbering, int Content)>(new CommandDefinition(
            "SELECT TOP (1) orden, CAST(ISNULL(contenido, 0) AS int) FROM [dbo].[parametrosgloL]",
            cancellationToken: cancellationToken))).ToList();

        if (rows.Count == 0)
        {
            throw new ConflictException("No existe la parametrización global.");
        }

        var content = (ContenidoCodigoBarra)rows[0].Content;

        return new ParametrosTomaMuestras(
            rows[0].Numbering?.Trim().ToLowerInvariant() ?? string.Empty,
            Enum.IsDefined(content) ? content : ContenidoCodigoBarra.Folio);
    }

    public async Task<IReadOnlyList<OrdenIndice>> FindOrdersAsync(
        string numbering, long number, DateOnly date, CancellationToken cancellationToken = default)
    {
        var (column, period) = IndexSearch(numbering);
        // Buscando por número interno, el visible es el de la numeración configurada.
        var configured = column == "unico" ? (await GetParametersAsync(cancellationToken)).Numeracion : numbering;

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(long Unico, string? Suffix)>(new CommandDefinition(
            $"""
            SELECT TOP (20) CAST(unico AS bigint), tabla FROM [dbo].[ordenesL]
            WHERE {column} = @number{period}
            ORDER BY unico
            """,
            new { number, day = date.Day, month = date.Month, year = date.Year, week = FechaLegacy.WeekOf(date) },
            cancellationToken: cancellationToken));

        var found = new List<OrdenIndice>();

        foreach (var (unico, suffix) in rows)
        {
            if (PeriodoMensual.TryParseTableSuffix(suffix?.Trim(), out var month))
            {
                var visible = configured == numbering
                    ? number
                    : await FindNumberAsync(configured, unico, cancellationToken) ?? unico;
                found.Add(new OrdenIndice(unico, visible, month));
            }
        }

        return found;
    }

    public async Task<long?> FindNumberAsync(
        string numbering, long unico, CancellationToken cancellationToken = default)
    {
        var (column, _) = IndexSearch(numbering);

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<long?>(new CommandDefinition(
            $"SELECT CAST({column} AS bigint) FROM [dbo].[ordenesL] WHERE unico = @unico",
            new { unico },
            cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<ExamenMuestra>> GetExamsAsync(
        IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default)
    {
        if (codes.Count == 0)
        {
            return [];
        }

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var exams = await connection.QueryAsync<(string Code, string Name, string Section, string Category)>(
            new CommandDefinition(
                """
                SELECT codigo, ISNULL(compacto, N''), ISNULL(seccion, N''), RTRIM(ISNULL(categoria, N''))
                FROM [dbo].[examenesdefL] WHERE codigo IN @codes
                """,
                new { codes },
                cancellationToken: cancellationToken));

        var included = (await connection.QueryAsync<(string Code, string Category)>(new CommandDefinition(
            """
            SELECT d.codigo, RTRIM(e.categoria)
            FROM [dbo].[examenesdetL] d
            JOIN [dbo].[examenesdefL] e ON e.codigo = d.texto1
            WHERE d.codigo IN @codes AND d.tipo = N'Prestación' AND ISNULL(e.categoria, N'') <> N''
            """,
            new { codes },
            cancellationToken: cancellationToken)))
            .ToLookup(r => r.Code, r => r.Category, StringComparer.OrdinalIgnoreCase);

        return exams
            .DistinctBy(e => e.Code, StringComparer.OrdinalIgnoreCase)
            .Select(e => new ExamenMuestra(e.Code, e.Name, e.Section, e.Category, included[e.Code].ToList()))
            .ToList();
    }

    public async Task<IReadOnlyList<CategoriaMuestra>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(string Code, string Name, string Short, int Digits)>(
            new CommandDefinition(
                """
                SELECT RTRIM(ISNULL(codigo, N'')), ISNULL(nombre, N''), ISNULL(compacto, N''),
                    ISNULL(TRY_CAST(grupo AS int), 8)
                FROM [dbo].[elementosdetL] WHERE numero = 4
                """,
                cancellationToken: cancellationToken));

        return rows
            .DistinctBy(r => r.Code, StringComparer.OrdinalIgnoreCase)
            .Select(r => new CategoriaMuestra(
                r.Code,
                r.Short.Length == 0 ? r.Name : $"{r.Name} [{r.Short}]",
                r.Digits > 2 ? r.Digits : 8))
            .ToList();
    }

    public async Task SaveSamplingAsync(
        PeriodoMensual period,
        long unico,
        string origin,
        DateTime takenAt,
        IReadOnlyDictionary<int, string> labels,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(labels);

        var orders = await _tables.ResolveAsync(TablaMensual.Ordenes, period, cancellationToken);
        var requests = await _tables.ResolveAsync(TablaMensual.Peticiones, period, cancellationToken);
        var orderColumns = await ColumnsOfAsync(orders, cancellationToken);
        var requestColumns = await ColumnsOfAsync(requests, cancellationToken);
        var parameters = await ReadParametersAsync(cancellationToken);

        if (!orderColumns.ContainsKey("fh3d") || (labels.Count > 0 && !requestColumns.ContainsKey("etiquetas")))
        {
            throw new ConflictException("Las tablas del mes no admiten el registro de la toma de muestra.");
        }

        await using var mark = await AcquireMarkAsync(parameters, origin, cancellationToken);
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await LockOrdersAsync(connection, transaction, cancellationToken);

        var current = (await connection.QueryAsync<string?>(new CommandDefinition(
            $"SELECT fh3d FROM {orders.SqlName} WITH (UPDLOCK, HOLDLOCK) WHERE unico = @unico",
            new { unico },
            transaction,
            cancellationToken: cancellationToken))).ToList();
        EnsureSingle(current.Count, "la orden");

        var key = new DynamicParameters();
        key.Add("unico", unico);
        var times = new FechasHorasOrden(current[0] ?? string.Empty).ConTomaDeMuestra(takenAt);
        await UpdateRowAsync(
            connection, transaction, orders, orderColumns, [new ColumnValue("fh3d", times.Texto)], "unico = @unico", key,
            cancellationToken);

        foreach (var (linea, text) in labels)
        {
            // La condición se evalúa al grabar: otra estación pudo validar o etiquetar el examen.
            await connection.ExecuteAsync(new CommandDefinition(
                $"""
                UPDATE {requests.SqlName} SET etiquetas = @text
                WHERE unico = @unico AND linea = @linea AND ISNULL(etiquetas, N'') = N''
                    AND ISNULL(estado, N'') NOT IN (N'Validado', N'Revisado', N'Eliminado')
                """,
                new { text, unico, linea },
                transaction,
                cancellationToken: cancellationToken));
        }

        await transaction.CommitAsync(cancellationToken);
    }

    /// <summary>Columna del índice de una numeración y el filtro de fecha que la hace única.</summary>
    private static (string Column, string Period) IndexSearch(string numbering)
    {
        return numbering switch
        {
            "diario" => ("diario", SameDay),
            "semanal" => ("semanal", SameWeek),
            "mensual" => ("mensual", SameMonth),
            "anual" => ("anual", SameYear),
            "unico" => ("unico", string.Empty),
            "gdiario" => ("gdiario", SameDay),
            "gsemanal" => ("gsemanal", SameWeek),
            "gmensual" => ("gmensual", SameMonth),
            "ganual" => ("ganual", SameYear),
            "gunico" => ("gunico", string.Empty),
            _ => throw new ConflictException("La numeración de órdenes configurada no es válida."),
        };
    }
}
