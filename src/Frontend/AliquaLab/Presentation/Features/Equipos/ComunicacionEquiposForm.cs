using System.Globalization;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Equipos.Dtos;
using AliquaLab.Presentation.Common;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Equipos;

/// <summary>
/// Registro de comunicaciones (reemplaza <c>Menu82_ComunicacionEquipos</c>): inicia y detiene la recepción, muestra el
/// registro del día e incorpora resultados de las filas marcadas. Cerrar la ventana no detiene la recepción.
/// </summary>
public class ComunicacionEquiposForm : FormBase
{
    private readonly IEquipoCommunicationService _service;
    private readonly ComboBox _instanceCombo;
    private readonly Label _statusLabel;
    private readonly DateTimePicker _datePicker;
    private readonly CheckBox _allCheck;
    private readonly CheckBox _compactCheck;
    private readonly DataGridView _logGrid;
    private readonly DataGridView _resultGrid;
    private readonly Label _messageLabel;
    private readonly Button _startButton;
    private readonly Button _stopButton;
    private readonly Button _loadButton;
    private readonly List<Button> _buttons = [];

    private IReadOnlyList<InstanciaResumen> _instances = [];
    private IReadOnlyList<EntradaRegistro> _entries = [];
    // Lo analizado; incorporar solo se permite sobre esto.
    private SolicitudCarga? _previewed;
    private bool _loaded;
    private bool _filling;

    public ComunicacionEquiposForm(
        IEquipoCommunicationService service, ClinicalCalendar calendar, TimeProvider time,
        ILogger<ComunicacionEquiposForm> logger)
        : base(logger)
    {
        _service = service;

        SuspendLayout();
        Name = "ComunicacionEquiposForm";
        Text = "AliquaLab - Registro de comunicación de autoanalizadores";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(1100, 700);
        MinimumSize = new Size(900, 560);
        StartPosition = FormStartPosition.CenterParent;

        _instanceCombo = new ComboBox
        {
            Name = "_instanceCombo", DropDownStyle = ComboBoxStyle.DropDownList, Width = 300,
        };
        _startButton = CreateButton("_startButton", "Iniciar recepción", StartAsync);
        _stopButton = CreateButton("_stopButton", "Detener", StopAsync);
        _statusLabel = new Label { Name = "_statusLabel", Dock = DockStyle.Top, Height = 38, Padding = new Padding(6) };

        _datePicker = new DateTimePicker
        {
            Name = "_datePicker", Format = DateTimePickerFormat.Short, Width = 110,
            Value = calendar.Today(time).ToDateTime(TimeOnly.MinValue),
        };
        _allCheck = new CheckBox { Name = "_allCheck", Text = "Marcar todas", AutoSize = true };
        _compactCheck = new CheckBox { Name = "_compactCheck", Text = "Fecha compacta (H9)", AutoSize = true };

        _logGrid = Grid("_logGrid");
        _logGrid.Columns.Add(new DataGridViewCheckBoxColumn { Name = "_selected", HeaderText = "+", FillWeight = 25 });
        AddColumns(_logGrid, ("Fecha", 65), ("Hora", 55), ("Registro", 600), ("Sec.", 70));

        _resultGrid = Grid("_resultGrid");
        _resultGrid.ReadOnly = true;
        AddColumns(
            _resultGrid, ("Orden", 60), ("Ítem", 60), ("Examen", 80), ("Valor", 70), ("Actual", 70),
            ("Situación", 80), ("Motivo", 280));

        _loadButton = CreateButton("_loadButton", "Incorporar", LoadResultsAsync);
        var split = new SplitContainer
        {
            Name = "_split", Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, Size = new Size(1100, 520),
            SplitterDistance = 300,
        };
        split.Panel1.Controls.Add(_logGrid);
        split.Panel2.Controls.Add(_resultGrid);

        _messageLabel = new Label { Name = "_messageLabel", Dock = DockStyle.Bottom, Height = 54, Padding = new Padding(6) };

        // El último agregado se acopla primero.
        Controls.AddRange(
        [
            split,
            Bar(
                DockStyle.Top, Caption("Fecha"), _datePicker, CreateButton("_searchButton", "Buscar", SearchAsync),
                _allCheck, _compactCheck, CreateButton("_previewButton", "Analizar", PreviewAsync), _loadButton),
            _statusLabel,
            Bar(
                DockStyle.Top, Caption("Instancia"), _instanceCombo, _startButton, _stopButton,
                CreateButton("_flushButton", "Reintentar cola", FlushAsync)),
            _messageLabel,
        ]);

        _instanceCombo.SelectedIndexChanged += (_, _) =>
        {
            ClearLog();
            UpdateStatus();
        };
        _datePicker.ValueChanged += (_, _) => ClearLog();
        _compactCheck.CheckedChanged += (_, _) => ClearPreview();
        _allCheck.CheckedChanged += (_, _) =>
        {
            foreach (DataGridViewRow row in _logGrid.Rows)
            {
                row.Cells[0].Value = _allCheck.Checked;
            }
        };
        _logGrid.CurrentCellDirtyStateChanged += (_, _) =>
        {
            if (_logGrid.IsCurrentCellDirty)
            {
                _logGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        };
        _logGrid.CellValueChanged += (_, _) =>
        {
            if (!_filling)
            {
                ClearPreview();
            }
        };

        SetEnabled(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private InstanciaResumen? Selected =>
        _instanceCombo.SelectedIndex >= 0 && _instanceCombo.SelectedIndex < _instances.Count
            ? _instances[_instanceCombo.SelectedIndex]
            : null;

    /// <summary>Pregunta antes de modificar peticiones; la respuesta por omisión es no.</summary>
    protected virtual bool Confirm(string title, string message)
    {
        return MessageBox.Show(
            this, message, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.OK;
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        _instances = await _service.GetInstancesAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        foreach (var instance in _instances)
        {
            _instanceCombo.Items.Add(
                $"{InstanciaEquipo.NombreDe(instance.Instancia)}: {instance.Analizador} [{instance.Numero}]");
        }

        if (_instances.Count > 0)
        {
            _instanceCombo.SelectedIndex = 0;
        }

        _loaded = true;
        _service.Changed += OnServiceChanged;
        UpdateStatus();
    }

    protected override void OnBusyChanged(bool busy)
    {
        SetEnabled(!busy && _loaded);
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _service.Changed -= OnServiceChanged;
        }

        base.Dispose(disposing);
    }

    private static DataGridView Grid(string name)
    {
        return new DataGridView
        {
            Name = name,
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
        };
    }

    private static void AddColumns(DataGridView grid, params (string Title, float Weight)[] columns)
    {
        foreach (var (title, weight) in columns)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = title, FillWeight = weight, ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable,
            });
        }
    }

    private static FlowLayoutPanel Bar(DockStyle dock, params Control[] controls)
    {
        var bar = new FlowLayoutPanel { Dock = dock, AutoSize = true, Padding = new Padding(3) };
        bar.Controls.AddRange(controls);

        return bar;
    }

    private static Label Caption(string text)
    {
        return new Label { Text = text, AutoSize = true, Margin = new Padding(8, 7, 3, 3) };
    }

    private Button CreateButton(string name, string text, Func<Task> action)
    {
        var button = new Button { Name = name, Text = text, Size = new Size(122, 27) };
        button.Click += async (_, _) =>
        {
            _messageLabel.Text = string.Empty;
            await action();
        };
        _buttons.Add(button);

        return button;
    }

    private void Inform(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    private void SetEnabled(bool enabled)
    {
        foreach (var button in _buttons)
        {
            button.Enabled = enabled;
        }

        _instanceCombo.Enabled = enabled;
        _datePicker.Enabled = enabled;
        _logGrid.Enabled = enabled;
        UpdateStatus();
    }

    private void OnServiceChanged(object? sender, EventArgs e)
    {
        // Llega desde el hilo del canal.
        if (IsHandleCreated && !IsDisposed)
        {
            try
            {
                BeginInvoke(UpdateStatus);
            }
            catch (InvalidOperationException)
            {
                // La ventana se estaba cerrando.
            }
        }
    }

    private void UpdateStatus()
    {
        if (IsDisposed || !_loaded)
        {
            _loadButton.Enabled = false;
            return;
        }

        _loadButton.Enabled = !IsBusy && _previewed is not null;

        if (Selected is not { } instance)
        {
            _statusLabel.Text = "No hay equipos configurados.";
            _startButton.Enabled = _stopButton.Enabled = false;
            return;
        }

        var state = _service.GetState(instance.Instancia);
        _startButton.Enabled = !IsBusy && !state.Activa;
        _stopButton.Enabled = !IsBusy && state.Activa;
        var last = state.UltimaRecepcion is { } at
            ? " Último dato: " + at.ToString("HH:mm:ss", CultureInfo.InvariantCulture) + "."
            : string.Empty;
        var queue = _service.PendingCount is var pending and > 0 ? $"  Pendientes de grabar: {pending}." : "";
        _statusLabel.Text = $"{state.Detalle}{last}{queue} {_service.QueueError}";
    }

    private Task StartAsync() => RunAsync(async token =>
    {
        if (Selected is { } instance)
        {
            await _service.StartAsync(instance.Instancia, token);
            Inform("Recepción iniciada. Sigue activa aunque cierre esta ventana.");
        }
    });

    private Task StopAsync() => RunAsync(async token =>
    {
        if (Selected is { } instance)
        {
            await _service.StopAsync(instance.Instancia, token);
            Inform("Recepción detenida.");
        }
    });

    private Task FlushAsync() => RunAsync(async token =>
    {
        await _service.FlushAsync(token);
        Inform(_service.PendingCount == 0 ? "No quedan tramas pendientes." : "Quedan tramas pendientes de grabar.");
    });

    private Task SearchAsync() => RunAsync(async token =>
    {
        if (Selected is not { } instance)
        {
            return;
        }

        await _service.FlushAsync(token);
        var entries = await _service.GetLogAsync(instance.Instancia, DateOnly.FromDateTime(_datePicker.Value), token);
        token.ThrowIfCancellationRequested();
        ClearLog();
        _entries = entries;
        _filling = true;

        foreach (var entry in entries)
        {
            var date = entry.Fecha.PadRight(14);
            _logGrid.Rows.Add(
                false,
                $"{date[6..8]}.{date[4..6]}.{date[..4]}",
                $"{date[8..10]}:{date[10..12]}:{date[12..14]}",
                new string(entry.Registro.Select(c => char.IsControl(c) ? '·' : c).ToArray()),
                entry.Secuencia.ToString(CultureInfo.InvariantCulture));
        }

        _filling = false;
        Inform(entries.Count == 0 ? "No hay registros para esa fecha." : $"{entries.Count} filas.");
    });

    private Task PreviewAsync() => RunAsync(async token =>
    {
        ClearPreview();

        if (Selected is not { } instance)
        {
            return;
        }

        var selected = _entries
            .Where((_, i) => i < _logGrid.Rows.Count && _logGrid.Rows[i].Cells[0].Value is true)
            .ToList();

        if (selected.Count == 0)
        {
            Inform("Marque las filas que desea analizar.");
            return;
        }

        var request = new SolicitudCarga
        {
            Instancia = instance.Instancia,
            Fecha = DateOnly.FromDateTime(_datePicker.Value),
            Entradas = selected,
            FechaCompacta = _compactCheck.Checked,
        };
        var report = await _service.PreviewAsync(request, token);
        token.ThrowIfCancellationRequested();
        Show(report);

        if (report.Resultados.Any(r => r.Situacion == SituacionResultado.Listo))
        {
            _previewed = request;
        }
    });

    private Task LoadResultsAsync() => RunAsync(async token =>
    {
        if (_previewed is not { } request
            || !Confirm("Incorporar resultados",
                "Se escribirán en las peticiones los resultados marcados como \"Listo\". ¿Continuar?"))
        {
            return;
        }

        _previewed = null;
        var report = await _service.LoadAsync(request, token);
        token.ThrowIfCancellationRequested();
        Show(report);
    });

    private void Show(InformeCarga report)
    {
        _resultGrid.Rows.Clear();

        foreach (var result in report.Resultados)
        {
            _resultGrid.Rows.Add(
                result.Orden, result.Item, result.Examen, result.Valor, result.ValorActual,
                result.Situacion switch
                {
                    SituacionResultado.Listo => "Listo",
                    SituacionResultado.Cargado => "Cargado",
                    SituacionResultado.SinCambios => "Sin cambios",
                    _ => "No cargado",
                },
                result.Motivo);
        }

        var loaded = report.Resultados.Count(r => r.Situacion == SituacionResultado.Cargado);
        var summary = loaded > 0
            ? $"{loaded} resultados incorporados."
            : report.Resultados.Count == 0 ? "No se encontraron resultados para incorporar." : "";
        Inform(string.Join(" ", report.Avisos.Prepend(summary)).Trim());
    }

    private void ClearLog()
    {
        _entries = [];
        _logGrid.Rows.Clear();
        _allCheck.Checked = false;
        ClearPreview();
    }

    private void ClearPreview()
    {
        _previewed = null;
        _resultGrid.Rows.Clear();
        _loadButton.Enabled = false;
    }
}
