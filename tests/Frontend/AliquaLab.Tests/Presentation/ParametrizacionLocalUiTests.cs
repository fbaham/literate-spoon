using System.Drawing.Imaging;
using AliquaLab.Application;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Domain.Entities;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Infrastructure.Integrations.Devices;
using AliquaLab.Presentation;
using AliquaLab.Presentation.Features.Parametrizacion;
using AliquaLab.Tests.Features.Parametrizacion;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Configuración local en un hilo STA contra la base efímera, con impresoras y puertos falsos.
/// Con la variable de entorno <c>ALIQUALAB_CAPTURE_DIR</c> guarda una imagen de cada pestaña.
/// </summary>
[TestFixture]
public class ParametrizacionLocalUiTests : LabDatabaseFixture
{
    private ServiceProvider _services = null!;
    private FakePrinters _printers = null!;
    private FakeLabelChannel _channel = null!;

    [SetUp]
    public async Task BuildApplicationAsync()
    {
        _printers = new FakePrinters();
        _channel = new FakeLabelChannel();

        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Services.AddLogging();
        builder.AddApplication();
        builder.AddInfrastructure();
        builder.AddPresentation();
        // Los canales reales se quitan: la prueba no puede abrir un puerto del equipo.
        builder.Services.RemoveAll<ILabelPortChannel>();
        builder.Services.AddSingleton<ILabelPortChannel>(_channel);
        builder.Services.AddSingleton<IPrinterService>(_printers);
        builder.Services.AddSingleton<ISerialPortCatalog>(new FakeSerialPorts());

        var connectionString = ConnectionString;
        builder.Services.PostConfigure<DatabaseOptions>(options => options.ConnectionString = connectionString);
        _services = builder.Services.BuildServiceProvider(validateScopes: true);

        var user = new Usuario { Codigo = "ADM", Nombre = "Administrador Prueba", NivelAdministrador = 1 };
        _services.GetRequiredService<CurrentSession>().Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));

        await InsertAsync("parametrosgloL", new
        {
            laboratorio = "Laboratorio Ficticio", servidor = "01", serie = "", licencia = "X", acceso = 7, colinf = 3,
            encabezados = "", alcance = 2, critico = 0, id = "A", pendientes = 0, exclusiones = "", contenido = 0,
            resiguales = 0, eliminacion = 0, separados = 0, externo = 0,
        });
        await InsertAsync("elementos1L", new { codigo = "P1", nombre = "Procedencia Ficticia" });
        await InsertAsync("elementosinfL", new
        {
            conjunto = 2, elemento = 10, numero = 0, seccion = "B", tipo = "C", habilitado = 1,
            formato = "2108015", posicionx = 20, posiciony = 10,
        });

        foreach (var (code, description) in new[] { ("01", "Servidor"), ("02", "Recepción") })
        {
            await InsertAsync("parametroslocL", new
            {
                estacion = code, descripcion = description, nombre = "EQUIPO-" + code, red = 1, puerto = "COM3",
                formato = 2, ancho = 0, margen1 = 0, puerto2 = "", historico = 0, @virtual = "", bonounico = 0,
                interaccion = "00000100000000000000000000000000",
            });
        }
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();
    }

    [Test]
    public void ShouldEditEveryTab()
    {
        RunOnUiThread(async () =>
        {
            using var form = ActivatorUtilities.CreateInstance<ParametrizacionLocalForm>(_services);
            form.Show();
            var tabs = Find<TabControl>(form, "_tabs");
            var label = Find<Label>(form, "_messageLabel");
            await WaitUntilAsync(() => tabs.Enabled);
            Assert.That(Find<ComboBox>(form, "_stationCombo").Text, Is.EqualTo("01 - Servidor"));

            async Task ClickAsync(string button, string message)
            {
                Find<Button>(form, button).PerformClick();
                await WaitUntilAsync(() => tabs.Enabled && label.Text == message);
            }

            Find<TextBox>(form, "_description").Text = "Principal";
            Find<ComboBox>(form, "_dedicated").SelectedIndex = 1;
            Find<CheckBox>(form, "_partial").Checked = true;
            Capture(form, "Local-estacion");
            await ClickAsync("_saveRegistrationButton", "Registro de la estación guardado.");
            Assert.That(Find<ComboBox>(form, "_stationCombo").Text, Is.EqualTo("01 - Principal"));

            tabs.SelectedIndex = 1;
            Find<NumericUpDown>(form, "_leftMargin").Value = 12;
            Capture(form, "Local-etiquetas");
            await ClickAsync("_saveLabelButton", "Impresora de etiquetas guardada.");
            await ClickAsync("_testLabelButton", "Etiqueta de prueba enviada con la configuración guardada.");
            Assert.That(_channel.Ports, Is.EqualTo(new[] { "COM3" }));
            Assert.That(_channel.Text, Does.Contain("B32,10,"));

            tabs.SelectedIndex = 2;
            Find<TextBox>(form, "_receiptPort").Text = "archivo.txt";
            Find<Button>(form, "_saveReceiptButton").PerformClick();
            await WaitUntilAsync(() => tabs.Enabled && label.Text.Contains("Puerto no válido"));
            Find<TextBox>(form, "_receiptPort").Text = "LPT2";
            Capture(form, "Local-recibos");
            await ClickAsync("_saveReceiptButton", "Impresora de recibos guardada.");

            tabs.SelectedIndex = 3;
            Find<CheckBox>(form, "_receiptPreview").Checked = true;
            Find<CheckBox>(form, "_appointmentPrint").Checked = true;
            Find<CheckBox>(form, "_nextConfirmation").Checked = true;
            Find<CheckBox>(form, "_mark1").Checked = true;
            Find<ComboBox>(form, "_printLabels").SelectedIndex = 2;
            Capture(form, "Local-comportamiento");
            await ClickAsync("_saveBehaviorButton", "Comportamiento guardado.");

            tabs.SelectedIndex = 4;
            Find<ComboBox>(form, "_startupModule").SelectedIndex = 5;
            Capture(form, "Local-predeterminado");
            await ClickAsync("_saveStartupButton", "Ingreso predeterminado guardado.");

            tabs.SelectedIndex = 5;
            var printers = Find<DataGridView>(form, "_printersGrid");
            printers.Rows[1].Cells[2].Value = "vouchers";
            await ClickAsync("_savePrintersButton", "Impresoras guardadas.");
            printers.CurrentCell = printers.Rows[0].Cells[0];
            Capture(form, "Local-impresoras");
            await ClickAsync("_testPageButton", "Página de prueba enviada.");
            Assert.That(_printers.Jobs.Single().Options.PrinterName, Is.EqualTo("PDF falsa"));

            // Cambiar de estación muestra sus propios datos.
            tabs.SelectedIndex = 0;
            Find<ComboBox>(form, "_stationCombo").SelectedIndex = 1;
            await WaitUntilAsync(() => tabs.Enabled && Find<TextBox>(form, "_description").Text == "Recepción");

            Find<TextBox>(form, "_newCodeText").Text = "03";
            Find<TextBox>(form, "_newNameText").Text = "EQUIPO-03";
            await ClickAsync("_createStationButton", "Estación creada.");
            Assert.That(Find<ComboBox>(form, "_stationCombo").Items, Has.Count.EqualTo(3));
            form.Close();
        });

        Assert.That(
            Scalar(
                """
                SELECT CONCAT(descripcion, '|', dedicado, '|', parcial, '|', margen1, '|', puerto2, '|', bonounico, '|',
                    ingunico, '|', impretiq, '|', predeterminado, '|', interaccion)
                FROM parametroslocL WHERE estacion = '01'
                """),
            Is.EqualTo("Principal|P1|1|12|LPT2|42|4|11|23|10000100000000000000000000000000"));
        Assert.That(Scalar("SELECT CONCAT(descripcion, '|', puerto2) FROM parametroslocL WHERE estacion = '02'"),
            Is.EqualTo("Recepción|"));
        Assert.That(Scalar("SELECT CONCAT(estacion, '|', funcion) FROM impresorasL"), Is.EqualTo("01|vouchers"));
    }

    private static T Find<T>(Control parent, string name)
        where T : Control
    {
        return (T)parent.Controls.Find(name, searchAllChildren: true).Single();
    }

    private static string Scalar(string sql)
    {
        return ScalarAsync<string>(sql).GetAwaiter().GetResult()!;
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
