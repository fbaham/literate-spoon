using System.Data.Common;
using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.ValueObjects;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Ordenes;

// Correlativos de la orden (correlativosL), portados de SiguienteCorrelativo y ExisteCorrelativo.
public sealed partial class OrdenData
{
    private const int SearchBlock = 500;
    private const string SameDay = " AND dd = @day AND mm = @month AND aa = @year";
    private const string SameWeek = " AND ss = @week AND aa = @year";
    private const string SameMonth = " AND mm = @month AND aa = @year";
    private const string SameYear = " AND aa = @year";
    private const string SameElement = " AND ISNULL(elemento, N'') = @element";

    /// <summary>
    /// Una secuencia de <c>correlativosL</c>: cómo se identifica su fila y dónde se mira si un número ya está usado.
    /// </summary>
    /// <param name="Type">Valor de la columna <c>tipo</c>.</param>
    /// <param name="Filter">Condición sobre <c>correlativosL</c>, la misma para leer y para grabar.</param>
    /// <param name="UsedQueries">Consultas que devuelven los números usados entre <c>@from</c> y <c>@to</c>.</param>
    /// <param name="Initial">Primer número cuando la secuencia no tiene fila.</param>
    private sealed record Sequence(
        string Type,
        string Filter,
        IReadOnlyList<string> UsedQueries,
        long Initial,
        string Element = "",
        int Day = 0,
        int Month = 0,
        int Year = 0,
        int Week = 0,
        long Quota = 0,
        long Alternative = 0);

    /// <param name="Column">Columna del índice que recibe el número visible.</param>
    private sealed record OrderNumbers(string Column, long Numero, long Unico);

    private sealed record OrderParameters(string Numbering, bool ByStation, int LockType, string Compound, int Volume);

    private async Task<OrderParameters> ReadParametersAsync(CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = (await connection.QueryAsync<(string? Numbering, int Origin, int LockType, string? Compound, int Volume)>(
            new CommandDefinition(
                """
                SELECT TOP (1) orden, CAST(ISNULL(origen, 0) AS int), CAST(ISNULL(tipobloqueo, 0) AS int), compuesto,
                    CAST(ISNULL(volumen, 0) AS int)
                FROM [dbo].[parametrosgloL]
                """,
                cancellationToken: cancellationToken))).ToList();

        if (rows.Count == 0)
        {
            throw new ConflictException("No existe la parametrización global.");
        }

        var row = rows[0];

        return new OrderParameters(
            row.Numbering?.Trim().ToLowerInvariant() ?? string.Empty,
            row.Origin == 1,
            row.LockType,
            row.Compound?.Trim().ToLowerInvariant() ?? string.Empty,
            row.Volume);
    }

    /// <summary>
    /// Toma el número visible y el interno dentro de la transacción de la orden. Ambos quedan sobre el correlativo
    /// guardado y se saltan los que ya aparezcan usados, así que nunca se repite uno.
    /// </summary>
    private async Task<OrderNumbers> ReserveNumbersAsync(
        DbConnection connection,
        DbTransaction transaction,
        OrderParameters parameters,
        Orden orden,
        string station,
        IReadOnlyList<MonthlyTable> monthTables,
        CancellationToken cancellationToken)
    {
        // El número interno es la clave de la orden: no puede estar en el índice ni en las tablas del mes.
        List<string> internalUsed =
        [
            .. UsedInIndex("unico"),
            .. monthTables.Select(t => $"SELECT CAST(unico AS bigint) FROM {t.SqlName} WHERE unico >= @from AND unico < @to"),
        ];

        Task<long> TakeNextAsync(Sequence sequence) =>
            TakeAsync(connection, transaction, sequence, cancellationToken);

        Task<long> TakeInternalAsync() => TakeNextAsync(InternalSequence(parameters.ByStation, station, internalUsed));

        var general = GeneralBase(parameters.Compound);

        if (parameters.Numbering == "unico")
        {
            // El número visible va en la columna "interno" del índice; sin numeración por estación es además la clave.
            List<string> used = [.. UsedInIndex("interno"), .. parameters.ByStation ? [] : internalUsed];
            var number = await TakeNextAsync(new Sequence("U", "tipo = N'U'", used, general));
            var key = parameters.ByStation ? await TakeInternalAsync() : number;

            return new OrderNumbers("interno", number, key);
        }

        var column = parameters.Numbering;
        var sequence = VisibleSequence(column, orden.FechaAtencion, orden.Procedencia, general);

        if (column.StartsWith('g'))
        {
            sequence = await WithOriginRangeAsync(connection, transaction, sequence, cancellationToken);
        }

        var visible = await TakeNextAsync(sequence);

        return new OrderNumbers(column, visible, await TakeInternalAsync());
    }

    /// <summary>Secuencia del número visible según la numeración configurada (todas menos <c>unico</c>).</summary>
    private static Sequence VisibleSequence(string column, DateOnly date, string origin, long general)
    {
        var (day, month, year, week) = (date.Day, date.Month, date.Year, FechaLegacy.WeekOf(date));

        // Cada secuencia se lee y se graba por la misma columna de período. El legacy lee 'GM' por semana y 'GS' por
        // mes, cruzado con lo que graba; aquí se corrige, y los números ya usados se saltan igual.
        return column switch
        {
            "diario" => new Sequence("D", "tipo = N'D'" + SameDay, UsedInIndex(column, SameDay), general,
                Day: day, Month: month, Year: year),
            "semanal" => new Sequence("S", "tipo = N'S'" + SameWeek, UsedInIndex(column, SameWeek), general,
                Year: year, Week: week),
            "mensual" => new Sequence("M", "tipo = N'M'" + SameMonth, UsedInIndex(column, SameMonth), general,
                Month: month, Year: year),
            "anual" => new Sequence("A", "tipo = N'A'" + SameYear, UsedInIndex(column, SameYear), general, Year: year),
            "gdiario" => new Sequence("GD", "tipo = N'GD'" + SameDay + SameElement, UsedInIndex(column, SameDay), 1,
                origin, day, month, year),
            "gsemanal" => new Sequence("GS", "tipo = N'GS'" + SameWeek + SameElement, UsedInIndex(column, SameWeek), 1,
                origin, Year: year, Week: week),
            "gmensual" => new Sequence("GM", "tipo = N'GM'" + SameMonth + SameElement, UsedInIndex(column, SameMonth), 1,
                origin, Month: month, Year: year),
            "ganual" => new Sequence("GA", "tipo = N'GA'" + SameYear + SameElement, UsedInIndex(column, SameYear), 1,
                origin, Year: year),
            "gunico" => new Sequence("GU", "tipo = N'GU'" + SameElement, UsedInIndex(column), 1, origin),
            _ => throw new ConflictException("La numeración de órdenes configurada no es válida."),
        };
    }

    private static List<string> UsedInIndex(string column, string scope = "")
    {
        // La columna y la condición son literales de esta clase.
        return [$"SELECT {column} FROM [dbo].[ordenesL] WHERE {column} >= @from AND {column} < @to{scope}"];
    }

    /// <summary>Secuencia del número interno: general (<c>U</c>) o por estación (<c>N</c>).</summary>
    private static Sequence InternalSequence(bool byStation, string station, IReadOnlyList<string> used)
    {
        if (!byStation)
        {
            return new Sequence("U", "tipo = N'U'", used, 1);
        }

        if (!long.TryParse(station, NumberStyles.None, CultureInfo.InvariantCulture, out var code))
        {
            throw Invalid(nameof(SolicitudNumeracion.Estacion), "La numeración es por estación y falta su código.");
        }

        // Cada estación numera en su bloque de un millón.
        return new Sequence("N", "tipo = N'N'" + SameElement, used, (code * 1_000_000) + 1, station);
    }

    /// <summary>Las numeraciones por grupo parten en el rango definido para la procedencia.</summary>
    private static async Task<Sequence> WithOriginRangeAsync(
        DbConnection connection, DbTransaction transaction, Sequence sequence, CancellationToken cancellationToken)
    {
        var range = (await connection.QueryAsync<(long Initial, long Quota, long Alternative)>(new CommandDefinition(
            """
            SELECT TOP (1) CAST(ISNULL(inicial, 0) AS bigint), CAST(ISNULL(cupo, 0) AS bigint),
                CAST(ISNULL(alternativa, 0) AS bigint)
            FROM [dbo].[elementos1L] WHERE codigo = @origin
            """,
            new { origin = sequence.Element },
            transaction,
            cancellationToken: cancellationToken))).FirstOrDefault();

        return sequence with
        {
            Initial = Math.Max(range.Initial, 1),
            Quota = range.Quota,
            Alternative = range.Alternative,
        };
    }

    /// <summary>Siguiente número libre de la secuencia; deja su fila bloqueada y actualizada hasta el commit.</summary>
    private static async Task<long> TakeAsync(
        DbConnection connection, DbTransaction transaction, Sequence sequence, CancellationToken cancellationToken)
    {
        var parameters = new DynamicParameters(new
        {
            type = sequence.Type,
            element = sequence.Element,
            day = sequence.Day,
            month = sequence.Month,
            year = sequence.Year,
            week = sequence.Week,
        });

        var (rows, stored) = await connection.QuerySingleAsync<(int, long?)>(new CommandDefinition(
            $"SELECT COUNT(*), MAX(correlativo) FROM [dbo].[correlativosL] WITH (UPDLOCK, HOLDLOCK) WHERE {sequence.Filter}",
            parameters,
            transaction,
            cancellationToken: cancellationToken));

        var candidate = rows == 0 ? sequence.Initial : SkipExhaustedRange(sequence, (stored ?? 0) + 1);
        var number = await FirstFreeAsync(connection, transaction, sequence, candidate, cancellationToken);
        var afterRange = SkipExhaustedRange(sequence, number);

        if (afterRange != number)
        {
            number = await FirstFreeAsync(connection, transaction, sequence, afterRange, cancellationToken);
        }

        parameters.Add("number", number);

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

        return number;
    }

    /// <summary>Agotado el cupo de la procedencia, la numeración salta al rango alternativo.</summary>
    private static long SkipExhaustedRange(Sequence sequence, long number)
    {
        return sequence.Quota > 0 && number >= sequence.Initial + sequence.Quota && number < sequence.Alternative
            ? sequence.Alternative
            : number;
    }

    private static async Task<long> FirstFreeAsync(
        DbConnection connection,
        DbTransaction transaction,
        Sequence sequence,
        long candidate,
        CancellationToken cancellationToken)
    {
        var sql = string.Join(" UNION ", sequence.UsedQueries);

        for (var from = candidate; ; from += SearchBlock)
        {
            var used = (await connection.QueryAsync<long>(new CommandDefinition(
                sql,
                new
                {
                    from,
                    to = from + SearchBlock,
                    day = sequence.Day,
                    month = sequence.Month,
                    year = sequence.Year,
                    week = sequence.Week,
                },
                transaction,
                cancellationToken: cancellationToken))).ToHashSet();

            for (var number = from; number < from + SearchBlock; number++)
            {
                if (!used.Contains(number))
                {
                    return number;
                }
            }
        }
    }

    /// <summary>
    /// <c>CorrelativoBase</c>: primer número de una secuencia nueva según <c>parametrosgloL.compuesto</c> (un número,
    /// o <c>aamm</c>/<c>mmaa</c> seguido de hasta tres dígitos).
    /// </summary>
    private long GeneralBase(string compound)
    {
        var text = compound;

        if (compound.StartsWith("aamm", StringComparison.Ordinal) || compound.StartsWith("mmaa", StringComparison.Ordinal))
        {
            var today = _calendar.Today(_timeProvider);
            var prefix = today.ToString(compound[0] == 'a' ? "yyMM" : "MMyy", CultureInfo.InvariantCulture);
            text = prefix + compound[4..Math.Min(compound.Length, 7)];
        }

        return long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number > 0
            ? number
            : 1;
    }

    private static async Task InsertIndexAsync(
        DbConnection connection,
        DbTransaction transaction,
        Orden orden,
        OrderNumbers numbers,
        SolicitudNumeracion request,
        CancellationToken cancellationToken)
    {
        long Of(string column) => numbers.Column == column ? numbers.Numero : 0;
        var date = orden.FechaAtencion;

        await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO [dbo].[ordenesL] (interno, unico, diario, semanal, mensual, anual, gunico, gdiario, gsemanal,
                gmensual, ganual, externo, manual, dd, mm, aa, ss, idpaciente, tabla, fabsoluta)
            VALUES (@interno, @unico, @diario, @semanal, @mensual, @anual, @gunico, @gdiario, @gsemanal,
                @gmensual, @ganual, @externo, @manual, @day, @month, @year, @week, @patient, @table, @absolute)
            """,
            new
            {
                interno = Of("interno"),
                unico = numbers.Unico,
                diario = Of("diario"),
                semanal = Of("semanal"),
                mensual = Of("mensual"),
                anual = Of("anual"),
                gunico = Of("gunico"),
                gdiario = Of("gdiario"),
                gsemanal = Of("gsemanal"),
                gmensual = Of("gmensual"),
                ganual = Of("ganual"),
                externo = request.Externo,
                manual = request.Manual,
                day = date.Day,
                month = date.Month,
                year = date.Year,
                week = FechaLegacy.WeekOf(date),
                patient = orden.IdPaciente,
                table = orden.Periodo.ToTableSuffix(),
                absolute = (date.Year * 10000L) + (date.Month * 100) + date.Day,
            },
            transaction,
            cancellationToken: cancellationToken));
    }
}
