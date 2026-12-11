using System.ComponentModel;
using System.Globalization;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Pacientes.Dtos;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Pacientes;

/// <summary>
/// Órdenes de un paciente, de la más reciente a la más antigua, con los exámenes y resultados de la elegida
/// (reemplaza <c>Ventana_HistoricoPaciente</c>).
/// </summary>
public sealed class PacienteHistoryDialog : DialogBase
{
    private const int PageSize = 20;

    private readonly IPacienteService _patients;
    private readonly Label _patientLabel;
    private readonly DataGridView _ordersGrid;
    private readonly DataGridView _resultsGrid;
    private readonly Button _previousButton;
    private readonly Button _nextButton;
    private readonly Label _pageLabel;
    private readonly Label _messageLabel;

    private int _pageNumber = 1;
    private bool _hasPreviousPage;
    private bool _hasNextPage;

    public PacienteHistoryDialog(IPacienteService patients, ILogger<PacienteHistoryDialog> logger)
        : base(logger)
    {
        _patients = patients;

        SuspendLayout();
        Name = "PacienteHistoryDialog";
        Text = "Historial del paciente";
        ClientSize = new Size(760, 520);

        _patientLabel = new Label
        {
            Name = "_patientLabel",
            Bounds = new Rectangle(12, 10, 736, 20),
            UseMnemonic = false,
        };

        _ordersGrid = PacienteSearchPanel.CreateGrid("_ordersGrid");
        _ordersGrid.Bounds = new Rectangle(12, 34, 736, 160);
        _ordersGrid.TabIndex = 0;
        PacienteSearchPanel.AddColumn(_ordersGrid, "Fecha", 15);
        PacienteSearchPanel.AddColumn(_ordersGrid, "N° orden", 15);
        PacienteSearchPanel.AddColumn(_ordersGrid, "Cuenta", 20);
        PacienteSearchPanel.AddColumn(_ordersGrid, "Exámenes", 50);

        _previousButton = new Button
        {
            Name = "_previousButton",
            Text = "Anterior",
            Bounds = new Rectangle(12, 200, 90, 27),
            Enabled = false,
            TabIndex = 1,
        };
        _nextButton = new Button
        {
            Name = "_nextButton",
            Text = "Siguiente",
            Bounds = new Rectangle(108, 200, 90, 27),
            Enabled = false,
            TabIndex = 2,
        };
        _pageLabel = new Label { Name = "_pageLabel", AutoSize = true, Location = new Point(208, 206) };

        _resultsGrid = PacienteSearchPanel.CreateGrid("_resultsGrid");
        _resultsGrid.Bounds = new Rectangle(12, 234, 736, 204);
        _resultsGrid.TabIndex = 3;
        PacienteSearchPanel.AddColumn(_resultsGrid, "Examen", 32);
        PacienteSearchPanel.AddColumn(_resultsGrid, "Estado", 15);
        PacienteSearchPanel.AddColumn(_resultsGrid, "Determinación", 28);
        PacienteSearchPanel.AddColumn(_resultsGrid, "Resultado", 25);

        _messageLabel = new Label
        {
            Name = "_messageLabel",
            ForeColor = Color.Firebrick,
            Bounds = new Rectangle(12, 444, 736, 34),
        };
        var close = new Button
        {
            Name = "_closeButton",
            Text = "Volver",
            Bounds = new Rectangle(658, 482, 90, 27),
            DialogResult = DialogResult.Cancel,
            TabIndex = 4,
        };
        close.Click += (_, _) => Close();
        CancelButton = close;

        Controls.AddRange(
        [
            _patientLabel, _ordersGrid, _previousButton, _nextButton, _pageLabel, _resultsGrid, _messageLabel, close,
        ]);

        _ordersGrid.SelectionChanged += (_, _) => ShowSelectedOrder();
        _previousButton.Click += async (_, _) => await ChangePageAsync(_pageNumber - 1);
        _nextButton.Click += async (_, _) => await ChangePageAsync(_pageNumber + 1);
        ResumeLayout(false);
        PerformLayout();
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string PatientId { get; set; } = string.Empty;

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var patient = await _patients.GetAsync(PatientId, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _patientLabel.Text = patient.Cedula.Length > 0 ? $"{patient.Nombre}  -  {patient.Cedula}" : patient.Nombre;

        await ShowPageAsync(1, cancellationToken);
    }

    protected override void OnBusyChanged(bool busy)
    {
        _previousButton.Enabled = !busy && _hasPreviousPage;
        _nextButton.Enabled = !busy && _hasNextPage;
    }

    protected override void ShowError(string message)
    {
        _messageLabel.Text = message;
    }

    private Task<bool> ChangePageAsync(int pageNumber)
    {
        return RunAsync(cancellationToken => ShowPageAsync(pageNumber, cancellationToken));
    }

    private async Task ShowPageAsync(int pageNumber, CancellationToken cancellationToken)
    {
        _messageLabel.Text = string.Empty;

        var page = await _patients.GetHistoryAsync(PatientId, pageNumber, PageSize, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _pageNumber = page.PageNumber;
        _hasPreviousPage = page.HasPreviousPage;
        _hasNextPage = page.HasNextPage;
        _ordersGrid.Rows.Clear();
        _resultsGrid.Rows.Clear();

        foreach (var order in page.Items)
        {
            var index = _ordersGrid.Rows.Add(
                order.Fecha?.ToString("dd'-'MM'-'yyyy", CultureInfo.InvariantCulture) ?? string.Empty,
                order.Numero,
                order.Cuenta,
                string.Join(", ", order.Examenes.Select(e => e.Nombre)));
            _ordersGrid.Rows[index].Tag = order;
        }

        _pageLabel.Text = page.TotalCount == 0
            ? "El paciente no tiene órdenes."
            : $"Página {page.PageNumber} de {page.TotalPages} ({page.TotalCount} órdenes)";
        ShowSelectedOrder();
    }

    private void ShowSelectedOrder()
    {
        _resultsGrid.Rows.Clear();

        if (_ordersGrid.SelectedRows.Count == 0 || _ordersGrid.SelectedRows[0].Tag is not HistorialOrdenDto order)
        {
            return;
        }

        foreach (var exam in order.Examenes)
        {
            if (exam.Resultados.Count == 0)
            {
                _resultsGrid.Rows.Add(exam.Nombre, exam.Estado, string.Empty, string.Empty);
                continue;
            }

            foreach (var result in exam.Resultados)
            {
                _resultsGrid.Rows.Add(exam.Nombre, exam.Estado, result.Nombre, result.Valor);
            }
        }
    }
}
