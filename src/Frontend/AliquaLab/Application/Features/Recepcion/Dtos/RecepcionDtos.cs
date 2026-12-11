using AliquaLab.Application.Common.Models;

namespace AliquaLab.Application.Features.Recepcion.Dtos;

/// <summary>Qué órdenes del día se revisan.</summary>
public enum AlcanceRecepcion
{
    Todos,
    Centro,
    Agrupacion,
}

/// <param name="Fecha">Fecha de atención.</param>
/// <param name="Alcance">Todas las órdenes, las de un centro o las de una agrupación de centros.</param>
/// <param name="Codigo">Código del centro o de la agrupación; se ignora con <see cref="AlcanceRecepcion.Todos"/>.</param>
public sealed record RecepcionFiltro(
    DateOnly Fecha, AlcanceRecepcion Alcance = AlcanceRecepcion.Todos, string Codigo = "");

/// <summary>Un tubo de una orden del día.</summary>
/// <param name="Unico">Número interno de la orden.</param>
/// <param name="Numero">Número visible de la orden.</param>
/// <param name="CodigoBarras">Etiqueta del tubo.</param>
/// <param name="Contenido">Descripción de la categoría de muestra.</param>
/// <param name="Condicion">Última condición registrada; vacía si no se ha recibido.</param>
public sealed record TuboDto(long Unico, long Numero, string CodigoBarras, string Contenido, string Condicion);

/// <param name="Pendientes">Tubos sin recepción.</param>
/// <param name="Procesados">Tubos recibidos o rechazados.</param>
public sealed record ListadoRecepcion(IReadOnlyList<TuboDto> Pendientes, IReadOnlyList<TuboDto> Procesados);

/// <summary>Un tubo leído y la condición con que se recibe.</summary>
public sealed record TuboRecibido(long Unico, string CodigoBarras, string Condicion);

/// <param name="Tubos">Tubos a registrar.</param>
/// <param name="AgregarComentario">
/// Agregar a la orden el comentario de la sección cuando la muestra se rechaza.
/// </param>
public sealed record RecepcionInput(IReadOnlyList<TuboRecibido> Tubos, bool AgregarComentario = true);

/// <param name="Grabados">Tubos con alguna recepción nueva.</param>
/// <param name="SinCambios">Tubos que ya tenían esa misma condición.</param>
/// <param name="Omitidos">Tubos cuyos exámenes ya están validados o eliminados: no se tocaron.</param>
public sealed record ResultadoRecepcion(int Grabados, int SinCambios, IReadOnlyList<string> Omitidos);

/// <summary>Condición de recepción o rechazo (<c>condicionesL</c>).</summary>
public sealed record CondicionDto(string Codigo, string Descripcion);

/// <summary>Listas y permisos de la ventana.</summary>
/// <param name="Centros">Centros de procedencia.</param>
/// <param name="Agrupaciones">Agrupaciones de centros.</param>
/// <param name="PuedeAdministrar">Puede mantener las condiciones.</param>
/// <param name="PuedeEnviarRechazos">Tiene el atributo y la conexión web está activa.</param>
public sealed record OpcionesRecepcion(
    IReadOnlyList<LookupItem> Centros,
    IReadOnlyList<LookupItem> Agrupaciones,
    bool PuedeAdministrar,
    bool PuedeEnviarRechazos);
