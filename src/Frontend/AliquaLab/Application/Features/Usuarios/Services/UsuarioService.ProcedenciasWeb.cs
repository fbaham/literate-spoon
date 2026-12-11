using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Web;
using AliquaLab.Application.Features.Usuarios.Dtos;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Application.Features.Usuarios.Services;

/// <summary>
/// Procedencias web (<c>Ventana_ProcedenciasWeb</c>): un archivo en el servidor FTP con una línea
/// <c>código;nombre;acceso;#</c> por procedencia. El acceso es una clave: no sale de este servicio.
/// </summary>
public sealed partial class UsuarioService
{
    /// <summary>Servidor configurado en <c>Integrations:Ftp</c>.</summary>
    public const string WebDestination = WebAccessFile.Destination;

    public const string WebDirectory = WebAccessFile.Directory;
    public const string WebFileName = "procedencias.lab";

    public async Task<IReadOnlyList<ProcedenciaWebDto>> GetProcedenciasWebAsync(
        CancellationToken cancellationToken = default)
    {
        EnsureWebUsers();

        return await WebAccessFile.ReadAsync(_files, WebFileName, cancellationToken);
    }

    public async Task<IReadOnlyList<ProcedenciaWebDto>> GetProcedenciasLocalesAsync(
        CancellationToken cancellationToken = default)
    {
        EnsureWebUsers();

        // El legacy les asignaba el acceso "código + 00"; aquí no se siembran claves predecibles.
        return (await _data.GetProcedenciasAsync(cancellationToken))
            .Select(p => new ProcedenciaWebDto(p.Codigo, p.Nombre, "0", TieneAcceso: false))
            .ToList();
    }

    public async Task SaveProcedenciasWebAsync(
        IReadOnlyList<ProcedenciaWebInput> procedencias, CancellationToken cancellationToken = default)
    {
        EnsureWebUsers();

        await WebAccessFile.PublishAsync(
            _files, WebFileName, procedencias, ("Cada procedencia", "La procedencia", "de la procedencia"),
            cancellationToken);

        _logger.LogInformation("Procedencias web publicadas por {Actor}: {Count}.", ActorCode(), procedencias.Count);
    }

    private void EnsureWebUsers()
    {
        EnsureAdministrator();

        if (!_authorization.HasPermission(Permission.UsuariosWeb))
        {
            throw new ForbiddenAccessException("No tiene permiso para gestionar usuarios web.");
        }
    }
}
