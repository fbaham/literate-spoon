using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Domain.Entities;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Definiciones;

/// <summary>
/// Nombres de los elementos complementarios y de costos. Como el legacy, se identifican solo por <c>numero</c>.
/// </summary>
public sealed partial class DefinicionesData
{
    private const string UndefinedElement = "El elemento no está definido en la base.";

    public async Task<DefinicionComplementaria?> FindComplementaryDefinitionAsync(
        GrupoElemento group, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var row = await connection.QueryFirstOrDefaultAsync<(string Nombre, string Plural, string Asociados)?>(
            new CommandDefinition(
                """
                SELECT TOP (1) ISNULL(nombre, ''), ISNULL(plural, ''), ISNULL(asociados, '')
                FROM [dbo].[elementosdefL] WHERE numero = @number ORDER BY nombre
                """,
                new { number = (int)group },
                cancellationToken: cancellationToken));

        return row is { } found
            ? new DefinicionComplementaria(found.Nombre, found.Plural, found.Asociados.Trim())
            : null;
    }

    public async Task UpdateComplementaryDefinitionAsync(
        GrupoElemento group, DefinicionComplementaria definition, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            """
            UPDATE [dbo].[elementosdefL]
            SET nombre = @Nombre, plural = @Plural, asociados = @ExamenObligatorio
            WHERE numero = @number
            """,
            new { definition.Nombre, definition.Plural, definition.ExamenObligatorio, number = (int)group },
            cancellationToken: cancellationToken));

        if (affected == 0)
        {
            throw new NotFoundException(UndefinedElement);
        }
    }

    public async Task<string?> FindCostNameAsync(GrupoElemento group, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<string>(new CommandDefinition(
            "SELECT TOP (1) ISNULL(nombre, '') FROM [dbo].[elementosdefL] WHERE numero = @number ORDER BY nombre",
            new { number = (int)group },
            cancellationToken: cancellationToken));
    }

    public async Task UpdateCostNameAsync(
        GrupoElemento group, string name, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            "UPDATE [dbo].[elementosdefL] SET nombre = @name WHERE numero = @number",
            new { name, number = (int)group },
            cancellationToken: cancellationToken));

        if (affected == 0)
        {
            throw new NotFoundException(UndefinedElement);
        }
    }
}
