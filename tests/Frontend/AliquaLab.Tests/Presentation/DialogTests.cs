using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using AliquaLab.Application.Common.Time;
using AliquaLab.Domain.ValueObjects;
using AliquaLab.Presentation.Common.Dialogs;
using static AliquaLab.Tests.Presentation.ShellTests;

namespace AliquaLab.Tests.Presentation;

/// <summary>
/// Diálogos comunes en un hilo STA; las ventanas aparecen brevemente en pantalla. Con la variable de entorno
/// <c>ALIQUALAB_CAPTURE_DIR</c> guarda una imagen de cada diálogo.
/// </summary>
[TestFixture]
public class DialogTests
{
    // 01:00 UTC del 1 de enero todavía es 31 de diciembre en Santiago.
    private static readonly TimeProvider Clock = new FixedClock(new DateTimeOffset(2027, 1, 1, 1, 0, 0, TimeSpan.Zero));
    private static readonly DateOnly Today = new(2026, 12, 31);

    [Test]
    public void DateRangeShouldStartTodayAndReturnTheChosenRange()
    {
        RunOnUiThread(async () =>
        {
            using var dialog = new DateRangeDialog(Clock, new ClinicalCalendar());
            Assert.That((dialog.From, dialog.To), Is.EqualTo((Today, Today)));

            var result = await ShowModalAsync(dialog, () =>
            {
                Find<DateTimePicker>(dialog, "_fromPicker").Value = new DateTime(2026, 3, 1);
                Find<DateTimePicker>(dialog, "_toPicker").Value = new DateTime(2026, 3, 15);
                Capture(dialog, "DateRangeDialog");
                Click(dialog, "_acceptButton");
            });

            Assert.That(result, Is.EqualTo(DialogResult.OK));
            Assert.That(dialog.From, Is.EqualTo(new DateOnly(2026, 3, 1)));
            Assert.That(dialog.To, Is.EqualTo(new DateOnly(2026, 3, 15)));
        });
    }

    [Test]
    public void DateRangeShouldStayOpenWhenTheRangeIsInverted()
    {
        RunOnUiThread(async () =>
        {
            using var dialog = new DateRangeDialog(Clock, new ClinicalCalendar());

            var result = await ShowModalAsync(dialog, () =>
            {
                dialog.From = new DateOnly(2026, 3, 2);
                dialog.To = new DateOnly(2026, 3, 1);
                Click(dialog, "_acceptButton");

                Assert.That(dialog.Visible, Is.True);
                Assert.That(Find<Label>(dialog, "_messageLabel").Text, Is.EqualTo(DateRangeDialog.InvalidRangeMessage));
                Capture(dialog, "DateRangeDialog-error");
                Click(dialog, "_cancelButton");
            });

            Assert.That(result, Is.EqualTo(DialogResult.Cancel));
        });
    }

    [Test]
    public void PeriodShouldStartOnTheCurrentMonthAndWrapTheYear()
    {
        RunOnUiThread(async () =>
        {
            using var dialog = new PeriodDialog(Clock, new ClinicalCalendar());

            var result = await ShowModalAsync(dialog, () =>
            {
                var month = Find<ComboBox>(dialog, "_monthCombo");
                var year = Find<TextBox>(dialog, "_yearTextBox");
                Assert.That((month.Text, year.Text), Is.EqualTo(("Diciembre", "2026")));

                Click(dialog, "_nextButton");
                Assert.That((month.Text, year.Text), Is.EqualTo(("Enero", "2027")));
                Click(dialog, "_previousButton");
                Click(dialog, "_previousButton");
                Assert.That((month.Text, year.Text), Is.EqualTo(("Noviembre", "2026")));

                Capture(dialog, "PeriodDialog-mensual");
                Click(dialog, "_acceptButton");
            });

            Assert.That(result, Is.EqualTo(DialogResult.OK));
            Assert.That(dialog.SelectedPeriod, Is.EqualTo(new PeriodoMensual(2026, 11)));
            Assert.That(dialog.SelectedYear, Is.EqualTo(2026));
        });
    }

    [Test]
    public void AnnualPeriodShouldAskOnlyForTheYear()
    {
        RunOnUiThread(async () =>
        {
            using var dialog = new PeriodDialog(Clock, new ClinicalCalendar()) { Scope = PeriodScope.Annual };

            var result = await ShowModalAsync(dialog, () =>
            {
                Assert.That(Find<ComboBox>(dialog, "_monthCombo").Visible, Is.False);
                Click(dialog, "_nextButton");
                Assert.That(Find<TextBox>(dialog, "_yearTextBox").Text, Is.EqualTo("2027"));
                Capture(dialog, "PeriodDialog-anual");
                Click(dialog, "_acceptButton");
            });

            Assert.That(result, Is.EqualTo(DialogResult.OK));
            Assert.That(dialog.SelectedYear, Is.EqualTo(2027));
            Assert.That(dialog.SelectedPeriod, Is.Null);
        });
    }

    [TestCase("1999")]
    [TestCase("")]
    [TestCase("20x6")]
    public void PeriodShouldRejectAnInvalidYear(string text)
    {
        RunOnUiThread(async () =>
        {
            using var dialog = new PeriodDialog(Clock, new ClinicalCalendar());

            var result = await ShowModalAsync(dialog, () =>
            {
                Find<TextBox>(dialog, "_yearTextBox").Text = text;
                Click(dialog, "_acceptButton");

                Assert.That(dialog.Visible, Is.True);
                Assert.That(Find<Label>(dialog, "_messageLabel").Text, Is.EqualTo(PeriodDialog.InvalidYearMessage));
                Click(dialog, "_cancelButton");
            });

            Assert.That(result, Is.EqualTo(DialogResult.Cancel));
        });
    }

    [Test]
    public void PeriodShouldNotGoBelowTheMinimumYear()
    {
        RunOnUiThread(async () =>
        {
            using var dialog = new PeriodDialog(Clock, new ClinicalCalendar());

            await ShowModalAsync(dialog, () =>
            {
                var month = Find<ComboBox>(dialog, "_monthCombo");
                var year = Find<TextBox>(dialog, "_yearTextBox");
                year.Text = "2000";
                month.SelectedIndex = 0;

                Click(dialog, "_previousButton");

                Assert.That((month.Text, year.Text), Is.EqualTo(("Enero", "2000")));
                Click(dialog, "_cancelButton");
            });
        });
    }

    [Test]
    public void CalendarShouldStartTodayAndAcceptTheClickedDate()
    {
        RunOnUiThread(async () =>
        {
            using var dialog = new CalendarDialog(Clock, new ClinicalCalendar());
            Assert.That(dialog.SelectedDate, Is.EqualTo(Today));

            var result = await ShowModalAsync(dialog, () =>
            {
                var calendar = Find<MonthCalendar>(dialog, "_monthCalendar");
                Assert.That(dialog.ClientRectangle.Contains(calendar.Bounds), Is.True, "El calendario cabe en la ventana.");
                Assert.That(
                    dialog.Controls.OfType<Button>().All(b => dialog.ClientRectangle.Contains(b.Bounds)),
                    Is.True,
                    "Los botones caben en la ventana.");
                Capture(dialog, "CalendarDialog");

                // Lo que hace el control cuando el usuario hace clic en un día.
                var date = new DateTime(2026, 12, 15);
                calendar.SetDate(date);
                typeof(MonthCalendar)
                    .GetMethod("OnDateSelected", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                    .Invoke(calendar, [new DateRangeEventArgs(date, date)]);
            });

            Assert.That(result, Is.EqualTo(DialogResult.OK));
            Assert.That(dialog.SelectedDate, Is.EqualTo(new DateOnly(2026, 12, 15)));
        });
    }

    [Test]
    public void CalendarShouldReturnCancelWhenDismissed()
    {
        RunOnUiThread(async () =>
        {
            using var dialog = new CalendarDialog(Clock, new ClinicalCalendar());

            var result = await ShowModalAsync(dialog, () => Click(dialog, "_cancelButton"));

            Assert.That(result, Is.EqualTo(DialogResult.Cancel));
        });
    }

    [Test]
    public void FileServiceShouldConfigureTheDialogAndReturnTheChosenFile()
    {
        var service = new ScriptedFileDialogService(dialog =>
        {
            var open = (OpenFileDialog)dialog;
            Assert.Multiple(() =>
            {
                Assert.That(open.Filter, Is.EqualTo("Libros de Excel (*.xlsx)|*.xlsx"));
                Assert.That(open.CheckFileExists, Is.True);
                Assert.That(open.InitialDirectory, Is.EqualTo(@"C:\Temp"));
            });
            open.FileName = @"C:\Temp\sintetico.xlsx";
            return DialogResult.OK;
        });

        Assert.That(service.OpenFile(null, FileTypeFilter.Excel, @"C:\Temp"), Is.EqualTo(@"C:\Temp\sintetico.xlsx"));
    }

    [Test]
    public void FileServiceShouldReturnTheChosenFolder()
    {
        var service = new ScriptedFileDialogService(dialog =>
        {
            ((FolderBrowserDialog)dialog).SelectedPath = @"C:\Temp";
            return DialogResult.OK;
        });

        Assert.That(service.SelectFolder(null), Is.EqualTo(@"C:\Temp"));
    }

    [Test]
    public void FileServiceShouldReturnNullWhenCancelled()
    {
        var service = new ScriptedFileDialogService(_ => DialogResult.Cancel);

        Assert.That(service.OpenFile(null, FileTypeFilter.Lab), Is.Null);
        Assert.That(service.SelectFolder(null), Is.Null);
    }

    /// <summary>Abre los diálogos reales de Windows y los cierra desde otro hilo.</summary>
    [Test]
    public void FileServiceShouldShowTheWindowsDialogs()
    {
        RunOnUiThread(() =>
        {
            var service = new FileDialogService();

            var file = CloseWhenShown(FileDialogService.OpenFileTitle);
            Assert.That(service.OpenFile(null, FileTypeFilter.Text), Is.Null);
            Assert.That(file.Result, Is.True, "No apareció el diálogo de archivos.");

            var folder = CloseWhenShown(FileDialogService.SelectFolderTitle);
            Assert.That(service.SelectFolder(null), Is.Null);
            Assert.That(folder.Result, Is.True, "No apareció el diálogo de carpetas.");

            return Task.CompletedTask;
        });
    }

    /// <summary>Muestra el diálogo como modal y ejecuta <paramref name="interact"/> cuando ya está en pantalla.</summary>
    internal static Task<DialogResult> ShowModalAsync(Form dialog, Action interact)
    {
        Exception? failure = null;
        dialog.Shown += (_, _) => dialog.BeginInvoke(() =>
        {
            try
            {
                interact();
            }
            catch (Exception ex)
            {
                failure = ex;
                dialog.Close();
            }
        });

        var result = dialog.ShowDialog();

        return failure is null ? Task.FromResult(result) : Task.FromException<DialogResult>(failure);
    }

    private static Task<bool> CloseWhenShown(string title)
    {
        return Task.Run(async () =>
        {
            var deadline = Environment.TickCount64 + 20_000;

            while (Environment.TickCount64 < deadline)
            {
                var window = FindWindow("#32770", title);

                if (window != 0 && IsWindowVisible(window))
                {
                    // El diálogo puede ignorar el cierre mientras termina de inicializarse: se insiste.
                    while (IsWindowVisible(window) && Environment.TickCount64 < deadline)
                    {
                        await Task.Delay(300);
                        PostMessage(window, 0x0010 /* WM_CLOSE */, 0, 0);
                        await Task.Delay(200);
                    }

                    return true;
                }

                await Task.Delay(100);
            }

            return false;
        });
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

    private static T Find<T>(Control parent, string name)
        where T : Control
    {
        return (T)parent.Controls.Find(name, searchAllChildren: true).Single();
    }

    private static void Click(Form dialog, string button)
    {
        Find<Button>(dialog, button).PerformClick();
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern nint FindWindow(string? className, string windowName);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(nint window);

    [DllImport("user32.dll")]
    private static extern bool PostMessage(nint window, uint message, nint wParam, nint lParam);

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private sealed class ScriptedFileDialogService(Func<CommonDialog, DialogResult> script) : FileDialogService
    {
        protected override DialogResult Show(CommonDialog dialog, IWin32Window? owner) => script(dialog);
    }
}
