using System.ComponentModel;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Pacientes.Dtos;
using AliquaLab.Domain.ValueObjects;
using AliquaLab.Presentation.Common.Dialogs;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Pacientes;

/// <summary>
/// Alta o modificación de un paciente (reemplaza la ficha de <c>Menu67_Pacientes</c> y
/// <c>Ventana_ActualizarPaciente</c>). Sin <see cref="PatientId"/> crea uno nuevo. Si se cierra con
/// <see cref="DialogResult.OK"/>, <see cref="SavedId"/> es el paciente grabado.
/// </summary>
public sealed class PacienteEditDialog : DialogBase
{
    public const string InvalidDateMessage = "La fecha de nacimiento debe tener el formato dd-mm-aaaa.";

    private const int RowHeight = 32;
    private const int FirstAdditionalRow = 6;
    private const int AdditionalFields = 5;

    private readonly IPacienteService _patients;
    private readonly (Label Label, TextBox Box) _document;
    private readonly (Label Label, TextBox Box) _passport;
    private readonly (Label Label, TextBox Box) _name;
    private readonly (Label Label, TextBox Box) _birth;
    private readonly (Label Label, TextBox Box) _age;
    private readonly Label _sexLabel;
    private readonly ComboBox _sexCombo;
    private readonly (Label Label, TextBox Box)[] _additional;
    private readonly bool[] _additionalShown = new bool[AdditionalFields];
    private readonly Label _messageLabel;

    /// <summary>Valores leídos: los campos adicionales que no se muestran se graban sin cambios.</summary>
    private PacienteDto? _current;
    private bool _loaded;

    public PacienteEditDialog(IPacienteService patients, ILogger<PacienteEditDialog> logger)
        : base(logger)
    {
        _patients = patients;

        SuspendLayout();
        Name = "PacienteEditDialog";
        Text = "Paciente";
        ClientSize = new Size(440, RowTop(FirstAdditionalRow + AdditionalFields) + 90);

        _document = CreateField("_documentTextBox", "RUT / documento", 0, 15, 150);
        _passport = CreateField("_passportTextBox", "Pasaporte", 1, 15, 150);
        _name = CreateField("_nameTextBox", "Nombre", 2, 50, 276);
        _sexLabel = CreateLabel("Sexo", 3);
        _sexCombo = new ComboBox
        {
            Name = "_sexCombo",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Bounds = new Rectangle(148, RowTop(3), 150, 23),
            TabIndex = 3,
        };
        _sexCombo.Items.AddRange(["", "Masculino", "Femenino"]);
        Controls.Add(_sexLabel);
        Controls.Add(_sexCombo);
        _birth = CreateField("_birthTextBox", "Fecha de nacimiento", 4, 10, 150);
        _birth.Box.PlaceholderText = "dd-mm-aaaa";
        _age = CreateField("_ageTextBox", "Edad", 5, 20, 150);
        _additional = Enumerable.Range(0, AdditionalFields)
            .Select(i => CreateField(
                $"_additional{11 + i}TextBox",
                string.Empty,
                FirstAdditionalRow + i,
                i == AdditionalFields - 1 ? 100 : 50,
                276))
            .ToArray();

        foreach (var (label, box) in _additional)
        {
            label.Visible = false;
            box.Visible = false;
        }

        _messageLabel = new Label
        {
            Name = "_messageLabel",
            ForeColor = Color.Firebrick,
            Bounds = new Rectangle(16, ClientSize.Height - 88, 408, 46),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
        };
        Controls.Add(_messageLabel);
        AddButtons("Grabar", top: ClientSize.Height - 38, right: 424);

        foreach (var button in Controls.OfType<Button>())
        {
            button.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        }

        SetEditable(false);

        // Con fecha de nacimiento la edad se calcula: solo se escribe cuando no hay fecha.
        _birth.Box.TextChanged += (_, _) =>
        {
            if (_loaded)
            {
                _age.Box.Text = string.Empty;
                ShowAgeState();
            }
        };
        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>Paciente a modificar; <c>null</c> para crear uno.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? PatientId { get; set; }

    public string? SavedId { get; private set; }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        Text = PatientId is null ? "Nuevo paciente" : "Modificar paciente";

        var settings = await _patients.GetFormSettingsAsync(cancellationToken);
        var patient = PatientId is null ? null : await _patients.GetAsync(PatientId, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        _current = patient;
        MarkRequired(_document.Label, settings.CedulaObligatoria);
        MarkRequired(_name.Label, true);
        MarkRequired(_sexLabel, settings.SexoObligatorio);
        MarkRequired(_age.Label, settings.EdadObligatoria);
        ShowAdditionalFields(settings.CamposAdicionales);

        if (patient is not null)
        {
            _document.Box.Text = patient.Cedula;
            _passport.Box.Text = patient.Pasaporte;
            _name.Box.Text = patient.Nombre;
            SelectSex(patient.Sexo);
            _birth.Box.Text = patient.FechaNacimiento is { } birth ? FechaLegacy.ToDashedText(birth) : string.Empty;
            _age.Box.Text = patient.Edad;
        }

        _loaded = true;
        SetEditable(true);
        ShowAgeState();
        _document.Box.Select();
    }

    protected override bool TryCommit()
    {
        if (!_loaded || IsBusy)
        {
            return false;
        }

        _messageLabel.Text = string.Empty;
        DateOnly? birth = null;

        if (!string.IsNullOrWhiteSpace(_birth.Box.Text))
        {
            if (!FechaLegacy.TryParse(_birth.Box.Text, out var date))
            {
                _messageLabel.Text = InvalidDateMessage;
                return false;
            }

            birth = date;
        }

        // Grabar es asíncrono: el diálogo se cierra desde SaveAsync si resulta.
        _ = SaveAsync(CreateInput(birth));
        return false;
    }

    protected override void OnBusyChanged(bool busy)
    {
        if (AcceptButton is Button accept)
        {
            accept.Enabled = !busy && _loaded;
        }
    }

    protected override void ShowError(string message)
    {
        _messageLabel.Text = message;
    }

    private static int RowTop(int row)
    {
        return 16 + (row * RowHeight);
    }

    private static void MarkRequired(Label label, bool required)
    {
        if (required)
        {
            label.Text += " *";
        }
    }

    private async Task SaveAsync(PacienteInput input)
    {
        var saved = await RunAsync(async cancellationToken =>
        {
            if (PatientId is null)
            {
                SavedId = await _patients.CreateAsync(input, cancellationToken);
            }
            else
            {
                await _patients.UpdateAsync(PatientId, input, cancellationToken);
                SavedId = PatientId;
            }
        });

        if (saved)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private PacienteInput CreateInput(DateOnly? birth)
    {
        string Additional(int index, string? stored)
        {
            return _additionalShown[index] ? _additional[index].Box.Text : stored ?? string.Empty;
        }

        return new PacienteInput
        {
            Cedula = _document.Box.Text,
            Pasaporte = _passport.Box.Text,
            Nombre = _name.Box.Text,
            Sexo = _sexCombo.Text,
            FechaNacimiento = birth,
            Edad = _age.Box.Text,
            Elemento11 = Additional(0, _current?.Elemento11),
            Elemento12 = Additional(1, _current?.Elemento12),
            Elemento13 = Additional(2, _current?.Elemento13),
            Elemento14 = Additional(3, _current?.Elemento14),
            Elemento15 = Additional(4, _current?.Elemento15),
        };
    }

    /// <summary>Muestra, en el orden configurado, solo los campos adicionales que usa el laboratorio.</summary>
    private void ShowAdditionalFields(IReadOnlyList<CampoAdicionalDto> fields)
    {
        string[] stored =
        [
            _current?.Elemento11 ?? string.Empty,
            _current?.Elemento12 ?? string.Empty,
            _current?.Elemento13 ?? string.Empty,
            _current?.Elemento14 ?? string.Empty,
            _current?.Elemento15 ?? string.Empty,
        ];

        // Distancia entre filas ya escalada por la configuración de pantalla.
        var step = _passport.Box.Top - _document.Box.Top;
        var row = 0;

        foreach (var field in fields)
        {
            var index = field.Numero - 11;

            if (index < 0 || index >= AdditionalFields || _additionalShown[index])
            {
                continue;
            }

            var (label, box) = _additional[index];
            var top = _document.Box.Top + ((FirstAdditionalRow + row) * step);
            label.Top = top + (_document.Label.Top - _document.Box.Top);
            label.Text = field.Etiqueta;
            box.Top = top;
            box.TabIndex = FirstAdditionalRow + row;
            box.Text = stored[index];
            label.Visible = true;
            box.Visible = true;
            _additionalShown[index] = true;
            row++;
        }

        // Quita el espacio de los campos que no se usan; los botones y el mensaje están anclados abajo.
        ClientSize = new Size(ClientSize.Width, ClientSize.Height - ((AdditionalFields - row) * step));
    }

    /// <summary>Un valor antiguo distinto de los habituales se conserva como opción.</summary>
    private void SelectSex(string sex)
    {
        if (!_sexCombo.Items.Contains(sex))
        {
            _sexCombo.Items.Add(sex);
        }

        _sexCombo.SelectedItem = sex;
    }

    private void ShowAgeState()
    {
        var calculated = !string.IsNullOrWhiteSpace(_birth.Box.Text);
        _age.Box.ReadOnly = calculated;
        _age.Box.PlaceholderText = calculated ? "Se calcula al grabar" : string.Empty;
    }

    private void SetEditable(bool editable)
    {
        foreach (var control in Controls.Cast<Control>().Where(c => c is TextBox or ComboBox))
        {
            control.Enabled = editable;
        }

        if (AcceptButton is Button accept)
        {
            accept.Enabled = editable;
        }
    }

    private Label CreateLabel(string text, int row)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            UseMnemonic = false,
            Location = new Point(16, RowTop(row) + 4),
        };
    }

    private (Label Label, TextBox Box) CreateField(string name, string caption, int row, int maxLength, int width)
    {
        var label = CreateLabel(caption, row);
        label.Name = name.Replace("TextBox", "Label", StringComparison.Ordinal);
        var box = new TextBox
        {
            Name = name,
            MaxLength = maxLength,
            Bounds = new Rectangle(148, RowTop(row), width, 23),
            TabIndex = row,
        };
        Controls.Add(label);
        Controls.Add(box);

        return (label, box);
    }
}
