using System.Drawing.Imaging;
using AliquaLab.Application;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Domain.Entities;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Infrastructure.Integrations.Devices;
using AliquaLab.Presentation;
using AliquaLab.Presentation.Features.Equipos;
using AliquaLab.Tests.Features.Equipos;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>Registro de comunicaciones en un hilo STA con un canal falso; no abre ningún puerto.</summary>
[TestFixture]
public class EquipoCommunicationUiTests : LabDatabaseFixture
{
    private ServiceProvider _services = null!;
    private FakeChannel _channel = null!;
    private string _queue = null!;

    [SetUp]
    public async Task BuildApplicationAsync()
    {
        _channel = new FakeChannel();
        _queue = Directory.CreateTempSubdirectory("aliqualab-cola-").FullName;
        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Services.AddLogging();
        builder.AddApplication();
        builder.AddInfrastructure();
        builder.AddPresentation();

        var connectionString = ConnectionString;
        builder.Services.PostConfigure<DatabaseOptions>(options => options.ConnectionString = connectionString);
        builder.Services.AddSingleton<IEquipoChannelProvider>(new FakeProvider(_channel));
        builder.Services.AddSingleton<IEquipoInbox>(new FileEquipoInbox(_queue, NullLogger<FileEquipoInbox>.Instance));
        _services = builder.Services.BuildServiceProvider(validateScopes: true);

        var user = new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", NivelAdministrador = 2 };
        _services.GetRequiredService<CurrentSession>().Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));

        await EquipoCommunicationSeed.InsertAsync(InsertAsync);
        await InsertAsync("peticionesL202612", new
        {
            unico = 7, linea = 1, examen = "HEMO", estado = "Ingresado", lineas = 1,
            resultado1 = "1|N|HEMO           ||ref|",
        });
        await InsertAsync("instanciaslogL202612", new
        {
            fecha = "20261211100000", linea = 1, instancia = 2, secuencia = 1,
            registro = EquipoCommunicationParserTests.Bf("000123", "OBX|1|NM|1^V_WBC||5.2|u\r"),
        });
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();
        _channel.Dispose();
        Directory.Delete(_queue, recursive: true);
    }

    [Test]
    public void ShouldLoadSelectedRowsAndKeepReceivingAfterTheWindowCloses()
    {
        RunOnUiThread(async () =>
        {
            var form = ActivatorUtilities.CreateInstance<AutoConfirmForm>(_services);
            form.Show();
            var search = Find<Button>(form, "_searchButton");
            var load = Find<Button>(form, "_loadButton");
            var message = Find<Label>(form, "_messageLabel");
            var log = Find<DataGridView>(form, "_logGrid");
            var results = Find<DataGridView>(form, "_resultGrid");
            await WaitUntilAsync(() => search.Enabled);
            Assert.That(_channel.Opened, Is.Zero);

            Find<DateTimePicker>(form, "_datePicker").Value = new DateTime(2026, 12, 11);
            search.PerformClick();
            await WaitUntilAsync(() => search.Enabled && log.Rows.Count == 1);
            Assert.That(load.Enabled, Is.False);

            Find<CheckBox>(form, "_allCheck").Checked = true;
            Find<Button>(form, "_previewButton").PerformClick();
            await WaitUntilAsync(() => load.Enabled && results.Rows.Count == 1);
            Capture(form, "Equipos-comunicacion");
            load.PerformClick();
            await WaitUntilAsync(() => search.Enabled && message.Text.StartsWith("1 resultados", StringComparison.Ordinal));

            var start = Find<Button>(form, "_startButton");
            start.PerformClick();
            await WaitUntilAsync(() => search.Enabled && !start.Enabled);
            form.Close();
            form.Dispose();
        });

        Assert.That(_channel.IsOpen, Is.True);
        Assert.That(
            ScalarAsync<string>("SELECT resultado1 FROM peticionesL202612").Result,
            Is.EqualTo("1|N|HEMO           |5.2|ref|"));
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

    private sealed class AutoConfirmForm(
        IEquipoCommunicationService service, ClinicalCalendar calendar, TimeProvider time,
        ILogger<ComunicacionEquiposForm> logger)
        : ComunicacionEquiposForm(service, calendar, time, logger)
    {
        protected override bool Confirm(string title, string message)
        {
            return true;
        }
    }
}
