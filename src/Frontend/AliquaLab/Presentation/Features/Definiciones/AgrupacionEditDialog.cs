using System.ComponentModel;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Definiciones;

/// <summary>Alta o modificación de una agrupación de centros. El código lo asigna el sistema.</summary>
public class AgrupacionEditDialog : DialogBase
{
    private readonly IDefinicionesBasicasService _definitions;
    private readonly TextBox _nameTextBox;
    private readonly TextBox _quotaTextBox;
    private readonly TextBox _locationTextBox;
    private readonly CheckedListBox _centroList;
    private readonly Label _messageLabel;
    private readonly List<string> _codes = [];

    public AgrupacionEditDialog(IDefinicionesBasicasService definitions, ILogger<AgrupacionEditDialog> logger)
        : base(logger)
    {
        _definitions = definitions;

        SuspendLayout();
        Name = "AgrupacionEditDialog";
        ClientSize = new Size(440, 480);

        _nameTextBox = AddText("_nameTextBox", "Nombre", 12, 50, 310);
        _quotaTextBox = AddText("_quotaTextBox", "Cupos", 40, 3, 60);
        _locationTextBox = AddText("_locationTextBox", "Ubicación", 68, 15, 150);
        Controls.Add(new Label { Text = "Centros (hasta 30)", Bounds = new Rectangle(12, 102, 300, 20) });
        _centroList = new CheckedListBox
        {
            Name = "_centroList",
            Bounds = new Rectangle(12, 124, 416, 260),
            CheckOnClick = true,
            IntegralHeight = false,
        };
        _messageLabel = new Label { Name = "_messageLabel", Bounds = new Rectangle(12, 390, 416, 46) };
        Controls.AddRange([_centroList, _messageLabel]);
        AddButtons("Guardar", 442, 428);

        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>Agrupación a modificar; <c>null</c> para crear una.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public AgrupacionCentros? Group { get; set; }

    /// <summary>Centros que se pueden agrupar.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public IReadOnlyList<CentroListItemDto> Centros { get; set; } = [];

    /// <summary>Código de la agrupación grabada.</summary>
    public string? SavedCode { get; private set; }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Text = Group is null ? "Nueva agrupación" : "Modificar agrupación";
        _nameTextBox.Text = Group?.Nombre ?? string.Empty;
        _quotaTextBox.Text = Group?.Cupos ?? string.Empty;
        _locationTextBox.Text = Group?.Ubicacion ?? string.Empty;

        var members = Group?.Centros ?? [];
        _codes.Clear();
        _centroList.Items.Clear();

        foreach (var centro in Centros)
        {
            _codes.Add(centro.Codigo);
            _centroList.Items.Add(
                $"{centro.Codigo} - {centro.Nombre}", members.Contains(centro.Codigo, StringComparer.OrdinalIgnoreCase));
        }

        // Los códigos sin centro se muestran para no perderlos al grabar.
        foreach (var code in members.Where(c => !_codes.Contains(c, StringComparer.OrdinalIgnoreCase)).ToList())
        {
            _codes.Add(code);
            _centroList.Items.Add($"{code} - (sin centro)", true);
        }
    }

    protected override void OnBusyChanged(bool busy)
    {
        _nameTextBox.Enabled = _quotaTextBox.Enabled = _locationTextBox.Enabled = _centroList.Enabled = !busy;

        if (Controls["_acceptButton"] is { } accept)
        {
            accept.Enabled = !busy;
        }
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    protected override bool TryCommit()
    {
        _ = SaveAsync();

        // El diálogo se cierra cuando la grabación termina bien.
        return false;
    }

    private async Task SaveAsync()
    {
        _messageLabel.Text = string.Empty;
        var group = new AgrupacionCentros
        {
            Codigo = Group?.Codigo ?? string.Empty,
            Nombre = _nameTextBox.Text,
            Cupos = _quotaTextBox.Text,
            Ubicacion = _locationTextBox.Text,
            Centros = CheckedCodes(),
        };
        var code = group.Codigo;

        var saved = await RunAsync(async cancellationToken =>
        {
            if (Group is null)
            {
                code = await _definitions.CreateGroupAsync(group, cancellationToken);
            }
            else
            {
                await _definitions.UpdateGroupAsync(group, cancellationToken);
            }
        });

        if (saved)
        {
            SavedCode = code;
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    /// <summary>Los marcados, conservando el orden en que estaban guardados.</summary>
    private List<string> CheckedCodes()
    {
        var marked = _centroList.CheckedIndices.Cast<int>().Select(i => _codes[i]).ToList();
        var kept = (Group?.Centros ?? []).Where(c => marked.Contains(c, StringComparer.OrdinalIgnoreCase)).ToList();

        return [.. kept, .. marked.Where(c => !kept.Contains(c, StringComparer.OrdinalIgnoreCase))];
    }

    private TextBox AddText(string name, string label, int top, int maxLength, int width)
    {
        Controls.Add(new Label { Text = label, Bounds = new Rectangle(12, top + 3, 100, 20) });
        var box = new TextBox { Name = name, Bounds = new Rectangle(118, top, width, 23), MaxLength = maxLength };
        Controls.Add(box);

        return box;
    }
}
