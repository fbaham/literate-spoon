namespace AliquaLab.Application.Features.TomaMuestras.Dtos;

/// <summary>Una muestra de la orden: su código de barras y qué contiene.</summary>
public sealed record MuestraDto(string CodigoBarras, string Contenido);

public sealed record ExamenTomaDto(int Linea, string Nombre, string Seccion);

/// <summary>Un dato de la orden con el nombre que le dio el laboratorio.</summary>
public sealed record DatoOrdenDto(string Etiqueta, string Valor);

/// <summary>Orden encontrada para la toma de muestras.</summary>
public sealed record TomaOrdenDto
{
    public required long Unico { get; init; }

    public required long Numero { get; init; }

    public required DateOnly FechaAtencion { get; init; }

    /// <summary>Toma ya registrada, o <c>null</c>.</summary>
    public DateTime? TomaRegistrada { get; init; }

    public required string Paciente { get; init; }

    public required string Documento { get; init; }

    public required string Sexo { get; init; }

    public required string Edad { get; init; }

    public IReadOnlyList<DatoOrdenDto> Datos { get; init; } = [];

    public string Observacion { get; init; } = string.Empty;

    public bool Urgente { get; init; }

    /// <summary>Exámenes no eliminados.</summary>
    public IReadOnlyList<ExamenTomaDto> Examenes { get; init; } = [];

    /// <summary>Muestras de los exámenes que faltan por validar.</summary>
    public IReadOnlyList<MuestraDto> Muestras { get; init; } = [];
}

/// <param name="Unico">Número interno de la orden.</param>
/// <param name="Tomada">Fecha y hora de la toma, en hora local del laboratorio.</param>
public sealed record RegistroTomaInput(long Unico, DateTime Tomada);
