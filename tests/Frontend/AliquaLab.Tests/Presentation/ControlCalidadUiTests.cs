using System.Drawing.Imaging;
using System.Globalization;
using AliquaLab.Application;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.ControlCalidad.Dtos;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Services;
using AliquaLab.Infrastructure;
using AliquaLab.Infrastructure.Configuration;
using AliquaLab.Presentation;
using AliquaLab.Presentation.Common;
using AliquaLab.Presentation.Common.Dialogs;
using AliquaLab.Presentation.Features.ControlCalidad;
using AliquaLab.Presentation.Shell;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Ventanas de control de calidad en un hilo STA contra la base efímera, con lotes, exámenes y valores inventados.
/// La impresora de etiquetas y el visor de PDF son falsos; con <c>ALIQUALAB_CAPTURE_DIR</c> guarda una imagen de cada
/// ventana.
/// </summary>
[TestFixture]
public class ControlCalidadUiTests : LabDatabaseFixture
{
    private static readonly DateOnly Jan1 = new(2026, 1, 1);

    private ServiceProvider _services = null!;
    private FakeFileDialogs _fileDialogs = null!;
    private FakeViewer _viewer = null!;
    private FakePrinter _printer = null!;
    private IControlCalidadService _service = null!;
    private string _folder = null!;

    [SetUp]
    public async Task BuildApplicationAsync()
    {
        _folder = Directory.CreateTempSubdirectory("aliqualab-calidad-").FullName;
        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Services.AddLogging();
        builder.AddApplication();
        builder.AddInfrastructure();
        builder.AddPresentation();
        _fileDialogs = new FakeFileDialogs { Folder = _folder };
        _viewer = new FakeViewer();
        _printer = new FakePrinter();
        builder.Services.AddSingleton<IFileDialogService>(_fileDialogs);
        builder.Services.AddSingleton<IDocumentViewer>(_viewer);
        builder.Services.AddSingleton<ILabelPrinter>(_printer);

        var connectionString = ConnectionString;
        builder.Services.PostConfigure<DatabaseOptions>(options => options.ConnectionString = connectionString);
        _services = builder.Services.BuildServiceProvider(validateScopes: true);
        _service = _services.GetRequiredService<IControlCalidadService>();
        SignIn(Permission.ControlCalidad);

        await InsertExamAsync("EX1", "Glucosa Ficticia", "Gluc");
        await InsertExamAsync("EX2", "Urea Ficticia", "Urea");
        await InsertAsync("elementosdetL", new { numero = 2, codigo = "S1", nombre = "Sección Ficticia", selecto = 1 });
        await InsertAsync("parametrosgloL", new
        {
            laboratorio = "Laboratorio Ficticio", critico = 0, id = "1", pendientes = 0, acceso = 0, exclusiones = string.Empty,
            contenido = 0, resiguales = 0, eliminacion = 0, colinf = 0, encabezados = string.Empty, alcance = 0, separados = 0,
            externo = 0, preferencia = 12,
        });
        _services.GetRequiredService<ILookupService>().Invalidate();
    }

    [TearDown]
    public async Task DisposeApplicationAsync()
    {
        await _services.DisposeAsync();
        Directory.Delete(_folder, recursive: true);
    }

    [Test]
    public async Task ShouldAnalyzeASeriesAndExportItToExcelAndPdf()
    {
        await SeedSeriesAsync([100, 102, 98, 101, 99, 131, 100, 103, 97, 100, 101, 99]);

        RunOnUiThread(async () =>
        {
            using var form = NewForm();
            form.Show();
            var message = Find<Label>(form, "_messageLabel");
            await WaitUntilAsync(() => !form.IsBusy && Find<ComboBox>(form, "_section").Items.Count == 1);
            Assert.That(Find<Button>(form, "_excelButton").Enabled, Is.False);
            Assert.That(Find<Button>(form, "_pdfButton").Enabled, Is.False);

            SetPeriod(form);
            Find<Button>(form, "_prepare").PerformClick();
            await WaitUntilAsync(() => !form.IsBusy && Find<ComboBox>(form, "_series").Items.Count == 1);
            Assert.That(Find<ComboBox>(form, "_limit").Items, Has.Count.EqualTo(1));

            Find<Button>(form, "_analyze").PerformClick();
            var rows = Find<DataGridView>(form, "_rowsGrid");
            await WaitUntilAsync(() => !form.IsBusy && rows.Rows.Count == 12);

            var limits = Find<DataGridView>(form, "_limitsGrid");
            Assert.That(limits.Rows, Has.Count.EqualTo(8));
            Assert.That(limits.Rows[0].Cells[1].Value, Is.EqualTo("100.00"));
            Assert.That(Find<DataGridView>(form, "_summaryGrid").Rows[0].Cells[1].Value, Is.EqualTo("12"));
            Assert.That(rows.Rows[5].Cells[5].Value?.ToString(), Does.StartWith("excede"));
            Assert.That(rows.Rows[0].Cells[5].Value, Is.EqualTo("normal"));

            var chart = Find<LeveyJenningsChart>(form, "_chart");
            Assert.That(chart.Data, Is.Not.Null);
            Assert.That(chart.Data!.Points, Has.Count.EqualTo(12));
            Assert.That(chart.Data.Points.Count(p => p.Flagged), Is.EqualTo(1));
            Assert.That(ChartHasFlaggedMark(chart.Data), Is.True);
            Capture(form, "ControlCalidad");

            Find<Button>(form, "_excelButton").PerformClick();
            await WaitUntilAsync(() => !form.IsBusy && message.Text.StartsWith("Planilla generada", StringComparison.Ordinal));
            Find<Button>(form, "_pdfButton").PerformClick();
            await WaitUntilAsync(() => !form.IsBusy && _viewer.Opened is not null);
            Assert.That(message.Text, Is.EqualTo("Informe PDF generado."));

            form.Close();
        });

        var path = Directory.GetFiles(_folder, "*.xlsx").Single();
        var table = await _services.GetRequiredService<ISpreadsheetService>().ImportAsync(path, ControlCalidadReports.SheetName);
        var header = Enumerable.Range(0, table.Rows.Count).First(i => table.GetText(i, 0) == "N°");
        Assert.Multiple(() =>
        {
            Assert.That(table.Headers[0], Does.StartWith("Análisis Estadístico de Gluc Control Patológico"));
            Assert.That(table.GetText(0, 0), Does.StartWith("de Lote L200 entre el 01.01.2026"));
            Assert.That(table.Rows.Count - header - 1, Is.EqualTo(12));
            Assert.That(table.GetText(header + 6, 5), Does.StartWith("excede"));
            Assert.That(table.GetText(header + 6, 2), Is.EqualTo("131"));
        });

        Assert.That(File.ReadAllBytes(_viewer.Opened!).Take(4), Is.EqualTo("%PDF"u8.ToArray()));
    }

    [Test]
    public async Task ShouldUseTheFixedLimitAnalyzeByExamAndLoteAndGroupByDay()
    {
        await SeedSeriesAsync([100, 100, 100, 100]);
        await _service.SaveMeasurementAsync(new MedicionInput { Fecha = Jan1, Lote = "L200", Examen = "EX1", Valor = "110" });
        await _service.SaveLimitAsync(new LimiteInput
        {
            Lote = "L200", Examen = "EX1", Indice = 1, Desde = Jan1, Hasta = Jan1.AddDays(3), Muestras = "4", Sigla = "GLU",
            Media = "100", Desviacion = "5", Superior = "105", Inferior = "95",
        });

        RunOnUiThread(async () =>
        {
            using var form = NewForm();
            form.Show();
            await WaitUntilAsync(() => !form.IsBusy && Find<ComboBox>(form, "_exam").Items.Count == 2);
            SetPeriod(form);

            Find<ComboBox>(form, "_mode").SelectedIndex = 2;
            await WaitUntilAsync(() => !form.IsBusy && Find<ComboBox>(form, "_limit").Items.Count == 2);
            Assert.That(Find<Button>(form, "_prepare").Visible, Is.False);
            Find<RadioButton>(form, "_refLimit").Checked = true;
            Find<ComboBox>(form, "_limit").SelectedIndex = 1;
            Find<ComboBox>(form, "_grouping").SelectedIndex = 3;

            Find<Button>(form, "_analyze").PerformClick();
            var rows = Find<DataGridView>(form, "_rowsGrid");
            await WaitUntilAsync(() => !form.IsBusy && rows.Rows.Count == 4);

            // Con el resumen del día no se puede revisar: las filas no son mediciones.
            Assert.That(Find<Button>(form, "_reviewButton").Enabled, Is.False);
            Assert.That(Find<DataGridView>(form, "_limitsGrid").Rows[1].Cells[2].Value, Is.EqualTo("5"));
            Assert.That(rows.Rows[0].Cells[2].Value, Is.EqualTo("105.0"), "Promedio de 100 y 110.");

            Find<Button>(form, "_findDates").PerformClick();
            await WaitUntilAsync(() => !form.IsBusy && Find<Label>(form, "_messageLabel").Text.StartsWith("Mediciones entre", StringComparison.Ordinal));
            Assert.That(Find<DateTimePicker>(form, "_to").Value.Date, Is.EqualTo(new DateTime(2026, 1, 4)));
            form.Close();
        });

        await Task.CompletedTask;
    }

    [Test]
    public async Task ShouldDisableAndDeleteMeasurementsFromTheReview()
    {
        await SeedSeriesAsync([100, 101, 102, 103, 104]);

        RunOnUiThread(async () =>
        {
            using var form = NewForm();
            form.Show();
            await WaitUntilAsync(() => !form.IsBusy && Find<ComboBox>(form, "_alias").Items.Count == 1);
            SetPeriod(form);
            Find<ComboBox>(form, "_mode").SelectedIndex = 1;
            Find<Button>(form, "_prepare").PerformClick();
            await WaitUntilAsync(() => !form.IsBusy && Find<ComboBox>(form, "_series").Items.Count == 1);
            Find<Button>(form, "_analyze").PerformClick();
            var rows = Find<DataGridView>(form, "_rowsGrid");
            await WaitUntilAsync(() => !form.IsBusy && rows.Rows.Count == 5);

            var review = Find<Button>(form, "_reviewButton");
            review.PerformClick();
            Assert.That(Find<Label>(form, "_messageLabel").Text, Does.StartWith("Marque"));

            rows.Rows[0].Cells[7].Value = true;
            rows.Rows[1].Cells[8].Value = true;
            review.PerformClick();
            await WaitUntilAsync(() => !form.IsBusy && rows.Rows.Count == 3);
            Assert.That(Find<Label>(form, "_messageLabel").Text, Does.StartWith("Revisión aplicada: 1 deshabilitadas, 1 eliminadas."));
            form.Close();
        });

        var all = await _service.GetMeasurementsAsync(Jan1, Jan1.AddDays(30), MedicionFiltro.Todas);
        Assert.That(
            all.Select(m => (m.Valor, m.Habilitado)),
            Is.EqualTo(new[] { ("100", false), ("102", true), ("103", true), ("104", true) }));
    }

    [Test]
    public async Task ShouldReportErrorsWithoutBlockingTheWindow()
    {
        await _service.SaveLoteGroupAsync(NewGroup("L200", "EX1"));

        RunOnUiThread(async () =>
        {
            using var form = NewForm();
            form.Show();
            var message = Find<Label>(form, "_messageLabel");
            await WaitUntilAsync(() => !form.IsBusy && Find<ComboBox>(form, "_exam").Items.Count == 2);

            Find<Button>(form, "_analyze").PerformClick();
            Assert.That(message.Text, Is.EqualTo("Prepare las series y elija una."));

            Find<ComboBox>(form, "_mode").SelectedIndex = 2;
            await WaitUntilAsync(() => !form.IsBusy);
            Find<ComboBox>(form, "_exam").SelectedIndex = 1;
            Find<Button>(form, "_analyze").PerformClick();
            await WaitUntilAsync(() => !form.IsBusy && message.ForeColor == Color.Firebrick);
            Assert.That(message.Text, Is.Not.Empty);
            Assert.That(Find<DataGridView>(form, "_rowsGrid").Rows, Is.Empty);
            form.Close();
        });

        await Task.CompletedTask;
    }

    [Test]
    public async Task ShouldCreateRenameAndKeepLotesFromTheDialog()
    {
        RunOnUiThread(async () =>
        {
            using var dialog = new UnattendedLotesDialog(_service, Logger<LotesDialog>());
            dialog.Show();
            var message = Find<Label>(dialog, "_messageLabel");
            await WaitUntilAsync(() => !dialog.IsBusy && Find<ComboBox>(dialog, "_sectionBox").Items.Count == 1);

            Find<TextBox>(dialog, "_loteBox").Text = "L300";
            Find<TextBox>(dialog, "_aliasBox").Text = "Alias300";
            Find<ComboBox>(dialog, "_levelBox").Text = "Patológico";
            var exams = Find<DataGridView>(dialog, "_examsGrid");
            exams.Rows.Add("EX1", "GLU", "80", "120", "100", "10");
            exams.Rows.Add("EX2", "URE", "30", "50", "40", "5");
            Find<Button>(dialog, "_saveButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text == "Lote L300 guardado.");
            Capture(dialog, "ControlCalidadLotes");
            Assert.That(Find<DataGridView>(dialog, "_loteGrid").Rows, Has.Count.EqualTo(2));

            // Se quita un examen y se guarda el lote existente.
            exams.CurrentCell = exams.Rows[1].Cells[0];
            Find<Button>(dialog, "_removeButton").PerformClick();
            Find<Button>(dialog, "_saveButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text == "Lote L300 guardado.");

            Find<TextBox>(dialog, "_newNumberBox").Text = "L301";
            Find<Button>(dialog, "_renameButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text == "Lote L300 corregido a L301.");

            // Un lote repetido es un conflicto que se informa en la ventana.
            Find<Button>(dialog, "_newButton").PerformClick();
            Find<TextBox>(dialog, "_loteBox").Text = "L301";
            exams.Rows.Clear();
            exams.Rows.Add("EX1", "GLU", "80", "120", "100", "10");
            Find<Button>(dialog, "_saveButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.ForeColor == Color.Firebrick);
            dialog.Close();
        });

        var rows = await _service.GetLoteDefinitionsAsync(LoteFiltro.Todos);
        Assert.That(rows.Select(r => (r.Lote, r.Examen, r.Alias)), Is.EqualTo(new[] { ("L301", "EX1", "Alias300") }));
    }

    [Test]
    public async Task ShouldEnterResultsByLoteAndIndividually()
    {
        await _service.SaveLoteGroupAsync(NewGroup("L200", "EX1", "EX2"));

        RunOnUiThread(async () =>
        {
            using var dialog = new UnattendedControlesDialog(
                _service, TimeProvider.System, new ClinicalCalendar(), Logger<ControlesDialog>());
            dialog.Show();
            var message = Find<Label>(dialog, "_messageLabel");
            await WaitUntilAsync(() => !dialog.IsBusy && Find<ComboBox>(dialog, "_dayLote").Items.Count == 1);

            Find<DateTimePicker>(dialog, "_dayDate").Value = new DateTime(2026, 2, 3);
            Find<Button>(dialog, "_loadDayButton").PerformClick();
            var day = Find<DataGridView>(dialog, "_dayGrid");
            await WaitUntilAsync(() => !dialog.IsBusy && day.Rows.Count == 2);
            day.Rows[0].Cells[3].Value = "101";
            day.Rows[1].Cells[3].Value = "41";
            day.Rows[1].Cells[4].Value = "Reactivo nuevo";
            Capture(dialog, "ControlCalidadControles");
            Find<Button>(dialog, "_saveDayButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text.StartsWith("Resultados del lote L200", StringComparison.Ordinal));

            Find<TabControl>(dialog, "_tabs").SelectedIndex = 1;
            Find<DateTimePicker>(dialog, "_from").Value = new DateTime(2026, 1, 1);
            Find<DateTimePicker>(dialog, "_to").Value = new DateTime(2026, 12, 31);
            Find<Button>(dialog, "_listButton").PerformClick();
            var list = Find<DataGridView>(dialog, "_listGrid");
            await WaitUntilAsync(() => !dialog.IsBusy && list.Rows.Count == 2);

            list.Rows[0].Selected = true;
            list.CurrentCell = list.Rows[0].Cells[0];
            Find<TextBox>(dialog, "_editValue").Text = "55";
            Find<Button>(dialog, "_saveButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && (message.Text.StartsWith("Medición guardada", StringComparison.Ordinal) || message.ForeColor == Color.Firebrick));
            Assert.That(message.Text, Does.StartWith("Medición guardada"));

            list.Rows[1].Selected = true;
            list.CurrentCell = list.Rows[1].Cells[0];
            Find<Button>(dialog, "_deleteButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text == "Medición eliminada.");
            dialog.Close();
        });

        var rows = await _service.GetMeasurementsAsync(Jan1, new DateOnly(2026, 12, 31), MedicionFiltro.Todas);
        Assert.That(rows.Select(r => (r.Examen, r.Valor)), Is.EqualTo(new[] { ("EX1", "55") }));
    }

    [Test]
    public async Task ShouldCalculateSaveAndDeleteALimitAndTheDisplayPreference()
    {
        await SeedSeriesAsync([100, 102, 98, 101, 99, 100]);

        RunOnUiThread(async () =>
        {
            using var dialog = new UnattendedLimitesDialog(_service, Logger<LimitesDialog>());
            dialog.Show();
            var message = Find<Label>(dialog, "_messageLabel");
            await WaitUntilAsync(() => !dialog.IsBusy && Find<ComboBox>(dialog, "_lote").Items.Count == 1);

            Find<TextBox>(dialog, "_samples").Text = "5";
            Find<Button>(dialog, "_startButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text.StartsWith("Primer día", StringComparison.Ordinal));
            Assert.That(Find<DateTimePicker>(dialog, "_from").Value.Date, Is.EqualTo(new DateTime(2026, 1, 1)));
            Assert.That(Find<TextBox>(dialog, "_sigla").Text, Is.EqualTo("GLU"));

            Find<Button>(dialog, "_endButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text.StartsWith("Último día", StringComparison.Ordinal));
            Assert.That(Find<DateTimePicker>(dialog, "_to").Value.Date, Is.EqualTo(new DateTime(2026, 1, 5)));

            Find<Button>(dialog, "_calculateButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text.StartsWith("Calculado con 5", StringComparison.Ordinal));
            Assert.That(Find<TextBox>(dialog, "_mean").Text, Is.EqualTo("100.00"));
            Assert.That(Find<TextBox>(dialog, "_upper").Text, Is.Not.Empty);

            Find<TextBox>(dialog, "_index").Text = "1";
            Find<Button>(dialog, "_saveButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text == "Límite guardado.");
            var grid = Find<DataGridView>(dialog, "_grid");
            Assert.That(grid.Rows, Has.Count.EqualTo(1));
            Assert.That(grid.Rows[0].Cells[3].Value, Is.EqualTo("N5-GLU(01.01.2026-05.01.2026)"));
            Capture(dialog, "ControlCalidadLimites");

            Find<ComboBox>(dialog, "_sigmas").SelectedItem = "2";
            Find<ComboBox>(dialog, "_decimals").SelectedItem = "3";
            Find<Button>(dialog, "_savePreferenceButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text == "Preferencia guardada.");

            Find<Button>(dialog, "_deleteButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text == "Límite eliminado.");
            Assert.That(grid.Rows, Is.Empty);
            dialog.Close();
        });

        Assert.That(await _service.GetPreferenceAsync(), Is.EqualTo(new PreferenciaControl(2, 3)));
    }

    [Test]
    public async Task ShouldSaveBiasesAndAcceptedVariations()
    {
        RunOnUiThread(async () =>
        {
            using var dialog = new UnattendedSesgosDialog(
                _service, TimeProvider.System, new ClinicalCalendar(), Logger<SesgosDialog>());
            dialog.Show();
            var message = Find<Label>(dialog, "_messageLabel");
            await WaitUntilAsync(() => !dialog.IsBusy && Find<ComboBox>(dialog, "_biasExam").Items.Count == 2);

            Find<TextBox>(dialog, "_biasValue").Text = "1.5";
            Find<DateTimePicker>(dialog, "_biasStart").Value = new DateTime(2026, 1, 1);
            Find<Button>(dialog, "_biasSaveButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text == "Sesgo guardado.");
            Assert.That(Find<DataGridView>(dialog, "_biasGrid").Rows, Has.Count.EqualTo(1));

            Find<TabControl>(dialog, "_tabs").SelectedIndex = 1;
            Find<TextBox>(dialog, "_cvaMax").Text = "5";
            Find<TextBox>(dialog, "_errorMax").Text = "10";
            Find<TextBox>(dialog, "_cvbMin").Text = "2";
            Find<TextBox>(dialog, "_cvbMax").Text = "4";
            Find<Button>(dialog, "_refSaveButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text == "Variación aceptada guardada.");
            Assert.That(Find<DataGridView>(dialog, "_refGrid").Rows, Has.Count.EqualTo(1));
            Capture(dialog, "ControlCalidadSesgos");

            Find<Button>(dialog, "_refDeleteButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text == "Variación aceptada eliminada.");

            // El sesgo duplicado se rechaza con un mensaje en la ventana.
            Find<TabControl>(dialog, "_tabs").SelectedIndex = 0;
            Find<Button>(dialog, "_biasNewButton").PerformClick();
            Find<TextBox>(dialog, "_biasValue").Text = "2";
            Find<Button>(dialog, "_biasSaveButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.ForeColor == Color.Firebrick);
            dialog.Close();
        });

        Assert.That(await _service.GetReferencesAsync(), Is.Empty);
        Assert.That((await _service.GetBiasesAsync()).Single().Valor, Is.EqualTo("1.5"));
    }

    [Test]
    public async Task ShouldSaveProfilesAndLabelsAndPrintALabel()
    {
        RunOnUiThread(async () =>
        {
            using var dialog = new UnattendedPerfilesDialog(
                _service, _services.GetRequiredService<ICurrentSession>(), Logger<PerfilesDialog>());
            dialog.Show();
            var message = Find<Label>(dialog, "_messageLabel");
            var exams = Find<CheckedListBox>(dialog, "_profileExams");
            await WaitUntilAsync(() => !dialog.IsBusy && exams.Items.Count == 2);

            Find<TextBox>(dialog, "_profileName").Text = "Perfil Ficticio";
            exams.SetItemChecked(0, true);
            exams.SetItemChecked(1, true);
            Find<Button>(dialog, "_profileSaveButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text.StartsWith("Perfil PC", StringComparison.Ordinal));
            Assert.That(Find<DataGridView>(dialog, "_profileGrid").Rows[0].Cells[2].Value, Is.EqualTo(2));

            Find<TabControl>(dialog, "_tabs").SelectedIndex = 1;
            Find<TextBox>(dialog, "_labelLote").Text = "123";
            Find<Button>(dialog, "_suggestButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && Find<TextBox>(dialog, "_labelBarcode").Text.Length > 0);
            Assert.That(Find<TextBox>(dialog, "_labelBarcode").Text, Is.EqualTo("01000123"));

            Find<Button>(dialog, "_labelSaveButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text.StartsWith("Etiqueta EC", StringComparison.Ordinal));
            Capture(dialog, "ControlCalidadPerfiles");
            Find<Button>(dialog, "_labelPrintButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text.Contains("estación 01", StringComparison.Ordinal));
            dialog.Close();
        });

        Assert.That(_printer.Printed.Single().Barcode!.Value, Is.EqualTo("01000123"));
        await Task.CompletedTask;
    }

    [Test]
    public async Task ShouldSaveTheNumberingOfAnInstanceAndPrintItsLabel()
    {
        var profile = await _service.SaveProfileAsync(new PerfilControlInput(null, "Perfil Uno", ["EX1"]));
        await InsertAsync("instanciasdefL", new { instancia = 2, analizador = "Equipo Ficticio", numero = 1, perfil = string.Empty, adicional = string.Empty });

        RunOnUiThread(async () =>
        {
            using var dialog = new UnattendedNumerosDialog(
                _service, _services.GetRequiredService<ICurrentSession>(), Logger<NumerosControlesDialog>());
            dialog.Show();
            var message = Find<Label>(dialog, "_messageLabel");
            var grid = Find<DataGridView>(dialog, "_grid");
            await WaitUntilAsync(() => !dialog.IsBusy && grid.Rows.Count == 1);

            grid.Rows[0].Selected = true;
            grid.CurrentCell = grid.Rows[0].Cells[0];
            Find<TextBox>(dialog, "_control1").Text = "11";
            Find<TextBox>(dialog, "_control2").Text = "22";
            Find<TextBox>(dialog, "_control3").Text = "33";
            Find<ComboBox>(dialog, "_profile").SelectedIndex = 1;
            Find<Button>(dialog, "_saveButton").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text == "Números de controles guardados.");
            Assert.That(grid.Rows[0].Cells[5].Value, Is.EqualTo("Perfil Uno"));
            Capture(dialog, "ControlCalidadNumeros");

            Find<Button>(dialog, "_print2Button").PerformClick();
            await WaitUntilAsync(() => !dialog.IsBusy && message.Text.StartsWith("Etiqueta del control 2", StringComparison.Ordinal));
            dialog.Close();
        });

        Assert.That(_printer.Printed.Single().Barcode!.Value, Is.EqualTo("02000022"));
        Assert.That((await _service.GetNumberingAsync()).Single().Perfil, Is.EqualTo(profile));
    }

    [Test]
    public void ShouldShowTheStaticRules()
    {
        RunOnUiThread(async () =>
        {
            using var dialog = new ReglasDialog();
            dialog.Show();
            Assert.That(Find<TextBox>(dialog, "_textReglasdeWestgard").Text, Is.EqualTo(ReglasDialog.WestgardText));
            Assert.That(Find<TextBox>(dialog, "_textCusum").Text, Is.EqualTo(ReglasDialog.CusumText));
            Assert.That(Find<TextBox>(dialog, "_text6Sigma").Text, Is.EqualTo(ReglasDialog.SigmaText));
            Assert.That(Find<TextBox>(dialog, "_text6Sigma").ReadOnly, Is.True);
            Capture(dialog, "ControlCalidadReglas");
            Find<Button>(dialog, "_closeButton").PerformClick();
            await Task.CompletedTask;
        });
    }

    [Test]
    public void ShouldRegisterTheModuleAndItsDialogs()
    {
        var registrations = _services.GetServices<ModuleRegistration>();

        Assert.That(registrations.Any(r => r.Module == Modulo.ControlCalidad && r.FormType == typeof(ControlCalidadForm)), Is.True);

        RunOnUiThread(async () =>
        {
            var factory = _services.GetRequiredService<IFormFactory>();

            foreach (var type in new[]
            {
                typeof(LotesDialog), typeof(ControlesDialog), typeof(PerfilesDialog), typeof(LimitesDialog), typeof(SesgosDialog),
                typeof(NumerosControlesDialog), typeof(ReglasDialog),
            })
            {
                using var dialog = factory.Create(type);
                Assert.That(dialog, Is.InstanceOf(type));
            }

            await Task.CompletedTask;
        });
    }

    [Test]
    public void ShouldScaleTheChartAndRenderFlaggedPoints()
    {
        var data = new ChartData([new ChartPoint(100, false), new ChartPoint(140, true), new ChartPoint(60, false)], 100, 10, 2);
        var (min, max) = ChartScale.Range(data);

        Assert.Multiple(() =>
        {
            Assert.That(min, Is.LessThan(60));
            Assert.That(max, Is.GreaterThan(140));
            Assert.That(ChartScale.ToY(max, (min, max), 10, 100), Is.EqualTo(10).Within(1e-9));
            Assert.That(ChartScale.ToY(min, (min, max), 10, 100), Is.EqualTo(110).Within(1e-9));
            Assert.That(ChartScale.ToX(0, 3, 0, 300), Is.EqualTo(50).Within(1e-9));
            Assert.That(ChartScale.Range(new ChartData([new ChartPoint(5, false)], 5, 0, 1)).Max, Is.GreaterThan(5));
            Assert.That(ChartHasFlaggedMark(data), Is.True);
            Assert.That(ChartHasFlaggedMark(new ChartData([new ChartPoint(100, false), new ChartPoint(101, false)], 100, 10, 1)), Is.False);
        });
    }

    [Test]
    public async Task ShouldBuildTheSpreadsheetAndAMultiPagePdf()
    {
        await _service.SaveLoteGroupAsync(NewGroup("L200", "EX1"));

        for (var i = 0; i < 120; i++)
        {
            await _service.SaveMeasurementAsync(new MedicionInput
            {
                Fecha = Jan1.AddDays(i % 28), Lote = "L200", Examen = "EX1", Valor = (95 + (i % 11)).ToString(CultureInfo.InvariantCulture),
            });
        }

        var analysis = await _service.AnalyzeAsync(new AnalisisRequest
        {
            Examen = "EX1", Lote = "L200", Desde = Jan1, Hasta = Jan1.AddDays(40), Referencia = ReferenciaEstadistica.Medidas,
        });
        var report = new ControlReport(analysis, Jan1, Jan1.AddDays(40), ReferenciaEstadistica.Medidas, AgrupacionDiaria.Todas);

        var table = ControlCalidadReports.BuildTable(report);
        var document = ControlCalidadReports.BuildDocument(report);

        Assert.Multiple(() =>
        {
            Assert.That(report.ReferenceName, Is.EqualTo("Variables"));
            Assert.That(table.Headers, Has.Count.EqualTo(7));
            Assert.That(table.Rows.Count(r => r.Count == 7 && r[0] is int), Is.EqualTo(120));
            Assert.That(document.Pages.Count, Is.GreaterThan(2));
            Assert.That(document.Pages.All(p => p.Elements.Count > 0), Is.True);
            Assert.That(document.Title, Does.Not.Contain("Ficticia"));
            Assert.That(report.FileName, Is.EqualTo("control_EX1_L200_20260101_20260210"));
        });

        var pdf = await _services.GetRequiredService<IPdfService>().CreateAsync(document);
        Assert.That(File.ReadAllBytes(pdf).Take(4), Is.EqualTo("%PDF"u8.ToArray()));
    }

    private static bool ChartHasFlaggedMark(ChartData data)
    {
        using var bitmap = new Bitmap(400, 240);
        using (var graphics = Graphics.FromImage(bitmap))
        {
            LeveyJenningsChart.Draw(graphics, new Rectangle(0, 0, 400, 240), data, SystemFonts.DefaultFont);
        }

        // Las líneas de ±3S son finas: un punto marcado es un relleno rojo de al menos 3 x 3 píxeles.
        for (var y = 3; y < bitmap.Height - 3; y++)
        {
            for (var x = 3; x < bitmap.Width - 3; x++)
            {
                var solid = true;

                for (var dy = -1; dy <= 1 && solid; dy++)
                {
                    for (var dx = -1; dx <= 1 && solid; dx++)
                    {
                        var c = bitmap.GetPixel(x + dx, y + dy);
                        solid = c.R > 180 && c.G < 90 && c.B < 90;
                    }
                }

                if (solid)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static ILogger<T> Logger<T>()
    {
        return NullLogger<T>.Instance;
    }

    private static void SetPeriod(Form form)
    {
        Find<DateTimePicker>(form, "_from").Value = new DateTime(2026, 1, 1);
        Find<DateTimePicker>(form, "_to").Value = new DateTime(2026, 1, 31);
    }

    private UnattendedForm NewForm()
    {
        return new UnattendedForm(
            _service,
            _services.GetRequiredService<ISpreadsheetService>(),
            _services.GetRequiredService<IPdfService>(),
            _viewer,
            _fileDialogs,
            _services.GetRequiredService<IFormFactory>(),
            TimeProvider.System,
            new ClinicalCalendar(),
            Logger<ControlCalidadForm>());
    }

    private static LoteGrupoInput NewGroup(string lote, params string[] exams)
    {
        return new LoteGrupoInput
        {
            Lote = lote,
            Alias = "Alias" + lote[1..],
            Nivel = "Patológico",
            Seccion = "S1",
            Nuevo = true,
            Examenes = exams.Select(e => new LoteGrupoExamen(e, e == "EX1" ? "GLU" : "URE", "80", "120", "100", "10")).ToList(),
        };
    }

    private async Task SeedSeriesAsync(double[] values)
    {
        await _service.SaveLoteGroupAsync(NewGroup("L200", "EX1"));

        for (var i = 0; i < values.Length; i++)
        {
            await _service.SaveMeasurementAsync(new MedicionInput
            {
                Fecha = Jan1.AddDays(i),
                Lote = "L200",
                Examen = "EX1",
                Valor = values[i].ToString(CultureInfo.InvariantCulture),
            });
        }
    }

    private static Task InsertExamAsync(string code, string name, string compact)
    {
        return InsertAsync("examenesdefL", new
        {
            codigo = code,
            nombre = name,
            compacto = compact,
            generico = code,
            tipo = "P",
            valorizado = 1,
            habilitado = 1,
            controlable = 1,
            seccion = "S1",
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

        Directory.CreateDirectory(directory);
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
        public string? Folder { get; set; }

        public string? OpenFile(IWin32Window? owner, FileTypeFilter filter, string? initialDirectory = null) => null;

        public string? SelectFolder(IWin32Window? owner, string? initialDirectory = null) => Folder;
    }

    private sealed class FakeViewer : IDocumentViewer
    {
        public string? Opened { get; private set; }

        public void Open(string path) => Opened = path;
    }

    private sealed class FakePrinter : ILabelPrinter
    {
        public List<LabelContent> Printed { get; } = [];

        public Task PrintAsync(string station, IReadOnlyList<LabelContent> labels, CancellationToken cancellationToken = default)
        {
            Printed.AddRange(labels);
            return Task.CompletedTask;
        }
    }

    private sealed class UnattendedForm(
        IControlCalidadService service,
        ISpreadsheetService spreadsheets,
        IPdfService pdf,
        IDocumentViewer viewer,
        IFileDialogService fileDialogs,
        IFormFactory forms,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        ILogger<ControlCalidadForm> logger)
        : ControlCalidadForm(service, spreadsheets, pdf, viewer, fileDialogs, forms, timeProvider, calendar, logger)
    {
        protected override bool Confirm(string title, string message) => true;
    }

    private sealed class UnattendedLotesDialog(IControlCalidadService service, ILogger<LotesDialog> logger)
        : LotesDialog(service, logger)
    {
        protected override bool Confirm(string title, string message) => true;
    }

    private sealed class UnattendedControlesDialog(
        IControlCalidadService service, TimeProvider timeProvider, ClinicalCalendar calendar, ILogger<ControlesDialog> logger)
        : ControlesDialog(service, timeProvider, calendar, logger)
    {
        protected override bool Confirm(string title, string message) => true;
    }

    private sealed class UnattendedLimitesDialog(IControlCalidadService service, ILogger<LimitesDialog> logger)
        : LimitesDialog(service, logger)
    {
        protected override bool Confirm(string title, string message) => true;
    }

    private sealed class UnattendedSesgosDialog(
        IControlCalidadService service, TimeProvider timeProvider, ClinicalCalendar calendar, ILogger<SesgosDialog> logger)
        : SesgosDialog(service, timeProvider, calendar, logger)
    {
        protected override bool Confirm(string title, string message) => true;
    }

    private sealed class UnattendedPerfilesDialog(IControlCalidadService service, ICurrentSession session, ILogger<PerfilesDialog> logger)
        : PerfilesDialog(service, session, logger)
    {
        protected override bool Confirm(string title, string message) => true;
    }

    private sealed class UnattendedNumerosDialog(
        IControlCalidadService service, ICurrentSession session, ILogger<NumerosControlesDialog> logger)
        : NumerosControlesDialog(service, session, logger)
    {
        protected override bool Confirm(string title, string message) => true;
    }
}
