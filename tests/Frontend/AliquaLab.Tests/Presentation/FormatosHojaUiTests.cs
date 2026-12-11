using System.Drawing.Imaging;
using AliquaLab.Application;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Domain.Entities;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Presentation;
using AliquaLab.Presentation.Features.Formatos;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Formatos de planillas y listados en un hilo STA contra la base efímera. Con la variable de entorno
/// <c>ALIQUALAB_CAPTURE_DIR</c> guarda imágenes de las ventanas.
/// </summary>
[TestFixture]
public class FormatosHojaUiTests : LabDatabaseFixture
{
    private const string DataFormat = "cursiva   verdana   100|normal    verdana   10010H";

    private ServiceProvider _services = null!;

    [SetUp]
    public async Task BuildApplicationAsync()
    {
        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Services.AddLogging();
        builder.AddApplication();
        builder.AddInfrastructure();
        builder.AddPresentation();

        var connectionString = ConnectionString;
        builder.Services.PostConfigure<DatabaseOptions>(options => options.ConnectionString = connectionString);
        _services = builder.Services.BuildServiceProvider(validateScopes: true);

        var profile = new string('0', 100).ToCharArray();
        profile[(int)Permission.FormatosPlanillas - 1] = '1';
        profile[(int)Permission.FormatosListados - 1] = '1';
        var user = new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", Perfil = new string(profile) };
        _services.GetRequiredService<CurrentSession>().Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));

        await InsertAsync("parametrosgloL", new
        {
            laboratorio = "Laboratorio Ficticio", critico = 0, id = "1", pendientes = 0, acceso = 0, exclusiones = "",
            contenido = 0, resiguales = 0, eliminacion = 0, colinf = 0, encabezados = "", alcance = 0, separados = 0,
            externo = 0, hoja1 = "54|2|C", hoja2 = "50|1|C", listado1 = "54|1|12",
        });
        await InsertAsync("elementosdefL", new { numero = 5, nombre = "Médico Ficticio", listado = 10 });
        await InsertElementAsync(1, "H", 1, "R", DataFormat);
        await InsertElementAsync(1, "H", 16, "L", "Continua000000");
        await InsertElementAsync(0, "H", 14, "T", "cursiva   verdana   1000");
        await InsertElementAsync(0, "L", 21, "R", DataFormat);
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();
    }

    [Test]
    public void ShouldEditBothWorksheetFormats()
    {
        RunOnUiThread(async () =>
        {
            using var form = ActivatorUtilities.CreateInstance<FormatoPlanillasForm>(_services);
            form.Show();
            var grid = Find<DataGridView>(form, "_grid");
            var label = Find<Label>(form, "_messageLabel");
            var sheets = Find<ComboBox>(form, "_sheetCombo");
            await WaitUntilAsync(() => grid.Enabled && grid.Rows.Count == 2);

            Find<CheckBox>(form, "_visible").Checked = true;
            Find<CheckBox>(form, "_value").Checked = true;
            Find<ComboBox>(form, "_source").SelectedIndex = 0;
            Find<TextBox>(form, "_content").Text = "Médico:";
            grid.CurrentCell = grid.Rows[1].Cells[0];
            Find<CheckBox>(form, "_visible").Checked = true;
            Find<NumericUpDown>(form, "_width").Value = 400;
            Find<NumericUpDown>(form, "_height").Value = 1;
            Find<NumericUpDown>(form, "_lines").Value = 45;
            Find<Button>(form, "_saveButton").PerformClick();
            await WaitUntilAsync(() => grid.Enabled && label.Text == "Formato guardado.");
            grid.CurrentCell = grid.Rows[0].Cells[0];
            Capture(form, "Formato-planillas");

            sheets.SelectedIndex = 1;
            await WaitUntilAsync(() => grid.Enabled && grid.Rows.Count == 1);
            Find<CheckBox>(form, "_visible").Checked = true;
            Find<TextBox>(form, "_content").Text = "HOJA FICTICIA";
            Find<Button>(form, "_saveButton").PerformClick();
            await WaitUntilAsync(() => grid.Enabled && label.Text == "Formato guardado.");
            form.Close();
        });

        // Lo no tocado conserva la letra guardada, con sus minúsculas.
        Assert.That(
            Value("SELECT formato FROM elementosinfL WHERE conjunto = 1 AND elemento = 1"), Is.EqualTo(DataFormat));
        Assert.That(
            Value("SELECT contenido FROM elementosinfL WHERE conjunto = 1 AND elemento = 1"), Is.EqualTo("Médico:"));
        Assert.That(
            Value("SELECT formato FROM elementosinfL WHERE conjunto = 1 AND elemento = 16"),
            Is.EqualTo("Continua400001"));
        Assert.That(
            Value("SELECT contenido FROM elementosinfL WHERE conjunto = 0 AND elemento = 14"),
            Is.EqualTo("HOJA FICTICIA"));
        Assert.That(Value("SELECT hoja1 FROM parametrosgloL"), Is.EqualTo("45|2|C|HV"));
        Assert.That(Value("SELECT hoja2 FROM parametrosgloL"), Is.EqualTo("50|1|C"));
    }

    [Test]
    public void ShouldEditSummaryListFormat()
    {
        RunOnUiThread(async () =>
        {
            using var form = ActivatorUtilities.CreateInstance<FormatoListadosForm>(_services);
            form.Show();
            var grid = Find<DataGridView>(form, "_grid");
            var label = Find<Label>(form, "_messageLabel");
            await WaitUntilAsync(() => grid.Enabled && grid.Rows.Count == 1);

            Find<CheckBox>(form, "_visible").Checked = true;
            Find<NumericUpDown>(form, "_column").Value = 3;
            Find<TextBox>(form, "_title").Text = "LISTADO FICTICIO";
            Find<Button>(form, "_saveButton").PerformClick();
            await WaitUntilAsync(() => grid.Enabled && label.Text == "Formato guardado.");
            Capture(form, "Formato-listados");
            form.Close();
        });

        Assert.That(Value("SELECT listado1 FROM parametrosgloL"), Is.EqualTo("54|1|12|LISTADO FICTICIO"));
        Assert.That(
            ScalarAsync<int>("SELECT posicionx * 10 + habilitado FROM elementosinfL WHERE seccion = 'L'").Result,
            Is.EqualTo(31));
    }

    private static string? Value(string sql)
    {
        return ScalarAsync<string>(sql).Result;
    }

    private static Task InsertElementAsync(int set, string section, int element, string type, string format)
    {
        return InsertAsync("elementosinfL", new
        {
            conjunto = set, seccion = section, elemento = element, tipo = type, nombre = "elemento" + element,
            posicionx = 1, posiciony = 1, ajustex = 0, ajustey = 0, habilitado = 0, formato = format,
            contenido = "", numero = 0,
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
}
