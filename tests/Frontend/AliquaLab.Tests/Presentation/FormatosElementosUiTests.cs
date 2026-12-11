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
using AliquaLab.Presentation.Common.Dialogs;
using AliquaLab.Presentation.Features.Formatos;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Formatos de etiquetas y comprobantes en un hilo STA contra la base efímera. Con la variable de entorno
/// <c>ALIQUALAB_CAPTURE_DIR</c> guarda imágenes de las ventanas.
/// </summary>
[TestFixture]
public class FormatosElementosUiTests : LabDatabaseFixture
{
    private const string DataFormat = "cursiva   verdana   100|normal    verdana   10010H";

    private ServiceProvider _services = null!;
    private string _logoPath = null!;

    [SetUp]
    public async Task BuildApplicationAsync()
    {
        _logoPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".png");

        using (var logo = new Bitmap(60, 20))
        {
            using var graphics = Graphics.FromImage(logo);
            graphics.Clear(Color.SteelBlue);
            logo.Save(_logoPath, ImageFormat.Png);
        }

        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Services.AddLogging();
        builder.AddApplication();
        builder.AddInfrastructure();
        builder.AddPresentation();
        builder.Services.AddSingleton<IFileDialogService>(new FixedFileDialog(_logoPath));

        var connectionString = ConnectionString;
        builder.Services.PostConfigure<DatabaseOptions>(options => options.ConnectionString = connectionString);
        _services = builder.Services.BuildServiceProvider(validateScopes: true);

        var profile = new string('0', 100).ToCharArray();
        profile[(int)Permission.FormatosEtiquetas - 1] = '1';
        profile[(int)Permission.FormatosRecibos - 1] = '1';
        var user = new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", Perfil = new string(profile) };
        _services.GetRequiredService<CurrentSession>().Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));

        await InsertAsync("parametrosgloL", new
        {
            laboratorio = "Laboratorio Ficticio", critico = 0, id = "1", pendientes = 0, acceso = 0, exclusiones = "",
            contenido = 0, resiguales = 0, eliminacion = 0, colinf = 0, encabezados = "", alcance = 0, separados = 0,
            externo = 0, recibo1 = "50|0",
        });
        await InsertAsync("elementosdefL", new { numero = 31, nombre = "Nombre Ficticio", barra = 1, listado = 10 });
        await InsertReceiptElementAsync(41, "I", "50");
        await InsertReceiptElementAsync(42, "R", DataFormat);
        await InsertReceiptElementAsync(71, "L", "3000.5C");
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();
        File.Delete(_logoPath);
    }

    [Test]
    public void ShouldCreateAndEditLabelFormat()
    {
        RunOnUiThread(async () =>
        {
            using var form = ActivatorUtilities.CreateInstance<LabelsForm>(_services);
            form.Show();
            var grid = Find<DataGridView>(form, "_grid");
            var label = Find<Label>(form, "_messageLabel");
            var create = Find<Button>(form, "_createButton");
            await WaitUntilAsync(() => create.Enabled);

            create.PerformClick();
            await WaitUntilAsync(() => grid.Enabled && grid.Rows.Count == 10);
            Find<CheckBox>(form, "_visible").Checked = true;
            Find<NumericUpDown>(form, "_x").Value = 120;
            grid.CurrentCell = grid.Rows[1].Cells[0];
            Find<CheckBox>(form, "_visible").Checked = true;
            Find<ComboBox>(form, "_source").SelectedIndex = 1;
            Find<NumericUpDown>(form, "_length").Value = 25;
            Find<Button>(form, "_saveButton").PerformClick();
            await WaitUntilAsync(() => grid.Enabled && label.Text == "Formato guardado.");
            Capture(form, "Formato-etiquetas");
            form.Close();
        });

        Assert.That(
            Value("SELECT CONCAT(posicionx, '|', habilitado, '|', formato) FROM elementosinfL WHERE elemento = 0 AND seccion = 'B'"),
            Is.EqualTo("120|1|2108008"));
        Assert.That(
            Value("SELECT CONCAT(numero, '|', habilitado, '|', formato) FROM elementosinfL WHERE elemento = 1 AND seccion = 'B'"),
            Is.EqualTo("31|1|02125"));
    }

    [Test]
    public void ShouldEditReceiptFormatWithLogo()
    {
        RunOnUiThread(async () =>
        {
            using var form = ActivatorUtilities.CreateInstance<FormatoComprobantesForm>(_services);
            form.Show();
            var grid = Find<DataGridView>(form, "_grid");
            var label = Find<Label>(form, "_messageLabel");
            await WaitUntilAsync(() => grid.Enabled && grid.Rows.Count == 3);

            Find<CheckBox>(form, "_visible").Checked = true;
            grid.CurrentCell = grid.Rows[2].Cells[0];
            Find<CheckBox>(form, "_visible").Checked = true;
            Find<NumericUpDown>(form, "_width").Value = 400;
            Find<CheckBox>(form, "_dotted").Checked = true;
            Find<NumericUpDown>(form, "_secondCopy").Value = 420;
            Find<Button>(form, "_logoButton").PerformClick();
            await WaitUntilAsync(() => grid.Enabled && label.Text.StartsWith("Logo elegido", StringComparison.Ordinal));
            Find<Button>(form, "_saveButton").PerformClick();
            await WaitUntilAsync(() => grid.Enabled && label.Text == "Formato guardado.");
            Assert.That(Find<PictureBox>(form, "_picture").Image, Is.Not.Null);
            Capture(form, "Formato-comprobantes");
            form.Close();
        });

        Assert.That(Value("SELECT formato FROM elementosinfL WHERE elemento = 71"), Is.EqualTo("4000.5P"));
        Assert.That(Value("SELECT ubicacion FROM elementosinfL WHERE elemento = 41"), Is.EqualTo("#1"));
        // Lo no tocado queda como estaba.
        Assert.That(Value("SELECT formato FROM elementosinfL WHERE elemento = 42"), Is.EqualTo(DataFormat));
        Assert.That(Value("SELECT recibo1 FROM parametrosgloL"), Is.EqualTo("50|420|50|0"));
    }

    private static string? Value(string sql)
    {
        return ScalarAsync<string>(sql).Result;
    }

    private static Task InsertReceiptElementAsync(int element, string type, string format)
    {
        return InsertAsync("elementosinfL", new
        {
            conjunto = 0, seccion = "R", elemento = element, tipo = type, nombre = "elemento" + element,
            posicionx = 1, posiciony = 1, ajustex = 0, ajustey = 0, habilitado = 0, formato = format,
            contenido = "", numero = 0, ubicacion = "",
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

    /// <summary>Responde que sí a las preguntas.</summary>
    private sealed class LabelsForm(IFormatoEtiquetaService service, ILogger<FormatoEtiquetasForm> logger)
        : FormatoEtiquetasForm(service, logger)
    {
        protected override bool Confirm(string title, string message)
        {
            return true;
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
