using System.Drawing.Imaging;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.TomaMuestras.Dtos;
using AliquaLab.Presentation.Features.TomaMuestras;
using Microsoft.Extensions.Logging.Abstractions;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Ventana de toma de muestras en un hilo STA con un servicio falso y datos inventados. Con la variable de entorno
/// <c>ALIQUALAB_CAPTURE_DIR</c> guarda una imagen.
/// </summary>
[TestFixture]
public class TomaMuestrasUiTests
{
    [Test]
    public void ShouldReadTheTubesAndRegisterTheSampling()
    {
        var service = new FakeService();

        RunOnUiThread(async () =>
        {
            using var form = NewForm(service);
            form.Show();
            var save = Find<Button>(form, "_saveButton");
            var samples = Find<DataGridView>(form, "_samplesGrid");
            var message = Find<Label>(form, "_messageLabel");
            Assert.That(save.Enabled, Is.False);

            await form.ReadAsync("SA000001");
            await WaitUntilAsync(() => save.Enabled);
            Assert.That(samples.Rows[0].Cells[2].Value, Is.EqualTo("tomando"));
            Assert.That(samples.Rows[1].Cells[2].Value, Is.EqualTo(string.Empty));

            await form.ReadAsync("OR000001");
            Assert.That(samples.Rows[1].Cells[2].Value, Is.EqualTo("tomando"));

            await form.ReadAsync("SA000002");
            Assert.That(message.Text, Does.Contain("no corresponde"));
            Assert.That(service.Searches, Is.EqualTo(1));
            Capture(form, "TomaMuestras");

            save.PerformClick();
            await WaitUntilAsync(() => service.Registered is not null && !form.IsBusy);
            Assert.Multiple(() =>
            {
                Assert.That(service.Registered!.Unico, Is.EqualTo(7));
                Assert.That(samples.Rows, Is.Empty);
                Assert.That(save.Enabled, Is.False);
                Assert.That(message.Text, Is.EqualTo("Toma de muestra de la orden N° 1 grabada."));
            });

            form.Close();
        });
    }

    [Test]
    public void ShouldShowTheErrorOfAnUnknownBarcode()
    {
        var service = new FakeService { Failure = new NotFoundException("No se encontró una orden.") };

        RunOnUiThread(async () =>
        {
            using var form = NewForm(service);
            form.Show();
            await WaitUntilAsync(() => !form.IsBusy);

            await form.ReadAsync("SA000009");

            Assert.Multiple(() =>
            {
                Assert.That(Find<Label>(form, "_messageLabel").Text, Is.EqualTo("No se encontró una orden."));
                Assert.That(Find<Button>(form, "_saveButton").Enabled, Is.False);
            });

            form.Close();
        });
    }

    private static UnattendedForm NewForm(ITomaMuestrasService service)
    {
        return new UnattendedForm(service);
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

    private sealed class UnattendedForm(ITomaMuestrasService service) : TomaMuestrasForm(
        service, TimeProvider.System, new ClinicalCalendar(), NullLogger<TomaMuestrasForm>.Instance)
    {
        /// <summary>Lo que hace el lector: escribir el código y pulsar Enter.</summary>
        public Task ReadAsync(string code)
        {
            Find<TextBox>(this, "_barcodeText").Text = code;
            return ReadBarcodeAsync();
        }
    }

    private sealed class FakeService : ITomaMuestrasService
    {
        public Exception? Failure { get; init; }

        public int Searches { get; private set; }

        public RegistroTomaInput? Registered { get; private set; }

        public Task<TomaOrdenDto> FindByBarcodeAsync(
            string barcode, DateOnly attentionDate, CancellationToken cancellationToken = default)
        {
            Searches++;

            return Failure is not null
                ? Task.FromException<TomaOrdenDto>(Failure)
                : Task.FromResult(new TomaOrdenDto
                {
                    Unico = 7,
                    Numero = 1,
                    FechaAtencion = attentionDate,
                    Paciente = "Paciente Ficticio",
                    Documento = "11.111.111-1",
                    Sexo = "F",
                    Edad = "30 años",
                    Datos = [new DatoOrdenDto("Procedencia", "Central")],
                    Examenes = [new ExamenTomaDto(1, "Examen Uno", "Química")],
                    Muestras = [new MuestraDto("SA000001", "Suero"), new MuestraDto("OR000001", "Orina")],
                });
        }

        public Task RegisterAsync(RegistroTomaInput input, CancellationToken cancellationToken = default)
        {
            Registered = input;
            return Task.CompletedTask;
        }
    }
}
