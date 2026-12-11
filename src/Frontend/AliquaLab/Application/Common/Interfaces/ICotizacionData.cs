namespace AliquaLab.Application.Common.Interfaces;

public sealed record PresupuestoLinea(string Examen, long Valor);

/// <summary>Fila de <c>presupuestosL</c>.</summary>
public sealed record PresupuestoRegistro
{
    public const string EstadoVigente = "Vigente";
    public const string EstadoAnulado = "Anulado";

    /// <summary>Columnas <c>examen1..50</c> y <c>valor1..50</c>.</summary>
    public const int MaxLineas = 50;

    /// <summary>Elementos que la tabla guarda en columnas <c>elementoN</c>.</summary>
    public static IReadOnlyList<int> Elementos { get; } = [1, 5, 6, 7, 8, 9, 10, 16];

    /// <summary>Número del presupuesto; lo asigna <see cref="ICotizacionData.CreateAsync"/>.</summary>
    public long Numero { get; init; }

    public string IdPaciente { get; init; } = string.Empty;

    public string Cedula { get; init; } = string.Empty;

    /// <summary>Fecha como número <c>aaaammdd</c>.</summary>
    public long Fecha { get; init; }

    /// <summary><c>HH:mm</c>.</summary>
    public string Hora { get; init; } = string.Empty;

    /// <summary>Código elegido por número de elemento.</summary>
    public IReadOnlyDictionary<int, string> Condiciones { get; init; } = new Dictionary<int, string>();

    public string Observacion { get; init; } = string.Empty;

    public string Estado { get; init; } = EstadoVigente;

    public IReadOnlyList<PresupuestoLinea> Lineas { get; init; } = [];
}

/// <summary>Presupuestos guardados.</summary>
public interface ICotizacionData
{
    /// <summary>Asigna el siguiente número y graba, en una sola transacción. Devuelve el número.</summary>
    Task<long> CreateAsync(PresupuestoRegistro record, CancellationToken cancellationToken = default);

    Task<PresupuestoRegistro?> FindAsync(long number, CancellationToken cancellationToken = default);

    /// <summary>Presupuestos entre dos fechas <c>aaaammdd</c> (incluidas), del más nuevo al más antiguo.</summary>
    Task<IReadOnlyList<PresupuestoRegistro>> ListAsync(
        long from, long to, int maximum, CancellationToken cancellationToken = default);

    /// <summary>Marca el presupuesto como anulado; no se borra.</summary>
    /// <exception cref="Exceptions.NotFoundException">No existe.</exception>
    /// <exception cref="Exceptions.ConflictException">El número está repetido.</exception>
    Task AnnulAsync(long number, CancellationToken cancellationToken = default);
}
