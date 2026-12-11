using System.Data.Common;
using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.ValueObjects;
using AliquaLab.Infrastructure.Data.Legacy;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Pacientes;

/// <summary>Pacientes sobre <c>labocenter</c>, con SQL parametrizado.</summary>
/// <remarks>
/// <c>pacientesL</c> y <c>ordenesL</c> no tienen índices: cada consulta recorre la tabla completa. Las condiciones por
/// <c>id</c>, <c>cedula</c>, <c>pasaporte</c>, <c>idpaciente</c> y prefijo del nombre comparan la columna sin
/// funciones ni conversiones, así que usarían un índice si se creara.
/// </remarks>
public sealed class PacienteData : IPacienteData
{
    private const string Columns =
        """
        ISNULL(id, '') AS Id, ISNULL(cedula, '') AS Cedula, ISNULL(pasaporte, '') AS Pasaporte,
        ISNULL(nombre, '') AS Nombre, ISNULL(sexo, '') AS Sexo, ISNULL(fnacimiento, '') AS FechaNacimiento,
        ISNULL(edad, '') AS Edad, ISNULL(getario, '') AS GrupoEtario, ISNULL(elemento11, '') AS Elemento11,
        ISNULL(elemento12, '') AS Elemento12, ISNULL(elemento13, '') AS Elemento13,
        ISNULL(elemento14, '') AS Elemento14, ISNULL(elemento15, '') AS Elemento15,
        ISNULL(fingreso, '') AS FechaIngreso
        """;

    private const string SequenceFilter = "tipo = N'P' AND ISNULL(elemento, N'') = @station";
    private const int AgeGroupNumber = 45;
    private const int MaxResultLines = 100;

    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IMonthlyTableResolver _tables;
    private readonly LegacySchemaCatalog _catalog;

    public PacienteData(IDbConnectionFactory connectionFactory, IMonthlyTableResolver tables, LegacySchemaCatalog catalog)
    {
        _connectionFactory = connectionFactory;
        _tables = tables;
        _catalog = catalog;
    }

    public async Task<PacienteParameters> GetParametersAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var row = await connection.QueryFirstOrDefaultAsync<ParameterRow>(new CommandDefinition(
            """
            SELECT TOP (1) CAST(digito AS int) AS Digito, CAST(cedulaobl AS int) AS CedulaObligatoria,
                CAST(sexoobl AS int) AS SexoObligatorio, CAST(edadobl AS int) AS EdadObligatoria,
                CAST(origen AS int) AS Origen, orden AS Numeracion
            FROM [dbo].[parametrosgloL]
            """,
            cancellationToken: cancellationToken));

        return new PacienteParameters(
            row?.Digito != 0,
            row?.CedulaObligatoria == 1,
            row?.SexoObligatorio == 1,
            row?.EdadObligatoria == 1,
            row?.Origen == 1,
            row?.Numeracion?.Trim() ?? string.Empty);
    }

    public async Task<IReadOnlyList<PacienteField>> GetFieldsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var fields = await connection.QueryAsync<(int Number, string Label, int Position)>(new CommandDefinition(
            """
            SELECT CAST(numero AS int), ISNULL(nombre, ''), CAST(posicion AS int)
            FROM [dbo].[elementosdefL]
            WHERE numero BETWEEN 11 AND 15 AND tipo = N'P' AND posicion BETWEEN 1 AND 5
            ORDER BY posicion, numero
            """,
            cancellationToken: cancellationToken));

        return fields.Select(f => new PacienteField(f.Number, f.Label, f.Position)).ToList();
    }

    public async Task<IReadOnlyList<AgeGroup>> GetAgeGroupsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var groups = await connection.QueryAsync<(string Code, long From, long To, string Unit)>(new CommandDefinition(
            """
            SELECT ISNULL(codigo, ''), CAST(ISNULL(inicial, 0) AS bigint), CAST(ISNULL(cupo, 0) AS bigint),
                ISNULL(compacto, '')
            FROM [dbo].[elementosdetL]
            WHERE numero = @number
            ORDER BY codigo
            """,
            new { number = AgeGroupNumber },
            cancellationToken: cancellationToken));

        return groups.Select(g => new AgeGroup(g.Code, g.From, g.To, g.Unit)).ToList();
    }

    public async Task<(IReadOnlyList<Paciente> Items, int TotalCount)> SearchAsync(
        PacienteFilter filter, int skip, int take, CancellationToken cancellationToken = default)
    {
        var conditions = new List<string>();
        var parameters = new DynamicParameters();

        if (filter.Documents.Count > 0)
        {
            conditions.Add("cedula IN @documents");
            parameters.Add("documents", filter.Documents);
        }

        if (filter.DocumentPattern is not null)
        {
            // El patrón solo trae dígitos, 'K', puntos, guion y '_' (el comodín).
            conditions.Add("cedula LIKE @documentPattern");
            parameters.Add("documentPattern", filter.DocumentPattern);
        }

        for (var i = 0; i < filter.NameWords.Count; i++)
        {
            conditions.Add($"nombre LIKE @word{i}");
            parameters.Add($"word{i}", "%" + EscapeLike(filter.NameWords[i]) + "%");
        }

        if (filter.NamePrefix is not null)
        {
            conditions.Add("nombre LIKE @prefix");
            parameters.Add("prefix", EscapeLike(filter.NamePrefix) + "%");
        }

        if (filter.Passport is not null)
        {
            conditions.Add("(pasaporte = @passport OR cedula IN (@passport, @passportDocument))");
            parameters.Add("passport", filter.Passport);
            parameters.Add("passportDocument", filter.Passport + "-P");
        }

        if (conditions.Count == 0)
        {
            return ([], 0);
        }

        var where = string.Join(" AND ", conditions);
        parameters.Add("skip", skip);
        parameters.Add("take", take);

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        // El total sale de la misma pasada que la página, para no recorrer la tabla dos veces.
        var rows = (await connection.QueryAsync<Paciente, int, (Paciente Patient, int Total)>(
            new CommandDefinition(
                $"""
                SELECT {Columns}, COUNT(*) OVER () AS Total
                FROM [dbo].[pacientesL]
                WHERE {where}
                ORDER BY nombre, id
                OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
                """,
                parameters,
                cancellationToken: cancellationToken),
            (patient, total) => (patient, total),
            splitOn: "Total")).ToList();

        if (rows.Count > 0)
        {
            return (rows.Select(r => r.Patient).ToList(), rows[0].Total);
        }

        // Una página más allá del final no trae filas de las que leer el total.
        var count = skip == 0
            ? 0
            : await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                $"SELECT COUNT(*) FROM [dbo].[pacientesL] WHERE {where}",
                parameters,
                cancellationToken: cancellationToken));

        return ([], count);
    }

    public Task<Paciente?> FindAsync(string id, CancellationToken cancellationToken = default)
    {
        return FindOneAsync($"SELECT TOP (1) {Columns} FROM [dbo].[pacientesL] WHERE id = @value", id, cancellationToken);
    }

    public Task<Paciente?> FindByDocumentAsync(string document, CancellationToken cancellationToken = default)
    {
        // id es texto: ordenar por largo y luego texto equivale al orden numérico.
        return FindOneAsync(
            $"SELECT TOP (1) {Columns} FROM [dbo].[pacientesL] WHERE cedula = @value ORDER BY LEN(id) DESC, id DESC",
            document,
            cancellationToken);
    }

    public async Task<IReadOnlyList<string?>> InsertAsync(
        IReadOnlyList<Paciente> patients, string station, CancellationToken cancellationToken = default)
    {
        var ids = new string?[patients.Count];

        if (patients.Count == 0)
        {
            return ids;
        }

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await LockPatientsAsync(connection, transaction, cancellationToken);

        var documents = patients.Select(p => p.Cedula).Where(d => d.Length > 0).Distinct().ToList();

        // La comparación de la base no distingue mayúsculas.
        var taken = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (documents.Count > 0)
        {
            taken.UnionWith(await connection.QueryAsync<string>(new CommandDefinition(
                "SELECT cedula FROM [dbo].[pacientesL] WHERE cedula IN @documents",
                new { documents },
                transaction,
                cancellationToken: cancellationToken)));
        }

        var accepted = new List<int>();

        for (var i = 0; i < patients.Count; i++)
        {
            if (patients[i].Cedula.Length == 0 || taken.Add(patients[i].Cedula))
            {
                accepted.Add(i);
            }
        }

        if (accepted.Count > 0)
        {
            var numbers = await ReserveIdsAsync(connection, transaction, station, accepted.Count, cancellationToken);
            var rows = new List<object>(accepted.Count);

            for (var i = 0; i < accepted.Count; i++)
            {
                var p = patients[accepted[i]];
                var id = numbers[i].ToString(CultureInfo.InvariantCulture);
                ids[accepted[i]] = id;
                rows.Add(new
                {
                    id,
                    p.Cedula,
                    p.Pasaporte,
                    p.Nombre,
                    p.Sexo,
                    p.FechaNacimiento,
                    p.Edad,
                    p.GrupoEtario,
                    p.Elemento11,
                    p.Elemento12,
                    p.Elemento13,
                    p.Elemento14,
                    p.Elemento15,
                    p.FechaIngreso,
                });
            }

            // propio no admite nulos ni tiene valor por defecto.
            await connection.ExecuteAsync(new CommandDefinition(
                """
                INSERT INTO [dbo].[pacientesL] (id, cedula, pasaporte, nombre, sexo, fnacimiento, edad, getario,
                    alternativo, elemento11, elemento12, elemento13, elemento14, elemento15, fingreso, propio)
                VALUES (@id, @Cedula, @Pasaporte, @Nombre, @Sexo, @FechaNacimiento, @Edad, @GrupoEtario,
                    N'', @Elemento11, @Elemento12, @Elemento13, @Elemento14, @Elemento15, @FechaIngreso, N'')
                """,
                rows,
                transaction,
                cancellationToken: cancellationToken));
        }

        await transaction.CommitAsync(cancellationToken);

        return ids;
    }

    public async Task UpdateAsync(Paciente patient, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await LockPatientsAsync(connection, transaction, cancellationToken);

        var current = (await connection.QueryAsync<string>(new CommandDefinition(
            "SELECT ISNULL(cedula, '') FROM [dbo].[pacientesL] WITH (UPDLOCK) WHERE id = @Id",
            new { patient.Id },
            transaction,
            cancellationToken: cancellationToken))).ToList();

        if (current.Count == 0)
        {
            throw new NotFoundException("No se encontró el paciente.");
        }

        if (current.Count > 1)
        {
            throw new ConflictException("Hay más de un paciente con el mismo número interno; no se puede modificar.");
        }

        if (patient.Cedula.Length > 0 && !string.Equals(current[0], patient.Cedula, StringComparison.OrdinalIgnoreCase))
        {
            var others = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                "SELECT COUNT(*) FROM [dbo].[pacientesL] WHERE cedula = @Cedula AND (id <> @Id OR id IS NULL)",
                new { patient.Cedula, patient.Id },
                transaction,
                cancellationToken: cancellationToken));

            if (others > 0)
            {
                throw new ConflictException("Ya existe un paciente con ese documento.");
            }
        }

        await connection.ExecuteAsync(new CommandDefinition(
            """
            UPDATE [dbo].[pacientesL]
            SET cedula = @Cedula, pasaporte = @Pasaporte, nombre = @Nombre, sexo = @Sexo,
                fnacimiento = @FechaNacimiento, edad = @Edad, getario = @GrupoEtario, elemento11 = @Elemento11,
                elemento12 = @Elemento12, elemento13 = @Elemento13, elemento14 = @Elemento14,
                elemento15 = @Elemento15
            WHERE id = @Id
            """,
            patient,
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<PacienteOrder> Items, int TotalCount)> GetOrdersAsync(
        string patientId, string numbering, int skip, int take, CancellationToken cancellationToken = default)
    {
        // La columna sale de esta lista fija, nunca del parámetro.
        var column = numbering.ToLowerInvariant() switch
        {
            "diario" => "diario",
            "semanal" => "semanal",
            "mensual" => "mensual",
            "anual" => "anual",
            "gdiario" => "gdiario",
            "gsemanal" => "gsemanal",
            "gmensual" => "gmensual",
            "ganual" => "ganual",
            "gunico" => "gunico",
            // Con numeración "unico" el número visible va en "interno"; "unico" es la clave de la orden.
            _ => "interno",
        };

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = (await connection.QueryAsync<OrderRow>(new CommandDefinition(
            $"""
            SELECT unico AS Unico, ISNULL({column}, unico) AS Numero, CAST(ISNULL(dd, 0) AS int) AS Dia,
                CAST(ISNULL(mm, 0) AS int) AS Mes, ISNULL(aa, 0) AS Anio, ISNULL(tabla, '') AS Periodo,
                COUNT(*) OVER () AS Total
            FROM [dbo].[ordenesL]
            WHERE idpaciente = @patientId
            ORDER BY fabsoluta DESC, unico DESC
            OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
            """,
            new { patientId, skip, take },
            cancellationToken: cancellationToken))).ToList();

        var total = rows.Count > 0 ? rows[0].Total : 0;

        if (rows.Count == 0 && skip > 0)
        {
            total = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                "SELECT COUNT(*) FROM [dbo].[ordenesL] WHERE idpaciente = @patientId",
                new { patientId },
                cancellationToken: cancellationToken));
        }

        return (rows.Select(r => new PacienteOrder(r.Unico, r.Numero, r.Dia, r.Mes, r.Anio, r.Periodo)).ToList(), total);
    }

    public async Task<PacienteOrderDetail> GetOrderDetailAsync(
        string period, IReadOnlyList<long> orders, CancellationToken cancellationToken = default)
    {
        var accounts = new Dictionary<long, string>();
        var exams = new List<PacienteOrderExam>();

        if (orders.Count == 0 || !PeriodoMensual.TryParseTableSuffix(period, out var month))
        {
            return new PacienteOrderDetail(accounts, exams);
        }

        var orderTables = await _tables.ResolveRangeAsync(TablaMensual.Ordenes, month, month, cancellationToken);
        var requestTables = await _tables.ResolveRangeAsync(TablaMensual.Peticiones, month, month, cancellationToken);

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        foreach (var table in orderTables)
        {
            if (!(await _catalog.GetColumnsAsync(table.Name, cancellationToken))
                .Contains("cuenta", StringComparer.OrdinalIgnoreCase))
            {
                continue;
            }

            var rows = await connection.QueryAsync<(long Unico, string Account)>(new CommandDefinition(
                $"SELECT unico, ISNULL(cuenta, '') FROM {table.SqlName} WHERE unico IN @orders",
                new { orders },
                cancellationToken: cancellationToken));

            foreach (var (unico, account) in rows)
            {
                accounts[unico] = account;
            }
        }

        foreach (var table in requestTables)
        {
            // La cantidad de columnas resultadoN cambia entre meses.
            var wanted = new[] { "unico", "linea", "examen", "estado", "lineas" }
                .Concat(Enumerable.Range(1, MaxResultLines).Select(n => $"resultado{n}"));
            var select = await _catalog.BuildSelectListAsync(table.Name, wanted, cancellationToken);

            var rows = await connection.QueryAsync(new CommandDefinition(
                $"""
                SELECT {select} FROM {table.SqlName}
                WHERE unico IN @orders AND (estado IS NULL OR estado <> N'Eliminado')
                ORDER BY unico, linea
                """,
                new { orders },
                cancellationToken: cancellationToken));

            foreach (IDictionary<string, object?> row in rows)
            {
                exams.Add(ToExam(row));
            }
        }

        return new PacienteOrderDetail(accounts, exams);
    }

    private static PacienteOrderExam ToExam(IDictionary<string, object?> row)
    {
        var lines = row.TryGetValue("lineas", out var count) && count is not null
            ? Convert.ToInt32(count, CultureInfo.InvariantCulture)
            : 0;
        var results = new List<string>();

        for (var n = 1; n <= Math.Min(lines, MaxResultLines); n++)
        {
            if (row.TryGetValue($"resultado{n}", out var value) && value is string { Length: > 0 } text)
            {
                results.Add(text);
            }
        }

        return new PacienteOrderExam(
            Convert.ToInt64(row["unico"], CultureInfo.InvariantCulture),
            row["examen"] as string ?? string.Empty,
            row["estado"] as string ?? string.Empty,
            results);
    }

    /// <summary>Serializa las altas y cambios de AliquaLab, para que dos estaciones no repitan un documento.</summary>
    private static async Task LockPatientsAsync(
        DbConnection connection, DbTransaction transaction, CancellationToken cancellationToken)
    {
        await connection.ExecuteAsync(new CommandDefinition(
            """
            DECLARE @result int;
            EXEC @result = sp_getapplock @Resource = N'AliquaLab:pacientes', @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 15000;
            IF @result < 0 THROW 50000, 'No se pudo bloquear el registro de pacientes.', 1;
            """,
            transaction: transaction,
            cancellationToken: cancellationToken));
    }

    /// <summary>
    /// Toma <paramref name="count"/> números libres del correlativo <c>P</c>, bloqueándolo hasta el commit para que
    /// nadie más reciba los mismos. Salta los que ya usa algún paciente.
    /// </summary>
    private static async Task<List<long>> ReserveIdsAsync(
        DbConnection connection,
        DbTransaction transaction,
        string station,
        int count,
        CancellationToken cancellationToken)
    {
        var stored = await connection.ExecuteScalarAsync<long?>(new CommandDefinition(
            $"SELECT MAX(correlativo) FROM [dbo].[correlativosL] WITH (UPDLOCK, HOLDLOCK) WHERE {SequenceFilter}",
            new { station },
            transaction,
            cancellationToken: cancellationToken));

        long last;

        if (stored is { } value)
        {
            last = value;
        }
        else if (long.TryParse(station, NumberStyles.None, CultureInfo.InvariantCulture, out var code))
        {
            // Correlativo nuevo de una estación: parte en su bloque de un millón, como el legacy.
            last = code * 1_000_000;
        }
        else
        {
            // Correlativo general nuevo: sigue sobre el mayor número ya usado.
            last = await connection.ExecuteScalarAsync<long>(new CommandDefinition(
                "SELECT ISNULL(MAX(TRY_CONVERT(bigint, id)), 0) FROM [dbo].[pacientesL]",
                transaction: transaction,
                cancellationToken: cancellationToken));
        }

        var free = new List<long>(count);

        while (free.Count < count)
        {
            var candidates = Enumerable.Range(1, count - free.Count).Select(n => last + n).ToList();
            last = candidates[^1];

            var used = (await connection.QueryAsync<string>(new CommandDefinition(
                "SELECT id FROM [dbo].[pacientesL] WHERE id IN @ids",
                new { ids = candidates.Select(c => c.ToString(CultureInfo.InvariantCulture)).ToList() },
                transaction,
                cancellationToken: cancellationToken))).ToHashSet(StringComparer.Ordinal);

            free.AddRange(candidates.Where(c => !used.Contains(c.ToString(CultureInfo.InvariantCulture))));
        }

        await connection.ExecuteAsync(new CommandDefinition(
            stored is null
                ? "INSERT INTO [dbo].[correlativosL] (tipo, correlativo, dd, mm, aa, ss, elemento) VALUES (N'P', @last, 0, 0, 0, 0, @station)"
                : $"UPDATE [dbo].[correlativosL] SET correlativo = @last WHERE {SequenceFilter}",
            new { last, station },
            transaction,
            cancellationToken: cancellationToken));

        return free;
    }

    private static string EscapeLike(string text)
    {
        return text.Replace("[", "[[]", StringComparison.Ordinal)
            .Replace("%", "[%]", StringComparison.Ordinal)
            .Replace("_", "[_]", StringComparison.Ordinal);
    }

    private async Task<Paciente?> FindOneAsync(string sql, string value, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<Paciente>(new CommandDefinition(
            sql, new { value }, cancellationToken: cancellationToken));
    }

    private sealed class ParameterRow
    {
        public int? Digito { get; init; }

        public int? CedulaObligatoria { get; init; }

        public int? SexoObligatorio { get; init; }

        public int? EdadObligatoria { get; init; }

        public int? Origen { get; init; }

        public string? Numeracion { get; init; }
    }

    private sealed class OrderRow
    {
        public long Unico { get; init; }

        public long Numero { get; init; }

        public int Dia { get; init; }

        public int Mes { get; init; }

        public int Anio { get; init; }

        public string Periodo { get; init; } = string.Empty;

        public int Total { get; init; }
    }
}
