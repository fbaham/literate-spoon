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
using AliquaLab.Presentation.Features.Definiciones;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WinForms = System.Windows.Forms;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Ventanas de definiciones básicas en un hilo STA contra la base efímera, con datos sintéticos. Con la variable de
/// entorno <c>ALIQUALAB_CAPTURE_DIR</c> guarda una imagen de cada ventana.
/// </summary>
[TestFixture]
public class DefinicionesBasicasUiTests : LabDatabaseFixture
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

        await InsertAsync("elementosdefL", new { numero = 1, tipo = "E", nombre = "Procedencia", plural = "Procedencias" });
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();
    }

    [Test]
    public async Task ShouldCreateAndModifyACenterKeepingUnlistedExams()
    {
        SignIn(Permission.Elemento1);
        await InsertAsync("elementos1L", new
        {
            codigo = "C1", nombre = "Centro Uno", habilitado = 1, grupo = "2", asociado1 = "VIEJO",
        });

        RunOnUiThread(async () =>
        {
            using var form = Create();
            form.Show();
            var grid = Find<DataGridView>(form, "_centrosGrid");
            var label = Find<Label>(form, "_messageLabel");
            var newButton = Find<Button>(form, "_newButton");
            await WaitUntilAsync(() => newButton.Enabled);

            var create = WhenShown<CentroEditDialog>(async dialog =>
            {
                var accept = Find<Button>(dialog, "_acceptButton");
                await WaitUntilAsync(() => accept.Enabled);
                accept.PerformClick();
                await WaitUntilAsync(() => Find<Label>(dialog, "_messageLabel").Text.Contains("Falta el código."));

                Find<TextBox>(dialog, "_codeTextBox").Text = "C2";
                Find<TextBox>(dialog, "_nameTextBox").Text = "Centro Dos";
                Find<NumericUpDown>(dialog, "_baseNumber").Value = 500;
                Capture(dialog, "CentroEditDialog");
                accept.PerformClick();
            });
            newButton.PerformClick();
            await create;

            await WaitUntilAsync(() => label.Text == "Centro creado.");
            Assert.That(grid.Rows, Has.Count.EqualTo(2));
            Assert.That(grid.SelectedRows[0].Cells[1].Value, Is.EqualTo("C2"));
            Capture(form, "DefinicionesBasicasForm");

            grid.CurrentCell = grid.Rows.Cast<DataGridViewRow>().Single(r => (string)r.Cells[1].Value! == "C1").Cells[1];
            var edit = WhenShown<CentroEditDialog>(async dialog =>
            {
                var accept = Find<Button>(dialog, "_acceptButton");
                await WaitUntilAsync(() => accept.Enabled);
                Assert.That(Find<TextBox>(dialog, "_codeTextBox").ReadOnly, Is.True);
                Assert.That(Find<CheckedListBox>(dialog, "_examList").CheckedItems, Has.Count.EqualTo(1));
                Find<TextBox>(dialog, "_nameTextBox").Text = "Centro Editado";
                accept.PerformClick();
            });
            Find<Button>(form, "_editButton").PerformClick();
            await edit;

            await WaitUntilAsync(() => label.Text == "Centro actualizado.");
            form.Close();
        });

        Assert.That(
            await ScalarAsync<string>("SELECT CONCAT(nombre, '|', grupo, '|', asociado1) FROM elementos1L WHERE codigo = 'C1'"),
            Is.EqualTo("Centro Editado|2|VIEJO"));
        Assert.That(
            await ScalarAsync<string>("SELECT CONCAT(nombre, '|', inicial) FROM elementos1L WHERE codigo = 'C2'"),
            Is.EqualTo("Centro Dos|500"));
    }

    [Test]
    public async Task ShouldRenameTheElementAndManageGroups()
    {
        SignIn(Permission.Elemento1);
        await InsertAsync("elementos1L", new { codigo = "C1", nombre = "Centro Uno", habilitado = 1 });

        RunOnUiThread(async () =>
        {
            using var form = Create();
            form.Show();
            var label = Find<Label>(form, "_messageLabel");
            var rename = Find<Button>(form, "_renameButton");
            await WaitUntilAsync(() => rename.Enabled);

            Find<TextBox>(form, "_elementNameTextBox").Text = "Sede";
            Find<TextBox>(form, "_pluralTextBox").Text = "Sedes";
            rename.PerformClick();
            await WaitUntilAsync(() => label.Text == "Nombre del elemento guardado.");
            var tabs = Find<TabControl>(form, "_tabs");
            Assert.That(tabs.TabPages[0].Text, Is.EqualTo("Sedes"));

            tabs.SelectedIndex = 1;
            var grid = Find<DataGridView>(form, "_groupsGrid");
            var create = WhenShown<AgrupacionEditDialog>(dialog =>
            {
                Find<TextBox>(dialog, "_nameTextBox").Text = "Zona Ficticia";
                Find<CheckedListBox>(dialog, "_centroList").SetItemChecked(0, true);
                Capture(dialog, "AgrupacionEditDialog");
                Find<Button>(dialog, "_acceptButton").PerformClick();
                return Task.CompletedTask;
            });
            Find<Button>(form, "_newGroupButton").PerformClick();
            await create;
            await WaitUntilAsync(() => label.Text == "Agrupación creada.");
            Assert.That(grid.Rows, Has.Count.EqualTo(1));
            Capture(form, "DefinicionesBasicasForm-agrupaciones");

            var edit = WhenShown<AgrupacionEditDialog>(dialog =>
            {
                Assert.That(Find<CheckedListBox>(dialog, "_centroList").CheckedItems, Has.Count.EqualTo(1));
                Find<TextBox>(dialog, "_quotaTextBox").Text = "12";
                Find<Button>(dialog, "_acceptButton").PerformClick();
                return Task.CompletedTask;
            });
            Find<Button>(form, "_editGroupButton").PerformClick();
            await edit;
            await WaitUntilAsync(() => label.Text == "Agrupación actualizada.");
            Assert.That(grid.Rows[0].Cells[2].Value, Is.EqualTo("12"));

            Find<Button>(form, "_deleteGroupButton").PerformClick();
            await WaitUntilAsync(() => label.Text == "Agrupación eliminada.");
            Assert.That(grid.Rows, Is.Empty);
            form.Close();
        });

        Assert.That(await ScalarAsync<string>("SELECT nombre FROM elementosdefL WHERE numero = 1"), Is.EqualTo("Sede"));
    }

    [Test]
    public async Task ShouldConfirmBeforeChangingCodesMergingOrDeleting()
    {
        SignIn(Permission.Elemento1);

        foreach (var (code, name) in new[] { ("C1", "Alfa"), ("C2", "Beta"), ("C3", "Gama") })
        {
            await InsertAsync("elementos1L", new { codigo = code, nombre = name, habilitado = 1 });
        }

        RunOnUiThread(async () =>
        {
            using var form = Create();
            form.Show();
            var grid = Find<DataGridView>(form, "_centrosGrid");
            var label = Find<Label>(form, "_messageLabel");
            var delete = Find<Button>(form, "_deleteButton");
            var merge = Find<Button>(form, "_mergeButton");
            await WaitUntilAsync(() => delete.Enabled);
            Assert.That(merge.Enabled, Is.False);

            // Rechazar la confirmación no cambia nada.
            form.Answer = false;
            delete.PerformClick();
            grid.Rows[1].Cells[0].Value = true;
            Assert.That(merge.Enabled, Is.True);
            merge.PerformClick();
            Assert.That(form.Questions, Has.Count.EqualTo(2));
            Assert.That(form.Questions[1], Does.Contain("C2").And.Contain("C1 - Alfa").And.Contain("No se puede deshacer"));
            Assert.That(grid.Rows, Has.Count.EqualTo(3));

            form.Answer = true;
            merge.PerformClick();
            await WaitUntilAsync(() => label.Text == "Centros fusionados.");
            Assert.That(grid.Rows, Has.Count.EqualTo(2));

            var change = WhenShown<CambiarCodigoDialog>(dialog =>
            {
                Find<TextBox>(dialog, "_codeTextBox").Text = "C9";
                Find<Button>(dialog, "_acceptButton").PerformClick();
                return Task.CompletedTask;
            });
            Find<Button>(form, "_changeCodeButton").PerformClick();
            await change;
            await WaitUntilAsync(() => label.Text == "Código cambiado.");
            Assert.That(grid.SelectedRows[0].Cells[1].Value, Is.EqualTo("C9"));

            delete.PerformClick();
            await WaitUntilAsync(() => label.Text == "Centro eliminado.");
            Assert.That(grid.Rows, Has.Count.EqualTo(1));
            form.Close();
        });

        Assert.That(await ScalarAsync<string>("SELECT STRING_AGG(codigo, ',') FROM elementos1L"), Is.EqualTo("C3"));
    }

    [Test]
    public void ShouldShowAnErrorWithoutThePermission()
    {
        SignIn(Permission.Usuarios);

        RunOnUiThread(async () =>
        {
            using var form = Create();
            form.Show();
            var label = Find<Label>(form, "_messageLabel");
            await WaitUntilAsync(() => label.Text.Length > 0);

            Assert.That(Find<Button>(form, "_newButton").Enabled, Is.False);
            Assert.That(Find<Button>(form, "_renameButton").Enabled, Is.False);
            Assert.That(Find<DataGridView>(form, "_centrosGrid").Rows, Is.Empty);
            form.Close();
        });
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

    private TestForm Create()
    {
        return ActivatorUtilities.CreateInstance<TestForm>(_services);
    }

    private void SignIn(Permission permission)
    {
        var profile = new string('0', 100).ToCharArray();
        profile[(int)permission - 1] = '1';
        var user = new Usuario { Codigo = "ADM", Nombre = "Administrador Prueba", Perfil = new string(profile) };
        _services.GetRequiredService<CurrentSession>().Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }

    /// <summary>Responde las confirmaciones sin mostrar el mensaje.</summary>
    private sealed class TestForm(
        IDefinicionesBasicasService definitions,
        AliquaLab.Presentation.Common.IFormFactory forms,
        Microsoft.Extensions.Logging.ILogger<DefinicionesBasicasForm> logger)
        : DefinicionesBasicasForm(definitions, forms, logger)
    {
        [System.ComponentModel.DesignerSerializationVisibility(
            System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool Answer { get; set; } = true;

        public List<string> Questions { get; } = [];

        protected override bool Confirm(string title, string message)
        {
            Questions.Add(message);

            return Answer;
        }
    }
}
