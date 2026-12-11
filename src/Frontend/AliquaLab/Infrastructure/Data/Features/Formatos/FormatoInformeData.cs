using System.Data;
using System.Data.Common;
using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Formatos.Dtos;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Formatos;

/// <summary>
/// Formatos de informe sobre <c>labocenter</c>, con SQL parametrizado. La columna <c>formato</c> de
/// <c>elementosinfL</c> es una cadena de ancho fijo distinta según el tipo de elemento.
/// </summary>
public sealed class FormatoInformeData : IFormatoInformeData
{
    private const string Sections = "seccion IN (N'I', N'E', N'P')";
    private const string FormatRow = "tipo = N'procedencias' AND numero = @format";

    // Todas las columnas menos conjunto, para copiar un formato completo.
    private const string CopiedColumns =
        "elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, "
        + "contenido, ubicacion, imagen, lineas, informex, informey, margenx, margeny, particion, clase, formato1, "
        + "formato2, coordenadax, coordenaday, prioridad, posabsx, posabsy, especifico, ajustecx, ajustecy";

    private const string FormatNotFound = "No se encontró el formato.";

    private readonly IDbConnectionFactory _connectionFactory;

    public FormatoInformeData(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<int>> GetFormatsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return (await connection.QueryAsync<int>(new CommandDefinition(
            """
            SELECT DISTINCT CAST(numero AS int) FROM [dbo].[formatosL]
            WHERE tipo = N'procedencias' AND numero IS NOT NULL ORDER BY 1
            """,
            cancellationToken: cancellationToken))).AsList();
    }

    public async Task<IReadOnlyList<OrigenCampo>> GetFieldSourcesAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(int Numero, string Nombre)>(new CommandDefinition(
            """
            SELECT CAST(numero AS int), ISNULL(nombre, '') FROM [dbo].[elementosdefL]
            WHERE informe = 1 AND numero IS NOT NULL ORDER BY nombre
            """,
            cancellationToken: cancellationToken));

        return rows.Select(r => new OrigenCampo(r.Numero, r.Nombre)).ToList();
    }

    public async Task<IReadOnlyList<ElementoInforme>> GetElementsAsync(
        int format, string section, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<ElementRow>(new CommandDefinition(
            """
            SELECT CAST(ISNULL(elemento, 0) AS int) AS Elemento, ISNULL(tipo, '') AS Tipo, ISNULL(nombre, '') AS Nombre,
                CAST(ISNULL(numero, 0) AS int) AS Numero, CAST(ISNULL(posicionx, 0) AS int) AS PosicionX,
                CAST(ISNULL(posiciony, 0) AS int) AS PosicionY, CAST(ISNULL(ajustex, 0) AS int) AS AjusteX,
                CAST(ISNULL(ajustey, 0) AS int) AS AjusteY, CAST(ISNULL(habilitado, 0) AS int) AS Habilitado,
                ISNULL(contenido, '') AS Contenido, ISNULL(formato, '') AS Formato, ISNULL(ubicacion, '') AS Ubicacion
            FROM [dbo].[elementosinfL]
            WHERE conjunto = @format AND seccion = @section
            ORDER BY elemento
            """,
            new { format, section },
            cancellationToken: cancellationToken));

        return rows.Select(row => ToElement(row, section)).ToList();
    }

    public async Task<int> CreateAsync(
        IReadOnlyList<ElementoInforme> elements, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        // Sin clave única: se bloquea la tabla para que dos equipos no creen el mismo número. También se saltan los
        // números que tengan elementos sueltos.
        var format = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            $"""
            SELECT ISNULL(MAX(n), -1) + 1 FROM (
                SELECT CAST(numero AS int) AS n FROM [dbo].[formatosL] WITH (TABLOCK, UPDLOCK, HOLDLOCK)
                WHERE tipo = N'procedencias'
                UNION ALL
                SELECT CAST(conjunto AS int) FROM [dbo].[elementosinfL] WHERE {Sections}) AS used
            """,
            transaction: transaction,
            cancellationToken: cancellationToken));

        if (format > short.MaxValue)
        {
            throw new ConflictException("No quedan números de formato disponibles.");
        }

        await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO [dbo].[formatosL] (numero, tipo, distribucion)
            VALUES (@format, N'procedencias', COALESCE(
                (SELECT TOP (1) NULLIF(distribucion, '') FROM [dbo].[formatosL]
                 WHERE tipo = N'procedencias' AND numero = 0),
                (SELECT TOP (1) distribucion FROM [dbo].[parametrosgloL]),
                N''))
            """,
            new { format },
            transaction,
            cancellationToken: cancellationToken));

        await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO [dbo].[elementosinfL]
                (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato,
                 ajustex, ajustey, contenido, ubicacion)
            VALUES
                (@format, @Elemento, @Numero, @Nombre, @PosicionX, @PosicionY, @Seccion, @Tipo, 0, N'', 0, 0, N'', N'')
            """,
            elements.Select(e => new
            {
                format, e.Elemento, e.Numero, e.Nombre, e.PosicionX, e.PosicionY, e.Seccion, e.Tipo,
            }),
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);

        return format;
    }

    public async Task DeleteAsync(int format, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        await EnsureExistsAsync(connection, transaction, format, cancellationToken);

        if (await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                "SELECT COUNT(*) FROM [dbo].[elementos1L] WITH (HOLDLOCK) WHERE formato = @format OR formatoweb = @format",
                new { format }, transaction, cancellationToken: cancellationToken)) > 0)
        {
            throw new ConflictException("El formato está en uso por alguna procedencia; no se puede eliminar.");
        }

        await connection.ExecuteAsync(new CommandDefinition(
            $"""
            DELETE FROM [dbo].[elementosinfL] WHERE conjunto = @format AND {Sections};
            DELETE FROM [dbo].[formatosL] WHERE {FormatRow};
            """,
            new { format },
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task CopyAsync(int source, int target, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        await EnsureExistsAsync(connection, transaction, source, cancellationToken);
        await EnsureExistsAsync(connection, transaction, target, cancellationToken);

        if (await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                $"SELECT COUNT(*) FROM [dbo].[elementosinfL] WHERE conjunto = @source AND {Sections}",
                new { source }, transaction, cancellationToken: cancellationToken)) == 0)
        {
            throw new NotFoundException("El formato copiado no tiene elementos.");
        }

        await connection.ExecuteAsync(new CommandDefinition(
            $"""
            DELETE FROM [dbo].[elementosinfL] WHERE conjunto = @target AND {Sections};
            INSERT INTO [dbo].[elementosinfL] (conjunto, {CopiedColumns})
            SELECT @target, {CopiedColumns} FROM [dbo].[elementosinfL] WHERE conjunto = @source AND {Sections};
            """,
            new { source, target },
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task SaveElementsAsync(CambiosSeccion changes, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        foreach (var element in changes.Elementos)
        {
            var location = element.Ubicacion;

            if (changes.ImagenesNuevas.TryGetValue(element.Elemento, out var image))
            {
                location = await SaveImageAsync(
                    connection, transaction, changes.Formato, element.Elemento, image, cancellationToken);
            }

            // Solo las columnas propias de cada tipo; el resto queda como está.
            var columns = element.Tipo switch
            {
                "I" or "F" => ", formato = @Formato, contenido = @Contenido, ubicacion = @Ubicacion",
                "T" or "D" => ", formato = @Formato, contenido = @Contenido",
                "R" => ", formato = @Formato, contenido = @Contenido, numero = @Numero",
                "L" => ", formato = @Formato",
                _ => string.Empty,
            };

            var updated = await connection.ExecuteAsync(new CommandDefinition(
                $"""
                UPDATE [dbo].[elementosinfL]
                SET posicionx = @PosicionX, posiciony = @PosicionY, ajustex = @AjusteX, ajustey = @AjusteY,
                    habilitado = @Habilitado{columns}
                WHERE conjunto = @Conjunto AND seccion = @Seccion AND elemento = @Elemento
                """,
                new
                {
                    Conjunto = changes.Formato,
                    changes.Seccion,
                    element.Elemento,
                    element.Numero,
                    element.PosicionX,
                    element.PosicionY,
                    element.AjusteX,
                    element.AjusteY,
                    element.Habilitado,
                    element.Contenido,
                    Ubicacion = location,
                    Formato = ToFormat(element),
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

    public async Task<IReadOnlyList<string>> GetUsageAsync(int format, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return (await connection.QueryAsync<string>(new CommandDefinition(
            """
            SELECT uso FROM (
                SELECT ISNULL(nombre, '') AS uso FROM [dbo].[elementos1L] WHERE formato = @format
                UNION ALL
                SELECT ISNULL(nombre, '') + N' (web)' FROM [dbo].[elementos1L] WHERE formatoweb = @format) AS usos
            ORDER BY uso
            """,
            new { format },
            cancellationToken: cancellationToken))).AsList();
    }

    public async Task<string?> GetLayoutAsync(int? format, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<string?>(new CommandDefinition(
            format is null
                ? "SELECT TOP (1) distribucion FROM [dbo].[parametrosgloL]"
                : $"SELECT TOP (1) distribucion FROM [dbo].[formatosL] WHERE {FormatRow}",
            new { format },
            cancellationToken: cancellationToken));
    }

    public async Task SaveLayoutAsync(int? format, string layout, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var updated = await connection.ExecuteAsync(new CommandDefinition(
            format is null
                ? "UPDATE [dbo].[parametrosgloL] SET distribucion = @layout"
                : $"UPDATE [dbo].[formatosL] SET distribucion = @layout WHERE {FormatRow}",
            new { format, layout },
            cancellationToken: cancellationToken));

        if (updated == 0)
        {
            throw new NotFoundException(format is null ? "No hay parámetros generales." : FormatNotFound);
        }
    }

    public async Task<byte[]?> FindImageAsync(long id, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<byte[]?>(new CommandDefinition(
            "SELECT TOP (1) CAST(imagen AS varbinary(max)) FROM [dbo].[imagenesL] WHERE id = @id",
            new { id },
            cancellationToken: cancellationToken));
    }

    public async Task<FirmaDirector?> FindDirectorSignatureAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<FirmaDirector>(new CommandDefinition(
            """
            SELECT TOP (1) ISNULL(registro1, '') AS Registro1, ISNULL(registro2, '') AS Registro2,
                ISNULL(registro3, '') AS Registro3, ISNULL(formato, '') AS Formato, ISNULL(ubicacion, '') AS Ubicacion
            FROM [dbo].[usuariosL] WHERE funcion = N'DT' ORDER BY codigo
            """,
            cancellationToken: cancellationToken));
    }

    private static async Task EnsureExistsAsync(
        DbConnection connection, DbTransaction transaction, int format, CancellationToken cancellationToken)
    {
        if (await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                $"SELECT COUNT(*) FROM [dbo].[formatosL] WITH (UPDLOCK, HOLDLOCK) WHERE {FormatRow}",
                new { format }, transaction, cancellationToken: cancellationToken)) == 0)
        {
            throw new NotFoundException(FormatNotFound);
        }
    }

    /// <summary>
    /// Guarda la imagen con un id nuevo del correlativo <c>'I'</c> y devuelve el valor para <c>ubicacion</c>. Siempre
    /// es una fila nueva: un formato copiado comparte la imagen anterior y no debe perderla.
    /// </summary>
    private static async Task<string> SaveImageAsync(
        DbConnection connection, DbTransaction transaction, int format, int element, byte[] image,
        CancellationToken cancellationToken)
    {
        var current = await connection.QueryFirstOrDefaultAsync<long?>(new CommandDefinition(
            """
            SELECT TOP (1) ISNULL(correlativo, 0)
            FROM [dbo].[correlativosL] WITH (TABLOCK, UPDLOCK, HOLDLOCK)
            WHERE tipo = N'I'
            ORDER BY correlativo DESC
            """,
            transaction: transaction,
            cancellationToken: cancellationToken));
        var id = (current ?? 0) + 1;

        // Salta ids ya usados: la imagen se lee solo por id.
        while (await connection.ExecuteScalarAsync<int>(new CommandDefinition(
                   "SELECT COUNT(*) FROM [dbo].[imagenesL] WHERE id = @id",
                   new { id }, transaction, cancellationToken: cancellationToken)) > 0)
        {
            id++;
        }

        var parameters = new DynamicParameters();
        parameters.Add("id", id);
        parameters.Add("description", string.Create(CultureInfo.InvariantCulture, $"{format}-{element}"));
        parameters.Add("image", image, DbType.Binary, size: -1);

        var counter = current is null
            ? "INSERT INTO [dbo].[correlativosL] (tipo, correlativo, dd, mm, aa, elemento) VALUES (N'I', @id, 0, 0, 0, N'');"
            : "UPDATE [dbo].[correlativosL] SET correlativo = @id WHERE tipo = N'I';";

        await connection.ExecuteAsync(new CommandDefinition(
            counter
            + "INSERT INTO [dbo].[imagenesL] (id, tipo, descripcion, imagen) VALUES (@id, N'formato', @description, @image);",
            parameters,
            transaction,
            cancellationToken: cancellationToken));

        return "#" + id.ToString(CultureInfo.InvariantCulture);
    }

    private static ElementoInforme ToElement(ElementRow row, string section)
    {
        var format = row.Formato;
        var element = new ElementoInforme
        {
            Seccion = section,
            Elemento = row.Elemento,
            Tipo = row.Tipo.Trim(),
            Nombre = row.Nombre,
            Numero = row.Numero,
            PosicionX = row.PosicionX,
            PosicionY = row.PosicionY,
            AjusteX = row.AjusteX,
            AjusteY = row.AjusteY,
            Habilitado = row.Habilitado,
            Contenido = row.Contenido,
            Ubicacion = row.Ubicacion,
        };

        return element.Tipo switch
        {
            "I" or "F" => element with { Escala = Number(format, 0, 3) },
            "T" or "D" => element with
            {
                Letra = ReadFont(format, 0) with
                {
                    Centrado = Number(format, 22, 1) == 1,
                    Subrayado = Number(format, 23, 1) == 1,
                },
            },
            "R" => element with
            {
                Letra = ReadFont(format, 0) with { Subrayado = Number(format, 22, 1) == 1 },
                LetraValor = ReadFont(format, 24) with { Subrayado = Number(format, 46, 1) == 1 },
                Separacion = Number(format, 47, 2),
                MaxCaracteres = Number(format, 49, 2),
            },
            "L" => element with { Ancho = Number(format, 0, 3), Alto = Number(format, 3, 3) },
            _ => element,
        };
    }

    /// <summary>Como el legacy: textos con 24 caracteres, campos con dos letras y marcos con ancho y alto.</summary>
    private static string ToFormat(ElementoInforme e)
    {
        return e.Tipo switch
        {
            "I" or "F" => e.Escala.ToString(CultureInfo.InvariantCulture),
            "T" or "D" => WriteFont(e.Letra) + Flag(e.Letra.Centrado) + Flag(e.Letra.Subrayado),
            "R" => WriteFont(e.Letra) + Flag(e.Letra.Subrayado) + "|" + WriteFont(e.LetraValor)
                + Flag(e.LetraValor.Subrayado) + e.Separacion.ToString("00", CultureInfo.InvariantCulture)
                + (e.MaxCaracteres == 0 ? string.Empty : e.MaxCaracteres.ToString("00", CultureInfo.InvariantCulture)),
            "L" => string.Create(CultureInfo.InvariantCulture, $"{e.Ancho:000}{e.Alto:000}"),
            _ => string.Empty,
        };

        static string Flag(bool value) => value ? "1" : "0";
    }

    private static string WriteFont(EstiloTexto font)
    {
        return font.Estilo.PadRight(10)[..10] + font.Fuente.PadRight(10)[..10]
            + font.Tamano.ToString("00", CultureInfo.InvariantCulture);
    }

    private static EstiloTexto ReadFont(string format, int start)
    {
        return new EstiloTexto
        {
            Estilo = Text(format, start, 10),
            Fuente = Text(format, start + 10, 10),
            Tamano = Number(format, start + 20, 2),
        };
    }

    private static string Text(string value, int start, int length)
    {
        return start < value.Length ? value.Substring(start, Math.Min(length, value.Length - start)).Trim() : string.Empty;
    }

    private static int Number(string value, int start, int length)
    {
        return int.TryParse(Text(value, start, length), NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? n : 0;
    }

    private sealed class ElementRow
    {
        public int Elemento { get; set; }

        public string Tipo { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;

        public int Numero { get; set; }

        public int PosicionX { get; set; }

        public int PosicionY { get; set; }

        public int AjusteX { get; set; }

        public int AjusteY { get; set; }

        public int Habilitado { get; set; }

        public string Contenido { get; set; } = string.Empty;

        public string Formato { get; set; } = string.Empty;

        public string Ubicacion { get; set; } = string.Empty;
    }
}
