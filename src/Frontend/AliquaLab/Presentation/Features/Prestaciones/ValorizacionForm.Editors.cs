using System.Globalization;
using AliquaLab.Application.Features.Prestaciones.Dtos;
using AliquaLab.Domain.Entities;

namespace AliquaLab.Presentation.Features.Prestaciones;

/// <summary>
/// Pestañas de listas, relaciones y descuentos: una grilla y, debajo, el registro elegido. "Nuevo" deja los campos en
/// blanco y "Guardar" crea o modifica.
/// </summary>
public partial class ValorizacionForm
{
    private const int Conditions = 3;

    private DataGridView _listsGrid = null!;
    private TextBox _listNumber = null!;
    private TextBox _listName = null!;
    private ComboBox _listBase = null!;
    private TextBox _listFirst = null!;
    private TextBox _listSecond = null!;
    private CheckBox _listTens = null!;
    private CheckBox _listDual = null!;
    private Button _newListButton = null!;
    private Button _saveListButton = null!;
    private Button _deleteListButton = null!;
    private Button _calculateButton = null!;
    private bool _newList = true;

    private DataGridView _relationsGrid = null!;
    private ComboBox[] _conditionCombos = null!;
    private ComboBox[] _valueCombos = null!;
    private ComboBox _relationList = null!;
    private Button _newRelationButton = null!;
    private Button _saveRelationButton = null!;
    private Button _deleteRelationButton = null!;
    private IReadOnlyList<CondicionPreciosDto> _conditions = [];
    private int? _relationIndex;

    private DataGridView _discountsGrid = null!;
    private ComboBox _firstExam = null!;
    private ComboBox _secondExam = null!;
    private TextBox _initialValue = null!;
    private TextBox _finalValue = null!;
    private Button _newDiscountButton = null!;
    private Button _saveDiscountButton = null!;
    private Button _deleteDiscountButton = null!;
    private int? _discountIndex;

    private TabPage CreateListsPage()
    {
        var page = CreatePage("_listsPage", "Listas");
        _listsGrid = CreateGrid("_listsGrid", new Rectangle(8, 8, 920, 380));
        AddColumn(_listsGrid, "Número", 60);
        AddColumn(_listsGrid, "Nombre", 220);
        AddColumn(_listsGrid, "Depende de", 100);
        AddColumn(_listsGrid, "% 1", 60);
        AddColumn(_listsGrid, "% 2", 60);
        AddColumn(_listsGrid, "A decenas", 70);
        AddColumn(_listsGrid, "Dual", 50);
        _listsGrid.ReadOnly = true;

        _listNumber = CreateTextBox("_listNumber", new Rectangle(66, 398, 60, 23), 5);
        _listName = CreateTextBox("_listName", new Rectangle(196, 398, 220, 23), 50);
        _listBase = CreateCombo("_listBase", new Rectangle(510, 398, 220, 23));
        _listFirst = CreateTextBox("_listFirst", new Rectangle(66, 430, 60, 23), 10);
        _listSecond = CreateTextBox("_listSecond", new Rectangle(196, 430, 60, 23), 5);
        _listTens = CreateCheckBox("_listTens", "Redondear a decenas", 272, 430, 150);
        _listDual = CreateCheckBox("_listDual", "Dual", 430, 430, 70);

        _newListButton = CreateEditorButton("_newListButton", "Nuevo", 8, 80);
        _saveListButton = CreateEditorButton("_saveListButton", "Guardar", 94, 80);
        _deleteListButton = CreateEditorButton("_deleteListButton", "Eliminar", 180, 80);
        _calculateButton = CreateEditorButton("_calculateButton", "Calcular precios", 286, 120);

        page.Controls.AddRange(
        [
            _listsGrid,
            CreateBottomLabel("Número", 8, 401, 56), _listNumber,
            CreateBottomLabel("Nombre", 136, 401, 56), _listName,
            CreateBottomLabel("Depende de", 428, 401, 78), _listBase,
            CreateBottomLabel("% 1", 8, 433, 56), _listFirst,
            CreateBottomLabel("% 2", 136, 433, 56), _listSecond,
            _listTens, _listDual, _newListButton, _saveListButton, _deleteListButton, _calculateButton,
        ]);

        _listsGrid.SelectionChanged += (_, _) => ShowSelectedList();
        _newListButton.Click += (_, _) => ClearList();
        _saveListButton.Click += async (_, _) => await SaveListAsync();
        _deleteListButton.Click += async (_, _) => await DeleteListAsync();
        _calculateButton.Click += async (_, _) => await CalculateAsync();

        return page;
    }

    private TabPage CreateRelationsPage()
    {
        var page = CreatePage("_relationsPage", "Relaciones");
        _relationsGrid = CreateGrid("_relationsGrid", new Rectangle(8, 8, 920, 348));
        AddColumn(_relationsGrid, "Condición 1", 200);
        AddColumn(_relationsGrid, "Condición 2", 200);
        AddColumn(_relationsGrid, "Condición 3", 200);
        AddColumn(_relationsGrid, "Lista", 60);
        _relationsGrid.ReadOnly = true;
        page.Controls.Add(_relationsGrid);

        _conditionCombos = new ComboBox[Conditions];
        _valueCombos = new ComboBox[Conditions];

        for (var i = 0; i < Conditions; i++)
        {
            var y = 364 + (i * 30);
            var index = i;
            _conditionCombos[i] = CreateCombo($"_condition{i + 1}", new Rectangle(86, y, 220, 23));
            _valueCombos[i] = CreateCombo($"_value{i + 1}", new Rectangle(316, y, 300, 23));
            _conditionCombos[i].SelectedIndexChanged += (_, _) => FillValues(index);
            page.Controls.AddRange(
                [CreateBottomLabel($"Condición {i + 1}", 8, y + 3, 76), _conditionCombos[i], _valueCombos[i]]);
        }

        _relationList = CreateCombo("_relationList", new Rectangle(676, 364, 220, 23));
        _newRelationButton = CreateEditorButton("_newRelationButton", "Nuevo", 8, 80);
        _saveRelationButton = CreateEditorButton("_saveRelationButton", "Guardar", 94, 80);
        _deleteRelationButton = CreateEditorButton("_deleteRelationButton", "Eliminar", 180, 80);
        page.Controls.AddRange(
        [
            CreateBottomLabel("Lista", 630, 367, 40), _relationList,
            _newRelationButton, _saveRelationButton, _deleteRelationButton,
        ]);

        _relationsGrid.SelectionChanged += (_, _) => ShowSelectedRelation();
        _newRelationButton.Click += (_, _) => ClearRelation();
        _saveRelationButton.Click += async (_, _) => await SaveRelationAsync();
        _deleteRelationButton.Click += async (_, _) => await DeleteRelationAsync();

        return page;
    }

    private TabPage CreateDiscountsPage()
    {
        var page = CreatePage("_discountsPage", "Descuentos");
        _discountsGrid = CreateGrid("_discountsGrid", new Rectangle(8, 8, 920, 380));
        AddColumn(_discountsGrid, "Examen 1", 240);
        AddColumn(_discountsGrid, "Examen 2", 240);
        AddColumn(_discountsGrid, "Inicial", 80);
        AddColumn(_discountsGrid, "Final", 80);
        _discountsGrid.ReadOnly = true;

        _firstExam = CreateCombo("_firstExam", new Rectangle(76, 398, 300, 23));
        _secondExam = CreateCombo("_secondExam", new Rectangle(76, 430, 300, 23));
        _initialValue = CreateTextBox("_initialValue", new Rectangle(440, 398, 90, 23), 10);
        _finalValue = CreateTextBox("_finalValue", new Rectangle(440, 430, 90, 23), 10);
        _newDiscountButton = CreateEditorButton("_newDiscountButton", "Nuevo", 8, 80);
        _saveDiscountButton = CreateEditorButton("_saveDiscountButton", "Guardar", 94, 80);
        _deleteDiscountButton = CreateEditorButton("_deleteDiscountButton", "Eliminar", 180, 80);

        page.Controls.AddRange(
        [
            _discountsGrid,
            CreateBottomLabel("Examen 1", 8, 401, 66), _firstExam,
            CreateBottomLabel("Examen 2", 8, 433, 66), _secondExam,
            CreateBottomLabel("Inicial", 390, 401, 46), _initialValue,
            CreateBottomLabel("Final", 390, 433, 46), _finalValue,
            _newDiscountButton, _saveDiscountButton, _deleteDiscountButton,
        ]);

        _discountsGrid.SelectionChanged += (_, _) => ShowSelectedDiscount();
        _newDiscountButton.Click += (_, _) => ClearDiscount();
        _saveDiscountButton.Click += async (_, _) => await SaveDiscountAsync();
        _deleteDiscountButton.Click += async (_, _) => await DeleteDiscountAsync();

        return page;
    }

    private void FillLists()
    {
        FillCombo(_listBase, ListChoices().Prepend(new Choice("0", "(ninguna)")));

        _filling = true;
        _listsGrid.Rows.Clear();

        foreach (var list in _lists)
        {
            var row = _listsGrid.Rows[_listsGrid.Rows.Add(
                list.Numero,
                list.Nombre,
                list.Dependencia > 0 ? $"Lista {list.Dependencia}" : string.Empty,
                list.Primario,
                list.Secundario,
                list.Decenas ? "Sí" : string.Empty,
                list.Dual ? "Sí" : string.Empty)];
            row.Tag = list;
        }

        _listsGrid.ClearSelection();
        _filling = false;
        ClearList();
    }

    private void ShowSelectedList()
    {
        if (_filling || _listsGrid.SelectedRows.Count == 0 || _listsGrid.SelectedRows[0].Tag is not ListaPrecios list)
        {
            return;
        }

        _newList = false;
        _listNumber.Text = list.Numero.ToString(CultureInfo.InvariantCulture);
        _listNumber.ReadOnly = true;
        _listName.Text = list.Nombre;
        Select(_listBase, list.Dependencia.ToString(CultureInfo.InvariantCulture));
        _listFirst.Text = list.Primario;
        _listSecond.Text = list.Secundario;
        _listTens.Checked = list.Decenas;
        _listDual.Checked = list.Dual;
        UpdateButtons();
    }

    private void ClearList()
    {
        _newList = true;
        _filling = true;
        _listsGrid.ClearSelection();
        _filling = false;
        _listNumber.ReadOnly = false;
        _listNumber.Text = _listName.Text = _listFirst.Text = _listSecond.Text = string.Empty;
        Select(_listBase, "0");
        _listTens.Checked = _listDual.Checked = false;
        UpdateButtons();
    }

    private async Task SaveListAsync()
    {
        if (!int.TryParse(_listNumber.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var number))
        {
            ShowMessage("El número de lista debe ser un número entero.");
            return;
        }

        var list = new ListaPrecios
        {
            Numero = number,
            Nombre = _listName.Text,
            Dependencia = int.Parse(SelectedCode(_listBase) ?? "0", CultureInfo.InvariantCulture),
            Primario = _listFirst.Text,
            Secundario = _listSecond.Text,
            Decenas = _listTens.Checked,
            Dual = _listDual.Checked,
        };
        var isNew = _newList;

        await ChangeAsync(
            token => isNew ? _pricing.CreateListAsync(list, token) : _pricing.UpdateListAsync(list, token),
            "Lista guardada.");
    }

    private async Task DeleteListAsync()
    {
        if (_listsGrid.SelectedRows.Count == 0
            || _listsGrid.SelectedRows[0].Tag is not ListaPrecios list
            || !Confirm("Eliminar lista", $"¿Eliminar la lista {list.Numero}? Sus precios se conservan."))
        {
            return;
        }

        await ChangeAsync(token => _pricing.DeleteListAsync(list.Numero, token), "Lista eliminada.");
    }

    private async Task CalculateAsync()
    {
        if (_listsGrid.SelectedRows.Count == 0
            || _listsGrid.SelectedRows[0].Tag is not ListaPrecios list
            || !Confirm(
                "Calcular precios",
                $"Se reemplazarán los precios de la lista {list.Numero} calculándolos desde la lista " +
                $"{list.Dependencia}. ¿Continuar?"))
        {
            return;
        }

        CalculoListaResult? result = null;
        await ChangeAsync(
            async token => result = await _pricing.CalculateListAsync(list.Numero, token), string.Empty);

        if (result is not null)
        {
            ShowMessage(
                $"Precios calculados: {result.Calculados}. Sin precio base (se conservan): {result.SinPrecioBase}.");
        }
    }

    private void FillRelations(IReadOnlyList<CondicionPreciosDto> conditions, IReadOnlyList<RelacionDto> relations)
    {
        _conditions = conditions;

        foreach (var combo in _conditionCombos)
        {
            FillCombo(combo, conditions
                .Select(c => new Choice(c.Numero.ToString(CultureInfo.InvariantCulture), c.Nombre))
                .Prepend(new Choice("0", "(ninguna)")));
        }

        FillCombo(_relationList, ListChoices());

        _filling = true;
        _relationsGrid.Rows.Clear();

        foreach (var relation in relations)
        {
            var texts = Enumerable.Range(0, Conditions)
                .Select(i => i < relation.Condiciones.Count
                    ? $"{relation.Condiciones[i].ElementoNombre}: {relation.Condiciones[i].ValorNombre}"
                    : string.Empty)
                .ToList();
            var row = _relationsGrid.Rows[_relationsGrid.Rows.Add(texts[0], texts[1], texts[2], relation.Lista)];
            row.Tag = relation;
        }

        _relationsGrid.ClearSelection();
        _filling = false;
        ClearRelation();
    }

    private void FillValues(int index)
    {
        var number = SelectedCode(_conditionCombos[index]);
        var condition = _conditions.FirstOrDefault(c => c.Numero.ToString(CultureInfo.InvariantCulture) == number);
        _valueCombos[index].Items.Clear();
        _valueCombos[index].Items.AddRange(
            [.. condition?.Valores.Select(v => new Choice(v.Codigo, v.Nombre)) ?? []]);
    }

    private void ShowSelectedRelation()
    {
        if (_filling || _relationsGrid.SelectedRows.Count == 0
            || _relationsGrid.SelectedRows[0].Tag is not RelacionDto relation)
        {
            return;
        }

        _relationIndex = relation.Indice;

        for (var i = 0; i < Conditions; i++)
        {
            var condition = i < relation.Condiciones.Count ? relation.Condiciones[i] : null;
            Select(_conditionCombos[i], (condition?.Elemento ?? 0).ToString(CultureInfo.InvariantCulture));
            FillValues(i);
            Select(_valueCombos[i], condition?.Codigo);
        }

        Select(_relationList, relation.Lista.ToString(CultureInfo.InvariantCulture));
        UpdateButtons();
    }

    private void ClearRelation()
    {
        _relationIndex = null;
        _filling = true;
        _relationsGrid.ClearSelection();
        _filling = false;

        for (var i = 0; i < Conditions; i++)
        {
            Select(_conditionCombos[i], "0");
            FillValues(i);
        }

        _relationList.SelectedIndex = -1;
        UpdateButtons();
    }

    private async Task SaveRelationAsync()
    {
        var values = new List<CondicionValor>();

        for (var i = 0; i < Conditions; i++)
        {
            if (SelectedCode(_conditionCombos[i]) is { } number && number != "0")
            {
                values.Add(new CondicionValor(
                    int.Parse(number, CultureInfo.InvariantCulture), SelectedCode(_valueCombos[i]) ?? string.Empty));
            }
        }

        var input = new RelacionInput(
            _relationIndex, values, int.Parse(SelectedCode(_relationList) ?? "0", CultureInfo.InvariantCulture));

        await ChangeAsync(token => _pricing.SaveRelationAsync(input, token), "Relación guardada.");
    }

    private async Task DeleteRelationAsync()
    {
        if (_relationIndex is not { } index || !Confirm("Eliminar relación", "¿Eliminar la relación elegida?"))
        {
            return;
        }

        await ChangeAsync(token => _pricing.DeleteRelationAsync(index, token), "Relación eliminada.");
    }

    private void FillDiscounts(IReadOnlyList<DescuentoDto> discounts)
    {
        var exams = _exams
            .OrderBy(e => e.Compacto, StringComparer.CurrentCultureIgnoreCase)
            .Select(e => new Choice(e.Codigo, $"{(e.Compacto.Length > 0 ? e.Compacto : e.Nombre)} ({e.Codigo})"))
            .ToList();
        FillCombo(_firstExam, exams);
        FillCombo(_secondExam, exams);

        _filling = true;
        _discountsGrid.Rows.Clear();

        foreach (var discount in discounts)
        {
            var row = _discountsGrid.Rows[_discountsGrid.Rows.Add(
                discount.Nombre1, discount.Nombre2, discount.Inicial, discount.Final)];
            row.Tag = discount;
        }

        _discountsGrid.ClearSelection();
        _filling = false;
        ClearDiscount();
    }

    private void ShowSelectedDiscount()
    {
        if (_filling || _discountsGrid.SelectedRows.Count == 0
            || _discountsGrid.SelectedRows[0].Tag is not DescuentoDto discount)
        {
            return;
        }

        _discountIndex = discount.Indice;
        Select(_firstExam, discount.Codigo1);
        Select(_secondExam, discount.Codigo2);
        _initialValue.Text = discount.Inicial.ToString(CultureInfo.InvariantCulture);
        _finalValue.Text = discount.Final.ToString(CultureInfo.InvariantCulture);
        UpdateButtons();
    }

    private void ClearDiscount()
    {
        _discountIndex = null;
        _filling = true;
        _discountsGrid.ClearSelection();
        _filling = false;
        _firstExam.SelectedIndex = _secondExam.SelectedIndex = -1;
        _initialValue.Text = _finalValue.Text = string.Empty;
        UpdateButtons();
    }

    private async Task SaveDiscountAsync()
    {
        if (!TryParseAmount(_initialValue.Text, out var initial) || !TryParseAmount(_finalValue.Text, out var final))
        {
            ShowMessage("Los valores inicial y final deben ser números enteros.");
            return;
        }

        var input = new DescuentoInput(
            _discountIndex,
            SelectedCode(_firstExam) ?? string.Empty,
            SelectedCode(_secondExam) ?? string.Empty,
            initial,
            final);

        await ChangeAsync(token => _pricing.SaveDiscountAsync(input, token), "Descuento guardado.");
    }

    private async Task DeleteDiscountAsync()
    {
        if (_discountIndex is not { } index || !Confirm("Eliminar descuento", "¿Eliminar el descuento elegido?"))
        {
            return;
        }

        await ChangeAsync(token => _pricing.DeleteDiscountAsync(index, token), "Descuento eliminado.");
    }

    /// <summary>Graba y vuelve a leer todo; los cambios de precios sin guardar se descartan.</summary>
    private async Task ChangeAsync(Func<CancellationToken, Task> change, string done)
    {
        if (_editingPrices)
        {
            ShowMessage("Guarde o cancele primero los cambios de precios.");
            return;
        }

        var changed = await RunAsync(async cancellationToken =>
        {
            await change(cancellationToken);
            await ReloadAsync(cancellationToken);
        });

        if (changed)
        {
            ShowMessage(done);
        }
    }

    private void UpdateEditorButtons(bool idle)
    {
        // Se llama también durante la construcción, antes de que existan todas las pestañas.
        if (_deleteDiscountButton is null)
        {
            return;
        }

        var list = _newList || _listsGrid.SelectedRows.Count == 0 ? null : _listsGrid.SelectedRows[0].Tag as ListaPrecios;
        _newListButton.Enabled = _saveListButton.Enabled = idle;
        _deleteListButton.Enabled = idle && list is not null;
        _calculateButton.Enabled = idle && list is { Dependencia: > 0 };
        _newRelationButton.Enabled = _saveRelationButton.Enabled = idle;
        _deleteRelationButton.Enabled = idle && _relationIndex is not null;
        _newDiscountButton.Enabled = _saveDiscountButton.Enabled = idle;
        _deleteDiscountButton.Enabled = idle && _discountIndex is not null;
    }

    private IEnumerable<Choice> ListChoices()
    {
        return _lists.Select(l => new Choice(l.Numero.ToString(CultureInfo.InvariantCulture), ListTitle(l)));
    }

    private static TextBox CreateTextBox(string name, Rectangle bounds, int maxLength)
    {
        return new TextBox { Name = name, Bounds = bounds, MaxLength = maxLength, Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
    }

    private static CheckBox CreateCheckBox(string name, string text, int x, int y, int width)
    {
        return new CheckBox { Name = name, Text = text, Bounds = new Rectangle(x, y, width, 22), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
    }

    private static Button CreateEditorButton(string name, string text, int x, int width)
    {
        var button = CreateButton(name, text, new Rectangle(x, 470, width, 28));
        button.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        return button;
    }
}
