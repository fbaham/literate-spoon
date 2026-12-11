using System.Drawing.Imaging;
using AliquaLab.Application;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Domain.Entities;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Presentation;
using AliquaLab.Presentation.Features.Equipos;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Configuración de equipos en un hilo STA contra la base efímera; no abre ningún puerto. Con la variable de entorno
/// <c>ALIQUALAB_CAPTURE_DIR</c> guarda imágenes de la ventana.
/// </summary>
[TestFixture]
public class EquipoConfigUiTests : LabDatabaseFixture
{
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

        var user = new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", NivelAdministrador = 2 };
        _services.GetRequiredService<CurrentSession>().Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));

        await InsertAsync("analizadoresL", new { nombre = "Analizador Ficticio", sigla = "AF" });
        await InsertAsync(
            "examenesdefL",
            new
            {
                codigo = "HEMO", compacto = "Hemograma", categoria = "T1", comunicable = 1, tipo = "E",
                estadistica = "", restringidosel = 0, restringidores = 0, restringidoimp = 0, restringidoest = 0,
                restringidoweb = 0, rango = "", integral = 0, seleccion = "",
            });
        await InsertAsync("instanciasdefL", new
        {
            instancia = 2, estacion = "00", analizador = "Analizador Ficticio", numero = 1, digitos = 6, registro = 0,
            carga = 1, protocolo = 1, puerto = 1, parametros = "9600,n,8,1", ubicacion = "", posicion = "1;6",
            control1 = "", control2 = "", control3 = "", adicional = "", perfil = "",
        });
        // El examen "VIEJO" ya no existe: la grilla debe conservarlo.
        await InsertAsync(
            "instanciasdetL", new { instancia = 2, linea = 1, parametro = "WBC", examen = "VIEJO", habilitado = 1 });
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();
    }

    [Test]
    public void ShouldEditAnExistingDefinitionAndAddLines()
    {
        RunOnUiThread(async () =>
        {
            using var form = ActivatorUtilities.CreateInstance<EquiposForm>(_services);
            form.Show();
            var save = Find<Button>(form, "_saveButton");
            var message = Find<Label>(form, "_messageLabel");
            var parameters = Find<DataGridView>(form, "_parameterGrid");
            await WaitUntilAsync(() => save.Enabled && parameters.Rows.Count == 1);

            Find<ComboBox>(form, "_type").SelectedIndex = 3;
            Find<NumericUpDown>(form, "_port").Value = 5100;
            Find<TextBox>(form, "_address").Text = "192.0.2.10";
            Find<Button>(form, "_addLineButton").PerformClick();
            parameters.Rows[1].Cells["_examColumn"].Value = "HEMO";
            Capture(form, "Equipos-definicion");
            save.PerformClick();
            await WaitUntilAsync(() => save.Enabled && message.Text == "Definición guardada.");
            form.Close();
        });

        Assert.That(Value("SELECT CONCAT(conexion, '/', ubicacion) FROM instanciasdefL"), Is.EqualTo("45100/192.0.2.10"));
        Assert.That(
            Value("SELECT STRING_AGG(CONCAT(linea, ':', examen, ':', categoria), ',') FROM instanciasdetL"),
            Is.EqualTo("1:VIEJO:,2:HEMO:T1").Or.EqualTo("2:HEMO:T1,1:VIEJO:"));
    }

    [Test]
    public void ShouldCreateAnInstanceWithCopiedLinesAndAnEquivalence()
    {
        RunOnUiThread(async () =>
        {
            using var form = ActivatorUtilities.CreateInstance<EquiposForm>(_services);
            form.Show();
            var save = Find<Button>(form, "_saveButton");
            var message = Find<Label>(form, "_messageLabel");
            var instances = Find<DataGridView>(form, "_instanceGrid");
            await WaitUntilAsync(() => save.Enabled && Find<DataGridView>(form, "_parameterGrid").Rows.Count == 1);

            Find<Button>(form, "_copyButton").PerformClick();
            Find<Button>(form, "_newButton").PerformClick();
            Find<ComboBox>(form, "_analyzer").SelectedIndex = 0;
            Find<Button>(form, "_pasteButton").PerformClick();
            save.PerformClick();
            await WaitUntilAsync(() => save.Enabled && instances.Rows.Count == 2);

            var tabs = Find<TabControl>(form, "_tabs");
            tabs.SelectedIndex = 1;
            Find<TextBox>(form, "_codeBox").Text = "POS";
            Find<TextBox>(form, "_receivedBox").Text = "+";
            Find<TextBox>(form, "_meaningBox").Text = "Positivo";
            Find<Button>(form, "_saveEquivalenceButton").PerformClick();
            await WaitUntilAsync(() => save.Enabled && message.Text == "Equivalencia guardada.");
            Capture(form, "Equipos-equivalencias");
            form.Close();
        });

        Assert.That(Value("SELECT CONCAT(instancia, ':', examen) FROM instanciasdetL WHERE instancia = 3"), Is.EqualTo("3:VIEJO"));
        Assert.That(Value("SELECT CONCAT(codigo, linea, interpretacion) FROM equivalenciasL"), Is.EqualTo("POS1Positivo"));
    }

    private static string? Value(string sql)
    {
        return ScalarAsync<string>(sql).Result;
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
    private sealed class EquiposForm(IEquipoConfigService service, ILogger<ConexionEquiposForm> logger)
        : ConexionEquiposForm(service, logger)
    {
        protected override bool Confirm(string title, string message)
        {
            return true;
        }
    }
}
