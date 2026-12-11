using AliquaLab.Application.Features.Equipos.Dtos;
using AliquaLab.Application.Features.Equipos.Models;

namespace AliquaLab.Tests.Features.Equipos;

/// <summary>Interpretación de tramas sintéticas con la disposición que lee el legacy.</summary>
[TestFixture]
public class EquipoCommunicationParserTests
{
    private static readonly InstanciaEquipo Instance = new() { Instancia = 2, DigitosOrden = 6, Control1 = "999999" };

    public static string Bf(string order, string values) =>
        $"MSH|^~\\&|A|B|||20261211||ORU^R01|1|P|2.3\rOBR|1|{order}|7|00001^Automated Count Results^99MRC|\r{values}";

    [Test]
    public void ShouldReadTheBf6800OrderAndValues()
    {
        var reading = Parse("BF-68", [Bf("000123", "OBX|1|NM|1^V_WBC||5.2|u\rOBX|2|NM|1^V_RBC||4.1|u\r")]);

        Assert.That(reading.Muestras, Has.Count.EqualTo(1));
        Assert.That(reading.Muestras[0].Orden, Is.EqualTo("000123"));
        Assert.That(
            reading.Muestras[0].Valores.Select(v => v.Item + "=" + v.Valor), Is.EqualTo(new[] { "WBC=5.2", "RBC=4.1" }));
    }

    [Test]
    public void ShouldJoinRowsThatSplitAMessage()
    {
        var frame = Bf("000123", "OBX|1|NM|1^V_WBC||5.2|u\r");

        var reading = Parse("BF-68", [frame[..40], frame[40..]]);

        Assert.That(reading.Muestras[0].Valores.Single().Valor, Is.EqualTo("5.2"));
    }

    [Test]
    public void ShouldNotTakeATruncatedValue()
    {
        var reading = Parse("BF-68", [Bf("000123", "OBX|1|NM|1^V_WBC||5.")]);

        Assert.That(reading.Muestras[0].Valores, Is.Empty);
        Assert.That(reading.Avisos, Is.Not.Empty);
    }

    [TestCase("999999")]
    [TestCase("011234")]
    public void ShouldSkipQualityControls(string id)
    {
        var reading = Parse("BF-68", [Bf(id, "OBX|1|NM|1^V_WBC||5.2|u\r")]);

        Assert.That(reading.Muestras, Is.Empty);
        Assert.That(reading.Avisos.Single(), Does.Contain("controles"));
    }

    [Test]
    public void ShouldReadAdvia560FollowingTheLineOrderAndStopAtAMissingItem()
    {
        var mappings = new[] { Map(1, "WBC"), Map(2, "FALTA"), Map(3, "RBC") };

        var reading = AnalyzerParsers.Parse(
            "Ad560", ["encabezado Sample ID: 000123~ WBC|a|5.2|x RBC|a|4.1|"], Instance, mappings, false);

        Assert.That(reading.Muestras[0].Orden, Is.EqualTo("000123"));
        Assert.That(reading.Muestras[0].Valores.Single(), Is.EqualTo(new ValorLeido("WBC", "5.2", 1)));
        Assert.That(reading.Avisos.Single(), Does.Contain("FALTA"));
    }

    [Test]
    public void ShouldReadTheH9ValueAtItsFixedPosition()
    {
        var record = new string(' ', 160).ToCharArray();
        record[1] = 'S';
        "000123".CopyTo(0, record, 12, 6);
        "05.4".CopyTo(0, record, 141, 4);

        var reading = Parse("H9", [new string(record) + "\u0003"]);

        Assert.That(reading.Muestras[0].Orden, Is.EqualTo("000123"));
        Assert.That(reading.Muestras[0].Valores.Single(), Is.EqualTo(new ValorLeido("HBA1C", "5.4")));
    }

    [Test]
    public void ShouldReadVitrosRecordsFromDataRows()
    {
        var record = new string(' ', 25) + "20000123".PadRight(15) + new string(' ', 9) + "A  5.2    }";

        var reading = Parse("Vs250", ["xxxD" + record + "#", "xxxZ"]);

        Assert.That(reading.Muestras[0].Orden, Is.EqualTo("000123"));
        Assert.That(reading.Muestras[0].Valores.Single(), Is.EqualTo(new ValorLeido("65", "5.2", Categoria: "20")));
    }

    [Test]
    public void ShouldNotInterpretOtherAnalyzers()
    {
        var reading = Parse("H717", ["datos"]);

        Assert.That(reading.Muestras, Is.Empty);
        Assert.That(reading.Avisos, Is.Not.Empty);
    }

    [TestCase("BF-68", "", " 5,2 ", "5.2")]
    [TestCase("BF-68", "1d", "5.25", "5.3")]
    [TestCase("BF-68", "0d;x3", "4.35", "4350")]
    [TestCase("BF-68", "nnd", "123", "12.3")]
    [TestCase("BF-68", "+P", "12345", "12.345")]
    [TestCase("Ad560", "/10;1d", "52", "5.2")]
    [TestCase("Ad560", "x6", "4.1", "4100000")]
    [TestCase("H9", "2d", "5.4", "5.40")]
    public void ShouldFormatValuesLikeTheLegacy(string analyzer, string format, string raw, string expected)
    {
        Assert.That(ResultFormat.Apply(analyzer, format, raw), Is.EqualTo(expected));
    }

    [TestCase("BF-68", "1d", "***")]
    [TestCase("BF-68", "1d", "5,2")]
    [TestCase("Ad560", "0d", ">100")]
    [TestCase("H9", "", "  ")]
    [TestCase("BF-68", "", "5|2")]
    public void ShouldRejectValuesThatTheLegacyWouldTurnIntoSomethingElse(string analyzer, string format, string raw)
    {
        Assert.That(ResultFormat.Apply(analyzer, format, raw), Is.Null);
    }

    private static Lectura Parse(string analyzer, string[] rows) =>
        AnalyzerParsers.Parse(analyzer, rows, Instance, [], false);

    private static MapeoEquipo Map(int line, string item) => new(line, item, "", "", "", "", true);
}
