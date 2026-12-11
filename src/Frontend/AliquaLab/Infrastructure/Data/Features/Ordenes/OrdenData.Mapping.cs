using System.Data.Common;
using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.ValueObjects;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Ordenes;

// Correspondencia entre las entidades y las columnas, que varían entre meses.
public sealed partial class OrdenData
{
    /// <summary>Valor para una columna. <paramref name="Droppable"/>: se omite sin error si el mes no la tiene.</summary>
    private sealed record ColumnValue(string Column, object Value, bool Droppable = false)
    {
        public bool IsEmpty => Value is "" or 0 or 0L;
    }

    private static Orden ToOrder(PeriodoMensual period, IDictionary<string, object?> row)
    {
        var date = Number(row, "fatencion");
        var elements = new Dictionary<int, string>();

        foreach (var number in Orden.NumerosDeElemento)
        {
            if (row.ContainsKey(ElementColumn(number)))
            {
                elements[number] = Text(row, ElementColumn(number));
            }
        }

        return new Orden
        {
            Unico = Number(row, "unico"),
            Numero = Number(row, "orden"),
            Periodo = period,
            FechaAtencion = DateOnly.TryParseExact(
                date.ToString(CultureInfo.InvariantCulture), "yyyyMMdd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var parsed)
                ? parsed
                : default,
            IdPaciente = Text(row, "idpaciente"),
            Cedula = Text(row, "cedula"),
            FechasHoras = Text(row, "fh3d"),
            Elementos = elements,
            Cuenta = Text(row, "cuenta"),
            Observacion = Text(row, "obs"),
            Urgente = Number(row, "urgente") != 0,
            Estado = Text(row, "estado"),
            Examenes = (int)Number(row, "examenes"),
            Validados = (int)Number(row, "validados"),
            Transmitidos = (int)Number(row, "transmitidos"),
            IndiceWeb = (int)Number(row, "indiceweb"),
        };
    }

    private static Peticion ToRequest(IDictionary<string, object?> row)
    {
        var lines = Number(row, "lineas");
        var results = new List<ResultadoExamen>();

        for (var n = 1; n <= ResultadoExamen.MaxNumero; n++)
        {
            if (!row.ContainsKey(ResultColumn(n)))
            {
                continue;
            }

            var text = Text(row, ResultColumn(n));

            // Dentro de "lineas" una línea vacía cuenta; fuera, solo si tiene contenido.
            if (n <= lines || text.Length > 0)
            {
                results.Add(new ResultadoExamen(n, text));
            }
        }

        return new Peticion
        {
            Unico = Number(row, "unico"),
            Linea = (int)Number(row, "linea"),
            Examen = Text(row, "examen"),
            Observacion = Text(row, "obs"),
            Muestra = Text(row, "muestra"),
            Estado = Text(row, "estado"),
            Impreso = (int)Number(row, "impreso"),
            Transmitido = (int)Number(row, "transmitido"),
            Costo = Number(row, "costo"),
            Pago = Number(row, "pago"),
            Forma = Text(row, "forma"),
            Prestador = Text(row, "prestador"),
            Documento = Text(row, "documento"),
            FechaPago = Text(row, "fpago"),
            Alterado = (int)Number(row, "alterado"),
            Registro = Text(row, "registro"),
            Etiquetas = Text(row, "etiquetas"),
            Condicion = Text(row, "condicion"),
            FechaValidacion = Text(row, "fvalidacion"),
            Validador = Text(row, "validador"),
            Resultados = results,
        };
    }

    private static string Text(IDictionary<string, object?> row, string column)
    {
        return row.TryGetValue(column, out var value) && value is not null
            ? Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty
            : string.Empty;
    }

    private static long Number(IDictionary<string, object?> row, string column)
    {
        return row.TryGetValue(column, out var value) && value is not null
            ? Convert.ToInt64(value, CultureInfo.InvariantCulture)
            : 0;
    }

    private static IEnumerable<ColumnValue> ElementValues(Orden orden)
    {
        var unknown = orden.Elementos.Keys.Except(Orden.NumerosDeElemento).ToList();

        return unknown.Count == 0
            ? orden.Elementos.OrderBy(e => e.Key).Select(e => new ColumnValue(ElementColumn(e.Key), e.Value))
            : throw Invalid(nameof(Orden.Elementos), $"La orden no tiene el elemento {unknown[0]}.");
    }

    private static List<ColumnValue> ToColumns(Orden orden)
    {
        var date = orden.FechaAtencion;

        return
        [
            new("idpaciente", orden.IdPaciente),
            // Copia del documento que solo tienen los meses nuevos (el legacy ni la graba).
            new("cedula", orden.Cedula, Droppable: true),
            new("fatencion", (date.Year * 10000L) + (date.Month * 100) + date.Day),
            new("fh3d", orden.FechasHoras),
            new("fecha", date.ToString("dd'.'MM'.'yyyy", CultureInfo.InvariantCulture)),
            new("unico", orden.Unico),
            new("orden", orden.Numero),
            .. ElementValues(orden),
            // El legacy graba '' en los elementos sin valor.
            .. Orden.NumerosDeElemento
                .Where(n => !orden.Elementos.ContainsKey(n))
                .Select(n => new ColumnValue(ElementColumn(n), string.Empty)),
            new("cuenta", orden.Cuenta),
            new("obs", orden.Observacion),
            new("urgente", orden.Urgente ? 1 : 0),
            new("estado", orden.Estado),
            new("examenes", orden.Examenes),
            new("validados", orden.Validados),
            new("transmitidos", orden.Transmitidos),
            new("indiceweb", orden.IndiceWeb),
        ];
    }

    private static List<ColumnValue> ToColumns(Peticion request)
    {
        return
        [
            new("unico", request.Unico),
            new("linea", request.Linea),
            new("examen", request.Examen),
            new("obs", request.Observacion),
            new("muestra", request.Muestra),
            new("estado", request.Estado),
            new("impreso", request.Impreso),
            new("transmitido", request.Transmitido),
            new("costo", request.Costo),
            new("pago", request.Pago),
            new("forma", request.Forma),
            new("prestador", request.Prestador),
            new("documento", request.Documento),
            new("fpago", request.FechaPago),
            new("alterado", request.Alterado),
            new("lineas", request.Resultados.Count == 0 ? 0 : request.Resultados.Max(r => r.Numero)),
            new("registro", request.Registro),
            new("etiquetas", request.Etiquetas),
            new("condicion", request.Condicion),
            new("fvalidacion", request.FechaValidacion),
            new("validador", request.Validador),
            .. request.Resultados.Select(r => new ColumnValue(ResultColumn(r.Numero), r.Texto)),
        ];
    }

    /// <summary>Descarta lo que el mes no tiene, salvo que eso signifique perder un dato.</summary>
    private static List<ColumnValue> Existing(
        MonthlyTable table, IReadOnlyDictionary<string, string> columns, IEnumerable<ColumnValue> values)
    {
        var existing = new List<ColumnValue>();

        foreach (var value in values)
        {
            if (columns.TryGetValue(value.Column, out var name))
            {
                existing.Add(value with { Column = name });
            }
            else if (!value.IsEmpty && !value.Droppable)
            {
                throw new ConflictException(
                    $"La tabla \"{table.Name}\" no tiene la columna \"{value.Column}\"; no se grabó nada.");
            }
        }

        return existing;
    }

    private static async Task InsertRowAsync(
        DbConnection connection,
        DbTransaction transaction,
        MonthlyTable table,
        IReadOnlyDictionary<string, string> columns,
        IEnumerable<ColumnValue> values,
        CancellationToken cancellationToken)
    {
        var existing = Existing(table, columns, values);
        var parameters = new DynamicParameters();

        for (var i = 0; i < existing.Count; i++)
        {
            parameters.Add($"p{i}", existing[i].Value);
        }

        // Los nombres de columna salen de las listas fijas de esta clase, confirmados en el catálogo.
        var names = string.Join(", ", existing.Select(v => $"[{v.Column}]"));
        var placeholders = string.Join(", ", existing.Select((_, i) => $"@p{i}"));

        await connection.ExecuteAsync(new CommandDefinition(
            $"INSERT INTO {table.SqlName} ({names}) VALUES ({placeholders})",
            parameters,
            transaction,
            cancellationToken: cancellationToken));
    }

    private static async Task UpdateRowAsync(
        DbConnection connection,
        DbTransaction transaction,
        MonthlyTable table,
        IReadOnlyDictionary<string, string> columns,
        IEnumerable<ColumnValue> values,
        string where,
        DynamicParameters key,
        CancellationToken cancellationToken)
    {
        var existing = Existing(table, columns, values);

        for (var i = 0; i < existing.Count; i++)
        {
            key.Add($"p{i}", existing[i].Value);
        }

        var assignments = string.Join(", ", existing.Select((v, i) => $"[{v.Column}] = @p{i}"));

        await connection.ExecuteAsync(new CommandDefinition(
            $"UPDATE {table.SqlName} SET {assignments} WHERE {where}",
            key,
            transaction,
            cancellationToken: cancellationToken));
    }
}
