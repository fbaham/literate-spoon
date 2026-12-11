using System.Text;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Infrastructure.Documents.Labels;
using AliquaLab.Infrastructure.Integrations.Devices;

namespace AliquaLab.Tests.Infrastructure;

/// <summary>Plantilla y datos sintéticos con un canal falso: nunca se abre un puerto real.</summary>
[TestFixture]
public class LabelPrinterTests
{
    private FakeData _data = null!;
    private FakeChannel _channel = null!;
    private LabelPrinter _printer = null!;

    [SetUp]
    public void CreateSubjects()
    {
        _data = new FakeData();
        _channel = new FakeChannel();
        _printer = new LabelPrinter(
            _data, [_channel], new LabelPrinterOptions(3, TimeSpan.Zero, TimeSpan.FromSeconds(5)));
    }

    [Test]
    public async Task ShouldGenerateCommandsForTemplate()
    {
        var label = Label(
            new LabelBarcode("HE000123"),
            (LabelField.NombrePaciente, "Paciente Ñandú de Prueba"),
            (LabelField.Folio, "00000123"),
            (LabelField.Procedencia, "urgencia"),
            (LabelField.Cedula, "no habilitado"));

        await _printer.PrintAsync("01", [label]);

        Assert.That(_channel.Text, Is.EqualTo(
            "N\n" +
            "B30,15,0,1,3,3,60,B,\"HE000123\"\n" +
            "A15,85,0,1,1,2,N,\"URGEN\"\n" +
            "A15,105,0,1,2,1,N,\"00000123\"\n" +
            "A15,125,1,1,2,1,N,\"PACIENTE NANDU DE PR\"\n" +
            "P\n"));
        Assert.That(_channel.OpenedPorts, Is.EqualTo(new[] { "COM3" }));
        Assert.That(_channel.Closed, Is.True);
    }

    [Test]
    public async Task ShouldUseCode39AndCopiesAndDefaultBarcodeFormat()
    {
        _data.Elements = [new LabelElement(0, 0, true, "C", "", 20, 10)];

        await _printer.PrintAsync("01", [Label(new LabelBarcode("AB12", LabelSymbology.Code39)) with { Copies = 3 }]);

        Assert.That(_channel.Text, Is.EqualTo("N\nB30,15,0,3,2,4,80,B,\"AB12\"\nP3\n"));
    }

    [Test]
    public async Task ShouldOverrideNarrowBarWidth()
    {
        await _printer.PrintAsync("01", [Label(new LabelBarcode("1", NarrowBarWidth: 5))]);

        Assert.That(_channel.Text, Does.Contain("B30,15,0,1,5,5,60,B,\"1\"\n"));
    }

    [Test]
    public async Task ShouldNotLetDataInjectPrinterCommands()
    {
        _data.Elements = [new LabelElement(310, 31, true, "T", "01199", 0, 0)];
        var label = Label(null, (LabelField.NombrePaciente, "a\"\r\nP99\n\\\u2028b\u001b"));

        await _printer.PrintAsync("01", [label]);

        Assert.That(_channel.Text, Is.EqualTo("N\nA10,5,0,1,1,1,N,\"A'  P99 / B \"\nP\n"));
    }

    [TestCase("12\"\nP9")]
    [TestCase("12\\")]
    [TestCase("ñ")]
    [TestCase("")]
    public void ShouldRejectUnsafeBarcode(string value)
    {
        Assert.That(
            () => _printer.PrintAsync("01", [Label(new LabelBarcode(value))]), Throws.TypeOf<ValidationException>());
        Assert.That(_channel.OpenedPorts, Is.Empty);
    }

    [Test]
    public void ShouldRejectMalformedTemplate()
    {
        _data.Elements = [new LabelElement(310, 31, true, "T", "0\n120", 0, 0)];

        Assert.That(
            () => _printer.PrintAsync("01", [Label(null, (LabelField.NombrePaciente, "x"))]),
            Throws.TypeOf<ValidationException>());
    }

    [TestCase("com1", "COM1")]
    [TestCase("LPT2", "LPT2")]
    [TestCase("USB001", "LPT1")]
    [TestCase(@"\\equipo\etiquetas", @"\\equipo\etiquetas")]
    public async Task ShouldMapStationPort(string configured, string expected)
    {
        _data.Port = configured;

        await _printer.PrintAsync("01", [Label(new LabelBarcode("1"))]);

        Assert.That(_channel.OpenedPorts, Is.EqualTo(new[] { expected }));
    }

    [TestCase("")]
    [TestCase(@"C:\datos\archivo.txt")]
    [TestCase("COM1:")]
    [TestCase(@"\\.\PhysicalDrive0")]
    [TestCase(@"\\?\C:")]
    [TestCase(@"\\equipo\recurso\archivo.txt")]
    [TestCase(@"\\equipo\..")]
    public void ShouldRejectInvalidPort(string port)
    {
        _data.Port = port;

        Assert.That(
            () => _printer.PrintAsync("01", [Label(new LabelBarcode("1"))]), Throws.TypeOf<ValidationException>());
        Assert.That(_channel.OpenedPorts, Is.Empty);
    }

    [Test]
    public async Task ShouldQueueCommandsForNetworkStation()
    {
        _data.Port = "RLAB1";

        await _printer.PrintAsync("02", [Label(new LabelBarcode("1")), Label(new LabelBarcode("2"))]);

        Assert.Multiple(() =>
        {
            Assert.That(_data.QueueName, Is.EqualTo("LAB1"));
            Assert.That(_data.Queued.Select(q => q.Number), Is.EqualTo(new long[] { 2000, 2001 }));
            Assert.That(_data.Queued[1].Commands, Is.EqualTo(new[] { "N\n", "B30,15,0,1,3,3,60,B,\"2\"\n", "P\n" }));
            Assert.That(_channel.OpenedPorts, Is.Empty);
        });
    }

    [Test]
    public async Task ShouldRetryOpeningPort()
    {
        _channel.FailuresBeforeOpen = 2;

        await _printer.PrintAsync("01", [Label(new LabelBarcode("1"))]);

        Assert.That(_channel.OpenedPorts, Has.Count.EqualTo(3));
        Assert.That(_channel.Text, Does.EndWith("P\n"));
    }

    [Test]
    public void ShouldGiveUpAfterLastAttempt()
    {
        _channel.FailuresBeforeOpen = 10;

        Assert.That(
            () => _printer.PrintAsync("01", [Label(new LabelBarcode("1"))]), Throws.TypeOf<ConflictException>());
        Assert.That(_channel.OpenedPorts, Has.Count.EqualTo(3));
    }

    [Test]
    public void ShouldNotRetryFailedWrite()
    {
        _channel.FailWrite = true;

        Assert.That(
            () => _printer.PrintAsync("01", [Label(new LabelBarcode("1"))]), Throws.TypeOf<ConflictException>());
        Assert.That(_channel.OpenedPorts, Has.Count.EqualTo(1));
    }

    [Test]
    public void ShouldTimeOutHungWrite()
    {
        using var release = new ManualResetEventSlim();
        _channel.BlockWrite = release;
        var printer = new LabelPrinter(
            _data, [_channel], new LabelPrinterOptions(1, TimeSpan.Zero, TimeSpan.FromMilliseconds(200)));

        try
        {
            Assert.That(
                () => printer.PrintAsync("01", [Label(new LabelBarcode("1"))]), Throws.TypeOf<ConflictException>());
        }
        finally
        {
            release.Set();
        }
    }

    [Test]
    public void ShouldFailForUnknownStationOrFormat()
    {
        _data.Elements = [];
        Assert.That(
            () => _printer.PrintAsync("01", [Label(new LabelBarcode("1"))]), Throws.TypeOf<NotFoundException>());

        _data.Port = null;
        Assert.That(
            () => _printer.PrintAsync("01", [Label(new LabelBarcode("1"))]), Throws.TypeOf<NotFoundException>());
    }

    private static LabelContent Label(LabelBarcode? barcode, params (LabelField Field, string Value)[] fields)
    {
        return new LabelContent(fields.ToDictionary(f => f.Field, f => f.Value), barcode);
    }

    private sealed class FakeData : ILabelData
    {
        public string? Port { get; set; } = "COM3";

        public IReadOnlyList<LabelElement> Elements { get; set; } =
        [
            new(0, 0, true, "C", "3106008", 20, 10),
            new(1, 0, true, "C", "9999999", 999, 999),
            new(10, 1, true, "T", "01205", 5, 80),
            new(300, 30, true, "T", "", 5, 100),
            new(310, 31, true, "T", "12120", 5, 120),
            new(320, 32, false, "T", "01120", 5, 140),
        ];

        public IReadOnlyList<QueuedLabel> Queued { get; private set; } = [];

        public string? QueueName { get; private set; }

        public Task<LabelStationSettings?> FindStationSettingsAsync(string station, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(Port is null ? null : new LabelStationSettings(Port, 1, 10, 5));
        }

        public Task<IReadOnlyList<LabelElement>> GetElementsAsync(int format, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(Elements);
        }

        public Task EnqueueAsync(
            IReadOnlyList<QueuedLabel> labels, string queueName, CancellationToken cancellationToken = default)
        {
            Queued = labels;
            QueueName = queueName;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeChannel : ILabelPortChannel
    {
        private readonly MemoryStream _written = new();

        public List<string> OpenedPorts { get; } = [];

        public int FailuresBeforeOpen { get; set; }

        public bool FailWrite { get; set; }

        public ManualResetEventSlim? BlockWrite { get; set; }

        public bool Closed { get; private set; }

        public string Text => Encoding.ASCII.GetString(_written.ToArray());

        public bool Handles(string portName) => true;

        public Stream Open(string portName, TimeSpan writeTimeout)
        {
            OpenedPorts.Add(portName);

            return OpenedPorts.Count <= FailuresBeforeOpen
                ? throw new UnauthorizedAccessException("Puerto ocupado.")
                : new FakeStream(this);
        }

        private sealed class FakeStream(FakeChannel channel) : MemoryStream
        {
            public override void Write(ReadOnlySpan<byte> buffer)
            {
                channel.BlockWrite?.Wait();

                if (channel.FailWrite)
                {
                    throw new IOException("Fallo de escritura.");
                }

                channel._written.Write(buffer);
            }

            protected override void Dispose(bool disposing)
            {
                channel.Closed = true;
                base.Dispose(disposing);
            }
        }
    }
}
