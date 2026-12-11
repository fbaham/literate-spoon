namespace AliquaLab.Domain.Entities;

/// <summary>Usuario del laboratorio (<c>usuariosL</c>). No lleva la clave de acceso.</summary>
public sealed class Usuario
{
    /// <summary>Valor de <c>funcion</c> de los especialistas.</summary>
    private const string FuncionEspecialista = "E";

    /// <summary>Código de hasta 5 caracteres (<c>codigo</c>); es lo que se registra en <c>ingresosL</c>.</summary>
    public required string Codigo { get; init; }

    /// <summary>Nombre con el que se inicia sesión (<c>nombre</c>).</summary>
    public required string Nombre { get; init; }

    /// <summary>Cadena de marcas '0'/'1' por posición, una por opción del menú (<c>perfil</c>).</summary>
    public string Perfil { get; init; } = string.Empty;

    /// <summary>Solo entra quien tiene <c>habilitado = 1</c>.</summary>
    public bool Habilitado { get; init; }

    /// <summary>Cargo (<c>funcion</c>): A, TM, QF, E, DT, CT, S o vacío.</summary>
    public string Funcion { get; init; } = string.Empty;

    public string Correo { get; init; } = string.Empty;

    /// <summary>Nivel (<c>admin</c>): 0 usuario, 1 administrador, 2 soporte.</summary>
    public int NivelAdministrador { get; init; }

    /// <summary><c>Class4.EsAdmin</c>: nivel mayor que 0 (incluye soporte).</summary>
    public bool EsAdmin => NivelAdministrador > 0;

    /// <summary><c>Class4.EsSoporte</c>: nivel mayor que 1.</summary>
    public bool EsSoporte => NivelAdministrador > 1;

    /// <summary><c>Class4.EsEspecialista</c>. Sin distinguir mayúsculas ni espacios finales, como la comparación SQL.</summary>
    public bool EsEspecialista =>
        string.Equals(Funcion.TrimEnd(' '), FuncionEspecialista, StringComparison.OrdinalIgnoreCase);
}
