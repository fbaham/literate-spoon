using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Parametrizacion.Dtos;
using AliquaLab.Presentation.Common;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Presentation.Features.Parametrizacion;

/// <summary>
/// Parametrización del sistema (reemplaza <c>Menu51_ParametrizacionSistema</c>, <c>Ventana_Configuracion</c> y
/// <c>Ventana_ConfiguracionWebFtp</c>). Cada pestaña se guarda por separado.
/// </summary>
public partial class ParametrizacionSistemaForm : FormBase
{
    private readonly IParametrizacionSistemaService _parameters;
    private readonly IFormFactory _forms;
    private readonly TabControl _tabs;
    private readonly Button _periodsButton;
    private readonly Button _imagesButton;
    private readonly Label _messageLabel;
    private bool _loaded;

    public ParametrizacionSistemaForm(
        IParametrizacionSistemaService parameters, IFormFactory forms, ILogger<ParametrizacionSistemaForm> logger)
        : base(logger)
    {
        _parameters = parameters;
        _forms = forms;

        SuspendLayout();
        Name = "ParametrizacionSistemaForm";
        Text = "AliquaLab - Configuración global";
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(820, 600);
        MinimumSize = new Size(836, 560);
        StartPosition = FormStartPosition.CenterParent;

        _tabs = new TabControl
        {
            Name = "_tabs",
            Bounds = new Rectangle(12, 12, 796, 500),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };
        _tabs.TabPages.AddRange(
        [
            CreateGeneralPage(), CreateOptionsPage(), CreateWebPage(), CreateRemotePage(),
            CreateFieldsPage(_patientFields, "Datos del paciente"), CreateFieldsPage(_orderFields, "Datos de la orden"),
            CreateCountersPage(), CreateStationsPage(),
        ]);

        _periodsButton = CreateButton("_periodsButton", "Períodos...", new Point(12, 520), 100);
        _imagesButton = CreateButton("_imagesButton", "Imágenes...", new Point(118, 520), 100);
        _periodsButton.Anchor = _imagesButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        _messageLabel = new Label
        {
            Name = "_messageLabel",
            Bounds = new Rectangle(230, 520, 578, 68),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
        };
        Controls.AddRange([_tabs, _periodsButton, _imagesButton, _messageLabel]);

        _periodsButton.Click += (_, _) => ShowDialogOf<PeriodosDialog>();
        _imagesButton.Click += (_, _) => ShowDialogOf<ImagenesDialog>();

        SetEnabled(false);
        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>Pregunta antes de una operación delicada; la respuesta por omisión es no.</summary>
    protected virtual bool Confirm(string title, string message)
    {
        return MessageBox.Show(
            this, message, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.OK;
    }

    protected override async Task LoadAsync(CancellationToken cancellationToken)
    {
        await LoadGeneralAsync(cancellationToken);
        await LoadOptionsAsync(cancellationToken);
        await LoadWebAsync(cancellationToken);
        await LoadRemoteAsync(cancellationToken);
        await LoadFieldsAsync(_patientFields, cancellationToken);
        await LoadFieldsAsync(_orderFields, cancellationToken);
        await LoadCountersAsync(cancellationToken);
        await LoadStationsAsync(cancellationToken);
        _loaded = true;
    }

    protected override void OnBusyChanged(bool busy)
    {
        // Sin la carga completa no se guarda: los campos vacíos pisarían los valores de la base.
        SetEnabled(_loaded && !busy);
    }

    protected override void ShowError(string message)
    {
        _messageLabel.ForeColor = Color.Firebrick;
        _messageLabel.Text = message;
    }

    private static Button CreateButton(string name, string text, Point location, int width)
    {
        return new Button { Name = name, Text = text, Location = location, Size = new Size(width, 27) };
    }

    private static DataGridView CreateGrid(string name)
    {
        return new DataGridView
        {
            Name = name,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = SystemColors.Window,
        };
    }

    private static void AddColumn(DataGridView grid, string title, int weight, bool readOnly = true)
    {
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = title,
            FillWeight = weight,
            ReadOnly = readOnly,
            SortMode = DataGridViewColumnSortMode.NotSortable,
        });
    }

    /// <summary>Panel que llena la pestaña, con una barra de botones abajo.</summary>
    private static TabPage CreatePage(string title, Control content, params Control[] actions)
    {
        var page = new TabPage(title) { Padding = new Padding(8), UseVisualStyleBackColor = true };
        content.Dock = DockStyle.Fill;
        page.Controls.Add(content);

        if (actions.Length > 0)
        {
            var bar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 34, Padding = new Padding(0, 5, 0, 0) };
            bar.Controls.AddRange(actions);
            page.Controls.Add(bar);
        }

        return page;
    }

    private static Button CreateAction(string name, string text, int width, Func<Task> action)
    {
        var button = new Button { Name = name, Text = text, Size = new Size(width, 27), Margin = new Padding(0, 0, 6, 0) };
        button.Click += async (_, _) => await action();

        return button;
    }

    private void SetEnabled(bool enabled)
    {
        _tabs.Enabled = _periodsButton.Enabled = _imagesButton.Enabled = enabled;
    }

    private void ShowMessage(string message)
    {
        _messageLabel.ForeColor = SystemColors.ControlText;
        _messageLabel.Text = message;
    }

    /// <summary>Guarda y vuelve a leer, para mostrar lo que quedó en la base.</summary>
    private async Task SaveAsync(
        Func<CancellationToken, Task> save, Func<CancellationToken, Task> reload, string done)
    {
        ShowMessage(string.Empty);

        await RunAsync(async cancellationToken =>
        {
            await save(cancellationToken);
            await reload(cancellationToken);
            ShowMessage(done);
        });
    }

    private void ShowDialogOf<TDialog>()
        where TDialog : Form
    {
        using var dialog = _forms.Create<TDialog>();
        dialog.ShowDialog(this);
    }
}
