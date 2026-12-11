using System.Data;
using System.Data.Common;
using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Enums;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Definiciones;

/// <summary>
/// Definiciones sobre <c>labocenter</c>, con SQL parametrizado. Los nombres de tablas mensuales salen solo de
/// <see cref="MonthlyTable"/> y las columnas <c>asociadoN</c> se generan con un número fijo.
/// </summary>
public sealed partial class DefinicionesData : IDefinicionesData
{
    private const int ExamColumns = 50;
    private const int GroupCodeWidth = 5;
    private const int CenterGroupNumber = 1;
    private const string DuplicateCode = "Este código ya está asignado.";
    private const string DuplicateName = "Este nombre ya está asignado.";

    private static readonly string[] ExamColumnNames =
        Enumerable.Range(1, ExamColumns).Select(i => "asociado" + i.ToString(CultureInfo.InvariantCulture)).ToArray();

    private readonly IDbConnectionFactory _connectionFactory;

    public DefinicionesData(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<DefinicionElemento?> FindDefinitionAsync(
        TipoElemento type, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var row = await connection.QueryFirstOrDefaultAsync<(string Nombre, string Plural, string Asociados)?>(
            new CommandDefinition(
                """
                SELECT TOP (1) ISNULL(nombre, ''), ISNULL(plural, ''), ISNULL(asociados, '')
                FROM [dbo].[elementosdefL] WHERE tipo = N'E' AND numero = @number
                """,
                new { number = (int)type },
                cancellationToken: cancellationToken));

        return row is { } found
            ? new DefinicionElemento(found.Nombre, found.Plural, ToUsage(found.Asociados))
            : null;
    }

    public async Task UpdateDefinitionAsync(
        TipoElemento type, DefinicionElemento definition, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        // SinDefinir deja la columna como está.
        var affected = await connection.ExecuteAsync(new CommandDefinition(
            """
            UPDATE [dbo].[elementosdefL]
            SET nombre = @Nombre, plural = @Plural, asociados = ISNULL(@usage, asociados)
            WHERE tipo = N'E' AND numero = @number
            """,
            new { definition.Nombre, definition.Plural, usage = FromUsage(definition.Asociados), number = (int)type },
            cancellationToken: cancellationToken));

        if (affected == 0)
        {
            throw new NotFoundException("El elemento no está definido en la base.");
        }
    }

    public async Task<IReadOnlyList<int>> GetReportFormatsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return (await connection.QueryAsync<int>(new CommandDefinition(
            """
            SELECT DISTINCT CAST(numero AS int) FROM [dbo].[formatosL]
            WHERE tipo = N'procedencias' AND numero <> 0 ORDER BY 1
            """,
            cancellationToken: cancellationToken))).AsList();
    }

    public async Task<IReadOnlyList<ExamenAsociableDto>> GetAssignableExamsAsync(
        CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return (await connection.QueryAsync<(string, string)>(new CommandDefinition(
                "SELECT codigo, ISNULL(compacto, '') FROM [dbo].[examenesdefL] WHERE habilitado = 1 ORDER BY nombre",
                cancellationToken: cancellationToken)))
            .Select(e => new ExamenAsociableDto(e.Item1, e.Item2))
            .ToList();
    }

    public async Task<IReadOnlyList<CentroListItemDto>> ListCentrosAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return (await connection.QueryAsync<(string, string, string, bool)>(new CommandDefinition(
                """
                SELECT ISNULL(codigo, ''), ISNULL(nombre, ''), ISNULL(compacto, ''),
                    CAST(CASE WHEN habilitado = 1 THEN 1 ELSE 0 END AS bit)
                FROM [dbo].[elementos1L] ORDER BY nombre, codigo
                """,
                cancellationToken: cancellationToken)))
            .Select(c => new CentroListItemDto(c.Item1, c.Item2, c.Item3, c.Item4))
            .ToList();
    }

    public async Task<Centro?> FindCentroAsync(string codigo, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var row = await connection.QueryFirstOrDefaultAsync(new CommandDefinition(
            $"""
            SELECT TOP (1) codigo, nombre, compacto, habilitado, sigla, selecto, inicial, cupo, alternativa, formato,
                formatoweb, comportamientoweb, grupo, {string.Join(", ", ExamColumnNames)}
            FROM [dbo].[elementos1L] WHERE codigo = @codigo ORDER BY nombre
            """,
            new { codigo },
            cancellationToken: cancellationToken));

        return row is null ? null : ToCentro((IDictionary<string, object?>)row);
    }

    public async Task CreateCentroAsync(Centro centro, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        // La tabla no tiene claves únicas: se bloquea para que nadie cree el mismo código o nombre entretanto.
        if (await CountCentrosAsync(connection, transaction, "codigo = @Codigo", centro, cancellationToken) > 0)
        {
            throw new ConflictException(DuplicateCode);
        }

        if (await CountCentrosAsync(connection, transaction, "nombre = @Nombre", centro, cancellationToken) > 0)
        {
            throw new ConflictException(DuplicateName);
        }

        await connection.ExecuteAsync(new CommandDefinition(
            $"""
            INSERT INTO [dbo].[elementos1L]
                (codigo, nombre, sigla, compacto, habilitado, selecto, inicial, cupo, alternativa, comportamientoweb,
                 formato, formatoweb, base, bloqueo, grupo, {string.Join(", ", ExamColumnNames)})
            VALUES
                (@Codigo, @Nombre, @sigla, @Compacto, @habilitado, @selecto, @inicial, @cupo, @alternativa,
                 @comportamientoweb, @formato, @formatoweb, N'', 0, @grupo,
                 {string.Join(", ", ExamColumnNames.Select(c => "@" + c))})
            """,
            CentroParameters(centro),
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task UpdateCentroAsync(Centro centro, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        await EnsureSingleCentroAsync(connection, transaction, centro.Codigo, cancellationToken);

        // Solo se exige un nombre libre si cambia: así se pueden editar centros que ya venían con el nombre repetido.
        if (await CountCentrosAsync(
                connection, transaction,
                """
                nombre = @Nombre AND ISNULL(codigo, '') <> @Codigo
                AND NOT EXISTS (SELECT 1 FROM [dbo].[elementos1L] WHERE codigo = @Codigo AND nombre = @Nombre)
                """,
                centro, cancellationToken) > 0)
        {
            throw new ConflictException(DuplicateName);
        }

        // base y bloqueo no se editan en esta pantalla y se conservan.
        await connection.ExecuteAsync(new CommandDefinition(
            $"""
            UPDATE [dbo].[elementos1L]
            SET nombre = @Nombre, sigla = @sigla, compacto = @Compacto, habilitado = @habilitado, selecto = @selecto,
                inicial = @inicial, cupo = @cupo, alternativa = @alternativa, comportamientoweb = @comportamientoweb,
                formato = @formato, formatoweb = @formatoweb, grupo = @grupo,
                {string.Join(", ", ExamColumnNames.Select(c => $"{c} = @{c}"))}
            WHERE codigo = @Codigo
            """,
            CentroParameters(centro),
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task DeleteCentroAsync(string codigo, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        await EnsureSingleCentroAsync(connection, transaction, codigo, cancellationToken);
        await RemoveCentroAsync(connection, transaction, codigo, cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task ChangeCentroCodeAsync(
        string current, string replacement, IReadOnlyList<MonthlyTable> orderTables,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        await EnsureSingleCentroAsync(connection, transaction, current, cancellationToken);

        // Un cambio solo de mayúsculas encuentra el mismo registro: no es un código repetido.
        if (!string.Equals(current, replacement, StringComparison.OrdinalIgnoreCase)
            && await CountCentrosAsync(
                connection, transaction, "codigo = @Codigo", new Centro { Codigo = replacement },
                cancellationToken) > 0)
        {
            throw new ConflictException("Este código ya está asignado a otro registro.");
        }

        await connection.ExecuteAsync(new CommandDefinition(
            "UPDATE [dbo].[elementos1L] SET codigo = @replacement WHERE codigo = @current",
            new { current, replacement },
            transaction,
            cancellationToken: cancellationToken));

        await ReassignAsync(connection, transaction, [current], replacement, orderTables, cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task MergeCentrosAsync(
        string target, IReadOnlyList<string> sources, IReadOnlyList<MonthlyTable> orderTables,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        await EnsureSingleCentroAsync(connection, transaction, target, cancellationToken);
        await ReassignAsync(connection, transaction, sources, target, orderTables, cancellationToken);

        foreach (var source in sources)
        {
            await RemoveCentroAsync(connection, transaction, source, cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AgrupacionCentros>> ListGroupsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<GroupRow>(new CommandDefinition(
            """
            SELECT ISNULL(codigo, '') AS Codigo, ISNULL(nombre, '') AS Nombre, ISNULL(asociado, '') AS Cupos,
                ISNULL(subcarpeta, '') AS Ubicacion, ISNULL(contenido, '') AS Contenido
            FROM [dbo].[agrupacionesL] WHERE numero = @number ORDER BY nombre
            """,
            new { number = CenterGroupNumber },
            cancellationToken: cancellationToken));

        return rows
            .Select(r => new AgrupacionCentros
            {
                Codigo = r.Codigo,
                Nombre = r.Nombre,
                Cupos = r.Cupos,
                Ubicacion = r.Ubicacion,
                Centros = ReadContent(r.Contenido),
            })
            .ToList();
    }

    public async Task<string> CreateGroupAsync(AgrupacionCentros group, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        // El legacy ordenaba los códigos como texto y repetía números después del 10.
        var next = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            """
            SELECT ISNULL(MAX(TRY_CAST(codigo AS int)), 0) + 1
            FROM [dbo].[agrupacionesL] WITH (TABLOCK, UPDLOCK, HOLDLOCK) WHERE numero = @number
            """,
            new { number = CenterGroupNumber },
            transaction,
            cancellationToken: cancellationToken));
        var code = next.ToString(CultureInfo.InvariantCulture);

        await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO [dbo].[agrupacionesL] (numero, codigo, nombre, contenido, asociado, subcarpeta)
            VALUES (@number, @code, @Nombre, @content, @Cupos, @Ubicacion)
            """,
            new
            {
                number = CenterGroupNumber,
                code,
                group.Nombre,
                content = WriteContent(group.Centros),
                group.Cupos,
                group.Ubicacion,
            },
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);

        return code;
    }

    public async Task UpdateGroupAsync(AgrupacionCentros group, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            """
            UPDATE [dbo].[agrupacionesL]
            SET nombre = @Nombre, contenido = @content, asociado = @Cupos, subcarpeta = @Ubicacion
            WHERE numero = @number AND codigo = @Codigo
            """,
            new
            {
                number = CenterGroupNumber,
                group.Codigo,
                group.Nombre,
                content = WriteContent(group.Centros),
                group.Cupos,
                group.Ubicacion,
            },
            cancellationToken: cancellationToken));

        EnsureGroupFound(affected);
    }

    public async Task DeleteGroupAsync(string codigo, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM [dbo].[agrupacionesL] WHERE numero = @number AND codigo = @codigo",
            new { number = CenterGroupNumber, codigo },
            cancellationToken: cancellationToken));

        EnsureGroupFound(affected);
    }

    private static void EnsureGroupFound(int affected)
    {
        if (affected == 0)
        {
            throw new NotFoundException("No se encontró la agrupación.");
        }
    }

    private static IReadOnlyList<string> ReadContent(string content)
    {
        return content.Chunk(GroupCodeWidth)
            .Select(chunk => new string(chunk).Trim())
            .Where(code => code.Length > 0)
            .ToList();
    }

    private static string WriteContent(IEnumerable<string> codes)
    {
        return string.Concat(codes.Select(code => code.PadRight(GroupCodeWidth)));
    }

    private static UsoAsociados ToUsage(string value)
    {
        return value.Trim() switch
        {
            "Ing" => UsoAsociados.Ingreso,
            "Etq" => UsoAsociados.Etiquetas,
            "Rec" => UsoAsociados.Recepcion,
            _ => UsoAsociados.SinDefinir,
        };
    }

    private static string? FromUsage(UsoAsociados usage)
    {
        return usage switch
        {
            UsoAsociados.Ingreso => "Ing",
            UsoAsociados.Etiquetas => "Etq",
            UsoAsociados.Recepcion => "Rec",
            _ => null,
        };
    }

    private static Centro ToCentro(IDictionary<string, object?> row)
    {
        string Text(string column) => Convert.ToString(row[column], CultureInfo.InvariantCulture) ?? string.Empty;

        int Number(string column) =>
            row[column] is { } value ? Convert.ToInt32(value, CultureInfo.InvariantCulture) : 0;

        // comportamientoweb: [0] copia 1, [1] copia 2, [2] sin uso, [3] excluye restrictivos, [4] usa la copia 2.
        var web = Text("comportamientoweb").PadRight(5, '0');
        var selection = Number("selecto");
        var scope = int.TryParse(Text("grupo"), NumberStyles.None, CultureInfo.InvariantCulture, out var group)
            && Enum.IsDefined((AlcancePrestaciones)group)
                ? (AlcancePrestaciones)group
                : AlcancePrestaciones.Todas;

        return new Centro
        {
            Codigo = Text("codigo"),
            Nombre = Text("nombre"),
            Compacto = Text("compacto"),
            Habilitado = Number("habilitado") == 1,
            SoloIngresoRemoto = Text("sigla") == "1",
            Selecto = selection is 1 or 3,
            Apartado = selection is 2 or 3,
            CorrelativoBase = Number("inicial"),
            Rango = Number("cupo"),
            Salto = Number("alternativa"),
            Formato = Number("formato"),
            FormatoWeb = Number("formatoweb"),
            PendientesCopia1 = ToPendingMode(web[0]),
            PendientesCopia2 = ToPendingMode(web[1]),
            ExcluyeRestrictivos = web[3] == '1',
            UsaCopia2Web = web[4] == '1',
            Alcance = scope,
            Examenes = ExamColumnNames.Select(c => Text(c).Trim()).Where(c => c.Length > 0).ToList(),
        };
    }

    private static ModoPendientesWeb ToPendingMode(char digit)
    {
        var mode = (ModoPendientesWeb)(digit - '0');

        return Enum.IsDefined(mode) ? mode : ModoPendientesWeb.NoInformar;
    }

    private static DynamicParameters CentroParameters(Centro centro)
    {
        var web = string.Create(
            CultureInfo.InvariantCulture,
            $"{(int)centro.PendientesCopia1}{(int)centro.PendientesCopia2}0{Flag(centro.ExcluyeRestrictivos)}{Flag(centro.UsaCopia2Web)}");

        var parameters = new DynamicParameters(new
        {
            centro.Codigo,
            centro.Nombre,
            centro.Compacto,
            sigla = centro.SoloIngresoRemoto ? "1" : "0",
            habilitado = Flag(centro.Habilitado),
            selecto = Flag(centro.Selecto) + (2 * Flag(centro.Apartado)),
            inicial = centro.CorrelativoBase,
            cupo = centro.Rango,
            alternativa = centro.Salto,
            comportamientoweb = web,
            formato = centro.Formato,
            formatoweb = centro.FormatoWeb,
            grupo = ((int)centro.Alcance).ToString(CultureInfo.InvariantCulture),
        });

        for (var i = 0; i < ExamColumns; i++)
        {
            parameters.Add(ExamColumnNames[i], i < centro.Examenes.Count ? centro.Examenes[i] : string.Empty);
        }

        return parameters;
    }

    private static int Flag(bool value)
    {
        return value ? 1 : 0;
    }

    private static Task<int> CountCentrosAsync(
        DbConnection connection, DbTransaction transaction, string filter, Centro centro,
        CancellationToken cancellationToken)
    {
        return connection.ExecuteScalarAsync<int>(new CommandDefinition(
            $"SELECT COUNT(*) FROM [dbo].[elementos1L] WITH (TABLOCK, UPDLOCK, HOLDLOCK) WHERE {filter}",
            new { centro.Codigo, centro.Nombre },
            transaction,
            cancellationToken: cancellationToken));
    }

    /// <summary>Sin clave única, un código repetido haría que el cambio alcance a varios centros.</summary>
    private static async Task EnsureSingleCentroAsync(
        DbConnection connection, DbTransaction transaction, string codigo, CancellationToken cancellationToken)
    {
        var count = await CountCentrosAsync(
            connection, transaction, "codigo = @Codigo", new Centro { Codigo = codigo }, cancellationToken);

        if (count == 0)
        {
            throw new NotFoundException("No se encontró el centro.");
        }

        if (count > 1)
        {
            throw new ConflictException("Hay más de un centro con ese código; corríjalo en la base antes de modificarlo.");
        }
    }

    private static Task RemoveCentroAsync(
        DbConnection connection, DbTransaction transaction, string codigo, CancellationToken cancellationToken)
    {
        return connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM [dbo].[elementos1L] WHERE codigo = @codigo",
            new { codigo },
            transaction,
            cancellationToken: cancellationToken));
    }

    /// <summary>Pasa las órdenes y las agrupaciones que usan alguno de <paramref name="sources"/> a otro código.</summary>
    private static async Task ReassignAsync(
        DbConnection connection, DbTransaction transaction, IReadOnlyList<string> sources, string target,
        IReadOnlyList<MonthlyTable> orderTables, CancellationToken cancellationToken)
    {
        foreach (var table in orderTables)
        {
            // Las tablas mensuales no tienen índices: cada actualización las recorre completas.
            await connection.ExecuteAsync(new CommandDefinition(
                $"UPDATE {table.SqlName} SET elemento1 = @target WHERE elemento1 IN @sources",
                new { target, sources },
                transaction,
                commandTimeout: 300,
                cancellationToken: cancellationToken));
        }

        var groups = await connection.QueryAsync<(string Codigo, string Contenido)>(new CommandDefinition(
            """
            SELECT codigo, ISNULL(contenido, '') FROM [dbo].[agrupacionesL] WITH (UPDLOCK)
            WHERE numero = @number AND codigo IS NOT NULL
            """,
            new { number = CenterGroupNumber },
            transaction,
            cancellationToken: cancellationToken));

        foreach (var (code, content) in groups)
        {
            var centers = ReadContent(content);

            if (!centers.Any(c => sources.Contains(c, StringComparer.OrdinalIgnoreCase)))
            {
                continue;
            }

            var updated = centers
                .Select(c => sources.Contains(c, StringComparer.OrdinalIgnoreCase) ? target : c)
                .Distinct(StringComparer.OrdinalIgnoreCase);

            await connection.ExecuteAsync(new CommandDefinition(
                "UPDATE [dbo].[agrupacionesL] SET contenido = @content WHERE numero = @number AND codigo = @code",
                new { content = WriteContent(updated), number = CenterGroupNumber, code },
                transaction,
                cancellationToken: cancellationToken));
        }
    }

    private sealed record GroupRow
    {
        public string Codigo { get; init; } = string.Empty;

        public string Nombre { get; init; } = string.Empty;

        public string Cupos { get; init; } = string.Empty;

        public string Ubicacion { get; init; } = string.Empty;

        public string Contenido { get; init; } = string.Empty;
    }
}
