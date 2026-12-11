using AliquaLab.Application.Common.Security;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Permisos del usuario de la sesión actual. Sin sesión no hay ningún permiso ni módulo.</summary>
public interface IAuthorizationService
{
    /// <summary>Indica si el perfil del usuario concede el atributo.</summary>
    bool HasPermission(Permission permission);

    /// <summary>Indica si el usuario puede abrir el módulo.</summary>
    bool CanAccess(Modulo module);

    /// <summary>Módulos del menú habilitados para el usuario.</summary>
    IReadOnlySet<Modulo> GetEnabledModules();

    /// <summary>Exige acceso al módulo.</summary>
    /// <exception cref="Exceptions.ForbiddenAccessException">El usuario no puede abrirlo.</exception>
    void EnsureCanAccess(Modulo module);
}
