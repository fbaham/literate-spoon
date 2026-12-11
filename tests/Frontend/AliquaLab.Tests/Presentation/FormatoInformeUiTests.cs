using System.Drawing.Imaging;
using AliquaLab.Application;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Domain.Entities;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Presentation;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Common.Dialogs;
using AliquaLab.Presentation.Features.Formatos;
using AliquaLab.Tests.Features.Formatos;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Formatos de informe en un hilo STA contra la base efímera: el PDF se genera de verdad, el visor es falso.
/// Con la variable de entorno <c>ALIQUALAB_CAPTURE_DIR</c> guarda imágenes de las ventanas y los PDF.
/// </summary>
[TestFixture]
public class FormatoInformeUiTests : LabDatabaseFixture
{
    private ServiceProvider _services = null!;
    private RecordingViewer _viewer = null!;
    private string _imagePath = null!;

    [SetUp]
    public async Task BuildApplicationAsync()
    {
        _viewer = new RecordingViewer();
        _imagePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".png");
        await File.WriteAllBytesAsync(_imagePath, FormatoInformeServiceTests.Png());

        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Services.AddLogging();
        builder.AddApplication();
        builder.AddInfrastructure();
        builder.AddPresentation();
        builder.Services.AddSingleton<IDocumentViewer>(_viewer);
        builder.Services.AddSingleton<IFileDialogService>(new FixedFileDialog(_imagePath));

        var connectionString = ConnectionString;
        builder.Services.PostConfigure<DatabaseOptions>(options => options.ConnectionString = connectionString);
        _services = builder.Services.BuildServiceProvider(validateScopes: true);

        var profile = new string('0', 100).ToCharArray();
        profile[(int)Permission.FormatosInformes - 1] = '1';
        var user = new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", Perfil = new string(profile) };
        _services.GetRequiredService<CurrentSession>().Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));

        await InsertAsync("formatosL", new { numero = 0, tipo = "procedencias", distribucion = "" });
        await InsertAsync("elementosdefL", new { numero = 5, nombre = "Médico Ficticio", informe = 1 });
        await InsertElementAsync("I", 0, "I", "logo", 1, 1);
        await InsertElementAsync("I", 1, "T", "linea1", 3, 1);
        await InsertElementAsync("E", 12, "R", "parametro1", 1, 2);
        await InsertElementAsync("E", 28, "L", "marco1", 5, 1);
        await InsertElementAsync("P", 34, "T", "literal1pie", 1, 5);
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();
        File.Delete(_imagePath);
    }

    [Test]
    public void ShouldEditPreviewAndCopyFormats()
    {
        RunOnUiThread(async () =>
        {
            using var form = ActivatorUtilities.CreateInstance<TestForm>(_services);
            form.Show();
            var grid = Find<DataGridView>(form, "_grid");
            var label = Find<Label>(form, "_messageLabel");
            var formats = Find<ComboBox>(form, "_formatCombo");
            var sections = Find<ComboBox>(form, "_sectionCombo");
            await WaitUntilAsync(() => grid.Enabled && grid.Rows.Count == 2);

            async Task ClickAsync(string button, string message)
            {
                Find<Button>(form, button).PerformClick();
                await WaitUntilAsync(() => grid.Enabled && label.Text.Contains(message));
            }

            // Logo: se elige una imagen y se hace visible.
            Find<CheckBox>(form, "_visible").Checked = true;
            await ClickAsync("_imageButton", "Imagen elegida");
            grid.CurrentCell = grid.Rows[1].Cells[0];
            Find<CheckBox>(form, "_visible").Checked = true;
            Find<TextBox>(form, "_content").Text = "LABORATORIO FICTICIO";
            Find<ComboBox>(form, "_style").SelectedIndex = 2;
            Find<ComboBox>(form, "_size").SelectedIndex = 7;
            await ClickAsync("_previewButton", "Guarde o descarte");
            await ClickAsync("_saveButton", "Sección guardada.");
            grid.CurrentCell = grid.Rows[0].Cells[0];
            await WaitUntilAsync(() => Find<PictureBox>(form, "_picture").Image is not null);
            Capture(form, "Formato-membrete");

            // La distribución activa las líneas del informe.
            Find<Button>(form, "_layoutButton").PerformClick();
            await WaitUntilAsync(() => form.LayoutSaved);

            await ClickAsync("_previewButton", "");
            await WaitUntilAsync(() => _viewer.Opened.Count == 1);
            Keep("membrete");

            sections.SelectedIndex = 1;
            await WaitUntilAsync(() => grid.Enabled && grid.Rows.Count == 2 && (int)grid.Rows[0].Cells[0].Value! == 12);
            Find<CheckBox>(form, "_visible").Checked = true;
            Find<CheckBox>(form, "_value").Checked = true;
            Find<TextBox>(form, "_content").Text = "Médico:";
            Find<ComboBox>(form, "_source").SelectedIndex = 0;
            grid.CurrentCell = grid.Rows[1].Cells[0];
            Find<CheckBox>(form, "_visible").Checked = true;
            Find<NumericUpDown>(form, "_width").Value = 400;
            Find<NumericUpDown>(form, "_height").Value = 60;
            Find<NumericUpDown>(form, "_column").Value = 1;
            await ClickAsync("_saveButton", "Sección guardada.");
            Capture(form, "Formato-encabezado");
            Find<Button>(form, "_previewButton").PerformClick();
            await WaitUntilAsync(() => grid.Enabled && _viewer.Opened.Count == 2);
            Keep("encabezado");

            sections.SelectedIndex = 2;
            await WaitUntilAsync(() => grid.Enabled && grid.Rows.Count == 1);
            Find<CheckBox>(form, "_visible").Checked = true;
            Find<TextBox>(form, "_content").Text = "[Página #]";
            await ClickAsync("_saveButton", "Sección guardada.");
            Capture(form, "Formato-pie");
            Find<Button>(form, "_previewButton").PerformClick();
            await WaitUntilAsync(() => grid.Enabled && _viewer.Opened.Count == 3);
            Keep("pie");

            await ClickAsync("_copyButton", "memorizado");
            await ClickAsync("_newButton", "Formato 1 creado.");
            Assert.That(formats.SelectedItem, Is.EqualTo(1));
            await ClickAsync("_pasteButton", "copiado sobre el formato 1");
            Assert.That(grid.Rows.Count, Is.EqualTo(1));
            await ClickAsync("_usageButton", "no es utilizado");
            await ClickAsync("_deleteButton", "Formato 1 eliminado.");
            Assert.That(formats.Items.Count, Is.EqualTo(1));
        });

        Assert.That(
            ScalarAsync<string>("SELECT contenido FROM elementosinfL WHERE conjunto = 0 AND elemento = 1").Result,
            Is.EqualTo("LABORATORIO FICTICIO"));
        Assert.That(
            ScalarAsync<string>("SELECT formato FROM elementosinfL WHERE conjunto = 0 AND elemento = 1").Result,
            Is.EqualTo("negrita             1800"));
        Assert.That(
            ScalarAsync<string>("SELECT ubicacion FROM elementosinfL WHERE conjunto = 0 AND elemento = 0").Result,
            Is.EqualTo("#1"));
        Assert.That(ScalarAsync<int>("SELECT COUNT(*) FROM elementosinfL").Result, Is.EqualTo(5));
    }

    private static Task InsertElementAsync(string section, int element, string type, string name, int column, int row)
    {
        return InsertAsync("elementosinfL", new
        {
            conjunto = 0, seccion = section, elemento = element, tipo = type, nombre = name, posicionx = column,
            posiciony = row, ajustex = 0, ajustey = 0, habilitado = 0, formato = "", contenido = "", ubicacion = "",
            numero = 0,
        });
    }

    private static T Find<T>(Control parent, string name)
        where T : Control
    {
        return (T)parent.Controls.Find(name, searchAllChildren: true).Single();
    }

    private static void Capture(Form form, string name)
    {
        var directory = Environment.GetEnvironmentVariable("ALIQUALAB_CAPTURE_DIR");

        if (string.IsNullOrEmpty(directory))
        {
            return;
        }

        form.Refresh();
        using var bitmap = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size));
        bitmap.Save(Path.Combine(directory, name + ".png"), ImageFormat.Png);
    }

    private void Keep(string name)
    {
        var path = _viewer.Opened[^1];
        Assert.That(new FileInfo(path).Length, Is.GreaterThan(500));
        var directory = Environment.GetEnvironmentVariable("ALIQUALAB_CAPTURE_DIR");

        if (!string.IsNullOrEmpty(directory))
        {
            File.Copy(path, Path.Combine(directory, name + ".pdf"), overwrite: true);
        }
    }

    /// <summary>Responde que sí a las preguntas y maneja el diálogo de distribución sin bloquear.</summary>
    private sealed class TestForm(
        IFormatoInformeService service, IDocumentViewer viewer, IFileDialogService files, IFormFactory forms,
        ILogger<FormatoInformesForm> logger)
        : FormatoInformesForm(service, viewer, files, forms, logger)
    {
        public bool LayoutSaved { get; private set; }

        protected override bool Confirm(string title, string message)
        {
            return true;
        }

        protected override void ShowLayoutDialog(DistribucionDialog dialog)
        {
            dialog.Shown += async (_, _) =>
            {
                var save = Find<Button>(dialog, "_saveButton");
                await WaitUntilAsync(() => save.Enabled);
                Find<CheckBox>(dialog, "_letterheadLine").Checked = true;
                Find<CheckBox>(dialog, "_headerLine").Checked = true;
                Find<CheckBox>(dialog, "_footerLine").Checked = true;
                save.PerformClick();
                await WaitUntilAsync(() => Find<Label>(dialog, "_messageLabel").Text == "Distribución guardada.");
                Capture(dialog, "Formato-distribucion");
                LayoutSaved = true;
                dialog.Close();
            };
            dialog.ShowDialog(this);
        }
    }

    private sealed class RecordingViewer : IDocumentViewer
    {
        public List<string> Opened { get; } = [];

        public void Open(string path)
        {
            Opened.Add(path);
        }
    }

    private sealed class FixedFileDialog(string path) : IFileDialogService
    {
        public string? OpenFile(IWin32Window? owner, FileTypeFilter filter, string? initialDirectory = null)
        {
            return path;
        }

        public string? SelectFolder(IWin32Window? owner, string? initialDirectory = null)
        {
            return null;
        }
    }
}
