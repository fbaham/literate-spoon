using System.Drawing.Imaging;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Recepcion.Dtos;
using AliquaLab.Presentation.Features.Recepcion;
using Microsoft.Extensions.Logging.Abstractions;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Ventana de recepción en un hilo STA con un servicio falso y datos inventados. Con la variable de entorno
/// <c>ALIQUALAB_CAPTURE_DIR</c> guarda una imagen.
/// </summary>
[TestFixture]
public class RecepcionUiTests
{
    [Test]
    public void ShouldReadATubeAndRegisterItsReception()
    {
        var service = new FakeService();

        RunOnUiThread(async () =>
        {
            using var form = new UnattendedForm(service);
            form.Show();
            await WaitUntilAsync(() => Find<DataGridView>(form, "_conditionsGrid").Rows.Count == 1 && !form.IsBusy);
            var apply = Find<Button>(form, "_applyButton");
            var accept = Find<Button>(form, "_acceptButton");
            var pending = Find<DataGridView>(form, "_pendingGrid");
            var processed = Find<DataGridView>(form, "_processedGrid");
            var batch = Find<DataGridView>(form, "_batchGrid");
            var message = Find<Label>(form, "_messageLabel");

            apply.PerformClick();
            await WaitUntilAsync(() => pending.Rows.Count == 2 && !form.IsBusy);
            Assert.That(processed.Rows, Has.Count.EqualTo(2));

            Find<CheckBox>(form, "_onlyRejected").Checked = true;
            Assert.That(processed.Rows, Has.Count.EqualTo(1));

            form.Read("ZZ000009");
            Assert.That(message.Text, Does.Contain("no está incluido"));

            form.Read("SA000001");
            Assert.Multiple(() =>
            {
                Assert.That(batch.Rows, Has.Count.EqualTo(1));
                Assert.That(batch.Rows[0].Cells[2].Value, Is.EqualTo("Recepcionado"));
                Assert.That(pending.Rows, Has.Count.EqualTo(1));
                Assert.That(apply.Enabled, Is.False);
            });
            Capture(form, "Recepcion");

            accept.PerformClick();
            await WaitUntilAsync(() => service.Received is not null && !form.IsBusy);
            Assert.Multiple(() =>
            {
                Assert.That(
                    service.Received!.Tubos,
                    Is.EqualTo(new[] { new TuboRecibido(7, "SA000001", "Recepcionado") }));
                Assert.That(service.Received!.AgregarComentario, Is.True);
                Assert.That(batch.Rows, Is.Empty);
                Assert.That(message.Text, Is.EqualTo("Muestras grabadas: 1."));
                // Sin permiso de administrador ni de envío web.
                Assert.That(Find<Button>(form, "_createButton").Enabled, Is.False);
                Assert.That(Find<Button>(form, "_sendButton").Enabled, Is.False);
            });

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

    private sealed class UnattendedForm(IRecepcionService service) : RecepcionForm(
        service, TimeProvider.System, new ClinicalCalendar(), NullLogger<RecepcionForm>.Instance)
    {
        /// <summary>Lo que hace el lector: escribir el código y pulsar Enter.</summary>
        public void Read(string code)
        {
            Find<TextBox>(this, "_barcodeText").Text = code;
            AddBarcode();
        }

        protected override bool Confirm(string question) => true;
    }

    private sealed class FakeService : IRecepcionService
    {
        public RecepcionInput? Received { get; private set; }

        public Task<OpcionesRecepcion> GetOptionsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new OpcionesRecepcion([new LookupItem("01", "Central")], [], false, false));

        public Task<ListadoRecepcion> ListAsync(
            RecepcionFiltro filter, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ListadoRecepcion(
                [new TuboDto(7, 1, "SA000001", "Suero", ""), new TuboDto(7, 1, "OR000001", "Orina", "")],
                [new TuboDto(8, 2, "SA000002", "Suero", "Recepcionado"), new TuboDto(9, 3, "SA000003", "Suero", "Hemolizada")]));

        public Task<ResultadoRecepcion> ReceiveAsync(
            RecepcionInput input, CancellationToken cancellationToken = default)
        {
            Received = input;
            return Task.FromResult(new ResultadoRecepcion(input.Tubos.Count, 0, []));
        }

        public Task<int> SendRejectionsAsync(RecepcionFiltro filter, CancellationToken cancellationToken = default) =>
            Task.FromResult(0);

        public Task<IReadOnlyList<CondicionDto>> GetConditionsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CondicionDto>>([new CondicionDto("H", "Hemolizada")]);

        public Task SaveConditionAsync(
            CondicionDto condition, bool isNew, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task DeleteConditionAsync(string code, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }
}
