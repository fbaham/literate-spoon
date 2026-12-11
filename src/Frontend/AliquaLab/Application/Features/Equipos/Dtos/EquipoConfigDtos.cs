namespace AliquaLab.Application.Features.Equipos.Dtos;

/// <summary>Medio de conexión; el valor es el de <c>instanciasdefL.protocolo</c>.</summary>
public enum TipoConexion
{
    SinDefinir = 0,
    Serie = 1,
    ArchivoTexto = 2,
    PlanillaExcel = 3,
    Tcp = 4,
}

public enum Paridad
{
    Ninguna,
    Par,
    Impar,
}

/// <summary>Registro de la comunicación; el valor es el de <c>instanciasdefL.registro</c>.</summary>
public enum NivelRegistro
{
    Desactivado = 0,
    LocalParcial = 1,
    LocalCompleto = 2,
    GlobalParcial = 3,
    GlobalCompleto = 4,
    LocalYGlobalParcial = 5,
    LocalYGlobalCompleto = 6,
}

/// <summary>Carga de resultados; el valor es el que el legacy graba en <c>instanciasdefL.carga</c>.</summary>
public enum ModoCarga
{
    SinDefinir = 0,
    Automatica = 1,
    Manual = 2,
}

/// <summary>
/// Cómo conectarse a un equipo. <see cref="Puerto"/> es el número de puerto serie o TCP; <see cref="Direccion"/> es la
/// dirección TCP o la ruta del archivo (<c>ubicacion</c>). Los datos serie solo aplican a
/// <see cref="TipoConexion.Serie"/>.
/// </summary>
public sealed record ConexionEquipo
{
    public TipoConexion Tipo { get; init; } = TipoConexion.Serie;

    public int Puerto { get; init; } = 1;

    public int Velocidad { get; init; } = 9600;

    public Paridad Paridad { get; init; } = Paridad.Ninguna;

    public int BitsDatos { get; init; } = 8;

    public int BitsParada { get; init; } = 1;

    public string Direccion { get; init; } = string.Empty;

    /// <summary>Nombre del puerto serie en Windows.</summary>
    public string NombrePuertoSerie => "COM" + Puerto.ToString(System.Globalization.CultureInfo.InvariantCulture);
}

/// <summary>Línea de <c>instanciasdetL</c>: qué dato del equipo corresponde a qué examen.</summary>
public sealed record ParametroEquipo
{
    public int Linea { get; init; }

    /// <summary>Nombre del ítem en el equipo (<c>parametro</c>).</summary>
    public string Parametro { get; init; } = string.Empty;

    /// <summary>Código del examen (<c>examen</c>); vacío si la línea no está asignada.</summary>
    public string Examen { get; init; } = string.Empty;

    /// <summary>Posición (desde 1) del dato en la trama.</summary>
    public int Posicion { get; init; }

    public int Caracteres { get; init; }

    /// <summary>Identificador de la técnica en el equipo (<c>idtec</c>).</summary>
    public string IdTecnica { get; init; } = string.Empty;

    /// <summary>Código que se envía al equipo (<c>carga</c>).</summary>
    public string Salida { get; init; } = string.Empty;

    /// <summary>Código con que llega el resultado (<c>resultado</c>).</summary>
    public string Llegada { get; init; } = string.Empty;

    public string Formato { get; init; } = string.Empty;

    /// <summary>Tipo de muestra (<c>tipo</c>).</summary>
    public string Muestra { get; init; } = string.Empty;

    /// <summary>Identificador de tubo (<c>categoria</c>), tomado del examen.</summary>
    public string Categoria { get; init; } = string.Empty;

    /// <summary>Columna "V-N" del legacy.</summary>
    public bool Validable { get; init; } = true;

    public bool Habilitado { get; init; } = true;

    /// <summary>No se edita aquí; se conserva al grabar.</summary>
    public string Subcategoria { get; init; } = string.Empty;

    /// <summary>No se edita aquí; se conserva al grabar.</summary>
    public string Pertenencia { get; init; } = string.Empty;
}

/// <summary>Definición de un equipo conectado (<c>instanciasdefL</c> y sus líneas).</summary>
public sealed record InstanciaEquipo
{
    public const int Primera = 2;

    public const int Ultima = 16;

    private static readonly string[] Ordinales =
    [
        "Segunda", "Tercera", "Cuarta", "Quinta", "Sexta", "Séptima", "Octava", "Novena", "Décima", "Décimo Primera",
        "Décimo Segunda", "Décimo Tercera", "Décimo Cuarta", "Décimo Quinta", "Décimo Sexta",
    ];

    /// <summary>Número de instancia (<c>instancia</c>), único.</summary>
    public int Instancia { get; init; }

    public string Analizador { get; init; } = string.Empty;

    /// <summary>Número del equipo cuando hay varios iguales (<c>numero</c>).</summary>
    public int Numero { get; init; } = 1;

    public ConexionEquipo Conexion { get; init; } = new();

    /// <summary>Dígitos del número de orden (<c>digitos</c>).</summary>
    public int DigitosOrden { get; init; } = 6;

    public NivelRegistro Registro { get; init; }

    public ModoCarga Carga { get; init; }

    /// <summary>Primera parte de <c>posicion</c>: dónde empieza la identificación en la trama.</summary>
    public string InicioId { get; init; } = string.Empty;

    /// <summary>Segunda parte de <c>posicion</c>: cuántos caracteres ocupa.</summary>
    public string DigitosId { get; init; } = string.Empty;

    public string Control1 { get; init; } = string.Empty;

    public string Control2 { get; init; } = string.Empty;

    public string Control3 { get; init; } = string.Empty;

    public IReadOnlyList<ParametroEquipo> Parametros { get; init; } = [];

    /// <summary>Nombre con que el legacy muestra la instancia.</summary>
    public static string NombreDe(int instancia)
    {
        return instancia is >= Primera and <= Ultima
            ? Ordinales[instancia - Primera]
            : instancia.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }
}

public sealed record InstanciaResumen(int Instancia, string Analizador, int Numero);

/// <summary>Fila de <c>analizadoresL</c>.</summary>
public sealed record Analizador(string Nombre, string Sigla);

public sealed record ExamenComunicable(string Codigo, string Nombre, string Categoria);

/// <summary>Traducción de un valor que envía un equipo (<c>equivalenciasL</c>). Línea 0: todavía no existe.</summary>
public sealed record Equivalencia(string Codigo, int Linea, string Recepcion, string Interpretacion);
