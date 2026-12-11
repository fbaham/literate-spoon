using System.Data;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Prestaciones.Dtos;
using AliquaLab.Domain.Entities;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Prestaciones;

/// <summary>Precios sobre <c>listasL</c>, <c>examenescosL</c> y <c>relacionesL</c>, que no tienen claves.</summary>
public sealed partial class PrestacionData
{
    private const string ListNotFound = "No se encontró la lista de precios.";
    private const string RelationNotFound = "No se encontró el registro. Actualice la pantalla.";

    public async Task<IReadOnlyList<ListaPrecios>> ListPriceListsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<ListaPrecios>(new CommandDefinition(
            """
            SELECT CAST(numero AS int) AS Numero,
                RTRIM(ISNULL(nombre, '')) AS Nombre,
                CAST(ISNULL(dependencia, 0) AS int) AS Dependencia,
                RTRIM(ISNULL(primario, '')) AS Primario,
                RTRIM(ISNULL(secundario, '')) AS Secundario,
                CAST(CASE WHEN decenas = 1 THEN 1 ELSE 0 END AS bit) AS Decenas,
                CAST(CASE WHEN [dual] = 1 THEN 1 ELSE 0 END AS bit) AS Dual
            FROM [dbo].[listasL]
            WHERE numero IS NOT NULL
            ORDER BY numero
            """,
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task CreatePriceListAsync(ListaPrecios list, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var existing = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            "SELECT COUNT(*) FROM [dbo].[listasL] WITH (UPDLOCK, HOLDLOCK) WHERE numero = @Numero",
            list,
            transaction,
            cancellationToken: cancellationToken));

        if (existing > 0)
        {
            throw new ConflictException("Ese número de lista ya está asignado.");
        }

        await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO [dbo].[listasL] (numero, nombre, dependencia, primario, secundario, decenas, [dual])
            VALUES (@Numero, @Nombre, @Dependencia, @Primario, @Secundario, @Decenas, @Dual)
            """,
            list,
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task UpdatePriceListAsync(ListaPrecios list, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            """
            UPDATE [dbo].[listasL] SET nombre = @Nombre, dependencia = @Dependencia, primario = @Primario,
                secundario = @Secundario, decenas = @Decenas, [dual] = @Dual
            WHERE numero = @Numero
            """,
            list,
            transaction,
            cancellationToken: cancellationToken));

        EnsureSingleRow(affected, ListNotFound);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task DeletePriceListAsync(int number, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var uses = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            """
            SELECT
                (SELECT COUNT(*) FROM [dbo].[listasL] WITH (UPDLOCK, HOLDLOCK)
                    WHERE dependencia = @number AND numero <> @number)
                + (SELECT COUNT(*) FROM [dbo].[relacionesL] WITH (UPDLOCK, HOLDLOCK)
                    WHERE tipo = 'R' AND lista = @number)
            """,
            new { number },
            transaction,
            cancellationToken: cancellationToken));

        if (uses > 0)
        {
            throw new ConflictException(
                "La lista está en uso: otra lista depende de ella o hay relaciones que la asignan.");
        }

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM [dbo].[listasL] WHERE numero = @number",
            new { number },
            transaction,
            cancellationToken: cancellationToken));

        EnsureSingleRow(affected, ListNotFound);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ExamenConPrecio>> ListPricedExamsAsync(
        CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(string Codigo, string Nombre, string Compacto, string Generico, bool Valorizado)>(
            new CommandDefinition(
                """
                SELECT codigo, RTRIM(ISNULL(nombre, '')), RTRIM(ISNULL(compacto, '')), RTRIM(ISNULL(generico, '')),
                    CAST(CASE WHEN valorizado = 1 THEN 1 ELSE 0 END AS bit)
                FROM [dbo].[examenesdefL]
                WHERE valorizado = 1 OR tipo = 'I'
                ORDER BY nombre, codigo
                """,
                cancellationToken: cancellationToken));

        // La tabla no tiene claves: un código repetido se muestra una vez.
        return rows
            .DistinctBy(r => r.Codigo, StringComparer.OrdinalIgnoreCase)
            .Select(r => new ExamenConPrecio(r.Codigo, r.Nombre, r.Compacto, r.Generico, r.Valorizado))
            .ToList();
    }

    public async Task<IReadOnlyList<PrecioFila>> ListPricesAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<(string Codigo, int Lista, long Valor)>(new CommandDefinition(
            """
            SELECT codigo, CAST(lista AS int), valor
            FROM [dbo].[examenescosL]
            WHERE codigo IS NOT NULL AND lista IS NOT NULL AND valor IS NOT NULL
            """,
            cancellationToken: cancellationToken));

        return rows.Select(r => new PrecioFila(r.Codigo, r.Lista, r.Valor)).ToList();
    }

    public async Task SavePricesAsync(
        IReadOnlyList<PrecioCambio> changes, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        foreach (var change in changes)
        {
            var sql = change.Valor is null
                ? "DELETE FROM [dbo].[examenescosL] WHERE codigo = @Codigo AND lista = @Lista"
                : """
                  UPDATE [dbo].[examenescosL] WITH (UPDLOCK, HOLDLOCK) SET valor = @Valor
                  WHERE codigo = @Codigo AND lista = @Lista;
                  IF @@ROWCOUNT = 0
                      INSERT INTO [dbo].[examenescosL] (codigo, lista, valor) VALUES (@Codigo, @Lista, @Valor);
                  """;

            await connection.ExecuteAsync(new CommandDefinition(
                sql, change, transaction, cancellationToken: cancellationToken));
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CondicionPreciosDto>> ListPriceConditionsAsync(
        CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var elements = await connection.QueryAsync<(int Numero, string Nombre)>(new CommandDefinition(
            """
            SELECT CAST(numero AS int), RTRIM(ISNULL(nombre, ''))
            FROM [dbo].[elementosdefL]
            WHERE costo = 1 AND numero IS NOT NULL
            ORDER BY numero
            """,
            cancellationToken: cancellationToken));

        var conditions = new List<CondicionPreciosDto>();

        foreach (var element in elements.DistinctBy(e => e.Numero))
        {
            // El elemento 1 (centros) vive en su propia tabla.
            var sql = element.Numero == 1
                ? "SELECT ISNULL(codigo, '') AS Codigo, RTRIM(ISNULL(nombre, '')) AS Nombre FROM [dbo].[elementos1L] ORDER BY nombre"
                : """
                  SELECT ISNULL(codigo, '') AS Codigo, RTRIM(ISNULL(nombre, '')) AS Nombre
                  FROM [dbo].[elementosdetL] WHERE numero = @Numero ORDER BY nombre
                  """;

            var values = await connection.QueryAsync<OpcionDto>(new CommandDefinition(
                sql, new { element.Numero }, cancellationToken: cancellationToken));

            conditions.Add(new CondicionPreciosDto(element.Numero, element.Nombre, values.AsList()));
        }

        return conditions;
    }

    public async Task<IReadOnlyList<RelacionFila>> ListRelationsAsync(
        string type, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync<RelacionFila>(new CommandDefinition(
            """
            SELECT ISNULL(indice, 0) AS Indice, tipo AS Tipo,
                CAST(ISNULL(condicion1, 0) AS int) AS Condicion1, ISNULL(valor1, '') AS Valor1,
                CAST(ISNULL(condicion2, 0) AS int) AS Condicion2, ISNULL(valor2, '') AS Valor2,
                CAST(ISNULL(condicion3, 0) AS int) AS Condicion3, ISNULL(valor3, '') AS Valor3,
                CAST(ISNULL(lista, 0) AS int) AS Lista, costo1 AS Costo1, costo2 AS Costo2
            FROM [dbo].[relacionesL]
            WHERE tipo = @type
            ORDER BY indice
            """,
            new { type },
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task CreateRelationAsync(RelacionFila relation, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        // El índice es común a relaciones y descuentos; el bloqueo evita repartir dos veces el mismo.
        var next = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            "SELECT ISNULL(MAX(indice), 0) + 1 FROM [dbo].[relacionesL] WITH (TABLOCKX, HOLDLOCK)",
            transaction: transaction,
            cancellationToken: cancellationToken));

        await connection.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO [dbo].[relacionesL]
                (indice, condicion1, valor1, condicion2, valor2, condicion3, valor3, lista, costo1, costo2, tipo)
            VALUES (@Indice, @Condicion1, @Valor1, @Condicion2, @Valor2, @Condicion3, @Valor3, @Lista, @Costo1,
                @Costo2, @Tipo)
            """,
            relation with { Indice = next },
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
    }

    public Task UpdateRelationAsync(RelacionFila relation, CancellationToken cancellationToken = default)
    {
        return ChangeOneRelationAsync(
            """
            UPDATE [dbo].[relacionesL] SET condicion1 = @Condicion1, valor1 = @Valor1, condicion2 = @Condicion2,
                valor2 = @Valor2, condicion3 = @Condicion3, valor3 = @Valor3, lista = @Lista, costo1 = @Costo1,
                costo2 = @Costo2
            WHERE indice = @Indice AND tipo = @Tipo
            """,
            relation,
            cancellationToken);
    }

    public Task DeleteRelationAsync(int index, string type, CancellationToken cancellationToken = default)
    {
        return ChangeOneRelationAsync(
            "DELETE FROM [dbo].[relacionesL] WHERE indice = @Indice AND tipo = @Tipo",
            new { Indice = index, Tipo = type },
            cancellationToken);
    }

    private async Task ChangeOneRelationAsync(string sql, object parameters, CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            sql, parameters, transaction, cancellationToken: cancellationToken));

        EnsureSingleRow(affected, RelationNotFound);
        await transaction.CommitAsync(cancellationToken);
    }

    /// <summary>Si no es exactamente una fila, la transacción se descarta sin confirmar.</summary>
    private static void EnsureSingleRow(int affected, string notFound)
    {
        if (affected == 0)
        {
            throw new NotFoundException(notFound);
        }

        if (affected > 1)
        {
            throw new ConflictException(
                "El registro está repetido en la base de datos; no se modificó. Pida a soporte que lo corrija.");
        }
    }
}
