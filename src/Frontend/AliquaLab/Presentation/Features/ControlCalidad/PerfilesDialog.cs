using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Features.ControlCalidad.Dtos;
using AliquaLab.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.ControlCalidad;

/// <summary>
/// Perfiles de controles (hasta 50 exámenes) y las etiquetas de código de barras de cada lote de un perfil (reemplaza
/// <c>Ventana_Perfiles</c>). Imprimir una etiqueta usa la impresora de etiquetas de la estación.
/// </summary>
public class PerfilesDialog : CalidadDialogBase
{
    private static readonly string[] Levels = ["Normal", "Patológico", "Patológico Bajo", "Patológico Alto"];

    private readonly IControlCalidadService _service;
    private readonly ICurrentSession _session;

    private readonly DataGridView _profileGrid;
    private readonly TextBox _profileName;
    private readonly CheckedListBox _profileExams;
    private readonly List<string> _examCodes = [];
    private IReadOnlyList<PerfilControlDto> _profiles = [];
    private string? _profileCode;

    private readonly DataGridView _labelGrid;
    private readonly ComboBox _labelProfile;
    private readonly ComboBox _labelLevel;
    private readonly TextBox _labelLote;
    private readonly TextBox _labelBarcode;
    private IReadOnlyList<EtiquetaControlDto> _labels = [];
    private string? _labelCode;

    public PerfilesDialog(IControlCalidadService service, ICurrentSession session, ILogger<PerfilesDialog> logger)
        : base(logger, "PerfilesDialog", "Control de Calidad - Perfiles", new Size(860, 620))
    {
        _service = service;
        _session = session;

        SuspendLayout();
        var tabs = new TabControl { Name = "_tabs", Bounds = new Rectangle(8, 8, 844, 566) };
        var profilePage = new TabPage("Perfiles");
        var labelPage = new TabPage("Etiquetas");
        tabs.TabPages.AddRange([profilePage, labelPage]);
        Controls.Add(tabs);

        _profileGrid = CalidadUi.AddGrid(profilePage, "_profileGrid", new Rectangle(10, 10, 816, 150));
        CalidadUi.AddColumn(_profileGrid, "Código", 80);
        CalidadUi.AddColumn(_profileGrid, "Nombre", 400);
        CalidadUi.AddColumn(_profileGrid, "Exámenes", 80);
        CalidadUi.AddLabel(profilePage, "Nombre", 10, 172, 55);
        _profileName = CalidadUi.AddText(profilePage, "_profileName", 68, 172, 300, 50);
        CalidadUi.AddLabel(profilePage, "Exámenes del perfil (hasta 50)", 10, 202, 250);
        _profileExams = new CheckedListBox
        {
            Name = "_profileExams",
            Bounds = new Rectangle(10, 226, 816, 240),
            CheckOnClick = true,
            IntegralHeight = false,
        };
        profilePage.Controls.Add(_profileExams);
        CalidadUi.AddButton(profilePage, "_profileNewButton", "Nuevo", 10, 476);
        CalidadUi.AddButton(profilePage, "_profileSaveButton", "Guardar", 106, 476);
        CalidadUi.AddButton(profilePage, "_profileDeleteButton", "Eliminar", 202, 476);

        _labelGrid = CalidadUi.AddGrid(labelPage, "_labelGrid", new Rectangle(10, 10, 816, 230));
        CalidadUi.AddColumn(_labelGrid, "Código", 80);
        CalidadUi.AddColumn(_labelGrid, "Perfil", 300);
        CalidadUi.AddColumn(_labelGrid, "Nivel", 130);
        CalidadUi.AddColumn(_labelGrid, "Código de barras", 150);
        CalidadUi.AddLabel(labelPage, "Perfil", 10, 256, 40);
        _labelProfile = CalidadUi.AddCombo(labelPage, "_labelProfile", 56, 256, 300);
        CalidadUi.AddLabel(labelPage, "N° de lote", 372, 256, 70);
        _labelLote = CalidadUi.AddText(labelPage, "_labelLote", 446, 256, 100, 6);
        CalidadUi.AddButton(labelPage, "_suggestButton", "Sugerir", 556, 253);
        CalidadUi.AddLabel(labelPage, "Nivel", 10, 292, 40);
        _labelLevel = new ComboBox { Name = "_labelLevel", DropDownStyle = ComboBoxStyle.DropDown, Bounds = new Rectangle(56, 292, 150, 23) };
        _labelLevel.Items.AddRange(Levels);
        _labelLevel.Text = Levels[0];
        labelPage.Controls.Add(_labelLevel);
        CalidadUi.AddLabel(labelPage, "Código de barras", 222, 292, 110);
        _labelBarcode = CalidadUi.AddText(labelPage, "_labelBarcode", 336, 292, 120, 8);
        CalidadUi.AddButton(labelPage, "_labelNewButton", "Nueva", 10, 336);
        CalidadUi.AddButton(labelPage, "_labelSaveButton", "Guardar", 106, 336);
        CalidadUi.AddButton(labelPage, "_labelDeleteButton", "Eliminar", 202, 336);
        CalidadUi.AddButton(labelPage, "_labelPrintButton", "Imprimir", 298, 336);
        CalidadUi.AddLabel(
            labelPage, "El código de barras lleva el prefijo del nivel (01, 02 o 03) y 6 dígitos del lote. Imprimir usa la impresora de etiquetas de la estación.",
            10, 376, 810);

        ResumeLayout(false);
        PerformLayout();

        Find<Button>("_profileNewButton").Click += (_, _) => NewProfile();
        Find<Button>("_profileSaveButton").Click += async (_, _) => await SaveProfileAsync();
        Find<Button>("_profileDeleteButton").Click += async (_, _) => await DeleteProfileAsync();
        Find<Button>("_suggestButton").Click += async (_, _) => await SuggestAsync();
        Find<Button>("_labelNewButton").Click += (_, _) => NewLabel();
        Find<Button>("_labelSaveButton").Click += async (_, _) => await SaveLabelAsync();
        Find<Button>("_labelDeleteButton").Click += async (_, _) => await DeleteLabelAsync();
        Find<Button>("_labelPrintButton").Click += async (_, _) => await PrintAsync();
        _profileGrid.SelectionChanged += (_, _) => ShowProfile();
        _labelGrid.SelectionChanged += (_, _) => ShowLabel();
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var exams = await _service.GetExamsAsync(null, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _examCodes.Clear();
        _profileExams.Items.Clear();

        foreach (var exam in exams)
        {
            _examCodes.Add(exam.Codigo);
            _profileExams.Items.Add($"{exam.Codigo} - {exam.Nombre}");
        }

        await ReloadAsync(cancellationToken);
    }

    private T Find<T>(string name)
        where T : Control
    {
        return (T)Controls.Find(name, true)[0];
    }

    private async Task ReloadAsync(CancellationToken cancellationToken)
    {
        _profiles = await _service.GetProfilesAsync(cancellationToken);
        _labels = await _service.GetLabelsAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _profileGrid.Rows.Clear();

        foreach (var profile in _profiles)
        {
            _profileGrid.Rows.Add(profile.Codigo, profile.Nombre, profile.Examenes.Count);
        }

        CalidadUi.Fill(_labelProfile, _profiles.Select(p => new LookupItem(p.Codigo, p.Nombre)));
        _labelGrid.Rows.Clear();

        foreach (var label in _labels)
        {
            _labelGrid.Rows.Add(label.Codigo, label.PerfilNombre, label.Nivel, label.CodigoBarra);
        }

        ShowMessage($"Perfiles: {_profiles.Count}. Etiquetas: {_labels.Count}.");
    }

    private void ShowProfile()
    {
        if (_profileGrid.SelectedRows.Count == 0 || _profileGrid.SelectedRows[0].Index >= _profiles.Count)
        {
            return;
        }

        var profile = _profiles[_profileGrid.SelectedRows[0].Index];
        _profileCode = profile.Codigo;
        _profileName.Text = profile.Nombre;

        for (var i = 0; i < _profileExams.Items.Count; i++)
        {
            _profileExams.SetItemChecked(i, profile.Examenes.Any(e => string.Equals(e.Codigo, _examCodes[i], StringComparison.OrdinalIgnoreCase)));
        }
    }

    private void NewProfile()
    {
        _profileCode = null;
        _profileGrid.ClearSelection();
        _profileName.Text = string.Empty;

        for (var i = 0; i < _profileExams.Items.Count; i++)
        {
            _profileExams.SetItemChecked(i, false);
        }
    }

    private async Task SaveProfileAsync()
    {
        var marked = _profileExams.CheckedIndices.Cast<int>().Select(i => _examCodes[i]).ToList();
        var current = _profiles.FirstOrDefault(p => p.Codigo == _profileCode);

        // Conserva el orden en que estaban los exámenes del perfil y agrega los nuevos al final.
        var kept = current is null
            ? []
            : current.Examenes.Select(e => e.Codigo).Where(c => marked.Contains(c, StringComparer.OrdinalIgnoreCase)).ToList();
        var input = new PerfilControlInput(
            _profileCode, _profileName.Text, [.. kept, .. marked.Where(c => !kept.Contains(c, StringComparer.OrdinalIgnoreCase))]);
        var code = string.Empty;

        if (await RunAsync(async token =>
            {
                code = await _service.SaveProfileAsync(input, token);
                await ReloadAsync(token);
            }))
        {
            _profileCode = code;
            ShowMessage($"Perfil {code} guardado.");
        }
    }

    private async Task DeleteProfileAsync()
    {
        if (_profileCode is not { } code)
        {
            ShowMessage("Elija el perfil que se elimina.");
            return;
        }

        if (!Confirm("Eliminar perfil", $"Se elimina el perfil {code}."))
        {
            return;
        }

        if (await RunAsync(async token =>
            {
                await _service.DeleteProfileAsync(code, token);
                await ReloadAsync(token);
            }))
        {
            _profileCode = null;
            ShowMessage($"Perfil {code} eliminado.");
        }
    }

    private void ShowLabel()
    {
        if (_labelGrid.SelectedRows.Count == 0 || _labelGrid.SelectedRows[0].Index >= _labels.Count)
        {
            return;
        }

        var label = _labels[_labelGrid.SelectedRows[0].Index];
        _labelCode = label.Codigo;
        CalidadUi.Select(_labelProfile, label.Perfil);
        _labelLevel.Text = label.Nivel;
        _labelBarcode.Text = label.CodigoBarra;
        _labelLote.Text = label.CodigoBarra.Length > 2 ? label.CodigoBarra[2..] : string.Empty;
    }

    private void NewLabel()
    {
        _labelCode = null;
        _labelGrid.ClearSelection();
        _labelLote.Text = string.Empty;
        _labelBarcode.Text = string.Empty;
    }

    private async Task SuggestAsync()
    {
        var lote = _labelLote.Text;

        await RunAsync(async token =>
        {
            var suggestion = await _service.SuggestLabelAsync(lote, token);
            token.ThrowIfCancellationRequested();

            if (suggestion is null)
            {
                ShowMessage("El lote debe ser numérico (hasta 6 dígitos).");
                return;
            }

            if (suggestion.Nivel.Length > 0)
            {
                _labelLevel.Text = suggestion.Nivel;
            }

            var prefix = suggestion.Prefijo ?? AliquaLab.Domain.Services.ControlCalidadEstadistica.PrefijoCodigoBarra(_labelLevel.Text);
            _labelBarcode.Text = (prefix ?? string.Empty) + suggestion.Lote;
        });
    }

    private async Task SaveLabelAsync()
    {
        var input = new EtiquetaControlInput(_labelCode, CalidadUi.Code(_labelProfile), _labelLevel.Text, _labelBarcode.Text);
        var code = string.Empty;

        if (await RunAsync(async token =>
            {
                code = await _service.SaveLabelAsync(input, token);
                await ReloadAsync(token);
            }))
        {
            _labelCode = code;
            ShowMessage($"Etiqueta {code} guardada.");
        }
    }

    private async Task DeleteLabelAsync()
    {
        if (_labelCode is not { } code)
        {
            ShowMessage("Elija la etiqueta que se elimina.");
            return;
        }

        if (!Confirm("Eliminar etiqueta", $"Se elimina la etiqueta {code}."))
        {
            return;
        }

        if (await RunAsync(async token =>
            {
                await _service.DeleteLabelAsync(code, token);
                await ReloadAsync(token);
            }))
        {
            _labelCode = null;
            ShowMessage($"Etiqueta {code} eliminada.");
        }
    }

    private async Task PrintAsync()
    {
        if (_labelCode is not { } code || _session.Current?.Station is not { Length: > 0 } station)
        {
            ShowMessage("Elija la etiqueta que se imprime.");
            return;
        }

        if (await RunAsync(token => _service.PrintLabelAsync(station, code, token)))
        {
            ShowMessage($"Etiqueta {code} enviada a la impresora de la estación {station}.");
        }
    }
}
