using System.Net;
using System.Runtime.ExceptionServices;
using AliquaLab.Application;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Presentation;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Shell;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WinForms = System.Windows.Forms;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Ingreso, menú principal y cierre con los formularios reales (hilo STA con bombeo de mensajes) contra la base
/// efímera. Las ventanas aparecen brevemente en pantalla.
/// </summary>
[TestFixture]
public class ShellTests : LabDatabaseFixture
{
    private const string UserName = "Usuario Prueba";
    private const string Password = "Sintetica1";
    private const string Station = "01";

    private ServiceProvider _services = null!;

    [SetUp]
    public void BuildApplication()
    {
        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Services.AddLogging();
        builder.AddApplication();
        builder.AddInfrastructure();
        builder.AddPresentation();
        builder.Services.AddScoped<ScopeProbe>();
        builder.Services.AddTransient<FakeModuleForm>();

        // Siempre la base efímera, aunque la máquina tenga un archivo protegido con otra cadena.
        var connectionString = ConnectionString;
        builder.Services.PostConfigure<DatabaseOptions>(options => options.ConnectionString = connectionString);

        _services = builder.Services.BuildServiceProvider(validateScopes: true);
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();
    }

    [Test]
    public async Task ShouldSignInShowTheMenuForTheProfileAndRecordTheSignOutOnClose()
    {
        await SeedStationAsync(Dns.GetHostName());
        await SeedUserAsync(Permission.OrdenesIngreso, Permission.Pacientes);

        RunOnUiThread(async () =>
        {
            await SignInThroughTheFormAsync(_services);
            Assert.That(await SessionConditionAsync(), Is.EqualTo(1), "El ingreso debe quedar registrado como abierto.");

            var shell = Factory(_services).Create<ShellForm>();
            shell.Show();
            await WaitUntilAsync(() => StatusText(shell, "_serverStatusLabel").Length > "Servidor: ".Length);

            Assert.Multiple(() =>
            {
                Assert.That(
                    shell.MainMenuStrip!.Items.Cast<ToolStripItem>().Select(i => i.Text),
                    Is.EqualTo(new[]
                    {
                        "Sesión", "Operaciones", "Procesos", "Estadísticas", "Parametrización", "Formatos",
                        "Definiciones", "Prestaciones", "Equipos", "Ayuda",
                    }));
                Assert.That(StatusText(shell, "_stationStatusLabel"), Is.EqualTo("Estación: 01 (S)"));
                Assert.That(StatusText(shell, "_userStatusLabel"), Is.EqualTo("Usuario: " + UserName));
                Assert.That(StatusText(shell, "_dateStatusLabel"), Does.Match(@"^Fecha: \d{2}/\d{2}/\d{4}$"));
                Assert.That(StatusText(shell, "_clientStatusLabel"), Is.EqualTo("Laboratorio Ficticio - Operación Completa"));
                Assert.That(ModuleItem(shell, Modulo.Atencion).Text, Is.EqualTo("Atención de Rutina - Pendiente de migración"));
                Assert.That(ModuleItem(shell, Modulo.Pacientes).Text, Is.EqualTo("Definición de Pacientes"));
                Assert.That(ModuleItem(shell, Modulo.Ayuda).Text, Is.EqualTo("Ayuda"));
                Assert.That(ModuleItem(shell, Modulo.Citaciones).Text, Does.EndWith("Sin permiso"));
                Assert.That(ModuleItem(shell, Modulo.ParametrizacionSistema).Text, Does.EndWith("Sin permiso"));
                Assert.That(
                    ModuleItems(shell).Where(i => i.Enabled).Select(i => i.Name),
                    Is.EqualTo(new[] { "module" + Modulo.Pacientes, "module" + Modulo.Ayuda }),
                    "Solo Pacientes y Ayuda (siempre permitida) están migrados y permitidos.");
                Assert.That(
                    ModuleItems(shell).Select(i => i.Name),
                    Is.EquivalentTo(Enum.GetValues<Modulo>().Select(m => "module" + m)));
            });

            shell.Close();
            await WaitUntilAsync(() => shell.IsDisposed);

            Assert.That(shell.SignOutRequested, Is.False);
            Assert.That(_services.GetRequiredService<ICurrentSession>().Current, Is.Null);
        });

        Assert.That(await SessionConditionAsync(), Is.EqualTo(2));
    }

    [Test]
    public async Task ShouldRecordTheSignOutAndAskForANewSignInWhenClosingTheSession()
    {
        await SeedStationAsync(Dns.GetHostName());
        await SeedUserAsync();

        RunOnUiThread(async () =>
        {
            await SignInThroughTheFormAsync(_services);
            var shell = Factory(_services).Create<ShellForm>();
            shell.Show();

            var session = (ToolStripMenuItem)shell.MainMenuStrip!.Items["_sessionMenuItem"]!;
            session.DropDownItems["_signOutMenuItem"]!.PerformClick();
            await WaitUntilAsync(() => shell.IsDisposed);

            Assert.That(shell.SignOutRequested, Is.True);
            Assert.That(_services.GetRequiredService<ICurrentSession>().Current, Is.Null);

            // Se puede volver a ingresar.
            await SignInThroughTheFormAsync(_services);
            await _services.GetRequiredService<IAuthenticationService>().SignOutAsync();
        });

        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM ingresosL WHERE condicion = 2"), Is.EqualTo(2));
    }

    [Test]
    public async Task ShouldKeepTheLoginOpenWithAGenericMessageWhenThePasswordIsWrong()
    {
        await SeedStationAsync(Dns.GetHostName());
        await SeedUserAsync();

        RunOnUiThread(async () =>
        {
            using var login = Factory(_services).Create<LoginForm>();
            login.Show();
            var button = Find<Button>(login, "_signInButton");
            await WaitUntilAsync(() => button.Enabled);

            Find<TextBox>(login, "_userTextBox").Text = UserName;
            Find<TextBox>(login, "_passwordTextBox").Text = "incorrecta";
            button.PerformClick();

            var message = Find<Label>(login, "_messageLabel");
            await WaitUntilAsync(() => message.Text == AuthenticationService.InvalidCredentialsMessage);

            Assert.That(login.Visible, Is.True);
            Assert.That(button.Enabled, Is.True);
            Assert.That(Find<TextBox>(login, "_passwordTextBox").Text, Is.Empty);
        });

        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM ingresosL"), Is.Zero);
    }

    [Test]
    public async Task ShouldNotAllowSignInFromAnUnregisteredComputer()
    {
        await SeedStationAsync("OTRO-EQUIPO");
        await SeedUserAsync();

        RunOnUiThread(async () =>
        {
            using var login = Factory(_services).Create<LoginForm>();
            login.Show();
            var message = Find<Label>(login, "_messageLabel");
            await WaitUntilAsync(() => message.Text.Contains("no está registrado", StringComparison.Ordinal));

            Assert.That(message.Text, Does.Contain(Dns.GetHostName()));
            Assert.That(Find<Button>(login, "_signInButton").Enabled, Is.False);
            Assert.That(Find<TextBox>(login, "_userTextBox").Enabled, Is.False);
        });

        Assert.That(await ScalarAsync<string>("SELECT STRING_AGG(nombre, ',') FROM parametroslocL"), Is.EqualTo("OTRO-EQUIPO"));
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM ingresosL"), Is.Zero);
    }

    [Test]
    public async Task ShouldOpenTheStartupModuleAndKeepASingleWindowPerModule()
    {
        await SeedStationAsync(Dns.GetHostName());
        await SeedUserAsync(startup: Modulo.Atencion, Permission.OrdenesIngreso);

        RunOnUiThread(async () =>
        {
            await SignInThroughTheFormAsync(_services);

            // El formulario de prueba hace de módulo migrado.
            var shell = ActivatorUtilities.CreateInstance<ShellForm>(
                _services,
                new object[] { new[] { new ModuleRegistration(Modulo.Atencion, typeof(FakeModuleForm)) }.AsEnumerable() });
            shell.Show();
            await WaitUntilAsync(() => shell.OwnedForms.Length == 1);

            var first = (FakeModuleForm)shell.OwnedForms[0];
            var again = shell.OpenModule(Modulo.Atencion);

            Assert.Multiple(() =>
            {
                Assert.That(ModuleItem(shell, Modulo.Atencion).Enabled, Is.True);
                Assert.That(ModuleItem(shell, Modulo.Atencion).Text, Is.EqualTo("Atención de Rutina"));
                Assert.That(again, Is.SameAs(first));
                Assert.That(shell.OwnedForms, Has.Length.EqualTo(1));
                Assert.That(first.Probe.Disposed, Is.False);
            });
            Assert.Throws<ForbiddenAccessException>(() => shell.OpenModule(Modulo.Citaciones));

            first.Close();
            Assert.That(first.Probe.Disposed, Is.True, "El scope se libera al cerrar el formulario.");

            ModuleItem(shell, Modulo.Atencion).PerformClick();
            var second = (FakeModuleForm)shell.OwnedForms.Single();
            Assert.That(second, Is.Not.SameAs(first));
            Assert.That(second.Probe, Is.Not.SameAs(first.Probe));

            shell.Close();
            await WaitUntilAsync(() => shell.IsDisposed);
            Assert.That(second.Probe.Disposed, Is.True);
        });

        Assert.That(await SessionConditionAsync(), Is.EqualTo(2));
    }

    private static IFormFactory Factory(IServiceProvider services)
    {
        return services.GetRequiredService<IFormFactory>();
    }

    private static async Task SignInThroughTheFormAsync(IServiceProvider services)
    {
        using var login = Factory(services).Create<LoginForm>();
        login.Show();
        var button = Find<Button>(login, "_signInButton");
        await WaitUntilAsync(() => button.Enabled);

        Find<TextBox>(login, "_userTextBox").Text = UserName;
        Find<TextBox>(login, "_passwordTextBox").Text = Password;
        button.PerformClick();

        await WaitUntilAsync(() => login.IsDisposed || !login.Visible);
        Assert.That(login.DialogResult, Is.EqualTo(DialogResult.OK));
    }

    private static T Find<T>(Control parent, string name)
        where T : Control
    {
        return (T)parent.Controls.Find(name, searchAllChildren: true).Single();
    }

    private static string StatusText(Form shell, string name)
    {
        var strip = shell.Controls.OfType<StatusStrip>().Single();

        return strip.Items[name]!.Text ?? string.Empty;
    }

    private static IEnumerable<ToolStripMenuItem> ModuleItems(Form shell)
    {
        return shell.MainMenuStrip!.Items.OfType<ToolStripMenuItem>()
            .SelectMany(group => group.DropDownItems.OfType<ToolStripMenuItem>())
            .Where(item => item.Name!.StartsWith("module", StringComparison.Ordinal));
    }

    private static ToolStripMenuItem ModuleItem(Form shell, Modulo module)
    {
        return ModuleItems(shell).Single(item => item.Name == "module" + module);
    }

    private static Task<short> SessionConditionAsync()
    {
        return ScalarAsync<short>("SELECT condicion FROM ingresosL");
    }

    private static async Task SeedStationAsync(string hostName)
    {
        await InsertAsync("parametroslocL", new
        {
            estacion = Station,
            nombre = hostName,
            red = (short)1,
            puerto2 = string.Empty,
            historico = (short)0,
            @virtual = string.Empty,
        });
        await InsertAsync("parametrosgloL", new
        {
            laboratorio = "Laboratorio Ficticio",
            servidor = Station,
            alcance = (short)0,
            critico = (short)0,
            id = "0",
            pendientes = (short)0,
            acceso = (short)0,
            exclusiones = string.Empty,
            contenido = (short)0,
            resiguales = (short)0,
            eliminacion = (short)0,
            colinf = (short)0,
            encabezados = string.Empty,
            separados = (short)0,
            externo = (short)0,
        });
    }

    private static Task SeedUserAsync(params Permission[] permissions)
    {
        return SeedUserAsync(startup: null, permissions);
    }

    private static Task SeedUserAsync(Modulo? startup, params Permission[] permissions)
    {
        var profile = new string('0', 100).ToCharArray();

        foreach (var permission in permissions)
        {
            profile[(int)permission - 1] = '1';
        }

        return InsertAsync("usuariosL", new
        {
            codigo = "U01",
            nombre = UserName,
            acceso = Password,
            admin = (short)0,
            perfil = new string(profile),
            habilitado = (short)1,
            predeterminado = (short)(startup is null ? 0 : (int)startup),
        });
    }

    /// <summary>Corre la prueba en un hilo STA con su bucle de mensajes, como la aplicación.</summary>
    internal static void RunOnUiThread(Func<Task> test)
    {
        ExceptionDispatchInfo? failure = null;

        var thread = new Thread(() =>
        {
            WinForms.Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException, threadScope: true);

            using var context = new ApplicationContext();
            var synchronization = new WindowsFormsSynchronizationContext();
            SynchronizationContext.SetSynchronizationContext(synchronization);
            synchronization.Post(
                async _ =>
                {
                    try
                    {
                        await test();
                    }
                    catch (Exception ex)
                    {
                        failure = ExceptionDispatchInfo.Capture(ex);
                    }
                    finally
                    {
                        context.ExitThread();
                    }
                },
                null);

            try
            {
                WinForms.Application.Run(context);
            }
            catch (Exception ex)
            {
                failure ??= ExceptionDispatchInfo.Capture(ex);
            }
        })
        {
            IsBackground = true,
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();

        Assert.That(thread.Join(TimeSpan.FromSeconds(60)), Is.True, "La interfaz no respondió a tiempo.");
        failure?.Throw();
    }

    internal static async Task WaitUntilAsync(Func<bool> condition)
    {
        var deadline = Environment.TickCount64 + 15_000;

        while (!condition())
        {
            if (Environment.TickCount64 > deadline)
            {
                throw new TimeoutException("La interfaz no llegó al estado esperado.");
            }

            await Task.Delay(20);
        }
    }

    private sealed class ScopeProbe : IDisposable
    {
        public bool Disposed { get; private set; }

        public void Dispose() => Disposed = true;
    }

    private sealed class FakeModuleForm : Form
    {
        public FakeModuleForm(ScopeProbe probe)
        {
            Probe = probe;
        }

        public ScopeProbe Probe { get; }
    }
}
