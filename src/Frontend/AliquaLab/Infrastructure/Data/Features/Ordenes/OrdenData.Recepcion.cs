using System.Data.Common;
using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Features.Recepcion.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Enums;
using AliquaLab.Domain.ValueObjects;
using AliquaLab.Infrastructure.Data.Legacy;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Ordenes;

// Recepción de muestras (Menu22_Recepcion). Vive aquí para compartir el bloqueo de las demás escrituras de órdenes.
public sealed partial class OrdenData : IRecepcionData
{
    private const string ReceptionAction = "Recepción de Muestra";
    private const string EntryAction = "Ingreso de Examen";
    private const string CommentAction = "Ingreso de Examen/Comentario";
    private const int ChunkSize = 1000;

    public async Task<IReadOnlyList<OrdenDelDia>> GetDayOrdersAsync(
        string numbering, DateOnly date, CancellationToken cancellationToken = default)
    {
        var (column, _) = IndexSearch(numbering);

        if ((await ReadParametersAsync(cancellationToken)).Volume != 0)
        {
            throw new ConflictException("La base usa índices anuales de órdenes, que todavía no se pueden consultar.");
        }

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var index = (await connection.QueryAsync<(long Unico, long Number, string? Suffix)>(new CommandDefinition(
            $"""
            SELECT CAST(unico AS bigint), CAST(ISNULL({column}, 0) AS bigint), tabla FROM [dbo].[ordenesL]
            WHERE 1 = 1{SameDay}
            ORDER BY unico
            """,
            new { day = date.Day, month = date.Month, year = date.Year },
            cancellationToken: cancellationToken))).ToList();

        var found = new List<OrdenDelDia>();

        foreach (var month in index.GroupBy(r => r.Suffix?.Trim()))
        {
            if (!PeriodoMensual.TryParseTableSuffix(month.Key, out var period))
            {
                continue;
            }

            var orders = await _tables.ResolveAsync(TablaMensual.Ordenes, period, cancellationToken);
            var requests = await _tables.ResolveAsync(TablaMensual.Peticiones, period, cancellationToken);
            var orderSelect = await _catalog.BuildSelectListAsync(
                orders.Name, ["unico", "elemento1", "idpaciente"], cancellationToken);
            var requestSelect = await _catalog.BuildSelectListAsync(
                requests.Name, ["unico", "linea", "examen", "estado", "etiquetas"], cancellationToken);

            foreach (var chunk in month.Chunk(ChunkSize))
            {
                var keys = new { unicos = chunk.Select(r => r.Unico).ToArray() };
                var headers = (await connection.QueryAsync(new CommandDefinition(
                    $"SELECT {orderSelect} FROM {orders.SqlName} WHERE unico IN @unicos",
                    keys,
                    cancellationToken: cancellationToken)))
                    .Select(r => (IDictionary<string, object?>)r)
                    .ToLookup(r => Number(r, "unico"));
                var lines = (await connection.QueryAsync(new CommandDefinition(
                    $"SELECT {requestSelect} FROM {requests.SqlName} WHERE unico IN @unicos ORDER BY unico, linea",
                    keys,
                    cancellationToken: cancellationToken)))
                    .Select(r => ToRequest((IDictionary<string, object?>)r))
                    .ToList()
                    .ToLookup(r => r.Unico);

                foreach (var (unico, number, _) in chunk)
                {
                    if (headers[unico].FirstOrDefault() is { } header)
                    {
                        found.Add(new OrdenDelDia(
                            unico, number, period, Text(header, "elemento1"), Text(header, "idpaciente"),
                            lines[unico].ToList()));
                    }
                }
            }
        }

        return found.OrderBy(o => o.Unico).ToList();
    }

    public async Task<IReadOnlyList<RegistroMuestra>> GetSampleLogsAsync(
        PeriodoMensual period, IReadOnlyCollection<long> orders, CancellationToken cancellationToken = default)
    {
        var logs = await _tables.ResolveAsync(TablaMensual.Logs, period, cancellationToken);
        var order = LatestFirst(await ColumnsOfAsync(logs, cancellationToken));

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        var found = new List<RegistroMuestra>();

        foreach (var chunk in orders.Chunk(ChunkSize))
        {
            var rows = await connection.QueryAsync<(long Unico, int Line, string Action, string Detail)>(
                new CommandDefinition(
                    $"""
                    SELECT CAST(unico AS bigint), CAST(ISNULL(linea, 0) AS int), accion, ISNULL(detalle, N'')
                    FROM {logs.SqlName}
                    WHERE unico IN @chunk AND accion IN (@ReceptionAction, @EntryAction)
                    ORDER BY {order}
                    """,
                    new { chunk, ReceptionAction, EntryAction },
                    cancellationToken: cancellationToken));
            found.AddRange(rows.Select(r => new RegistroMuestra(r.Unico, r.Line, r.Action, r.Detail)));
        }

        return found;
    }

    public async Task<IReadOnlyCollection<string>> GetReceivableExamsAsync(
        IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default)
    {
        if (codes.Count == 0)
        {
            return [];
        }

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return (await connection.QueryAsync<string>(new CommandDefinition(
            "SELECT codigo FROM [dbo].[examenesdefL] WHERE codigo IN @codes AND recepcionable = 1",
            new { codes },
            cancellationToken: cancellationToken))).ToList();
    }

    public Task<IReadOnlyList<LookupItem>> GetCentersAsync(CancellationToken cancellationToken = default)
    {
        return QueryItemsAsync(
            """
            SELECT RTRIM(codigo), RTRIM(ISNULL(nombre, N'')) FROM [dbo].[elementos1L]
            WHERE codigo IS NOT NULL ORDER BY nombre
            """,
            cancellationToken);
    }

    public Task<IReadOnlyList<LookupItem>> GetCenterGroupsAsync(CancellationToken cancellationToken = default)
    {
        return QueryItemsAsync(
            """
            SELECT RTRIM(codigo), RTRIM(ISNULL(nombre, N'')) FROM [dbo].[agrupacionesL]
            WHERE numero = 1 AND codigo IS NOT NULL ORDER BY nombre
            """,
            cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetGroupCentersAsync(
        string group, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var content = await connection.QueryFirstOrDefaultAsync<string?>(new CommandDefinition(
            "SELECT contenido FROM [dbo].[agrupacionesL] WHERE numero = 1 AND codigo = @group",
            new { group },
            cancellationToken: cancellationToken)) ?? string.Empty;

        // Códigos de centro en bloques de cinco caracteres.
        return content.Chunk(5).Select(c => new string(c).Trim()).Where(c => c.Length > 0).ToList();
    }

    public async Task<bool> IsWebEnabledAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            "SELECT TOP (1) CAST(ISNULL(web, 0) AS int) FROM [dbo].[parametrosgloL]",
            cancellationToken: cancellationToken)) == 1;
    }

    public async Task<ResultadoRecepcion> SaveReceptionAsync(
        PeriodoMensual period,
        long unico,
        string origin,
        GrabacionRecepcion reception,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(reception);

        var orders = await _tables.ResolveAsync(TablaMensual.Ordenes, period, cancellationToken);
        var requests = await _tables.ResolveAsync(TablaMensual.Peticiones, period, cancellationToken);
        var logs = await _tables.ResolveAsync(TablaMensual.Logs, period, cancellationToken);
        var orderColumns = await ColumnsOfAsync(orders, cancellationToken);
        var requestColumns = await ColumnsOfAsync(requests, cancellationToken);
        var logColumns = await ColumnsOfAsync(logs, cancellationToken);
        var parameters = await ReadParametersAsync(cancellationToken);

        if (!orderColumns.ContainsKey("fh3d")
            || !requestColumns.ContainsKey("etiquetas")
            || !requestColumns.ContainsKey("condicion"))
        {
            throw new ConflictException("Las tablas del mes no admiten el registro de la recepción.");
        }

        await using var mark = await AcquireMarkAsync(parameters, origin, cancellationToken);
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await LockOrdersAsync(connection, transaction, cancellationToken);

        var times = (await connection.QueryAsync<string?>(new CommandDefinition(
            $"SELECT fh3d FROM {orders.SqlName} WITH (UPDLOCK, HOLDLOCK) WHERE unico = @unico",
            new { unico },
            transaction,
            cancellationToken: cancellationToken))).ToList();
        EnsureSingle(times.Count, "la orden");

        var write = new ReceptionWrite(
            connection, transaction, requests, requestColumns, logs, logColumns, unico, reception);
        var saved = 0;
        var unchanged = 0;
        var skipped = new List<string>();

        foreach (var tube in reception.Tubos)
        {
            var written = false;
            var open = false;

            foreach (var linea in tube.Lineas)
            {
                var outcome = await ReceiveLineAsync(write, tube, linea, cancellationToken);
                open |= outcome is not null;
                written |= outcome == true;
            }

            if (written)
            {
                saved++;
            }
            else if (open)
            {
                unchanged++;
            }
            else
            {
                skipped.Add(tube.CodigoBarras);
            }
        }

        if (saved > 0)
        {
            var key = new DynamicParameters();
            key.Add("unico", unico);
            var text = new FechasHorasOrden(times[0] ?? string.Empty).ConRecepcion(reception.Momento).Texto;
            await UpdateRowAsync(
                connection, transaction, orders, orderColumns, [new ColumnValue("fh3d", text)], "unico = @unico", key,
                cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        return new ResultadoRecepcion(saved, unchanged, skipped);
    }

    public async Task<IReadOnlyList<CondicionDto>> GetConditionsAsync(CancellationToken cancellationToken = default)
    {
        var items = await QueryItemsAsync(
            "SELECT ISNULL(codigo, N''), ISNULL(descripcion, N'') FROM [dbo].[condicionesL] ORDER BY codigo",
            cancellationToken);

        return items.Select(i => new CondicionDto(i.Code, i.Name)).ToList();
    }

    public async Task<bool> CreateConditionAsync(
        CondicionDto condition, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        // La tabla no tiene clave: la unicidad se comprueba al insertar.
        return await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO [dbo].[condicionesL] (codigo, descripcion)
            SELECT @Codigo, @Descripcion
            WHERE NOT EXISTS (SELECT 1 FROM [dbo].[condicionesL] WITH (UPDLOCK, HOLDLOCK) WHERE codigo = @Codigo)
            """,
            condition,
            cancellationToken: cancellationToken)) > 0;
    }

    public async Task<bool> UpdateConditionAsync(
        CondicionDto condition, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.ExecuteAsync(new CommandDefinition(
            "UPDATE [dbo].[condicionesL] SET descripcion = @Descripcion WHERE codigo = @Codigo",
            condition,
            cancellationToken: cancellationToken)) > 0;
    }

    public async Task<bool> DeleteConditionAsync(string code, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM [dbo].[condicionesL] WHERE codigo = @code",
            new { code },
            cancellationToken: cancellationToken)) > 0;
    }

    private static string LatestFirst(IReadOnlyDictionary<string, string> logColumns)
    {
        return logColumns.ContainsKey("secuencia") ? "fecha DESC, secuencia DESC" : "fecha DESC";
    }

    private async Task<IReadOnlyList<LookupItem>> QueryItemsAsync(string sql, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(string Code, string Name)>(
            new CommandDefinition(sql, cancellationToken: cancellationToken));

        return rows.Select(r => new LookupItem(r.Code, r.Name)).ToList();
    }

    /// <returns>
    /// <c>null</c> si el examen no se puede modificar, <c>false</c> si ya tenía esa condición y <c>true</c> si se grabó.
    /// </returns>
    private static async Task<bool?> ReceiveLineAsync(
        ReceptionWrite write, TuboAGrabar tube, int linea, CancellationToken cancellationToken)
    {
        // La condición se evalúa al grabar: otra estación pudo validar, eliminar o reetiquetar el examen.
        var rows = (await write.Connection.QueryAsync<(string Status, string Labels, string Exam)>(new CommandDefinition(
            $"""
            SELECT ISNULL(estado, N''), ISNULL(etiquetas, N''), ISNULL(examen, N'')
            FROM {write.Requests.SqlName} WITH (UPDLOCK, HOLDLOCK)
            WHERE unico = @unico AND linea = @linea
            """,
            new { unico = write.Unico, linea },
            write.Transaction,
            cancellationToken: cancellationToken))).ToList();
        EnsureSingle(rows.Count, "el examen de la orden");

        var (status, labels, exam) = rows[0];
        var situation = EstadosOrden.Parse(status);

        if (situation.EsValidado() || situation == EstadoOrden.Eliminado)
        {
            return null;
        }

        var values = new List<ColumnValue>();

        if (EtiquetasMuestra.Leer(labels).Count == 0 && write.Reception.Etiquetas.TryGetValue(linea, out var generated))
        {
            labels = generated;
            values.Add(new("etiquetas", labels));
        }

        var codes = EtiquetasMuestra.Leer(labels);

        if (!codes.Contains(tube.CodigoBarras, StringComparer.OrdinalIgnoreCase))
        {
            throw new ConflictException("Las etiquetas de la orden cambiaron; vuelva a consultar.");
        }

        var history = (await write.Connection.QueryAsync<(string Action, string Detail)>(new CommandDefinition(
            $"""
            SELECT accion, ISNULL(detalle, N'') FROM {write.Logs.SqlName}
            WHERE unico = @unico AND linea = @linea AND accion IN (@ReceptionAction, @EntryAction)
            ORDER BY {LatestFirst(write.LogColumns)}
            """,
            new { unico = write.Unico, linea, ReceptionAction, EntryAction },
            write.Transaction,
            cancellationToken: cancellationToken))).ToList();

        var detail = tube.CodigoBarras.PadRight(10)[..10] + " " + tube.Condicion;
        var previous = LatestDetail(history, tube.CodigoBarras);

        if (previous is not null && string.Equals(previous.TrimEnd(), detail.TrimEnd(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        await InsertLogAsync(write, linea, ReceptionAction, detail, cancellationToken);
        history.Insert(0, (ReceptionAction, detail));

        var entered = history.Any(h => string.Equals(h.Action, EntryAction, StringComparison.OrdinalIgnoreCase));
        var tubes = codes.Select(code => LatestDetail(history, code) is { } last
            ? CondicionMuestra.EsAceptada(last.Length > 11 ? last[11..] : string.Empty)
                ? SituacionTubo.Recepcionado
                : SituacionTubo.Rechazado
            : entered ? SituacionTubo.Ingresado : SituacionTubo.SinRegistro).ToList();
        var state = CondicionMuestra.EstadoDelExamen(tube.Condicion, tubes);
        values.Add(new("estado", state));
        values.Add(new("condicion", state));

        await UpdateRowAsync(
            write.Connection, write.Transaction, write.Requests, write.RequestColumns, values,
            "unico = @unico AND linea = @linea", RequestKey(write.Unico, linea), cancellationToken);

        if (write.Reception.AgregarComentario && !CondicionMuestra.EsAceptada(tube.Condicion))
        {
            await AddCommentAsync(write, linea, exam, tube.Condicion, cancellationToken);
        }

        return true;
    }

    private static string? LatestDetail(IEnumerable<(string Action, string Detail)> history, string code)
    {
        return history
            .Where(h => string.Equals(h.Action, ReceptionAction, StringComparison.OrdinalIgnoreCase)
                && string.Equals(
                    h.Detail[..Math.Min(10, h.Detail.Length)].Trim(), code, StringComparison.OrdinalIgnoreCase))
            .Select(h => h.Detail)
            .FirstOrDefault();
    }

    private static async Task InsertLogAsync(
        ReceptionWrite write, int linea, string action, string detail, CancellationToken cancellationToken)
    {
        var sequence = write.LogColumns.ContainsKey("secuencia")
            ? await write.Connection.ExecuteScalarAsync<int>(new CommandDefinition(
                $"""
                SELECT ISNULL(MAX(secuencia), 0) + 1 FROM {write.Logs.SqlName} WITH (UPDLOCK, HOLDLOCK)
                WHERE unico = @unico AND linea = @linea
                """,
                new { unico = write.Unico, linea },
                write.Transaction,
                cancellationToken: cancellationToken))
            : 0;

        await InsertRowAsync(
            write.Connection,
            write.Transaction,
            write.Logs,
            write.LogColumns,
            [
                new("fecha", write.Reception.Momento.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture)),
                new("accion", action),
                new("detalle", detail.Length > 250 ? detail[..250] : detail),
                new("unico", write.Unico),
                new("linea", linea),
                new("usuario", write.Reception.Usuario),
                new("estacion", write.Reception.Estacion),
                new("secuencia", sequence, Droppable: true),
            ],
            cancellationToken);
    }

    /// <summary>
    /// Agrega a la orden el examen de comentario (<c>tipo = 'R'</c>) de la sección con la condición como resultado, si
    /// la sección tiene uno y la orden aún no lo tiene con ese texto.
    /// </summary>
    private static async Task AddCommentAsync(
        ReceptionWrite write, int linea, string exam, string condition, CancellationToken cancellationToken)
    {
        var comment = await write.Connection.QueryFirstOrDefaultAsync<string?>(new CommandDefinition(
            """
            SELECT TOP (1) r.codigo FROM [dbo].[examenesdefL] e
            JOIN [dbo].[examenesdefL] r ON r.seccion = e.seccion AND r.tipo = N'R'
            WHERE e.codigo = @exam
            ORDER BY r.codigo
            """,
            new { exam },
            write.Transaction,
            cancellationToken: cancellationToken));

        if (string.IsNullOrWhiteSpace(comment))
        {
            return;
        }

        if (!write.RequestColumns.ContainsKey("resultado1"))
        {
            throw new ConflictException("La tabla del mes no admite el comentario de rechazo.");
        }

        var text = "1|P|" + comment.PadRight(15)[..15] + "|" + condition + "|||||| |";
        var existing = await write.Connection.ExecuteScalarAsync<int>(new CommandDefinition(
            $"""
            SELECT COUNT(*) FROM {write.Requests.SqlName}
            WHERE unico = @unico AND examen = @comment AND resultado1 = @text AND ISNULL(estado, N'') <> N'Eliminado'
            """,
            new { unico = write.Unico, comment, text },
            write.Transaction,
            cancellationToken: cancellationToken));

        if (existing > 0)
        {
            return;
        }

        var next = await write.Connection.ExecuteScalarAsync<int>(new CommandDefinition(
            $"SELECT ISNULL(MAX(linea), 0) + 1 FROM {write.Requests.SqlName} WHERE unico = @unico",
            new { unico = write.Unico },
            write.Transaction,
            cancellationToken: cancellationToken));

        await InsertRowAsync(
            write.Connection,
            write.Transaction,
            write.Requests,
            write.RequestColumns,
            ToColumns(new Peticion
            {
                Unico = write.Unico,
                Linea = next,
                Examen = comment,
                Muestra = "0",
                Estado = nameof(EstadoOrden.Digitado),
                Resultados = [new ResultadoExamen(1, text)],
            }),
            cancellationToken);
        await InsertLogAsync(write, linea, CommentAction, string.Empty, cancellationToken);
    }

    private sealed record ReceptionWrite(
        DbConnection Connection,
        DbTransaction Transaction,
        MonthlyTable Requests,
        IReadOnlyDictionary<string, string> RequestColumns,
        MonthlyTable Logs,
        IReadOnlyDictionary<string, string> LogColumns,
        long Unico,
        GrabacionRecepcion Reception);
}
