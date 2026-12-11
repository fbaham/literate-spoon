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
using AliquaLab.Presentation.Features.Prestaciones;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Ventana de valorización en un hilo STA contra la base efímera, con datos sintéticos. Con la variable de entorno
/// <c>ALIQUALAB_CAPTURE_DIR</c> guarda una imagen de cada pestaña.
/// </summary>
[TestFixture]
public class ValorizacionUiTests : LabDatabaseFixture
{
    private ServiceProvider _services = null!;
    private FakeFileDialogs _fileDialogs = null!;
    private string _folder = null!;

    [SetUp]
    public async Task BuildApplicationAsync()
    {
        _folder = Directory.CreateTempSubdirectory("aliqualab-precios-").FullName;
        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Services.AddLogging();
        builder.AddApplication();
        builder.AddInfrastructure();
        builder.AddPresentation();
        _fileDialogs = new FakeFileDialogs { Folder = _folder };
        builder.Services.AddSingleton<IFileDialogService>(_fileDialogs);

        var connectionString = ConnectionString;
        builder.Services.PostConfigure<DatabaseOptions>(options => options.ConnectionString = connectionString);
        _services = builder.Services.BuildServiceProvider(validateScopes: true);
        SignIn(Permission.PrestacionesValorizacion);

        await InsertAsync("listasL", new
        {
            numero = 1, nombre = "Arancel Ficticio", dependencia = 0, primario = "", secundario = "", decenas = 0,
        });
        await InsertAsync("listasL", new
        {
            numero = 2, nombre = "Convenio Ficticio", dependencia = 1, primario = "80", secundario = "", decenas = 1,
        });
        await InsertExamAsync("EX1", "Examen Ficticio Uno", "G1");
        await InsertExamAsync("EX2", "Examen Ficticio Dos", "G2");
        await InsertAsync("examenescosL", new { codigo = "EX1", lista = 1, valor = 1000L });
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();
        Directory.Delete(_folder, recursive: true);
    }

    [Test]
    public async Task ShouldEditCalculateExportAndImportPrices()
    {
        RunOnUiThread(async () =>
        {
            var form = new UnattendedValorizacionForm(
                _services.GetRequiredService<IValorizacionService>(),
                _services.GetRequiredService<ISpreadsheetService>(),
                _fileDialogs,
                _services.GetRequiredService<ILogger<ValorizacionForm>>());
            form.Show();
            var prices = Find<DataGridView>(form, "_pricesGrid");
            var edit = Find<Button>(form, "_editPricesButton");
            var message = Find<Label>(form, "_messageLabel");
            await WaitUntilAsync(() => edit.Enabled && prices.Rows.Count == 2);

            // Ordenados por nombre: "Dos" antes que "Uno".
            Assert.That(prices.Rows[1].Cells[3].Value, Is.EqualTo("1000"));
            Assert.That(prices.Columns[3].ReadOnly, Is.True);

            edit.PerformClick();
            prices.Rows[0].Cells[3].Value = "2505";
            Find<Button>(form, "_savePricesButton").PerformClick();
            await WaitUntilAsync(() => message.Text == "Precios guardados: 1." && edit.Enabled);
            Capture(form, "ValorizacionPrecios");

            var tabs = Find<TabControl>(form, "_tabs");
            tabs.SelectedIndex = 1;
            var lists = Find<DataGridView>(form, "_listsGrid");
            lists.Rows[1].Selected = true;
            var calculate = Find<Button>(form, "_calculateButton");
            await WaitUntilAsync(() => calculate.Enabled);
            Capture(form, "ValorizacionListas");
            calculate.PerformClick();
            await WaitUntilAsync(() => message.Text.StartsWith("Precios calculados: 2.", StringComparison.Ordinal));

            tabs.SelectedIndex = 3;
            Find<ComboBox>(form, "_firstExam").SelectedIndex = 0;
            Find<ComboBox>(form, "_secondExam").SelectedIndex = 1;
            Find<TextBox>(form, "_initialValue").Text = "500";
            Find<TextBox>(form, "_finalValue").Text = "300";
            Find<Button>(form, "_saveDiscountButton").PerformClick();
            await WaitUntilAsync(() => message.Text == "Descuento guardado.");
            Assert.That(Find<DataGridView>(form, "_discountsGrid").Rows, Has.Count.EqualTo(1));
            Capture(form, "ValorizacionDescuentos");

            tabs.SelectedIndex = 0;
            Find<Button>(form, "_exportButton").PerformClick();
            await WaitUntilAsync(() => message.Text.StartsWith("Listado generado", StringComparison.Ordinal));

            // Lo exportado se puede volver a importar: precio de la lista 1 (columna 4) por código interno.
            await ExecuteAsync("UPDATE examenescosL SET valor = 1 WHERE lista = 1");
            _fileDialogs.File = Path.Combine(_folder, ValorizacionForm.ExportFileName);
            Find<ComboBox>(form, "_importList").SelectedIndex = 0;
            Find<ComboBox>(form, "_importMatch").SelectedIndex = 1;
            Find<NumericUpDown>(form, "_priceColumn").Value = 4;
            Find<Button>(form, "_importButton").PerformClick();
            await WaitUntilAsync(() => message.Text.StartsWith("Importación terminada", StringComparison.Ordinal));
            Assert.That(message.Text, Does.Contain("Precios grabados: 2."));
            Assert.That(form.RejectedRows, Is.Null);
            form.Close();
        });

        Assert.That(
            await ScalarAsync<string>(
                """
                SELECT STRING_AGG(CONCAT(codigo, '/', lista, '=', valor), ';') WITHIN GROUP (ORDER BY codigo, lista)
                FROM examenescosL
                """),
            Is.EqualTo("EX1/1=1000;EX1/2=800;EX2/1=2505;EX2/2=2000"));
    }

    private static Task InsertExamAsync(string code, string name, string generic)
    {
        return InsertAsync("examenesdefL", new
        {
            codigo = code,
            nombre = name,
            compacto = name,
            generico = generic,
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

    private sealed class FakeFileDialogs : IFileDialogService
    {
        public string? File { get; set; }

        public string? Folder { get; set; }

        public string? OpenFile(IWin32Window? owner, FileTypeFilter filter, string? initialDirectory = null) => File;

        public string? SelectFolder(IWin32Window? owner, string? initialDirectory = null) => Folder;
    }

    /// <summary>Responde sin cuadros de mensaje a las confirmaciones.</summary>
    private sealed class UnattendedValorizacionForm(
        IValorizacionService pricing,
        ISpreadsheetService spreadsheets,
        IFileDialogService fileDialogs,
        ILogger<ValorizacionForm> logger)
        : ValorizacionForm(pricing, spreadsheets, fileDialogs, logger)
    {
        public string? RejectedRows { get; private set; }

        protected override bool Confirm(string title, string message) => true;

        protected override void ShowRejectedRows(string detail) => RejectedRows = detail;
    }
}
