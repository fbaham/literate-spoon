using System.Data.Common;
using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Time;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Enums;
using AliquaLab.Domain.ValueObjects;
using AliquaLab.Infrastructure.Data.Legacy;
using Dapper;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Infrastructure.Data.Features.Ordenes;

/// <summary>Órdenes sobre <c>ordenesL</c> (índice), <c>ordenesLAAAAMM</c> y <c>peticionesLAAAAMM</c>.</summary>
/// <remarks>
/// Las tablas mensuales cambian de columnas y tipos entre meses: se lee y escribe solo lo que existe, y grabar un
/// dato cuya columna no existe es un error (no se pierde en silencio). La base no tiene claves ni índices, así que la
/// unicidad depende del bloqueo de aplicación y de la marca del legacy.
/// </remarks>
public sealed partial class OrdenData : IOrdenData
{
    private static readonly string[] OrderColumns =
    [
        "unico", "orden", "idpaciente", "cedula", "fatencion", "fh3d", "cuenta", "obs", "urgente", "estado",
        "examenes", "validados", "transmitidos", "indiceweb",
        .. Orden.NumerosDeElemento.Select(ElementColumn),
    ];

    private static readonly string[] RequestColumns =
    [
        "unico", "linea", "examen", "obs", "muestra", "estado", "impreso", "transmitido", "costo", "pago", "forma",
        "prestador", "documento", "fpago", "alterado", "lineas", "registro", "etiquetas", "condicion", "fvalidacion",
        "validador",
        .. Enumerable.Range(1, ResultadoExamen.MaxNumero).Select(ResultColumn),
    ];

    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IMonthlyTableResolver _tables;
    private readonly LegacySchemaCatalog _catalog;
    private readonly ClinicalCalendar _calendar;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<OrdenData> _logger;
    private readonly OrdenLockOptions _lockOptions;

    public OrdenData(
        IDbConnectionFactory connectionFactory,
        IMonthlyTableResolver tables,
        LegacySchemaCatalog catalog,
        ClinicalCalendar calendar,
        TimeProvider timeProvider,
        ILogger<OrdenData> logger,
        OrdenLockOptions? lockOptions = null)
    {
        _connectionFactory = connectionFactory;
        _tables = tables;
        _catalog = catalog;
        _calendar = calendar;
        _timeProvider = timeProvider;
        _logger = logger;
        _lockOptions = lockOptions ?? OrdenLockOptions.Default;
    }

    public async Task<PeriodoMensual?> FindPeriodAsync(long unico, CancellationToken cancellationToken = default)
    {
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var suffix = await connection.QueryFirstOrDefaultAsync<string>(new CommandDefinition(
            "SELECT tabla FROM [dbo].[ordenesL] WHERE unico = @unico",
            new { unico },
            cancellationToken: cancellationToken));

        return PeriodoMensual.TryParseTableSuffix(suffix?.Trim(), out var period) ? period : null;
    }

    public async Task<Orden?> GetAsync(PeriodoMensual period, long unico, CancellationToken cancellationToken = default)
    {
        var orders = await _tables.ResolveAsync(TablaMensual.Ordenes, period, cancellationToken);
        var requests = await _tables.ResolveAsync(TablaMensual.Peticiones, period, cancellationToken);
        var orderSelect = await _catalog.BuildSelectListAsync(orders.Name, OrderColumns, cancellationToken);
        var requestSelect = await _catalog.BuildSelectListAsync(requests.Name, RequestColumns, cancellationToken);

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);

        var row = (IDictionary<string, object?>?)await connection.QueryFirstOrDefaultAsync(new CommandDefinition(
            $"SELECT {orderSelect} FROM {orders.SqlName} WHERE unico = @unico",
            new { unico },
            cancellationToken: cancellationToken));

        if (row is null)
        {
            return null;
        }

        var lines = await connection.QueryAsync(new CommandDefinition(
            $"SELECT {requestSelect} FROM {requests.SqlName} WHERE unico = @unico ORDER BY linea",
            new { unico },
            cancellationToken: cancellationToken));

        return ToOrder(period, row) with
        {
            Peticiones = lines.Select(line => ToRequest((IDictionary<string, object?>)line)).ToList(),
        };
    }

    public async Task<Orden> CreateAsync(
        Orden orden, SolicitudNumeracion numeracion, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(orden);
        ArgumentNullException.ThrowIfNull(numeracion);

        if (orden.FechaAtencion == default)
        {
            throw Invalid(nameof(Orden.FechaAtencion), "Falta la fecha de atención.");
        }

        var requests = NumberLines(orden.Peticiones);
        var period = PeriodoMensual.From(orden.FechaAtencion);
        var orderTable = await _tables.ResolveAsync(TablaMensual.Ordenes, period, cancellationToken);
        var requestTable = await _tables.ResolveAsync(TablaMensual.Peticiones, period, cancellationToken);
        var orderColumns = await ColumnsOfAsync(orderTable, cancellationToken);
        var requestColumns = await ColumnsOfAsync(requestTable, cancellationToken);
        var parameters = await ReadParametersAsync(cancellationToken);

        if (parameters.Volume != 0)
        {
            // Con "volumen" el índice se parte por año (ordenesLAAAA); grabar en ordenesL dejaría la orden oculta.
            throw new ConflictException("La base usa índices anuales de órdenes, que todavía no se pueden grabar.");
        }

        // La marca se declara primero para liberarla al final, ya confirmada o revertida la transacción.
        await using var mark = await AcquireMarkAsync(parameters, orden.Procedencia, cancellationToken);
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await LockOrdersAsync(connection, transaction, cancellationToken);

        var numbers = await ReserveNumbersAsync(
            connection, transaction, parameters, orden, numeracion.Estacion, [orderTable, requestTable], cancellationToken);

        var created = orden with
        {
            Unico = numbers.Unico,
            Numero = numbers.Numero,
            Periodo = period,
            Peticiones = requests.Select(r => r with { Unico = numbers.Unico }).ToList(),
            Examenes = requests.Count(r => r.Situacion != EstadoOrden.Eliminado),
            Validados = requests.Count(r => r.Situacion.EsValidado()),
            Transmitidos = requests.Count(r => r.Transmitido > 0),
        };

        await InsertIndexAsync(connection, transaction, created, numbers, numeracion, cancellationToken);
        await InsertRowAsync(connection, transaction, orderTable, orderColumns, ToColumns(created), cancellationToken);

        foreach (var request in created.Peticiones)
        {
            await InsertRowAsync(connection, transaction, requestTable, requestColumns, ToColumns(request), cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        return created;
    }

    public async Task UpdateAsync(Orden orden, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(orden);

        var table = await _tables.ResolveAsync(TablaMensual.Ordenes, orden.Periodo, cancellationToken);
        var columns = await ColumnsOfAsync(table, cancellationToken);
        var parameters = await ReadParametersAsync(cancellationToken);

        List<ColumnValue> values =
        [
            new("cuenta", orden.Cuenta),
            new("obs", orden.Observacion),
            new("urgente", orden.Urgente ? 1 : 0),
            .. ElementValues(orden),
        ];

        await using var mark = await AcquireMarkAsync(parameters, orden.Procedencia, cancellationToken);
        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await LockOrdersAsync(connection, transaction, cancellationToken);

        var found = await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            $"SELECT COUNT(*) FROM {table.SqlName} WITH (UPDLOCK, HOLDLOCK) WHERE unico = @unico",
            new { unico = orden.Unico },
            transaction,
            cancellationToken: cancellationToken));
        EnsureSingle(found, "la orden");

        var key = new DynamicParameters();
        key.Add("unico", orden.Unico);
        await UpdateRowAsync(connection, transaction, table, columns, values, "unico = @unico", key, cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task UpdatePeticionAsync(
        PeriodoMensual period, Peticion peticion, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(peticion);

        var table = await _tables.ResolveAsync(TablaMensual.Peticiones, period, cancellationToken);
        var columns = await ColumnsOfAsync(table, cancellationToken);

        ColumnValue[] values =
        [
            new("obs", peticion.Observacion),
            new("muestra", peticion.Muestra),
            new("costo", peticion.Costo),
            new("pago", peticion.Pago),
            new("forma", peticion.Forma),
            new("prestador", peticion.Prestador),
            new("documento", peticion.Documento),
            new("fpago", peticion.FechaPago),
            new("registro", peticion.Registro),
            new("etiquetas", peticion.Etiquetas),
            new("condicion", peticion.Condicion),
        ];

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await LockOrdersAsync(connection, transaction, cancellationToken);
        await ReadRequestStateAsync(
            connection, transaction, table, columns, peticion.Unico, peticion.Linea, cancellationToken);

        await UpdateRowAsync(
            connection, transaction, table, columns, values, "unico = @unico AND linea = @linea",
            RequestKey(peticion.Unico, peticion.Linea), cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task SaveResultadosAsync(
        PeriodoMensual period,
        long unico,
        int linea,
        GrabacionResultados grabacion,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(grabacion);

        if (grabacion.Resultados.Select(r => r.Numero).Distinct().Count() != grabacion.Resultados.Count)
        {
            throw Invalid(nameof(grabacion.Resultados), "Hay líneas de resultado repetidas.");
        }

        var requests = await _tables.ResolveAsync(TablaMensual.Peticiones, period, cancellationToken);
        var orders = await _tables.ResolveAsync(TablaMensual.Ordenes, period, cancellationToken);
        var columns = await ColumnsOfAsync(requests, cancellationToken);

        // Un texto vacío (borrar un resultado) también necesita su columna.
        var missing = grabacion.Resultados.FirstOrDefault(r => !columns.ContainsKey(ResultColumn(r.Numero)));

        if (missing is not null)
        {
            throw new ConflictException($"La tabla del mes no admite la línea de resultado {missing.Numero}.");
        }

        await using var connection = await _connectionFactory.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await LockOrdersAsync(connection, transaction, cancellationToken);

        var current = await ReadRequestStateAsync(
            connection, transaction, requests, columns, unico, linea, cancellationToken);

        if (EstadosOrden.Parse(current.Estado).EsValidado() && !grabacion.PermitirValidados)
        {
            throw new ConflictException("El examen ya está validado; no se modificó.");
        }

        var values = grabacion.Resultados.Select(r => new ColumnValue(ResultColumn(r.Numero), r.Texto)).ToList();

        if (grabacion.Resultados.Count > 0)
        {
            values.Add(new("lineas", Math.Max(current.Lineas, grabacion.Resultados.Max(r => r.Numero))));
        }

        if (grabacion.Estado is not null)
        {
            values.Add(new("estado", grabacion.Estado));
        }

        if (grabacion.Validador is not null)
        {
            values.Add(new("validador", grabacion.Validador));
        }

        if (grabacion.FechaValidacion is not null)
        {
            values.Add(new("fvalidacion", grabacion.FechaValidacion));
        }

        if (values.Count == 0)
        {
            return;
        }

        await UpdateRowAsync(
            connection, transaction, requests, columns, values, "unico = @unico AND linea = @linea",
            RequestKey(unico, linea), cancellationToken);

        if (grabacion.Estado is not null)
        {
            await connection.ExecuteAsync(new CommandDefinition(
                $"""
                UPDATE {orders.SqlName}
                SET validados = (SELECT COUNT(*) FROM {requests.SqlName}
                                 WHERE unico = @unico AND estado IN (N'Validado', N'Revisado'))
                WHERE unico = @unico
                """,
                new { unico },
                transaction,
                cancellationToken: cancellationToken));
        }

        await transaction.CommitAsync(cancellationToken);
    }

    private static string ElementColumn(int number)
    {
        return "elemento" + number.ToString(CultureInfo.InvariantCulture);
    }

    private static string ResultColumn(int number)
    {
        return "resultado" + number.ToString(CultureInfo.InvariantCulture);
    }

    private static ValidationException Invalid(string property, string message)
    {
        return new ValidationException(new[] { new ValidationError(property, message) });
    }

    private static List<Peticion> NumberLines(IReadOnlyList<Peticion> requests)
    {
        var next = requests.Count == 0 ? 0 : requests.Max(r => r.Linea);
        var numbered = requests.Select(r => r.Linea > 0 ? r : r with { Linea = ++next }).ToList();

        return numbered.Select(r => r.Linea).Distinct().Count() == numbered.Count
            ? numbered
            : throw Invalid(nameof(Orden.Peticiones), "Hay líneas de examen repetidas en la orden.");
    }

    private static DynamicParameters RequestKey(long unico, int linea)
    {
        var key = new DynamicParameters();
        key.Add("unico", unico);
        key.Add("linea", linea);
        return key;
    }

    private static void EnsureSingle(int count, string what)
    {
        if (count == 0)
        {
            throw new NotFoundException($"No se encontró {what}.");
        }

        if (count > 1)
        {
            throw new ConflictException($"Hay más de un registro para {what}; no se puede modificar.");
        }
    }

    /// <summary>Bloquea la petición hasta el fin de la transacción y exige que exista exactamente una.</summary>
    private static async Task<(string Estado, int Lineas)> ReadRequestStateAsync(
        DbConnection connection,
        DbTransaction transaction,
        MonthlyTable table,
        IReadOnlyDictionary<string, string> columns,
        long unico,
        int linea,
        CancellationToken cancellationToken)
    {
        var lines = columns.ContainsKey("lineas") ? "CAST(ISNULL(lineas, 0) AS int)" : "0";
        var rows = (await connection.QueryAsync<(string, int)>(new CommandDefinition(
            $"""
            SELECT ISNULL(estado, N''), {lines} FROM {table.SqlName} WITH (UPDLOCK, HOLDLOCK)
            WHERE unico = @unico AND linea = @linea
            """,
            new { unico, linea },
            transaction,
            cancellationToken: cancellationToken))).ToList();

        EnsureSingle(rows.Count, "el examen de la orden");

        return rows[0];
    }

    /// <summary>Serializa las escrituras de órdenes de AliquaLab hasta el fin de la transacción.</summary>
    private static async Task LockOrdersAsync(
        DbConnection connection, DbTransaction transaction, CancellationToken cancellationToken)
    {
        await connection.ExecuteAsync(new CommandDefinition(
            """
            DECLARE @result int;
            EXEC @result = sp_getapplock @Resource = N'AliquaLab:ordenes', @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 15000;
            IF @result < 0 THROW 50000, 'No se pudo bloquear el registro de órdenes.', 1;
            """,
            transaction: transaction,
            cancellationToken: cancellationToken));
    }

    private Task<LegacyOrderMark> AcquireMarkAsync(
        OrderParameters parameters, string origin, CancellationToken cancellationToken)
    {
        return LegacyOrderMark.AcquireAsync(
            _connectionFactory, _logger, parameters.LockType, origin, _lockOptions, cancellationToken);
    }

    /// <summary>Columnas de la tabla, sin distinguir mayúsculas (valor: nombre real).</summary>
    private async Task<IReadOnlyDictionary<string, string>> ColumnsOfAsync(
        MonthlyTable table, CancellationToken cancellationToken)
    {
        return (await _catalog.GetColumnsAsync(table.Name, cancellationToken))
            .ToDictionary(column => column, StringComparer.OrdinalIgnoreCase);
    }
}
