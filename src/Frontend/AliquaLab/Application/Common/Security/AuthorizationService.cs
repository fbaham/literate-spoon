using System.Collections.Frozen;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Domain.Entities;

namespace AliquaLab.Application.Common.Security;

/// <summary>
/// Permisos del usuario de la sesión, con las reglas del menú principal de Neolab
/// (<c>Menu00_Base.LeerAtributosB</c>): un módulo se habilita si el usuario tiene al menos uno de sus atributos; los de
/// configuración y equipos dependen solo de <c>usuariosL.admin</c> y la ayuda está siempre disponible.
/// </summary>
/// <remarks>
/// A diferencia del legacy: no hay nombres de usuario con privilegios propios, y una posición que falta en un perfil
/// corto se considera denegada (el legacy mostraba algunos módulos en ese caso).
/// </remarks>
public sealed class AuthorizationService : IAuthorizationService
{
    private static readonly FrozenDictionary<Modulo, Permission[]> RequiredPermissions =
        new Dictionary<Modulo, Permission[]>
        {
            [Modulo.Citaciones] = Range(Permission.CitacionesIngreso, Permission.CitacionesEliminacion),
            [Modulo.Cotizaciones] = Range(Permission.CotizacionesIngreso, Permission.CotizacionesEliminacion),
            [Modulo.TomaMuestras] = [Permission.TomaRecepcionMuestras],
            [Modulo.RecepcionMuestras] = [Permission.TomaRecepcionMuestras],
            [Modulo.Atencion] = Range(Permission.OrdenesIngreso, Permission.Pagos),
            [Modulo.Transferencias] = [Permission.Transferencias],
            [Modulo.Respaldos] = [Permission.RespaldosGeneracion, Permission.RespaldosRecuperacion],
            [Modulo.Intercambios] = [Permission.PeriodosCreacion],
            [Modulo.AuditoriaSesiones] = [Permission.AuditoriaSesiones],
            [Modulo.EstadisticaGeneral] = [Permission.EstadisticaGeneral],
            [Modulo.EstadisticaEspecifica] = [Permission.EstadisticaEspecifica],
            [Modulo.EstadisticaValorizada] = [Permission.EstadisticaValorizada],
            [Modulo.ControlCalidad] = [Permission.ControlCalidad],
            [Modulo.FormatoInformes] = [Permission.FormatosInformes],
            [Modulo.FormatoPlanillas] = [Permission.FormatosPlanillas],
            [Modulo.FormatoListados] = [Permission.FormatosListados],
            [Modulo.FormatoEtiquetas] = [Permission.FormatosEtiquetas],
            [Modulo.FormatoComprobantes] = [Permission.FormatosRecibos],
            [Modulo.DefinicionesBasicas] = [Permission.Elemento1],
            [Modulo.DefinicionesConstituyentes] =
                [Permission.Elemento2, Permission.Elemento3, Permission.Elemento4, Permission.TiposMuestra],
            [Modulo.DefinicionesAdicionales] = Range(Permission.Elemento5, Permission.Elemento7),
            [Modulo.DefinicionesComplementarias] = Range(Permission.Elemento8, Permission.Elemento16),
            [Modulo.DefinicionesCostos] = [Permission.ElementosCostos],
            [Modulo.Usuarios] = [Permission.Usuarios],
            [Modulo.Pacientes] = [Permission.Pacientes],
            [Modulo.PrestacionesDefinicion] =
                Range(Permission.PrestacionesDefinicion, Permission.PrestacionesFormatoPlanilla),
            [Modulo.PrestacionesValorizacion] = [Permission.PrestacionesValorizacion],
        }.ToFrozenDictionary();

    private readonly ICurrentSession _session;

    public AuthorizationService(ICurrentSession session)
    {
        _session = session;
    }

    public bool HasPermission(Permission permission)
    {
        return _session.Current is { } session && Has(session.User, permission);
    }

    public bool CanAccess(Modulo module)
    {
        if (_session.Current is not { } session)
        {
            return false;
        }

        return module switch
        {
            Modulo.Ayuda => true,
            Modulo.ParametrizacionSistema or Modulo.ParametrizacionLocal or Modulo.Soporte
                or Modulo.ConexionEquipos or Modulo.ComunicacionEquipos => session.User.EsAdmin,
            _ => RequiredPermissions.TryGetValue(module, out var permissions)
                && permissions.Any(permission => Has(session.User, permission)),
        };
    }

    public IReadOnlySet<Modulo> GetEnabledModules()
    {
        return Enum.GetValues<Modulo>().Where(CanAccess).ToFrozenSet();
    }

    public void EnsureCanAccess(Modulo module)
    {
        if (!CanAccess(module))
        {
            throw new ForbiddenAccessException("No tiene permiso para usar este módulo.");
        }
    }

    private static bool Has(Usuario user, Permission permission)
    {
        var index = (int)permission - 1;

        return index >= 0 && index < user.Perfil.Length && user.Perfil[index] == '1';
    }

    private static Permission[] Range(Permission first, Permission last)
    {
        return Enumerable.Range((int)first, last - first + 1).Select(position => (Permission)position).ToArray();
    }
}
