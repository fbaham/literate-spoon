using AliquaLab.Application.Common.Security;

namespace AliquaLab.Application.Features.Usuarios.Dtos;

/// <summary>Cómo se eligen los exámenes al ingresar una orden (unidades de <c>usuariosL.ingresos</c>).</summary>
public enum FormatoSeleccion
{
    PrimeraLetra = 0,
    CompletarNombre = 1,
    Planilla = 2,
    Dictado = 3,
}

/// <summary>Modo de ingreso (decenas de <c>usuariosL.ingresos</c>).</summary>
public enum ModoIngreso
{
    SinDefinir = 0,
    Integrados = 10,
    Separados = 20,
}

/// <summary>Fila del listado de usuarios.</summary>
public sealed record UsuarioListItemDto(
    string Codigo, string Nombre, string Funcion, bool EsAdministrador, bool Habilitado, string Correo);

/// <summary>Usuario para edición. No lleva ninguna clave: ni la de ingreso ni la de correo.</summary>
public sealed record UsuarioDto
{
    public required string Codigo { get; init; }

    public required string Nombre { get; init; }

    public required IReadOnlySet<Permission> Permisos { get; init; }

    public bool EsAdministrador { get; init; }

    public bool Habilitado { get; init; }

    /// <summary>A, TM, QF, E, DT, CT, S o vacío.</summary>
    public string Funcion { get; init; } = string.Empty;

    public string Correo { get; init; } = string.Empty;

    /// <summary>Líneas del pie de firma de los informes (<c>registro1..3</c>).</summary>
    public string Identificacion1 { get; init; } = string.Empty;

    public string Identificacion2 { get; init; } = string.Empty;

    public string Identificacion3 { get; init; } = string.Empty;

    /// <summary>Tamaño de la firma en porcentaje (<c>formato</c>); vacío es 100.</summary>
    public string TamanoFirma { get; init; } = string.Empty;

    public FormatoSeleccion FormatoSeleccion { get; init; }

    public ModoIngreso ModoIngreso { get; init; }

    /// <summary>Módulo que se abre al ingresar; <c>null</c> es el menú principal.</summary>
    public Modulo? IngresoPredeterminado { get; init; }

    public bool TieneClaveCorreo { get; init; }

    /// <summary>Imagen de la firma, o <c>null</c> si no tiene.</summary>
    public byte[]? Firma { get; init; }

    /// <summary>Es el usuario de la sesión: no puede deshabilitarse, quitarse el rol ni eliminarse.</summary>
    public bool EsUsuarioActual { get; init; }
}

/// <summary>
/// Datos para crear o modificar un usuario. Es una clase y no un record para que las claves no aparezcan al
/// convertirlo en texto.
/// </summary>
public sealed class UsuarioInput
{
    public string Codigo { get; init; } = string.Empty;

    public string Nombre { get; init; } = string.Empty;

    /// <summary>Clave de ingreso nueva. Vacía al modificar: se conserva la actual.</summary>
    public string Clave { get; init; } = string.Empty;

    /// <summary>Clave de correo nueva. Vacía al modificar: se conserva la actual.</summary>
    public string ClaveCorreo { get; init; } = string.Empty;

    public bool BorrarClaveCorreo { get; init; }

    public IReadOnlyCollection<Permission> Permisos { get; init; } = [];

    public bool EsAdministrador { get; init; }

    public bool Habilitado { get; init; }

    public string Funcion { get; init; } = string.Empty;

    public string Correo { get; init; } = string.Empty;

    public string Identificacion1 { get; init; } = string.Empty;

    public string Identificacion2 { get; init; } = string.Empty;

    public string Identificacion3 { get; init; } = string.Empty;

    public string TamanoFirma { get; init; } = string.Empty;

    public FormatoSeleccion FormatoSeleccion { get; init; } = FormatoSeleccion.CompletarNombre;

    public ModoIngreso ModoIngreso { get; init; } = ModoIngreso.Integrados;

    public Modulo? IngresoPredeterminado { get; init; }

    /// <summary>Imagen de firma nueva; <c>null</c> conserva la actual.</summary>
    public byte[]? NuevaFirma { get; init; }

    public bool QuitarFirma { get; init; }
}

/// <summary>Datos que necesitan las ventanas de usuarios.</summary>
/// <param name="NombresDeElementos">Nombre que el laboratorio dio a los elementos 1 a 10 y 16.</param>
/// <param name="PuedeUsarProcedenciasWeb">El usuario tiene el atributo de usuarios web.</param>
public sealed record UsuarioFormSettings(
    IReadOnlyDictionary<int, string> NombresDeElementos, bool PuedeUsarProcedenciasWeb);

/// <summary>Procedencia publicada en la web. No lleva su clave de acceso.</summary>
public sealed record ProcedenciaWebDto(string Codigo, string Nombre, string Cantidad, bool TieneAcceso);

/// <summary>Procedencia a publicar. Clase y no record para que el acceso no aparezca al convertirla en texto.</summary>
public sealed class ProcedenciaWebInput
{
    public string Codigo { get; init; } = string.Empty;

    public string Nombre { get; init; } = string.Empty;

    /// <summary>Cuarto campo del archivo (columna <c>#</c> del legacy).</summary>
    public string Cantidad { get; init; } = "0";

    /// <summary>Acceso nuevo. Vacío: se conserva el publicado.</summary>
    public string NuevoAcceso { get; init; } = string.Empty;
}
