using AliquaLab.Domain.ValueObjects;

namespace AliquaLab.Tests.Domain;

/// <summary>
/// Casos borde de los value objects derivados de la semántica de <c>Class4</c> del legacy. Los RUT, nombres y fechas
/// son inventados. La categoría <c>DivergenciaLegacy</c> marca casos de regresión de diferencias con el legacy ya corregidas.
/// </summary>
[TestFixture]
public class ValueObjectsTests
{
    private const string LegacyDivergence = "DivergenciaLegacy";

    private static readonly DateOnly Today = new(2024, 3, 15);

    // ---- Rut ----

    [TestCase("12.345.678", "5")]
    [TestCase("11.111.111", "1")]
    [TestCase("00.000.001", "9")]
    [TestCase("10.000.004", "0")]
    [TestCase("10.000.013", "K")]
    [TestCase("12.345.678-9", "5", Description = "Lo que sigue a la posición 10 se ignora")]
    [TestCase("", "")]
    [TestCase(null, "")]
    [TestCase("1a.345.678", "", Description = "Carácter no numérico: el legacy atrapa el error y devuelve vacío")]
    public void ShouldCalculateCheckDigitLikeLegacy(string? text, string expected)
    {
        Assert.That(Rut.CalculateCheckDigit(text), Is.EqualTo(expected));
    }

    // Class4.DigitoVerificador: Strings.Mid devuelve "" en una posición inexistente y Conversions.ToInteger("")
    // lanza InvalidCastException, que el catch convierte en cadena vacía.
    [Category(LegacyDivergence)]
    [TestCase("12.345.67")]
    [TestCase("12345678")]
    [TestCase("1")]
    public void ShouldReturnEmptyCheckDigitForTextShorterThanTenCharacters(string text)
    {
        Assert.That(Rut.CalculateCheckDigit(text), Is.Empty);
    }

    [TestCase("12.345.678-5", "12345678-5")]
    [TestCase(null, "")]
    public void ShouldRemoveDots(string? text, string expected)
    {
        Assert.That(Rut.RemoveDots(text), Is.EqualTo(expected));
    }

    [TestCase("12.345.678-k", "12345678k")]
    [TestCase("AB123P", "123")]
    [TestCase("", "")]
    public void ShouldKeepOnlyDigitsAndKWhenRemovingFormat(string text, string expected)
    {
        Assert.That(Rut.RemoveFormat(text), Is.EqualTo(expected));
    }

    [TestCase("123456785", "12.345.678-5")]
    [TestCase("12.345.678-5", "12.345.678-5")]
    [TestCase("1-9", "00.000.001-9")]
    [TestCase("123456k", "00.123.456-K")]
    [TestCase("123456780", "12.345.678-0", Description = "No valida el dígito verificador")]
    [TestCase("9912.345.678-5", "12.345.678-5", Description = "Lo que sobra por la izquierda se descarta")]
    [TestCase("1234567P", "1234567P")]
    [TestCase("1234567p", "1234567p")]
    [TestCase("X1234", "X1234")]
    [TestCase("", "")]
    public void ShouldApplyLegacyRutFormat(string text, string expected)
    {
        Assert.That(Rut.ToLegacyFormat(text), Is.EqualTo(expected));
    }

    [TestCase("12.345.678-5", 12345678)]
    [TestCase("00.000.001-9", 1)]
    [TestCase("", 0)]
    [TestCase(null, 0)]
    public void ShouldExtractRutNumberWithoutCheckDigit(string? text, int expected)
    {
        Assert.That(Rut.ExtractNumber(text), Is.EqualTo(expected));
    }

    [Test]
    public void ShouldOverflowWhenRutNumberDoesNotFit()
    {
        Assert.Throws<OverflowException>(() => Rut.ExtractNumber("99.999.999.999-9"));
    }

    // Class4.SoloNumeros: sin dígitos antes de los dos últimos caracteres llama a Conversions.ToInteger(""),
    // que lanza (no hay try/catch).
    [Category(LegacyDivergence)]
    [TestCase("12")]
    [TestCase("AB-1")]
    public void ShouldThrowWhenThereAreNoDigitsToExtract(string text)
    {
        Assert.That(() => Rut.ExtractNumber(text), Throws.Exception);
    }

    [TestCase("12.345.678-5")]
    [TestCase("123456785")]
    [TestCase("  12345678-5  ")]
    [TestCase("012345678-5")]
    public void ShouldParseValidRut(string text)
    {
        Assert.That(Rut.TryParse(text, out var rut), Is.True);
        Assert.Multiple(() =>
        {
            Assert.That(rut.Number, Is.EqualTo(12345678));
            Assert.That(rut.CheckDigit, Is.EqualTo('5'));
            Assert.That(rut.ToString(), Is.EqualTo("12.345.678-5"));
            Assert.That(rut.ToCompactString(), Is.EqualTo("12345678-5"));
        });
    }

    [Test]
    public void ShouldAcceptLowercaseKAsCheckDigit()
    {
        Assert.That(Rut.Parse("10000013-k").CheckDigit, Is.EqualTo('K'));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("12.345.678-9")]
    [TestCase("1234567P")]
    [TestCase("1")]
    [TestCase("0-0")]
    [TestCase("123.456.789-5")]
    [TestCase("12 345 678-5")]
    public void ShouldRejectInvalidRut(string? text)
    {
        Assert.Multiple(() =>
        {
            Assert.That(Rut.TryParse(text, out _), Is.False);
            Assert.Throws<FormatException>(() => Rut.Parse(text));
        });
    }

    [Test]
    public void ShouldBuildRutFromNumberWithinRange()
    {
        Assert.Multiple(() =>
        {
            Assert.That(Rut.FromNumber(1).ToString(), Is.EqualTo("00.000.001-9"));
            Assert.That(Rut.FromNumber(Rut.MaxNumber).ToCompactString(), Is.EqualTo("99999999-9"));
            Assert.Throws<ArgumentOutOfRangeException>(() => Rut.FromNumber(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => Rut.FromNumber(Rut.MaxNumber + 1));
        });
    }

    // ---- PeriodoMensual ----

    [Test]
    public void ShouldBuildTableSuffixFromDate()
    {
        var period = PeriodoMensual.From(Today);

        Assert.Multiple(() =>
        {
            Assert.That(period.ToTableSuffix(), Is.EqualTo("202403"));
            Assert.That(period.FirstDay, Is.EqualTo(new DateOnly(2024, 3, 1)));
            Assert.That(period.LastDay, Is.EqualTo(new DateOnly(2024, 3, 31)));
        });
    }

    [TestCase("202401", true)]
    [TestCase("202412", true)]
    [TestCase("202400", false)]
    [TestCase("202413", false)]
    [TestCase("000001", false)]
    [TestCase("20241", false)]
    [TestCase("2024011", false)]
    [TestCase("2024-1", false)]
    [TestCase("202401]", false)]
    [TestCase(null, false)]
    public void ShouldOnlyParseWellFormedTableSuffix(string? suffix, bool expected)
    {
        Assert.That(PeriodoMensual.TryParseTableSuffix(suffix, out _), Is.EqualTo(expected));
    }

    [TestCase(0, 1)]
    [TestCase(10000, 1)]
    [TestCase(2024, 0)]
    [TestCase(2024, 13)]
    public void ShouldRejectPeriodOutOfRange(int year, int month)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = new PeriodoMensual(year, month));
    }

    [Test]
    public void ShouldMoveAcrossYears()
    {
        Assert.Multiple(() =>
        {
            Assert.That(new PeriodoMensual(2024, 12).Next(), Is.EqualTo(new PeriodoMensual(2025, 1)));
            Assert.That(new PeriodoMensual(2024, 1).Previous(), Is.EqualTo(new PeriodoMensual(2023, 12)));
            Assert.That(new PeriodoMensual(2024, 3).AddMonths(-15), Is.EqualTo(new PeriodoMensual(2022, 12)));
            Assert.Throws<ArgumentOutOfRangeException>(() => new PeriodoMensual(9999, 12).Next());
            Assert.Throws<ArgumentOutOfRangeException>(() => new PeriodoMensual(1, 1).Previous());
        });
    }

    [Test]
    public void ShouldEnumerateInclusiveRange()
    {
        var range = PeriodoMensual.Range(new PeriodoMensual(2023, 11), new PeriodoMensual(2024, 2));

        Assert.Multiple(() =>
        {
            Assert.That(range.Select(p => p.ToTableSuffix()), Is.EqualTo(new[] { "202311", "202312", "202401", "202402" }));
            Assert.That(PeriodoMensual.Range(new PeriodoMensual(9999, 12), new PeriodoMensual(9999, 12)), Has.Count.EqualTo(1));
            Assert.Throws<ArgumentException>(
                () => PeriodoMensual.Range(new PeriodoMensual(2024, 2), new PeriodoMensual(2024, 1)));
        });
    }

    // Class4.mensual: código "revuelto" que rota según el mes.
    [TestCase(1, "7574")]
    [TestCase(2, "1735")]
    [TestCase(3, "7227")]
    [TestCase(4, "1037")]
    public void ShouldReproduceLegacyMonthlyCode(int month, string expected)
    {
        Assert.That(new PeriodoMensual(2024, month).ToLegacyCode(), Is.EqualTo(expected));
    }

    // ---- FechaLegacy ----

    [TestCase("15-03-2024")]
    [TestCase("15.03.2024")]
    [TestCase("15/03/2024")]
    [TestCase("15-3-2024")]
    public void ShouldParseLegacyDateText(string text)
    {
        Assert.That(FechaLegacy.TryParse(text, out var date), Is.True);
        Assert.That(date, Is.EqualTo(Today));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("---")]
    [TestCase("31-02-2024")]
    [TestCase("29-02-2023")]
    [TestCase("15-13-2024")]
    [TestCase("15-03-24")]
    [TestCase("15-03.2024")]
    [TestCase("15032024")]
    public void ShouldRejectInvalidDateText(string? text)
    {
        Assert.Multiple(() =>
        {
            Assert.That(FechaLegacy.TryParse(text, out _), Is.False);
            Assert.That(FechaLegacy.ToAbsoluteDate(text), Is.Zero);
        });
    }

    [Test]
    public void ShouldFormatDates()
    {
        Assert.Multiple(() =>
        {
            Assert.That(FechaLegacy.ToDashedText(Today), Is.EqualTo("15-03-2024"));
            Assert.That(FechaLegacy.ToReadable(Today), Is.EqualTo("15.03.2024"));
            Assert.That(FechaLegacy.ToReadable(Today, new TimeOnly(9, 5)), Is.EqualTo("15.03.2024  09:05"));
            Assert.That(FechaLegacy.ToCompact(Today), Is.EqualTo("15032024"));
            Assert.That(FechaLegacy.ToAbsoluteDate(Today), Is.EqualTo(20240315));
            Assert.That(FechaLegacy.ToAbsoluteDate("15-03-2024"), Is.EqualTo(20240315));
            Assert.That(FechaLegacy.ToAbsoluteDateText(Today), Is.EqualTo("20240315"));
            Assert.That(FechaLegacy.ToAbsoluteStampText(Today, new TimeOnly(15, 30)), Is.EqualTo("202403151530"));
        });
    }

    [TestCase("15032024", "15-03-2024")]
    [TestCase("15-03-2024", "15--0-3-20", Description = "Bug legacy: con separadores sale corrupto")]
    [TestCase("1", "10-00-0000")]
    [TestCase("", "")]
    public void ShouldFormatCompactDateLikeLegacy(string text, string expected)
    {
        Assert.That(FechaLegacy.FormatCompact(text), Is.EqualTo(expected));
    }

    [TestCase("15032024", true)]
    [TestCase("31022024", false)]
    [TestCase("1503202", false)]
    [TestCase("15-03-24", false)]
    public void ShouldValidateCompactDate(string text, bool expected)
    {
        Assert.That(FechaLegacy.TryParseCompact(text, out _), Is.EqualTo(expected));
    }

    [TestCase("5", "3", "24", "05-03-0024")]
    [TestCase("", "", "", "00-00-0000")]
    [TestCase("31", "2", "2024", "31-02-2024")]
    public void ShouldJoinDatePartsWithoutValidating(string day, string month, string year, string expected)
    {
        Assert.That(FechaLegacy.FromParts(day, month, year), Is.EqualTo(expected));
    }

    [Test]
    public void ShouldThrowWhenDatePartIsNotAnInteger()
    {
        Assert.Throws<FormatException>(() => FechaLegacy.FromParts("a", "3", "2024"));
    }

    [TestCase("15-03-24", "15.03.2024")]
    [TestCase("15-03-2024", "15.03.2020", Description = "Bug legacy: siglo fijo")]
    [TestCase("", "..20")]
    public void ShouldExpandShortDateLikeLegacy(string text, string expected)
    {
        Assert.That(FechaLegacy.ToLongDate(text), Is.EqualTo(expected));
    }

    [TestCase("20240315", "15.03.2024")]
    [TestCase("202403151530", "15.03.2024  15:30")]
    [TestCase("99999999", "99.99.9999")]
    [TestCase("0", "")]
    [TestCase("", "")]
    [TestCase(null, "")]
    [TestCase("2024031", null)]
    public void ShouldConvertAbsoluteTextToReadable(string? text, string? expected)
    {
        Assert.That(FechaLegacy.ToReadable(text), Is.EqualTo(expected));
    }

    [Test]
    public void ShouldParseAbsoluteValues()
    {
        Assert.Multiple(() =>
        {
            Assert.That(FechaLegacy.TryParseAbsoluteDate(20240315, out var date), Is.True);
            Assert.That(date, Is.EqualTo(Today));
            Assert.That(FechaLegacy.TryParseAbsoluteDate(0, out _), Is.False);
            Assert.That(FechaLegacy.TryParseAbsoluteDate(20240230, out _), Is.False);

            Assert.That(FechaLegacy.TryParseAbsoluteText("20240315", out _, out var noTime), Is.True);
            Assert.That(noTime, Is.Null);
            Assert.That(FechaLegacy.TryParseAbsoluteText("202403151530", out _, out var time), Is.True);
            Assert.That(time, Is.EqualTo(new TimeOnly(15, 30)));
            Assert.That(FechaLegacy.TryParseAbsoluteText("202403152460", out _, out _), Is.False);
            Assert.That(FechaLegacy.TryParseAbsoluteText("2024031", out _, out _), Is.False);
        });
    }

    [TestCase("1530", "15:30")]
    [TestCase("9999", "99:99")]
    [TestCase("", ":")]
    public void ShouldFormatTimeByPositionWithoutValidating(string text, string expected)
    {
        Assert.That(FechaLegacy.ToReadableTime(text), Is.EqualTo(expected));
    }

    [TestCase("0000", true)]
    [TestCase("2359", true)]
    [TestCase("2400", false)]
    [TestCase("1260", false)]
    [TestCase("930", false)]
    public void ShouldValidateTime(string text, bool expected)
    {
        Assert.That(FechaLegacy.TryParseTime(text, out _), Is.EqualTo(expected));
    }

    [Test]
    public void ShouldHandleAbsoluteTime()
    {
        Assert.Multiple(() =>
        {
            Assert.That(FechaLegacy.ToAbsoluteTime(new TimeOnly(15, 30)), Is.EqualTo(1530));
            Assert.That(FechaLegacy.ToReadableTime(new TimeOnly(9, 5)), Is.EqualTo("09:05"));
            // Class4.HAbsoluta nunca se implementó: siempre 1200.
            Assert.That(FechaLegacy.LegacyAbsoluteTime("0830"), Is.EqualTo(1200));
            Assert.That(FechaLegacy.LegacyAbsoluteTime(null), Is.EqualTo(1200));
        });
    }

    [Test]
    public void ShouldReturnDayOfYearAndDayOfWeek()
    {
        Assert.Multiple(() =>
        {
            Assert.That(FechaLegacy.DayOfYearText(new DateOnly(2024, 1, 1)), Is.EqualTo("001"));
            Assert.That(FechaLegacy.DayOfYearText(new DateOnly(2024, 12, 31)), Is.EqualTo("366"));
            Assert.That(FechaLegacy.IsoDayOfWeekText(new DateOnly(2024, 3, 11)), Is.EqualTo("1"));
            Assert.That(FechaLegacy.IsoDayOfWeekText(new DateOnly(2024, 3, 17)), Is.EqualTo("7"));
        });
    }

    [TestCase(2023, 1, 1, 1)]
    [TestCase(2023, 1, 2, 2)]
    [TestCase(2023, 1, 8, 2)]
    [TestCase(2023, 1, 9, 3)]
    [TestCase(2019, 1, 6, 1)]
    [TestCase(2019, 1, 7, 2)]
    [TestCase(2024, 1, 1, 2, Description = "Si el 1 de enero es lunes no existe la semana 1")]
    [TestCase(2024, 12, 31, 54)]
    public void ShouldNumberWeeksLikeLegacy(int year, int month, int day, int expected)
    {
        Assert.That(FechaLegacy.WeekOf(new DateOnly(year, month, day)), Is.EqualTo(expected));
    }

    // ---- Edad (hoy = 15-03-2024) ----

    [TestCase("20-03-1990", "33 años y 11 meses")]
    [TestCase("15-03-1990", "34 años")]
    [TestCase("15-02-2023", "1 año y 1 mes")]
    [TestCase("14-01-2024", "2 meses y 1 día")]
    [TestCase("15-02-2024", "1 mes")]
    [TestCase("01-03-2024", "14 días")]
    [TestCase("14-03-2024", "1 día")]
    [TestCase("15-03-2024", "Recién nacido")]
    public void ShouldDescribeAge(string birth, string expected)
    {
        Assert.Multiple(() =>
        {
            Assert.That(Edad.DescribeCurrent(birth, Today), Is.EqualTo(expected));
            Assert.That(Edad.DescribeFromLegacyText(birth, Today), Is.EqualTo(expected));
        });
    }

    [Test]
    public void ShouldBorrowThirtyDaysAndTwelveMonths()
    {
        var age = Edad.Between(new DateOnly(1990, 3, 20), Today);

        Assert.Multiple(() =>
        {
            Assert.That(age, Is.EqualTo(new Edad(33, 11, 25)));
            Assert.That(age.ToLegacyDays(), Is.EqualTo((33 * 365) + (11 * 30) + 25));
        });
    }

    [Test]
    public void ShouldHandleFutureBirthDateDifferentlyPerLegacyFunction()
    {
        Assert.Multiple(() =>
        {
            // Class4.edad corta las fechas futuras; Class4.EdadActual no.
            Assert.That(Edad.DescribeFromLegacyText("16-03-2024", Today), Is.Empty);
            Assert.That(Edad.DescribeCurrent("16-03-2024", Today), Is.EqualTo("11 meses y 29 días"));
        });
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("---")]
    public void ShouldHandleUnrecognizedBirthDatePerLegacyFunction(string? birth)
    {
        Assert.Multiple(() =>
        {
            Assert.That(Edad.DescribeCurrent(birth, Today), Is.Empty);
            // Class4.edad evalúa ToDate aunque el texto sea vacío (Or sin cortocircuito) y lanza.
            Assert.Throws<FormatException>(() => Edad.DescribeFromLegacyText(birth, Today));
        });
    }

    [TestCase("31-12-1990", "99 años", "34", Description = "Con fecha válida solo resta años calendario")]
    [TestCase("", "5 años", "5")]
    [TestCase("", "45 años", "45")]
    [TestCase("", "100 años", "100")]
    [TestCase("", "3 meses", "3")]
    [TestCase("", "Recién nacido", "")]
    [TestCase("", "45", "")]
    [TestCase("", null, "")]
    public void ShouldReturnCurrentYears(string birth, string? age, string expected)
    {
        Assert.That(Edad.CurrentYearsText(birth, age, Today), Is.EqualTo(expected));
    }

    [TestCase("20-03-1990", "", 12400)]
    [TestCase("15-03-2024", "", 0)]
    [TestCase("", "12 años", 4380)]
    [TestCase("", "5 años", -1, Description = "Bug legacy: toma '5 a'")]
    [TestCase("", "2", 730)]
    [TestCase("", "1.5", 548, Description = "Redondeo al par")]
    [TestCase("", "", -1)]
    [TestCase("", null, -1)]
    public void ShouldCountDaysLived(string birth, string? age, int expected)
    {
        Assert.That(Edad.DaysLived(birth, age, Today), Is.EqualTo(expected));
    }

    // Class4.DiasCumplidos con "5-3-2024": Left(2) = "5-" y Mid(4, 2) = "-2". Conversions.ToInteger admite el signo
    // al final y al inicio (-5 y -2), así que el legacy no lanza: 0*365 + (3+2)*30 + (15+5) = 170.
    [Test]
    [Category(LegacyDivergence)]
    public void ShouldNotThrowForSingleDigitDayAndMonthWhenCountingDays()
    {
        Assert.That(Edad.DaysLived("5-3-2024", "", Today), Is.EqualTo(170));
    }

    // ---- NombrePersona y DecimalLegacy ----

    [TestCase("ÑÁÉÍÓÚÜ ñáéíóú", "NAEIOUU naeiou")]
    [TestCase("pingüino", "pingüino", Description = "Bug legacy: la ü minúscula no se reemplaza")]
    [TestCase("", "")]
    [TestCase(null, "")]
    public void ShouldMakeNameReadable(string? name, string expected)
    {
        Assert.Multiple(() =>
        {
            Assert.That(NombrePersona.ToReadable(name), Is.EqualTo(expected));
            Assert.That(new NombrePersona(name).ToReadable(), Is.EqualTo(expected));
        });
    }

    [TestCase("O'Prueba d'Ejemplo", "O^Prueba d^Ejemplo")]
    [TestCase("Sin Cambios", "Sin Cambios")]
    [TestCase(null, "")]
    public void ShouldReplaceApostrophesInName(string? name, string expected)
    {
        Assert.That(new NombrePersona(name).ToFiltered(), Is.EqualTo(expected));
    }

    [TestCase("1,5", "1.5")]
    [TestCase(",5", "0.5")]
    [TestCase(".5", "0.5")]
    [TestCase("1.234,5", "1.234.5")]
    [TestCase("abc", "abc")]
    [TestCase("", "")]
    [TestCase(null, "")]
    public void ShouldNormalizeDecimalPoint(string? text, string expected)
    {
        Assert.That(DecimalLegacy.NormalizeDecimalPoint(text), Is.EqualTo(expected));
    }
}
