using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Recepcion.Dtos;
using AliquaLab.Domain.ValueObjects;
using AliquaLab.Presentation.Common;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Recepcion;

/// <summary>
/// Recepción de muestras (reemplaza <c>Menu22_Recepcion</c>): ver los tubos de un día, leer los que llegan, asignarles
/// una condición y grabar; mantener las condiciones y enviar los rechazos.
/// </summary>
public class RecepcionForm : FormBase
{
    private readonly IRecepcionService _service;

    private readonly DateTimePicker _date;
    private readonly ComboBox _scope;
    private readonly ComboBox _scopeItem;
    private readonly CheckBox _onlyRejected;
    private readonly Button _applyButton;
    private readonly DataGridView _pendingGrid;
    private readonly DataGridView _processedGrid;
    private readonly TextBox _barcodeText;
    private readonly ComboBox _condition;
    private readonly Button _addButton;
    private readonly DataGridView _batchGrid;
    private readonly CheckBox _addComment;
    private readonly Button _acceptButton;
    private readonly Button _removeButton;
    private readonly Button _cancelButton;
    private readonly Button _sendButton;
    private readonly DataGridView _conditionsGrid;
    private readonly TextBox _conditionCode;
    private readonly TextBox _conditionName;
    private readonly Button _createButton;
    private readonly Button _updateButton;
    private readonly Button _deleteButton;
    private readonly Label _messageLabel;

    private OpcionesRecepcion? _options;
    private ListadoRecepcion? _list;
    private RecepcionFiltro? _filter;

    public RecepcionForm(
        IRecepcionService service,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        ILogger<RecepcionForm> logger)
        : base(logger)
    {
        _service = service;

        SuspendLayout();
        Name = "RecepcionForm";
        Text = "AliquaLab - Recepción de Muestras";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(1000, 640);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        var dateLabel = new Label { Text = "Fecha de atención:", Bounds = new Rectangle(12, 15, 110, 20) };
        _date = new DateTimePicker
        {
            Name = "_date",
            Format = DateTimePickerFormat.Short,
            Value = calendar.Today(timeProvider).ToDateTime(TimeOnly.MinValue),
            Bounds = new Rectangle(124, 12, 110, 23),
        };
        _scope = new ComboBox
        {
            Name = "_scope",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Bounds = new Rectangle(246, 12, 110, 23),
        };
        // En el orden de AlcanceRecepcion.
        _scope.Items.AddRange(["Todos", "Centro", "Agrupación"]);
        _scope.SelectedIndex = 0;
        _scopeItem = new ComboBox
        {
            Name = "_scopeItem",
            DropDownStyle = ComboBoxStyle.DropDownList,
            DisplayMember = nameof(LookupItem.Name),
            Enabled = false,
            Bounds = new Rectangle(362, 12, 220, 23),
        };
        _onlyRejected = new CheckBox
        {
            Name = "_onlyRejected",
            Text = "Incluir sólo muestras no recepcionadas",
            Bounds = new Rectangle(596, 13, 260, 22),
        };
        _applyButton = new Button { Name = "_applyButton", Text = "Aplicar", Bounds = new Rectangle(898, 10, 90, 27) };

        var pendingLabel = new Label { Text = "Muestras por recibir", Bounds = new Rectangle(12, 46, 300, 18) };
        _pendingGrid = CreateGrid("_pendingGrid", new Rectangle(12, 66, 484, 220));
        AddColumn(_pendingGrid, "Orden", 70);
        AddColumn(_pendingGrid, "Código de barras", 110);
        AddColumn(_pendingGrid, "Contenido", 280);
        var processedLabel = new Label { Text = "Muestras procesadas", Bounds = new Rectangle(504, 46, 300, 18) };
        _processedGrid = CreateGrid("_processedGrid", new Rectangle(504, 66, 484, 220));
        AddColumn(_processedGrid, "Orden", 70);
        AddColumn(_processedGrid, "Código de barras", 110);
        AddColumn(_processedGrid, "Condición", 280);

        var barcodeLabel = new Label { Text = "Código de barras:", Bounds = new Rectangle(12, 299, 105, 20) };
        _barcodeText = new TextBox { Name = "_barcodeText", MaxLength = 12, Bounds = new Rectangle(120, 296, 130, 23) };
        var conditionLabel = new Label { Text = "Condición:", Bounds = new Rectangle(262, 299, 65, 20) };
        _condition = new ComboBox
        {
            Name = "_condition",
            MaxLength = CondicionMuestra.LargoMaximo,
            Bounds = new Rectangle(330, 296, 250, 23),
        };
        _addButton = new Button { Name = "_addButton", Text = "Agregar", Bounds = new Rectangle(590, 294, 90, 27) };

        _batchGrid = CreateGrid("_batchGrid", new Rectangle(12, 328, 668, 190));
        AddColumn(_batchGrid, "Orden", 70);
        AddColumn(_batchGrid, "Código de barras", 110);
        AddColumn(_batchGrid, "Condición", 465);
        _addComment = new CheckBox
        {
            Name = "_addComment",
            Text = "Agregar comentario por muestras rechazadas",
            Checked = true,
            Bounds = new Rectangle(12, 526, 300, 22),
        };
        _removeButton = new Button { Name = "_removeButton", Text = "Quitar", Bounds = new Rectangle(398, 524, 90, 27) };
        _cancelButton = new Button { Name = "_cancelButton", Text = "Cancelar", Bounds = new Rectangle(494, 524, 90, 27) };
        _acceptButton = new Button { Name = "_acceptButton", Text = "Aceptar", Bounds = new Rectangle(590, 524, 90, 27) };
        _sendButton = new Button
        {
            Name = "_sendButton",
            Text = "Enviar rechazos (FTP)",
            Bounds = new Rectangle(12, 556, 180, 27),
        };

        var conditionsLabel = new Label
        {
            Text = "Condiciones de recepción y rechazo",
            Bounds = new Rectangle(692, 299, 290, 18),
        };
        _conditionsGrid = CreateGrid("_conditionsGrid", new Rectangle(692, 328, 296, 190));
        AddColumn(_conditionsGrid, "Código", 60);
        AddColumn(_conditionsGrid, "Descripción", 215);
        _conditionCode = new TextBox
        {
            Name = "_conditionCode",
            MaxLength = 5,
            PlaceholderText = "Código",
            Bounds = new Rectangle(692, 526, 60, 23),
        };
        _conditionName = new TextBox
        {
            Name = "_conditionName",
            MaxLength = CondicionMuestra.LargoMaximo,
            PlaceholderText = "Descripción",
            Bounds = new Rectangle(758, 526, 230, 23),
        };
        _createButton = new Button { Name = "_createButton", Text = "Crear", Bounds = new Rectangle(706, 556, 90, 27) };
        _updateButton = new Button { Name = "_updateButton", Text = "Modificar", Bounds = new Rectangle(802, 556, 90, 27) };
        _deleteButton = new Button { Name = "_deleteButton", Text = "Eliminar", Bounds = new Rectangle(898, 556, 90, 27) };
        _messageLabel = new Label { Name = "_messageLabel", Bounds = new Rectangle(12, 590, 976, 44) };

        Controls.AddRange(
        [
            dateLabel, _date, _scope, _scopeItem, _onlyRejected, _applyButton, pendingLabel, _pendingGrid,
            processedLabel, _processedGrid, barcodeLabel, _barcodeText, conditionLabel, _condition, _addButton,
            _batchGrid, _addComment, _removeButton, _cancelButton, _acceptButton, _sendButton, conditionsLabel,
            _conditionsGrid, _conditionCode, _conditionName, _createButton, _updateButton, _deleteButton,
            _messageLabel,
        ]);

        _scope.SelectedIndexChanged += (_, _) => FillScopeItems();
        _applyButton.Click += async (_, _) => await ApplyAsync();
        _onlyRejected.CheckedChanged += (_, _) => ShowList();
        // El lector de códigos termina cada lectura con Enter.
        _barcodeText.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                AddBarcode();
            }
        };
        _addButton.Click += (_, _) => AddBarcode();
        _pendingGrid.CellDoubleClick += (_, e) => AddRow(_pendingGrid, e.RowIndex);
        _processedGrid.CellDoubleClick += (_, e) => AddRow(_processedGrid, e.RowIndex);
        _removeButton.Click += (_, _) =>
        {
            if (_batchGrid.CurrentRow is { } row)
            {
                _batchGrid.Rows.Remove(row);
                ShowList();
            }
        };
        _cancelButton.Click += (_, _) =>
        {
            _batchGrid.Rows.Clear();
            ShowList();
        };
        _acceptButton.Click += async (_, _) => await AcceptAsync();
        _sendButton.Click += async (_, _) => await SendAsync();
        _conditionsGrid.SelectionChanged += (_, _) =>
        {
            if (_conditionsGrid.CurrentRow?.Tag is CondicionDto condition)
            {
                _conditionCode.Text = condition.Codigo;
                _conditionName.Text = condition.Descripcion;
            }

            UpdateButtons();
        };
        _createButton.Click += async (_, _) => await SaveConditionAsync(isNew: true);
        _updateButton.Click += async (_, _) => await SaveConditionAsync(isNew: false);
        _deleteButton.Click += async (_, _) => await DeleteConditionAsync();

        UpdateButtons();
        ResumeLayout(false);
        PerformLayout();
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var options = await _service.GetOptionsAsync(cancellationToken);
        var conditions = await _service.GetConditionsAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _options = options;
        FillScopeItems();
        ShowConditions(conditions);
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

    protected virtual bool Confirm(string question)
    {
        return MessageBox.Show(
            this, question, "AliquaLab", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK;
    }

    /// <summary>Pasa a la lista en proceso el tubo cuyo código se leyó.</summary>
    protected void AddBarcode()
    {
        var code = _barcodeText.Text.Trim();

        if (code.Length == 0 || IsBusy)
        {
            return;
        }

        _barcodeText.Clear();

        if (_list is null)
        {
            ShowError("Primero consulte las muestras con \"Aplicar\".");
            return;
        }

        var matches = _list.Pendientes.Concat(_list.Procesados)
            .Where(t => string.Equals(t.CodigoBarras, code, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (matches.Count == 0)
        {
            ShowError($"El código de barras {code} no está incluido en las muestras seleccionadas.");
        }
        else if (matches.Count > 1)
        {
            ShowError($"El código {code} corresponde a más de una orden; elíjala con doble clic en la lista.");
        }
        else
        {
            Add(matches[0]);
        }
    }

    private static DataGridView CreateGrid(string name, Rectangle bounds)
    {
        return new DataGridView
        {
            Name = name,
            Bounds = bounds,
            ReadOnly = true,
            MultiSelect = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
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

    private void ShowMessage(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    private void FillScopeItems()
    {
        _scopeItem.Items.Clear();
        var items = (AlcanceRecepcion)_scope.SelectedIndex switch
        {
            AlcanceRecepcion.Centro => _options?.Centros,
            AlcanceRecepcion.Agrupacion => _options?.Agrupaciones,
            _ => null,
        };

        foreach (var item in items ?? [])
        {
            _scopeItem.Items.Add(item);
        }

        _scopeItem.Enabled = _scope.SelectedIndex > 0 && !IsBusy;
    }

    private void ShowConditions(IReadOnlyList<CondicionDto> conditions)
    {
        _conditionsGrid.Rows.Clear();
        _condition.Items.Clear();

        foreach (var condition in conditions)
        {
            _conditionsGrid.Rows[_conditionsGrid.Rows.Add(condition.Codigo, condition.Descripcion)].Tag = condition;
            _condition.Items.Add(condition.Descripcion);
        }

        if (!conditions.Any(c => c.Descripcion == CondicionMuestra.Recepcionado))
        {
            _condition.Items.Insert(0, CondicionMuestra.Recepcionado);
        }

        _condition.Text = CondicionMuestra.Recepcionado;
        _conditionsGrid.ClearSelection();
        _conditionCode.Clear();
        _conditionName.Clear();
        UpdateButtons();
    }

    private async Task ApplyAsync()
    {
        var scope = (AlcanceRecepcion)_scope.SelectedIndex;
        var filter = new RecepcionFiltro(
            DateOnly.FromDateTime(_date.Value), scope, (_scopeItem.SelectedItem as LookupItem)?.Code ?? string.Empty);

        await RunAsync(async cancellationToken =>
        {
            ShowMessage(string.Empty);
            await RefreshListAsync(filter, cancellationToken);
        });
    }

    private async Task RefreshListAsync(RecepcionFiltro filter, CancellationToken cancellationToken)
    {
        // Mientras se consulta no queda a la vista la selección anterior.
        _list = null;
        _filter = null;
        ShowList();
        var list = await _service.ListAsync(filter, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _list = list;
        _filter = filter;
        ShowList();
    }

    private IEnumerable<TuboDto> Batch()
    {
        return _batchGrid.Rows.Cast<DataGridViewRow>().Select(r => (TuboDto)r.Tag!);
    }

    /// <summary>Muestra las listas sin los tubos que ya están en proceso.</summary>
    private void ShowList()
    {
        var taken = Batch().Select(t => (t.Unico, t.CodigoBarras)).ToHashSet();
        _pendingGrid.Rows.Clear();
        _processedGrid.Rows.Clear();

        foreach (var tube in _list?.Pendientes ?? [])
        {
            if (!taken.Contains((tube.Unico, tube.CodigoBarras)))
            {
                _pendingGrid.Rows[_pendingGrid.Rows.Add(tube.Numero, tube.CodigoBarras, tube.Contenido)].Tag = tube;
            }
        }

        foreach (var tube in _list?.Procesados ?? [])
        {
            if (!taken.Contains((tube.Unico, tube.CodigoBarras))
                && !(_onlyRejected.Checked && CondicionMuestra.EsAceptada(tube.Condicion)))
            {
                _processedGrid.Rows[_processedGrid.Rows.Add(tube.Numero, tube.CodigoBarras, tube.Condicion)].Tag = tube;
            }
        }

        UpdateButtons();
    }

    private void AddRow(DataGridView grid, int index)
    {
        if (!IsBusy && index >= 0 && grid.Rows[index].Tag is TuboDto tube)
        {
            Add(tube);
        }
    }

    private void Add(TuboDto tube)
    {
        if (Batch().Any(t => t.Unico == tube.Unico && t.CodigoBarras == tube.CodigoBarras))
        {
            ShowError($"El código {tube.CodigoBarras} ya está en proceso.");
            return;
        }

        var condition = _condition.Text.Trim();

        if (condition.Length == 0)
        {
            condition = CondicionMuestra.Recepcionado;
        }

        _batchGrid.Rows[_batchGrid.Rows.Add(tube.Numero, tube.CodigoBarras, condition)].Tag = tube;
        ShowMessage(string.Empty);
        ShowList();
        _barcodeText.Focus();
    }

    private async Task AcceptAsync()
    {
        if (_filter is not { } filter || _batchGrid.Rows.Count == 0)
        {
            return;
        }

        var tubes = _batchGrid.Rows.Cast<DataGridViewRow>()
            .Select(r => (Tube: (TuboDto)r.Tag!, Condition: (string)r.Cells[2].Value!))
            .Select(r => new TuboRecibido(r.Tube.Unico, r.Tube.CodigoBarras, r.Condition))
            .ToList();

        await RunAsync(async cancellationToken =>
        {
            var result = await _service.ReceiveAsync(
                new RecepcionInput(tubes, _addComment.Checked), cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            _batchGrid.Rows.Clear();
            var message = $"Muestras grabadas: {result.Grabados}.";

            if (result.SinCambios > 0)
            {
                message += $" Sin cambios: {result.SinCambios}.";
            }

            if (result.Omitidos.Count > 0)
            {
                message += " No se modificaron por tener exámenes ya validados o eliminados: "
                    + string.Join(", ", result.Omitidos) + ".";
            }

            ShowMessage(message);
            await RefreshListAsync(filter, cancellationToken);
        });
    }

    private async Task SendAsync()
    {
        if (_filter is not { } filter || !Confirm("¿Enviar al servidor web las muestras rechazadas de la selección?"))
        {
            return;
        }

        await RunAsync(async cancellationToken =>
        {
            ShowMessage(string.Empty);
            var sent = await _service.SendRejectionsAsync(filter, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            ShowMessage(sent == 0 ? "No hay muestras rechazadas para enviar." : $"Muestras rechazadas enviadas: {sent}.");
        });
    }

    private async Task SaveConditionAsync(bool isNew)
    {
        var selected = _conditionsGrid.CurrentRow?.Tag as CondicionDto;
        // Al modificar el código no cambia: se usa el de la fila elegida.
        var code = isNew ? _conditionCode.Text : selected?.Codigo ?? string.Empty;
        var condition = new CondicionDto(code, _conditionName.Text);

        await RunAsync(async cancellationToken =>
        {
            ShowMessage(string.Empty);
            await _service.SaveConditionAsync(condition, isNew, cancellationToken);
            var conditions = await _service.GetConditionsAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            ShowConditions(conditions);
        });
    }

    private async Task DeleteConditionAsync()
    {
        if (_conditionsGrid.CurrentRow?.Tag is not CondicionDto selected
            || !Confirm($"¿Eliminar la condición \"{selected.Descripcion}\"?"))
        {
            return;
        }

        await RunAsync(async cancellationToken =>
        {
            ShowMessage(string.Empty);
            await _service.DeleteConditionAsync(selected.Codigo, cancellationToken);
            var conditions = await _service.GetConditionsAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            ShowConditions(conditions);
        });
    }

    private void UpdateButtons()
    {
        var idle = !IsBusy;
        var processing = _batchGrid.Rows.Count > 0;
        // Con muestras en proceso no se cambia la selección: se perderían.
        _applyButton.Enabled = idle && !processing;
        _date.Enabled = idle && !processing;
        _scope.Enabled = idle && !processing;
        _scopeItem.Enabled = idle && !processing && _scope.SelectedIndex > 0;
        _barcodeText.ReadOnly = !idle;
        _addButton.Enabled = idle && _list is not null;
        _acceptButton.Enabled = idle && processing && _filter is not null;
        _removeButton.Enabled = idle && processing;
        _cancelButton.Enabled = idle && processing;
        _sendButton.Enabled = idle && !processing && _filter is not null && _options?.PuedeEnviarRechazos == true;

        var admin = idle && _options?.PuedeAdministrar == true;
        var selected = _conditionsGrid.SelectedRows.Count > 0;
        _conditionCode.ReadOnly = !admin;
        _conditionName.ReadOnly = !admin;
        _createButton.Enabled = admin;
        _updateButton.Enabled = admin && selected;
        _deleteButton.Enabled = admin && selected;
    }
}
