using System.ComponentModel;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Pacientes.Dtos;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Pacientes;

/// <summary>
/// Búsqueda para elegir un paciente (reemplaza <c>Ventana_BusquedaS</c> y <c>Ventana_BusquedaC</c>). Se crea con
/// <see cref="Common.IFormFactory"/>; si se cierra con <see cref="DialogResult.OK"/>, <see cref="SelectedPatient"/>
/// tiene el elegido. Con <see cref="InitialDocument"/> o <see cref="InitialName"/> busca al abrirse.
/// </summary>
public sealed class PacienteSearchDialog : DialogBase
{
    public const string NothingSelectedMessage = "Seleccione un paciente de la lista.";

    private readonly IPacienteService _patients;
    private readonly PacienteSearchPanel _search;
    private readonly Label _messageLabel;

    public PacienteSearchDialog(IPacienteService patients, ILogger<PacienteSearchDialog> logger)
        : base(logger)
    {
        _patients = patients;

        SuspendLayout();
        Name = "PacienteSearchDialog";
        Text = "Búsqueda de pacientes";
        ClientSize = new Size(760, 460);

        _search = new PacienteSearchPanel { Bounds = new Rectangle(0, 0, 760, 380), TabIndex = 0 };
        _messageLabel = new Label
        {
            Name = "_messageLabel",
            ForeColor = Color.Firebrick,
            Bounds = new Rectangle(12, 384, 736, 34),
        };

        Controls.Add(_search);
        Controls.Add(_messageLabel);
        AddButtons("Seleccionar", top: 422, right: 748);

        _search.SearchRequested += async request =>
            await RunAsync(cancellationToken => SearchAsync(request, cancellationToken));
        _search.PatientActivated += (_, _) => Accept();
        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>RUT o documento con el que parte la búsqueda; admite '?'.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? InitialDocument { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? InitialName { get; set; }

    public PacienteListItemDto? SelectedPatient { get; private set; }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(InitialDocument) && string.IsNullOrWhiteSpace(InitialName))
        {
            return;
        }

        _search.SetCriteria(InitialDocument, InitialName);
        await SearchAsync(_search.CreateRequest(), cancellationToken);
    }

    protected override bool TryCommit()
    {
        if (IsBusy)
        {
            return false;
        }

        SelectedPatient = _search.SelectedPatient;

        if (SelectedPatient is not null)
        {
            return true;
        }

        _messageLabel.Text = NothingSelectedMessage;
        return false;
    }

    protected override void OnBusyChanged(bool busy)
    {
        _search.Busy = busy;
    }

    protected override void ShowError(string message)
    {
        _messageLabel.Text = message;
    }

    private async Task SearchAsync(PacienteSearchRequest request, CancellationToken cancellationToken)
    {
        _messageLabel.Text = string.Empty;

        if (request.PageNumber == 1)
        {
            _search.ClearResults();
        }

        var page = await _patients.SearchAsync(request, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        _search.ShowResults(request, page);
    }
}
