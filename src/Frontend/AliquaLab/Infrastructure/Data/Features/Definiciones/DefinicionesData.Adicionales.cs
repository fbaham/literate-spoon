using System.Data;
using System.Data.Common;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Domain.Entities;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Definiciones;

/// <summary>
/// Configuración de los elementos 5 a 7, y cambio de código y fusión de los elementos que están en las órdenes.
/// </summary>
public sealed partial class DefinicionesData
{
    /// <summary>Texto con que el legacy marca la asociación con prestaciones.</summary>
    private const string ExamAssociation = "Prestación";

    public async Task<DefinicionAdicional?> FindAdditionalDefinitionAsync(
        GrupoElemento group, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var row = await connection.QueryFirstOrDefaultAsync<(string Nombre, string Plural, string Asociados, int Ingreso)?>(
            new CommandDefinition(
                """
                SELECT TOP (1) ISNULL(nombre, ''), ISNULL(plural, ''), ISNULL(asociados, ''),
                    CAST(ISNULL(ingreso, 0) AS int)
                FROM [dbo].[elementosdefL] WHERE tipo = N'E' AND numero = @number
                """,
                new { number = (int)group },
                cancellationToken: cancellationToken));

        if (row is not { } found)
        {
            return null;
        }

        // Cualquier otro texto es el nombre del elemento 1.
        var association = found.Asociados.Trim() switch
        {
            "" => AsociacionElemento.Ninguna,
            ExamAssociation => AsociacionElemento.Prestaciones,
            _ => AsociacionElemento.Centros,
        };

        return new DefinicionAdicional(found.Nombre, found.Plural, association, found.Ingreso == 1);
    }

    public async Task UpdateAdditionalDefinitionAsync(
        GrupoElemento group, DefinicionAdicional definition, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        // asociados tiene 15 caracteres: el nombre del elemento 1 se corta.
        var affected = await connection.ExecuteAsync(new CommandDefinition(
            """
            UPDATE [dbo].[elementosdefL]
            SET nombre = @Nombre, plural = @Plural, ingreso = @ingreso,
                asociados = CASE @association
                    WHEN 0 THEN N''
                    WHEN 1 THEN @exam
                    ELSE LEFT(ISNULL((SELECT TOP (1) nombre FROM [dbo].[elementosdefL]
                        WHERE tipo = N'E' AND numero = 1), N'Centro'), 15)
                END
            WHERE tipo = N'E' AND numero = @number
            """,
            new
            {
                definition.Nombre,
                definition.Plural,
                ingreso = Flag(definition.CompletaNombre),
                association = (int)definition.Asociacion,
                exam = ExamAssociation,
                number = (int)group,
            },
            cancellationToken: cancellationToken));

        if (affected == 0)
        {
            throw new NotFoundException("El elemento no está definido en la base.");
        }
    }

    public async Task ChangeElementCodeAsync(
        GrupoElemento group, string current, string replacement, IReadOnlyList<MonthlyTable> orderTables,
        CancellationToken cancellationToken = default)
    {
        var column = OrderColumn(group);
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        await EnsureSingleElementAsync(connection, transaction, group, current, cancellationToken);

        // Un cambio solo de mayúsculas encuentra el mismo registro: no es un código repetido.
        if (!string.Equals(current, replacement, StringComparison.OrdinalIgnoreCase)
            && await CountElementsAsync(
                connection, transaction, group, "codigo = @Codigo", new ElementoDetalle { Codigo = replacement },
                cancellationToken) > 0)
        {
            throw new ConflictException("Este código ya está asignado a otro registro.");
        }

        await connection.ExecuteAsync(new CommandDefinition(
            "UPDATE [dbo].[elementosdetL] SET codigo = @replacement WHERE numero = @number AND codigo = @current",
            new { number = (int)group, current, replacement },
            transaction,
            cancellationToken: cancellationToken));

        await ReassignOrdersAsync(connection, transaction, column, [current], replacement, orderTables, cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task MergeElementsAsync(
        GrupoElemento group, string target, IReadOnlyList<string> sources, IReadOnlyList<MonthlyTable> orderTables,
        CancellationToken cancellationToken = default)
    {
        var column = OrderColumn(group);
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        await EnsureSingleElementAsync(connection, transaction, group, target, cancellationToken);
        await ReassignOrdersAsync(connection, transaction, column, sources, target, orderTables, cancellationToken);

        foreach (var source in sources)
        {
            await RemoveElementAsync(connection, transaction, group, source, cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    /// <summary>Columna de las órdenes que guarda el elemento; solo la tienen los elementos 5 a 10 y 16.</summary>
    private static string OrderColumn(GrupoElemento group)
    {
        return group switch
        {
            GrupoElemento.Programa => "elemento5",
            GrupoElemento.Prevision => "elemento6",
            GrupoElemento.Medico => "elemento7",
            GrupoElemento.Complementario8 => "elemento8",
            GrupoElemento.Complementario9 => "elemento9",
            GrupoElemento.Complementario10 => "elemento10",
            GrupoElemento.Complementario16 => "elemento16",
            _ => throw new ArgumentOutOfRangeException(nameof(group), group, "El elemento no está en las órdenes."),
        };
    }

    private static async Task ReassignOrdersAsync(
        DbConnection connection, DbTransaction transaction, string column, IReadOnlyList<string> sources, string target,
        IReadOnlyList<MonthlyTable> orderTables, CancellationToken cancellationToken)
    {
        foreach (var table in orderTables)
        {
            // Las tablas mensuales no tienen índices: cada actualización las recorre completas.
            await connection.ExecuteAsync(new CommandDefinition(
                $"UPDATE {table.SqlName} SET {column} = @target WHERE {column} IN @sources",
                new { target, sources },
                transaction,
                commandTimeout: 300,
                cancellationToken: cancellationToken));
        }
    }
}
