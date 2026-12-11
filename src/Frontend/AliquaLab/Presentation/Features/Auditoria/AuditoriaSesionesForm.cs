using System.Globalization;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Auditoria.Dtos;
using AliquaLab.Application.Features.Auditoria.Services;
using AliquaLab.Presentation.Common;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Auditoria;

/// <summary>
/// Registro de sesiones y acciones (reemplaza <c>Menu35_AuditoriaSesiones</c>): ingresos del día por estación e
/// historial de acciones con reporte PDF. Solo consulta; no cierra sesiones ni modifica registros.
/// </summary>
public class AuditoriaSesionesForm : FormBase
{
    private const string AllUsers = "(todos)";
    private const string AllStations = "(todas)";
    private const string AllActions = "(todas)";

    private readonly IAuditoriaService _service;
    private readonly IDocumentViewer _viewer;

    private readonly DateTimePicker _day;
    private readonly Button _sessionsButton;
    private readonly DataGridView _sessionsGrid;
    private readonly DateTimePicker _from;
    private readonly DateTimePicker _to;
    private readonly ComboBox _user;
    private readonly ComboBox _station;
    private readonly ComboBox _action;
    private readonly CheckBox _detail;
    private readonly Button _actionsButton;
    private readonly Button _printButton;
    private readonly DataGridView _actionsGrid;
    private readonly Label _messageLabel;

    private IReadOnlyList<RegistroAccion> _records = [];

    public AuditoriaSesionesForm(
        IAuditoriaService service,
        IDocumentViewer viewer,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        ILogger<AuditoriaSesionesForm> logger)
        : base(logger)
    {
        _service = service;
        _viewer = viewer;

        SuspendLayout();
        Name = "AuditoriaSesionesForm";
        Text = "AliquaLab - Registro de Sesiones y Acciones";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(900, 560);
        MinimumSize = new Size(800, 460);
        StartPosition = FormStartPosition.CenterParent;

        var today = calendar.Today(timeProvider).ToDateTime(TimeOnly.MinValue);
        var tabs = new TabControl
        {
            Name = "_tabs",
            Bounds = new Rectangle(8, 8, 884, 502),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };
        var sessionsPage = new TabPage("Ingresos");
        var actionsPage = new TabPage("Acciones");
        tabs.TabPages.AddRange([sessionsPage, actionsPage]);

        _day = new DateTimePicker
        {
            Name = "_day",
            Format = DateTimePickerFormat.Short,
            Value = today,
            Bounds = new Rectangle(70, 10, 110, 23),
        };
        _sessionsButton = new Button { Name = "_sessionsButton", Text = "Aplicar", Bounds = new Rectangle(192, 8, 90, 27) };
        _sessionsGrid = CreateGrid("_sessionsGrid", new Rectangle(8, 44, 856, 420));
        _sessionsGrid.AllowUserToResizeColumns = true;
        sessionsPage.Controls.AddRange(
            [new Label { Text = "Fecha:", Bounds = new Rectangle(10, 13, 55, 20) }, _day, _sessionsButton, _sessionsGrid]);

        _from = new DateTimePicker
        {
            Name = "_from",
            Format = DateTimePickerFormat.Short,
            Value = today,
            Bounds = new Rectangle(70, 10, 110, 23),
        };
        _to = new DateTimePicker
        {
            Name = "_to",
            Format = DateTimePickerFormat.Short,
            Value = today,
            Bounds = new Rectangle(214, 10, 110, 23),
        };
        _user = CreateCombo("_user", new Rectangle(396, 10, 200, 23));
        _station = CreateCombo("_station", new Rectangle(660, 10, 200, 23));
        _action = CreateCombo("_action", new Rectangle(70, 42, 254, 23));
        _detail = new CheckBox { Name = "_detail", Text = "Imprimir detalle completo", Bounds = new Rectangle(396, 43, 180, 22) };
        _actionsButton = new Button { Name = "_actionsButton", Text = "Aplicar", Bounds = new Rectangle(660, 40, 90, 27) };
        _printButton = new Button { Name = "_printButton", Text = "Imprimir PDF", Bounds = new Rectangle(756, 40, 100, 27) };
        _actionsGrid = CreateGrid("_actionsGrid", new Rectangle(8, 76, 856, 388));
        AddColumn(_actionsGrid, "Fecha", 80);
        AddColumn(_actionsGrid, "Hora", 50);
        AddColumn(_actionsGrid, "Acción", 200);
        AddColumn(_actionsGrid, "Detalle", 330);
        AddColumn(_actionsGrid, "Usuario", 120);
        AddColumn(_actionsGrid, "PC", 50);
        actionsPage.Controls.AddRange(
        [
            new Label { Text = "Desde:", Bounds = new Rectangle(10, 13, 55, 20) }, _from,
            new Label { Text = "Hasta:", Bounds = new Rectangle(160, 13, 50, 20), TextAlign = ContentAlignment.MiddleRight },
            _to,
            new Label { Text = "Usuario:", Bounds = new Rectangle(336, 13, 58, 20) }, _user,
            new Label { Text = "Estación:", Bounds = new Rectangle(602, 13, 56, 20) }, _station,
            new Label { Text = "Acción:", Bounds = new Rectangle(10, 45, 58, 20) }, _action,
            _detail, _actionsButton, _printButton, _actionsGrid,
        ]);

        _messageLabel = new Label
        {
            Name = "_messageLabel",
            Bounds = new Rectangle(12, 516, 876, 36),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };

        Controls.AddRange([tabs, _messageLabel]);

        _sessionsButton.Click += async (_, _) => await ShowSessionsAsync();
        _actionsButton.Click += async (_, _) => await ShowActionsAsync();
        _printButton.Click += async (_, _) => await PrintAsync();

        UpdateButtons();
        ResumeLayout(false);
        PerformLayout();
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var options = await _service.GetOptionsAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        Fill(_user, AllUsers, options.Usuarios);
        Fill(_station, AllStations, options.Estaciones.Select(s => new LookupItem(s.Code, $"{s.Code} - {s.Name}")));
        Fill(_action, AllActions, options.Acciones.Select(a => new LookupItem(a, a)));
    }

    protected override void OnBusyChanged(bool busy)
    {
        UpdateButtons();
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    private static DataGridView CreateGrid(string name, Rectangle bounds)
    {
        return new DataGridView
        {
            Name = name,
            Bounds = bounds,
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.CellSelect,
            BackgroundColor = SystemColors.Window,
        };
    }

    private static ComboBox CreateCombo(string name, Rectangle bounds)
    {
        return new ComboBox
        {
            Name = name,
            DropDownStyle = ComboBoxStyle.DropDownList,
            DisplayMember = nameof(LookupItem.Name),
            Bounds = bounds,
        };
    }

    private static void AddColumn(DataGridView grid, string header, int width)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = header,
            Width = width,
            SortMode = DataGridViewColumnSortMode.NotSortable,
        });
    }

    private static void Fill(ComboBox combo, string all, IEnumerable<LookupItem> items)
    {
        combo.Items.Clear();
        combo.Items.Add(new LookupItem(string.Empty, all));

        foreach (var item in items)
        {
            combo.Items.Add(item);
        }

        combo.SelectedIndex = 0;
    }

    private static string? Selected(ComboBox combo)
    {
        return combo.SelectedItem is LookupItem { Code.Length: > 0 } item ? item.Code : null;
    }

    private void ShowMessage(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    private void UpdateButtons()
    {
        _sessionsButton.Enabled = !IsBusy;
        _actionsButton.Enabled = !IsBusy;
        _printButton.Enabled = !IsBusy && _records.Count > 0;
    }

    private async Task ShowSessionsAsync()
    {
        var day = DateOnly.FromDateTime(_day.Value);

        await RunAsync(async token =>
        {
            var stations = await _service.GetSessionsAsync(day, token);
            token.ThrowIfCancellationRequested();

            _sessionsGrid.Rows.Clear();
            _sessionsGrid.Columns.Clear();

            foreach (var station in stations)
            {
                AddColumn(_sessionsGrid, "Estación " + station.Estacion, 140);
            }

            var rows = stations.Count == 0 ? 0 : stations.Max(s => s.Ingresos.Count);

            for (var row = 0; row < rows; row++)
            {
                _sessionsGrid.Rows.Add();
            }

            for (var column = 0; column < stations.Count; column++)
            {
                for (var row = 0; row < stations[column].Ingresos.Count; row++)
                {
                    var entry = stations[column].Ingresos[row];
                    var cell = _sessionsGrid.Rows[row].Cells[column];
                    cell.Value = (entry.Momento?.ToString("HH:mm", CultureInfo.InvariantCulture) ?? "--:--") + " " + entry.Usuario;
                    cell.Style.BackColor = entry.Condicion switch
                    {
                        CondicionSesion.Activa => Color.LightGreen,
                        CondicionSesion.Cerrada => Color.LightGray,
                        _ => _sessionsGrid.DefaultCellStyle.BackColor,
                    };
                }
            }

            ShowMessage($"Estaciones con ingresos: {stations.Count}.");
        });
    }

    private async Task ShowActionsAsync()
    {
        var filter = new FiltroAcciones(
            DateOnly.FromDateTime(_from.Value),
            DateOnly.FromDateTime(_to.Value),
            Selected(_user),
            Selected(_station),
            Selected(_action));

        await RunAsync(async token =>
        {
            var result = await _service.GetActionsAsync(filter, token);
            token.ThrowIfCancellationRequested();

            _records = result.Registros;
            _actionsGrid.Rows.Clear();

            foreach (var record in result.Registros)
            {
                _actionsGrid.Rows.Add(
                    record.Fecha?.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) ?? string.Empty,
                    record.Hora,
                    record.Accion,
                    record.Detalle,
                    record.Usuario,
                    record.Estacion);
            }

            ShowMessage(result.Truncado
                ? $"Se muestran los primeros {AuditoriaService.MaxRows} registros; acote el rango o los filtros para ver el resto."
                : $"Registros: {result.Registros.Count}.");
        });
        UpdateButtons();
    }

    private async Task PrintAsync()
    {
        var records = _records;
        var includeDetail = _detail.Checked;

        if (await RunAsync(async token => _viewer.Open(await _service.CreateReportAsync(records, includeDetail, token))))
        {
            ShowMessage("Reporte generado.");
        }
    }
}
