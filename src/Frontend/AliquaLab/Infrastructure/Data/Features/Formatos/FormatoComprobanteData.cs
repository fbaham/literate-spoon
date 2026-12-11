using System.Data;
using System.Data.Common;
using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Formatos.Dtos;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Formatos;

/// <summary>
/// Comprobantes sobre <c>labocenter</c>, con SQL parametrizado. La columna <c>formato</c> de <c>elementosinfL</c> es
/// una cadena de ancho fijo distinta según el tipo de elemento.
/// </summary>
public sealed class FormatoComprobanteData : IFormatoComprobanteData
{
    private const string Elements = "seccion = N'R' AND conjunto = @format";

    private readonly IDbConnectionFactory _connectionFactory;

    public FormatoComprobanteData(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<OrigenesHoja> GetSourcesAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = (await connection.QueryAsync<(int Listado, int Numero, string Nombre)>(new CommandDefinition(
            """
            SELECT CAST(listado AS int), CAST(numero AS int), ISNULL(nombre, '') FROM [dbo].[elementosdefL]
            WHERE listado IN (10, 11, 12) AND numero IS NOT NULL ORDER BY nombre
            """,
            cancellationToken: cancellationToken))).AsList();

        return new OrigenesHoja(Of(kind => kind == 10), Of(kind => kind != 10));

        List<OrigenCampo> Of(Func<int, bool> matches) =>
            rows.Where(r => matches(r.Listado)).Select(r => new OrigenCampo(r.Numero, r.Nombre)).ToList();
    }

    public async Task<IReadOnlyList<ElementoComprobante>> GetElementsAsync(
        int format, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<ElementRow>(new CommandDefinition(
            $"""
            SELECT CAST(ISNULL(elemento, 0) AS int) AS Elemento, ISNULL(tipo, '') AS Tipo, ISNULL(nombre, '') AS Nombre,
                CAST(ISNULL(numero, 0) AS int) AS Numero, CAST(ISNULL(posicionx, 0) AS int) AS PosicionX,
                CAST(ISNULL(posiciony, 0) AS int) AS PosicionY, CAST(ISNULL(ajustex, 0) AS int) AS AjusteX,
                CAST(ISNULL(ajustey, 0) AS int) AS AjusteY, CAST(ISNULL(habilitado, 0) AS int) AS Habilitado,
                ISNULL(contenido, '') AS Contenido, ISNULL(formato, '') AS Formato, ISNULL(ubicacion, '') AS Ubicacion,
                CAST(ISNULL(lineas, 0) AS int) AS Lineas
            FROM [dbo].[elementosinfL]
            WHERE {Elements}
            ORDER BY elemento
            """,
            new { format },
            cancellationToken: cancellationToken));

        return rows.Select(ToElement).ToList();
    }

    public async Task<string?> GetSettingsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<string?>(new CommandDefinition(
            "SELECT TOP (1) ISNULL(recibo1, '') FROM [dbo].[parametrosgloL]",
            cancellationToken: cancellationToken));
    }

    public async Task<byte[]?> FindImageAsync(long id, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<byte[]?>(new CommandDefinition(
            "SELECT TOP (1) CAST(imagen AS varbinary(max)) FROM [dbo].[imagenesL] WHERE id = @id",
            new { id },
            cancellationToken: cancellationToken));
    }

    public async Task SaveAsync(
        int format, IReadOnlyList<ElementoComprobante> elements, string? settings, int? imageElement, byte[]? image,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var logo = image is null ? null : await SaveLogoAsync(connection, transaction, image, cancellationToken);

        foreach (var element in elements)
        {
            // Solo las columnas propias de cada tipo; el resto queda como está.
            var columns = element.Tipo switch
            {
                "I" => ", formato = @Formato, contenido = @Contenido, ubicacion = @Ubicacion",
                "T" => ", formato = @Formato, contenido = @Contenido",
                "R" => ", formato = @Formato, contenido = @Contenido, numero = @Numero",
                "D" => ", formato = @Formato, contenido = @Contenido, numero = @Numero, lineas = @Lineas",
                "L" => ", formato = @Formato",
                _ => string.Empty,
            };

            var updated = await connection.ExecuteAsync(new CommandDefinition(
                $"""
                UPDATE [dbo].[elementosinfL]
                SET posicionx = @PosicionX, posiciony = @PosicionY, ajustex = @AjusteX, ajustey = @AjusteY,
                    habilitado = @Habilitado{columns}
                WHERE {Elements} AND elemento = @Elemento
                """,
                new
                {
                    format,
                    element.Elemento,
                    element.Numero,
                    element.PosicionX,
                    element.PosicionY,
                    element.AjusteX,
                    element.AjusteY,
                    element.Habilitado,
                    element.Contenido,
                    element.Lineas,
                    Ubicacion = logo is not null && element.Elemento == imageElement ? logo : element.Ubicacion,
                    Formato = ToFormat(element),
                },
                transaction,
                cancellationToken: cancellationToken));

            if (updated == 0)
            {
                throw new NotFoundException($"El elemento {element.Elemento} ya no existe en el formato.");
            }
        }

        if (settings is not null
            && await connection.ExecuteAsync(new CommandDefinition(
                "UPDATE [dbo].[parametrosgloL] SET recibo1 = @settings",
                new { settings },
                transaction,
                cancellationToken: cancellationToken)) == 0)
        {
            throw new NotFoundException("No hay parámetros generales.");
        }

        await transaction.CommitAsync(cancellationToken);
    }

    /// <summary>
    /// Los comprobantes se imprimen con la única imagen <c>tipo = 'recibo'</c>: si existe se reemplaza su contenido;
    /// si no, se crea con el correlativo <c>'I'</c>. Devuelve el valor para <c>ubicacion</c>.
    /// </summary>
    private static async Task<string> SaveLogoAsync(
        DbConnection connection, DbTransaction transaction, byte[] image, CancellationToken cancellationToken)
    {
        var parameters = new DynamicParameters();
        parameters.Add("image", image, DbType.Binary, size: -1);

        var existing = await connection.QueryFirstOrDefaultAsync<long?>(new CommandDefinition(
            """
            SELECT TOP (1) id FROM [dbo].[imagenesL] WITH (UPDLOCK, HOLDLOCK)
            WHERE tipo = N'recibo' AND id IS NOT NULL ORDER BY id DESC
            """,
            transaction: transaction,
            cancellationToken: cancellationToken));

        if (existing is { } stored)
        {
            parameters.Add("id", stored);
            await connection.ExecuteAsync(new CommandDefinition(
                "UPDATE [dbo].[imagenesL] SET imagen = @image WHERE tipo = N'recibo' AND id = @id",
                parameters, transaction, cancellationToken: cancellationToken));

            return "#" + stored.ToString(CultureInfo.InvariantCulture);
        }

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

        parameters.Add("id", id);
        var counter = current is null
            ? "INSERT INTO [dbo].[correlativosL] (tipo, correlativo, dd, mm, aa, elemento) VALUES (N'I', @id, 0, 0, 0, N'');"
            : "UPDATE [dbo].[correlativosL] SET correlativo = @id WHERE tipo = N'I';";

        await connection.ExecuteAsync(new CommandDefinition(
            counter
            + "INSERT INTO [dbo].[imagenesL] (id, tipo, descripcion, imagen) VALUES (@id, N'recibo', N'recibo', @image);",
            parameters,
            transaction,
            cancellationToken: cancellationToken));

        return "#" + id.ToString(CultureInfo.InvariantCulture);
    }

    private static ElementoComprobante ToElement(ElementRow row)
    {
        var format = row.Formato;
        var element = new ElementoComprobante
        {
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
        };

        return element.Tipo switch
        {
            "I" => element with { Escala = Number(format, 0, 3), Ubicacion = row.Ubicacion },
            "T" => element with
            {
                Letra = ReadFont(format, 0) with
                {
                    Centrado = Number(format, 22, 1) == 1,
                    Subrayado = Number(format, 23, 1) == 1,
                },
            },
            "R" or "D" => element with
            {
                Letra = ReadFont(format, 0) with { Subrayado = Number(format, 22, 1) == 1 },
                LetraValor = ReadFont(format, 24) with { Subrayado = Number(format, 46, 1) == 1 },
                Separacion = Number(format, 47, 2, fallback: 10),
                UbicacionValor = Text(format, 49, 1),
                Lineas = element.Tipo == "D" ? row.Lineas : 0,
            },
            "L" => element with
            {
                Ancho = Number(format, 0, 3),
                Grosor = Text(format, 3, 3),
                Punteada = Text(format, 6, 1) == "P",
            },
            _ => element,
        };
    }

    /// <summary>
    /// Textos con 24 caracteres, datos con 50, líneas con ancho, grosor y <c>P</c> o <c>C</c>, y el logo con su
    /// porcentaje, como el legacy.
    /// </summary>
    private static string ToFormat(ElementoComprobante e)
    {
        return e.Tipo switch
        {
            "I" => e.Escala.ToString(CultureInfo.InvariantCulture),
            "T" => WriteFont(e.Letra) + Flag(e.Letra.Centrado) + Flag(e.Letra.Subrayado),
            "R" or "D" => WriteFont(e.Letra) + Flag(e.Letra.Subrayado) + "|" + WriteFont(e.LetraValor)
                + Flag(e.LetraValor.Subrayado) + e.Separacion.ToString("00", CultureInfo.InvariantCulture)
                + e.UbicacionValor,
            "L" => e.Ancho.ToString("000", CultureInfo.InvariantCulture) + (e.Grosor.Length == 0 ? "0.5" : e.Grosor)
                + (e.Punteada ? "P" : "C"),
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

    private static int Number(string value, int start, int length, int fallback = 0)
    {
        return int.TryParse(Text(value, start, length), NumberStyles.None, CultureInfo.InvariantCulture, out var n)
            ? n
            : fallback;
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

        public int Lineas { get; set; }
    }
}
