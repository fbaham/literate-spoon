using System.Globalization;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Soporte.Dtos;
using AliquaLab.Presentation.Common;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Soporte;

/// <summary>
/// Soporte técnico (reemplaza <c>Ventana_Soporte</c> y <c>Ventana_Servidor</c>): diagnóstico de la conexión y de las
/// tablas, y acceso al cambio de conexión. No ejecuta SQL ni modifica datos del laboratorio. Solo administradores.
/// </summary>
public class SoporteForm : FormBase
{
    private readonly ISoporteService _service;
    private readonly IFormFactory _forms;
    private readonly TextBox _summaryText;
    private readonly DataGridView _tablesGrid;
    private readonly Label _messageLabel;
    private readonly Button _refreshButton;
    private readonly Button _changeButton;

    public SoporteForm(ISoporteService service, IFormFactory forms, ILogger<SoporteForm> logger)
        : base(logger)
    {
        _service = service;
        _forms = forms;

        SuspendLayout();
        Name = "SoporteForm";
        Text = "AliquaLab - Soporte";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(680, 540);
        MinimumSize = new Size(696, 480);
        StartPosition = FormStartPosition.CenterParent;

        _summaryText = new TextBox
        {
            Name = "_summaryText",
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Bounds = new Rectangle(12, 12, 656, 150),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = SystemColors.Window,
        };

        _tablesGrid = new DataGridView
        {
            Name = "_tablesGrid",
            Bounds = new Rectangle(12, 198, 656, 270),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
        };

        foreach (var (title, weight) in new[] { ("Tabla", 50), ("Estado", 18), ("Columnas", 14), ("Filas", 18) })
        {
            _tablesGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = title, FillWeight = weight, SortMode = DataGridViewColumnSortMode.NotSortable,
            });
        }

        _refreshButton = new Button
        {
            Name = "_refreshButton", Text = "Actualizar", Bounds = new Rectangle(12, 168, 100, 27),
        };
        _changeButton = new Button
        {
            Name = "_changeConnectionButton",
            Text = "Cambiar conexión...",
            Bounds = new Rectangle(120, 168, 150, 27),
        };
        _messageLabel = new Label
        {
            Name = "_messageLabel",
            Bounds = new Rectangle(12, 476, 656, 52),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };

        _refreshButton.Click += async (_, _) => await RunAsync(LoadAsync);
        _changeButton.Click += async (_, _) => await ChangeConnectionAsync();

        Controls.AddRange([_summaryText, _refreshButton, _changeButton, _tablesGrid, _messageLabel]);
        _refreshButton.Enabled = _changeButton.Enabled = false;

        ResumeLayout(false);
        PerformLayout();
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        var diagnosis = await _service.DiagnoseAsync(cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();

        Show(diagnosis);
    }

    protected override void OnBusyChanged(bool busy)
    {
        _refreshButton.Enabled = _changeButton.Enabled = !busy;
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    private static string Describe(ConexionActual connection)
    {
        var origin = connection.Origen == OrigenConexion.ArchivoProtegido
            ? "archivo protegido (DPAPI)"
            : "configuración de la aplicación";
        var authentication = connection.SeguridadIntegrada
            ? "autenticación de Windows"
            : "usuario SQL " + connection.Usuario;

        return $"{connection.Servidor} / {connection.BaseDatos} ({authentication}; origen: {origin})";
    }

    private static string Format(long value) => value.ToString("N0", CultureInfo.CurrentCulture);

    private void Show(DiagnosticoSistema diagnosis)
    {
        var lines = new List<string>
        {
            $"Aplicación: versión {diagnosis.VersionAplicacion}   Equipo: {diagnosis.Equipo}   Estación: {diagnosis.Estacion}",
            "Conexión: " + Describe(diagnosis.Conexion),
        };

        if (diagnosis.Conexion.CambioPendiente)
        {
            lines.Add("Hay un cambio de conexión guardado que se aplicará al reiniciar la aplicación.");
        }

        if (diagnosis.Servidor is { } server)
        {
            lines.Add($"Servidor SQL: {server.Version} ({server.Edicion})");
            lines.Add($"Base: {server.BaseDatos}   Intercalación: {server.Intercalacion}");
            lines.Add("Hora del servidor: " + server.HoraServidor.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.CurrentCulture));
        }

        lines.Add("Estado: " + diagnosis.Mensaje);
        _summaryText.Text = string.Join(Environment.NewLine, lines);

        _tablesGrid.Rows.Clear();

        foreach (var table in diagnosis.Tablas.Concat(diagnosis.TablasDelMes))
        {
            _tablesGrid.Rows.Add(
                table.Nombre,
                table.Existe ? "Existe" : "Falta",
                table.Existe ? table.Columnas.ToString(CultureInfo.CurrentCulture) : string.Empty,
                table.Existe ? Format(table.Filas) : string.Empty);
        }

        _messageLabel.ForeColor = diagnosis.ConexionActiva && diagnosis.TablasFaltantes.Count == 0
            ? SystemColors.ControlText
            : Color.Firebrick;
        _messageLabel.Text = diagnosis.Mensaje;
    }

    private async Task ChangeConnectionAsync()
    {
        using (var dialog = _forms.Create<ConnectionSettingsDialog>())
        {
            dialog.ShowDialog(this);
        }

        await RunAsync(LoadAsync);
    }
}
