using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Features.ControlCalidad.Dtos;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.ControlCalidad;

/// <summary>
/// Números de los controles 1 a 3 y el perfil de cada equipo (reemplaza <c>Ventana_NumerosdeControles</c>) e impresión
/// de sus etiquetas por la impresora de etiquetas de la estación.
/// </summary>
public class NumerosControlesDialog : CalidadDialogBase
{
    private const string NoProfile = "(sin perfil)";

    private readonly IControlCalidadService _service;
    private readonly ICurrentSession _session;
    private readonly DataGridView _grid;
    private readonly TextBox _instance;
    private readonly TextBox[] _controls = new TextBox[3];
    private readonly ComboBox _profile;
    private IReadOnlyList<NumeracionControlDto> _rows = [];
    private int? _selected;

    public NumerosControlesDialog(IControlCalidadService service, ICurrentSession session, ILogger<NumerosControlesDialog> logger)
        : base(logger, "NumerosControlesDialog", "Control de Calidad - Números de controles", new Size(860, 560))
    {
        _service = service;
        _session = session;

        SuspendLayout();
        _grid = CalidadUi.AddGrid(this, "_grid", new Rectangle(12, 12, 836, 300));
        CalidadUi.AddColumn(_grid, "Equipo", 190);
        CalidadUi.AddColumn(_grid, "Instancia", 100);
        CalidadUi.AddColumn(_grid, "Control 1", 90);
        CalidadUi.AddColumn(_grid, "Control 2", 90);
        CalidadUi.AddColumn(_grid, "Control 3", 90);
        CalidadUi.AddColumn(_grid, "Perfil", 220);

        CalidadUi.AddLabel(this, "Equipo", 12, 330, 55);
        _instance = CalidadUi.AddText(this, "_instance", 70, 330, 260);
        _instance.ReadOnly = true;
        CalidadUi.AddLabel(this, "Perfil", 350, 330, 40);
        _profile = CalidadUi.AddCombo(this, "_profile", 394, 330, 300);

        for (var i = 0; i < 3; i++)
        {
            CalidadUi.AddLabel(this, $"Control {i + 1}", 12 + (i * 170), 368, 65);
            _controls[i] = CalidadUi.AddText(this, $"_control{i + 1}", 80 + (i * 170), 368, 80, 6);
        }

        CalidadUi.AddButton(this, "_saveButton", "Guardar", 12, 410);
        CalidadUi.AddButton(this, "_print1Button", "Imprimir control 1", 130, 410, 130);
        CalidadUi.AddButton(this, "_print2Button", "Imprimir control 2", 266, 410, 130);
        CalidadUi.AddButton(this, "_print3Button", "Imprimir control 3", 402, 410, 130);
        CalidadUi.AddLabel(this, "La etiqueta lleva el prefijo 01, 02 o 03 según el control y 6 dígitos del número.", 12, 452, 700);

        ResumeLayout(false);
        PerformLayout();

        _grid.SelectionChanged += (_, _) => ShowSelected();
        Controls.Find("_saveButton", true)[0].Click += async (_, _) => await SaveAsync();

        for (var control = 1; control <= 3; control++)
        {
            var number = control;
            Controls.Find($"_print{number}Button", true)[0].Click += async (_, _) => await PrintAsync(number);
        }
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        await ReloadAsync(cancellationToken);
    }

    private async Task ReloadAsync(CancellationToken cancellationToken)
    {
        _rows = await _service.GetNumberingAsync(cancellationToken);
        var profiles = await _service.GetProfilesAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        CalidadUi.Fill(_profile, profiles.Select(p => new LookupItem(p.Codigo, p.Nombre)), NoProfile);
        _grid.Rows.Clear();

        foreach (var row in _rows)
        {
            _grid.Rows.Add(row.Analizador, row.InstanciaNombre, row.Control1, row.Control2, row.Control3, row.PerfilNombre);
        }

        ShowMessage($"Equipos: {_rows.Count}.");

        if (_selected is { } instance)
        {
            var index = _rows.ToList().FindIndex(r => r.Instancia == instance);

            if (index >= 0)
            {
                _grid.Rows[index].Selected = true;
            }
        }
    }

    private void ShowSelected()
    {
        if (_grid.SelectedRows.Count == 0 || _grid.SelectedRows[0].Index >= _rows.Count)
        {
            return;
        }

        var row = _rows[_grid.SelectedRows[0].Index];
        _selected = row.Instancia;
        _instance.Text = row.InstanciaNombre.Length == 0 ? row.Analizador : $"{row.Analizador} ({row.InstanciaNombre})";
        _controls[0].Text = row.Control1;
        _controls[1].Text = row.Control2;
        _controls[2].Text = row.Control3;
        CalidadUi.Select(_profile, row.Perfil);

        if (row.Perfil.Length == 0)
        {
            _profile.SelectedIndex = 0;
        }
    }

    private async Task SaveAsync()
    {
        if (_selected is not { } instance)
        {
            ShowMessage("Elija el equipo.");
            return;
        }

        var input = new NumeracionControlInput(instance, _controls[0].Text, _controls[1].Text, _controls[2].Text, CalidadUi.Code(_profile));

        if (await RunAsync(async token =>
            {
                await _service.SaveNumberingAsync(input, token);
                await ReloadAsync(token);
            }))
        {
            ShowMessage("Números de controles guardados.");
        }
    }

    private async Task PrintAsync(int control)
    {
        if (_selected is null || _session.Current?.Station is not { Length: > 0 } station)
        {
            ShowMessage("Elija el equipo.");
            return;
        }

        var number = _controls[control - 1].Text;
        var profileName = _profile.SelectedItem is LookupItem { Code.Length: > 0 } item ? item.Name : string.Empty;

        if (await RunAsync(token => _service.PrintNumberLabelAsync(station, control, number, profileName, token)))
        {
            ShowMessage($"Etiqueta del control {control} enviada a la impresora de la estación {station}.");
        }
    }
}
