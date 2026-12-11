using System.Data.Common;
using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Intercambios.Dtos;
using AliquaLab.Application.Features.Intercambios.Services;
using AliquaLab.Domain.ValueObjects;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Ordenes;

// Transferencia de órdenes completas entre bases (Menu31_Transferencias).
public sealed partial class OrdenData : ITransferenciaData
{
    private const int TransferChunk = 1000;

    private static readonly string[] TransferIndexColumns =
    [
        "diario", "semanal", "mensual", "anual", "unico", "gdiario", "gsemanal", "gmensual", "ganual", "gunico",
        "interno", "externo", "manual", "dd", "mm", "aa", "ss", "idpaciente", "tabla", "fabsoluta",
    ];

    private static readonly string[] TransferOrderColumns =
    [
        "idpaciente", "fatencion", "fh3d", "fecha", "unico", "elemento1", "elemento5", "elemento6", "elemento7",
        "elemento8", "elemento9", "elemento10", "elemento16", "obs", "urgente", "estado", "examenes", "transmitidos",
        "validados", "indiceweb",
    ];

    private static readonly string[] TransferRequestColumns =
    [
        "unico", "linea", "examen", "obs", "muestra", "estado", "impreso", "transmitido", "costo", "pago", "forma",
        "prestador", "documento", "fpago", "registro", "alterado", "lineas", "etiquetas", "condicion",
    ];

    private static readonly string[] TransferPatientColumns =
    [
        "id", "cedula", "nombre", "sexo", "fnacimiento", "edad", "elemento11", "elemento12", "elemento13",
        "elemento14", "elemento15", "fingreso",
    ];

    public async Task<IReadOnlyList<OrdenTransferible>> ListAsync(
        TransferenciaFiltro filter, CancellationToken cancellationToken = default)
    {
        var parameters = await ReadTransferParametersAsync(cancellationToken);
        var column = NumberColumn(parameters.Numbering);
        var byNumber = filter.NumeroDesde is not null;
        var conditions = new List<string>();

        // Con numeración única, un número identifica la orden sin importar la fecha.
        if (!byNumber || parameters.Numbering != "unico")
        {
            conditions.Add("fabsoluta BETWEEN @first AND @last");
        }

        if (byNumber)
        {
            conditions.Add($"{column} BETWEEN @from AND @to");
        }

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = (await connection.QueryAsync<(long Unico, string Table, long Number, int Day, int Month, int Year, string Patient)>(
            new CommandDefinition(
                $"""
                SELECT unico, ISNULL(tabla, N''), CAST(ISNULL({column}, 0) AS bigint), CAST(ISNULL(dd, 0) AS int),
                    CAST(ISNULL(mm, 0) AS int), CAST(ISNULL(aa, 0) AS int), ISNULL(idpaciente, N'')
                FROM [dbo].[ordenesL]
                WHERE {string.Join(" AND ", conditions)}
                ORDER BY {column}, unico
                """,
                new
                {
                    first = Absolute(filter.Desde),
                    last = Absolute(filter.Hasta),
                    from = filter.NumeroDesde,
                    to = filter.NumeroHasta,
                },
                cancellationToken: cancellationToken))).ToList();

        var exams = new Dictionary<(string, long), int>();
        var names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var month in rows.GroupBy(r => r.Table.Trim()))
        {
            if (!PeriodoMensual.TryParseTableSuffix(month.Key, out var period))
            {
                continue;
            }

            var orderTables = await _tables.ResolveRangeAsync(TablaMensual.Ordenes, period, period, cancellationToken);
            var requestTables = await _tables.ResolveRangeAsync(
                TablaMensual.Peticiones, period, period, cancellationToken);

            if (orderTables.Count == 0 || requestTables.Count == 0)
            {
                continue;
            }

            foreach (var chunk in month.Select(r => r.Unico).Chunk(TransferChunk))
            {
                var found = await connection.QueryAsync<(long Unico, int Count)>(new CommandDefinition(
                    $"""
                    SELECT o.unico, COUNT(*)
                    FROM {orderTables[0].SqlName} o
                    JOIN {requestTables[0].SqlName} p ON p.unico = o.unico
                    WHERE o.unico IN @chunk AND (@center = N'' OR o.elemento1 = @center)
                    GROUP BY o.unico
                    """,
                    new { chunk, center = filter.Centro ?? string.Empty },
                    cancellationToken: cancellationToken));

                foreach (var (unico, count) in found)
                {
                    exams[(month.Key, unico)] = count;
                }
            }
        }

        var selected = rows.Where(r => exams.ContainsKey((r.Table.Trim(), r.Unico))).ToList();

        foreach (var chunk in selected.Select(r => r.Patient).Distinct().Chunk(TransferChunk))
        {
            var found = await connection.QueryAsync<(string Id, string Name)>(new CommandDefinition(
                "SELECT id, ISNULL(nombre, N'') FROM [dbo].[pacientesL] WHERE id IN @chunk",
                new { chunk },
                cancellationToken: cancellationToken));

            foreach (var (id, name) in found)
            {
                names[id] = name;
            }
        }

        return selected
            .Select(r => new OrdenTransferible(
                r.Unico,
                r.Table.Trim(),
                r.Number,
                string.Create(CultureInfo.InvariantCulture, $"{r.Day:00}.{r.Month:00}.{r.Year:0000}"),
                names.GetValueOrDefault(r.Patient, string.Empty),
                exams[(r.Table.Trim(), r.Unico)]))
            .ToList();
    }

    public async Task<IReadOnlyList<OrdenTransferida>> ReadAsync(
        IReadOnlyList<OrdenTransferible> orders, CancellationToken cancellationToken = default)
    {
        var result = new List<OrdenTransferida>(orders.Count);
        var indexSelect = await _catalog.BuildSelectListAsync("ordenesL", TransferIndexColumns, cancellationToken);
        var patientSelect = await _catalog.BuildSelectListAsync(
            "pacientesL", TransferPatientColumns, cancellationToken);
        var results = Enumerable.Range(1, Domain.Entities.ResultadoExamen.MaxNumero).Select(ResultColumn);
        var requestColumns = TransferRequestColumns.Concat(results).ToList();

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        foreach (var order in orders)
        {
            if (!PeriodoMensual.TryParseTableSuffix(order.Periodo, out var period))
            {
                continue;
            }

            var orderTable = await _tables.ResolveAsync(TablaMensual.Ordenes, period, cancellationToken);
            var requestTable = await _tables.ResolveAsync(TablaMensual.Peticiones, period, cancellationToken);
            var orderSelect = await _catalog.BuildSelectListAsync(
                orderTable.Name, TransferOrderColumns, cancellationToken);
            var requestSelect = await _catalog.BuildSelectListAsync(requestTable.Name, requestColumns, cancellationToken);
            var key = new { unico = order.Unico, tabla = order.Periodo };

            var index = await ReadTextRowsAsync(
                connection,
                $"SELECT {indexSelect} FROM [dbo].[ordenesL] WHERE unico = @unico AND tabla = @tabla",
                key,
                cancellationToken);
            var header = await ReadTextRowsAsync(
                connection, $"SELECT {orderSelect} FROM {orderTable.SqlName} WHERE unico = @unico", key, cancellationToken);

            if (index.Count == 0 || header.Count == 0)
            {
                continue;
            }

            var patient = await ReadTextRowsAsync(
                connection,
                $"SELECT {patientSelect} FROM [dbo].[pacientesL] WHERE id = @id",
                new { id = header[0].GetValueOrDefault("idpaciente", string.Empty) },
                cancellationToken);

            if (patient.Count == 0)
            {
                throw new ConflictException(
                    $"La orden con número interno {order.Unico} no tiene su paciente; no se exportó nada.");
            }

            var requests = await ReadTextRowsAsync(
                connection,
                $"SELECT {requestSelect} FROM {requestTable.SqlName} WHERE unico = @unico ORDER BY linea",
                key,
                cancellationToken);

            result.Add(new OrdenTransferida(patient[0], index[0], header[0], requests));
        }

        return result;
    }

    public async Task<bool> ExistsAsync(OrdenTransferida order, CancellationToken cancellationToken = default)
    {
        var parameters = await ReadTransferParametersAsync(cancellationToken);

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await ExistsAsync(connection, null, parameters.Numbering, order, cancellationToken);
    }

    public async Task<string?> FindUndocumentedPatientAsync(
        string name, string birthDate, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<string>(new CommandDefinition(
            """
            SELECT TOP (1) id FROM [dbo].[pacientesL]
            WHERE ISNULL(cedula, N'') = N'' AND nombre = @name AND ISNULL(fnacimiento, N'') = @birthDate
            """,
            new { name, birthDate },
            cancellationToken: cancellationToken));
    }

    public async Task<bool> InsertAsync(
        OrdenTransferida order, string patientId, string station, CancellationToken cancellationToken = default)
    {
        var parameters = await ReadTransferParametersAsync(cancellationToken);
        var date = DateOf(order);
        var period = PeriodoMensual.From(date);
        var orderTable = await _tables.ResolveAsync(TablaMensual.Ordenes, period, cancellationToken);
        var requestTable = await _tables.ResolveAsync(TablaMensual.Peticiones, period, cancellationToken);
        var orderColumns = await ColumnsOfAsync(orderTable, cancellationToken);
        var requestColumns = await ColumnsOfAsync(requestTable, cancellationToken);
        var center = order.Orden.GetValueOrDefault("elemento1", string.Empty);
        var visible = NumberOf(order, parameters.Numbering);

        await using var mark = await AcquireMarkAsync(parameters, center, cancellationToken);
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await LockOrdersAsync(connection, transaction, cancellationToken);

        if (await ExistsAsync(connection, transaction, parameters.Numbering, order, cancellationToken))
        {
            return false;
        }

        // El número interno del archivo es de la otra base: aquí se asigna uno propio.
        List<string> used =
        [
            .. UsedInIndex("unico"),
            $"SELECT CAST(unico AS bigint) FROM {orderTable.SqlName} WHERE unico >= @from AND unico < @to",
            $"SELECT CAST(unico AS bigint) FROM {requestTable.SqlName} WHERE unico >= @from AND unico < @to",
        ];
        var unico = await TakeAsync(
            connection, transaction, InternalSequence(parameters.ByStation, station, used), cancellationToken);

        var sequence = parameters.Numbering == "unico"
            ? new Sequence("U", "tipo = N'U'", [], 1)
            : VisibleSequence(parameters.Numbering, date, center, 1);
        await RaiseSequenceAsync(connection, transaction, sequence, visible, cancellationToken);

        var index = new DynamicParameters();

        foreach (var column in TransferIndexColumns)
        {
            index.Add(column, TransferValue(order.Indice, column));
        }

        index.Add("unico", unico);
        index.Add("idpaciente", patientId);
        index.Add("tabla", period.ToTableSuffix());
        index.Add("fabsoluta", Absolute(date));
        index.Add("ss", Domain.ValueObjects.FechaLegacy.WeekOf(date));

        await connection.ExecuteAsync(new CommandDefinition(
            $"INSERT INTO [dbo].[ordenesL] ({string.Join(", ", TransferIndexColumns)}) "
            + $"VALUES ({string.Join(", ", TransferIndexColumns.Select(c => "@" + c))})",
            index,
            transaction,
            cancellationToken: cancellationToken));

        var header = TransferOrderColumns
            .Where(c => c is not ("idpaciente" or "unico"))
            .Select(c => new ColumnValue(c, TransferValue(order.Orden, c)))
            .Append(new ColumnValue("idpaciente", patientId))
            .Append(new ColumnValue("unico", unico))
            .Append(new ColumnValue("cedula", order.Paciente.GetValueOrDefault("cedula", string.Empty), Droppable: true))
            .Append(new ColumnValue("orden", visible, Droppable: true));

        await InsertRowAsync(connection, transaction, orderTable, orderColumns, header, cancellationToken);

        foreach (var request in order.Peticiones)
        {
            var values = request.Keys
                .Where(c => c != "unico" && (TransferRequestColumns.Contains(c) || IsResultColumn(c)))
                .Select(c => new ColumnValue(c, TransferValue(request, c)))
                .Append(new ColumnValue("unico", unico));

            await InsertRowAsync(connection, transaction, requestTable, requestColumns, values, cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        return true;
    }

    private static bool IsResultColumn(string column)
    {
        return column.StartsWith("resultado", StringComparison.Ordinal)
            && int.TryParse(column.AsSpan("resultado".Length), NumberStyles.None, CultureInfo.InvariantCulture, out var n)
            && n is >= 1 and <= Domain.Entities.ResultadoExamen.MaxNumero
            && column == ResultColumn(n);
    }

    private static long Absolute(DateOnly date)
    {
        return (date.Year * 10000L) + (date.Month * 100) + date.Day;
    }

    /// <summary>Columna del índice que guarda el número visible. Sale de esta lista fija.</summary>
    private static string NumberColumn(string numbering)
    {
        return numbering switch
        {
            "unico" => "interno",
            "diario" or "semanal" or "mensual" or "anual" or "gdiario" or "gsemanal" or "gmensual" or "ganual"
                or "gunico" => numbering,
            _ => throw new ConflictException("La numeración de órdenes configurada no es válida."),
        };
    }

    private static object TransferValue(IReadOnlyDictionary<string, string> row, string column)
    {
        var text = row.GetValueOrDefault(column, string.Empty);

        if (!TransferenciaArchivo.NumericFields.Contains(column))
        {
            return text;
        }

        return long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number)
            ? number
            : 0L;
    }

    private static DateOnly DateOf(OrdenTransferida order)
    {
        int Part(string column) => int.TryParse(
            order.Indice.GetValueOrDefault(column), NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? n : 0;

        var (day, month, year) = (Part("dd"), Part("mm"), Part("aa"));

        return year is >= 1900 and <= 9999 && month is >= 1 and <= 12 && day >= 1
            && day <= DateTime.DaysInMonth(year, month)
                ? new DateOnly(year, month, day)
                : throw new ConflictException("La orden no tiene una fecha válida.");
    }

    private static long NumberOf(OrdenTransferida order, string numbering)
    {
        var column = NumberColumn(numbering);

        return long.TryParse(
            order.Indice.GetValueOrDefault(column), NumberStyles.None, CultureInfo.InvariantCulture, out var number)
            && number > 0
                ? number
                : throw new ConflictException(
                    "La orden no trae número según la numeración de esta base; no se puede saber si ya existe.");
    }

    private static async Task<List<IReadOnlyDictionary<string, string>>> ReadTextRowsAsync(
        DbConnection connection, string sql, object parameters, CancellationToken cancellationToken)
    {
        var rows = await connection.QueryAsync(new CommandDefinition(
            sql, parameters, cancellationToken: cancellationToken));

        return rows
            .Cast<IDictionary<string, object?>>()
            .Select(row => (IReadOnlyDictionary<string, string>)row.ToDictionary(
                pair => pair.Key.ToLowerInvariant(),
                pair => Convert.ToString(pair.Value, CultureInfo.InvariantCulture) ?? string.Empty,
                StringComparer.Ordinal))
            .ToList();
    }

    /// <summary>Deja el correlativo al menos en el número importado, para que Neolab no lo vuelva a entregar.</summary>
    private static async Task RaiseSequenceAsync(
        DbConnection connection,
        DbTransaction transaction,
        Sequence sequence,
        long number,
        CancellationToken cancellationToken)
    {
        var parameters = new DynamicParameters(new
        {
            type = sequence.Type,
            element = sequence.Element,
            day = sequence.Day,
            month = sequence.Month,
            year = sequence.Year,
            week = sequence.Week,
            number,
        });

        var (rows, stored) = await connection.QuerySingleAsync<(int, long?)>(new CommandDefinition(
            $"SELECT COUNT(*), MAX(correlativo) FROM [dbo].[correlativosL] WITH (UPDLOCK, HOLDLOCK) WHERE {sequence.Filter}",
            parameters,
            transaction,
            cancellationToken: cancellationToken));

        if (rows > 0 && stored >= number)
        {
            return;
        }

        await connection.ExecuteAsync(new CommandDefinition(
            rows == 0
                ? """
                  INSERT INTO [dbo].[correlativosL] (tipo, correlativo, dd, mm, aa, ss, elemento)
                  VALUES (@type, @number, @day, @month, @year, @week, @element)
                  """
                : $"UPDATE [dbo].[correlativosL] SET correlativo = @number WHERE {sequence.Filter}",
            parameters,
            transaction,
            cancellationToken: cancellationToken));
    }

    private async Task<OrderParameters> ReadTransferParametersAsync(CancellationToken cancellationToken)
    {
        var parameters = await ReadParametersAsync(cancellationToken);

        return parameters.Volume == 0
            ? parameters
            : throw new ConflictException("La base usa índices anuales de órdenes, que todavía no se pueden transferir.");
    }

    private async Task<bool> ExistsAsync(
        DbConnection connection,
        DbTransaction? transaction,
        string numbering,
        OrdenTransferida order,
        CancellationToken cancellationToken)
    {
        var column = NumberColumn(numbering);
        var number = NumberOf(order, numbering);
        var date = DateOf(order);
        var scope = numbering.TrimStart('g') switch
        {
            "diario" => SameDay,
            "semanal" => SameWeek,
            "mensual" => SameMonth,
            "anual" => SameYear,
            _ => string.Empty,
        };

        var matches = (await connection.QueryAsync<(long Unico, string Table)>(new CommandDefinition(
            $"SELECT unico, ISNULL(tabla, N'') FROM [dbo].[ordenesL] WHERE {column} = @number{scope}",
            new
            {
                number,
                day = date.Day,
                month = date.Month,
                year = date.Year,
                week = Domain.ValueObjects.FechaLegacy.WeekOf(date),
            },
            transaction,
            cancellationToken: cancellationToken))).ToList();

        // En las numeraciones por centro el mismo número puede repetirse en centros distintos.
        if (!numbering.StartsWith('g'))
        {
            return matches.Count > 0;
        }

        var center = order.Orden.GetValueOrDefault("elemento1", string.Empty);

        foreach (var (unico, suffix) in matches)
        {
            if (!PeriodoMensual.TryParseTableSuffix(suffix.Trim(), out var period))
            {
                return true;
            }

            var tables = await _tables.ResolveRangeAsync(TablaMensual.Ordenes, period, period, cancellationToken);

            // Si no se puede saber de qué centro es, se considera la misma orden: no duplicar.
            if (tables.Count == 0)
            {
                return true;
            }

            var found = await connection.QueryFirstOrDefaultAsync<string>(new CommandDefinition(
                $"SELECT ISNULL(elemento1, N'') FROM {tables[0].SqlName} WHERE unico = @unico",
                new { unico },
                transaction,
                cancellationToken: cancellationToken));

            if (found is null || string.Equals(found.Trim(), center.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }
}
