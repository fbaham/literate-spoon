using System.Data;
using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Formatos.Dtos;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Formatos;

/// <summary>
/// Hojas de trabajo y listado sobre <c>labocenter</c>, con SQL parametrizado. La columna <c>formato</c> de
/// <c>elementosinfL</c> es una cadena de ancho fijo distinta según el tipo de elemento.
/// </summary>
public sealed class FormatoHojaData : IFormatoHojaData
{
    private readonly IDbConnectionFactory _connectionFactory;

    public FormatoHojaData(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<OrigenesHoja> GetSourcesAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = (await connection.QueryAsync<(int Listado, int Numero, string Nombre)>(new CommandDefinition(
            """
            SELECT CAST(listado AS int), CAST(numero AS int), ISNULL(nombre, '') FROM [dbo].[elementosdefL]
            WHERE listado IN (10, 11) AND numero IS NOT NULL ORDER BY nombre
            """,
            cancellationToken: cancellationToken))).AsList();

        return new OrigenesHoja(Of(10), Of(11));

        List<OrigenCampo> Of(int kind) =>
            rows.Where(r => r.Listado == kind).Select(r => new OrigenCampo(r.Numero, r.Nombre)).ToList();
    }

    public async Task<IReadOnlyList<ElementoHoja>> GetElementsAsync(
        HojaImpresa sheet, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<ElementRow>(new CommandDefinition(
            $"""
            SELECT CAST(ISNULL(elemento, 0) AS int) AS Elemento, ISNULL(tipo, '') AS Tipo, ISNULL(nombre, '') AS Nombre,
                CAST(ISNULL(numero, 0) AS int) AS Numero, CAST(ISNULL(posicionx, 0) AS int) AS PosicionX,
                CAST(ISNULL(posiciony, 0) AS int) AS PosicionY, CAST(ISNULL(ajustex, 0) AS int) AS AjusteX,
                CAST(ISNULL(ajustey, 0) AS int) AS AjusteY, CAST(ISNULL(habilitado, 0) AS int) AS Habilitado,
                ISNULL(contenido, '') AS Contenido, ISNULL(formato, '') AS Formato
            FROM [dbo].[elementosinfL]
            WHERE {Filter(sheet)}
            ORDER BY elemento
            """,
            cancellationToken: cancellationToken));

        return rows.Select(ToElement).ToList();
    }

    public async Task<string?> GetSettingsAsync(HojaImpresa sheet, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<string?>(new CommandDefinition(
            $"SELECT TOP (1) ISNULL({SettingsColumn(sheet)}, '') FROM [dbo].[parametrosgloL]",
            cancellationToken: cancellationToken));
    }

    public async Task SaveAsync(
        HojaImpresa sheet, IReadOnlyList<ElementoHoja> elements, string? settings,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        foreach (var element in elements)
        {
            // Solo las columnas propias de cada tipo; el resto queda como está.
            var columns = element.Tipo switch
            {
                "T" => ", formato = @Formato, contenido = @Contenido",
                "R" or "D" => ", formato = @Formato, contenido = @Contenido, numero = @Numero",
                "L" => ", formato = @Formato",
                _ => string.Empty,
            };

            var updated = await connection.ExecuteAsync(new CommandDefinition(
                $"""
                UPDATE [dbo].[elementosinfL]
                SET posicionx = @PosicionX, posiciony = @PosicionY, ajustex = @AjusteX, ajustey = @AjusteY,
                    habilitado = @Habilitado{columns}
                WHERE {Filter(sheet)} AND elemento = @Elemento
                """,
                new
                {
                    element.Elemento,
                    element.Numero,
                    element.PosicionX,
                    element.PosicionY,
                    element.AjusteX,
                    element.AjusteY,
                    element.Habilitado,
                    element.Contenido,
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
                $"UPDATE [dbo].[parametrosgloL] SET {SettingsColumn(sheet)} = @settings",
                new { settings },
                transaction,
                cancellationToken: cancellationToken)) == 0)
        {
            throw new NotFoundException("No hay parámetros generales.");
        }

        await transaction.CommitAsync(cancellationToken);
    }

    // Como el legacy, el listado no distingue conjunto.
    private static string Filter(HojaImpresa sheet)
    {
        return sheet switch
        {
            HojaImpresa.PlanillaFormato1 => "seccion = N'H' AND conjunto = 1",
            HojaImpresa.PlanillaFormato2 => "seccion = N'H' AND conjunto = 0",
            HojaImpresa.Listado => "seccion = N'L'",
            _ => throw new ArgumentOutOfRangeException(nameof(sheet)),
        };
    }

    private static string SettingsColumn(HojaImpresa sheet)
    {
        return sheet switch
        {
            HojaImpresa.PlanillaFormato1 => "hoja1",
            HojaImpresa.PlanillaFormato2 => "hoja2",
            HojaImpresa.Listado => "listado1",
            _ => throw new ArgumentOutOfRangeException(nameof(sheet)),
        };
    }

    private static ElementoHoja ToElement(ElementRow row)
    {
        var format = row.Formato;
        var element = new ElementoHoja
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
            },
            "L" => element with
            {
                TipoLinea = Text(format, 0, 8),
                Ancho = Number(format, 8, 3),
                Alto = Number(format, 11, 3),
            },
            _ => element,
        };
    }

    /// <summary>Textos con 24 caracteres, datos con 50 y líneas con 14, como el legacy.</summary>
    private static string ToFormat(ElementoHoja e)
    {
        return e.Tipo switch
        {
            "T" => WriteFont(e.Letra) + Flag(e.Letra.Centrado) + Flag(e.Letra.Subrayado),
            "R" or "D" => WriteFont(e.Letra) + Flag(e.Letra.Subrayado) + "|" + WriteFont(e.LetraValor)
                + Flag(e.LetraValor.Subrayado) + e.Separacion.ToString("00", CultureInfo.InvariantCulture)
                + e.UbicacionValor,
            "L" => e.TipoLinea.PadRight(8)[..8] + string.Create(CultureInfo.InvariantCulture, $"{e.Ancho:000}{e.Alto:000}"),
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
    }
}
