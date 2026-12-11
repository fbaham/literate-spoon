using System.Drawing.Imaging;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Intercambios.Dtos;
using AliquaLab.Presentation.Common.Dialogs;
using AliquaLab.Presentation.Features.Intercambios;
using Microsoft.Extensions.Logging.Abstractions;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Ventanas de transferencias e intercambios en un hilo STA con servicios falsos. Con la variable de entorno
/// <c>ALIQUALAB_CAPTURE_DIR</c> guarda imágenes.
/// </summary>
[TestFixture]
public class IntercambiosUiTests
{
    [Test]
    public void ShouldListExportAndImportOrders()
    {
        var service = new FakeTransfers();

        RunOnUiThread(async () =>
        {
            using var form = new UnattendedTransfers(service);
            form.Show();
            await WaitUntilAsync(() => Find<ComboBox>(form, "_center").Items.Count == 2 && !form.IsBusy);
            var export = Find<Button>(form, "_exportButton");
            var message = Find<Label>(form, "_messageLabel");
            Assert.That(export.Enabled, Is.False);

            Find<Button>(form, "_applyButton").PerformClick();
            await WaitUntilAsync(() => export.Enabled && !form.IsBusy);
            Assert.That(Find<DataGridView>(form, "_grid").Rows, Has.Count.EqualTo(1));

            export.PerformClick();
            await WaitUntilAsync(() => message.Text == "Órdenes exportadas: 1." && !form.IsBusy);

            Find<Button>(form, "_importButton").PerformClick();
            await WaitUntilAsync(() => Find<ListBox>(form, "_rejected").Items.Count == 1 && !form.IsBusy);
            Assert.That(message.Text, Does.StartWith("Órdenes importadas: 2. Ya existían: 3."));
            Capture(form, "Transferencias");

            form.Close();
        });
    }

    [Test]
    public void ShouldExportDefinitionsAndDisableImportWithoutPermission()
    {
        var service = new FakeExchanges();

        RunOnUiThread(async () =>
        {
            using var form = new UnattendedExchanges(service);
            form.Show();
            var log = Find<ListBox>(form, "_log");
            Assert.That(Find<Button>(form, "_importButton").Enabled, Is.False);

            Find<CheckedListBox>(form, "_categories").SetItemChecked(1, true);
            Find<Button>(form, "_exportButton").PerformClick();
            await WaitUntilAsync(() => log.Items.Count == 1 && !form.IsBusy);
            Assert.That(service.Requested, Is.EqualTo(new[] { CategoriaExportacion.Centros }));
            Capture(form, "Intercambios");

            form.Close();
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

    private sealed class UnattendedTransfers(ITransferenciaService service) : TransferenciasForm(
        service, new NoDialogs(), TimeProvider.System, new ClinicalCalendar(),
        NullLogger<TransferenciasForm>.Instance)
    {
        protected override bool Confirm(string question) => true;
    }

    private sealed class UnattendedExchanges(IIntercambioService service) : IntercambiosForm(
        service, new NoDialogs(), NullLogger<IntercambiosForm>.Instance)
    {
        protected override bool Confirm(string question) => true;
    }

    private sealed class NoDialogs : IFileDialogService
    {
        public string? OpenFile(IWin32Window? owner, FileTypeFilter filter, string? initialDirectory = null) => null;

        public string? SelectFolder(IWin32Window? owner, string? initialDirectory = null) => null;
    }

    private sealed class FakeTransfers : ITransferenciaService
    {
        public Task<IReadOnlyList<LookupItem>> GetCentersAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<LookupItem>>([new LookupItem("01", "Central")]);

        public Task<IReadOnlyList<OrdenTransferible>> ListAsync(
            TransferenciaFiltro filter, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<OrdenTransferible>>(
                [new OrdenTransferible(7, "202612", 1, "15.12.2026", "PERSONA DE PRUEBA", 2)]);

        public Task<int> ExportAsync(
            IReadOnlyList<OrdenTransferible> orders, string folder, CancellationToken cancellationToken = default) =>
            Task.FromResult(orders.Count);

        public Task<ResultadoTransferencia> ImportAsync(
            string folder, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ResultadoTransferencia(2, 3, ["Orden 6 del archivo: sin fecha."]));
    }

    private sealed class FakeExchanges : IIntercambioService
    {
        public IReadOnlyCollection<CategoriaExportacion>? Requested { get; private set; }

        public bool CanImport => false;

        public Task<IReadOnlyList<string>> ExportAsync(
            IReadOnlyCollection<CategoriaExportacion> categories,
            string folder,
            CancellationToken cancellationToken = default)
        {
            Requested = categories;
            return Task.FromResult<IReadOnlyList<string>>(["elementosdet1.lab"]);
        }

        public Task<ResultadoImportacion> ImportAsync(
            CategoriaImportacion category, string path, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ResultadoImportacion(0, 0, []));
    }
}
