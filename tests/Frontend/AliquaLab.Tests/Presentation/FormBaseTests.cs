using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Presentation.Common;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>Carga, indicador de ocupado, cancelación y errores de <see cref="FormBase"/> en un hilo STA.</summary>
[TestFixture]
public class FormBaseTests
{
    [Test]
    public void ShouldLoadWhenShownAndShowTheBusyIndicatorMeanwhile()
    {
        RunOnUiThread(async () =>
        {
            using var form = new ProbeForm();
            var gate = new TaskCompletionSource();
            form.Loader = _ => gate.Task;

            form.Show();
            await WaitUntilAsync(() => form.IsBusy);
            var indicator = form.Controls.Find("_busyIndicator", searchAllChildren: false).Single();

            Assert.Multiple(() =>
            {
                Assert.That(indicator.Visible, Is.True);
                Assert.That(form.UseWaitCursor, Is.True);
            });
            Assert.That(await form.Run(_ => Task.CompletedTask), Is.False, "No se admite otra operación a la vez.");

            gate.SetResult();
            await WaitUntilAsync(() => !form.IsBusy);

            Assert.Multiple(() =>
            {
                Assert.That(indicator.Visible, Is.False);
                Assert.That(form.UseWaitCursor, Is.False);
                Assert.That(form.BusyChanges, Is.EqualTo(new[] { true, false }));
                Assert.That(form.Errors, Is.Empty);
            });
        });
    }

    [Test]
    public void ShouldCancelTheLoadWithoutShowingAnErrorWhenClosed()
    {
        RunOnUiThread(async () =>
        {
            var form = new ProbeForm();
            CancellationToken token = default;
            var finished = false;
            form.Loader = async cancellationToken =>
            {
                token = cancellationToken;

                try
                {
                    await Task.Delay(Timeout.Infinite, cancellationToken);
                }
                finally
                {
                    finished = true;
                }
            };

            form.Show();
            await WaitUntilAsync(() => form.IsBusy);
            Assert.That(token.IsCancellationRequested, Is.False);

            form.Close();
            await WaitUntilAsync(() => finished && !form.IsBusy);

            Assert.That(token.IsCancellationRequested, Is.True);
            Assert.That(form.Errors, Is.Empty);
            Assert.That(await form.Run(_ => Task.CompletedTask), Is.False, "Cerrado no ejecuta más operaciones.");
        });
    }

    [Test]
    public void ShouldNotCancelWhenTheCloseIsRejected()
    {
        RunOnUiThread(async () =>
        {
            using var form = new ProbeForm();
            form.Show();
            var reject = true;
            form.FormClosing += (_, e) => e.Cancel = reject;

            form.Close();

            Assert.That(await form.Run(_ => Task.CompletedTask), Is.True);
            reject = false;
            form.Close();
        });
    }

    [Test]
    public void ShouldReportAFailedOperationAndStayUsable()
    {
        RunOnUiThread(async () =>
        {
            using var form = new ProbeForm();
            form.Loader = _ => throw new ConflictException("El período ya existe.");

            form.Show();
            await WaitUntilAsync(() => form.Errors.Count == 1);

            Assert.That(form.Errors, Is.EqualTo(new[] { "El período ya existe." }));
            Assert.That(form.IsBusy, Is.False);
            Assert.That(await form.Run(_ => Task.CompletedTask), Is.True);
        });
    }

    [Test]
    public void ShouldTranslateApplicationExceptions()
    {
        Assert.Multiple(() =>
        {
            Assert.That(
                FormBase.DescribeError(new ValidationException(
                    new[] { new ValidationError("a", "Falta el nombre."), new ValidationError("b", "Falta la clave.") })),
                Is.EqualTo("Falta el nombre." + Environment.NewLine + "Falta la clave."));
            Assert.That(
                FormBase.DescribeError(new ValidationException()),
                Is.EqualTo("Se produjeron uno o más errores de validación."));
            Assert.That(
                FormBase.DescribeError(new NotFoundException()),
                Is.EqualTo("No se encontró el registro solicitado."));
            Assert.That(
                FormBase.DescribeError(new ForbiddenAccessException()),
                Is.EqualTo("No tiene permiso para realizar esta acción."));
            Assert.That(FormBase.DescribeError(new ConflictException("Ya existe.")), Is.EqualTo("Ya existe."));
        });
    }

    [Test]
    public void ShouldHideTheDetailOfUnexpectedExceptions()
    {
        Assert.That(
            FormBase.DescribeError(new InvalidOperationException("detalle técnico")),
            Is.EqualTo(FormBase.UnexpectedErrorMessage));
    }

    private sealed class ProbeForm : FormBase
    {
        public Func<CancellationToken, Task> Loader = _ => Task.CompletedTask;

        public List<string> Errors { get; } = [];

        public List<bool> BusyChanges { get; } = [];

        public Task<bool> Run(Func<CancellationToken, Task> operation) => RunAsync(operation);

        protected override Task LoadAsync(CancellationToken cancellationToken) => Loader(cancellationToken);

        protected override void ShowError(string message) => Errors.Add(message);

        protected override void OnBusyChanged(bool busy) => BusyChanges.Add(busy);
    }
}
