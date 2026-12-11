using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Formatos.Dtos;
using AliquaLab.Presentation.Features.Parametrizacion;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Formatos;

/// <summary>Formatos de las hojas de trabajo (reemplaza <c>Menu55_FormatoPlanillas</c>).</summary>
public class FormatoPlanillasForm : FormatoHojaFormBase<ConfiguracionPlanilla>
{
    private readonly IFormatoPlanillaService _service;

    public FormatoPlanillasForm(IFormatoPlanillaService service, ILogger<FormatoPlanillasForm> logger)
        : base(
            "FormatoPlanillasForm",
            "Formatos de planillas",
            [
                (HojaImpresa.PlanillaFormato1, "Hoja de trabajo, formato 1 (detalle abajo)"),
                (HojaImpresa.PlanillaFormato2, "Hoja de trabajo, formato 2 (detalle a la derecha)"),
            ],
            logger)
    {
        _service = service;
    }

    private protected override Task<OrigenesHoja> GetSourcesAsync(CancellationToken cancellationToken)
    {
        return _service.GetSourcesAsync(cancellationToken);
    }

    private protected override async Task<(IReadOnlyList<ElementoHoja> Elements, ConfiguracionPlanilla Settings)>
        GetFormatAsync(HojaImpresa sheet, CancellationToken cancellationToken)
    {
        var format = await _service.GetAsync(sheet, cancellationToken);

        return (format.Elementos, format.Configuracion);
    }

    private protected override Task SaveFormatAsync(
        HojaImpresa sheet, IReadOnlyList<ElementoHoja> elements, ConfiguracionPlanilla settings,
        CancellationToken cancellationToken)
    {
        return _service.SaveAsync(sheet, new FormatoPlanilla(elements, settings), cancellationToken);
    }

    private protected override void BuildSettings(FieldPanel<ConfiguracionPlanilla> panel)
    {
        panel.AddNumber(
            "_lines", "Líneas por página", s => s.LineasPorPagina, (s, v) => s with { LineasPorPagina = v }, 1, 999);
        panel.AddNumber(
            "_orderGap", "Separación entre órdenes", s => s.SeparacionOrdenes,
            (s, v) => s with { SeparacionOrdenes = v }, 0, 9);
        panel.AddChoice(
            "_positions", "Posiciones", s => s.PosicionesContinuas, (s, v) => s with { PosicionesContinuas = v },
            (true, "Continuas"), (false, "Absolutas"));
        panel.AddCheck("_own", "Formato propio", s => s.FormatoPropio, (s, v) => s with { FormatoPropio = v });
    }
}
