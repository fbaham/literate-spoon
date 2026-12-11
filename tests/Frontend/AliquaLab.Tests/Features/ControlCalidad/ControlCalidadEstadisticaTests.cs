using AliquaLab.Domain.Entities;
using AliquaLab.Domain.Services;

namespace AliquaLab.Tests.Features.ControlCalidad;

/// <summary>
/// Reglas estadísticas del control de calidad (Westgard, CuSum, CV, error total). Todos los números son inventados.
/// Referencia del proveedor: media 100 y desviación 10, de modo que ±1s = 110/90, ±2s = 120/80 y ±3s = 130/70.
/// </summary>
[TestFixture]
public class ControlCalidadEstadisticaTests
{
    private const string LegacyDivergence = "DivergenciaLegacy";

    [TestCase("12.5abc", 12.5)]
    [TestCase("1,5", 1.0)]
    [TestCase("abc", 0.0)]
    [TestCase(" -3.2", -3.2)]
    [TestCase("", 0.0)]
    [TestCase(null, 0.0)]
    [TestCase("1e2", 100.0)]
    [TestCase(".5", 0.5)]
    [TestCase("- 4", -4.0)]
    public void ShouldReadTheLeadingNumberLikeVal(string? text, double expected)
    {
        Assert.That(ControlCalidadEstadistica.Val(text), Is.EqualTo(expected));
    }

    [Test]
    public void ShouldFormatWithTheLegacyRounding()
    {
        Assert.Multiple(() =>
        {
            Assert.That(ControlCalidadEstadistica.Format(5, 2), Is.EqualTo("5.00"));
            Assert.That(ControlCalidadEstadistica.Format(1234.5678, 3), Is.EqualTo("1234.568"));
            Assert.That(ControlCalidadEstadistica.Format(1.005, 2), Is.EqualTo("1.01"), "La mitad se aleja del cero.");
            Assert.That(ControlCalidadEstadistica.Format(0.5, 2), Is.EqualTo("0.50"));
            Assert.That(ControlCalidadEstadistica.Format(-0.001, 2), Is.EqualTo("0.00"), "No hay cero negativo.");
            Assert.That(ControlCalidadEstadistica.Format(-2.345, 2), Is.EqualTo("-2.35"));
        });
    }

    [Test]
    public void ShouldComputeTheDeviationOfTwoValues()
    {
        Assert.Multiple(() =>
        {
            Assert.That(ControlCalidadEstadistica.Desviacion2P("10", "20", 3), Is.EqualTo("2.500"));
            Assert.That(ControlCalidadEstadistica.Desviacion2P("4", "6", 2), Is.EqualTo("0.50"));
        });
    }

    [Test]
    public void ShouldFlagAValueBeyondThreeSigmas()
    {
        var rows = Analyze([100, 131]).Filas;

        Assert.Multiple(() =>
        {
            Assert.That(rows[0].Westgard, Is.EqualTo("normal"));
            Assert.That(rows[1].Westgard, Is.EqualTo("excede 1/3s "));
        });
        Assert.That(Analyze([100, 69]).Filas[1].Westgard, Is.EqualTo("excede 1/3s "));
    }

    [Test]
    public void ShouldFlagTwoConsecutiveValuesBeyondTwoSigmasOnTheSameSide()
    {
        var upper = Analyze([100, 125, 126]).Filas;
        var lower = Analyze([100, 75, 74]).Filas;

        Assert.Multiple(() =>
        {
            Assert.That(upper.Select(r => r.Westgard), Is.EqualTo(new[] { "normal", "normal", "excede 2/2s+ " }));
            Assert.That(lower.Select(r => r.Westgard), Is.EqualTo(new[] { "normal", "normal", "excede 2/2s- " }));
        });
    }

    [Test]
    public void ShouldNotFlagTwoOutliersThatAreNotConsecutive()
    {
        var rows = Analyze([125, 100, 126]).Filas;

        Assert.That(rows.Select(r => r.Westgard), Is.EqualTo(new[] { "normal", "normal", "normal" }));
    }

    [Test]
    public void ShouldFlagARangeViolationBetweenOppositeOutliers()
    {
        var up = Analyze([75, 125]).Filas;
        var down = Analyze([125, 75]).Filas;

        Assert.Multiple(() =>
        {
            Assert.That(up[1].Westgard, Is.EqualTo("excede r/4s+ "));
            Assert.That(down[1].Westgard, Is.EqualTo("excede r/4s- "));
        });
    }

    [Test]
    public void ShouldFlagOnlyTheFourthConsecutiveValueBeyondOneSigma()
    {
        var rows = Analyze([115, 115, 115, 115, 115]).Filas;

        Assert.That(
            rows.Select(r => r.Westgard),
            Is.EqualTo(new[] { "normal", "normal", "normal", "excede 4/1s+ ", "normal" }),
            "El legacy solo avisa cuando la racha vale exactamente 4.");

        Assert.That(Analyze([85, 85, 85, 85]).Filas[3].Westgard, Is.EqualTo("excede 4/1s- "));
    }

    [Test]
    public void ShouldFlagOnlyTheTenthConsecutiveValueOnTheSameSideOfTheMean()
    {
        var above = Analyze(Enumerable.Repeat(105d, 12)).Filas;
        var below = Analyze(Enumerable.Repeat(95d, 10)).Filas;

        Assert.Multiple(() =>
        {
            Assert.That(above.Where(r => r.Westgard != "normal").Select(r => r.Numero), Is.EqualTo(new[] { 10 }));
            Assert.That(above[9].Westgard, Is.EqualTo("excede 10/x+ "));
            Assert.That(below[9].Westgard, Is.EqualTo("excede 10/x- "));
        });
    }

    [Test]
    public void ShouldBreakTheRunWhenAValueEqualsTheMean()
    {
        double[] values = [.. Enumerable.Repeat(105d, 9), 100, 105, 105];

        Assert.That(Analyze(values).Filas.All(r => r.Westgard == "normal"), Is.True);
    }

    [Test]
    public void ShouldJoinSeveralRulesOnTheSameRow()
    {
        var rows = Analyze([125, 126, 140]).Filas;

        Assert.Multiple(() =>
        {
            Assert.That(rows[1].Westgard, Is.EqualTo("excede 2/2s+ "));
            Assert.That(rows[2].Westgard, Is.EqualTo("excede 1/3s 2/2s+ "));
        });
    }

    [Test]
    public void ShouldStartAndCloseACusum()
    {
        var rows = Analyze([115, 100, 80]).Filas;

        Assert.Multiple(() =>
        {
            Assert.That(rows[0].CuSum, Is.EqualTo("(5.000) cusum inicial"));
            Assert.That(rows[1].CuSum, Is.Empty, "Un valor dentro de la banda no cambia el CuSum.");
            Assert.That(rows[2].CuSum, Is.EqualTo("(-5.000) cusum final"));
        });
    }

    [Test]
    public void ShouldReportAControlOutWhenTheCusumExceedsTwoPointSevenDeviations()
    {
        var rows = Analyze([115, 140]).Filas;

        Assert.Multiple(() =>
        {
            Assert.That(rows[0].CuSum, Is.EqualTo("(5.000) cusum inicial"));
            Assert.That(rows[1].CuSum, Is.EqualTo("(35.000) control fuera"));
        });
    }

    [Test]
    [Category(LegacyDivergence)]
    public void ShouldUseTheProviderDeviationForTheCusumThresholdWhateverTheReference()
    {
        var input = new EstadisticaControlInput
        {
            Mediciones = Measurements([103, 104]),
            Referencia = ReferenciaEstadistica.Limite,
            MediaProveedor = "100",
            DesviacionProveedor = "10",
            MediaLimite = "100",
            DesviacionLimite = "1",
        };

        var rows = ControlCalidadEstadistica.Analyze(input).Filas;

        Assert.Multiple(() =>
        {
            Assert.That(rows[0].CuSum, Is.EqualTo("(2.000) cusum inicial"));
            Assert.That(rows[1].CuSum, Is.Empty, "5 > 2.7 * 1 pero no 2.7 * 10: el legacy usa la desviación del proveedor.");
        });
    }

    [Test]
    public void ShouldKeepAllMeasurementsWhenNotGrouping()
    {
        var rows = ControlCalidadEstadistica.BuildRows(DailyMeasurements(), AgrupacionDiaria.Todas);

        Assert.That(rows.Select(r => r.Valor), Is.EqualTo(new[] { "100", "110", "120", "90" }));
    }

    [Test]
    public void ShouldGroupByDay()
    {
        var measurements = DailyMeasurements();

        var first = ControlCalidadEstadistica.BuildRows(measurements, AgrupacionDiaria.Primera);
        var last = ControlCalidadEstadistica.BuildRows(measurements, AgrupacionDiaria.Ultima);
        var average = ControlCalidadEstadistica.BuildRows(measurements, AgrupacionDiaria.Promedio);

        Assert.Multiple(() =>
        {
            Assert.That(first.Select(r => (r.Fecha, r.Valor, r.Linea)), Is.EqualTo(new[] { (20260101, "100", "1"), (20260102, "90", "1") }));
            Assert.That(last.Select(r => (r.Fecha, r.Valor, r.Linea)), Is.EqualTo(new[] { (20260101, "120", "3"), (20260102, "90", "1") }));
            Assert.That(average.Select(r => (r.Fecha, r.Valor, r.Linea)), Is.EqualTo(new[] { (20260101, "110.0", "0"), (20260102, "90", "1") }));
            Assert.That(first[0].Obs, Is.EqualTo("c3"), "El comentario es el de la última medición del día.");
            Assert.That(first.Select(r => r.Numero), Is.EqualTo(new[] { 1, 2 }));
        });
    }

    [Test]
    public void ShouldDivideTheDailyAverageByEveryMeasurementIncludingNonNumericOnes()
    {
        var measurements = new[]
        {
            new MedicionControl { Fecha = 20260101, Linea = 1, Valor = "100" },
            new MedicionControl { Fecha = 20260101, Linea = 2, Valor = "abc" },
        };

        var rows = ControlCalidadEstadistica.BuildRows(measurements, AgrupacionDiaria.Promedio);

        Assert.That(rows.Single().Valor, Is.EqualTo("50.0"));
    }

    [Test]
    public void ShouldComputeThePopulationMeanAndDeviationOfTheMeasurements()
    {
        var result = Analyze([98, 100, 102, 104]);

        Assert.Multiple(() =>
        {
            Assert.That(result.N, Is.EqualTo(4));
            Assert.That(result.Medidas!.Media, Is.EqualTo("101.00"));
            Assert.That(result.Medidas.Desviacion, Is.EqualTo("2.24"), "Se divide por N, no por N-1.");
            Assert.That(result.Medidas.Superior1, Is.EqualTo("103.24"));
            Assert.That(result.Medidas.Inferior3, Is.EqualTo("94.28"), "Los límites salen de la desviación ya redondeada (101 - 3 * 2.24).");
            Assert.That(result.Proveedor.Superior3, Is.EqualTo("130.00"));
        });
    }

    [Test]
    public void ShouldReturnNoMeasuredStatisticsWithoutMeasurements()
    {
        var result = ControlCalidadEstadistica.Analyze(new EstadisticaControlInput { MediaProveedor = "100", DesviacionProveedor = "10" });

        Assert.Multiple(() =>
        {
            Assert.That(result.N, Is.EqualTo(0));
            Assert.That(result.Medidas, Is.Null);
            Assert.That(result.Filas, Is.Empty);
            Assert.That(result.Proveedor.Media, Is.EqualTo("100.00"));
        });
    }

    [Test]
    public void ShouldEvaluateTheRulesAgainstTheChosenReference()
    {
        var input = new EstadisticaControlInput
        {
            Mediciones = Measurements([100, 131]),
            Referencia = ReferenciaEstadistica.Limite,
            MediaProveedor = "100",
            DesviacionProveedor = "10",
            MediaLimite = "100",
            DesviacionLimite = "20",
        };

        var rows = ControlCalidadEstadistica.Analyze(input).Filas;

        Assert.That(rows[1].Westgard, Is.EqualTo("normal"), "131 está dentro de ±3s de un límite con desviación 20.");
    }

    [Test]
    public void ShouldComputeTheVariationCoefficientsAndTheTotalError()
    {
        var result = Analyze([100], variation: new ReferenciaVariacion { CvbMin = "4", CvbMax = "6", ErrorMax = "20" }, bias: "2");

        Assert.Multiple(() =>
        {
            Assert.That(result.CvAnalitico, Is.EqualTo("10.000"));
            Assert.That(result.CvBiologico, Is.EqualTo("10.000"));
            Assert.That(result.CvRelativo, Is.EqualTo("1.000"));
            Assert.That(result.Sigma, Is.EqualTo("aceptable"));
            Assert.That(result.ErrorTotal, Is.EqualTo("18.50"));
            Assert.That(result.EstadoErrorTotal, Is.EqualTo(EstadoErrorTotal.Dentro));
            Assert.That(result.SesgoAceptado, Is.EqualTo("2"));
        });
    }

    [TestCase("20", "2", EstadoErrorTotal.Dentro)]
    [TestCase("18.5", "2", EstadoErrorTotal.Igual)]
    [TestCase("15", "2", EstadoErrorTotal.Excede)]
    [TestCase("", "2", EstadoErrorTotal.NoDisponible)]
    [TestCase("20", null, EstadoErrorTotal.NoDisponible)]
    public void ShouldCompareTheTotalErrorAgainstTheMaximum(string maximum, string? bias, EstadoErrorTotal expected)
    {
        var result = Analyze([100], variation: new ReferenciaVariacion { ErrorMax = maximum }, bias: bias);

        Assert.That(result.EstadoErrorTotal, Is.EqualTo(expected));
    }

    [Test]
    public void ShouldLeaveTheBiologicalCoefficientEmptyWithoutARange()
    {
        var result = Analyze([100], variation: new ReferenciaVariacion { CvbMin = "4" });

        Assert.Multiple(() =>
        {
            Assert.That(result.CvBiologico, Is.Null);
            Assert.That(result.CvRelativo, Is.Null);
            Assert.That(result.Sigma, Is.Empty);
        });
    }

    [Test]
    public void ShouldLeaveTheAnalyticalCoefficientEmptyWhenTheMeanIsZero()
    {
        var input = new EstadisticaControlInput { Mediciones = Measurements([1]), MediaProveedor = "0", DesviacionProveedor = "5" };

        Assert.That(ControlCalidadEstadistica.Analyze(input).CvAnalitico, Is.Null);
    }

    [TestCase(2.5, "no conforme")]
    [TestCase(2.0, "alerta")]
    [TestCase(1.5, "alerta")]
    [TestCase(1.0, "aceptable")]
    [TestCase(0.5, "aceptable")]
    [TestCase(0.2, "Tonks")]
    [TestCase(0.12, "Tonks")]
    [TestCase(0.1, "Aspen")]
    [TestCase(0.04, "Aspen")]
    [TestCase(0.03, "6 Sigma")]
    public void ShouldClassifyTheRelativeCoefficient(double value, string expected)
    {
        Assert.That(ControlCalidadEstadistica.ClasificarRelativo(value), Is.EqualTo(expected));
    }

    [Test]
    [Category(LegacyDivergence)]
    public void ShouldLeaveTheClassificationEmptyAtExactlyOneQuarter()
    {
        Assert.That(ControlCalidadEstadistica.ClasificarRelativo(0.25), Is.Empty, "Defecto del legacy que se conserva.");
    }

    [Test]
    public void ShouldFindTheLastDayOfALimit()
    {
        int[] days = [20260101, 20260102, 20260105, 20260106];

        Assert.Multiple(() =>
        {
            Assert.That(ControlCalidadEstadistica.FindEndDate(days, 20260102, 3), Is.EqualTo(new TerminoLimite(20260106, false)));
            Assert.That(ControlCalidadEstadistica.FindEndDate(days, 20260102, 1), Is.EqualTo(new TerminoLimite(20260102, false)));
            Assert.That(ControlCalidadEstadistica.FindEndDate(days, 20260102, 5), Is.EqualTo(new TerminoLimite(20260102, true)));
            Assert.That(ControlCalidadEstadistica.FindEndDate(days, 20260103, 2), Is.EqualTo(new TerminoLimite(20260103, true)));
        });
    }

    [Test]
    public void ShouldCalculateALimitFromTheMeasurements()
    {
        var result = ControlCalidadEstadistica.CalculateLimits(["98", "100", "102", "104"], 2, 2)!;
        var onlyMean = ControlCalidadEstadistica.CalculateMeanAndDeviation(["98", "100", "102", "104"], 3)!;

        Assert.Multiple(() =>
        {
            Assert.That(result, Is.EqualTo(new LimiteCalculado("101.00", "2.24", "105.47", "96.53", 4)));
            Assert.That((onlyMean.Media, onlyMean.Desviacion, onlyMean.Muestras), Is.EqualTo(("101.000", "2.236", 4)));
            Assert.That(ControlCalidadEstadistica.CalculateLimits([], 2, 2), Is.Null);
        });
    }

    [Test]
    public void ShouldCalculateLimitsFromAWrittenMeanAndDeviation()
    {
        Assert.Multiple(() =>
        {
            Assert.That(ControlCalidadEstadistica.LimitsFromMeanAndDeviation("100", "5", 3, 2), Is.EqualTo(("115.00", "85.00")));
            Assert.That(ControlCalidadEstadistica.LimitsFromMeanAndDeviation("100", "x", 3, 2), Is.Null);
        });
    }

    [Test]
    public void ShouldBuildAndParseTheLimitName()
    {
        string name = ControlCalidadEstadistica.NombreLimite("5", "ABC", new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28));
        var info = ControlCalidadEstadistica.ParseNombreLimite(name);

        Assert.Multiple(() =>
        {
            Assert.That(name, Is.EqualTo("N5-ABC(01.02.2026-28.02.2026)"));
            Assert.That(info, Is.EqualTo(new NombreLimiteInfo("5", "01.02.2026", "28.02.2026")));
            Assert.That(
                ControlCalidadEstadistica.NombreLimite("x", "ABC", new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 2)),
                Does.StartWith("N00-ABC("));
            Assert.That(ControlCalidadEstadistica.ParseNombreLimite("sin fechas"), Is.Null);
        });
    }

    [Test]
    public void ShouldInterpretThePreference()
    {
        Assert.Multiple(() =>
        {
            Assert.That(PreferenciaControl.FromCodigo(23), Is.EqualTo(new PreferenciaControl(2, 3)));
            Assert.That(PreferenciaControl.FromCodigo(12).Codigo, Is.EqualTo(12));
            Assert.That(PreferenciaControl.FromCodigo(99), Is.EqualTo(PreferenciaControl.Default));
            Assert.That(PreferenciaControl.FromCodigo(null), Is.EqualTo(PreferenciaControl.Default));
            Assert.That(new PreferenciaControl(4, 2).IsValid, Is.False);
        });
    }

    [Test]
    public void ShouldUseThreeDecimalsWhenThePreferenceAsksForThem()
    {
        var input = new EstadisticaControlInput
        {
            Mediciones = Measurements([100]),
            Preferencia = new PreferenciaControl(1, 3),
            MediaProveedor = "100",
            DesviacionProveedor = "2.5",
        };

        var result = ControlCalidadEstadistica.Analyze(input);

        Assert.That((result.Proveedor.Media, result.Proveedor.Superior1), Is.EqualTo(("100.000", "102.500")));
    }

    [Test]
    public void ShouldNameTheInstancesAndBarcodePrefixes()
    {
        Assert.Multiple(() =>
        {
            Assert.That(ControlCalidadEstadistica.NombreInstancia(2), Is.EqualTo("Segunda"));
            Assert.That(ControlCalidadEstadistica.NombreInstancia(16), Is.EqualTo("Décimo Sexta"));
            Assert.That(ControlCalidadEstadistica.NombreInstancia(1), Is.Empty);
            Assert.That(ControlCalidadEstadistica.NombreInstancia(17), Is.Empty);
            Assert.That(ControlCalidadEstadistica.PrefijoCodigoBarra("Normal"), Is.EqualTo("01"));
            Assert.That(ControlCalidadEstadistica.PrefijoCodigoBarra("Patológico Bajo"), Is.EqualTo("02"));
            Assert.That(ControlCalidadEstadistica.PrefijoCodigoBarra("Patológico Alto"), Is.EqualTo("03"));
            Assert.That(ControlCalidadEstadistica.PrefijoCodigoBarra("Otro"), Is.Null);
        });
    }

    private static EstadisticaControl Analyze(
        IEnumerable<double> values, ReferenciaVariacion? variation = null, string? bias = null)
    {
        return ControlCalidadEstadistica.Analyze(new EstadisticaControlInput
        {
            Mediciones = Measurements(values),
            MediaProveedor = "100",
            DesviacionProveedor = "10",
            Variacion = variation,
            Sesgo = bias,
        });
    }

    private static List<MedicionControl> Measurements(IEnumerable<double> values)
    {
        int day = 0;

        return values
            .Select(v => new MedicionControl
            {
                Fecha = 20260101 + day++,
                Linea = 1,
                Valor = v.ToString(System.Globalization.CultureInfo.InvariantCulture),
            })
            .ToList();
    }

    private static List<MedicionControl> DailyMeasurements()
    {
        return
        [
            new MedicionControl { Fecha = 20260101, Linea = 1, Valor = "100", Obs = "c1" },
            new MedicionControl { Fecha = 20260101, Linea = 2, Valor = "110", Obs = "c2" },
            new MedicionControl { Fecha = 20260101, Linea = 3, Valor = "120", Obs = "c3" },
            new MedicionControl { Fecha = 20260102, Linea = 1, Valor = "90", Obs = "d1" },
        ];
    }
}
