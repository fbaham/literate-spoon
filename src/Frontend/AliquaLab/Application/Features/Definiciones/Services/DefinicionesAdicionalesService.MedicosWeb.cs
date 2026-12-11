using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Web;
using AliquaLab.Application.Features.Usuarios.Dtos;
using AliquaLab.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Application.Features.Definiciones.Services;

/// <summary>
/// Médicos en web (<c>Ventana_MedicosWeb</c>): archivo <c>data/medicos.lab</c> del servidor FTP. Como las procedencias
/// web, exige administrador con el atributo de usuarios web.
/// </summary>
public sealed partial class DefinicionesAdicionalesService
{
    public const string WebFileName = "medicos.lab";

    public async Task<IReadOnlyList<ProcedenciaWebDto>> GetMedicosWebAsync(
        CancellationToken cancellationToken = default)
    {
        EnsureWebDoctors();

        return await WebAccessFile.ReadAsync(_files, WebFileName, cancellationToken);
    }

    public async Task<IReadOnlyList<ProcedenciaWebDto>> GetMedicosLocalesAsync(
        CancellationToken cancellationToken = default)
    {
        EnsureWebDoctors();

        // El legacy les asignaba el acceso "código + 00"; aquí no se siembran claves predecibles.
        return (await _data.ListElementsAsync(GrupoElemento.Medico, cancellationToken))
            .Select(m => new ProcedenciaWebDto(m.Codigo, m.Nombre, "0", TieneAcceso: false))
            .ToList();
    }

    public async Task SaveMedicosWebAsync(
        IReadOnlyList<ProcedenciaWebInput> medicos, CancellationToken cancellationToken = default)
    {
        EnsureWebDoctors();

        await WebAccessFile.PublishAsync(
            _files, WebFileName, medicos, ("Cada médico", "El médico", "del médico"), cancellationToken);

        _logger.LogInformation("Médicos web publicados por {Actor}: {Count}.", ActorCode(), medicos.Count);
    }

    private bool CanUseWebDoctors()
    {
        return _session.Current?.User.EsAdmin == true
            && _authorization.HasPermission(Permission.Elemento7)
            && _authorization.HasPermission(Permission.UsuariosWeb);
    }

    private void EnsureWebDoctors()
    {
        EnsureAccess(GrupoElemento.Medico);

        if (!CanUseWebDoctors())
        {
            throw new ForbiddenAccessException("No tiene permiso para gestionar usuarios web.");
        }
    }
}
