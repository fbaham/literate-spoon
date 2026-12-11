using AliquaLab.Application.Common.Interfaces;

namespace AliquaLab.Tests.Infrastructure;

/// <summary>Consultas y cola de etiquetas contra el esquema de referencia, con filas sintéticas.</summary>
[TestFixture]
public class LabelPrinterDataTests : LabDatabaseFixture
{
    [Test]
    public async Task ShouldReadStationSettingsAndTemplate()
    {
        await InsertAsync("parametroslocL", new
        {
            estacion = "01", puerto = "COM3", formato = 2, ancho = 5, margen1 = 10, red = 1,
            puerto2 = "", historico = 0, @virtual = "", nombre = "EQUIPO-PRUEBA",
        });
        await InsertAsync("elementosinfL", new
        {
            conjunto = 2, elemento = 310, numero = 31, seccion = "B", tipo = "T", habilitado = 1,
            formato = "01120", posicionx = 5, posiciony = 120,
        });
        await InsertAsync("elementosinfL", new { conjunto = 2, elemento = 1, numero = 1, seccion = "A" });

        var settings = await WithServiceAsync((ILabelData d) => d.FindStationSettingsAsync("01"));
        var elements = await WithServiceAsync((ILabelData d) => d.GetElementsAsync(2));

        Assert.That(settings, Is.EqualTo(new LabelStationSettings("COM3", 2, 10, 5)));
        Assert.That(elements, Is.EqualTo(new[] { new LabelElement(310, 31, true, "T", "01120", 5, 120) }));
    }

    [Test]
    public async Task ShouldEnqueueCommandsAsData()
    {
        const string command = "A0,0,0,1,1,1,N,\"O'HIGGINS'); DELETE FROM etiquetasL;--\"\n";

        await WithServiceAsync((ILabelData d) => d.EnqueueAsync([new QueuedLabel(["N\n", command, "P\n"], 1000)], "LAB1"));

        var stored = await ScalarAsync<string>(
            "SELECT cmd1 + cmd2 + cmd3 + cmd4 + cmd15 FROM etiquetasL WHERE n = 1000 AND procedencia = 'LAB1'");
        Assert.That(stored, Is.EqualTo("N\n" + command + "P\n"));
    }

    [Test]
    public async Task ShouldRegisterLabelPrinter()
    {
        var printer = await WithServiceAsync((ILabelPrinter p) => Task.FromResult(p));

        Assert.That(printer, Is.Not.Null);
    }
}
