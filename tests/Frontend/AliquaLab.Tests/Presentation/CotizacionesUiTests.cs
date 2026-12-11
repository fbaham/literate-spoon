using System.Drawing.Imaging;
using AliquaLab.Application;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Pacientes.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Presentation;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Features.Cotizaciones;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Ventana de cotizaciones en un hilo STA contra la base efímera, con datos sintéticos y sin abrir el visor. Con la
/// variable de entorno <c>ALIQUALAB_CAPTURE_DIR</c> guarda una imagen de cada pestaña.
/// </summary>
[TestFixture]
public class CotizacionesUiTests : LabDatabaseFixture
{
    private ServiceProvider _services = null!;
    private FakeViewer _viewer = null!;

    [SetUp]
    public async Task BuildApplicationAsync()
    {
        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Services.AddLogging();
        builder.AddApplication();
        builder.AddInfrastructure();
        builder.AddPresentation();
        _viewer = new FakeViewer();
        builder.Services.AddSingleton<IDocumentViewer>(_viewer);

        var connectionString = ConnectionString;
        builder.Services.PostConfigure<DatabaseOptions>(options => options.ConnectionString = connectionString);
        _services = builder.Services.BuildServiceProvider(validateScopes: true);
        SignIn(Permission.CotizacionesIngreso, Permission.CotizacionesEliminacion);

        await InsertAsync("pacientesL", new
        {
            id = "500", nombre = "Paciente Ficticio", cedula = "11.111.111-1", pasaporte = "", fingreso = "", propio = "",
        });
        await InsertAsync("listasL", new
        {
            numero = 1, nombre = "Arancel Ficticio", dependencia = 0, primario = "", secundario = "", decenas = 0,
        });
        await InsertAsync("examenesdefL", new
        {
            codigo = "EX1",
            nombre = "Examen Ficticio Uno",
            compacto = "Uno",
            generico = "G1",
            tipo = "P",
            valorizado = 1,
            habilitado = 1,
            estadistica = string.Empty,
            restringidosel = 0,
            restringidores = 0,
            restringidoimp = 0,
            restringidoest = 0,
            restringidoweb = 0,
            rango = string.Empty,
            integral = 0,
            seleccion = string.Empty,
        });
        await InsertAsync("examenescosL", new { codigo = "EX1", lista = 1, valor = 1500L });
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();
    }

    [Test]
    public async Task ShouldCreateShowAndAnnulAQuote()
    {
        RunOnUiThread(async () =>
        {
            var form = new UnattendedCotizacionesForm(
                _services.GetRequiredService<ICotizacionService>(),
                _viewer,
                _services.GetRequiredService<IAuthorizationService>(),
                _services.GetRequiredService<IFormFactory>(),
                _services.GetRequiredService<TimeProvider>(),
                _services.GetRequiredService<ClinicalCalendar>(),
                _services.GetRequiredService<ILogger<CotizacionesForm>>());
            form.Show();
            var add = Find<Button>(form, "_addButton");
            var save = Find<Button>(form, "_saveButton");
            var message = Find<Label>(form, "_messageLabel");
            var lines = Find<DataGridView>(form, "_linesGrid");
            await WaitUntilAsync(() => add.Enabled);
            Assert.That(save.Enabled, Is.False);

            Find<Button>(form, "_patientButton").PerformClick();
            Find<ComboBox>(form, "_listCombo").SelectedIndex = 1;
            Find<ComboBox>(form, "_examCombo").SelectedIndex = 0;
            add.PerformClick();
            await WaitUntilAsync(() => save.Enabled && lines.Rows.Count == 1);
            Assert.That(Find<Label>(form, "_totalLabel").Text, Is.EqualTo("Total: $ 1.500"));
            Capture(form, "CotizacionesNuevo");

            save.PerformClick();
            await WaitUntilAsync(() => _viewer.Opened is not null && add.Enabled);
            Assert.That(message.Text, Is.EqualTo("Presupuesto N° 1 grabado."));
            Assert.That(lines.Rows, Is.Empty);

            if (Environment.GetEnvironmentVariable("ALIQUALAB_CAPTURE_DIR") is { Length: > 0 } captures)
            {
                File.Copy(_viewer.Opened!, Path.Combine(captures, "presupuesto.pdf"), overwrite: true);
            }

            Find<TabControl>(form, "_tabs").SelectedIndex = 1;
            var quotes = Find<DataGridView>(form, "_quotesGrid");
            var annul = Find<Button>(form, "_annulButton");
            await WaitUntilAsync(() => quotes.Rows.Count == 1 && annul.Enabled);
            Capture(form, "CotizacionesEmitidos");
            annul.PerformClick();
            await WaitUntilAsync(() => message.Text == "Presupuesto N° 1 anulado.");
            Assert.That(quotes.Rows[0].Cells[5].Value, Is.EqualTo("Anulado"));
            Assert.That(annul.Enabled, Is.False);
            form.Close();
        });

        Assert.That(await ScalarAsync<string>("SELECT estado FROM presupuestosL"), Is.EqualTo("Anulado"));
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

    private void SignIn(params Permission[] permissions)
    {
        var profile = new string('0', 100).ToCharArray();

        foreach (var permission in permissions)
        {
            profile[(int)permission - 1] = '1';
        }

        var user = new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", Perfil = new string(profile) };
        _services.GetRequiredService<CurrentSession>().Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }

    private sealed class FakeViewer : IDocumentViewer
    {
        public string? Opened { get; private set; }

        public void Open(string path) => Opened = path;
    }

    private sealed class UnattendedCotizacionesForm(
        ICotizacionService quotes,
        IDocumentViewer viewer,
        IAuthorizationService authorization,
        IFormFactory forms,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        ILogger<CotizacionesForm> logger)
        : CotizacionesForm(quotes, viewer, authorization, forms, timeProvider, calendar, logger)
    {
        protected override PacienteListItemDto? SelectPatient() => new()
        {
            Id = "500",
            Cedula = "11.111.111-1",
            Pasaporte = "",
            Nombre = "Paciente Ficticio",
            Sexo = "",
            FechaNacimiento = "",
        };

        protected override bool ConfirmViewPdf(long number) => true;

        protected override bool ConfirmAnnul(long number) => true;
    }
}
