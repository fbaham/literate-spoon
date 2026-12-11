using System.Data.Common;
using System.Globalization;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Intercambios.Dtos;
using AliquaLab.Infrastructure.Data.Legacy;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Intercambios;

/// <summary>Definiciones para los archivos <c>.lab</c> y altas desde planillas, con SQL parametrizado.</summary>
public sealed class IntercambioData : IIntercambioData
{
    private static readonly string[] ExamColumns =
    [
        "codigo", "nombre", "sigla", "compacto", "generico", "seccion", "subseccion", "categoria", "adjunto",
        "informe", "asociado1", "asociado2", "muestra", "habilitado", "derivado", "valorizado", "restringido",
        "desglosable", "comunicable", "entrega", "plazo", "aviso", "costoadj", "parametros", "elementos", "columnas",
        "tipo", "prioridad", "repetible", "externalizable", "controlable", "recepcionable", "desvalidable", "factor",
        "replicas",
    ];

    private static readonly string[] ExamDetailColumns =
    [
        "codigo", "elemento", "tipo", "posicionx", "posiciony", "ingresox", "ingresoy", "pertenencia", "texto1",
        "texto2", "texto3", "numero1", "numero2", "numero3", "numero4", "linea", "txt1", "txt2", "txt3", "txt4",
        "num1", "num2", "texto4", "texto5", "texto6", "texto7", "num3", "num4", "col", "ajustex", "ajustey",
        .. Enumerable.Range(1, 50).Select(n => "predef" + n.ToString(CultureInfo.InvariantCulture)),
    ];

    private static readonly string[] CostColumns = ["codigo", "lista", "valor"];

    private static readonly string[] ProfileColumns =
    [
        "codigo", "nombre", "habilitado",
        .. Enumerable.Range(1, 50).Select(n => "codigo" + n.ToString(CultureInfo.InvariantCulture)),
    ];

    private static readonly string[] ElementColumns =
        ["numero", "codigo", "nombre", "sigla", "compacto", "inicial", "cupo", "formato"];

    private static readonly string[] LabelColumns =
    [
        "conjunto", "elemento", "numero", "nombre", "posicionx", "posiciony", "seccion", "tipo", "habilitado",
        "formato", "ajustex", "ajustey", "contenido", "ubicacion",
    ];

    // Formato básico que el legacy crea para una prestación importada: un resultado numérico con sus subtítulos.
    private static readonly LayoutItem[] BasicLayout =
    [
        new("Prestación", 1, 2, 1, "", "", 0, 0, "normal    Verdana   1000"),
        new("Resultado", 4, 2, 0, "Numérico", "", 1, 2, "normal    Verdana   1000"),
        new("Unidad", 6, 2, 0, "", "", 0, 0, "normal    Verdana   0900"),
        new("Valor de Referencia", 7, 2, 0, "", "", 0, 0, "normal    Verdana   1000"),
        new("Método", 9, 2, 0, "", "", 0, 0, "normal    Verdana   0900"),
        new("Literal", 1, 1, 0, "SubTítulo", "Parámetro", 0, 0, "cursiva   Verdana   0900"),
        new("Literal", 4, 1, 0, "SubTítulo", "Resultado", 0, 0, "cursiva   Verdana   0900"),
        new("Literal", 6, 1, 0, "SubTítulo", "Unidad", 0, 0, "cursiva   Verdana   0900"),
        new("Literal", 7, 1, 0, "SubTítulo", "Valor de Referencia", 0, 0, "cursiva   Verdana   0900"),
        new("Literal", 9, 1, 0, "SubTítulo", "Método", 0, 0, "cursiva   Verdana   0900"),
    ];

    private readonly IDbConnectionFactory _connectionFactory;
    private readonly LegacySchemaCatalog _catalog;

    public IntercambioData(IDbConnectionFactory connectionFactory, LegacySchemaCatalog catalog)
    {
        _connectionFactory = connectionFactory;
        _catalog = catalog;
    }

    public async Task<IReadOnlyList<ArchivoDefiniciones>> ReadAsync(
        CategoriaExportacion category, CancellationToken cancellationToken = default)
    {
        Task<ArchivoDefiniciones> Read(string name, string table, string[] columns, string filter, string order) =>
            ReadFileAsync(name, table, columns, filter, order, cancellationToken);

        Task<ArchivoDefiniciones> Elements(string name, string filter) =>
            Read(name, "elementosdetL", ElementColumns, filter, "numero, codigo");

        // Los nombres de tabla, filtros y órdenes son literales de este método.
        return category switch
        {
            CategoriaExportacion.Prestaciones =>
            [
                await Read("examenesdef.lab", "examenesdefL", ExamColumns, "1 = 1", "codigo"),
                await Read("examenesdet.lab", "examenesdetL", ExamDetailColumns, "1 = 1", "codigo, elemento"),
                await Read("examenescos.lab", "examenescosL", CostColumns, "1 = 1", "codigo, lista"),
                await Read("examenesgru.lab", "examenesgruL", ProfileColumns, "1 = 1", "codigo"),
            ],
            // Los centros están en su propia tabla.
            CategoriaExportacion.Centros =>
                [await Read("elementosdet1.lab", "elementos1L", ElementColumns, "1 = 1", "codigo")],
            CategoriaExportacion.Elementos2y3 => [await Elements("elementosdet2.lab", "numero IN (2, 3)")],
            CategoriaExportacion.Elemento4 => [await Elements("elementosdet4.lab", "numero = 4")],
            CategoriaExportacion.ElementosAdicionales =>
                [await Elements("elementosdet5.lab", "numero IN (5, 6, 7, 8, 9, 10, 16)")],
            CategoriaExportacion.FormatosEtiqueta =>
            [
                await Read(
                    "elementosinf14.lab", "elementosinfL", LabelColumns, "seccion = N'B'", "conjunto, elemento, numero"),
            ],
            _ => throw new ArgumentOutOfRangeException(nameof(category)),
        };
    }

    public async Task<bool> CreateExamAsync(string code, string name, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await LockAsync(connection, transaction, cancellationToken);

        var exists = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            """
            SELECT (SELECT COUNT(*) FROM [dbo].[examenesdefL] WHERE codigo = @code)
                + (SELECT COUNT(*) FROM [dbo].[examenesdetL] WHERE codigo = @code)
            """,
            new { code },
            transaction,
            cancellationToken: cancellationToken));

        if (exists > 0)
        {
            return false;
        }

        // La sección son los dígitos 3 y 4 del código.
        var section = int.Parse(code.AsSpan(2, 2), NumberStyles.None, CultureInfo.InvariantCulture)
            .ToString(CultureInfo.InvariantCulture);

        await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO [dbo].[examenesdefL] (codigo, nombre, sigla, compacto, generico, seccion, subseccion, categoria,
                adjunto, informe, asociado1, asociado2, muestra, habilitado, derivado, valorizado, restringido,
                desglosable, comunicable, entrega, costoadj, plazo, aviso, parametros, elementos, tipo, prioridad,
                repetible, estadistica, restringidosel, restringidores, restringidoimp, restringidoest, restringidoweb,
                rango, integral, seleccion)
            VALUES (@code, @name, @acronym, @name, @code, @section, N'', N'', N'', 2, N'', N'', N'', 1, 0, 1, 0,
                0, 0, 0, 0, N'', 0, 1, 10, N'P', 0, 1, N'', 0, 0, 0, 0, 0, N'', 0, N'')
            """,
            new { code, name, section, acronym = name.Length > 5 ? name[..5] : name },
            transaction,
            cancellationToken: cancellationToken));

        // El primer elemento es el título: lleva el código y el nombre.
        var rows = BasicLayout.Select((item, i) => new
        {
            code,
            element = i + 1,
            type = item.Type,
            x = item.X,
            y = item.Y,
            input = item.Input,
            text1 = i == 0 ? code : item.Text1,
            text2 = i == 0 ? name : item.Text2,
            text3 = i == 0 ? name : string.Empty,
            n2 = item.Number2,
            n3 = item.Number3,
            font = item.Font,
        });

        await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO [dbo].[examenesdetL] (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy,
                pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, txt1, txt2, txt3, txt4, num1,
                num2, texto4)
            VALUES (@code, @element, @type, @x, @y, 1, @input, 1, @text1, @text2, @text3, 0, @n2, @n3, 1, N'', N'', N'',
                N'', N'', N'', @font)
            """,
            rows,
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);

        return true;
    }

    public async Task<bool> CreateElementAsync(
        int number, string code, string name, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await LockAsync(connection, transaction, cancellationToken);

        var inserted = await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO [dbo].[elementosdetL] (numero, codigo, nombre, sigla, compacto, habilitado, selecto)
            SELECT @number, @code, @name, N'', N'', 1, 0
            WHERE NOT EXISTS (SELECT 1 FROM [dbo].[elementosdetL] WHERE numero = @number AND codigo = @code)
            """,
            new { number, code, name },
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);

        return inserted > 0;
    }

    private static async Task LockAsync(
        DbConnection connection, DbTransaction transaction, CancellationToken cancellationToken)
    {
        await connection.ExecuteAsync(new CommandDefinition(
            """
            DECLARE @result int;
            EXEC @result = sp_getapplock @Resource = N'AliquaLab:intercambios', @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 15000;
            IF @result < 0 THROW 50000, 'No se pudo bloquear la importación.', 1;
            """,
            transaction: transaction,
            cancellationToken: cancellationToken));
    }

    private static string WithoutAccents(string text)
    {
        const string Accented = "áéíóúÁÉÍÓÚ";
        const string Plain = "aeiouAEIOU";

        return string.Create(text.Length, text, static (span, source) =>
        {
            for (var i = 0; i < source.Length; i++)
            {
                var index = Accented.IndexOf(source[i], StringComparison.Ordinal);
                span[i] = index < 0 ? source[i] : Plain[index];
            }
        });
    }

    /// <summary>
    /// Filas con los valores en el orden de <paramref name="columns"/>. Una columna que la base no tenga queda vacía,
    /// salvo <c>numero</c> de los centros, que vale 1.
    /// </summary>
    private async Task<ArchivoDefiniciones> ReadFileAsync(
        string name,
        string table,
        string[] columns,
        string filter,
        string order,
        CancellationToken cancellationToken)
    {
        var select = await _catalog.BuildSelectListAsync(table, columns, cancellationToken);
        var centers = table == "elementos1L";

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync(new CommandDefinition(
            $"SELECT {select} FROM [dbo].[{table}] WHERE {filter} ORDER BY {order}",
            cancellationToken: cancellationToken));

        var lines = rows.Cast<IDictionary<string, object?>>().Select(row =>
        {
            var values = new Dictionary<string, object?>(row, StringComparer.OrdinalIgnoreCase);

            return (IReadOnlyList<string>)columns.Select(column =>
            {
                if (centers && column == "numero")
                {
                    return "1";
                }

                var text = Convert.ToString(values.GetValueOrDefault(column), CultureInfo.InvariantCulture)
                    ?? string.Empty;

                // El legacy quita las tildes solo del nombre compacto de las prestaciones.
                return table == "examenesdefL" && column == "compacto" ? WithoutAccents(text) : text;
            }).ToList();
        });

        return new ArchivoDefiniciones(name, lines.ToList());
    }

    private sealed record LayoutItem(
        string Type, int X, int Y, int Input, string Text1, string Text2, int Number2, int Number3, string Font);
}
