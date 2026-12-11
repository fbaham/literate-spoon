using System.Data;
using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Formatos.Dtos;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Formatos;

/// <summary>
/// Formatos de etiquetas sobre <c>labocenter</c>, con SQL parametrizado. El formato <c>n</c> usa los elementos
/// <c>10n-10</c> a <c>10n-1</c>. La columna <c>formato</c> es <c>grosor, legible, altura(3), largo(2)</c> en el código
/// de barras y <c>orientación, grosor X, grosor Y, largo(2)</c> en un texto.
/// </summary>
public sealed class FormatoEtiquetaData : IFormatoEtiquetaData
{
    private const string FormatRow = "tipo = N'etiquetas' AND numero = @format";
    private const string Elements = "seccion = N'B' AND conjunto = @format";
    private const int ElementsPerFormat = 10;

    private readonly IDbConnectionFactory _connectionFactory;

    public FormatoEtiquetaData(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<int>> GetFormatsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return (await connection.QueryAsync<int>(new CommandDefinition(
            """
            SELECT DISTINCT CAST(numero AS int) FROM [dbo].[formatosL]
            WHERE tipo = N'etiquetas' AND numero IS NOT NULL ORDER BY 1
            """,
            cancellationToken: cancellationToken))).AsList();
    }

    public async Task<IReadOnlyList<OrigenCampo>> GetSourcesAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(int Numero, string Nombre)>(new CommandDefinition(
            """
            SELECT CAST(numero AS int), ISNULL(nombre, '') FROM [dbo].[elementosdefL]
            WHERE barra = 1 AND numero IS NOT NULL ORDER BY nombre
            """,
            cancellationToken: cancellationToken));

        return rows.Select(r => new OrigenCampo(r.Numero, r.Nombre)).ToList();
    }

    public async Task<IReadOnlyList<ElementoEtiqueta>> GetElementsAsync(
        int format, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<ElementRow>(new CommandDefinition(
            $"""
            SELECT CAST(ISNULL(elemento, 0) AS int) AS Elemento, ISNULL(tipo, '') AS Tipo, ISNULL(nombre, '') AS Nombre,
                CAST(ISNULL(numero, 0) AS int) AS Numero, CAST(ISNULL(posicionx, 0) AS int) AS PosicionX,
                CAST(ISNULL(posiciony, 0) AS int) AS PosicionY, CAST(ISNULL(habilitado, 0) AS int) AS Habilitado,
                ISNULL(formato, '') AS Formato
            FROM [dbo].[elementosinfL]
            WHERE {Elements}
            ORDER BY elemento
            """,
            new { format },
            cancellationToken: cancellationToken));

        return rows.Select(ToElement).ToList();
    }

    public async Task<int> CreateAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        // Sin clave única: se bloquea la tabla para que dos equipos no creen el mismo número. También se saltan los
        // números que tengan elementos sueltos.
        var format = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            """
            SELECT ISNULL(MAX(n), 0) + 1 FROM (
                SELECT CAST(numero AS int) AS n FROM [dbo].[formatosL] WITH (TABLOCK, UPDLOCK, HOLDLOCK)
                WHERE tipo = N'etiquetas'
                UNION ALL
                SELECT CAST(conjunto AS int) FROM [dbo].[elementosinfL] WHERE seccion = N'B') AS used
            """,
            transaction: transaction,
            cancellationToken: cancellationToken));

        if (format * ElementsPerFormat - 1 > short.MaxValue)
        {
            throw new ConflictException("No quedan números de formato disponibles.");
        }

        await connection.ExecuteAsync(new CommandDefinition(
            "INSERT INTO [dbo].[formatosL] (numero, tipo) VALUES (@format, N'etiquetas')",
            new { format },
            transaction,
            cancellationToken: cancellationToken));

        var first = (format - 1) * ElementsPerFormat;

        await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO [dbo].[elementosinfL]
                (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato,
                 ajustex, ajustey, contenido, ubicacion)
            VALUES (@format, @Element, 0, @Name, 1, 1, N'B', @Type, 0, @Pattern, 0, 0, N'', N'')
            """,
            Enumerable.Range(0, ElementsPerFormat).Select(i => new
            {
                format,
                Element = first + i,
                Name = i == 0 ? "codigob" : "texto" + i.ToString(CultureInfo.InvariantCulture),
                Type = i == 0 ? "C" : "T",
                Pattern = i == 0 ? "2108008" : "02120",
            }),
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);

        return format;
    }

    public async Task CopyAsync(int source, int target, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        // Una sola sentencia: es atómica sin transacción explícita.
        var copied = await connection.ExecuteAsync(new CommandDefinition(
            """
            UPDATE t
            SET posicionx = s.posicionx, posiciony = s.posiciony, habilitado = s.habilitado, formato = s.formato,
                numero = s.numero
            FROM [dbo].[elementosinfL] AS t
            INNER JOIN [dbo].[elementosinfL] AS s
                ON s.seccion = N'B' AND s.conjunto = @source
                    AND s.elemento - (@source - 1) * 10 = t.elemento - (@target - 1) * 10
            WHERE t.seccion = N'B' AND t.conjunto = @target
            """,
            new { source, target },
            cancellationToken: cancellationToken));

        if (copied == 0)
        {
            throw new NotFoundException("Alguno de los formatos no tiene elementos.");
        }
    }

    public async Task DeleteAsync(int format, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        if (await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                $"SELECT COUNT(*) FROM [dbo].[formatosL] WITH (UPDLOCK, HOLDLOCK) WHERE {FormatRow}",
                new { format }, transaction, cancellationToken: cancellationToken)) == 0)
        {
            throw new NotFoundException("No se encontró el formato.");
        }

        if (await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                "SELECT COUNT(*) FROM [dbo].[parametroslocL] WITH (HOLDLOCK) WHERE formato = @format",
                new { format }, transaction, cancellationToken: cancellationToken)) > 0)
        {
            throw new ConflictException("El formato está en uso por alguna estación; no se puede eliminar.");
        }

        await connection.ExecuteAsync(new CommandDefinition(
            $"""
            DELETE FROM [dbo].[elementosinfL] WHERE {Elements};
            DELETE FROM [dbo].[formatosL] WHERE {FormatRow};
            """,
            new { format },
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task SaveAsync(
        int format, IReadOnlyList<ElementoEtiqueta> elements, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        foreach (var element in elements)
        {
            var updated = await connection.ExecuteAsync(new CommandDefinition(
                $"""
                UPDATE [dbo].[elementosinfL]
                SET posicionx = @PosicionX, posiciony = @PosicionY, habilitado = @Enabled, formato = @Pattern,
                    numero = @Number
                WHERE {Elements} AND elemento = @Elemento
                """,
                new
                {
                    format,
                    element.Elemento,
                    element.PosicionX,
                    element.PosicionY,
                    Enabled = element.Visible ? 1 : 0,
                    Pattern = ToFormat(element),
                    // El código de barras siempre es el dato 0.
                    Number = element.EsCodigo ? 0 : element.Dato,
                },
                transaction,
                cancellationToken: cancellationToken));

            if (updated == 0)
            {
                throw new NotFoundException($"El elemento {element.Elemento} ya no existe en el formato.");
            }
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetStationsAsync(int format, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return (await connection.QueryAsync<string>(new CommandDefinition(
            "SELECT ISNULL(estacion, '') FROM [dbo].[parametroslocL] WHERE formato = @format ORDER BY estacion",
            new { format },
            cancellationToken: cancellationToken))).AsList();
    }

    private static ElementoEtiqueta ToElement(ElementRow row)
    {
        var format = row.Formato;
        var element = new ElementoEtiqueta
        {
            Elemento = row.Elemento,
            Tipo = row.Tipo.Trim(),
            Nombre = row.Nombre,
            Dato = row.Numero,
            PosicionX = row.PosicionX,
            PosicionY = row.PosicionY,
            Visible = row.Habilitado == 1,
        };

        // Lo que falte o no sea numérico toma el valor inicial del legacy.
        return element.EsCodigo
            ? element with
            {
                GrosorX = Number(0, 1, 2),
                Legible = Number(1, 1, 1) != 0,
                Altura = Number(2, 3, 80),
                Largo = Number(5, 2, 8),
            }
            : element with
            {
                Orientacion = Number(0, 1, 0),
                GrosorX = Number(1, 1, 2),
                GrosorY = Number(2, 1, 1),
                Largo = Number(3, 2, 20),
            };

        int Number(int start, int length, int fallback)
        {
            return format.Length >= start + length
                && int.TryParse(format.AsSpan(start, length), NumberStyles.None, CultureInfo.InvariantCulture, out var n)
                    ? n
                    : fallback;
        }
    }

    private static string ToFormat(ElementoEtiqueta e)
    {
        return e.EsCodigo
            ? string.Create(CultureInfo.InvariantCulture, $"{e.GrosorX}{(e.Legible ? 1 : 0)}{e.Altura:000}{e.Largo:00}")
            : string.Create(CultureInfo.InvariantCulture, $"{e.Orientacion}{e.GrosorX}{e.GrosorY}{e.Largo:00}");
    }

    private sealed class ElementRow
    {
        public int Elemento { get; set; }

        public string Tipo { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;

        public int Numero { get; set; }

        public int PosicionX { get; set; }

        public int PosicionY { get; set; }

        public int Habilitado { get; set; }

        public string Formato { get; set; } = string.Empty;
    }
}
