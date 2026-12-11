using AliquaLab.Application.Common.Models;

namespace AliquaLab.Application.Features.Parametrizacion.Dtos;

/// <summary>Registro de la estación en <c>parametroslocL</c>.</summary>
public sealed record RegistroEstacion
{
    public string Descripcion { get; init; } = "";

    /// <summary>Código de la procedencia a la que se dedica la estación, o vacío.</summary>
    public string Dedicado { get; init; } = "";

    /// <summary><c>parcial</c>: 1 si la dedicación es parcial. Sin procedencia queda en 0.</summary>
    public int Parcial { get; init; }

    public string Propio { get; init; } = "";
}

/// <summary>Impresora de etiquetas de la estación.</summary>
public sealed record PuertoEtiquetas
{
    /// <summary><c>COMn</c>, <c>LPTn</c>, <c>USBn</c>, <c>\\equipo\impresora</c>, <c>R…</c> (cola) o vacío.</summary>
    public string Puerto { get; init; } = "";

    public string Virtual { get; init; } = "";

    public int Formato { get; init; }

    /// <summary><c>ancho</c>: pese al nombre, es el margen superior.</summary>
    public int Ancho { get; init; }

    /// <summary><c>margen1</c>: margen izquierdo.</summary>
    public int Margen { get; init; }
}

/// <summary>Impresora de recibos (<c>puerto2</c>).</summary>
public sealed record PuertoRecibos
{
    public string Puerto { get; init; } = "";
}

/// <summary>
/// Comportamiento de la estación. Los valores se guardan como en la base; las marcas de <see cref="Interaccion"/> se
/// numeran desde 1.
/// </summary>
public sealed record ComportamientoEstacion
{
    /// <summary><c>impretiq</c>: 0 no imprime, 10 imprime, 11 con resumen, 12 con resumen adicional.</summary>
    public int ImpresoraEtiquetas { get; init; }

    /// <summary><c>selmultiple</c>: 1 busca sola el siguiente paciente.</summary>
    public int SeleccionMultiple { get; init; }

    /// <summary>
    /// <c>bonounico</c>: las unidades son el recibo del paciente y las decenas el de la citación; en cada cifra
    /// 1 = PDF, 2 = vista previa, 4 = impresión.
    /// </summary>
    public int Recibo { get; init; }

    /// <summary><c>ingunico</c>: pasa al siguiente paciente al grabar ingresos (1), citaciones (2), confirmaciones (4).</summary>
    public int SiguientePaciente { get; init; }

    public string Interaccion { get; init; } = "";

    /// <summary><c>ingreso</c>: 0 todas las fechas, 1 solo hoy, 2 fechas posteriores.</summary>
    public int Ingreso { get; init; }

    /// <summary><c>externo</c>: carpeta del medio externo.</summary>
    public string Externo { get; init; } = "";

    /// <summary><c>recepcion</c>: 1 recepciona los exámenes al grabar el ingreso.</summary>
    public int Recepcion { get; init; }

    /// <summary><c>margen2</c>: 0 propone el siguiente número de orden al ingresar.</summary>
    public int SinSiguienteOrden { get; init; }

    /// <summary><c>margen3</c>: citaciones en 0 base de red o local, 1 base web.</summary>
    public int CitacionesWeb { get; init; }

    /// <summary><c>historico</c>: 0 filas, 1 columnas, 2 filas con resultados, 3 columnas con resultados.</summary>
    public int Historico { get; init; }

    public bool Marca(int posicion) => posicion <= Interaccion.Length && Interaccion[posicion - 1] == '1';

    /// <summary>Cambia solo esa marca; las demás posiciones quedan como estaban.</summary>
    public ComportamientoEstacion ConMarca(int posicion, bool activa)
    {
        if (Marca(posicion) == activa)
        {
            return this;
        }

        var marks = Interaccion.PadRight(posicion, '0').ToCharArray();
        marks[posicion - 1] = activa ? '1' : '0';

        return this with { Interaccion = new string(marks) };
    }
}

/// <summary>Estación completa, tal como se muestra.</summary>
/// <param name="Nombre">Nombre del equipo con el que se reconoce la estación.</param>
/// <param name="Predeterminado">Número del módulo que se abre al iniciar (<c>predeterminado</c>); 0 el menú.</param>
public sealed record EstacionLocal(
    string Codigo, string Nombre, string Version, string Serie, bool EsServidor, RegistroEstacion Registro,
    PuertoEtiquetas Etiquetas, PuertoRecibos Recibos, ComportamientoEstacion Comportamiento, int Predeterminado);

public sealed record NuevaEstacion(string Codigo, string Nombre, string Descripcion);

/// <summary>Listas para la ventana de configuración local.</summary>
/// <param name="EstacionActual">Estación de la sesión.</param>
public sealed record OpcionesLocales(
    string EstacionActual, IReadOnlyList<LookupItem> Estaciones, IReadOnlyList<LookupItem> Procedencias,
    IReadOnlyList<int> Formatos, IReadOnlyList<string> PuertosSerie);

/// <summary>Función y puerto que una estación asigna a una impresora de Windows (<c>impresorasL</c>).</summary>
public sealed record AsignacionImpresora(string Nombre, string Funcion, string Puerto);

public sealed record ImpresoraEstacion(string Nombre, string Funcion, string Puerto, bool Predeterminada);
