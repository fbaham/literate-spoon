using System.Globalization;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Prestaciones.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Prestaciones;

/// <summary>
/// Valorización de prestaciones (reemplaza <c>Menu72_PrestacionesValorizacion</c>): precios por lista, listas,
/// relaciones que asignan una lista y descuentos entre exámenes.
/// </summary>
public partial class ValorizacionForm : FormBase
{
    public const string ExportFileName = "listasdeprecios.xlsx";

    private const int FixedColumns = 3;
    private const int MaxRejectedShown = 15;

    private readonly IValorizacionService _pricing;
    private readonly ISpreadsheetService _spreadsheets;
    private readonly IFileDialogService _fileDialogs;
    private readonly TabControl _tabs;
    private readonly CheckedListBox _visibleLists;
    private readonly DataGridView _pricesGrid;
    private readonly Button _editPricesButton;
    private readonly Button _savePricesButton;
    private readonly Button _cancelPricesButton;
    private readonly Button _exportButton;
    private readonly Button _importButton;
    private readonly ComboBox _importList;
    private readonly ComboBox _importMatch;
    private readonly NumericUpDown _codeColumn;
    private readonly NumericUpDown _priceColumn;
    private readonly CheckBox _threeColumns;
    private readonly Label _messageLabel;
    private IReadOnlyList<ListaPrecios> _lists = [];
    private IReadOnlyList<ExamenValorizadoDto> _exams = [];
    private bool _editingPrices;
    private bool _filling;

    public ValorizacionForm(
        IValorizacionService pricing,
        ISpreadsheetService spreadsheets,
        IFileDialogService fileDialogs,
        ILogger<ValorizacionForm> logger)
        : base(logger)
    {
        _pricing = pricing;
        _spreadsheets = spreadsheets;
        _fileDialogs = fileDialogs;

        SuspendLayout();
        Name = "ValorizacionForm";
        Text = "AliquaLab - Valorización de prestaciones";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(960, 600);
        MinimumSize = new Size(976, 520);
        StartPosition = FormStartPosition.CenterParent;

        _tabs = new TabControl
        {
            Name = "_tabs",
            Bounds = new Rectangle(8, 8, 944, 538),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };
        _messageLabel = new Label
        {
            Name = "_messageLabel",
            Bounds = new Rectangle(8, 552, 944, 40),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };

        // Precios
        var pricesPage = CreatePage("_pricesPage", "Precios");
        var visibleLabel = new Label { Text = "Listas visibles", Bounds = new Rectangle(8, 8, 150, 18) };
        _visibleLists = new CheckedListBox
        {
            Name = "_visibleLists",
            Bounds = new Rectangle(8, 28, 160, 392),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left,
            CheckOnClick = true,
            IntegralHeight = false,
        };
        _pricesGrid = CreateGrid("_pricesGrid", new Rectangle(176, 8, 752, 412));
        _pricesGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
        _pricesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

        _editPricesButton = CreateButton("_editPricesButton", "Modificar precios", new Rectangle(176, 428, 120, 28));
        _savePricesButton = CreateButton("_savePricesButton", "Guardar", new Rectangle(302, 428, 80, 28));
        _cancelPricesButton = CreateButton("_cancelPricesButton", "Cancelar", new Rectangle(388, 428, 80, 28));
        _exportButton = CreateButton("_exportButton", "Exportar...", new Rectangle(838, 428, 90, 28));
        _exportButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

        var importListLabel = CreateBottomLabel("Importar a", 8, 475, 66);
        _importList = CreateCombo("_importList", new Rectangle(76, 472, 160, 23));
        var matchLabel = CreateBottomLabel("Código", 246, 475, 48);
        _importMatch = CreateCombo("_importMatch", new Rectangle(296, 472, 100, 23));
        _importMatch.Items.AddRange(["Genérico", "Interno"]);
        _importMatch.SelectedIndex = 0;
        var codeLabel = CreateBottomLabel("Col. código", 406, 475, 72);
        _codeColumn = CreateColumnBox("_codeColumn", 480, 1);
        var priceLabel = CreateBottomLabel("Col. precio", 538, 475, 70);
        _priceColumn = CreateColumnBox("_priceColumn", 610, 2);
        _threeColumns = new CheckBox
        {
            Name = "_threeColumns",
            Text = "Unir con col. 2 y 3",
            Bounds = new Rectangle(670, 473, 140, 22),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
        };
        _importButton = CreateButton("_importButton", "Importar...", new Rectangle(838, 470, 90, 28));
        _importButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        foreach (var control in new Control[] { _editPricesButton, _savePricesButton, _cancelPricesButton })
        {
            control.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        }

        pricesPage.Controls.AddRange(
        [
            visibleLabel, _visibleLists, _pricesGrid, _editPricesButton, _savePricesButton, _cancelPricesButton,
            _exportButton, importListLabel, _importList, matchLabel, _importMatch, codeLabel, _codeColumn,
            priceLabel, _priceColumn, _threeColumns, _importButton,
        ]);

        _tabs.TabPages.AddRange(
            [pricesPage, CreateListsPage(), CreateRelationsPage(), CreateDiscountsPage()]);
        Controls.AddRange([_tabs, _messageLabel]);

        _visibleLists.ItemCheck += (_, e) => ShowList(e.Index, e.NewValue == CheckState.Checked);
        _editPricesButton.Click += (_, _) => SetEditingPrices(true);
        _savePricesButton.Click += async (_, _) => await SavePricesAsync();
        _cancelPricesButton.Click += (_, _) =>
        {
            SetEditingPrices(false);
            FillPrices();
        };
        _exportButton.Click += async (_, _) => await ExportAsync();
        _importButton.Click += async (_, _) => await ImportAsync();

        UpdateButtons();
        ResumeLayout(false);
    }

    protected override Task LoadAsync(CancellationToken cancellationToken)
    {
        return ReloadAsync(cancellationToken);
    }

    protected override void OnBusyChanged(bool busy)
    {
        _tabs.Enabled = !busy;
        UpdateButtons();
    }

    /// <summary>Pregunta antes de una operación que no se puede deshacer; la respuesta por omisión es no.</summary>
    protected virtual bool Confirm(string title, string message)
    {
        return MessageBox.Show(
            this, message, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.OK;
    }

    protected virtual void ShowRejectedRows(string detail)
    {
        MessageBox.Show(this, detail, "Filas rechazadas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private async Task ReloadAsync(CancellationToken cancellationToken)
    {
        var lists = await _pricing.GetListsAsync(cancellationToken);
        var exams = await _pricing.GetPricesAsync(cancellationToken);
        var conditions = await _pricing.GetConditionsAsync(cancellationToken);
        var relations = await _pricing.GetRelationsAsync(cancellationToken);
        var discounts = await _pricing.GetDiscountsAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        var hidden = _lists
            .Where((_, i) => i < _visibleLists.Items.Count && !_visibleLists.GetItemChecked(i))
            .Select(l => l.Numero)
            .ToHashSet();

        _lists = lists;
        _exams = exams;

        _filling = true;
        _visibleLists.Items.Clear();

        foreach (var list in _lists)
        {
            _visibleLists.Items.Add(ListTitle(list), !hidden.Contains(list.Numero));
        }

        _filling = false;
        FillCombo(_importList, _lists.Select(l => new Choice(l.Numero.ToString(CultureInfo.InvariantCulture), ListTitle(l))));

        FillPrices();
        FillLists();
        FillRelations(conditions, relations);
        FillDiscounts(discounts);
        UpdateButtons();
    }

    private void FillPrices()
    {
        _pricesGrid.Rows.Clear();
        _pricesGrid.Columns.Clear();
        AddColumn(_pricesGrid, "Código", 80);
        AddColumn(_pricesGrid, "Prestación", 220);
        AddColumn(_pricesGrid, "Genérico", 80);
        _pricesGrid.Columns[FixedColumns - 1].Frozen = true;

        for (var i = 0; i < _lists.Count; i++)
        {
            var column = AddColumn(_pricesGrid, $"Lista {_lists[i].Numero}", 70);
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            column.Visible = _visibleLists.GetItemChecked(i);
        }

        foreach (var exam in _exams)
        {
            var values = new List<object> { exam.Codigo, exam.Nombre, exam.Generico };
            values.AddRange(_lists.Select(l => PriceText(exam, l.Numero)));
            var row = _pricesGrid.Rows[_pricesGrid.Rows.Add([.. values])];
            row.Tag = exam;
        }

        ApplyReadOnly();
    }

    private void ShowList(int index, bool visible)
    {
        if (!_filling && FixedColumns + index < _pricesGrid.Columns.Count)
        {
            _pricesGrid.Columns[FixedColumns + index].Visible = visible;
        }
    }

    private void SetEditingPrices(bool editing)
    {
        _editingPrices = editing;
        ApplyReadOnly();
        UpdateButtons();
        ShowMessage(editing ? "Escriba los precios y pulse Guardar. Una celda vacía quita ese precio." : string.Empty);
    }

    private void ApplyReadOnly()
    {
        for (var i = 0; i < _pricesGrid.Columns.Count; i++)
        {
            _pricesGrid.Columns[i].ReadOnly = i < FixedColumns || !_editingPrices;
        }
    }

    private async Task SavePricesAsync()
    {
        if (IsBusy || !_pricesGrid.EndEdit())
        {
            return;
        }

        var changes = new List<PrecioCambio>();

        foreach (DataGridViewRow row in _pricesGrid.Rows)
        {
            var exam = (ExamenValorizadoDto)row.Tag!;

            for (var i = 0; i < _lists.Count; i++)
            {
                var text = Convert.ToString(row.Cells[FixedColumns + i].Value, CultureInfo.InvariantCulture)?.Trim()
                    ?? string.Empty;

                if (text == PriceText(exam, _lists[i].Numero))
                {
                    continue;
                }

                long? value = null;

                if (text.Length > 0)
                {
                    if (!TryParseAmount(text, out var amount))
                    {
                        ShowMessage($"El precio \"{text}\" de {exam.Codigo} en la lista {_lists[i].Numero} no es un número entero.");
                        return;
                    }

                    value = amount;
                }

                changes.Add(new PrecioCambio(exam.Codigo, _lists[i].Numero, value));
            }
        }

        var saved = await RunAsync(async cancellationToken =>
        {
            await _pricing.SavePricesAsync(changes, cancellationToken);
            _editingPrices = false;
            await ReloadAsync(cancellationToken);
        });

        if (saved)
        {
            ShowMessage($"Precios guardados: {changes.Count}.");
        }
    }

    private async Task ExportAsync()
    {
        if (IsBusy || _fileDialogs.SelectFolder(this) is not { } folder)
        {
            return;
        }

        var path = Path.Combine(folder, ExportFileName);

        if (File.Exists(path) && !Confirm("Exportar precios", $"Ya existe {ExportFileName} en la carpeta. ¿Reemplazarlo?"))
        {
            return;
        }

        var visible = _lists.Where((_, i) => _visibleLists.GetItemChecked(i)).Select(l => l.Numero).ToList();

        var exported = await RunAsync(async cancellationToken =>
        {
            var table = await _pricing.BuildExportAsync(visible, cancellationToken);
            await _spreadsheets.ExportAsync(path, table, "Hoja1", cancellationToken);
        });

        if (exported)
        {
            ShowMessage($"Listado generado en {path}");
        }
    }

    private async Task ImportAsync()
    {
        if (IsBusy || SelectedCode(_importList) is not { Length: > 0 } selected)
        {
            ShowMessage("Elija la lista a la que se importan los precios.");
            return;
        }

        var options = new ImportacionPreciosOptions
        {
            Lista = int.Parse(selected, CultureInfo.InvariantCulture),
            Codigo = _importMatch.SelectedIndex == 0 ? CodigoImportacion.Generico : CodigoImportacion.Codigo,
            ColumnaCodigo = (int)_codeColumn.Value,
            ColumnaPrecio = (int)_priceColumn.Value,
            CodigoEnTresColumnas = _threeColumns.Checked,
        };

        var explanation =
            $"Se lee la primera hoja de la planilla: código en la columna {options.ColumnaCodigo}" +
            (options.CodigoEnTresColumnas ? " (unido a las columnas 2 y 3)" : string.Empty) +
            $" y precio en la columna {options.ColumnaPrecio}." + Environment.NewLine +
            $"Los precios de la lista {options.Lista} se reemplazan para los códigos que vengan. ¿Continuar?";

        if (!Confirm("Importar precios", explanation)
            || _fileDialogs.OpenFile(this, FileTypeFilter.Excel) is not { } path)
        {
            return;
        }

        ImportacionPreciosResult? result = null;

        await RunAsync(async cancellationToken =>
        {
            ShowMessage("Importando...");
            var table = await _spreadsheets.ImportAsync(path, cancellationToken: cancellationToken);
            result = await _pricing.ImportAsync(table, options, cancellationToken);
            _editingPrices = false;
            await ReloadAsync(cancellationToken);
        });

        // Sin resultado falló, y el mensaje de error ya está a la vista.
        if (result is null || IsDisposed)
        {
            return;
        }

        ShowMessage(
            $"Importación terminada. Filas leídas: {result.Leidas}. Precios grabados: {result.Actualizados}. " +
            $"Filas rechazadas: {result.Rechazadas.Count}.");

        if (result.Rechazadas.Count > 0)
        {
            var lines = result.Rechazadas.Take(MaxRejectedShown).Select(r => $"Fila {r.Fila}: {r.Motivo}").ToList();

            if (result.Rechazadas.Count > MaxRejectedShown)
            {
                lines.Add($"... y {result.Rechazadas.Count - MaxRejectedShown} más.");
            }

            ShowRejectedRows(string.Join(Environment.NewLine, lines));
        }
    }

    private void UpdateButtons()
    {
        var idle = !IsBusy;
        _editPricesButton.Enabled = idle && !_editingPrices && _lists.Count > 0;
        _savePricesButton.Enabled = idle && _editingPrices;
        _cancelPricesButton.Enabled = idle && _editingPrices;
        _importButton.Enabled = idle && !_editingPrices && _lists.Count > 0;
        _exportButton.Enabled = idle && !_editingPrices && _exams.Count > 0;
        UpdateEditorButtons(idle);
    }

    private void ShowMessage(string message)
    {
        _messageLabel.Text = message;
    }

    private static string PriceText(ExamenValorizadoDto exam, int list)
    {
        return exam.Precios.TryGetValue(list, out var price) ? price.ToString(CultureInfo.InvariantCulture) : string.Empty;
    }

    private static bool TryParseAmount(string text, out long amount)
    {
        return long.TryParse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out amount);
    }

    private static string ListTitle(ListaPrecios list)
    {
        return $"Lista {list.Numero} - {list.Nombre}";
    }

    private static TabPage CreatePage(string name, string title)
    {
        // El tamaño inicial fija las distancias de los controles anclados.
        return new TabPage { Name = name, Text = title, Size = new Size(936, 510), UseVisualStyleBackColor = true };
    }

    private static DataGridView CreateGrid(string name, Rectangle bounds)
    {
        return new DataGridView
        {
            Name = name,
            Bounds = bounds,
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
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

    private static DataGridViewColumn AddColumn(DataGridView grid, string title, int width)
    {
        var column = new DataGridViewTextBoxColumn
        {
            HeaderText = title,
            Width = width,
            FillWeight = width,
            SortMode = DataGridViewColumnSortMode.NotSortable,
        };
        grid.Columns.Add(column);
        return column;
    }

    private static Button CreateButton(string name, string text, Rectangle bounds)
    {
        return new Button { Name = name, Text = text, Bounds = bounds, UseVisualStyleBackColor = true };
    }

    private static ComboBox CreateCombo(string name, Rectangle bounds)
    {
        return new ComboBox
        {
            Name = name,
            Bounds = bounds,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
        };
    }

    private static Label CreateBottomLabel(string text, int x, int y, int width)
    {
        return new Label { Text = text, Bounds = new Rectangle(x, y, width, 20), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
    }

    private static NumericUpDown CreateColumnBox(string name, int x, int value)
    {
        return new NumericUpDown
        {
            Name = name,
            Bounds = new Rectangle(x, 472, 48, 23),
            Minimum = 1,
            Maximum = 100,
            Value = value,
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
        };
    }

    private static void FillCombo(ComboBox combo, IEnumerable<Choice> choices)
    {
        var selected = SelectedCode(combo);
        combo.Items.Clear();
        combo.Items.AddRange([.. choices]);
        Select(combo, selected);
    }

    private static string? SelectedCode(ComboBox combo)
    {
        return (combo.SelectedItem as Choice)?.Code;
    }

    private static void Select(ComboBox combo, string? code)
    {
        combo.SelectedIndex = combo.Items.Cast<object>().ToList()
            .FindIndex(i => i is Choice choice && string.Equals(choice.Code, code, StringComparison.OrdinalIgnoreCase));
    }

    private sealed record Choice(string Code, string Title)
    {
        public override string ToString() => Title;
    }
}
