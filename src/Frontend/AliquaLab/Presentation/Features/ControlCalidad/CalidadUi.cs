using System.Globalization;
using AliquaLab.Application.Common.Models;

namespace AliquaLab.Presentation.Features.ControlCalidad;

/// <summary>Creación de controles y conversiones comunes de las ventanas de control de calidad.</summary>
internal static class CalidadUi
{
    public static Label AddLabel(Control parent, string text, int x, int y, int width = 100)
    {
        var label = new Label { Text = text, Bounds = new Rectangle(x, y + 3, width, 20) };
        parent.Controls.Add(label);

        return label;
    }

    public static TextBox AddText(Control parent, string name, int x, int y, int width, int maxLength = 0)
    {
        var box = new TextBox { Name = name, Bounds = new Rectangle(x, y, width, 23) };

        if (maxLength > 0)
        {
            box.MaxLength = maxLength;
        }

        parent.Controls.Add(box);

        return box;
    }

    public static Button AddButton(Control parent, string name, string text, int x, int y, int width = 90)
    {
        var button = new Button { Name = name, Text = text, Bounds = new Rectangle(x, y, width, 27) };
        parent.Controls.Add(button);

        return button;
    }

    public static ComboBox AddCombo(Control parent, string name, int x, int y, int width)
    {
        var combo = new ComboBox
        {
            Name = name,
            DropDownStyle = ComboBoxStyle.DropDownList,
            DisplayMember = nameof(LookupItem.Name),
            Bounds = new Rectangle(x, y, width, 23),
        };
        parent.Controls.Add(combo);

        return combo;
    }

    public static DateTimePicker AddDate(Control parent, string name, int x, int y, DateOnly value)
    {
        var picker = new DateTimePicker
        {
            Name = name,
            Format = DateTimePickerFormat.Short,
            Bounds = new Rectangle(x, y, 105, 23),
            Value = value.ToDateTime(TimeOnly.MinValue),
        };
        parent.Controls.Add(picker);

        return picker;
    }

    public static DataGridView AddGrid(Control parent, string name, Rectangle bounds)
    {
        var grid = new DataGridView
        {
            Name = name,
            Bounds = bounds,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = SystemColors.Window,
            AutoGenerateColumns = false,
        };
        parent.Controls.Add(grid);

        return grid;
    }

    public static DataGridViewTextBoxColumn AddColumn(DataGridView grid, string header, int width, bool readOnly = true)
    {
        var column = new DataGridViewTextBoxColumn
        {
            HeaderText = header,
            Width = width,
            ReadOnly = readOnly,
            SortMode = DataGridViewColumnSortMode.NotSortable,
        };
        grid.Columns.Add(column);

        return column;
    }

    public static DataGridViewCheckBoxColumn AddCheckColumn(DataGridView grid, string header, int width)
    {
        var column = new DataGridViewCheckBoxColumn { HeaderText = header, Width = width, SortMode = DataGridViewColumnSortMode.NotSortable };
        grid.Columns.Add(column);

        return column;
    }

    public static void Fill(ComboBox combo, IEnumerable<LookupItem> items, string? emptyText = null)
    {
        combo.Items.Clear();

        if (emptyText is not null)
        {
            combo.Items.Add(new LookupItem(string.Empty, emptyText));
        }

        foreach (var item in items)
        {
            combo.Items.Add(item);
        }

        combo.SelectedIndex = combo.Items.Count > 0 ? 0 : -1;
    }

    /// <summary>Código elegido; vacío si no hay selección.</summary>
    public static string Code(ComboBox combo)
    {
        return combo.SelectedItem is LookupItem item ? item.Code : string.Empty;
    }

    public static void Select(ComboBox combo, string code)
    {
        for (var i = 0; i < combo.Items.Count; i++)
        {
            if (combo.Items[i] is LookupItem item && string.Equals(item.Code, code, StringComparison.OrdinalIgnoreCase))
            {
                combo.SelectedIndex = i;
                return;
            }
        }
    }

    public static DateOnly Date(DateTimePicker picker) => DateOnly.FromDateTime(picker.Value);

    public static void SetDate(DateTimePicker picker, DateOnly date) => picker.Value = date.ToDateTime(TimeOnly.MinValue);

    /// <summary>Fecha <c>AAAAMMDD</c> guardada como texto, para mostrar; el texto original si no es una fecha.</summary>
    public static string StoredDate(string? stored)
    {
        return DateOnly.TryParseExact(stored, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)
            : stored ?? string.Empty;
    }

    public static string Date(DateOnly date) => date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

    /// <summary>Código y nombre del examen para las listas.</summary>
    public static LookupItem ExamItem(string code, string name) => new(code, $"{code} - {name}");
}
