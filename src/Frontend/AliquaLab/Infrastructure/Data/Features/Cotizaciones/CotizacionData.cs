using System.Data;
using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using Dapper;

namespace AliquaLab.Infrastructure.Data.Features.Cotizaciones;

/// <summary>
/// Presupuestos sobre <c>presupuestosL</c> (sin claves), numerados con la fila <c>PRE</c> de <c>correlativosL</c>.
/// </summary>
/// <remarks>
/// <c>cotizacionesL</c> no se usa y las columnas <c>particularN</c> quedan en 0: Neolab nunca las escribió y no se
/// conoce su significado.
/// </remarks>
public sealed class CotizacionData : ICotizacionData
{
    private const string SequenceType = "PRE";

    private static readonly int[] LineNumbers = [.. Enumerable.Range(1, PresupuestoRegistro.MaxLineas)];

    private static readonly string Columns = string.Join(
        ", ",
        (string[])
        [
            "presupuesto", "idpaciente", "cedula", "fpresupuesto", "hora", "obs", "estado", "lineas",
            .. PresupuestoRegistro.Elementos.Select(n => $"elemento{n}"),
            .. LineNumbers.Select(n => $"examen{n}"),
            .. LineNumbers.Select(n => $"valor{n}"),
        ]);

    private readonly IDbConnectionFactory _connectionFactory;

    public CotizacionData(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<long> CreateAsync(PresupuestoRegistro record, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        // correlativosL no tiene índices: sin este bloqueo, dos escrituras de AliquaLab se interbloquean.
        await connection.ExecuteAsync(new CommandDefinition(
            """
            DECLARE @result int;
            EXEC @result = sp_getapplock @Resource = N'AliquaLab:presupuestos', @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 15000;
            IF @result < 0 THROW 50000, 'No se pudo bloquear la numeración de presupuestos.', 1;
            """,
            transaction: transaction,
            cancellationToken: cancellationToken));

        var (rows, stored) = await connection.QuerySingleAsync<(int, long?)>(new CommandDefinition(
            "SELECT COUNT(*), MAX(correlativo) FROM [dbo].[correlativosL] WITH (UPDLOCK, HOLDLOCK) WHERE tipo = @type",
            new { type = SequenceType },
            transaction,
            cancellationToken: cancellationToken));

        // Si ya hubiera presupuestos con números mayores, se sigue desde ellos.
        var used = await connection.ExecuteScalarAsync<long?>(new CommandDefinition(
            "SELECT MAX(presupuesto) FROM [dbo].[presupuestosL]",
            transaction: transaction,
            cancellationToken: cancellationToken));

        var number = Math.Max(stored ?? 0, used ?? 0) + 1;

        await connection.ExecuteAsync(new CommandDefinition(
            rows == 0
                ? """
                  INSERT INTO [dbo].[correlativosL] (tipo, correlativo, dd, mm, aa, ss, elemento)
                  VALUES (@type, @number, 0, 0, 0, 0, N'')
                  """
                : "UPDATE [dbo].[correlativosL] SET correlativo = @number WHERE tipo = @type",
            new { type = SequenceType, number },
            transaction,
            cancellationToken: cancellationToken));

        var parameters = new DynamicParameters(new
        {
            number,
            patient = record.IdPaciente,
            document = record.Cedula,
            date = record.Fecha,
            time = record.Hora,
            note = record.Observacion,
            status = record.Estado,
            count = record.Lineas.Count,
        });
        var columns = new List<string>
        {
            "presupuesto", "unico", "idpaciente", "cedula", "fpresupuesto", "hora", "obs", "estado", "lineas",
            "fatencion", "orden",
        };
        var values = new List<string>
        {
            "@number", "@number", "@patient", "@document", "@date", "@time", "@note", "@status", "@count", "0", "0",
        };

        // Los nombres de columna salen de números de esta clase; los valores van parametrizados.
        foreach (var element in PresupuestoRegistro.Elementos)
        {
            columns.Add($"elemento{element}");
            values.Add($"@element{element}");
            parameters.Add($"element{element}", record.Condiciones.GetValueOrDefault(element, string.Empty));
        }

        foreach (var n in LineNumbers)
        {
            var line = n <= record.Lineas.Count ? record.Lineas[n - 1] : null;
            columns.AddRange([$"examen{n}", $"valor{n}", $"particular{n}"]);
            values.AddRange([$"@exam{n}", $"@value{n}", "0"]);
            parameters.Add($"exam{n}", line?.Examen ?? string.Empty);
            parameters.Add($"value{n}", line?.Valor ?? 0L);
        }

        await connection.ExecuteAsync(new CommandDefinition(
            $"INSERT INTO [dbo].[presupuestosL] ({string.Join(", ", columns)}) VALUES ({string.Join(", ", values)})",
            parameters,
            transaction,
            cancellationToken: cancellationToken));

        await transaction.CommitAsync(cancellationToken);

        return number;
    }

    public async Task<PresupuestoRegistro?> FindAsync(long number, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var row = await connection.QueryFirstOrDefaultAsync(new CommandDefinition(
            $"SELECT TOP (1) {Columns} FROM [dbo].[presupuestosL] WHERE presupuesto = @number",
            new { number },
            cancellationToken: cancellationToken));

        return row is null ? null : Map((IDictionary<string, object?>)row);
    }

    public async Task<IReadOnlyList<PresupuestoRegistro>> ListAsync(
        long from, long to, int maximum, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var rows = await connection.QueryAsync(new CommandDefinition(
            $"""
             SELECT TOP (@maximum) {Columns} FROM [dbo].[presupuestosL]
             WHERE fpresupuesto >= @from AND fpresupuesto <= @to AND presupuesto IS NOT NULL
             ORDER BY presupuesto DESC
             """,
            new { from, to, maximum },
            cancellationToken: cancellationToken));

        return rows.Select(row => Map((IDictionary<string, object?>)row)).ToList();
    }

    public async Task AnnulAsync(long number, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var affected = await connection.ExecuteAsync(new CommandDefinition(
            "UPDATE [dbo].[presupuestosL] SET estado = @status WHERE presupuesto = @number",
            new { number, status = PresupuestoRegistro.EstadoAnulado },
            transaction,
            cancellationToken: cancellationToken));

        if (affected == 0)
        {
            throw new NotFoundException("No se encontró el presupuesto.");
        }

        // Sin confirmar, la transacción se descarta.
        if (affected > 1)
        {
            throw new ConflictException(
                "El número está repetido en la base de datos; no se modificó. Pida a soporte que lo corrija.");
        }

        await transaction.CommitAsync(cancellationToken);
    }

    private static PresupuestoRegistro Map(IDictionary<string, object?> row)
    {
        string Text(string column) => (row[column] as string)?.TrimEnd() ?? string.Empty;
        long Number(string column) =>
            row[column] is { } value ? Convert.ToInt64(value, CultureInfo.InvariantCulture) : 0;

        var count = (int)Math.Clamp(Number("lineas"), 0, PresupuestoRegistro.MaxLineas);

        return new PresupuestoRegistro
        {
            Numero = Number("presupuesto"),
            IdPaciente = Text("idpaciente"),
            Cedula = Text("cedula"),
            Fecha = Number("fpresupuesto"),
            Hora = Text("hora"),
            Observacion = Text("obs"),
            Estado = Text("estado"),
            Condiciones = PresupuestoRegistro.Elementos
                .Where(n => Text($"elemento{n}").Length > 0)
                .ToDictionary(n => n, n => Text($"elemento{n}")),
            Lineas = LineNumbers
                .Take(count)
                .Select(n => new PresupuestoLinea(Text($"examen{n}"), Number($"valor{n}")))
                .Where(l => l.Examen.Length > 0)
                .ToList(),
        };
    }
}
