using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Usuarios.Dtos;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Common.Dialogs;

/// <summary>
/// Base de las listas de accesos web (procedencias y médicos). Los accesos publicados no se muestran: solo se puede
/// escribir uno nuevo.
/// </summary>
public abstract class AccesosWebDialog : DialogBase
{
    private const int CodeColumn = 0;
    private const int NameColumn = 1;
    private const int AccessColumn = 2;
    private const int CountColumn = 3;
    private const int PublishedColumn = 4;

    private readonly string _newRowsHint;
    private readonly DataGridView _grid;
    private readonly Button _addButton;
    private readonly Button _removeButton;
    private readonly Label _messageLabel;
    private bool _loaded;

    /// <param name="addText">Rótulo del botón que agrega los registros del laboratorio.</param>
    /// <param name="newRowsHint">Indicación que se muestra después de agregarlos.</param>
    protected AccesosWebDialog(string name, string title, string addText, string newRowsHint, ILogger logger)
        : base(logger)
    {
        _newRowsHint = newRowsHint;

        SuspendLayout();
        Name = name;
        Text = title;
        ClientSize = new Size(640, 450);

        _grid = new DataGridView
        {
            Name = "_grid",
            Bounds = new Rectangle(12, 12, 616, 330),
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
        };
        AddColumn("Código", 60);
        AddColumn("Nombre", 200);
        AddColumn("Nuevo acceso", 100);
        AddColumn("#", 40);
        AddColumn("Publicado", 70);
        _grid.Columns[PublishedColumn].ReadOnly = true;

        _addButton = new Button { Name = "_addButton", Text = addText, Bounds = new Rectangle(12, 350, 160, 27) };
        _removeButton = new Button { Name = "_removeButton", Text = "Quitar fila", Bounds = new Rectangle(178, 350, 100, 27) };
        _messageLabel = new Label { Name = "_messageLabel", Bounds = new Rectangle(12, 384, 420, 56) };
        Controls.AddRange([_grid, _addButton, _removeButton, _messageLabel]);
        AddButtons("Publicar", 412, 628);
        // Enter confirma la celda; no publica.
        AcceptButton = null;

        _grid.CellFormatting += (_, e) =>
        {
            if (e.ColumnIndex == AccessColumn && e.Value is string { Length: > 0 } value)
            {
                e.Value = new string('●', value.Length);
                e.FormattingApplied = true;
            }
        };
        _grid.EditingControlShowing += (_, e) =>
        {
            if (e.Control is TextBox box)
            {
                box.UseSystemPasswordChar = _grid.CurrentCell?.ColumnIndex == AccessColumn;
            }
        };
        _addButton.Click += async (_, _) => await AddMissingAsync();
        _removeButton.Click += (_, _) =>
        {
            if (_grid.CurrentRow is { } row)
            {
                _grid.Rows.Remove(row);
            }
        };

        ResumeLayout(false);
        PerformLayout();
    }

    protected abstract Task<IReadOnlyList<ProcedenciaWebDto>> GetPublishedAsync(CancellationToken cancellationToken);

    protected abstract Task<IReadOnlyList<ProcedenciaWebDto>> GetLocalAsync(CancellationToken cancellationToken);

    protected abstract Task PublishAsync(
        IReadOnlyList<ProcedenciaWebInput> items, CancellationToken cancellationToken);

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var published = await GetPublishedAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        foreach (var item in published)
        {
            AddRow(item);
        }

        _loaded = true;
        ShowMessage("Deje \"Nuevo acceso\" en blanco para conservar el publicado.");
    }

    protected override void OnBusyChanged(bool busy)
    {
        SetEnabled(_loaded && !busy);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        SetEnabled(false);
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    protected override bool TryCommit()
    {
        _ = SaveAsync();

        // El diálogo se cierra cuando la publicación termina bien.
        return false;
    }

    private static string Cell(DataGridViewRow row, int column)
    {
        return row.Cells[column].Value?.ToString() ?? string.Empty;
    }

    private void SetEnabled(bool enabled)
    {
        _grid.Enabled = _addButton.Enabled = _removeButton.Enabled = enabled;

        if (Controls["_acceptButton"] is { } accept)
        {
            accept.Enabled = enabled;
        }
    }

    private void ShowMessage(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    private void AddColumn(string title, int weight)
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = title,
            FillWeight = weight,
            SortMode = DataGridViewColumnSortMode.NotSortable,
        });
    }

    private void AddRow(ProcedenciaWebDto item)
    {
        _grid.Rows.Add(item.Codigo, item.Nombre, string.Empty, item.Cantidad, item.TieneAcceso ? "Sí" : "No");
    }

    /// <summary>Agrega los registros del laboratorio que no están en la lista.</summary>
    private Task<bool> AddMissingAsync()
    {
        return RunAsync(async cancellationToken =>
        {
            var local = await GetLocalAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            var present = _grid.Rows.Cast<DataGridViewRow>()
                .Select(r => Cell(r, CodeColumn))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var item in local.Where(p => !present.Contains(p.Codigo)))
            {
                AddRow(item);
            }

            ShowMessage(_newRowsHint);
        });
    }

    private async Task SaveAsync()
    {
        if (!_grid.EndEdit())
        {
            return;
        }

        var items = _grid.Rows.Cast<DataGridViewRow>()
            .Select(r => new ProcedenciaWebInput
            {
                Codigo = Cell(r, CodeColumn),
                Nombre = Cell(r, NameColumn),
                NuevoAcceso = Cell(r, AccessColumn),
                Cantidad = Cell(r, CountColumn),
            })
            .ToList();

        if (await RunAsync(cancellationToken => PublishAsync(items, cancellationToken)))
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
