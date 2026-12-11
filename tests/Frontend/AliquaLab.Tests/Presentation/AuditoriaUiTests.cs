using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Models;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Auditoria.Dtos;
using AliquaLab.Presentation.Features.Auditoria;
using Microsoft.Extensions.Logging.Abstractions;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>Ventana del registro de sesiones y acciones en un hilo STA con servicios falsos y datos inventados.</summary>
[TestFixture]
public class AuditoriaUiTests
{
    [Test]
    public void ShouldShowSessionsByStationAndPrintTheShownActions()
    {
        var service = new FakeAudit();
        var viewer = new FakeViewer();

        RunOnUiThread(async () =>
        {
            using var form = new AuditoriaSesionesForm(
                service, viewer, TimeProvider.System, new ClinicalCalendar(), NullLogger<AuditoriaSesionesForm>.Instance);
            form.Show();
            await WaitUntilAsync(() => Find<ComboBox>(form, "_user").Items.Count == 2 && !form.IsBusy);
            Assert.That(Find<ComboBox>(form, "_station").Items, Has.Count.EqualTo(2));
            Assert.That(Find<ComboBox>(form, "_action").Items, Has.Count.EqualTo(2));
            Assert.That(Find<Button>(form, "_printButton").Enabled, Is.False);

            Find<Button>(form, "_sessionsButton").PerformClick();
            var sessions = Find<DataGridView>(form, "_sessionsGrid");
            await WaitUntilAsync(() => sessions.Columns.Count == 1 && !form.IsBusy);
            Assert.That(sessions.Rows[0].Cells[0].Value, Is.EqualTo("08:30 Ana Prueba"));
            Assert.That(sessions.Rows[0].Cells[0].Style.BackColor, Is.EqualTo(Color.LightGreen));

            Find<TabControl>(form, "_tabs").SelectedIndex = 1;
            Find<ComboBox>(form, "_user").SelectedIndex = 1;
            Find<Button>(form, "_actionsButton").PerformClick();
            var actions = Find<DataGridView>(form, "_actionsGrid");
            await WaitUntilAsync(() => actions.Rows.Count == 1 && !form.IsBusy);
            Assert.That(service.LastFilter!.Usuario, Is.EqualTo("U01"));
            Assert.That(service.LastFilter.Estacion, Is.Null);

            var print = Find<Button>(form, "_printButton");
            Assert.That(print.Enabled, Is.True);
            Find<CheckBox>(form, "_detail").Checked = true;
            print.PerformClick();
            await WaitUntilAsync(() => viewer.Opened == "reporte.pdf" && !form.IsBusy);
            Assert.That(service.ReportDetail, Is.True);

            form.Close();
        });
    }

    [Test]
    public void ShouldWarnWhenTheResultIsTruncated()
    {
        var service = new FakeAudit { Truncated = true };

        RunOnUiThread(async () =>
        {
            using var form = new AuditoriaSesionesForm(
                service, new FakeViewer(), TimeProvider.System, new ClinicalCalendar(),
                NullLogger<AuditoriaSesionesForm>.Instance);
            form.Show();
            await WaitUntilAsync(() => Find<ComboBox>(form, "_user").Items.Count == 2 && !form.IsBusy);

            Find<TabControl>(form, "_tabs").SelectedIndex = 1;
            Find<Button>(form, "_actionsButton").PerformClick();
            var message = Find<Label>(form, "_messageLabel");
            await WaitUntilAsync(() => message.Text.StartsWith("Se muestran los primeros", StringComparison.Ordinal));

            form.Close();
        });
    }

    private static T Find<T>(Control parent, string name)
        where T : Control
    {
        return (T)parent.Controls.Find(name, searchAllChildren: true).Single();
    }

    private sealed class FakeViewer : IDocumentViewer
    {
        public string? Opened { get; private set; }

        public void Open(string path) => Opened = path;
    }

    private sealed class FakeAudit : IAuditoriaService
    {
        public bool Truncated { get; init; }

        public FiltroAcciones? LastFilter { get; private set; }

        public bool? ReportDetail { get; private set; }

        public Task<AuditoriaOpciones> GetOptionsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new AuditoriaOpciones(
                [new LookupItem("U01", "Ana Prueba")],
                [new LookupItem("01", "Recepción")],
                ["Ingreso de Orden"]));

        public Task<IReadOnlyList<IngresosEstacion>> GetSessionsAsync(
            DateOnly day, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<IngresosEstacion>>(
            [
                new IngresosEstacion("01",
                [
                    new IngresoSesion("01", "U01", "Ana Prueba", 0, new DateTime(2026, 12, 11, 8, 30, 0),
                        CondicionSesion.Activa, false),
                ]),
            ]);

        public Task<ResultadoAcciones> GetActionsAsync(FiltroAcciones filter, CancellationToken cancellationToken = default)
        {
            LastFilter = filter;

            return Task.FromResult(new ResultadoAcciones(
                [new RegistroAccion(new DateOnly(2026, 12, 11), "08:30", "Ingreso de Orden", "x", "U01", "Ana Prueba", "01", 1)],
                Truncated));
        }

        public Task<string> CreateReportAsync(
            IReadOnlyList<RegistroAccion> records, bool includeDetail, CancellationToken cancellationToken = default)
        {
            ReportDetail = includeDetail;
            return Task.FromResult("reporte.pdf");
        }
    }
}
