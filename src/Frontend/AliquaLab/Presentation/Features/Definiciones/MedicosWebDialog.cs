using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Usuarios.Dtos;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Definiciones;

/// <summary>Médicos con acceso web (reemplaza <c>Ventana_MedicosWeb</c>).</summary>
public class MedicosWebDialog : AccesosWebDialog
{
    private readonly IDefinicionesAdicionalesService _definitions;

    public MedicosWebDialog(IDefinicionesAdicionalesService definitions, ILogger<MedicosWebDialog> logger)
        : base(
            "MedicosWebDialog", "Médicos en web", "Agregar médicos",
            "Escriba el acceso de cada médico nuevo o quite los que no se publican.", logger)
    {
        _definitions = definitions;
    }

    protected override Task<IReadOnlyList<ProcedenciaWebDto>> GetPublishedAsync(CancellationToken cancellationToken)
    {
        return _definitions.GetMedicosWebAsync(cancellationToken);
    }

    protected override Task<IReadOnlyList<ProcedenciaWebDto>> GetLocalAsync(CancellationToken cancellationToken)
    {
        return _definitions.GetMedicosLocalesAsync(cancellationToken);
    }

    protected override Task PublishAsync(
        IReadOnlyList<ProcedenciaWebInput> items, CancellationToken cancellationToken)
    {
        return _definitions.SaveMedicosWebAsync(items, cancellationToken);
    }
}
