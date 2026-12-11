using System.Drawing.Imaging;
using AliquaLab.Application;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Domain.Entities;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Presentation;
using AliquaLab.Presentation.Features.Soporte;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Soporte en un hilo STA contra la base efímera. El archivo protegido es temporal y la conexión activa es la del
/// contenedor de la prueba. Con <c>ALIQUALAB_CAPTURE_DIR</c> guarda una imagen de cada ventana.
/// </summary>
[TestFixture]
public class SoporteUiTests : LabDatabaseFixture
{
    private string _directory = null!;
    private string _file = null!;
    private ServiceProvider _services = null!;

    [SetUp]
    public void BuildApplication()
    {
        _directory = Path.Combine(Path.GetTempPath(), "aliqualab-soporte-ui-" + Guid.NewGuid().ToString("N"));
        _file = Path.Combine(_directory, "connection.dat");
        var store = new ProtectedSettingsStore(_file);

        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Services.AddLogging();
        builder.AddApplication();
        builder.AddInfrastructure();
        builder.AddPresentation();
        // Nada de esta prueba toca el archivo protegido de la máquina.
        builder.Services.RemoveAll<IProtectedSettingsStore>();
        builder.Services.AddSingleton<IProtectedSettingsStore>(store);
        builder.Services.RemoveAll<IConnectionSettingsStore>();
        builder.Services.AddSingleton<IConnectionSettingsStore>(services => new ConnectionSettingsStore(
            store,
            services.GetRequiredService<IOptions<DatabaseOptions>>(),
            false,
            NullLogger<ConnectionSettingsStore>.Instance));

        var connectionString = ConnectionString;
        builder.Services.PostConfigure<DatabaseOptions>(options => options.ConnectionString = connectionString);
        _services = builder.Services.BuildServiceProvider(validateScopes: true);

        var user = new Usuario { Codigo = "ADM", Nombre = "Administrador Prueba", NivelAdministrador = 1 };
        _services.GetRequiredService<CurrentSession>().Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();

        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Test]
    public void ShouldShowTheDiagnosis()
    {
        var password = new SqlConnectionStringBuilder(ConnectionString).Password;

        RunOnUiThread(async () =>
        {
            using var form = ActivatorUtilities.CreateInstance<SoporteForm>(_services);
            form.Show();
            var grid = Find<DataGridView>(form, "_tablesGrid");
            await WaitUntilAsync(() => grid.Rows.Count > 0 && Find<Button>(form, "_refreshButton").Enabled);

            var summary = Find<TextBox>(form, "_summaryText").Text;
            Assert.Multiple(() =>
            {
                Assert.That(summary, Does.Contain("labocenter"));
                Assert.That(summary, Does.Contain("Servidor SQL"));
                Assert.That(summary, Does.Not.Contain(password), "La clave no debe mostrarse.");
                Assert.That(grid.Rows.Count, Is.GreaterThan(20));
                Assert.That(grid.Rows[0].Cells[0].Value, Is.EqualTo("parametrosgloL"));
                Assert.That(grid.Rows[0].Cells[1].Value, Is.EqualTo("Existe"));
            });
            Capture(form, "Soporte-diagnostico");
            form.Close();
        });
    }

    [Test]
    public void ShouldTestAndSaveTheConnectionAfterConfirming()
    {
        var builder = new SqlConnectionStringBuilder(ConnectionString);

        RunOnUiThread(async () =>
        {
            using var dialog = ActivatorUtilities.CreateInstance<ConfirmingDialog>(_services);
            dialog.Show();
            var message = Find<Label>(dialog, "_messageLabel");
            var accept = Find<Button>(dialog, "_acceptButton");
            await WaitUntilAsync(() => accept.Enabled && Find<TextBox>(dialog, "_serverText").Text.Length > 0);

            Assert.That(Find<TextBox>(dialog, "_passwordText").Text, Is.Empty, "La clave no se precarga.");
            Assert.That(Find<TextBox>(dialog, "_passwordText").UseSystemPasswordChar, Is.True);
            Find<CheckBox>(dialog, "_trustCheck").Checked = true;
            Find<TextBox>(dialog, "_passwordText").Text = "clave-incorrecta-inventada";
            Find<Button>(dialog, "_testButton").PerformClick();
            await WaitUntilAsync(() => accept.Enabled && message.Text.Length > 0);
            Assert.That(message.Text, Is.EqualTo("El servidor rechazó el usuario o la clave."));

            Find<TextBox>(dialog, "_passwordText").Text = builder.Password;
            Find<Button>(dialog, "_testButton").PerformClick();
            await WaitUntilAsync(() => accept.Enabled && message.Text.StartsWith("Conexión correcta", StringComparison.Ordinal));
            Capture(dialog, "Soporte-conexion");

            Assert.That(File.Exists(_file), Is.False, "Probar no guarda.");
            accept.PerformClick();
            await WaitUntilAsync(() => message.Text.Contains("Reinicie AliquaLab", StringComparison.Ordinal));
            Assert.That(dialog.Questions, Has.Count.EqualTo(1));
            Assert.That(Find<TextBox>(dialog, "_passwordText").Text, Is.Empty);
            Assert.That(message.Text, Does.Not.Contain(builder.Password));
            Assert.That(File.Exists(_file), Is.True);

            Find<Button>(dialog, "_clearButton").PerformClick();
            await WaitUntilAsync(() => message.Text.StartsWith("Conexión guardada eliminada", StringComparison.Ordinal));
            Assert.That(File.Exists(_file), Is.False);
            dialog.Close();
        });
    }

    [Test]
    public void ShouldNotSaveWhenTheUserDeclines()
    {
        RunOnUiThread(async () =>
        {
            using var dialog = ActivatorUtilities.CreateInstance<ConfirmingDialog>(_services);
            dialog.Answer = false;
            dialog.Show();
            var accept = Find<Button>(dialog, "_acceptButton");
            await WaitUntilAsync(() => accept.Enabled && Find<TextBox>(dialog, "_serverText").Text.Length > 0);
            Find<TextBox>(dialog, "_passwordText").Text = new SqlConnectionStringBuilder(ConnectionString).Password;

            accept.PerformClick();
            await WaitUntilAsync(() => dialog.Questions.Count == 1);
            await Task.Delay(200);

            Assert.That(File.Exists(_file), Is.False);
            dialog.Close();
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

    /// <summary>Responde la confirmación sin mostrar el mensaje.</summary>
    private sealed class ConfirmingDialog(ISoporteService service, ILogger<ConnectionSettingsDialog> logger)
        : ConnectionSettingsDialog(service, logger)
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
}
