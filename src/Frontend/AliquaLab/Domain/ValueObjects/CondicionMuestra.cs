namespace AliquaLab.Domain.ValueObjects;

/// <summary>Situación de uno de los tubos de un examen, según el registro de la orden.</summary>
public enum SituacionTubo
{
    /// <summary>Sin registro: no cuenta.</summary>
    SinRegistro,

    /// <summary>Ingresado y todavía sin recepción.</summary>
    Ingresado,
    Recepcionado,
    Rechazado,
}

/// <summary>Condición con que se recibe un tubo y estado en que deja al examen.</summary>
public static class CondicionMuestra
{
    public const string Recepcionado = "Recepcionado";
    public const string Rechazado = "Rechazado";
    public const string Intermedio = "Intermedio";
    public const int LargoMaximo = 50;

    /// <summary>Toda condición que no empiece con "Recepcionado" es un rechazo.</summary>
    public static bool EsAceptada(string condicion)
    {
        return condicion.StartsWith(Recepcionado, StringComparison.Ordinal);
    }

    /// <summary>
    /// Estado del examen después de recibir un tubo con <paramref name="condicion"/>. Con más de un tubo, mezclar
    /// recibidos, rechazados o pendientes lo deja "Intermedio".
    /// </summary>
    /// <param name="condicion">Condición recién asignada.</param>
    /// <param name="tubos">Situación de todos los tubos del examen, incluido el recién recibido.</param>
    public static string EstadoDelExamen(string condicion, IReadOnlyCollection<SituacionTubo> tubos)
    {
        var estado = EsAceptada(condicion) ? Recepcionado : Rechazado;

        if (tubos.Count < 2)
        {
            return estado;
        }

        var aceptado = tubos.Contains(SituacionTubo.Recepcionado);
        var rechazado = tubos.Contains(SituacionTubo.Rechazado);
        var pendiente = tubos.Contains(SituacionTubo.Ingresado);

        if ((aceptado && rechazado) || (pendiente && (aceptado || rechazado)))
        {
            return Intermedio;
        }

        return aceptado ? Recepcionado : rechazado ? Rechazado : estado;
    }
}
