using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Features.Parametrizacion;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Formatos;

/// <summary>
/// Editor de un formato numerado (etiquetas y comprobantes): se elige el formato, se edita cada elemento en su panel y
/// se guarda todo junto.
/// </summary>
public abstract class FormatoElementosFormBase<TElement> : FormBase
    where TElement : class
{
    private readonly ComboBox _formatCombo;
    private readonly FlowLayoutPanel _formatActions;
    private readonly DataGridView _grid;
    private readonly Panel _editor;
    private readonly Label _messageLabel;
    private readonly List<Button> _buttons = [];
    private List<TElement> _elements = [];
    private List<TElement> _stored = [];
    private object? _fields;
    private List<int> _formats = [];
    private int _current = -1;
    private bool _loaded;
    private bool _filling;

    private protected FormatoElementosFormBase(
        string name, string title, (string Title, float Weight)[] columns, ILogger logger)
        : base(logger)
    {
        SuspendLayout();
        Name = name;
        Text = "AliquaLab - " + title;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(1040, 640);
        MinimumSize = new Size(1056, 600);
        StartPosition = FormStartPosition.CenterParent;

        _formatCombo = new ComboBox
        {
            Name = "_formatCombo", DropDownStyle = ComboBoxStyle.DropDownList, Bounds = new Rectangle(72, 11, 120, 23),
        };

        _formatActions = new FlowLayoutPanel { Bounds = new Rectangle(200, 8, 828, 32), WrapContents = false };

        _grid = new DataGridView
        {
            Name = "_grid",
            Bounds = new Rectangle(12, 44, 480, 356),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
        };

        foreach (var (header, weight) in columns)
        {
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = header, FillWeight = weight, SortMode = DataGridViewColumnSortMode.NotSortable,
            });
        }

        Footer = new Panel
        {
            Name = "_footer", Bounds = new Rectangle(12, 408, 480, 142),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
        };

        _editor = new Panel
        {
            Name = "_editor",
            Bounds = new Rectangle(504, 44, 524, 506),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };

        var bottom = new FlowLayoutPanel
        {
            Bounds = new Rectangle(9, 556, 1019, 34), Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            WrapContents = false,
        };
        bottom.Controls.AddRange(
        [
            CreateButton("_saveButton", "Guardar", SaveAsync),
            CreateButton("_discardButton", "Descartar cambios", () => RunAsync(LoadFormatAsync)),
        ]);

        _messageLabel = new Label
        {
            Name = "_messageLabel", Bounds = new Rectangle(12, 592, 1016, 44),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };

        Controls.Add(new Label { Text = "Formato", AutoSize = true, Location = new Point(12, 15) });
        Controls.AddRange([_formatCombo, _formatActions, _grid, Footer, _editor, bottom, _messageLabel]);

        _formatCombo.SelectedIndexChanged += async (_, _) => await ChangeFormatAsync();
        // CurrentCellChanged y no SelectionChanged: al cambiar de fila por código, esta última llega con la anterior.
        _grid.CurrentCellChanged += (_, _) =>
        {
            if (!_filling && _grid.CurrentRow is { } row && row.Index != _current)
            {
                CommitEditor();
                ShowEditor(row.Index);
            }
        };

        SetEnabled(false);
        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>Número del formato en pantalla; -1 si no hay.</summary>
    protected int Format { get; private set; } = -1;

    /// <summary>Espacio bajo la grilla para las opciones propias de cada formulario.</summary>
    protected Panel Footer { get; }

    /// <summary>Hay cambios fuera de los elementos (opciones o imagen).</summary>
    protected virtual bool HasOtherChanges => false;

    private bool IsModified => !_elements.SequenceEqual(_stored) || HasOtherChanges;

    /// <summary>Pregunta antes de perder datos; la respuesta por omisión es no.</summary>
    protected virtual bool Confirm(string title, string message)
    {
        return MessageBox.Show(
            this, message, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.OK;
    }

    /// <summary>Carga las listas del formulario y devuelve los formatos disponibles.</summary>
    private protected abstract Task<IReadOnlyList<int>> LoadOptionsAsync(CancellationToken cancellationToken);

    private protected abstract Task<IReadOnlyList<TElement>> GetElementsAsync(
        int format, CancellationToken cancellationToken);

    private protected abstract Task SaveElementsAsync(
        int format, IReadOnlyList<TElement> elements, CancellationToken cancellationToken);

    private protected abstract object[] Describe(TElement element);

    /// <summary>Panel de edición ya enlazado y la función que lee lo editado.</summary>
    private protected abstract (Control Panel, Func<TElement> Read) BuildEditor(TElement element);

    /// <summary>Se llama al vaciar la pantalla, antes de leer un formato.</summary>
    private protected virtual void ClearOtherChanges()
    {
    }

    private protected static (Control Panel, Func<TElement> Read) Bound(
        FieldPanel<TElement> panel, TElement element)
    {
        panel.Bind(element);

        return (panel, panel.Read);
    }

    protected void AddFormatAction(string name, string text, Func<Task> action)
    {
        _formatActions.Controls.Add(CreateButton(name, text, action));
    }

    protected Button CreateButton(string name, string text, Func<Task> action)
    {
        // Deshabilitado hasta que termine la carga: las clases derivadas agregan botones después del constructor base.
        var button = new Button { Name = name, Text = text, Size = new Size(130, 27), Enabled = false };
        button.Click += async (_, _) =>
        {
            _messageLabel.Text = string.Empty;
            await action();
        };
        _buttons.Add(button);

        return button;
    }

    protected void Inform(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    /// <summary>Antes de una acción que recarga el formato: pregunta si hay cambios sin guardar.</summary>
    protected bool ConfirmDiscard()
    {
        CommitEditor();

        return !IsModified || Confirm("Cambios sin guardar", "Hay cambios sin guardar. ¿Descartarlos?");
    }

    /// <summary>Vuelve a leer la lista de formatos y muestra el indicado.</summary>
    protected async Task ReloadFormatsAsync(int select, CancellationToken cancellationToken)
    {
        var formats = await LoadOptionsAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _filling = true;
        _formats = [.. formats];
        _formatCombo.Items.Clear();
        _formatCombo.Items.AddRange([.. _formats.Select(f => (object)f.ToString())]);
        _formatCombo.SelectedIndex = _formats.Count == 0 ? -1 : Math.Max(0, _formats.IndexOf(select));
        _filling = false;

        await LoadFormatAsync(cancellationToken);
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        await ReloadFormatsAsync(-1, cancellationToken);
        _loaded = true;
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

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        CommitEditor();

        if (e.CloseReason == CloseReason.UserClosing && IsModified
            && !Confirm("Cambios sin guardar", "Hay cambios sin guardar. ¿Cerrar y descartarlos?"))
        {
            e.Cancel = true;
        }

        base.OnFormClosing(e);
    }

    private void SetEnabled(bool enabled)
    {
        _formatCombo.Enabled = enabled;
        _grid.Enabled = enabled;
        _editor.Enabled = enabled;
        Footer.Enabled = enabled;

        foreach (var button in _buttons)
        {
            button.Enabled = enabled;
        }
    }

    private async Task ChangeFormatAsync()
    {
        if (_filling || _formatCombo.SelectedIndex < 0 || _formats[_formatCombo.SelectedIndex] == Format)
        {
            return;
        }

        if (!ConfirmDiscard())
        {
            _filling = true;
            _formatCombo.SelectedIndex = _formats.IndexOf(Format);
            _filling = false;
            return;
        }

        _messageLabel.Text = string.Empty;
        await RunAsync(LoadFormatAsync);
    }

    private async Task LoadFormatAsync(CancellationToken cancellationToken)
    {
        var format = _formatCombo.SelectedIndex < 0 ? -1 : _formats[_formatCombo.SelectedIndex];

        // Se vacía antes de leer: si falla, no quedan elementos de otro formato listos para guardar.
        ClearOtherChanges();
        Show(format, []);

        if (format < 0)
        {
            ShowError("No hay formatos definidos en la base de datos.");
            return;
        }

        var elements = await GetElementsAsync(format, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        Show(format, elements);

        if (elements.Count == 0)
        {
            ShowError("El formato no tiene elementos definidos en la base de datos.");
        }
    }

    private void Show(int format, IReadOnlyList<TElement> elements)
    {
        Format = format;
        _stored = [.. elements];
        _elements = [.. elements];
        _current = -1;

        _filling = true;
        _grid.Rows.Clear();

        foreach (var element in _elements)
        {
            _grid.Rows[_grid.Rows.Add()].SetValues(Describe(element));
        }

        _filling = false;
        ShowEditor(_elements.Count > 0 ? 0 : -1);
    }

    private void CommitEditor()
    {
        if (_fields is not Func<TElement> read || _current < 0 || _current >= _elements.Count)
        {
            return;
        }

        _elements[_current] = read();
        _grid.Rows[_current].SetValues(Describe(_elements[_current]));
    }

    private void ShowEditor(int index)
    {
        _current = index;
        _fields = null;

        foreach (var old in _editor.Controls.Cast<Control>().ToList())
        {
            old.Dispose();
        }

        if (index < 0 || index >= _elements.Count)
        {
            return;
        }

        var (panel, read) = BuildEditor(_elements[index]);
        panel.Dock = DockStyle.Fill;
        _editor.Controls.Add(panel);
        _fields = read;
    }

    private Task SaveAsync()
    {
        CommitEditor();

        if (_elements.Count == 0)
        {
            return Task.CompletedTask;
        }

        return RunAsync(async cancellationToken =>
        {
            var selected = _current;
            await SaveElementsAsync(Format, _elements, cancellationToken);
            await LoadFormatAsync(cancellationToken);

            if (selected >= 0 && selected < _grid.Rows.Count)
            {
                _grid.CurrentCell = _grid.Rows[selected].Cells[0];
            }

            Inform("Formato guardado.");
        });
    }
}
