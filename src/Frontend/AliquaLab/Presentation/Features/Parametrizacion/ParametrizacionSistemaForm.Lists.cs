using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Features.Parametrizacion.Dtos;

namespace AliquaLab.Presentation.Features.Parametrizacion;

// Datos del paciente y de la orden, correlativos y estaciones en red.
public partial class ParametrizacionSistemaForm
{
    private const int FieldNameColumn = 0;
    private const int ActiveColumn = 1;
    private const int RequiredColumn = 2;
    private const int InResultsColumn = 3;
    private const int InEntriesColumn = 4;

    private readonly FieldList _patientFields = new(IsOrder: false, CreateGrid("_patientGrid"));
    private readonly FieldList _orderFields = new(IsOrder: true, CreateGrid("_orderGrid"));
    private readonly DataGridView _countersGrid = CreateGrid("_countersGrid");
    private readonly NumericUpDown _counterNumber = new()
    {
        Name = "_counterNumber", Maximum = long.MaxValue, Width = 160,
    };
    private readonly DataGridView _stationsGrid = CreateGrid("_stationsGrid");
    private readonly TextBox _descriptionTextBox = new() { Name = "_descriptionTextBox", MaxLength = 50, Width = 220 };
    private readonly FieldPanel<ConfiguracionEstacion> _station = new("_stationPanel");
    private Button? _serverButton;
    private Button? _deleteStationButton;
    private bool _fillingStations;

    private Estacion? SelectedStation =>
        _stationsGrid.SelectedRows.Count > 0 ? (Estacion?)_stationsGrid.SelectedRows[0].Tag : null;

    private static void AddCheckColumn(DataGridView grid, string title)
    {
        grid.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = title, FillWeight = 55 });
    }

    private static bool Checked(DataGridViewRow row, int column)
    {
        return row.Cells[column].Value is true;
    }

    private static string Describe(Correlativo counter)
    {
        var parts = new List<string>();

        if (counter.Anio > 0)
        {
            parts.Add(counter.Anio.ToString(CultureInfo.InvariantCulture));
        }

        if (counter.Mes > 0)
        {
            parts.Add($"mes {counter.Mes}");
        }

        if (counter.Semana > 0)
        {
            parts.Add($"semana {counter.Semana}");
        }

        if (counter.Dia > 0)
        {
            parts.Add($"día {counter.Dia}");
        }

        return string.Join(", ", parts);
    }

    private TabPage CreateFieldsPage(FieldList list, string title)
    {
        var grid = list.Grid;
        var prefix = list.IsOrder ? "_order" : "_patient";
        AddColumn(grid, "Dato", 180, readOnly: list.IsOrder);
        AddCheckColumn(grid, "Activo");
        AddCheckColumn(grid, "Obligatorio");

        if (list.IsOrder)
        {
            AddCheckColumn(grid, "En resultados");
            AddCheckColumn(grid, "En ingresos");
        }

        return CreatePage(
            title, grid,
            CreateAction(prefix + "UpButton", "Subir", 80, () => MoveAsync(grid, -1)),
            CreateAction(prefix + "DownButton", "Bajar", 80, () => MoveAsync(grid, 1)),
            CreateAction(prefix + "SaveButton", "Guardar", 90, () => SaveFieldsAsync(list)));
    }

    private async Task LoadFieldsAsync(FieldList list, CancellationToken cancellationToken)
    {
        var fields = list.IsOrder
            ? await _parameters.GetOrderFieldsAsync(cancellationToken)
            : await _parameters.GetPatientFieldsAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        list.Grid.Rows.Clear();

        foreach (var field in fields)
        {
            object[] values = list.IsOrder
                ? [field.Nombre, field.Activo, field.Obligatorio, field.EnResultados, field.EnIngresos]
                : [field.Nombre, field.Activo, field.Obligatorio];
            var row = list.Grid.Rows[list.Grid.Rows.Add(values)];
            row.Tag = field;

            if (field.Fijo)
            {
                row.Cells[ActiveColumn].ReadOnly = true;
                row.DefaultCellStyle.BackColor = SystemColors.Control;

                // De los fijos del paciente, solo el primero admite cambio de nombre.
                if (!list.IsOrder && row.Index > 0)
                {
                    row.Cells[FieldNameColumn].ReadOnly = true;
                }
            }
        }
    }

    /// <summary>Cambia la posición de un dato; los fijos quedan arriba.</summary>
    private Task MoveAsync(DataGridView grid, int step)
    {
        if (grid.CurrentCell is not { } cell || !grid.EndEdit())
        {
            return Task.CompletedTask;
        }

        var row = grid.Rows[cell.RowIndex];
        var target = row.Index + step;

        if (((DatoSistema)row.Tag!).Fijo || target < 0 || target >= grid.Rows.Count
            || ((DatoSistema)grid.Rows[target].Tag!).Fijo)
        {
            return Task.CompletedTask;
        }

        var column = cell.ColumnIndex;
        grid.Rows.Remove(row);
        grid.Rows.Insert(target, row);
        grid.CurrentCell = row.Cells[column];

        return Task.CompletedTask;
    }

    private async Task SaveFieldsAsync(FieldList list)
    {
        if (!list.Grid.EndEdit())
        {
            return;
        }

        var fields = list.Grid.Rows.Cast<DataGridViewRow>()
            .Select(row => (DatoSistema)row.Tag! with
            {
                Nombre = Cell(row, FieldNameColumn),
                Activo = Checked(row, ActiveColumn),
                Obligatorio = Checked(row, RequiredColumn),
                EnResultados = list.IsOrder && Checked(row, InResultsColumn),
                EnIngresos = list.IsOrder && Checked(row, InEntriesColumn),
            })
            .ToList();

        await SaveAsync(
            token => list.IsOrder
                ? _parameters.SaveOrderFieldsAsync(fields, token)
                : _parameters.SavePatientFieldsAsync(fields, token),
            token => LoadFieldsAsync(list, token),
            list.IsOrder ? "Datos de la orden guardados." : "Datos del paciente guardados.");
    }

    private TabPage CreateCountersPage()
    {
        _countersGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        AddColumn(_countersGrid, "Tipo", 90);
        AddColumn(_countersGrid, "Período", 150);
        AddColumn(_countersGrid, "Elemento", 90);
        AddColumn(_countersGrid, "Último número", 90);
        _countersGrid.SelectionChanged += (_, _) => ShowCounter();

        return CreatePage(
            "Correlativos", _countersGrid,
            new Label { Text = "Nuevo valor", AutoSize = true, Margin = new Padding(0, 6, 6, 0) },
            _counterNumber,
            CreateAction("_saveCounterButton", "Cambiar", 90, SaveCounterAsync));
    }

    private async Task LoadCountersAsync(CancellationToken cancellationToken)
    {
        var counters = await _parameters.GetCountersAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _countersGrid.Rows.Clear();

        foreach (var counter in counters)
        {
            var index = _countersGrid.Rows.Add(counter.Tipo, Describe(counter), counter.Elemento, counter.Valor);
            _countersGrid.Rows[index].Tag = counter;
        }

        // La fila queda seleccionada antes de tener su dato: el evento no basta.
        ShowCounter();
    }

    private void ShowCounter()
    {
        if (_countersGrid.SelectedRows.Count > 0 && _countersGrid.SelectedRows[0].Tag is Correlativo counter)
        {
            _counterNumber.Value = Math.Max(counter.Valor, 0);
        }
    }

    private async Task SaveCounterAsync()
    {
        if (_countersGrid.SelectedRows.Count == 0 || _countersGrid.SelectedRows[0].Tag is not Correlativo counter)
        {
            return;
        }

        var value = (long)_counterNumber.Value;

        if (value == counter.Valor || !Confirm(
            "Cambiar correlativo",
            $"El correlativo pasará de {counter.Valor} a {value}. Un valor menor puede repetir números de orden. "
            + "¿Continuar?"))
        {
            return;
        }

        await SaveAsync(
            async token =>
            {
                try
                {
                    await _parameters.UpdateCounterAsync(counter, value, token);
                }
                catch (ConflictException)
                {
                    // Otra estación movió el número: se muestra el actual junto con el aviso.
                    await LoadCountersAsync(token);
                    throw;
                }
            },
            LoadCountersAsync,
            "Correlativo cambiado.");
    }

    private TabPage CreateStationsPage()
    {
        _stationsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        AddColumn(_stationsGrid, "Estación", 60);
        AddColumn(_stationsGrid, "Descripción", 160);
        AddColumn(_stationsGrid, "Servidor", 60);
        AddColumn(_stationsGrid, "Versión", 70);
        AddColumn(_stationsGrid, "Último ingreso", 90);
        _stationsGrid.Dock = DockStyle.Top;
        _stationsGrid.Height = 130;
        _stationsGrid.SelectionChanged += (_, _) => ShowStation();

        _serverButton = CreateAction("_serverButton", "Definir como servidor", 140, SetServerAsync);
        _deleteStationButton = CreateAction("_deleteStationButton", "Eliminar", 80, DeleteStationAsync);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 38, Padding = new Padding(0, 6, 0, 0) };
        actions.Controls.AddRange(
        [
            new Label { Text = "Descripción", AutoSize = true, Margin = new Padding(0, 6, 6, 0) },
            _descriptionTextBox,
            CreateAction("_renameStationButton", "Renombrar", 90, RenameStationAsync),
            _serverButton, _deleteStationButton,
        ]);

        _station.AddText("_dedicated", "Dedicado", c => c.Dedicado, (c, v) => c with { Dedicado = v }, 5);
        _station.AddNumber("_labelPrinter", "Impresora de etiquetas", c => c.ImpresoraEtiquetas,
            (c, v) => c with { ImpresoraEtiquetas = v }, 0, short.MaxValue);
        _station.AddText("_port", "Puerto", c => c.Puerto, (c, v) => c with { Puerto = v }, 50);
        _station.AddNumber("_format", "Formato", c => c.Formato, (c, v) => c with { Formato = v }, 0, short.MaxValue);
        _station.AddNumber("_width", "Ancho", c => c.Ancho, (c, v) => c with { Ancho = v }, 0, int.MaxValue);
        _station.AddNumber("_margin", "Margen", c => c.Margen, (c, v) => c with { Margen = v }, short.MinValue, short.MaxValue);
        _station.AddNumber("_spacing", "Separación", c => c.Separacion, (c, v) => c with { Separacion = v }, 0, short.MaxValue);
        _station.AddNumber("_singleEntry", "Ingreso único", c => c.IngresoUnico, (c, v) => c with { IngresoUnico = v }, 0, short.MaxValue);
        _station.AddNumber("_entry", "Ingreso", c => c.Ingreso, (c, v) => c with { Ingreso = v }, 0, short.MaxValue);

        var content = new Panel();
        _station.Dock = DockStyle.Fill;
        content.Controls.AddRange([_station, actions, _stationsGrid]);

        return CreatePage(
            "Estaciones", content,
            CreateAction("_saveStationButton", "Guardar configuración", 150, SaveStationAsync));
    }

    private Task LoadStationsAsync(CancellationToken cancellationToken)
    {
        return LoadStationsAsync(SelectedStation?.Codigo, cancellationToken);
    }

    private async Task LoadStationsAsync(string? selected, CancellationToken cancellationToken)
    {
        var stations = await _parameters.GetStationsAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _fillingStations = true;
        _stationsGrid.Rows.Clear();

        foreach (var station in stations)
        {
            var index = _stationsGrid.Rows.Add(
                station.Codigo, station.Descripcion, station.EsServidor ? "Sí" : "", station.Version, station.UltimoIngreso);
            _stationsGrid.Rows[index].Tag = station;
        }

        if (_stationsGrid.Rows.Count > 0)
        {
            var row = _stationsGrid.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => ((Estacion)r.Tag!).Codigo == selected) ?? _stationsGrid.Rows[0];
            _stationsGrid.CurrentCell = row.Cells[0];
            row.Selected = true;
        }

        _fillingStations = false;
        ShowStation();
    }

    private void ShowStation()
    {
        if (_fillingStations || SelectedStation is not { } station)
        {
            return;
        }

        _descriptionTextBox.Text = station.Descripcion;
        _station.Bind(station.Configuracion);
        _serverButton!.Enabled = !station.EsServidor;
        _deleteStationButton!.Enabled = !station.EsServidor;
    }

    private async Task RenameStationAsync()
    {
        if (SelectedStation is { } station)
        {
            var description = _descriptionTextBox.Text;
            await SaveAsync(
                token => _parameters.RenameStationAsync(station.Codigo, description, token),
                LoadStationsAsync,
                "Descripción guardada.");
        }
    }

    private async Task SaveStationAsync()
    {
        if (SelectedStation is { } station)
        {
            await SaveAsync(
                token => _parameters.SaveStationAsync(station.Codigo, _station.Read(), token),
                LoadStationsAsync,
                "Configuración de la estación guardada.");
        }
    }

    private async Task SetServerAsync()
    {
        if (SelectedStation is { } station && Confirm(
            "Estación servidor",
            $"La estación {station.Codigo} pasará a ser el servidor. Las estaciones abiertas deben reiniciarse. "
            + "¿Continuar?"))
        {
            await SaveAsync(
                token => _parameters.SetServerStationAsync(station.Codigo, token),
                LoadStationsAsync,
                "Estación servidor cambiada. Reinicie las estaciones abiertas.");
        }
    }

    private async Task DeleteStationAsync()
    {
        if (SelectedStation is { } station && Confirm(
            "Eliminar estación",
            $"Se eliminará la estación {station.Codigo} y su configuración. No se puede deshacer. ¿Continuar?"))
        {
            await SaveAsync(
                token => _parameters.DeleteStationAsync(station.Codigo, token),
                LoadStationsAsync,
                "Estación eliminada.");
        }
    }

    private sealed record FieldList(bool IsOrder, DataGridView Grid);
}
