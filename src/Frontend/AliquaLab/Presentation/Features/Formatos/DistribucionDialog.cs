using System.ComponentModel;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Formatos.Dtos;
using AliquaLab.Presentation.Common.Dialogs;
using AliquaLab.Presentation.Features.Parametrizacion;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Formatos;

/// <summary>Distribución en el informe (reemplaza <c>Ventana_Distribucion</c>): la del formato o la general.</summary>
public class DistribucionDialog : DialogBase
{
    private readonly IFormatoInformeService _service;
    private readonly FieldPanel<DistribucionInforme> _fields = new("_layoutPanel");
    private readonly CheckBox _globalCheck;
    private readonly Button _saveButton;
    private readonly Label _messageLabel;

    public DistribucionDialog(IFormatoInformeService service, ILogger<DistribucionDialog> logger)
        : base(logger)
    {
        _service = service;

        SuspendLayout();
        Name = "DistribucionDialog";
        Text = "Distribución en el informe";
        ClientSize = new Size(560, 700);

        _globalCheck = new CheckBox
        {
            Name = "_globalCheck", Text = "Distribución general (única)", AutoSize = true, Location = new Point(12, 10),
        };
        _fields.Bounds = new Rectangle(12, 38, 536, 580);

        _fields.AddHeader("Posiciones (puntos desde arriba)");
        Number("_headerTop", "Posición encabezado", x => x.PosicionEncabezado, (x, v) => x with { PosicionEncabezado = v });
        Number("_bodyTop", "Posición cuerpo", x => x.PosicionCuerpo, (x, v) => x with { PosicionCuerpo = v });
        Number("_footerTop", "Posición pie de página", x => x.PosicionPie, (x, v) => x with { PosicionPie = v });
        Number("_lineGap", "Separación entre líneas", x => x.SeparacionLineas, (x, v) => x with { SeparacionLineas = v }, 0, 9);
        Number(
            "_examGap", "Separación entre exámenes", x => x.SeparacionExamenes,
            (x, v) => x with { SeparacionExamenes = v }, -9, 90);
        Number("_maxLines", "Máximo líneas de cuerpo", x => x.MaximoLineas, (x, v) => x with { MaximoLineas = v }, 0, 99);

        _fields.AddHeader("Líneas");
        _fields.AddCheck(
            "_letterheadLine", "Línea de separación membrete/encabezado",
            x => x.LineaMembrete, (x, v) => x with { LineaMembrete = v });
        Number(
            "_letterheadLineTop", "Posición", x => x.PosicionLineaMembrete,
            (x, v) => x with { PosicionLineaMembrete = v });
        _fields.AddCheck(
            "_headerLine", "Línea de separación encabezado/cuerpo",
            x => x.LineaEncabezado, (x, v) => x with { LineaEncabezado = v });
        Number(
            "_headerLineTop", "Posición", x => x.PosicionLineaEncabezado,
            (x, v) => x with { PosicionLineaEncabezado = v });
        _fields.AddCheck("_footerLine", "Línea pie de página", x => x.LineaPie, (x, v) => x with { LineaPie = v });
        Number("_footerLineTop", "Posición", x => x.PosicionLineaPie, (x, v) => x with { PosicionLineaPie = v });
        _fields.AddCheck(
            "_signature1", "Línea para firma 1", x => x.LineaFirma1, (x, v) => x with { LineaFirma1 = v });
        _fields.AddCheck(
            "_signature2", "Línea para firma 2", x => x.LineaFirma2, (x, v) => x with { LineaFirma2 = v });
        Number(
            "_signatureTop", "Posición líneas de firma", x => x.PosicionLineaFirma,
            (x, v) => x with { PosicionLineaFirma = v });
        Number(
            "_signatureWidth", "Ancho líneas de firma", x => x.AnchoLineaFirma,
            (x, v) => x with { AnchoLineaFirma = v });

        _messageLabel = new Label { Name = "_messageLabel", Bounds = new Rectangle(12, 624, 536, 34) };
        _saveButton = new Button { Name = "_saveButton", Text = "Guardar", Bounds = new Rectangle(362, 662, 90, 27) };
        var close = new Button
        {
            Name = "_closeButton", Text = "Cerrar", Bounds = new Rectangle(458, 662, 90, 27),
            DialogResult = DialogResult.Cancel,
        };
        close.Click += (_, _) => Close();
        CancelButton = close;
        Controls.AddRange([_globalCheck, _fields, _messageLabel, _saveButton, close]);

        _globalCheck.CheckedChanged += async (_, _) => await RunAsync(ReloadAsync);
        _saveButton.Click += async (_, _) => await SaveAsync();
        _fields.Enabled = false;
        _saveButton.Enabled = false;

        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>Número del formato cuya distribución se edita; se asigna antes de mostrar el diálogo.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Formato { get; set; }

    private int? Target => _globalCheck.Checked ? null : Formato;

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        Text = $"Distribución en el informe - formato {Formato}";
        await ReloadAsync(cancellationToken);
    }

    protected override void OnBusyChanged(bool busy)
    {
        _globalCheck.Enabled = !busy;
        _saveButton.Enabled = !busy && _fields.Enabled;
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    private void Number(
        string name, string label, Func<DistribucionInforme, int> get,
        Func<DistribucionInforme, int, DistribucionInforme> set, int minimum = 0, int maximum = 999)
    {
        _fields.AddNumber(name, label, get, set, minimum, maximum);
    }

    private async Task ReloadAsync(CancellationToken cancellationToken)
    {
        // Si la lectura falla no se debe guardar lo que quedó de la otra distribución.
        _fields.Enabled = false;
        _messageLabel.Text = string.Empty;
        var layout = await _service.GetLayoutAsync(Target, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _fields.Bind(layout);
        _fields.Enabled = true;
    }

    private async Task SaveAsync()
    {
        _messageLabel.Text = string.Empty;

        await RunAsync(async cancellationToken =>
        {
            await _service.SaveLayoutAsync(Target, _fields.Read(), cancellationToken);
            _messageLabel.ForeColor = SystemColors.ControlText;
            _messageLabel.Text = "Distribución guardada.";
        });
    }
}
