using AliquaLab.Application.Common.Interfaces;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Lookups;

/// <summary>
/// Consultas de maestros sobre <c>labocenter</c>. Los valores van siempre como parámetros; los nombres de tabla y
/// columna salen solo de las listas fijas de esta clase.
/// </summary>
/// <remarks>Los maestros no tienen claves únicas: si hay repetidos se toma la primera fila por código o valor.</remarks>
public sealed class LookupData : ILookupData
{
    // Los centros (elemento 1) tienen tabla propia; el resto comparte elementosdetL y se distingue por numero.
    private const int CenterNumber = 1;

    private static readonly CampoLookup[] ElementFields = [CampoLookup.Nombre, CampoLookup.Compacto, CampoLookup.Sigla];

    private readonly IDbConnectionFactory _connectionFactory;

    public LookupData(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public Task<string?> FindElementValueAsync(
        int number, string code, CampoLookup field, CancellationToken cancellationToken = default)
    {
        var source = ElementSource(number);
        var column = source.Column(field);

        return FindTextAsync(
            $"SELECT TOP (1) {column} FROM {source.Table} WHERE codigo = @key{source.Filter} ORDER BY {column}",
            new { key = code, number },
            cancellationToken);
    }

    public Task<string?> FindElementCodeAsync(
        int number, string value, CampoLookup field, CancellationToken cancellationToken = default)
    {
        var source = ElementSource(number);

        return FindTextAsync(
            $"SELECT TOP (1) codigo FROM {source.Table} WHERE {source.Column(field)} = @key{source.Filter} ORDER BY codigo",
            new { key = value, number },
            cancellationToken);
    }

    public Task<string?> FindCatalogValueAsync(
        Catalogo catalog, string code, CampoLookup field, CancellationToken cancellationToken = default)
    {
        if (ElementNumberOf(catalog) is { } number)
        {
            return FindElementValueAsync(number, code, field, cancellationToken);
        }

        var source = TableSource(catalog);
        var column = source.Column(field);

        // Como el legacy, el nombre de un grupo o subgrupo se busca solo por código, sin filtrar por tipo.
        return FindTextAsync(
            $"SELECT TOP (1) {column} FROM {source.Table} WHERE codigo = @key ORDER BY {column}",
            new { key = code },
            cancellationToken);
    }

    public Task<string?> FindCatalogCodeAsync(
        Catalogo catalog, string value, CampoLookup field, CancellationToken cancellationToken = default)
    {
        if (ElementNumberOf(catalog) is { } number)
        {
            return FindElementCodeAsync(number, value, field, cancellationToken);
        }

        var source = TableSource(catalog);

        return FindTextAsync(
            $"SELECT TOP (1) codigo FROM {source.Table} WHERE {source.Column(field)} = @key{source.Filter} ORDER BY codigo",
            new { key = value },
            cancellationToken);
    }

    public Task<string?> FindElementLabelAsync(int number, CancellationToken cancellationToken = default)
    {
        return FindTextAsync(
            "SELECT TOP (1) nombre FROM [dbo].[elementosdefL] WHERE numero = @number ORDER BY nombre",
            new { number },
            cancellationToken);
    }

    public Task<string?> FindUserNameAsync(string code, CancellationToken cancellationToken = default)
    {
        return FindTextAsync(
            "SELECT TOP (1) nombre FROM [dbo].[usuariosL] WHERE codigo = @code ORDER BY nombre",
            new { code },
            cancellationToken);
    }

    public Task<string?> FindUserCodeAsync(string name, CancellationToken cancellationToken = default)
    {
        return FindTextAsync(
            "SELECT TOP (1) codigo FROM [dbo].[usuariosL] WHERE nombre = @name ORDER BY codigo",
            new { name },
            cancellationToken);
    }

    public Task<string?> FindPatientNameAsync(string id, CancellationToken cancellationToken = default)
    {
        return FindTextAsync(
            "SELECT TOP (1) nombre FROM [dbo].[pacientesL] WHERE id = @id ORDER BY nombre",
            new { id },
            cancellationToken);
    }

    public async Task<long?> FindOrderNumberAsync(
        CorrelativoOrden number, long unico, CancellationToken cancellationToken = default)
    {
        var column = number switch
        {
            CorrelativoOrden.Diario => "diario",
            CorrelativoOrden.Mensual => "mensual",
            CorrelativoOrden.Anual => "anual",
            CorrelativoOrden.Unico => "unico",
            CorrelativoOrden.GDiario => "gdiario",
            CorrelativoOrden.GMensual => "gmensual",
            CorrelativoOrden.GAnual => "ganual",
            CorrelativoOrden.GUnico => "gunico",
            _ => throw new ArgumentOutOfRangeException(nameof(number), number, "El correlativo no existe."),
        };

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<long?>(new CommandDefinition(
            $"SELECT TOP (1) {column} FROM [dbo].[ordenesL] WHERE unico = @unico",
            new { unico },
            cancellationToken: cancellationToken));
    }

    /// <summary>Número en <c>elementosdetL</c> de los catálogos que son elementos; <c>null</c> para los demás.</summary>
    private static int? ElementNumberOf(Catalogo catalog)
    {
        return catalog switch
        {
            Catalogo.Elemento16 => 16,
            Catalogo.Muestra => 17,
            Catalogo.Bacteria => 20,
            Catalogo.Prestador => 21,
            Catalogo.Forma => 22,
            Catalogo.GrupoEtario => 45,
            _ => null,
        };
    }

    private static Source ElementSource(int number)
    {
        return number == CenterNumber
            ? new Source("[dbo].[elementos1L]", string.Empty, ElementFields)
            : new Source("[dbo].[elementosdetL]", " AND numero = @number", ElementFields);
    }

    private static Source TableSource(Catalogo catalog)
    {
        return catalog switch
        {
            Catalogo.Examen => new Source("[dbo].[examenesdefL]", string.Empty, ElementFields),
            Catalogo.GrupoExamen => new Source("[dbo].[examenesgruL]", " AND tipo = N'G'", [CampoLookup.Nombre]),
            Catalogo.SubGrupoExamen => new Source("[dbo].[examenesgruL]", " AND tipo = N'SG'", [CampoLookup.Nombre]),
            Catalogo.Condicion => new Source("[dbo].[condicionesL]", string.Empty, [CampoLookup.Descripcion]),
            _ => throw new ArgumentOutOfRangeException(nameof(catalog), catalog, "El catálogo no existe."),
        };
    }

    private async Task<string?> FindTextAsync(string sql, object parameters, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = (await connection.QueryAsync<string?>(
            new CommandDefinition(sql, parameters, cancellationToken: cancellationToken))).AsList();

        // Distingue "no hay fila" (null) de "la fila tiene la columna nula" (vacío).
        return rows.Count == 0 ? null : rows[0] ?? string.Empty;
    }

    /// <summary>Tabla de un maestro, condición adicional y campos que tiene.</summary>
    private sealed record Source(string Table, string Filter, IReadOnlyList<CampoLookup> Fields)
    {
        public string Column(CampoLookup field)
        {
            if (!Fields.Contains(field))
            {
                throw new ArgumentException($"La tabla {Table} no tiene el campo {field}.", nameof(field));
            }

            return field switch
            {
                CampoLookup.Nombre => "nombre",
                CampoLookup.Compacto => "compacto",
                CampoLookup.Sigla => "sigla",
                CampoLookup.Descripcion => "descripcion",
                _ => throw new ArgumentOutOfRangeException(nameof(field), field, "El campo no existe."),
            };
        }
    }
}
