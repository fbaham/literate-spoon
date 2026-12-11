using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Usuarios.Dtos;
using AliquaLab.Application.Features.Usuarios.Validation;
using FluentValidation;
using Microsoft.Extensions.Logging;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.Usuarios.Services;

/// <summary>
/// Usuarios con las reglas de <c>Menu66_Usuarios</c> y <c>Ventana_ProcedenciasWeb</c>. A diferencia del legacy, solo
/// los administradores entran (antes cada usuario podía editar su propia ficha), las claves no se muestran y no se
/// porta el borrado masivo de usuarios.
/// </summary>
public sealed partial class UsuarioService : IUsuarioService
{
    private const int AdministratorLevel = 1;
    private const int SupportLevel = 2;

    /// <summary>Con menos caracteres el ingreso rechaza a un administrador.</summary>
    private const int AdministratorMinimumPasswordLength = 4;

    private const int ProfileLength = 100;

    private static readonly int[] NamedElements = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 16];

    private readonly IUsuarioData _data;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILookupService _lookups;
    private readonly ICurrentSession _session;
    private readonly IAuthorizationService _authorization;
    private readonly IValidator<UsuarioInput> _validator;
    private readonly IFileTransfer _files;
    private readonly IPdfService _pdf;
    private readonly TimeProvider _timeProvider;
    private readonly ClinicalCalendar _calendar;
    private readonly ILogger<UsuarioService> _logger;

    public UsuarioService(
        IUsuarioData data,
        IPasswordHasher passwordHasher,
        ILookupService lookups,
        ICurrentSession session,
        IAuthorizationService authorization,
        IValidator<UsuarioInput> validator,
        IFileTransfer files,
        IPdfService pdf,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        ILogger<UsuarioService> logger)
    {
        _data = data;
        _passwordHasher = passwordHasher;
        _lookups = lookups;
        _session = session;
        _authorization = authorization;
        _validator = validator;
        _files = files;
        _pdf = pdf;
        _timeProvider = timeProvider;
        _calendar = calendar;
        _logger = logger;
    }

    public async Task<UsuarioFormSettings> GetFormSettingsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAdministrator();

        var names = new Dictionary<int, string>();

        foreach (var number in NamedElements)
        {
            names[number] = await _lookups.GetElementLabelAsync(number, cancellationToken);
        }

        return new UsuarioFormSettings(names, _authorization.HasPermission(Permission.UsuariosWeb));
    }

    public async Task<IReadOnlyList<UsuarioListItemDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        EnsureAdministrator();

        var users = await _data.ListAsync(cancellationToken);

        return users
            .Select(u => new UsuarioListItemDto(
                u.Codigo, u.Nombre, u.Funcion, u.NivelAdministrador >= AdministratorLevel, u.Habilitado, u.Correo))
            .ToList();
    }

    public async Task<UsuarioDto> GetAsync(string codigo, CancellationToken cancellationToken = default)
    {
        EnsureAdministrator();

        var user = await FindRequiredAsync(codigo, cancellationToken);
        var mode = user.Ingresos / 10 * 10;
        var format = user.Ingresos % 10;

        return new UsuarioDto
        {
            Codigo = user.Codigo,
            Nombre = user.Nombre,
            Permisos = ReadProfile(user.Perfil),
            EsAdministrador = user.NivelAdministrador >= AdministratorLevel,
            Habilitado = user.Habilitado,
            Funcion = user.Funcion.Trim().ToUpperInvariant(),
            Correo = user.Correo,
            Identificacion1 = user.Registro1,
            Identificacion2 = user.Registro2,
            Identificacion3 = user.Registro3,
            TamanoFirma = user.Formato.Trim(),
            FormatoSeleccion = Enum.IsDefined((FormatoSeleccion)format)
                ? (FormatoSeleccion)format
                : FormatoSeleccion.CompletarNombre,
            ModoIngreso = Enum.IsDefined((ModoIngreso)mode) ? (ModoIngreso)mode : ModoIngreso.SinDefinir,
            IngresoPredeterminado = UsuarioInputValidator.StartupModules.Contains((Modulo)user.Predeterminado)
                ? (Modulo)user.Predeterminado
                : null,
            TieneClaveCorreo = user.TieneClaveCorreo,
            Firma = SignatureId(user.Ubicacion) is { } id
                ? await _data.FindSignatureAsync(id, cancellationToken)
                : null,
            EsUsuarioActual = IsCurrentUser(user.Codigo),
        };
    }

    public async Task CreateAsync(UsuarioInput input, CancellationToken cancellationToken = default)
    {
        EnsureAdministrator();
        await ValidateAsync(input, cancellationToken);

        if (input.Clave.Length == 0)
        {
            throw Invalid(nameof(input.Clave), "Falta la clave.");
        }

        EnsureAdministratorPassword(input, input.Clave.Length);

        var write = ToWrite(input, input.Codigo.Trim());
        await _data.CreateAsync(write, cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation("Usuario {UserCode} creado por {Actor}.", write.User.Codigo, ActorCode());
    }

    public async Task UpdateAsync(UsuarioInput input, CancellationToken cancellationToken = default)
    {
        EnsureAdministrator();
        await ValidateAsync(input, cancellationToken);

        var current = await FindRequiredAsync(input.Codigo, cancellationToken);

        if (IsCurrentUser(current.Codigo))
        {
            if (!input.Habilitado)
            {
                throw Invalid(nameof(input.Habilitado), "No puede deshabilitar su propio usuario.");
            }

            if (!input.EsAdministrador || !input.Permisos.Contains(Permission.Usuarios))
            {
                throw Invalid(
                    nameof(input.EsAdministrador),
                    "No puede quitarse el rol de administrador ni el atributo de usuarios.");
            }
        }

        EnsureAdministratorPassword(input, input.Clave.Length > 0 ? input.Clave.Length : current.LargoClave);

        await _data.UpdateAsync(ToWrite(input, current.Codigo), cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation("Usuario {UserCode} modificado por {Actor}.", current.Codigo, ActorCode());
    }

    public async Task DeleteAsync(string codigo, CancellationToken cancellationToken = default)
    {
        EnsureAdministrator();

        var user = await FindRequiredAsync(codigo, cancellationToken);

        if (IsCurrentUser(user.Codigo))
        {
            throw Invalid(nameof(codigo), "No puede eliminar su propio usuario.");
        }

        await _data.DeleteAsync(user.Codigo, cancellationToken);
        _lookups.Invalidate();
        _logger.LogInformation("Usuario {UserCode} eliminado por {Actor}.", user.Codigo, ActorCode());
    }

    /// <summary><c>usuariosL.perfil</c>: 100 caracteres '0'/'1'; 69 a 98 siempre '0' y el 100 siempre '1'.</summary>
    private static string WriteProfile(IReadOnlyCollection<Permission> permissions)
    {
        var profile = new string('0', ProfileLength).ToCharArray();

        foreach (var permission in permissions)
        {
            profile[(int)permission - 1] = '1';
        }

        profile[ProfileLength - 1] = '1';

        return new string(profile);
    }

    private static IReadOnlySet<Permission> ReadProfile(string profile)
    {
        return Enum.GetValues<Permission>()
            .Where(p => (int)p <= profile.Length && profile[(int)p - 1] == '1')
            .ToHashSet();
    }

    private static long? SignatureId(string location)
    {
        return location.StartsWith('#')
            && long.TryParse(location.AsSpan(1), NumberStyles.None, CultureInfo.InvariantCulture, out var id)
                ? id
                : null;
    }

    private static ValidationException Invalid(string property, string message)
    {
        return new ValidationException([new ValidationError(property, message)]);
    }

    private static void EnsureAdministratorPassword(UsuarioInput input, int passwordLength)
    {
        if (input.EsAdministrador && passwordLength < AdministratorMinimumPasswordLength)
        {
            throw Invalid(nameof(input.Clave), "La clave de un administrador necesita al menos 4 caracteres.");
        }
    }

    private async Task ValidateAsync(UsuarioInput input, CancellationToken cancellationToken)
    {
        await _validator.ValidateRequestAsync(input, cancellationToken);

        // Como el legacy: la planilla de selección no es compatible con la valorización.
        if (input.FormatoSeleccion == FormatoSeleccion.Planilla && await _data.UsesPricingAsync(cancellationToken))
        {
            throw Invalid(
                nameof(input.FormatoSeleccion),
                "La planilla de selección solo se puede usar si no se utiliza la valorización de prestaciones.");
        }
    }

    private UsuarioWrite ToWrite(UsuarioInput input, string code)
    {
        return new UsuarioWrite
        {
            User = new UsuarioRecord
            {
                Codigo = code,
                Nombre = input.Nombre.Trim(),
                Perfil = WriteProfile(input.Permisos),
                NivelAdministrador = input.EsAdministrador ? AdministratorLevel : 0,
                Habilitado = input.Habilitado,
                Funcion = input.Funcion,
                Correo = input.Correo.Trim(),
                Registro1 = input.Identificacion1,
                Registro2 = input.Identificacion2,
                Registro3 = input.Identificacion3,
                Formato = input.TamanoFirma,
                Ingresos = (int)input.ModoIngreso + (int)input.FormatoSeleccion,
                Predeterminado = input.IngresoPredeterminado is { } module ? (int)module : 0,
            },
            StoredPassword = input.Clave.Length > 0 ? _passwordHasher.Hash(input.Clave) : null,
            MailPassword = input.BorrarClaveCorreo ? string.Empty
                : input.ClaveCorreo.Length > 0 ? input.ClaveCorreo
                : null,
            Signature = input.QuitarFirma ? null : input.NuevaFirma,
            RemoveSignature = input.QuitarFirma,
        };
    }

    private async Task<UsuarioRecord> FindRequiredAsync(string codigo, CancellationToken cancellationToken)
    {
        var user = string.IsNullOrWhiteSpace(codigo) ? null : await _data.FindAsync(codigo.Trim(), cancellationToken);

        return user is null || user.NivelAdministrador >= SupportLevel
            ? throw new NotFoundException("No se encontró el usuario.")
            : user;
    }

    private bool IsCurrentUser(string codigo)
    {
        return string.Equals(codigo.Trim(), ActorCode().Trim(), StringComparison.OrdinalIgnoreCase);
    }

    private string ActorCode()
    {
        return _session.Current?.User.Codigo ?? string.Empty;
    }

    private void EnsureAdministrator()
    {
        _authorization.EnsureCanAccess(Modulo.Usuarios);

        if (_session.Current?.User.EsAdmin != true)
        {
            throw new ForbiddenAccessException("Solo un administrador puede gestionar usuarios.");
        }
    }
}
