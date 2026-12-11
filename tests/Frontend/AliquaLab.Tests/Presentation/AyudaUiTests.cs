using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Features.Ayuda.Models;
using AliquaLab.Application.Features.Ayuda.Services;
using AliquaLab.Presentation.Features.Ayuda;
using Microsoft.Extensions.Logging.Abstractions;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>Ventana de ayuda en un hilo STA con servicio falso (nunca abre un visor real).</summary>
[TestFixture]
public class AyudaUiTests
{
    [Test]
    public void ShouldListManualsAndOpenTheSelectedOne()
    {
        var service = new FakeHelp(new AyudaInfo("1.2.3", @"X:\manuales", true,
            [new ManualInfo("Guia", @"X:\manuales\guia.pdf", 4096), new ManualInfo("Manual", @"X:\manuales\manual.pdf", 100)]));

        RunOnUiThread(async () =>
        {
            using var form = new AyudaForm(service, NullLogger<AyudaForm>.Instance);
            form.Show();
            var list = Find<ListBox>(form, "_manuals");
            await WaitUntilAsync(() => list.Items.Count == 2 && !form.IsBusy);

            Assert.That(Find<Label>(form, "_versionLabel").Text, Does.Contain("1.2.3"));
            Assert.That(Find<Label>(form, "_folderLabel").Text, Does.Contain(@"X:\manuales"));
            Assert.That(Find<Button>(form, "_openButton").Enabled, Is.True);

            list.SelectedIndex = 1;
            Find<Button>(form, "_openButton").PerformClick();
            Assert.That(service.Opened, Is.EqualTo(@"X:\manuales\manual.pdf"));

            form.Close();
        });
    }

    [Test]
    public void ShouldWarnWhenThereAreNoManuals()
    {
        var service = new FakeHelp(new AyudaInfo("1.0.0", @"X:\nada", false, []));

        RunOnUiThread(async () =>
        {
            using var form = new AyudaForm(service, NullLogger<AyudaForm>.Instance);
            form.Show();
            var message = Find<Label>(form, "_messageLabel");
            await WaitUntilAsync(() => message.Text.Length > 0 && !form.IsBusy);

            Assert.That(message.Text, Does.Contain("Help:ManualsPath"));
            Assert.That(Find<Button>(form, "_openButton").Enabled, Is.False);

            form.Close();
        });
    }

    [Test]
    public void ShouldShowTheViewerErrorWithoutClosing()
    {
        var service = new FakeHelp(new AyudaInfo("1.0.0", @"X:\m", true, [new ManualInfo("Guia", @"X:\m\guia.pdf", 1)]))
        {
            Fail = new NotFoundException("No se encontró el archivo \"guia.pdf\"."),
        };

        RunOnUiThread(async () =>
        {
            using var form = new AyudaForm(service, NullLogger<AyudaForm>.Instance);
            form.Show();
            await WaitUntilAsync(() => Find<ListBox>(form, "_manuals").Items.Count == 1 && !form.IsBusy);

            Find<Button>(form, "_openButton").PerformClick();
            Assert.That(Find<Label>(form, "_messageLabel").Text, Does.Contain("guia.pdf"));
            Assert.That(form.IsDisposed, Is.False);

            form.Close();
        });
    }

    private static T Find<T>(Control parent, string name)
        where T : Control
    {
        return (T)parent.Controls.Find(name, searchAllChildren: true).Single();
    }

    private sealed class FakeHelp(AyudaInfo info) : IAyudaService
    {
        public string? Opened { get; private set; }

        public Exception? Fail { get; init; }

        public AyudaInfo GetInfo() => info;

        public void Open(string fullPath)
        {
            if (Fail is not null)
            {
                throw Fail;
            }

            Opened = fullPath;
        }
    }
}
