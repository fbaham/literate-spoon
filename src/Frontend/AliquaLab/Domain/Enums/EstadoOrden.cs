namespace AliquaLab.Domain.Enums;

/// <summary>
/// Estados que el legacy guarda como texto en <c>estado</c> de órdenes y peticiones. El texto original se conserva en
/// las entidades; este enum solo lo interpreta.
/// </summary>
public enum EstadoOrden
{
    /// <summary>Texto que no está en la lista (o vacío).</summary>
    Desconocido,
    Ingresado,
    Solicitado,
    Pendiente,
    Recibido,
    Recepcionado,
    Procesado,
    Digitado,
    Validado,
    Revisado,
    Rechazado,
    Eliminado,
}

/// <summary>Interpretación del texto de estado del legacy.</summary>
public static class EstadosOrden
{
    public static EstadoOrden Parse(string? text)
    {
        var value = text?.Trim() ?? string.Empty;

        foreach (var estado in Enum.GetValues<EstadoOrden>())
        {
            if (estado != EstadoOrden.Desconocido
                && string.Equals(value, estado.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                return estado;
            }
        }

        return EstadoOrden.Desconocido;
    }

    /// <summary>Un examen validado (o revisado por un segundo usuario) no se modifica sin pedirlo.</summary>
    public static bool EsValidado(this EstadoOrden estado)
    {
        return estado is EstadoOrden.Validado or EstadoOrden.Revisado;
    }
}
