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
using AliquaLab.Presentation.Features.Usuarios;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WinForms = System.Windows.Forms;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Ventanas de usuarios en un hilo STA contra la base efímera, con datos sintéticos. Con la variable de entorno
/// <c>ALIQUALAB_CAPTURE_DIR</c> guarda una imagen de cada ventana.
/// </summary>
[TestFixture]
public class UsuariosUiTests : LabDatabaseFixture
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

        await InsertAsync("usuariosL", new
        {
            codigo = "ADM",
            nombre = "Administrador Prueba",
            acceso = "clave-adm",
            admin = (short)1,
            perfil = Profile(Permission.Usuarios),
            habilitado = (short)1,
            predeterminado = (short)0,
        });
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();
    }

    [Test]
    public async Task ShouldCreateAndModifyAUserWithoutShowingPasswords()
    {
        SignIn(1);

        RunOnUiThread(async () =>
        {
            var form = _services.GetRequiredService<IFormFactory>().Create<UsuariosForm>();
            form.Show();
            var grid = Find<DataGridView>(form, "_usersGrid");
            var newButton = Find<Button>(form, "_newButton");
            await WaitUntilAsync(() => newButton.Enabled);
            Assert.That(Find<Button>(form, "_webButton").Enabled, Is.False);

            var create = WhenShown<UsuarioEditDialog>(async dialog =>
            {
                var accept = Find<Button>(dialog, "_acceptButton");
                var message = Find<Label>(dialog, "_messageLabel");
                await WaitUntilAsync(() => accept.Enabled);

                Find<TextBox>(dialog, "_codeTextBox").Text = "U1";
                Find<TextBox>(dialog, "_nameTextBox").Text = "Persona Ficticia";
                Find<TextBox>(dialog, "_passwordTextBox").Text = "Secreta1";
                accept.PerformClick();
                Assert.That(message.Text, Is.EqualTo(UsuarioEditDialog.PasswordMismatchMessage));

                Find<TextBox>(dialog, "_confirmTextBox").Text = "Secreta1";
                Find<CheckedListBox>(dialog, "_permissionList").SetItemChecked(0, true);
                Capture(dialog, "UsuarioEditDialog");
                accept.PerformClick();
            });
            newButton.PerformClick();
            await create;

            var label = Find<Label>(form, "_messageLabel");
            await WaitUntilAsync(() => label.Text == "Usuario creado.");
            Assert.That(grid.Rows, Has.Count.EqualTo(2));
            Assert.That(grid.SelectedRows[0].Cells[0].Value, Is.EqualTo("U1"));
            Capture(form, "UsuariosForm");

            var edit = WhenShown<UsuarioEditDialog>(async dialog =>
            {
                var accept = Find<Button>(dialog, "_acceptButton");
                await WaitUntilAsync(() => accept.Enabled);

                Assert.Multiple(() =>
                {
                    Assert.That(Find<TextBox>(dialog, "_codeTextBox").ReadOnly, Is.True);
                    Assert.That(Find<TextBox>(dialog, "_passwordTextBox").Text, Is.Empty);
                    Assert.That(Find<TextBox>(dialog, "_confirmTextBox").Text, Is.Empty);
                    Assert.That(Find<CheckedListBox>(dialog, "_permissionList").CheckedIndices, Is.EquivalentTo(new[] { 0 }));
                    Assert.That(Find<CheckBox>(dialog, "_enabledCheck").Enabled, Is.True);
                });

                Find<CheckBox>(dialog, "_enabledCheck").Checked = false;
                accept.PerformClick();
            });
            Find<Button>(form, "_editButton").PerformClick();
            await edit;

            await WaitUntilAsync(() => label.Text == "Usuario actualizado.");
            form.Close();
        });

        Assert.That(
            await ScalarAsync<string>("SELECT CONCAT(acceso, '|', habilitado, '|', LEFT(perfil, 2)) FROM usuariosL WHERE codigo = 'U1'"),
            Is.EqualTo("Secreta1|0|10"));
    }

    [Test]
    public void ShouldNotLetTheCurrentUserDisableItself()
    {
        SignIn(1);

        RunOnUiThread(async () =>
        {
            var form = _services.GetRequiredService<IFormFactory>().Create<UsuariosForm>();
            form.Show();
            var editButton = Find<Button>(form, "_editButton");
            await WaitUntilAsync(() => editButton.Enabled);

            var edit = WhenShown<UsuarioEditDialog>(async dialog =>
            {
                await WaitUntilAsync(() => Find<Button>(dialog, "_acceptButton").Enabled);
                Assert.That(Find<CheckBox>(dialog, "_enabledCheck").Enabled, Is.False);
                Assert.That(Find<CheckBox>(dialog, "_adminCheck").Enabled, Is.False);
                dialog.Close();
            });
            editButton.PerformClick();
            await edit;
            form.Close();
        });
    }

    [Test]
    public void ShouldShowAnErrorToWhoIsNotAnAdministrator()
    {
        SignIn(0);

        RunOnUiThread(async () =>
        {
            var form = _services.GetRequiredService<IFormFactory>().Create<UsuariosForm>();
            form.Show();
            var label = Find<Label>(form, "_messageLabel");
            await WaitUntilAsync(() => label.Text.Length > 0);

            Assert.That(label.Text, Is.EqualTo("Solo un administrador puede gestionar usuarios."));
            Assert.That(Find<Button>(form, "_newButton").Enabled, Is.False);
            Assert.That(Find<DataGridView>(form, "_usersGrid").Rows, Is.Empty);
            form.Close();
        });
    }

    private static string Profile(params Permission[] permissions)
    {
        var profile = new string('0', 100).ToCharArray();

        foreach (var permission in permissions)
        {
            profile[(int)permission - 1] = '1';
        }

        return new string(profile);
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

    private void SignIn(int level)
    {
        var user = new Usuario
        {
            Codigo = "ADM",
            Nombre = "Administrador Prueba",
            Perfil = Profile(Permission.Usuarios),
            NivelAdministrador = level,
        };
        _services.GetRequiredService<CurrentSession>().Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }
}
