using System.Data;
using System.Data.Common;
using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Domain.Entities;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Definiciones;

/// <summary>Elementos de <c>elementosdetL</c>. Cada grupo escribe solo sus columnas; las demás se conservan.</summary>
public sealed partial class DefinicionesData
{
    public async Task<IReadOnlyList<ElementoDetalle>> ListElementsAsync(
        GrupoElemento group, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        var order = group == GrupoElemento.Categoria ? "codigo" : "nombre, codigo";

        var rows = await connection.QueryAsync(new CommandDefinition(
            $"{ElementSelect()} WHERE numero = @number ORDER BY {order}",
            new { number = (int)group },
            cancellationToken: cancellationToken));

        return rows.Select(row => ToElement(group, (IDictionary<string, object?>)row)).ToList();
    }

    public async Task<ElementoDetalle?> FindElementAsync(
        GrupoElemento group, string codigo, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var row = await connection.QueryFirstOrDefaultAsync(new CommandDefinition(
            $"{ElementSelect()} WHERE numero = @number AND codigo = @codigo ORDER BY nombre",
            new { number = (int)group, codigo },
            cancellationToken: cancellationToken));

        return row is null ? null : ToElement(group, (IDictionary<string, object?>)row);
    }

    public async Task CreateElementAsync(
        GrupoElemento group, ElementoDetalle element, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        // La tabla no tiene claves únicas: se bloquea para que nadie cree el mismo código o nombre entretanto.
        if (await CountElementsAsync(connection, transaction, group, "codigo = @Codigo", element, cancellationToken) > 0)
        {
            throw new ConflictException(DuplicateCode);
        }

        if (await CountElementsAsync(connection, transaction, group, "nombre = @Nombre", element, cancellationToken) > 0)
        {
            throw new ConflictException(DuplicateName);
        }

        var values = ElementColumns(group, element);

        // Salvo los tipos de muestra y las categorías, se crean con la sigla en blanco.
        values.TryAdd("sigla", string.Empty);

        // El acceso web de los complementarios (columna base) no se porta: se crea en blanco y al modificar se conserva.
        if (IsComplementary(group))
        {
            values.TryAdd("base", string.Empty);
        }

        values.Add("numero", (int)group);
        values.Add("codigo", element.Codigo);

        await connection.ExecuteAsync(new CommandDefinition(
            $"""
            INSERT INTO [dbo].[elementosdetL] ({string.Join(", ", values.Keys)})
            VALUES ({string.Join(", ", values.Keys.Select(c => "@" + c))})
            """,
            new DynamicParameters(values),
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task UpdateElementAsync(
        GrupoElemento group, ElementoDetalle element, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        await EnsureSingleElementAsync(connection, transaction, group, element.Codigo, cancellationToken);

        // Solo se exige un nombre libre si cambia: así se pueden editar registros que ya venían con el nombre repetido.
        if (await CountElementsAsync(
                connection, transaction, group,
                """
                nombre = @Nombre AND ISNULL(codigo, '') <> @Codigo
                AND NOT EXISTS (SELECT 1 FROM [dbo].[elementosdetL]
                    WHERE numero = @number AND codigo = @Codigo AND nombre = @Nombre)
                """,
                element, cancellationToken) > 0)
        {
            throw new ConflictException(DuplicateName);
        }

        var values = ElementColumns(group, element);
        var assignments = string.Join(", ", values.Keys.Select(c => $"{c} = @{c}"));
        values.Add("numero", (int)group);
        values.Add("codigo", element.Codigo);

        await connection.ExecuteAsync(new CommandDefinition(
            $"UPDATE [dbo].[elementosdetL] SET {assignments} WHERE numero = @numero AND codigo = @codigo",
            new DynamicParameters(values),
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task DeleteElementAsync(
        GrupoElemento group, string codigo, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        await EnsureSingleElementAsync(connection, transaction, group, codigo, cancellationToken);
        await RemoveElementAsync(connection, transaction, group, codigo, cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetExamsOfCategoryAsync(
        string codigo, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return (await connection.QueryAsync<string>(new CommandDefinition(
            "SELECT ISNULL(compacto, '') FROM [dbo].[examenesdefL] WHERE categoria = @codigo ORDER BY compacto",
            new { codigo },
            cancellationToken: cancellationToken))).AsList();
    }

    private static string ElementSelect()
    {
        return $"""
            SELECT codigo, nombre, sigla, compacto, habilitado, selecto, inicial, cupo, formato, base, grupo,
                alternativa, {string.Join(", ", ExamColumnNames)}
            FROM [dbo].[elementosdetL]
            """;
    }

    /// <summary>Columnas que edita cada grupo, con sus valores en el formato del legacy.</summary>
    private static Dictionary<string, object> ElementColumns(GrupoElemento group, ElementoDetalle element)
    {
        var values = new Dictionary<string, object>
        {
            ["nombre"] = element.Nombre,
            ["compacto"] = element.Compacto,
        };

        if (group == GrupoElemento.TipoMuestra)
        {
            values.Add("sigla", element.Sigla);
            return values;
        }

        values.Add("habilitado", Flag(element.Habilitado));
        values.Add("selecto", Flag(element.Selecto));

        if (IsComplementary(group) && element.Posicion is { } position)
        {
            values.Add("posicion", position);
        }

        switch (group)
        {
            case GrupoElemento.Seccion:
                values.Add("formato", element.Formato);
                break;
            case GrupoElemento.Categoria:
                var label = element.Rotulacion;
                values.Add("inicial", (int)label.Tamano);
                values.Add("cupo", label.Etiquetas);
                values.Add("formato", (int)label.Posicion);
                values.Add("alternativa", (int)label.Codificacion);
                values.Add("base", Invariant((int)label.Especifico));
                values.Add("sigla", Invariant((int)label.Tipo));
                values.Add("grupo", Invariant(label.Digitos));
                break;
            case GrupoElemento.Programa or GrupoElemento.Prevision or GrupoElemento.Medico:
                for (var i = 0; i < ExamColumns; i++)
                {
                    values.Add(ExamColumnNames[i], i < element.Asociados.Count ? element.Asociados[i] : string.Empty);
                }

                break;
        }

        return values;
    }

    private static ElementoDetalle ToElement(GrupoElemento group, IDictionary<string, object?> row)
    {
        string Text(string column) => Convert.ToString(row[column], CultureInfo.InvariantCulture) ?? string.Empty;

        int Number(string column, int fallback = 0) =>
            int.TryParse(Text(column).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var n)
                ? n
                : fallback;

        T Option<T>(string column, T fallback)
            where T : struct, Enum
        {
            var value = (T)Enum.ToObject(typeof(T), Number(column, -1));

            return Enum.IsDefined(value) ? value : fallback;
        }

        var element = new ElementoDetalle
        {
            Codigo = Text("codigo"),
            Nombre = Text("nombre"),
            Compacto = Text("compacto"),
            Habilitado = Number("habilitado") == 1,
            Selecto = Number("selecto") == 1,
        };

        return group switch
        {
            GrupoElemento.TipoMuestra => element with { Sigla = Text("sigla") },
            GrupoElemento.Seccion => element with { Formato = Number("formato") },
            GrupoElemento.Categoria => element with
            {
                Rotulacion = new RotulacionTubo
                {
                    Tamano = Option("inicial", TamanoEtiqueta.Extendido),
                    Etiquetas = Number("cupo", 1),
                    Posicion = Option("formato", PosicionValorId.Prefijo),
                    Codificacion = Option("alternativa", CodificacionTubo.Code128),
                    Especifico = Option("base", ContenidoEspecifico.Ninguno),
                    Tipo = Option("sigla", MaterialTubo.Suero),
                    Digitos = Number("grupo", 8),
                },
            },
            GrupoElemento.Programa or GrupoElemento.Prevision or GrupoElemento.Medico => element with
            {
                Asociados = ExamColumnNames.Select(c => Text(c).Trim()).Where(c => c.Length > 0).ToList(),
            },
            _ => element,
        };
    }

    private static bool IsComplementary(GrupoElemento group)
    {
        return group is GrupoElemento.Complementario8 or GrupoElemento.Complementario9
            or GrupoElemento.Complementario10 or GrupoElemento.Complementario16;
    }

    private static string Invariant(int value)
    {
        return value.ToString(CultureInfo.InvariantCulture);
    }

    private static Task<int> CountElementsAsync(
        DbConnection connection, DbTransaction transaction, GrupoElemento group, string filter, ElementoDetalle element,
        CancellationToken cancellationToken)
    {
        return connection.ExecuteScalarAsync<int>(new CommandDefinition(
            $"""
            SELECT COUNT(*) FROM [dbo].[elementosdetL] WITH (TABLOCK, UPDLOCK, HOLDLOCK)
            WHERE numero = @number AND {filter}
            """,
            new { number = (int)group, element.Codigo, element.Nombre },
            transaction,
            cancellationToken: cancellationToken));
    }

    /// <summary>Sin clave única, un código repetido haría que el cambio alcance a varios registros.</summary>
    private static async Task EnsureSingleElementAsync(
        DbConnection connection, DbTransaction transaction, GrupoElemento group, string codigo,
        CancellationToken cancellationToken)
    {
        var count = await CountElementsAsync(
            connection, transaction, group, "codigo = @Codigo", new ElementoDetalle { Codigo = codigo },
            cancellationToken);

        if (count == 0)
        {
            throw new NotFoundException("No se encontró el registro.");
        }

        if (count > 1)
        {
            throw new ConflictException(
                "Hay más de un registro con ese código; corríjalo en la base antes de modificarlo.");
        }
    }

    private static Task RemoveElementAsync(
        DbConnection connection, DbTransaction transaction, GrupoElemento group, string codigo,
        CancellationToken cancellationToken)
    {
        return connection.ExecuteAsync(new CommandDefinition(
            "DELETE FROM [dbo].[elementosdetL] WHERE numero = @number AND codigo = @codigo",
            new { number = (int)group, codigo },
            transaction,
            cancellationToken: cancellationToken));
    }
}
