using System.Data;
using System.Text;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Domain.Entities;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.ControlCalidad;

/// <summary>Límites, sesgos, variaciones, preferencia, perfiles, etiquetas y numeración.</summary>
public sealed partial class ControlCalidadData
{
    private const int CodeLength = 5;

    public async Task SaveLimitAsync(
        string exam, string lote, LimiteControl limit, bool makeDefault, CancellationToken cancellationToken = default)
    {
        ValidateSlot(limit.Indice);
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        int i = limit.Indice;
        string defaultColumn = makeDefault ? "predeterminado = @index," : string.Empty;

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            $"""
            UPDATE [dbo].[controlesdefL]
            SET {defaultColumn} limite{i} = @name, inferior{i} = @inferior, superior{i} = @superior,
                media{i} = @media, desviacion{i} = @deviation
            WHERE examen = @exam AND lote = @lote
            """,
            new
            {
                index = i,
                name = limit.Nombre,
                inferior = limit.Inferior,
                superior = limit.Superior,
                media = limit.Media,
                deviation = limit.Desviacion,
                exam,
                lote,
            },
            cancellationToken: cancellationToken));

        EnsureAffected(affected, DefinitionNotFound);
    }

    public async Task ClearLimitAsync(string exam, string lote, int index, CancellationToken cancellationToken = default)
    {
        ValidateSlot(index);
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            $"""
            UPDATE [dbo].[controlesdefL]
            SET limite{index} = '', inferior{index} = '', superior{index} = '', media{index} = '', desviacion{index} = ''
            WHERE examen = @exam AND lote = @lote
            """,
            new { exam, lote },
            cancellationToken: cancellationToken));

        EnsureAffected(affected, DefinitionNotFound);
    }

    public async Task<IReadOnlyList<SesgoControl>> ListBiasesAsync(string? exam, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<SesgoControl>(new CommandDefinition(
            $"""
            {BiasSelect}
            WHERE tipo = 'S' AND (@exam IS NULL OR examen = @exam)
            ORDER BY examen, finicio
            """,
            new { exam },
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task<SesgoControl?> FindBiasAsync(string exam, int date, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<SesgoControl>(new CommandDefinition(
            $"""
            SELECT TOP 1 {BiasColumns}
            FROM [dbo].[controlesrefL]
            WHERE tipo = 'S' AND examen = @exam AND finicio <= @date
            ORDER BY finicio DESC
            """,
            new { exam, date },
            cancellationToken: cancellationToken));
    }

    public async Task SaveBiasAsync(SesgoControl bias, int? previousStart, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        if (previousStart is null || previousStart.Value != bias.FechaInicio)
        {
            var duplicates = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                """
                SELECT COUNT(*) FROM [dbo].[controlesrefL] WITH (UPDLOCK, HOLDLOCK)
                WHERE tipo = 'S' AND examen = @Examen AND finicio = @FechaInicio
                """,
                new { bias.Examen, bias.FechaInicio },
                transaction,
                cancellationToken: cancellationToken));

            if (duplicates > 0)
            {
                throw new ConflictException("Ya existe un sesgo de ese examen desde esa fecha.");
            }
        }

        if (previousStart is null)
        {
            await connection.ExecuteAsync(new CommandDefinition(
                """
                INSERT INTO [dbo].[controlesrefL] (examen, nivel, tipo, valor, finicio, ftermino, obs)
                VALUES (@Examen, '', 'S', @Valor, @FechaInicio, 0, @Obs)
                """,
                bias,
                transaction,
                cancellationToken: cancellationToken));
        }
        else
        {
            var affected = await connection.ExecuteAsync(new CommandDefinition(
                """
                UPDATE [dbo].[controlesrefL]
                SET valor = @Valor, finicio = @FechaInicio, obs = @Obs
                WHERE tipo = 'S' AND examen = @Examen AND finicio = @previousStart
                """,
                new { bias.Valor, bias.FechaInicio, bias.Obs, bias.Examen, previousStart },
                transaction,
                cancellationToken: cancellationToken));

            EnsureAffected(affected, "No se encontró el sesgo. Actualice la pantalla.");
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task DeleteBiasAsync(string exam, int start, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM [dbo].[controlesrefL] WHERE tipo = 'S' AND examen = @exam AND finicio = @start",
            new { exam, start },
            cancellationToken: cancellationToken));

        EnsureAffected(affected, "No se encontró el sesgo. Actualice la pantalla.");
    }

    public async Task<IReadOnlyList<ReferenciaVariacion>> ListReferencesAsync(
        string? exam, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<ReferenciaVariacion>(new CommandDefinition(
            $"""
            {ReferenceSelect}
            WHERE tipo = 'R' AND (@exam IS NULL OR examen = @exam)
            ORDER BY examen
            """,
            new { exam },
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task<ReferenciaVariacion?> FindReferenceAsync(string exam, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<ReferenciaVariacion>(new CommandDefinition(
            $"""
            SELECT TOP 1 {ReferenceColumns}
            FROM [dbo].[controlesrefL]
            WHERE tipo = 'R' AND examen = @exam
            """,
            new { exam },
            cancellationToken: cancellationToken));
    }

    public async Task SaveReferenceAsync(ReferenciaVariacion reference, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var exists = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            "SELECT COUNT(*) FROM [dbo].[controlesrefL] WITH (UPDLOCK, HOLDLOCK) WHERE tipo = 'R' AND examen = @Examen",
            new { reference.Examen },
            transaction,
            cancellationToken: cancellationToken));

        string sql = exists > 0
            ? """
              UPDATE [dbo].[controlesrefL]
              SET cvamax = @CvaMax, errormax = @ErrorMax, cvbmin = @CvbMin, cvbmax = @CvbMax
              WHERE tipo = 'R' AND examen = @Examen
              """
            : """
              INSERT INTO [dbo].[controlesrefL] (examen, nivel, tipo, finicio, ftermino, valor, obs, cvamax, errormax, cvbmin, cvbmax)
              VALUES (@Examen, '', 'R', 0, 0, '', '', @CvaMax, @ErrorMax, @CvbMin, @CvbMax)
              """;

        await connection.ExecuteAsync(new CommandDefinition(sql, reference, transaction, cancellationToken: cancellationToken));
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task DeleteReferenceAsync(string exam, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM [dbo].[controlesrefL] WHERE tipo = 'R' AND examen = @exam",
            new { exam },
            cancellationToken: cancellationToken));

        EnsureAffected(affected, "No se encontró la variación. Actualice la pantalla.");
    }

    public async Task<int?> GetPreferenceAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<int?>(new CommandDefinition(
            "SELECT TOP 1 CAST(preferencia AS int) FROM [dbo].[parametrosgloL]",
            cancellationToken: cancellationToken));
    }

    public async Task SavePreferenceAsync(int code, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            "UPDATE [dbo].[parametrosgloL] SET preferencia = @code",
            new { code },
            cancellationToken: cancellationToken));

        EnsureAffected(affected, "No existen los parámetros generales.");
    }

    public async Task<IReadOnlyList<PerfilControl>> ListProfilesAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync(new CommandDefinition(
            $"""
            SELECT RTRIM(ISNULL(codigo, '')) AS Codigo, RTRIM(ISNULL(nombre, '')) AS Nombre, {ProfileExamColumns}
            FROM [dbo].[examenesgruL]
            WHERE habilitado = 2
            ORDER BY nombre
            """,
            cancellationToken: cancellationToken));

        return rows.Select(r =>
        {
            var row = (IDictionary<string, object?>)r;
            var exams = new List<string>();

            for (int i = 1; i <= PerfilControl.MaxExamenes; i++)
            {
                string code = Convert.ToString(row[$"C{i}"]) ?? string.Empty;
                if (code.Length > 0)
                {
                    exams.Add(code);
                }
            }

            return new PerfilControl
            {
                Codigo = Convert.ToString(row["Codigo"]) ?? string.Empty,
                Nombre = Convert.ToString(row["Nombre"]) ?? string.Empty,
                Examenes = exams,
            };
        }).ToList();
    }

    public async Task<string> SaveProfileAsync(PerfilControlGuardado profile, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var sameName = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            """
            SELECT COUNT(*) FROM [dbo].[examenesgruL] WITH (UPDLOCK, HOLDLOCK)
            WHERE habilitado = 2 AND nombre = @Nombre AND (@Codigo IS NULL OR codigo <> @Codigo)
            """,
            new { profile.Nombre, profile.Codigo },
            transaction,
            cancellationToken: cancellationToken));

        if (sameName > 0)
        {
            throw new ConflictException("Ya existe un perfil de controles con ese nombre.");
        }

        var parameters = new DynamicParameters();
        parameters.Add("nombre", profile.Nombre);

        for (int i = 1; i <= PerfilControl.MaxExamenes; i++)
        {
            parameters.Add($"c{i}", i <= profile.Examenes.Count ? profile.Examenes[i - 1] : string.Empty);
        }

        if (profile.Codigo is not null)
        {
            var set = new StringBuilder("nombre = @nombre");
            for (int i = 1; i <= PerfilControl.MaxExamenes; i++)
            {
                set.Append($", codigo{i} = @c{i}");
            }

            parameters.Add("codigo", profile.Codigo);
            var affected = await connection.ExecuteAsync(new CommandDefinition(
                $"UPDATE [dbo].[examenesgruL] SET {set} WHERE codigo = @codigo AND habilitado = 2",
                parameters,
                transaction,
                cancellationToken: cancellationToken));

            EnsureAffected(affected, "No se encontró el perfil. Actualice la pantalla.");
            await transaction.CommitAsync(cancellationToken);
            return profile.Codigo;
        }

        string? last = await connection.QueryFirstOrDefaultAsync<string>(new CommandDefinition(
            "SELECT TOP 1 RTRIM(codigo) FROM [dbo].[examenesgruL] WITH (UPDLOCK, HOLDLOCK) WHERE habilitado = 2 ORDER BY codigo DESC",
            transaction: transaction,
            cancellationToken: cancellationToken));

        string code = NextCode(last, "PC");
        parameters.Add("codigo", code);

        var columns = new StringBuilder("codigo, nombre, habilitado");
        var values = new StringBuilder("@codigo, @nombre, 2");
        for (int i = 1; i <= PerfilControl.MaxExamenes; i++)
        {
            columns.Append($", codigo{i}");
            values.Append($", @c{i}");
        }

        await connection.ExecuteAsync(new CommandDefinition(
            $"INSERT INTO [dbo].[examenesgruL] ({columns}) VALUES ({values})",
            parameters,
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
        return code;
    }

    public async Task DeleteProfileAsync(string code, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM [dbo].[examenesgruL] WHERE codigo = @code AND habilitado = 2",
            new { code },
            cancellationToken: cancellationToken));

        EnsureAffected(affected, "No se encontró el perfil. Actualice la pantalla.");
    }

    public async Task<IReadOnlyList<EtiquetaControl>> ListLabelsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<EtiquetaControl>(new CommandDefinition(
            """
            SELECT RTRIM(ISNULL(codigo, '')) AS Codigo,
                RTRIM(ISNULL(perfil, '')) AS Perfil,
                RTRIM(ISNULL(nivel, '')) AS Nivel,
                RTRIM(ISNULL(cbarra, '')) AS CodigoBarra
            FROM [dbo].[controlesgruL]
            ORDER BY codigo
            """,
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task<string> SaveLabelAsync(EtiquetaControl label, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        if (label.Codigo.Length > 0)
        {
            var affected = await connection.ExecuteAsync(new CommandDefinition(
                "UPDATE [dbo].[controlesgruL] SET perfil = @Perfil, nivel = @Nivel, cbarra = @CodigoBarra WHERE codigo = @Codigo",
                label,
                transaction,
                cancellationToken: cancellationToken));

            EnsureAffected(affected, "No se encontró la etiqueta. Actualice la pantalla.");
            await transaction.CommitAsync(cancellationToken);
            return label.Codigo;
        }

        string? last = await connection.QueryFirstOrDefaultAsync<string>(new CommandDefinition(
            "SELECT TOP 1 RTRIM(codigo) FROM [dbo].[controlesgruL] WITH (UPDLOCK, HOLDLOCK) ORDER BY codigo DESC",
            transaction: transaction,
            cancellationToken: cancellationToken));

        string code = NextCode(last, "EC");

        await connection.ExecuteAsync(new CommandDefinition(
            "INSERT INTO [dbo].[controlesgruL] (codigo, perfil, nivel, cbarra) VALUES (@code, @Perfil, @Nivel, @CodigoBarra)",
            new { code, label.Perfil, label.Nivel, label.CodigoBarra },
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
        return code;
    }

    public async Task DeleteLabelAsync(string code, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM [dbo].[controlesgruL] WHERE codigo = @code",
            new { code },
            cancellationToken: cancellationToken));

        EnsureAffected(affected, "No se encontró la etiqueta. Actualice la pantalla.");
    }

    public async Task<IReadOnlyList<NumeracionControl>> ListNumberingAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<NumeracionControl>(new CommandDefinition(
            """
            SELECT CAST(instancia AS int) AS Instancia,
                RTRIM(ISNULL(analizador, '')) AS Analizador,
                CAST(ISNULL(numero, 0) AS int) AS Numero,
                RTRIM(ISNULL(control1, '')) AS Control1,
                RTRIM(ISNULL(control2, '')) AS Control2,
                RTRIM(ISNULL(control3, '')) AS Control3,
                RTRIM(ISNULL(perfil, '')) AS Perfil
            FROM [dbo].[instanciasdefL]
            WHERE instancia IS NOT NULL
            ORDER BY instancia
            """,
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task SaveNumberingAsync(NumeracionControl numbering, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            """
            UPDATE [dbo].[instanciasdefL]
            SET control1 = @Control1, control2 = @Control2, control3 = @Control3, perfil = @Perfil
            WHERE instancia = @Instancia
            """,
            numbering,
            cancellationToken: cancellationToken));

        EnsureAffected(affected, "No se encontró la instancia. Actualice la pantalla.");
    }

    private const string BiasColumns =
        """
        RTRIM(ISNULL(examen, '')) AS Examen,
        CAST(ISNULL(finicio, 0) AS int) AS FechaInicio,
        RTRIM(ISNULL(valor, '')) AS Valor,
        RTRIM(ISNULL(obs, '')) AS Obs
        """;

    private const string BiasSelect = $"SELECT {BiasColumns} FROM [dbo].[controlesrefL]";

    private const string ReferenceColumns =
        """
        RTRIM(ISNULL(examen, '')) AS Examen,
        RTRIM(ISNULL(cvamax, '')) AS CvaMax,
        RTRIM(ISNULL(errormax, '')) AS ErrorMax,
        RTRIM(ISNULL(cvbmin, '')) AS CvbMin,
        RTRIM(ISNULL(cvbmax, '')) AS CvbMax
        """;

    private const string ReferenceSelect = $"SELECT {ReferenceColumns} FROM [dbo].[controlesrefL]";

    private static readonly string ProfileExamColumns = string.Join(
        ", ", Enumerable.Range(1, PerfilControl.MaxExamenes).Select(i => $"RTRIM(ISNULL(codigo{i}, '')) AS C{i}"));

    private static void ValidateSlot(int index)
    {
        if (index is < 1 or > LoteControl.MaxLimites)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "La ranura de límite debe estar entre 1 y 10.");
        }
    }

    /// <summary>Código siguiente al último: prefijo y tres dígitos (<c>PC001</c>, <c>EC001</c>).</summary>
    private static string NextCode(string? last, string prefix)
    {
        int next = 1;

        if (!string.IsNullOrWhiteSpace(last) && last.Length > prefix.Length
            && int.TryParse(last.AsSpan(prefix.Length), out int number))
        {
            next = number + 1;
        }

        string code = prefix + next.ToString("000", System.Globalization.CultureInfo.InvariantCulture);

        if (code.Length > CodeLength)
        {
            throw new ConflictException("Se agotaron los códigos disponibles.");
        }

        return code;
    }
}
