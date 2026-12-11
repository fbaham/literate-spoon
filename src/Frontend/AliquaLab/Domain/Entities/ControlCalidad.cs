namespace AliquaLab.Domain.Entities;

/// <summary>
/// Límite de control con nombre (una de las 10 ranuras <c>limiteN</c>, <c>inferiorN</c>, <c>superiorN</c>,
/// <c>mediaN</c>, <c>desviacionN</c> de <c>controlesdefL</c>). Todos los números se guardan como texto.
/// </summary>
public sealed record LimiteControl
{
    /// <summary>Número de ranura, de 1 a <see cref="LoteControl.MaxLimites"/>.</summary>
    public int Indice { get; init; }

    /// <summary>Nombre; por defecto <c>N{muestras}-{sigla}({desde}-{hasta})</c> (ver <c>ControlCalidadEstadistica.NombreLimite</c>).</summary>
    public string Nombre { get; init; } = string.Empty;

    public string Inferior { get; init; } = string.Empty;

    public string Superior { get; init; } = string.Empty;

    public string Media { get; init; } = string.Empty;

    public string Desviacion { get; init; } = string.Empty;
}

/// <summary>
/// Definición de un control para un lote y un examen (<c>controlesdefL</c>): los valores del proveedor, hasta 10
/// límites propios del laboratorio y cuál se usa por defecto. La tabla no tiene clave; el par examen + lote la
/// identifica.
/// </summary>
public sealed record LoteControl
{
    public const int MaxLimites = 10;

    public string Lote { get; init; } = string.Empty;

    /// <summary>Nombre con que se elige el lote en la estadística; vacío si nunca se le puso uno.</summary>
    public string Alias { get; init; } = string.Empty;

    /// <summary>Código del examen (<c>examenesdefL.codigo</c>).</summary>
    public string Examen { get; init; } = string.Empty;

    public string Nivel { get; init; } = string.Empty;

    public bool Habilitado { get; init; }

    /// <summary>Fecha de vencimiento como se guarda: <c>AAAAMMDD</c>.</summary>
    public string Vencimiento { get; init; } = string.Empty;

    /// <summary>Límite inferior del proveedor.</summary>
    public string Inferior { get; init; } = string.Empty;

    /// <summary>Límite superior del proveedor.</summary>
    public string Superior { get; init; } = string.Empty;

    /// <summary>Media del proveedor.</summary>
    public string Media { get; init; } = string.Empty;

    /// <summary>Desviación estándar del proveedor.</summary>
    public string Desviacion { get; init; } = string.Empty;

    /// <summary>Código de la sección.</summary>
    public string Seccion { get; init; } = string.Empty;

    /// <summary>Sigla de la técnica (hasta 5 caracteres).</summary>
    public string Tecnica { get; init; } = string.Empty;

    /// <summary>Fecha de creación <c>AAAAMMDD</c>.</summary>
    public int Fecha { get; init; }

    /// <summary>Ranura de límite usada por defecto (1 a 10); 0 si no hay.</summary>
    public int Predeterminado { get; init; }

    /// <summary>Solo las ranuras con nombre.</summary>
    public IReadOnlyList<LimiteControl> Limites { get; init; } = [];
}

/// <summary>Medición de un control (<c>controlesdetL</c>).</summary>
public sealed record MedicionControl
{
    /// <summary>Fecha <c>AAAAMMDD</c>.</summary>
    public int Fecha { get; init; }

    /// <summary>Hora como <c>HHMM</c>; nula en las que ingresó la pantalla de control individual.</summary>
    public int? Hora { get; init; }

    public string Lote { get; init; } = string.Empty;

    /// <summary>Código del examen.</summary>
    public string Examen { get; init; } = string.Empty;

    public string Nivel { get; init; } = string.Empty;

    /// <summary>Número de la medición dentro del día, examen y lote.</summary>
    public int Linea { get; init; }

    public string Valor { get; init; } = string.Empty;

    public string Obs { get; init; } = string.Empty;

    /// <summary>Una medición deshabilitada no entra en la estadística.</summary>
    public bool Habilitado { get; init; } = true;
}

/// <summary>Sesgo aceptado de un examen desde una fecha (<c>controlesrefL</c> tipo <c>S</c>).</summary>
public sealed record SesgoControl
{
    public string Examen { get; init; } = string.Empty;

    /// <summary>Fecha desde la que rige, <c>AAAAMMDD</c>.</summary>
    public int FechaInicio { get; init; }

    public string Valor { get; init; } = string.Empty;

    public string Obs { get; init; } = string.Empty;
}

/// <summary>Variación aceptada de un examen (<c>controlesrefL</c> tipo <c>R</c>).</summary>
public sealed record ReferenciaVariacion
{
    public string Examen { get; init; } = string.Empty;

    /// <summary>Coeficiente de variación analítico máximo.</summary>
    public string CvaMax { get; init; } = string.Empty;

    /// <summary>Error total máximo.</summary>
    public string ErrorMax { get; init; } = string.Empty;

    /// <summary>Extremo inferior del rango de variación biológica.</summary>
    public string CvbMin { get; init; } = string.Empty;

    /// <summary>Extremo superior del rango de variación biológica.</summary>
    public string CvbMax { get; init; } = string.Empty;
}

/// <summary>
/// Perfil de controles: grupo de hasta 50 exámenes (<c>examenesgruL</c> con <c>habilitado = 2</c>). Los perfiles de
/// exámenes normales usan otros valores de <c>habilitado</c>.
/// </summary>
public sealed record PerfilControl
{
    public const int MaxExamenes = 50;

    public string Codigo { get; init; } = string.Empty;

    public string Nombre { get; init; } = string.Empty;

    /// <summary>Códigos de examen, en el orden de las columnas <c>codigo1</c> a <c>codigo50</c>.</summary>
    public IReadOnlyList<string> Examenes { get; init; } = [];
}

/// <summary>Etiqueta de código de barras de un lote de un perfil (<c>controlesgruL</c>).</summary>
public sealed record EtiquetaControl
{
    public string Codigo { get; init; } = string.Empty;

    /// <summary>Código del perfil.</summary>
    public string Perfil { get; init; } = string.Empty;

    /// <summary>Nivel del lote.</summary>
    public string Nivel { get; init; } = string.Empty;

    /// <summary>Código de barras: prefijo de 2 dígitos del nivel y número de lote de 6.</summary>
    public string CodigoBarra { get; init; } = string.Empty;
}

/// <summary>Números de control de un equipo (<c>instanciasdefL.control1</c> a <c>control3</c>) y su perfil.</summary>
public sealed record NumeracionControl
{
    public int Instancia { get; init; }

    public string Analizador { get; init; } = string.Empty;

    public int Numero { get; init; }

    public string Control1 { get; init; } = string.Empty;

    public string Control2 { get; init; } = string.Empty;

    public string Control3 { get; init; } = string.Empty;

    /// <summary>Código del perfil de controles; vacío si no tiene.</summary>
    public string Perfil { get; init; } = string.Empty;
}

/// <summary>
/// Preferencia global de la estadística de control (<c>parametrosgloL.preferencia</c>): cuántas desviaciones se
/// destacan y con cuántos decimales se muestran los límites. Se guarda como <c>sigmas * 10 + decimales</c>
/// (12, 13, 22, 23, 32 o 33).
/// </summary>
public readonly record struct PreferenciaControl(int Sigmas, int Decimales)
{
    /// <summary>Una desviación y 2 decimales.</summary>
    public static PreferenciaControl Default { get; } = new(1, 2);

    public int Codigo => Sigmas * 10 + Decimales;

    public bool IsValid => Sigmas is >= 1 and <= 3 && Decimales is 2 or 3;

    /// <summary>
    /// Interpreta el valor guardado. El legacy dejaba el resultado en blanco con cualquier otro valor; aquí se usa
    /// <see cref="Default"/>.
    /// </summary>
    public static PreferenciaControl FromCodigo(int? codigo)
    {
        return codigo switch
        {
            12 => new PreferenciaControl(1, 2),
            13 => new PreferenciaControl(1, 3),
            22 => new PreferenciaControl(2, 2),
            23 => new PreferenciaControl(2, 3),
            32 => new PreferenciaControl(3, 2),
            33 => new PreferenciaControl(3, 3),
            _ => Default,
        };
    }
}
