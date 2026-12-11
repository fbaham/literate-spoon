using System.ComponentModel;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Features.Pacientes.Dtos;

namespace AliquaLab.Presentation.Features.Pacientes;

/// <summary>
/// Criterios, resultados y paginación de la búsqueda de pacientes; lo comparten <see cref="PacientesForm"/> y
/// <see cref="PacienteSearchDialog"/>. No consulta datos: pide la búsqueda con <see cref="SearchRequested"/> y el
/// formulario le entrega la página con <see cref="ShowResults"/>.
/// </summary>
internal sealed class PacienteSearchPanel : UserControl
{
    private readonly TextBox _documentTextBox;
    private readonly TextBox _nameTextBox;
    private readonly CheckBox _fromStartCheckBox;
    private readonly TextBox _passportTextBox;
    private readonly Button _searchButton;
    private readonly Button _previousButton;
    private readonly Button _nextButton;
    private readonly Label _pageLabel;
    private readonly DataGridView _resultsGrid;

    private PacienteSearchRequest? _shownRequest;
    private bool _hasPreviousPage;
    private bool _hasNextPage;
    private bool _busy;

    public PacienteSearchPanel()
    {
        Name = "_searchPanel";
        Size = new Size(760, 380);

        _documentTextBox = new TextBox
        {
            Name = "_documentTextBox",
            Bounds = new Rectangle(12, 28, 130, 23),
            MaxLength = 15,
            PlaceholderText = "? = dígito dudoso",
            TabIndex = 0,
        };
        _nameTextBox = new TextBox
        {
            Name = "_nameTextBox",
            Bounds = new Rectangle(152, 28, 260, 23),
            MaxLength = 50,
            TabIndex = 1,
        };
        _fromStartCheckBox = new CheckBox
        {
            Name = "_fromStartCheckBox",
            Text = "El nombre comienza así",
            AutoSize = true,
            Location = new Point(152, 56),
            TabIndex = 2,
        };
        _passportTextBox = new TextBox
        {
            Name = "_passportTextBox",
            Bounds = new Rectangle(422, 28, 130, 23),
            MaxLength = 15,
            TabIndex = 3,
        };
        _searchButton = new Button
        {
            Name = "_searchButton",
            Text = "Buscar",
            Bounds = new Rectangle(562, 26, 90, 27),
            TabIndex = 4,
        };

        _resultsGrid = CreateGrid("_resultsGrid");
        _resultsGrid.Bounds = new Rectangle(12, 84, 736, 256);
        _resultsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _resultsGrid.TabIndex = 5;
        AddColumn(_resultsGrid, "Documento", 20);
        AddColumn(_resultsGrid, "Nombre", 42);
        AddColumn(_resultsGrid, "Pasaporte", 14);
        AddColumn(_resultsGrid, "Sexo", 12);
        AddColumn(_resultsGrid, "Nacimiento", 14);

        _previousButton = new Button
        {
            Name = "_previousButton",
            Text = "Anterior",
            Bounds = new Rectangle(12, 346, 90, 27),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            Enabled = false,
            TabIndex = 6,
        };
        _nextButton = new Button
        {
            Name = "_nextButton",
            Text = "Siguiente",
            Bounds = new Rectangle(108, 346, 90, 27),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            Enabled = false,
            TabIndex = 7,
        };
        _pageLabel = new Label
        {
            Name = "_pageLabel",
            AutoSize = true,
            Location = new Point(208, 352),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
        };

        Controls.AddRange(
        [
            new Label { Text = "RUT / documento", AutoSize = true, Location = new Point(12, 8) },
            _documentTextBox,
            new Label { Text = "Nombre", AutoSize = true, Location = new Point(152, 8) },
            _nameTextBox,
            _fromStartCheckBox,
            new Label { Text = "Pasaporte", AutoSize = true, Location = new Point(422, 8) },
            _passportTextBox,
            _searchButton,
            _resultsGrid,
            _previousButton,
            _nextButton,
            _pageLabel,
        ]);

        _searchButton.Click += (_, _) => Search();
        _previousButton.Click += (_, _) => ChangePage(-1);
        _nextButton.Click += (_, _) => ChangePage(1);
        _resultsGrid.SelectionChanged += (_, _) => SelectionChanged?.Invoke(this, EventArgs.Empty);
        _resultsGrid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
            {
                PatientActivated?.Invoke(this, EventArgs.Empty);
            }
        };
    }

    /// <summary>El usuario pidió una página: la primera de una búsqueda nueva u otra de la que se muestra.</summary>
    public event Action<PacienteSearchRequest>? SearchRequested;

    /// <summary>Doble clic o Enter sobre un paciente de la lista.</summary>
    public event EventHandler? PatientActivated;

    public event EventHandler? SelectionChanged;

    public PacienteListItemDto? SelectedPatient =>
        _resultsGrid.SelectedRows.Count > 0 ? (PacienteListItemDto?)_resultsGrid.SelectedRows[0].Tag : null;

    /// <summary>Búsqueda cuyos resultados se muestran, o <c>null</c> si no hay.</summary>
    public PacienteSearchRequest? ShownRequest => _shownRequest;

    /// <summary>Mientras está ocupado no se pueden pedir búsquedas.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Busy
    {
        get => _busy;
        set
        {
            _busy = value;
            UpdateButtons();
        }
    }

    public void SetCriteria(string? document, string? name)
    {
        _documentTextBox.Text = document ?? string.Empty;
        _nameTextBox.Text = name ?? string.Empty;
        _passportTextBox.Text = string.Empty;
        _fromStartCheckBox.Checked = false;
    }

    /// <summary>Primera página con los criterios escritos.</summary>
    public PacienteSearchRequest CreateRequest()
    {
        return new PacienteSearchRequest
        {
            Documento = _documentTextBox.Text.Trim(),
            Nombre = _nameTextBox.Text.Trim(),
            NombreDesdeElInicio = _fromStartCheckBox.Checked,
            Pasaporte = _passportTextBox.Text.Trim(),
        };
    }

    public void ClearResults()
    {
        _shownRequest = null;
        _hasPreviousPage = false;
        _hasNextPage = false;
        _resultsGrid.Rows.Clear();
        _pageLabel.Text = string.Empty;
        UpdateButtons();
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    public void ShowResults(PacienteSearchRequest request, PaginatedList<PacienteListItemDto> page)
    {
        _shownRequest = request;
        _hasPreviousPage = page.HasPreviousPage;
        _hasNextPage = page.HasNextPage;
        _resultsGrid.Rows.Clear();

        foreach (var patient in page.Items)
        {
            var index = _resultsGrid.Rows.Add(
                patient.Cedula, patient.Nombre, patient.Pasaporte, patient.Sexo, patient.FechaNacimiento);
            _resultsGrid.Rows[index].Tag = patient;
        }

        _pageLabel.Text = page.TotalCount == 0
            ? "No se encontraron pacientes."
            : $"Página {page.PageNumber} de {page.TotalPages} ({page.TotalCount} pacientes)";
        UpdateButtons();
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    internal static DataGridView CreateGrid(string name)
    {
        return new DataGridView
        {
            Name = name,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            MultiSelect = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
            StandardTab = true,
        };
    }

    internal static void AddColumn(DataGridView grid, string header, int weight)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = header, FillWeight = weight });
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        // Enter busca o elige según dónde esté el foco, antes de llegar al botón por defecto del diálogo.
        if (keyData == Keys.Enter)
        {
            if (_resultsGrid.ContainsFocus)
            {
                PatientActivated?.Invoke(this, EventArgs.Empty);
                return true;
            }

            if (_documentTextBox.Focused || _nameTextBox.Focused || _passportTextBox.Focused
                || _fromStartCheckBox.Focused)
            {
                Search();
                return true;
            }
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void Search()
    {
        if (!_busy)
        {
            SearchRequested?.Invoke(CreateRequest());
        }
    }

    private void ChangePage(int offset)
    {
        if (!_busy && _shownRequest is { } request)
        {
            SearchRequested?.Invoke(request with { PageNumber = request.PageNumber + offset });
        }
    }

    private void UpdateButtons()
    {
        _searchButton.Enabled = !_busy;
        _previousButton.Enabled = !_busy && _hasPreviousPage;
        _nextButton.Enabled = !_busy && _hasNextPage;
    }
}
