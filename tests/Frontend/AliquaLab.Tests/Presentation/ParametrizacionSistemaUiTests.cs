using System.Drawing.Imaging;
using AliquaLab.Application;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Domain.Entities;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Presentation;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Features.Parametrizacion;
using AliquaLab.Tests.Infrastructure;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Ventanas de parametrización del sistema en un hilo STA contra la base efímera, con datos inventados; las claves van
/// a un almacén en una carpeta temporal, nunca al del usuario.
/// Con la variable de entorno <c>ALIQUALAB_CAPTURE_DIR</c> guarda una imagen de cada ventana.
/// </summary>
[TestFixture]
public class ParametrizacionSistemaUiTests : LabDatabaseFixture
{
    private ServiceProvider _services = null!;
    private ProtectedSettingsStore _store = null!;
    private HashSet<string> _originalTables = [];
    private string _directory = null!;

    [SetUp]
    public async Task BuildApplicationAsync()
    {
        _directory = Directory.CreateTempSubdirectory("aliqualab-").FullName;
        _store = new ProtectedSettingsStore(Path.Combine(_directory, "connection.dat"));

        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Services.AddLogging();
        builder.AddApplication();
        builder.AddInfrastructure();
        builder.AddPresentation();
        builder.Services.AddSingleton<IProtectedCredentialStore>(_store);

        var connectionString = ConnectionString;
        builder.Services.PostConfigure<DatabaseOptions>(options => options.ConnectionString = connectionString);
        _services = builder.Services.BuildServiceProvider(validateScopes: true);
        _services.GetRequiredService<ILookupService>().Invalidate();
        _originalTables = await TableNamesAsync();

        var user = new Usuario { Codigo = "ADM", Nombre = "Administrador Prueba", NivelAdministrador = 1 };
        _services.GetRequiredService<CurrentSession>().Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));

        await InsertAsync("parametrosgloL", new
        {
            laboratorio = "Laboratorio Ficticio", servidor = "01", serie = "", licencia = "X", acceso = 7, colinf = 3, encabezados = "", alcance = 2, numeracion = "sistema", orden = "unico",
            compuesto = "1", generico = "Examen", prestacion = "Prestación", docpago = "Bono", docingreso = "Orden",
            critico = 0, id = "A", pendientes = 0, exclusiones = "", contenido = 0, resiguales = 0, eliminacion = 0,
            separados = 0, externo = 0, finicio = "05.03.2026",
            bdweb = "db.invalid;webbd;usuario;clave-vieja", ftpweb = "ftp.invalid;sub;usuarioftp;clave-ftp",
            frecuencias = "0001508:300000000000",
        });
        await InsertAsync("elementosdefL", new { numero = 32, nombre = "Cédula", obligatorio = 1 });
        await InsertAsync("elementosdefL", new { numero = 26, nombre = "Nombre", obligatorio = 1 });
        await InsertAsync("elementosdefL", new { numero = 41, tipo = "P", nombre = "Teléfono", posicion = 1, activo = 1, obligatorio = 0 });
        await InsertAsync("elementosdefL", new { numero = 42, tipo = "P", nombre = "Correo", posicion = 2, activo = 0, obligatorio = 0 });
        await InsertAsync("elementosdefL", new { numero = 1, nombre = "Procedencia", obligatorio = 0 });
        await InsertAsync("elementosdefL", new { numero = 5, tipo = "O", nombre = "Programa", posicion = 1, activo = 1 });
        await InsertAsync("correlativosL", new { tipo = "D", correlativo = 10, dd = 1, mm = 3, aa = 2026 });

        foreach (var (code, description) in new[] { ("01", "Servidor"), ("02", "Recepción") })
        {
            await InsertAsync("parametroslocL", new
            {
                estacion = code, descripcion = description, red = 1, puerto2 = "", historico = 0, @virtual = "", nombre = "",
            });
        }
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();

        foreach (var table in (await TableNamesAsync()).Except(_originalTables))
        {
            await ExecuteAsync($"DROP TABLE [dbo].[{table}]");
        }

        Directory.Delete(_directory, recursive: true);
    }

    [Test]
    public void ShouldEditEveryTab()
    {
        RunOnUiThread(async () =>
        {
            using var form = ActivatorUtilities.CreateInstance<ParametersForm>(_services);
            form.Show();
            var tabs = Find<TabControl>(form, "_tabs");
            var label = Find<Label>(form, "_messageLabel");
            await WaitUntilAsync(() => tabs.Enabled);

            async Task SaveAsync(string button, string message)
            {
                Find<Button>(form, button).PerformClick();
                await WaitUntilAsync(() => tabs.Enabled && label.Text == message);
            }

            Find<ComboBox>(form, "_numberingOrder").SelectedIndex = 2;
            Capture(form, "Parametrizacion-general");
            await SaveAsync("_saveNumberingButton", "Numeración guardada.");
            await SaveAsync("_saveValidityButton", "Fechas guardadas.");

            tabs.SelectedIndex = 1;
            Capture(form, "Parametrizacion-especificaciones");
            Find<CheckBox>(form, "_pab").Checked = true;
            Find<TextBox>(form, "_markHigh").Text = ">";
            await SaveAsync("_saveOptionsButton", "Especificaciones guardadas.");

            tabs.SelectedIndex = 2;
            Find<ComboBox>(form, "_integration").SelectedIndex = 2;
            Capture(form, "Parametrizacion-web");
            await SaveAsync("_saveWebButton", "Conexión web guardada.");

            tabs.SelectedIndex = 4;
            var patient = Find<DataGridView>(form, "_patientGrid");
            patient.CurrentCell = patient.Rows[3].Cells[0];
            Find<Button>(form, "_patientUpButton").PerformClick();
            Assert.That(patient.Rows[2].Cells[0].Value, Is.EqualTo("Correo"));
            // No pasa sobre los datos fijos.
            Find<Button>(form, "_patientUpButton").PerformClick();
            Assert.That(patient.Rows[2].Cells[0].Value, Is.EqualTo("Correo"));
            Capture(form, "Parametrizacion-paciente");
            await SaveAsync("_patientSaveButton", "Datos del paciente guardados.");

            tabs.SelectedIndex = 5;
            Find<DataGridView>(form, "_orderGrid").Rows[1].Cells[3].Value = true;
            Capture(form, "Parametrizacion-orden");
            await SaveAsync("_orderSaveButton", "Datos de la orden guardados.");

            tabs.SelectedIndex = 6;
            var counter = Find<NumericUpDown>(form, "_counterNumber");
            Assert.That(counter.Value, Is.EqualTo(10));
            counter.Value = 25;
            Capture(form, "Parametrizacion-correlativos");
            form.Answer = false;
            Find<Button>(form, "_saveCounterButton").PerformClick();
            Assert.That(await ScalarAsync<long>("SELECT CAST(correlativo AS bigint) FROM correlativosL"), Is.EqualTo(10));
            form.Answer = true;
            await SaveAsync("_saveCounterButton", "Correlativo cambiado.");

            // Otra estación mueve el número: se avisa y se muestra el actual.
            await ExecuteAsync("UPDATE correlativosL SET correlativo = 40");
            counter.Value = 30;
            Find<Button>(form, "_saveCounterButton").PerformClick();
            await WaitUntilAsync(() => tabs.Enabled && label.Text.StartsWith("El correlativo cambió", StringComparison.Ordinal));
            Assert.That(counter.Value, Is.EqualTo(40));

            tabs.SelectedIndex = 7;
            var stations = Find<DataGridView>(form, "_stationsGrid");
            var delete = Find<Button>(form, "_deleteStationButton");
            Assert.That(delete.Enabled, Is.False, "El servidor no se elimina.");
            stations.CurrentCell = stations.Rows[1].Cells[0];
            Find<TextBox>(form, "_descriptionTextBox").Text = "Toma de muestras";
            await SaveAsync("_renameStationButton", "Descripción guardada.");
            Find<TextBox>(form, "_port").Text = "COM3";
            await SaveAsync("_saveStationButton", "Configuración de la estación guardada.");
            Capture(form, "Parametrizacion-estaciones");
            await SaveAsync("_deleteStationButton", "Estación eliminada.");
            Assert.That(stations.Rows, Has.Count.EqualTo(1));
            form.Close();
        });

        Assert.That(
            Scalar("SELECT CONCAT(orden, '|', finicio, '|', iniciales, '|', integracion, '|', docpago) FROM parametrosgloL"),
            Is.EqualTo("mensual|05.03.2026|4|11|Bono"));
        Assert.That(Scalar("SELECT CONCAT(posicion, '') FROM elementosdefL WHERE numero = 42"), Is.EqualTo("1"));
        Assert.That(Scalar("SELECT CONCAT(resultados, '') FROM elementosdefL WHERE numero = 5"), Is.EqualTo("1"));
        Assert.That(Scalar("SELECT CONCAT(correlativo, '') FROM correlativosL"), Is.EqualTo("40"));
    }

    [Test]
    public void ShouldNeverShowPasswordsAndWarnBeforeErasingThem()
    {
        _store.SaveCredential("Ftp:web", new ProtectedCredential("usuarioftp", "clave-protegida"));

        RunOnUiThread(async () =>
        {
            using var form = ActivatorUtilities.CreateInstance<ParametersForm>(_services);
            form.Show();
            var tabs = Find<TabControl>(form, "_tabs");
            var label = Find<Label>(form, "_messageLabel");
            await WaitUntilAsync(() => tabs.Enabled);
            tabs.SelectedIndex = 3;
            var grid = Find<DataGridView>(form, "_remoteGrid");
            var save = Find<Button>(form, "_saveRemoteButton");
            var shown = grid.Rows.Cast<DataGridViewRow>()
                .SelectMany(r => r.Cells.Cast<DataGridViewCell>())
                .Select(c => c.Value?.ToString() ?? string.Empty);
            Assert.That(shown, Has.None.Contains("clave-"));
            Assert.That(Find<Label>(form, "_keyHintLabel").Text, Does.Contain("borra la clave"));
            Capture(form, "Parametrizacion-accesos");

            // Guardar solo las frecuencias no toca los accesos ni copia claves al almacén.
            Find<TextBox>(form, "_frequency2").Text = "30";
            save.PerformClick();
            await WaitUntilAsync(() => tabs.Enabled && label.Text == "Accesos remotos guardados.");
            Assert.That(_store.ReadCredential("WebDb:web"), Is.Null);
            Assert.That(form.Questions, Is.Empty);

            // Vaciar servidor y usuario pide confirmación antes de borrar la clave.
            var ftp = grid.Rows[3];
            ftp.Cells[1].Value = string.Empty;
            ftp.Cells[3].Value = string.Empty;
            form.Answer = false;
            save.PerformClick();
            Assert.That(form.Questions.Single(), Does.Contain("FTP principal"));
            Assert.That(_store.ReadCredential("Ftp:web"), Is.Not.Null);

            label.Text = string.Empty;
            form.Answer = true;
            save.PerformClick();
            await WaitUntilAsync(() => tabs.Enabled && label.Text == "Accesos remotos guardados.");
            Assert.That(_store.ReadCredential("Ftp:web"), Is.Null);
            form.Close();
        });

        Assert.That(
            Scalar("SELECT CONCAT(bdweb, '#', ftpweb, '#', frecuencias) FROM parametrosgloL"),
            Is.EqualTo("db.invalid;webbd;usuario;clave-vieja#;sub;;#0001508:300003000000"));
    }

    [Test]
    public async Task ShouldCreatePeriodsAndDeleteUnusedImages()
    {
        using var bitmap = new Bitmap(60, 40);

        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.Clear(Color.SteelBlue);
        }

        using var png = new MemoryStream();
        bitmap.Save(png, ImageFormat.Png);

        await using (var connection = new SqlConnection(ConnectionString))
        {
            await connection.ExecuteAsync(
                "INSERT INTO imagenesL (id, tipo, descripcion, imagen) VALUES (1, N'formato', N'Logo ficticio', @content), (2, N'usuario', N'Vacía', NULL)",
                new { content = png.ToArray() });
        }

        await InsertAsync("elementosinfL", new { conjunto = 4, ubicacion = "#1" });

        RunOnUiThread(async () =>
        {
            using var images = ActivatorUtilities.CreateInstance<ImagesDialog>(_services);
            images.Show();
            var grid = Find<DataGridView>(images, "_grid");
            var usage = Find<Label>(images, "_usageLabel");
            var delete = Find<Button>(images, "_deleteButton");
            await WaitUntilAsync(() => grid.Enabled && usage.Text.Contains("En uso"));
            Assert.That(delete.Enabled, Is.False);
            Assert.That(Find<PictureBox>(images, "_preview").Image, Is.Not.Null);
            Capture(images, "ImagenesDialog");

            grid.CurrentCell = grid.Rows[1].Cells[0];
            await WaitUntilAsync(() => delete.Enabled);
            Assert.That(usage.Text, Does.Contain("Sin vista previa"));
            delete.PerformClick();
            await WaitUntilAsync(() => Find<Label>(images, "_messageLabel").Text == "Imagen eliminada.");
            Assert.That(grid.Rows, Has.Count.EqualTo(1));
            images.Close();

            using var periods = ActivatorUtilities.CreateInstance<PeriodsDialog>(_services);
            periods.Show();
            var create = Find<Button>(periods, "_acceptButton");
            var list = Find<ListBox>(periods, "_periodList");
            var label = Find<Label>(periods, "_messageLabel");
            await WaitUntilAsync(() => create.Enabled);
            var count = list.Items.Count;
            create.PerformClick();
            await WaitUntilAsync(() => create.Enabled && label.Text.EndsWith("creado.", StringComparison.Ordinal));
            Assert.That(list.Items, Has.Count.EqualTo(count + 1));
            Capture(periods, "PeriodosDialog");
            periods.Close();
        });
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

    private static async Task<HashSet<string>> TableNamesAsync()
    {
        await using var connection = new SqlConnection(ConnectionString);
        return [.. await connection.QueryAsync<string>("SELECT name FROM sys.tables")];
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

    /// <summary>Responde las confirmaciones sin mostrar el mensaje.</summary>
    private sealed class ParametersForm(
        IParametrizacionSistemaService parameters, IFormFactory forms, ILogger<ParametrizacionSistemaForm> logger)
        : ParametrizacionSistemaForm(parameters, forms, logger)
    {
        public List<string> Questions { get; } = [];

        [System.ComponentModel.DesignerSerializationVisibility(
            System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool Answer { get; set; } = true;

        protected override bool Confirm(string title, string message)
        {
            Questions.Add(message);
            return Answer;
        }
    }

    private sealed class ImagesDialog(IParametrizacionSistemaService parameters, ILogger<ImagenesDialog> logger)
        : ImagenesDialog(parameters, logger)
    {
        protected override bool Confirm(string title, string message) => true;
    }

    private sealed class PeriodsDialog(IParametrizacionSistemaService parameters, ILogger<PeriodosDialog> logger)
        : PeriodosDialog(parameters, logger)
    {
        protected override bool Confirm(string title, string message) => true;
    }
}
