using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Pacientes.Dtos;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Pacientes;

/// <summary>
/// Definición de pacientes (reemplaza <c>Menu67_Pacientes</c>): búsqueda, alta, modificación, histórico e importación
/// desde una planilla Excel.
/// </summary>
public class PacientesForm : FormBase
{
    public const string ImportExplanation =
        "La primera hoja de la planilla debe tener una fila de encabezados y estas columnas:\n" +
        "1. cédula\n2. dígito verificador\n3. nombres\n4. apellido paterno\n5. apellido materno\n" +
        "6. sexo\n7. fecha de nacimiento\n\n" +
        "Los documentos que ya existen se omiten. ¿Continuar?";

    private const int MaxRejectedShown = 20;

    private static readonly (FormatoNombre Format, string Title)[] NameFormats =
    [
        (FormatoNombre.NombreCompleto, "1: nombre completo en una columna"),
        (FormatoNombre.NombresApellidos, "2: nombres + apellidos"),
        (FormatoNombre.ApellidosNombres, "3: apellidos + nombres"),
        (FormatoNombre.ApellidosComaNombres, "4: apellidos, nombres"),
    ];

    private readonly IPacienteService _patients;
    private readonly ISpreadsheetService _spreadsheets;
    private readonly IFileDialogService _fileDialogs;
    private readonly IFormFactory _forms;
    private readonly PacienteSearchPanel _search;
    private readonly Button _newButton;
    private readonly Button _editButton;
    private readonly Button _historyButton;
    private readonly Button _importButton;
    private readonly ComboBox _formatCombo;
    private readonly Label _messageLabel;
    private readonly bool _canSeeHistory;

    public PacientesForm(
        IPacienteService patients,
        ISpreadsheetService spreadsheets,
        IFileDialogService fileDialogs,
        IAuthorizationService authorization,
        IFormFactory forms,
        ILogger<PacientesForm> logger)
        : base(logger)
    {
        _patients = patients;
        _spreadsheets = spreadsheets;
        _fileDialogs = fileDialogs;
        _forms = forms;
        _canSeeHistory = authorization.HasPermission(Permission.HistoricoPaciente);

        SuspendLayout();
        Name = "PacientesForm";
        Text = "AliquaLab - Pacientes";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(760, 480);
        MinimumSize = new Size(776, 400);
        StartPosition = FormStartPosition.CenterParent;

        _search = new PacienteSearchPanel
        {
            Bounds = new Rectangle(0, 0, 760, 380),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            TabIndex = 0,
        };

        _newButton = CreateButton("_newButton", "Nuevo", 12, 1);
        _editButton = CreateButton("_editButton", "Modificar", 108, 2);
        _historyButton = CreateButton("_historyButton", "Histórico", 204, 3);
        _formatCombo = new ComboBox
        {
            Name = "_formatCombo",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Bounds = new Rectangle(412, 390, 238, 23),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            TabIndex = 4,
        };
        _formatCombo.Items.AddRange([.. NameFormats.Select(f => f.Title)]);
        _formatCombo.SelectedIndex = 0;
        _importButton = CreateButton("_importButton", "Importar...", 658, 5);
        _importButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        _messageLabel = new Label
        {
            Name = "_messageLabel",
            Bounds = new Rectangle(12, 424, 736, 48),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };

        Controls.AddRange(
            [_search, _newButton, _editButton, _historyButton, _formatCombo, _importButton, _messageLabel]);

        _search.SearchRequested += async request => await SearchAsync(request);
        _search.SelectionChanged += (_, _) => UpdateButtons();
        _search.PatientActivated += async (_, _) => await EditSelectedAsync();
        _newButton.Click += async (_, _) => await CreateAsync();
        _editButton.Click += async (_, _) => await EditSelectedAsync();
        _historyButton.Click += (_, _) => ShowHistory();
        _importButton.Click += async (_, _) => await ImportAsync();

        UpdateButtons();
        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>Pide confirmación antes de importar, explicando las columnas esperadas.</summary>
    protected virtual bool ConfirmImport()
    {
        return MessageBox.Show(
            this, ImportExplanation, "Importar pacientes", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
            == DialogResult.OK;
    }

    /// <summary>Detalle de las filas que no se importaron.</summary>
    protected virtual void ShowRejectedRows(string detail)
    {
        MessageBox.Show(this, detail, "Filas no importadas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    protected override void OnBusyChanged(bool busy)
    {
        _search.Busy = busy;
        UpdateButtons();
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    private static Button CreateButton(string name, string text, int left, int tabIndex)
    {
        return new Button
        {
            Name = name,
            Text = text,
            Bounds = new Rectangle(left, 388, 90, 27),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            TabIndex = tabIndex,
        };
    }

    private void ShowMessage(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    private void UpdateButtons()
    {
        var selected = !IsBusy && _search.SelectedPatient is not null;
        _newButton.Enabled = !IsBusy;
        _editButton.Enabled = selected;
        _historyButton.Enabled = selected && _canSeeHistory;
        _formatCombo.Enabled = !IsBusy;
        _importButton.Enabled = !IsBusy;
    }

    private Task<bool> SearchAsync(PacienteSearchRequest request)
    {
        return RunAsync(async cancellationToken =>
        {
            ShowMessage(string.Empty);

            // Otra búsqueda: no deben quedar a la vista los resultados de la anterior si esta falla.
            if (request.PageNumber == 1)
            {
                _search.ClearResults();
            }

            var page = await _patients.SearchAsync(request, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            _search.ShowResults(request, page);
        });
    }

    private async Task CreateAsync()
    {
        if (IsBusy || OpenEditor(null) is not { } id)
        {
            return;
        }

        // Busca el paciente creado para dejarlo a la vista.
        PacienteDto? created = null;

        if (await RunAsync(async cancellationToken => created = await _patients.GetAsync(id, cancellationToken))
            && created is not null)
        {
            var hasDocument = created.Cedula.Length > 0;
            _search.SetCriteria(hasDocument ? created.Cedula : null, hasDocument ? null : created.Nombre);

            if (await SearchAsync(_search.CreateRequest()))
            {
                ShowMessage("Paciente creado.");
            }
        }
    }

    private async Task EditSelectedAsync()
    {
        if (IsBusy || _search.SelectedPatient is not { } patient || OpenEditor(patient.Id) is null)
        {
            return;
        }

        if (_search.ShownRequest is { } request && await SearchAsync(request))
        {
            ShowMessage("Paciente actualizado.");
        }
    }

    /// <summary>Devuelve el identificador del paciente grabado, o <c>null</c> si se canceló.</summary>
    private string? OpenEditor(string? patientId)
    {
        using var dialog = _forms.Create<PacienteEditDialog>();
        dialog.PatientId = patientId;

        return dialog.ShowDialog(this) == DialogResult.OK ? dialog.SavedId : null;
    }

    private void ShowHistory()
    {
        if (_search.SelectedPatient is not { } patient)
        {
            return;
        }

        using var dialog = _forms.Create<PacienteHistoryDialog>();
        dialog.PatientId = patient.Id;
        dialog.ShowDialog(this);
    }

    private async Task ImportAsync()
    {
        if (IsBusy || !ConfirmImport() || _fileDialogs.OpenFile(this, FileTypeFilter.Excel) is not { } path)
        {
            return;
        }

        var format = NameFormats[_formatCombo.SelectedIndex].Format;
        PacienteImportResult? result = null;

        await RunAsync(async cancellationToken =>
        {
            ShowMessage("Importando...");
            var table = await _spreadsheets.ImportAsync(path, cancellationToken: cancellationToken);
            result = await _patients.ImportAsync(table, format, cancellationToken);
        });

        // Sin resultado falló, y el mensaje de error ya está a la vista.
        if (result is null || IsDisposed)
        {
            return;
        }

        ShowMessage(
            $"Importación terminada. Filas leídas: {result.Leidos}. Incorporados: {result.Incorporados}. " +
            $"Ya existentes: {result.Existentes}. Rechazados: {result.Rechazados.Count}.");

        if (result.Rechazados.Count > 0)
        {
            var lines = result.Rechazados.Take(MaxRejectedShown).Select(r => $"Fila {r.Fila}: {r.Motivo}").ToList();

            if (result.Rechazados.Count > MaxRejectedShown)
            {
                lines.Add($"... y {result.Rechazados.Count - MaxRejectedShown} más.");
            }

            ShowRejectedRows(string.Join(Environment.NewLine, lines));
        }
    }
}
