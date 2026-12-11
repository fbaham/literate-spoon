using AliquaLab.Application;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Infrastructure.Data;
using AliquaLab.Infrastructure.Documents;
using AliquaLab.Presentation;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Shell;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Serilog;

namespace AliquaLab;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        var logDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AliquaLab",
            "logs");

        // Bitácora técnica: nunca debe contener datos de pacientes.
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .Enrich.FromLogContext()
            .WriteTo.File(
                Path.Combine(logDirectory, "aliqualab-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30,
                shared: true)
            .CreateLogger();

        global::System.Windows.Forms.Application.ThreadException += (_, e) =>
            Log.Error(e.Exception, "Excepción no controlada en el hilo de la interfaz");
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            Log.Fatal(e.ExceptionObject as Exception, "Excepción no controlada en el dominio de aplicación");
            Log.CloseAndFlush();
        };

        try
        {
            Log.Information("Iniciando AliquaLab");

            var builder = Host.CreateApplicationBuilder(args);
#if DEBUG
            // El entorno por defecto es Production, que no carga user secrets: en Debug se agregan explícitamente.
            builder.Configuration.AddUserSecrets(typeof(Program).Assembly, optional: true);
#endif
            builder.Services.AddSerilog(Log.Logger);
            builder.AddApplication();
            builder.AddInfrastructure();
            builder.AddPresentation();

            using var host = builder.Build();

            // Documentos temporales: aquí se borran los que dejó una ejecución anterior; al liberar el host, los de esta.
            host.Services.GetRequiredService<TemporaryDocumentStore>().DeleteOrphans();

            ApplicationConfiguration.Initialize();

            var startupError = CheckDatabase(host.Services);
            if (startupError is not null)
            {
                Log.Error("Inicio cancelado: {Reason}", startupError);
                ShowStartupError(startupError);
                return 1;
            }

            RunUserSessions(host.Services.GetRequiredService<IFormFactory>());
            return 0;
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "AliquaLab terminó por un error");
            ShowStartupError("AliquaLab encontró un error inesperado y debe cerrarse. Los detalles quedaron en la bitácora.");
            return 1;
        }
        finally
        {
            Log.Information("AliquaLab finalizado");
            Log.CloseAndFlush();
        }
    }

    /// <summary>Ingreso y menú principal; al cerrar sesión se vuelve a pedir el ingreso.</summary>
    private static void RunUserSessions(IFormFactory forms)
    {
        while (true)
        {
            using (var login = forms.Create<LoginForm>())
            {
                if (login.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }

            using var shell = forms.Create<ShellForm>();
            global::System.Windows.Forms.Application.Run(shell);

            if (!shell.SignOutRequested)
            {
                return;
            }
        }
    }

    /// <summary>Valida la configuración y la conexión; devuelve un mensaje para el usuario o null si todo está bien.</summary>
    private static string? CheckDatabase(IServiceProvider services)
    {
        try
        {
            _ = services.GetRequiredService<IOptions<DatabaseOptions>>().Value;
        }
        catch (OptionsValidationException ex)
        {
            // Los mensajes del validador no contienen valores sensibles.
            return "La configuración de la base de datos es inválida: " + string.Join(" ", ex.Failures);
        }

        var result = services.GetRequiredService<DatabaseHealthCheck>().CheckAsync().GetAwaiter().GetResult();
        return result.IsHealthy ? null : result.UserMessage;
    }

    private static void ShowStartupError(string message)
    {
        // ALIQUALAB_NO_DIALOGS=1 solo se usa en pruebas automáticas: evita bloquear el proceso con un cuadro de diálogo.
        if (Environment.GetEnvironmentVariable("ALIQUALAB_NO_DIALOGS") == "1")
        {
            return;
        }

        MessageBox.Show(message, "AliquaLab", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
