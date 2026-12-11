using System.Drawing.Imaging;
using AliquaLab.Application;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.ValueObjects;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Presentation;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Common.Dialogs;
using AliquaLab.Presentation.Features.Pacientes;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WinForms = System.Windows.Forms;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Formulario y diálogos de pacientes en un hilo STA contra la base efímera, con datos sintéticos. Con la variable
/// de entorno <c>ALIQUALAB_CAPTURE_DIR</c> guarda una imagen de cada ventana.
/// </summary>
[TestFixture]
public class PacientesUiTests : LabDatabaseFixture
{
    private static readonly string FirstRut = Rut.FromNumber(11_111_111).ToString();
    private static readonly string SecondRut = Rut.FromNumber(2_222_222).ToString();

    private ServiceProvider _services = null!;
    private FakeFileDialogs _fileDialogs = null!;

    [SetUp]
    public async Task BuildApplicationAsync()
    {
        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Services.AddLogging();
        builder.AddApplication();
        builder.AddInfrastructure();
        builder.AddPresentation();
        _fileDialogs = new FakeFileDialogs();
        builder.Services.AddSingleton<IFileDialogService>(_fileDialogs);

        var connectionString = ConnectionString;
        builder.Services.PostConfigure<DatabaseOptions>(options => options.ConnectionString = connectionString);
        _services = builder.Services.BuildServiceProvider(validateScopes: true);
        SignIn(Permission.Pacientes, Permission.HistoricoPaciente);

        await InsertAsync("parametrosgloL", new
        {
            laboratorio = "Laboratorio Sintetico",
            digito = (short)1,
            cedulaobl = (short)0,
            sexoobl = (short)0,
            edadobl = (short)0,
            origen = (short)0,
            orden = "unico",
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
        await InsertAsync("elementosdefL", new { numero = 12, nombre = "Teléfono", tipo = "P", posicion = 1 });
        await InsertAsync("correlativosL", new { tipo = "P", correlativo = 100L, elemento = string.Empty });
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();
    }

    [Test]
    public async Task ShouldSearchAndModifyAPatientKeepingTheFieldsThatAreNotShown()
    {
        await InsertPatientAsync("1", "PERSONA FICTICIA UNO", FirstRut);
        await InsertPatientAsync("2", "OTRA PERSONA INVENTADA", SecondRut);
        await ExecuteAsync("UPDATE pacientesL SET elemento11 = 'oculto', elemento12 = '000', sexo = 'Femenino' WHERE id = '1'");

        RunOnUiThread(async () =>
        {
            var form = Factory().Create<PacientesForm>();
            form.Show();
            var grid = Find<DataGridView>(form, "_resultsGrid");
            Assert.That(Find<Button>(form, "_editButton").Enabled, Is.False);

            Find<TextBox>(form, "_nameTextBox").Text = "ficticia";
            await SearchAsync(form);
            await WaitUntilAsync(() => grid.Rows.Count == 1 && Find<Button>(form, "_editButton").Enabled);
            Capture(form, "PacientesForm");

            var dialog = WhenShown<PacienteEditDialog>(async dialog =>
            {
                var name = Find<TextBox>(dialog, "_nameTextBox");
                await WaitUntilAsync(() => name.Enabled);

                Assert.Multiple(() =>
                {
                    Assert.That(dialog.Text, Is.EqualTo("Modificar paciente"));
                    Assert.That(name.Text, Is.EqualTo("PERSONA FICTICIA UNO"));
                    Assert.That(Find<TextBox>(dialog, "_documentTextBox").Text, Is.EqualTo(FirstRut));
                    Assert.That(Find<ComboBox>(dialog, "_sexCombo").Text, Is.EqualTo("Femenino"));
                    Assert.That(Find<TextBox>(dialog, "_additional12TextBox").Text, Is.EqualTo("000"));
                    Assert.That(Find<Label>(dialog, "_additional12Label").Text, Is.EqualTo("Teléfono"));
                    Assert.That(Find<TextBox>(dialog, "_additional11TextBox").Visible, Is.False);
                });

                name.Text = "PERSONA FICTICIA MODIFICADA";
                Find<TextBox>(dialog, "_birthTextBox").Text = "15-03-1990";
                Assert.That(Find<TextBox>(dialog, "_ageTextBox").ReadOnly, Is.True);
                Find<TextBox>(dialog, "_additional12TextBox").Text = "111";
                Capture(dialog, "PacienteEditDialog");
                Find<Button>(dialog, "_acceptButton").PerformClick();
            });
            Find<Button>(form, "_editButton").PerformClick();
            await dialog;

            var message = Find<Label>(form, "_messageLabel");
            await WaitUntilAsync(() => message.Text == "Paciente actualizado.");
            Assert.That(grid.Rows[0].Cells[1].Value, Is.EqualTo("PERSONA FICTICIA MODIFICADA"));
            form.Close();
        });

        Assert.That(
            await ScalarAsync<string>(
                "SELECT CONCAT(nombre, '|', fnacimiento, '|', elemento11, '|', elemento12) FROM pacientesL WHERE id = '1'"),
            Is.EqualTo("PERSONA FICTICIA MODIFICADA|15.03.1990|oculto|111"));
    }

    [Test]
    public async Task ShouldCreateAPatientAfterShowingTheValidationErrors()
    {
        RunOnUiThread(async () =>
        {
            var form = Factory().Create<PacientesForm>();
            form.Show();

            var dialog = WhenShown<PacienteEditDialog>(async dialog =>
            {
                var accept = Find<Button>(dialog, "_acceptButton");
                var message = Find<Label>(dialog, "_messageLabel");
                await WaitUntilAsync(() => accept.Enabled);

                Find<TextBox>(dialog, "_birthTextBox").Text = "31-02-2000";
                accept.PerformClick();
                Assert.That(message.Text, Is.EqualTo(PacienteEditDialog.InvalidDateMessage));

                Find<TextBox>(dialog, "_birthTextBox").Text = string.Empty;
                Find<TextBox>(dialog, "_documentTextBox").Text = "11111111-2";
                Find<TextBox>(dialog, "_nameTextBox").Text = "PERSONA NUEVA FICTICIA";
                accept.PerformClick();
                await WaitUntilAsync(() => message.Text == "El RUT no es válido." && accept.Enabled);
                Assert.That(dialog.Visible, Is.True);
                Capture(dialog, "PacienteEditDialog-error");

                Find<TextBox>(dialog, "_documentTextBox").Text = FirstRut;
                accept.PerformClick();
            });
            Find<Button>(form, "_newButton").PerformClick();
            await dialog;

            var label = Find<Label>(form, "_messageLabel");
            await WaitUntilAsync(() => label.Text == "Paciente creado.");
            Assert.That(Find<DataGridView>(form, "_resultsGrid").Rows, Has.Count.EqualTo(1));
            form.Close();
        });

        Assert.That(
            await ScalarAsync<string>("SELECT CONCAT(id, '|', cedula, '|', nombre) FROM pacientesL"),
            Is.EqualTo($"101|{FirstRut}|PERSONA NUEVA FICTICIA"));
    }

    [Test]
    public async Task ShouldAskForCriteriaAndPageThroughTheResults()
    {
        for (var i = 1; i <= 51; i++)
        {
            await InsertPatientAsync(i.ToString(), $"SINTETICO {i:000}");
        }

        RunOnUiThread(async () =>
        {
            var form = Factory().Create<PacientesForm>();
            form.Show();
            var message = Find<Label>(form, "_messageLabel");
            var grid = Find<DataGridView>(form, "_resultsGrid");

            await SearchAsync(form);
            await WaitUntilAsync(() => message.Text == "Indique el RUT, el nombre o el pasaporte.");

            Find<TextBox>(form, "_nameTextBox").Text = "sintetico";
            await SearchAsync(form);
            await WaitUntilAsync(() => grid.Rows.Count == 50);
            var next = Find<Button>(form, "_nextButton");
            Assert.That(message.Text, Is.Empty);

            next.PerformClick();
            await WaitUntilAsync(() => grid.Rows.Count == 1 && !next.Enabled);
            Assert.That(Find<Label>(form, "_pageLabel").Text, Is.EqualTo("Página 2 de 2 (51 pacientes)"));
            Assert.That(Find<Button>(form, "_previousButton").Enabled, Is.True);
            form.Close();
        });
    }

    [Test]
    public async Task ShouldReturnThePatientChosenInTheSearchDialog()
    {
        await InsertPatientAsync("1", "PERSONA FICTICIA UNO", FirstRut);
        await InsertPatientAsync("2", "PERSONA FICTICIA DOS", SecondRut);

        RunOnUiThread(async () =>
        {
            using var dialog = Factory().Create<PacienteSearchDialog>();
            dialog.InitialName = "ficticia";
            var interaction = WhenShown<PacienteSearchDialog>(async shown =>
            {
                var grid = Find<DataGridView>(shown, "_resultsGrid");
                await WaitUntilAsync(() => grid.Rows.Count == 2);
                var row = grid.Rows.Cast<DataGridViewRow>().Single(r => (string)r.Cells[0].Value! == FirstRut);
                grid.CurrentCell = row.Cells[0];
                Capture(shown, "PacienteSearchDialog");
                Find<Button>(shown, "_acceptButton").PerformClick();
            });

            var result = dialog.ShowDialog();
            await interaction;

            Assert.That(result, Is.EqualTo(DialogResult.OK));
            Assert.That(dialog.SelectedPatient?.Id, Is.EqualTo("1"));
        });
    }

    [Test]
    public async Task ShouldNotAcceptTheSearchDialogWithoutAPatient()
    {
        RunOnUiThread(async () =>
        {
            using var dialog = Factory().Create<PacienteSearchDialog>();
            var interaction = WhenShown<PacienteSearchDialog>(shown =>
            {
                Find<Button>(shown, "_acceptButton").PerformClick();
                Assert.That(shown.Visible, Is.True);
                Assert.That(
                    Find<Label>(shown, "_messageLabel").Text, Is.EqualTo(PacienteSearchDialog.NothingSelectedMessage));
                Find<Button>(shown, "_cancelButton").PerformClick();
                return Task.CompletedTask;
            });

            var result = dialog.ShowDialog();
            await interaction;

            Assert.That(result, Is.EqualTo(DialogResult.Cancel));
            Assert.That(dialog.SelectedPatient, Is.Null);
        });
    }

    [Test]
    public async Task ShouldShowTheOrdersAndResultsOfThePatient()
    {
        await InsertPatientAsync("1", "PERSONA FICTICIA UNO", FirstRut);
        var date = new DateOnly(2024, 2, 10);
        await InsertAsync("ordenesL", new
        {
            unico = 5001L,
            idpaciente = "1",
            dd = date.Day,
            mm = date.Month,
            aa = date.Year,
            tabla = "202402",
            fabsoluta = FechaLegacy.ToAbsoluteDate(date),
        });
        await InsertRequestAsync(5001, "EX1", "Validado", "x|y|AN1|12,5");

        RunOnUiThread(async () =>
        {
            using var dialog = Factory().Create<PacienteHistoryDialog>();
            dialog.PatientId = "1";
            var interaction = WhenShown<PacienteHistoryDialog>(async shown =>
            {
                var results = Find<DataGridView>(shown, "_resultsGrid");
                await WaitUntilAsync(() => results.Rows.Count == 1);

                Assert.Multiple(() =>
                {
                    Assert.That(Find<Label>(shown, "_patientLabel").Text, Does.Contain("PERSONA FICTICIA UNO"));
                    Assert.That(Find<DataGridView>(shown, "_ordersGrid").Rows[0].Cells[0].Value, Is.EqualTo("10-02-2024"));
                    Assert.That(results.Rows[0].Cells[0].Value, Is.EqualTo("EX1"));
                    Assert.That(results.Rows[0].Cells[3].Value, Is.EqualTo("12,5"));
                });
                Capture(shown, "PacienteHistoryDialog");
                Find<Button>(shown, "_closeButton").PerformClick();
            });

            dialog.ShowDialog();
            await interaction;
        });
    }

    [Test]
    public async Task ShouldImportASpreadsheet()
    {
        var path = Path.Combine(Path.GetTempPath(), $"aliqualab-pacientes-{Guid.NewGuid():N}.xlsx");
        var table = new SpreadsheetTable(
            ["cedula", "dv", "nombres", "paterno", "materno", "sexo", "nacimiento"],
            [
                ["11111111", FirstRut[^1..], "Ana", "Ficticia", "Prueba", "mujer", "01-01-1980"],
                ["22222222", "x", "Rechazada", "Ficticia", "Prueba", "mujer", ""],
            ]);

        try
        {
            await _services.GetRequiredService<ISpreadsheetService>().ExportAsync(path, table);
            _fileDialogs.Path = path;

            RunOnUiThread(async () =>
            {
                using var scope = _services.CreateScope();
                var form = ActivatorUtilities.CreateInstance<UnattendedPacientesForm>(scope.ServiceProvider);
                form.Show();
                Find<ComboBox>(form, "_formatCombo").SelectedIndex = 2;

                Find<Button>(form, "_importButton").PerformClick();
                var message = Find<Label>(form, "_messageLabel");
                await WaitUntilAsync(() => message.Text.StartsWith("Importación terminada", StringComparison.Ordinal));

                Assert.That(message.Text, Does.Contain("Filas leídas: 2. Incorporados: 1."));
                Assert.That(form.RejectedRows, Is.EqualTo("Fila 3: El RUT no es válido."));
                Capture(form, "PacientesForm-importacion");
                form.Close();
            });
        }
        finally
        {
            File.Delete(path);
        }

        Assert.That(await ScalarAsync<string>("SELECT nombre FROM pacientesL"), Is.EqualTo("FICTICIA PRUEBA ANA"));
    }

    [Test]
    public async Task ShouldDisableTheHistoryWithoutPermission()
    {
        await InsertPatientAsync("1", "PERSONA FICTICIA UNO", FirstRut);
        SignIn(Permission.Pacientes);

        RunOnUiThread(async () =>
        {
            var form = Factory().Create<PacientesForm>();
            form.Show();
            Find<TextBox>(form, "_documentTextBox").Text = FirstRut;
            await SearchAsync(form);
            await WaitUntilAsync(() => Find<Button>(form, "_editButton").Enabled);

            Assert.That(Find<Button>(form, "_historyButton").Enabled, Is.False);
            form.Close();
        });
    }

    private static async Task SearchAsync(Form form)
    {
        var button = Find<Button>(form, "_searchButton");
        await WaitUntilAsync(() => button.Enabled);
        button.PerformClick();
    }

    /// <summary>Ejecuta <paramref name="interact"/> cuando aparece el diálogo, dentro de su bucle modal.</summary>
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

    private static Task InsertPatientAsync(string id, string name, string document = "")
    {
        return InsertAsync("pacientesL", new
        {
            id,
            nombre = name,
            cedula = document,
            pasaporte = string.Empty,
            fingreso = string.Empty,
            propio = string.Empty,
        });
    }

    private static Task InsertRequestAsync(long unico, string exam, string status, string result)
    {
        // La tabla mensual de referencia tiene columnas obligatorias que aquí no importan.
        return ExecuteAsync(
            """
            DECLARE @columns nvarchar(max) = N'', @values nvarchar(max) = N'';
            SELECT @columns += N', ' + QUOTENAME(c.name),
                   @values += CASE WHEN TYPE_NAME(c.system_type_id) LIKE '%char' THEN N', N''''' ELSE N', 0' END
            FROM sys.columns c
            WHERE c.object_id = OBJECT_ID(N'dbo.peticionesL202402') AND c.is_nullable = 0 AND c.default_object_id = 0
              AND c.name NOT IN ('unico', 'linea', 'examen', 'estado', 'lineas', 'resultado1');
            DECLARE @sql nvarchar(max) =
                N'INSERT INTO dbo.peticionesL202402 (unico, linea, examen, estado, lineas, resultado1' + @columns
                + N') VALUES (@unico, 1, @exam, @status, 1, @result' + @values + N')';
            EXEC sp_executesql @sql,
                N'@unico bigint, @exam nvarchar(50), @status nvarchar(50), @result nvarchar(250)',
                @unico, @exam, @status, @result;
            """,
            new { unico, exam, status, result });
    }

    private IFormFactory Factory()
    {
        return _services.GetRequiredService<IFormFactory>();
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
        public string? Path { get; set; }

        public string? OpenFile(IWin32Window? owner, FileTypeFilter filter, string? initialDirectory = null) => Path;

        public string? SelectFolder(IWin32Window? owner, string? initialDirectory = null) => null;
    }

    /// <summary>Responde sin cuadros de mensaje a las preguntas de la importación.</summary>
    private sealed class UnattendedPacientesForm(
        IPacienteService patients,
        ISpreadsheetService spreadsheets,
        IFileDialogService fileDialogs,
        IAuthorizationService authorization,
        IFormFactory forms,
        ILogger<PacientesForm> logger)
        : PacientesForm(patients, spreadsheets, fileDialogs, authorization, forms, logger)
    {
        public string? RejectedRows { get; private set; }

        protected override bool ConfirmImport() => true;

        protected override void ShowRejectedRows(string detail) => RejectedRows = detail;
    }
}
