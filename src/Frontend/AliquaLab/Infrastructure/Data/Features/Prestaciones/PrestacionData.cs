using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Domain.Entities;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Prestaciones;

/// <summary>Definición de prestaciones sobre <c>examenesdefL</c>, con SQL parametrizado.</summary>
/// <remarks>La tabla no tiene claves: si un código se repite se toma la primera fila por nombre.</remarks>
public sealed partial class PrestacionData : IPrestacionData
{
    private static readonly string Columns = string.Join(
        ", ",
        Text("codigo", "Codigo"),
        Text("nombre", "Nombre"),
        Text("compacto", "Compacto"),
        Text("sigla", "Sigla"),
        Text("generico", "Generico"),
        Text("letra", "Letra"),
        Text("tipo", "CodigoTipo"),
        Text("seccion", "Seccion"),
        Text("subseccion", "SubSeccion"),
        Text("categoria", "Categoria"),
        Text("muestra", "Muestra"),
        Text("seleccion", "Grupo"),
        Text("subgrupo", "SubGrupo"),
        Text("adjunto", "Adjunto"),
        Text("asociado1", "Asociado1"),
        Text("asociado2", "Asociado2"),
        Flag("habilitado", "Habilitado"),
        Flag("valorizado", "Valorizado"),
        Flag("urgente", "Urgente"),
        Flag("externalizable", "Derivable"),
        "CAST(CASE WHEN costoadj = 0 THEN 1 ELSE 0 END AS bit) AS SinCosto",
        Flag("controlable", "Controlable"),
        Flag("recepcionable", "Recepcionable"),
        Flag("desvalidable", "Desvalidable"),
        Flag("integral", "Integral"),
        "CAST(CASE WHEN ISNULL(planilla, 0) <> 0 THEN 1 ELSE 0 END AS bit) AS Planilla",
        Flag("estructura", "ConEstructura"),
        Number("excluido", "Excluido"),
        Flag("restringidosel", "RestringidoSeleccion"),
        Flag("restringidores", "RestringidoResultados"),
        Flag("restringidoimp", "RestringidoImpresion"),
        Flag("restringidoest", "RestringidoEstadistica"),
        Number("restringidoweb", "RestringidoWeb"),
        Number("desglosable", "Desglosable"),
        Number("repetible", "Repetible"),
        Number("comunicable", "Comunicable"),
        Number("informe", "Informe"),
        Number("entrega", "Entrega"),
        Number("aviso", "Aviso"),
        Text("plazo", "Plazo"),
        Text("rango", "Rango"),
        Text("indicaciones", "Indicaciones"),
        Number("factor", "Factor"),
        Number("cupos", "Cupos"),
        Number("replicas", "Replicas"),
        Number("columnas", "Columnas"),
        Number("prioridad", "Prioridad"),
        Number("parametros", "Parametros"),
        Number("elementos", "Elementos"),
        Text("estadistica", "Estadistica"));

    private readonly IDbConnectionFactory _connectionFactory;

    public PrestacionData(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<Examen?> FindAsync(string code, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        return await connection.QueryFirstOrDefaultAsync<Examen>(new CommandDefinition(
            $"SELECT TOP (1) {Columns} FROM [dbo].[examenesdefL] WHERE codigo = @code ORDER BY nombre",
            new { code },
            cancellationToken: cancellationToken));
    }

    public async Task<(IReadOnlyList<Examen> Items, int TotalCount)> ListAsync(
        TipoExamen? type, bool onlyEnabled, int skip, int take, CancellationToken cancellationToken = default)
    {
        var conditions = new List<string>();

        if (type is not null)
        {
            conditions.Add("tipo = @typeCode");
        }

        if (onlyEnabled)
        {
            conditions.Add("habilitado = 1");
        }

        var where = conditions.Count == 0 ? string.Empty : "WHERE " + string.Join(" AND ", conditions);
        var parameters = new { typeCode = type is null ? null : TypeCode(type.Value), skip, take };

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var total = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            $"SELECT COUNT(*) FROM [dbo].[examenesdefL] {where}",
            parameters,
            cancellationToken: cancellationToken));

        var exams = await connection.QueryAsync<Examen>(new CommandDefinition(
            $"""
            SELECT {Columns} FROM [dbo].[examenesdefL] {where}
            ORDER BY nombre, codigo
            OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
            """,
            parameters,
            cancellationToken: cancellationToken));

        return (exams.AsList(), total);
    }

    private static string TypeCode(TipoExamen type)
    {
        return type switch
        {
            TipoExamen.Prestacion => "P",
            TipoExamen.Caracteristica => "C",
            TipoExamen.Insumo => "I",
            TipoExamen.Antibiotico => "A",
            TipoExamen.Comentario => "R",
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "El tipo de examen no existe."),
        };
    }

    // Los nombres de columna y propiedad salen solo de la lista fija de arriba.
    private static string Text(string column, string property) => $"ISNULL({column}, N'') AS {property}";

    private static string Number(string column, string property) => $"CAST(ISNULL({column}, 0) AS int) AS {property}";

    private static string Flag(string column, string property) =>
        $"CAST(CASE WHEN {column} = 1 THEN 1 ELSE 0 END AS bit) AS {property}";
}
