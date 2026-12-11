using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Formatos.Dtos;
using AliquaLab.Presentation.Features.Parametrizacion;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Formatos;

/// <summary>Formato del listado resumen (reemplaza <c>Menu56_FormatoListados</c>).</summary>
public class FormatoListadosForm : FormatoHojaFormBase<ConfiguracionListado>
{
    private readonly IFormatoListadoService _service;

    public FormatoListadosForm(IFormatoListadoService service, ILogger<FormatoListadosForm> logger)
        : base("FormatoListadosForm", "Formato de listados", [(HojaImpresa.Listado, "Listado resumen")], logger)
    {
        _service = service;
    }

    private protected override Task<OrigenesHoja> GetSourcesAsync(CancellationToken cancellationToken)
    {
        return _service.GetSourcesAsync(cancellationToken);
    }

    private protected override async Task<(IReadOnlyList<ElementoHoja> Elements, ConfiguracionListado Settings)>
        GetFormatAsync(HojaImpresa sheet, CancellationToken cancellationToken)
    {
        var format = await _service.GetAsync(cancellationToken);

        return (format.Elementos, format.Configuracion);
    }

    private protected override Task SaveFormatAsync(
        HojaImpresa sheet, IReadOnlyList<ElementoHoja> elements, ConfiguracionListado settings,
        CancellationToken cancellationToken)
    {
        return _service.SaveAsync(new FormatoListado(elements, settings), cancellationToken);
    }

    private protected override void BuildSettings(FieldPanel<ConfiguracionListado> panel)
    {
        panel.AddText(
            "_title", "Título", s => s.Titulo, (s, v) => v == s.Titulo.Trim() ? s : s with { Titulo = v }, 50);
        panel.AddNumber(
            "_lines", "Líneas por página", s => s.LineasPorPagina, (s, v) => s with { LineasPorPagina = v }, 1, 999);
        panel.AddNumber(
            "_patientGap", "Separación entre pacientes", s => s.SeparacionPacientes,
            (s, v) => s with { SeparacionPacientes = v }, 0, 9);
        panel.AddNumber("_lineHeight", "Alto de línea", s => s.AltoLinea, (s, v) => s with { AltoLinea = v }, 1, 99);
    }
}
