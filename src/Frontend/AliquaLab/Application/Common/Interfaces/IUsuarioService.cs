using AliquaLab.Application.Features.Usuarios.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>
/// Usuarios del laboratorio. Todo exige ser administrador y tener el módulo de usuarios. Las cuentas de soporte
/// (<c>admin = 2</c>) no se listan ni se pueden crear o modificar.
/// </summary>
/// <exception cref="Exceptions.ForbiddenAccessException">Cualquier operación sin ese acceso.</exception>
public interface IUsuarioService
{
    Task<UsuarioFormSettings> GetFormSettingsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UsuarioListItemDto>> ListAsync(CancellationToken cancellationToken = default);

    Task<UsuarioDto> GetAsync(string codigo, CancellationToken cancellationToken = default);

    Task CreateAsync(UsuarioInput input, CancellationToken cancellationToken = default);

    /// <summary>Modifica el usuario con el código de <paramref name="input"/>; el código no cambia.</summary>
    Task UpdateAsync(UsuarioInput input, CancellationToken cancellationToken = default);

    Task DeleteAsync(string codigo, CancellationToken cancellationToken = default);

    /// <summary>Genera el listado de usuarios en PDF (sin claves) y devuelve la ruta del archivo.</summary>
    Task<string> CreateListingAsync(CancellationToken cancellationToken = default);

    /// <summary>Procedencias publicadas en el servidor web. Exige además el atributo de usuarios web.</summary>
    Task<IReadOnlyList<ProcedenciaWebDto>> GetProcedenciasWebAsync(CancellationToken cancellationToken = default);

    /// <summary>Procedencias definidas en el laboratorio, sin acceso asignado.</summary>
    Task<IReadOnlyList<ProcedenciaWebDto>> GetProcedenciasLocalesAsync(CancellationToken cancellationToken = default);

    /// <summary>Reemplaza la lista publicada. Las procedencias nuevas deben traer su acceso.</summary>
    Task SaveProcedenciasWebAsync(
        IReadOnlyList<ProcedenciaWebInput> procedencias, CancellationToken cancellationToken = default);
}
