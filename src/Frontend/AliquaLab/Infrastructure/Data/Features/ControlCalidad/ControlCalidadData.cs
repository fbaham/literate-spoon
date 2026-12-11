using System.Data;
using System.Text;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Domain.Entities;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.ControlCalidad;

/// <summary>
/// Control de calidad sobre <c>controlesdefL</c>, <c>controlesdetL</c>, <c>controlesrefL</c>, <c>controlesgruL</c>,
/// <c>examenesgruL</c> (perfiles con <c>habilitado = 2</c>) e <c>instanciasdefL</c>. Ninguna de esas tablas tiene claves.
/// </summary>
public sealed partial class ControlCalidadData : IControlCalidadData
{
    private const string DefinitionNotFound = "No se encontró el examen en el lote. Actualice la pantalla.";
    private const string MeasurementNotFound = "No se encontró el resultado. Actualice la pantalla.";

    private const string DefinitionColumns =
        """
        RTRIM(ISNULL(lote, '')) AS Lote,
        RTRIM(ISNULL(alias, '')) AS Alias,
        RTRIM(ISNULL(examen, '')) AS Examen,
        RTRIM(ISNULL(nivel, '')) AS Nivel,
        CAST(CASE WHEN habilitado = 1 THEN 1 ELSE 0 END AS bit) AS Habilitado,
        RTRIM(ISNULL(fvencimiento, '')) AS Vencimiento,
        RTRIM(ISNULL(inferior, '')) AS Inferior,
        RTRIM(ISNULL(superior, '')) AS Superior,
        RTRIM(ISNULL(media, '')) AS Media,
        RTRIM(ISNULL(desviacion, '')) AS Desviacion,
        RTRIM(ISNULL(seccion, '')) AS Seccion,
        RTRIM(ISNULL(tecnica, '')) AS Tecnica,
        CAST(ISNULL(fecha, 0) AS int) AS Fecha,
        CAST(ISNULL(predeterminado, 0) AS int) AS Predeterminado
        """;

    private const string MeasurementColumns =
        """
        CAST(ISNULL(d.fecha, 0) AS int) AS Fecha,
        d.hora AS Hora,
        RTRIM(ISNULL(d.lote, '')) AS Lote,
        RTRIM(ISNULL(d.examen, '')) AS Examen,
        RTRIM(ISNULL((SELECT TOP 1 f.nivel FROM [dbo].[controlesdefL] f WHERE f.examen = d.examen AND f.lote = d.lote), ISNULL(d.nivel, ''))) AS Nivel,
        CAST(ISNULL(d.linea, 0) AS int) AS Linea,
        RTRIM(ISNULL(d.valor, '')) AS Valor,
        RTRIM(ISNULL(d.obs, '')) AS Obs,
        CAST(CASE WHEN d.habilitado = 1 THEN 1 ELSE 0 END AS bit) AS Habilitado
        """;

    private const string SeriesSelect =
        """
        SELECT RTRIM(ISNULL(f.examen, '')) AS Examen,
            RTRIM(ISNULL(f.nivel, '')) AS Nivel,
            RTRIM(ISNULL(f.lote, '')) AS Lote,
            RTRIM(ISNULL(f.seccion, '')) AS Seccion,
            RTRIM(ISNULL(f.tecnica, '')) AS Tecnica
        FROM [dbo].[controlesdefL] f
        """;

    private static readonly string SlotColumns = BuildSlotColumns();

    private readonly IDbConnectionFactory _connectionFactory;

    public ControlCalidadData(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<LookupItem>> ListSectionsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<LookupItem>(new CommandDefinition(
            """
            SELECT RTRIM(codigo) AS Code, RTRIM(ISNULL(nombre, '')) AS Name
            FROM [dbo].[elementosdetL]
            WHERE numero = 2 AND selecto = 1 AND codigo IS NOT NULL
            ORDER BY nombre
            """,
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task<IReadOnlyList<ExamenControlable>> ListControllableExamsAsync(
        string? section, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<ExamenControlable>(new CommandDefinition(
            """
            SELECT RTRIM(codigo) AS Codigo,
                RTRIM(ISNULL(nombre, '')) AS Nombre,
                RTRIM(ISNULL(NULLIF(RTRIM(compacto), ''), ISNULL(nombre, ''))) AS Compacto
            FROM [dbo].[examenesdefL]
            WHERE controlable = 1 AND codigo IS NOT NULL
                AND (@section IS NULL OR seccion = @section)
            ORDER BY nombre
            """,
            new { section },
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task<IReadOnlyList<string>> ListLoteNamesAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<string>(new CommandDefinition(
            """
            SELECT RTRIM(lote)
            FROM [dbo].[controlesdefL]
            WHERE lote IS NOT NULL AND RTRIM(lote) <> ''
            GROUP BY RTRIM(lote)
            ORDER BY MAX(fecha) DESC, RTRIM(lote)
            """,
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task<IReadOnlyList<(string Lote, string Alias)>> ListLoteAliasesAsync(
        string? exam, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(string Lote, string Alias)>(new CommandDefinition(
            """
            SELECT RTRIM(lote) AS Lote, RTRIM(alias) AS Alias
            FROM [dbo].[controlesdefL]
            WHERE alias IS NOT NULL AND RTRIM(alias) <> '' AND lote IS NOT NULL
                AND (@exam IS NULL OR examen = @exam)
            GROUP BY RTRIM(lote), RTRIM(alias)
            ORDER BY RTRIM(alias), RTRIM(lote)
            """,
            new { exam },
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task<IReadOnlyList<LoteControl>> ListLoteDefinitionsAsync(
        LoteFiltro filter, string? lote, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        string where = filter switch
        {
            LoteFiltro.Habilitados => "WHERE habilitado = 1",
            LoteFiltro.PorLote => "WHERE lote = @lote",
            _ => string.Empty,
        };

        var rows = await connection.QueryAsync<LoteControl>(new CommandDefinition(
            $"""
            SELECT {DefinitionColumns}
            FROM [dbo].[controlesdefL]
            {where}
            ORDER BY fecha DESC, lote, examen
            """,
            new { lote },
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task<IReadOnlyList<LoteControl>> ListLoteExamsAsync(string lote, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<LoteControl>(new CommandDefinition(
            $"""
            SELECT {DefinitionColumns}
            FROM [dbo].[controlesdefL]
            WHERE lote = @lote
            ORDER BY tecnica, examen
            """,
            new { lote },
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task<IReadOnlyList<LoteControl>> ListDefinitionsAsync(string? exam, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync(new CommandDefinition(
            $"""
            SELECT {DefinitionColumns}, {SlotColumns}
            FROM [dbo].[controlesdefL]
            WHERE lote IS NOT NULL AND (@exam IS NULL OR examen = @exam)
            ORDER BY fecha DESC, lote, examen, nivel
            """,
            new { exam },
            cancellationToken: cancellationToken));

        return rows.Select(r => ToDefinition((IDictionary<string, object?>)r)).ToList();
    }

    public async Task<LoteControl?> FindLoteDefinitionAsync(
        string exam, string lote, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync(new CommandDefinition(
            $"""
            SELECT TOP 1 {DefinitionColumns}, {SlotColumns}
            FROM [dbo].[controlesdefL]
            WHERE examen = @exam AND lote = @lote
            """,
            new { exam, lote },
            cancellationToken: cancellationToken));

        var row = rows.FirstOrDefault();
        return row is null ? null : ToDefinition((IDictionary<string, object?>)row);
    }

    public async Task<string?> FindLoteByAliasAsync(string alias, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<string>(new CommandDefinition(
            "SELECT TOP 1 RTRIM(lote) FROM [dbo].[controlesdefL] WHERE alias = @alias ORDER BY lote",
            new { alias },
            cancellationToken: cancellationToken));
    }

    public async Task<string> FindLoteLevelAsync(string lote, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<string>(new CommandDefinition(
            "SELECT TOP 1 RTRIM(ISNULL(nivel, '')) FROM [dbo].[controlesdefL] WHERE lote = @lote",
            new { lote },
            cancellationToken: cancellationToken)) ?? string.Empty;
    }

    public async Task SaveLoteExamAsync(LoteControl definition, int creationDate, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        await UpsertDefinitionAsync(connection, transaction, definition, creationDate, false, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task SaveLoteGroupAsync(LoteGrupoGuardado group, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var existing = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            "SELECT COUNT(*) FROM [dbo].[controlesdefL] WITH (UPDLOCK, HOLDLOCK) WHERE lote = @Lote",
            new { group.Lote },
            transaction,
            cancellationToken: cancellationToken));

        if (group.Nuevo && existing > 0)
        {
            throw new ConflictException("El lote ya está definido.");
        }

        if (group.Alias.Length > 0)
        {
            var taken = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                "SELECT COUNT(*) FROM [dbo].[controlesdefL] WITH (UPDLOCK, HOLDLOCK) WHERE alias = @Alias AND lote <> @Lote",
                new { group.Alias, group.Lote },
                transaction,
                cancellationToken: cancellationToken));

            if (taken > 0)
            {
                throw new ConflictException("El alias ya pertenece a otro lote.");
            }
        }

        foreach (var exam in group.Examenes)
        {
            await UpsertDefinitionAsync(
                connection,
                transaction,
                exam with
                {
                    Lote = group.Lote,
                    Alias = group.Alias,
                    Nivel = group.Nivel,
                    Seccion = group.Seccion,
                    Vencimiento = group.Vencimiento,
                    Habilitado = group.Habilitado,
                },
                group.Fecha,
                true,
                cancellationToken);
        }

        foreach (string code in group.Quitar)
        {
            await connection.ExecuteAsync(new CommandDefinition(
                "DELETE FROM [dbo].[controlesdefL] WHERE examen = @code AND lote = @Lote",
                new { code, group.Lote },
                transaction,
                cancellationToken: cancellationToken));
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task DeleteLoteExamAsync(string exam, string lote, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM [dbo].[controlesdefL] WHERE examen = @exam AND lote = @lote",
            new { exam, lote },
            cancellationToken: cancellationToken));

        EnsureAffected(affected, DefinitionNotFound);
    }

    public async Task RenameLoteAsync(string lote, string newLote, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var current = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            "SELECT COUNT(*) FROM [dbo].[controlesdefL] WITH (UPDLOCK, HOLDLOCK) WHERE lote = @lote",
            new { lote },
            transaction,
            cancellationToken: cancellationToken));

        if (current == 0)
        {
            throw new NotFoundException("No se encontró el lote.");
        }

        var target = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            """
            SELECT (SELECT COUNT(*) FROM [dbo].[controlesdefL] WITH (UPDLOCK, HOLDLOCK) WHERE lote = @newLote)
                + (SELECT COUNT(*) FROM [dbo].[controlesdetL] WITH (UPDLOCK, HOLDLOCK) WHERE lote = @newLote)
            """,
            new { newLote },
            transaction,
            cancellationToken: cancellationToken));

        if (target > 0)
        {
            throw new ConflictException("Ya existe un lote con ese número.");
        }

        await connection.ExecuteAsync(new CommandDefinition(
            "UPDATE [dbo].[controlesdefL] SET lote = @newLote WHERE lote = @lote",
            new { lote, newLote },
            transaction,
            cancellationToken: cancellationToken));

        await connection.ExecuteAsync(new CommandDefinition(
            "UPDATE [dbo].[controlesdetL] SET lote = @newLote WHERE lote = @lote",
            new { lote, newLote },
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MedicionControl>> ListMeasurementsAsync(
        int from, int to, MedicionFiltro filter, string? exam, string? lote, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        string extra = filter switch
        {
            MedicionFiltro.PorExamen => "AND d.examen = @exam",
            MedicionFiltro.PorLote => "AND d.lote = @lote",
            _ => string.Empty,
        };

        var rows = await connection.QueryAsync<MedicionControl>(new CommandDefinition(
            $"""
            SELECT {MeasurementColumns}
            FROM [dbo].[controlesdetL] d
            WHERE d.fecha >= @from AND d.fecha <= @to {extra}
            """,
            new { from, to, exam, lote },
            cancellationToken: cancellationToken));

        return rows
            .OrderBy(m => m.Examen, StringComparer.OrdinalIgnoreCase)
            .ThenBy(m => m.Nivel, StringComparer.OrdinalIgnoreCase)
            .ThenBy(m => m.Fecha)
            .ThenBy(m => m.Linea)
            .ToList();
    }

    public async Task<MedicionControl?> FindMeasurementAsync(
        int date, string lote, string exam, int line, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<MedicionControl>(new CommandDefinition(
            $"""
            SELECT TOP 1 {MeasurementColumns}
            FROM [dbo].[controlesdetL] d
            WHERE d.fecha = @date AND d.lote = @lote AND d.examen = @exam AND d.linea = @line
            """,
            new { date, lote, exam, line },
            cancellationToken: cancellationToken));
    }

    public async Task<int> SaveMeasurementAsync(MedicionControl measurement, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        int line = measurement.Linea;

        if (line <= 0)
        {
            line = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                """
                SELECT ISNULL(MAX(linea), 0) + 1
                FROM [dbo].[controlesdetL] WITH (UPDLOCK, HOLDLOCK)
                WHERE fecha = @Fecha AND examen = @Examen AND lote = @Lote
                """,
                new { measurement.Fecha, measurement.Examen, measurement.Lote },
                transaction,
                cancellationToken: cancellationToken));
        }

        await UpsertMeasurementAsync(connection, transaction, measurement with { Linea = line }, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return line;
    }

    public async Task DeleteMeasurementAsync(
        int date, string lote, string exam, int line, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM [dbo].[controlesdetL] WHERE fecha = @date AND lote = @lote AND examen = @exam AND linea = @line",
            new { date, lote, exam, line },
            cancellationToken: cancellationToken));

        EnsureAffected(affected, MeasurementNotFound);
    }

    public async Task<IReadOnlyList<MedicionControl>> ListDayAsync(
        string lote, int date, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<MedicionControl>(new CommandDefinition(
            $"""
            SELECT {MeasurementColumns}
            FROM [dbo].[controlesdetL] d
            WHERE d.lote = @lote AND d.fecha = @date
            ORDER BY d.examen, d.linea
            """,
            new { lote, date },
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task SaveDayAsync(DiaControlGuardado day, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var existing = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            "SELECT COUNT(*) FROM [dbo].[controlesdetL] WITH (UPDLOCK, HOLDLOCK) WHERE fecha = @Fecha AND lote = @Lote",
            new { day.Fecha, day.Lote },
            transaction,
            cancellationToken: cancellationToken));

        if (day.Nuevo && existing > 0)
        {
            throw new ConflictException("Ya existen resultados de ese lote en esa fecha.");
        }

        foreach (var row in day.Filas)
        {
            if (row.Eliminar)
            {
                if (!day.Nuevo)
                {
                    await connection.ExecuteAsync(new CommandDefinition(
                        "DELETE FROM [dbo].[controlesdetL] WHERE fecha = @Fecha AND lote = @Lote AND examen = @Examen AND linea = @Linea",
                        new { day.Fecha, day.Lote, row.Examen, row.Linea },
                        transaction,
                        cancellationToken: cancellationToken));
                }

                continue;
            }

            var defined = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                "SELECT COUNT(*) FROM [dbo].[controlesdefL] WITH (UPDLOCK, HOLDLOCK) WHERE examen = @Examen AND lote = @Lote",
                new { row.Examen, day.Lote },
                transaction,
                cancellationToken: cancellationToken));

            if (defined == 0)
            {
                await connection.ExecuteAsync(new CommandDefinition(
                    """
                    INSERT INTO [dbo].[controlesdefL]
                        (seccion, examen, lote, nivel, fecha, inferior, superior, media, desviacion, fvencimiento, habilitado, tecnica, predeterminado)
                    VALUES
                        (@Seccion, @Examen, @Lote, @Nivel, @FechaDefinicion, '', '', '', '', '', 1, @Tecnica, 0)
                    """,
                    new { day.Seccion, row.Examen, day.Lote, day.Nivel, day.FechaDefinicion, row.Tecnica },
                    transaction,
                    cancellationToken: cancellationToken));
            }

            await UpsertMeasurementAsync(
                connection,
                transaction,
                new MedicionControl
                {
                    Fecha = day.Fecha,
                    Hora = day.Hora,
                    Lote = day.Lote,
                    Examen = row.Examen,
                    Nivel = day.Nivel,
                    Linea = row.Linea,
                    Valor = row.Valor,
                    Obs = row.Obs,
                    Habilitado = row.Habilitado,
                },
                cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task ReviewAsync(
        string lote, string exam, IReadOnlyList<RevisionMedicion> changes, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        foreach (var change in changes)
        {
            if (change.Eliminar)
            {
                await connection.ExecuteAsync(new CommandDefinition(
                    "DELETE FROM [dbo].[controlesdetL] WHERE examen = @exam AND lote = @lote AND fecha = @Fecha AND linea = @Linea",
                    new { exam, lote, change.Fecha, change.Linea },
                    transaction,
                    cancellationToken: cancellationToken));
            }
            else if (change.Deshabilitar)
            {
                await connection.ExecuteAsync(new CommandDefinition(
                    "UPDATE [dbo].[controlesdetL] SET habilitado = 0 WHERE examen = @exam AND lote = @lote AND fecha = @Fecha AND linea = @Linea",
                    new { exam, lote, change.Fecha, change.Linea },
                    transaction,
                    cancellationToken: cancellationToken));
            }
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MedicionControl>> ListEnabledMeasurementsAsync(
        string exam, string lote, int from, int to, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<MedicionControl>(new CommandDefinition(
            $"""
            SELECT {MeasurementColumns}
            FROM [dbo].[controlesdetL] d
            WHERE d.examen = @exam AND d.lote = @lote AND d.fecha >= @from AND d.fecha <= @to AND d.habilitado = 1
            ORDER BY d.fecha, d.linea
            """,
            new { exam, lote, from, to },
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task<IReadOnlyList<int>> ListEnabledDaysAsync(string exam, string lote, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<int>(new CommandDefinition(
            """
            SELECT DISTINCT CAST(fecha AS int)
            FROM [dbo].[controlesdetL]
            WHERE examen = @exam AND lote = @lote AND habilitado = 1 AND fecha IS NOT NULL
            ORDER BY 1
            """,
            new { exam, lote },
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task<(int? First, int? Last)> FindMeasurementRangeAsync(
        string exam, string lote, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var row = await connection.QuerySingleAsync<(int? First, int? Last)>(new CommandDefinition(
            """
            SELECT CAST(MIN(fecha) AS int) AS [First], CAST(MAX(fecha) AS int) AS [Last]
            FROM [dbo].[controlesdetL]
            WHERE examen = @exam AND lote = @lote
            """,
            new { exam, lote },
            cancellationToken: cancellationToken));

        return row;
    }

    public async Task<IReadOnlyList<SerieControl>> ListSeriesBySectionAsync(
        string section, int from, int to, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<SerieControl>(new CommandDefinition(
            $"""
            {SeriesSelect}
            WHERE f.seccion = @section AND f.habilitado = 1
                AND EXISTS (SELECT 1 FROM [dbo].[controlesdetL] d
                    WHERE d.examen = f.examen AND d.lote = f.lote AND d.fecha >= @from AND d.fecha <= @to)
            ORDER BY f.tecnica, f.examen, f.nivel, f.lote
            """,
            new { section, from, to },
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task<IReadOnlyList<SerieControl>> ListSeriesByLoteAsync(
        string lote, int from, int to, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<SerieControl>(new CommandDefinition(
            $"""
            {SeriesSelect}
            WHERE f.lote = @lote AND f.habilitado = 1
                AND EXISTS (SELECT 1 FROM [dbo].[controlesdetL] d
                    WHERE d.examen = f.examen AND d.lote = f.lote AND d.fecha >= @from AND d.fecha <= @to)
            ORDER BY f.tecnica, f.examen, f.nivel
            """,
            new { lote, from, to },
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    private static string BuildSlotColumns()
    {
        var builder = new StringBuilder();

        for (int i = 1; i <= LoteControl.MaxLimites; i++)
        {
            if (i > 1)
            {
                builder.Append(", ");
            }

            builder.Append($"RTRIM(ISNULL(limite{i}, '')) AS L{i}, RTRIM(ISNULL(inferior{i}, '')) AS I{i}, ");
            builder.Append($"RTRIM(ISNULL(superior{i}, '')) AS S{i}, RTRIM(ISNULL(media{i}, '')) AS M{i}, ");
            builder.Append($"RTRIM(ISNULL(desviacion{i}, '')) AS D{i}");
        }

        return builder.ToString();
    }

    private static LoteControl ToDefinition(IDictionary<string, object?> row)
    {
        string Text(string key)
        {
            return row.TryGetValue(key, out var value) ? Convert.ToString(value) ?? string.Empty : string.Empty;
        }

        var limits = new List<LimiteControl>();

        for (int i = 1; i <= LoteControl.MaxLimites; i++)
        {
            string name = Text($"L{i}");

            if (name.Length == 0)
            {
                continue;
            }

            limits.Add(new LimiteControl
            {
                Indice = i,
                Nombre = name,
                Inferior = Text($"I{i}"),
                Superior = Text($"S{i}"),
                Media = Text($"M{i}"),
                Desviacion = Text($"D{i}"),
            });
        }

        return new LoteControl
        {
            Lote = Text("Lote"),
            Alias = Text("Alias"),
            Examen = Text("Examen"),
            Nivel = Text("Nivel"),
            Habilitado = Convert.ToBoolean(row["Habilitado"]),
            Vencimiento = Text("Vencimiento"),
            Inferior = Text("Inferior"),
            Superior = Text("Superior"),
            Media = Text("Media"),
            Desviacion = Text("Desviacion"),
            Seccion = Text("Seccion"),
            Tecnica = Text("Tecnica"),
            Fecha = Convert.ToInt32(row["Fecha"]),
            Predeterminado = Convert.ToInt32(row["Predeterminado"]),
            Limites = limits,
        };
    }

    private static async Task UpsertDefinitionAsync(
        IDbConnection connection,
        IDbTransaction transaction,
        LoteControl definition,
        int creationDate,
        bool updateAlias,
        CancellationToken cancellationToken)
    {
        var exists = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            "SELECT COUNT(*) FROM [dbo].[controlesdefL] WITH (UPDLOCK, HOLDLOCK) WHERE examen = @Examen AND lote = @Lote",
            new { definition.Examen, definition.Lote },
            transaction,
            cancellationToken: cancellationToken));

        var parameters = new
        {
            definition.Seccion,
            definition.Examen,
            definition.Lote,
            definition.Nivel,
            creationDate,
            definition.Inferior,
            definition.Superior,
            definition.Media,
            definition.Desviacion,
            definition.Vencimiento,
            definition.Habilitado,
            definition.Tecnica,
            definition.Alias,
        };

        if (exists == 0)
        {
            await connection.ExecuteAsync(new CommandDefinition(
                """
                INSERT INTO [dbo].[controlesdefL]
                    (seccion, examen, lote, nivel, fecha, inferior, superior, media, desviacion, fvencimiento, habilitado, tecnica, predeterminado, alias)
                VALUES
                    (@Seccion, @Examen, @Lote, @Nivel, @creationDate, @Inferior, @Superior, @Media, @Desviacion, @Vencimiento,
                     CASE WHEN @Habilitado = 1 THEN 1 ELSE 0 END, @Tecnica, 0, @Alias)
                """,
                parameters,
                transaction,
                cancellationToken: cancellationToken));
            return;
        }

        string alias = updateAlias ? "alias = @Alias," : string.Empty;

        await connection.ExecuteAsync(new CommandDefinition(
            $"""
            UPDATE [dbo].[controlesdefL]
            SET {alias} seccion = @Seccion, nivel = @Nivel, inferior = @Inferior, superior = @Superior, media = @Media,
                desviacion = @Desviacion, fvencimiento = @Vencimiento,
                habilitado = CASE WHEN @Habilitado = 1 THEN 1 ELSE 0 END, tecnica = @Tecnica
            WHERE examen = @Examen AND lote = @Lote
            """,
            parameters,
            transaction,
            cancellationToken: cancellationToken));
    }

    private static async Task UpsertMeasurementAsync(
        IDbConnection connection, IDbTransaction transaction, MedicionControl m, CancellationToken cancellationToken)
    {
        var exists = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            """
            SELECT COUNT(*) FROM [dbo].[controlesdetL] WITH (UPDLOCK, HOLDLOCK)
            WHERE fecha = @Fecha AND examen = @Examen AND linea = @Linea AND lote = @Lote
            """,
            new { m.Fecha, m.Examen, m.Linea, m.Lote },
            transaction,
            cancellationToken: cancellationToken));

        var parameters = new { m.Fecha, m.Hora, m.Lote, m.Examen, m.Nivel, m.Linea, m.Valor, m.Obs, m.Habilitado };

        if (exists > 0)
        {
            await connection.ExecuteAsync(new CommandDefinition(
                """
                UPDATE [dbo].[controlesdetL]
                SET valor = @Valor, obs = @Obs, habilitado = CASE WHEN @Habilitado = 1 THEN 1 ELSE 0 END
                WHERE fecha = @Fecha AND examen = @Examen AND linea = @Linea AND lote = @Lote
                """,
                parameters,
                transaction,
                cancellationToken: cancellationToken));
            return;
        }

        await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO [dbo].[controlesdetL] (fecha, hora, lote, examen, nivel, linea, valor, obs, habilitado)
            VALUES (@Fecha, @Hora, @Lote, @Examen,
                ISNULL(NULLIF(@Nivel, ''), (SELECT TOP 1 nivel FROM [dbo].[controlesdefL] WHERE examen = @Examen AND lote = @Lote)),
                @Linea, @Valor, @Obs, CASE WHEN @Habilitado = 1 THEN 1 ELSE 0 END)
            """,
            parameters,
            transaction,
            cancellationToken: cancellationToken));
    }

    private static void EnsureAffected(int affected, string notFound)
    {
        if (affected == 0)
        {
            throw new NotFoundException(notFound);
        }
    }
}
