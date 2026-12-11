namespace AliquaLab.Presentation.Features.Parametrizacion;

/// <summary>
/// Editor de un registro de parámetros: una fila por propiedad. Lo que no se pueda representar (un valor desconocido
/// en una lista) se devuelve tal como se leyó.
/// </summary>
internal sealed class FieldPanel<T> : TableLayoutPanel
    where T : class
{
    private readonly List<Action<T>> _show = [];
    private readonly List<Func<T, T>> _read = [];
    private T? _source;

    public FieldPanel(string name)
    {
        Name = name;
        AutoScroll = true;
        ColumnCount = 2;
        ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250));
        ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
    }

    public void Bind(T value)
    {
        _source = value;

        foreach (var show in _show)
        {
            show(value);
        }
    }

    /// <summary>El registro leído con los cambios hechos en pantalla.</summary>
    public T Read()
    {
        return _read.Aggregate(
            _source ?? throw new InvalidOperationException("Todavía no hay datos."), (value, read) => read(value));
    }

    public void AddText(string name, string label, Func<T, string> get, Func<T, string, T> set, int maxLength)
    {
        var box = new TextBox { Name = name, MaxLength = maxLength, Width = 260 };
        AddRow(label, box);
        _show.Add(value => box.Text = get(value));
        _read.Add(value => set(value, box.Text.Trim()));
    }

    public void AddNumber(string name, string label, Func<T, int> get, Func<T, int, T> set, int minimum, int maximum)
    {
        var number = new NumericUpDown { Name = name, Minimum = minimum, Maximum = maximum, Width = 110 };
        AddRow(label, number);
        var shown = 0m;
        var original = 0;
        _show.Add(value =>
        {
            original = get(value);
            number.Value = shown = Math.Clamp(original, minimum, maximum);
        });
        _read.Add(value => set(value, number.Value == shown ? original : (int)number.Value));
    }

    public void AddCheck(string name, string label, Func<T, bool> get, Func<T, bool, T> set)
    {
        var check = new CheckBox { Name = name, Text = label, AutoSize = true };
        Controls.Add(check);
        SetColumnSpan(check, 2);
        _show.Add(value => check.Checked = get(value));
        _read.Add(value => set(value, check.Checked));
    }

    public void AddChoice<TValue>(
        string name, string label, Func<T, TValue> get, Func<T, TValue, T> set,
        params (TValue Value, string Title)[] options)
    {
        var combo = new ComboBox { Name = name, DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        combo.Items.AddRange([.. options.Select(o => (object)o.Title)]);
        AddRow(label, combo);
        _show.Add(value => combo.SelectedIndex = Array.FindIndex(
            options, o => EqualityComparer<TValue>.Default.Equals(o.Value, get(value))));
        _read.Add(value => combo.SelectedIndex >= 0 ? set(value, options[combo.SelectedIndex].Value) : value);
    }

    /// <summary>Lista de códigos que se llena con el método devuelto, antes de <see cref="Bind"/>.</summary>
    public Action<IReadOnlyList<(string Code, string Title)>> AddLookup(
        string name, string label, Func<T, string> get, Func<T, string, T> set)
    {
        var combo = new ComboBox { Name = name, DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        AddRow(label, combo);
        List<string> codes = [];
        _show.Add(value => combo.SelectedIndex = codes.FindIndex(
            code => string.Equals(code, get(value), StringComparison.OrdinalIgnoreCase)));
        _read.Add(value => combo.SelectedIndex >= 0 ? set(value, codes[combo.SelectedIndex]) : value);

        return options =>
        {
            codes = [.. options.Select(o => o.Code)];
            combo.Items.Clear();
            combo.Items.AddRange([.. options.Select(o => (object)o.Title)]);
        };
    }

    public void AddHeader(string text)
    {
        var header = new Label
        {
            Text = text,
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Margin = new Padding(3, 10, 3, 3),
        };
        Controls.Add(header);
        SetColumnSpan(header, 2);
    }

    private void AddRow(string label, Control control)
    {
        Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(3, 7, 3, 3) });
        Controls.Add(control);
    }
}
