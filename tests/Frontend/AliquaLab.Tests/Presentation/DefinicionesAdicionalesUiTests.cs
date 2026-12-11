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
using AliquaLab.Presentation.Features.Definiciones;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WinForms = System.Windows.Forms;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Ventanas de definiciones adicionales, constituyentes, complementarias y de costos en un hilo STA contra la base efímera, con datos sintéticos.
/// Con la variable de entorno <c>ALIQUALAB_CAPTURE_DIR</c> guarda una imagen de cada ventana.
/// </summary>
[TestFixture]
public class DefinicionesAdicionalesUiTests : LabDatabaseFixture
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
        _services.GetRequiredService<ILookupService>().Invalidate();

        foreach (var (number, name, plural, association) in new[]
        {
            (1, "Procedencia", "Procedencias", ""), (2, "Sección", "Secciones", ""),
            (3, "Subsección", "Subsecciones", ""), (4, "Categoría", "Categorías", ""),
            (5, "Programa", "Programas", "Procedencia"), (6, "Previsión", "Previsiones", ""),
            (7, "Médico", "Médicos", ""),
        })
        {
            await InsertAsync("elementosdefL", new { numero = number, tipo = "E", nombre = name, plural, asociados = association });
        }
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();
    }

    [Test]
    public async Task ShouldManageAdditionalElements()
    {
        SignIn(Permission.Elemento5, Permission.Elemento7);
        await InsertAsync("elementos1L", new { codigo = "C1", nombre = "Centro Uno", habilitado = 1 });
        await InsertAsync("elementosdetL", new { numero = 5, codigo = "P1", nombre = "Alfa", habilitado = 1, asociado1 = "VIEJO" });
        await InsertAsync("elementosdetL", new { numero = 5, codigo = "P2", nombre = "Beta", habilitado = 1 });
        await InsertAsync("elementosdetL", new { numero = 7, codigo = "M1", nombre = "Medico Uno", habilitado = 1 });

        RunOnUiThread(async () =>
        {
            using var form = ActivatorUtilities.CreateInstance<AdditionalForm>(_services);
            form.Show();
            var grid = Find<DataGridView>(form, "_grid");
            var label = Find<Label>(form, "_messageLabel");
            var groups = Find<ComboBox>(form, "_groupCombo");
            var edit = Find<Button>(form, "_editButton");
            await WaitUntilAsync(() => edit.Enabled);
            Assert.That(groups.Items.Cast<string>(), Is.EqualTo(new[] { "Programas", "Médicos" }));

            var editing = WhenShown<ElementoAdicionalEditDialog>(async dialog =>
            {
                var accept = Find<Button>(dialog, "_acceptButton");
                await WaitUntilAsync(() => accept.Enabled);
                var list = Find<CheckedListBox>(dialog, "_associatedList");
                Assert.That(list.Items, Has.Count.EqualTo(2));
                list.SetItemChecked(0, true);
                Capture(dialog, "ElementoAdicionalEditDialog");
                accept.PerformClick();
            });
            edit.PerformClick();
            await editing;
            await WaitUntilAsync(() => label.Text == "Registro actualizado.");
            Capture(form, "DefinicionesAdicionalesForm");

            var merge = Find<Button>(form, "_mergeButton");
            grid.Rows[1].Cells[0].Value = true;
            form.Answer = false;
            merge.PerformClick();
            Assert.That(grid.Rows, Has.Count.EqualTo(2));
            form.Answer = true;
            merge.PerformClick();
            await WaitUntilAsync(() => label.Text == "Registros fusionados.");
            Assert.That(grid.Rows, Has.Count.EqualTo(1));

            Find<TextBox>(form, "_pluralTextBox").Text = "Planes";
            Find<Button>(form, "_renameButton").PerformClick();
            await WaitUntilAsync(() => label.Text == "Nombre del elemento guardado.");
            Assert.That(groups.Text, Is.EqualTo("Planes"));

            groups.SelectedIndex = 1;
            await WaitUntilAsync(() => edit.Enabled && (string)grid.Rows[0].Cells[1].Value! == "M1");
            form.Close();
        });

        Assert.That(
            await ScalarAsync<string>("SELECT CONCAT(codigo, '|', asociado1, '|', asociado2) FROM elementosdetL WHERE numero = 5"),
            Is.EqualTo("P1|VIEJO|C1"));
    }

    [Test]
    public async Task ShouldCreateConstituentElements()
    {
        SignIn(Permission.TiposMuestra, Permission.Elemento4);
        await InsertAsync("elementosdetL", new { numero = 17, codigo = "S1", nombre = "Sangre", sigla = "SG" });

        RunOnUiThread(async () =>
        {
            using var form = ActivatorUtilities.CreateInstance<ConstituentForm>(_services);
            form.Show();
            var grid = Find<DataGridView>(form, "_grid");
            var label = Find<Label>(form, "_messageLabel");
            var groups = Find<ComboBox>(form, "_groupCombo");
            var create = Find<Button>(form, "_newButton");
            await WaitUntilAsync(() => create.Enabled && grid.Rows.Count == 1);
            Assert.That(Find<Button>(form, "_renameButton").Enabled, Is.False);
            Capture(form, "ConstituyentesForm");

            groups.SelectedIndex = 1;
            await WaitUntilAsync(() => create.Enabled && grid.Rows.Count == 0);

            var creating = WhenShown<ConstituyenteEditDialog>(async dialog =>
            {
                var accept = Find<Button>(dialog, "_acceptButton");
                await WaitUntilAsync(() => accept.Enabled);
                Find<TextBox>(dialog, "_codeTextBox").Text = "1";
                Find<TextBox>(dialog, "_nameTextBox").Text = "Tubo Rojo";
                Find<NumericUpDown>(dialog, "_labelsNumber").Value = 3;
                Capture(dialog, "ConstituyenteEditDialog");
                accept.PerformClick();
            });
            create.PerformClick();
            await creating;
            await WaitUntilAsync(() => label.Text == "Registro creado.");

            Find<Button>(form, "_examsButton").PerformClick();
            await WaitUntilAsync(() => form.Messages.Count == 1);
            Assert.That(form.Messages[0], Does.Contain("no está asociada"));

            Find<Button>(form, "_deleteButton").PerformClick();
            await WaitUntilAsync(() => label.Text == "Registro eliminado.");
            Assert.That(grid.Rows, Is.Empty);
            form.Close();
        });

        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM elementosdetL WHERE numero = 4"), Is.Zero);
    }

    [Test]
    public async Task ShouldManageComplementaryElements()
    {
        SignIn(Permission.Elemento8);
        await InsertAsync("elementosdefL", new { numero = 8, nombre = "Origen", plural = "Orígenes" });
        await InsertAsync("examenesdefL", new
        {
            codigo = "EX1", nombre = "Examen", compacto = "Ex", habilitado = 1, estadistica = "", restringidosel = 0, restringidores = 0, restringidoimp = 0, restringidoest = 0, restringidoweb = 0, rango = "", integral = 0, seleccion = "",
        });
        await InsertAsync("elementosdetL", new { numero = 8, codigo = "A1", nombre = "Alfa", habilitado = 1 });
        await InsertAsync("elementosdetL", new { numero = 8, codigo = "A2", nombre = "Beta", habilitado = 1 });

        RunOnUiThread(async () =>
        {
            using var form = ActivatorUtilities.CreateInstance<ComplementaryForm>(_services);
            form.Show();
            var grid = Find<DataGridView>(form, "_grid");
            var label = Find<Label>(form, "_messageLabel");
            var edit = Find<Button>(form, "_editButton");
            await WaitUntilAsync(() => edit.Enabled);
            Capture(form, "ComplementariasForm");

            var editing = WhenShown<ElementoEditDialog>(async dialog =>
            {
                var accept = Find<Button>(dialog, "_acceptButton");
                await WaitUntilAsync(() => accept.Enabled);
                Find<TextBox>(dialog, "_compactTextBox").Text = "uno";
                Capture(dialog, "ElementoEditDialog");
                accept.PerformClick();
            });
            edit.PerformClick();
            await editing;
            await WaitUntilAsync(() => label.Text == "Registro actualizado.");

            grid.Rows[1].Cells[0].Value = true;
            Find<Button>(form, "_mergeButton").PerformClick();
            await WaitUntilAsync(() => label.Text == "Registros fusionados.");
            Assert.That(grid.Rows, Has.Count.EqualTo(1));

            var exams = Find<ComboBox>(form, "_examCombo");
            exams.SelectedIndex = 1;
            Find<Button>(form, "_renameButton").PerformClick();
            await WaitUntilAsync(() => label.Text == "Nombre del elemento guardado.");
            Assert.That(exams.Text, Is.EqualTo("Ex"));
            form.Close();
        });

        Assert.That(
            await ScalarAsync<string>("SELECT asociados FROM elementosdefL WHERE numero = 8"), Is.EqualTo("EX1"));
        Assert.That(await ScalarAsync<string>("SELECT compacto FROM elementosdetL WHERE numero = 8"), Is.EqualTo("uno"));
    }

    [Test]
    public async Task ShouldManageCostElements()
    {
        SignIn(Permission.ElementosCostos);
        await InsertAsync("elementosdefL", new { numero = 21, tipo = "C", nombre = "Insumo" });

        RunOnUiThread(async () =>
        {
            using var form = ActivatorUtilities.CreateInstance<CostForm>(_services);
            form.Show();
            var grid = Find<DataGridView>(form, "_grid");
            var label = Find<Label>(form, "_messageLabel");
            var create = Find<Button>(form, "_newButton");
            await WaitUntilAsync(() => create.Enabled);

            var creating = WhenShown<ElementoEditDialog>(async dialog =>
            {
                var accept = Find<Button>(dialog, "_acceptButton");
                await WaitUntilAsync(() => accept.Enabled);
                Find<TextBox>(dialog, "_codeTextBox").Text = "I1";
                Find<TextBox>(dialog, "_nameTextBox").Text = "Jeringa";
                accept.PerformClick();
            });
            create.PerformClick();
            await creating;
            await WaitUntilAsync(() => label.Text == "Registro creado.");
            Capture(form, "CostosForm");

            Find<TextBox>(form, "_elementNameTextBox").Text = "Material";
            Find<Button>(form, "_renameButton").PerformClick();
            await WaitUntilAsync(() => label.Text == "Nombre del elemento guardado.");
            Assert.That(Find<ComboBox>(form, "_groupCombo").Text, Is.EqualTo("Material"));

            Find<Button>(form, "_deleteButton").PerformClick();
            await WaitUntilAsync(() => label.Text == "Registro eliminado.");
            Assert.That(grid.Rows, Is.Empty);
            form.Close();
        });

        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM elementosdetL"), Is.Zero);
    }

    private static Task WhenShown<TDialog>(Func<TDialog, Task> interact)
        where TDialog : Form
    {
        var completion = new TaskCompletionSource();
        var timer = new System.Windows.Forms.Timer { Interval = 50 };
        timer.Tick += async (_, _) =>
        {
            if (WinForms.Application.OpenForms.OfType<TDialog>().FirstOrDefault(f => f.Visible) is not { } dialog)
            {
                return;
            }

            timer.Dispose();

            try
            {
                await interact(dialog);
                completion.SetResult();
            }
            catch (Exception ex)
            {
                completion.SetException(ex);
                dialog.Close();
            }
        };
        timer.Start();

        return completion.Task;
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

        var user = new Usuario { Codigo = "ADM", Nombre = "Administrador Prueba", Perfil = new string(profile) };
        _services.GetRequiredService<CurrentSession>().Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }

    /// <summary>Responde las confirmaciones sin mostrar el mensaje.</summary>
    private sealed class AdditionalForm(
        IDefinicionesAdicionalesService definitions, IFormFactory forms, ILogger<DefinicionesAdicionalesForm> logger)
        : DefinicionesAdicionalesForm(definitions, forms, logger)
    {
        [System.ComponentModel.DesignerSerializationVisibility(
            System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool Answer { get; set; } = true;

        protected override bool Confirm(string title, string message)
        {
            return Answer;
        }
    }

    private sealed class ComplementaryForm(
        IComplementariasService definitions, IFormFactory forms, ILogger<ComplementariasForm> logger)
        : ComplementariasForm(definitions, forms, logger)
    {
        protected override bool Confirm(string title, string message)
        {
            return true;
        }
    }

    private sealed class CostForm(ICostosService definitions, IFormFactory forms, ILogger<CostosForm> logger)
        : CostosForm(definitions, forms, logger)
    {
        protected override bool Confirm(string title, string message)
        {
            return true;
        }
    }

    private sealed class ConstituentForm(
        IConstituyentesService definitions, IFormFactory forms, ILogger<ConstituyentesForm> logger)
        : ConstituyentesForm(definitions, forms, logger)
    {
        public List<string> Messages { get; } = [];

        protected override bool Confirm(string title, string message)
        {
            return true;
        }

        protected override void Inform(string title, string message)
        {
            Messages.Add(message);
        }
    }
}
