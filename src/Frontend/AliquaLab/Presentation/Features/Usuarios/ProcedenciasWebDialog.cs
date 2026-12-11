using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Usuarios.Dtos;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Usuarios;

/// <summary>Procedencias con acceso web (reemplaza <c>Ventana_ProcedenciasWeb</c>).</summary>
public class ProcedenciasWebDialog : AccesosWebDialog
{
    private readonly IUsuarioService _users;

    public ProcedenciasWebDialog(IUsuarioService users, ILogger<ProcedenciasWebDialog> logger)
        : base(
            "ProcedenciasWebDialog", "Procedencias web", "Agregar procedencias",
            "Escriba el acceso de cada procedencia nueva o quite las que no se publican.", logger)
    {
        _users = users;
    }

    protected override Task<IReadOnlyList<ProcedenciaWebDto>> GetPublishedAsync(CancellationToken cancellationToken)
    {
        return _users.GetProcedenciasWebAsync(cancellationToken);
    }

    protected override Task<IReadOnlyList<ProcedenciaWebDto>> GetLocalAsync(CancellationToken cancellationToken)
    {
        return _users.GetProcedenciasLocalesAsync(cancellationToken);
    }

    protected override Task PublishAsync(
        IReadOnlyList<ProcedenciaWebInput> items, CancellationToken cancellationToken)
    {
        return _users.SaveProcedenciasWebAsync(items, cancellationToken);
    }
}
