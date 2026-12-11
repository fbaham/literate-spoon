using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Lookups.Services;
using AliquaLab.Domain.Enums;
using AliquaLab.Infrastructure.Data.Features.Lookups;
using AliquaLab.Tests.Infrastructure;

namespace AliquaLab.Tests.Features.Lookups;

[TestFixture]
public class LookupServiceTests : LabDatabaseFixture
{
    private LookupService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        // Instancia nueva por prueba: la caché no debe arrastrar datos que Respawn ya borró.
        var factory = await WithServiceAsync((IDbConnectionFactory f) => Task.FromResult(f));
        _service = new LookupService(new LookupData(factory));
    }

    [Test]
    public async Task ShouldBeRegisteredAsSingleton()
    {
        var first = await WithServiceAsync((ILookupService s) => Task.FromResult(s));
        var second = await WithServiceAsync((ILookupService s) => Task.FromResult(s));

        Assert.That(second, Is.SameAs(first));
        Assert.That(await first.GetNameAsync(TipoElemento.Seccion, "NOEXI"), Is.Empty);
    }

    [Test]
    public void ShouldMapTheTenElementTypesOfTheLegacy()
    {
        Assert.That(
            Enum.GetValues<TipoElemento>().Select(t => $"{(int)t}:{t}"),
            Is.EqualTo(new[]
            {
                "1:Centro", "2:Seccion", "3:SubSeccion", "4:Categoria", "5:Programa", "6:Prevision", "7:Medico",
                "8:Servicio", "9:TomaDeMuestra", "10:Convenio",
            }));
    }

    [Test]
    public async Task ShouldResolveNameAndCodeOfEveryElementType()
    {
        await InsertAsync("elementos1L", new { codigo = "01", nombre = "Elemento 1" });

        foreach (var type in Enum.GetValues<TipoElemento>().Where(t => t != TipoElemento.Centro))
        {
            await InsertElementAsync((int)type, "01", $"Elemento {(int)type}");
        }

        foreach (var type in Enum.GetValues<TipoElemento>())
        {
            var name = $"Elemento {(int)type}";

            Assert.That(await _service.GetNameAsync(type, "01"), Is.EqualTo(name), type.ToString());
            Assert.That(await _service.GetCodeAsync(type, name), Is.EqualTo("01"), type.ToString());
        }
    }

    [Test]
    public async Task ShouldReadCentersOnlyFromTheirOwnTable()
    {
        await InsertElementAsync(1, "01", "Fila antigua");

        Assert.That(await _service.GetNameAsync(TipoElemento.Centro, "01"), Is.Empty);
    }

    [Test]
    public async Task ShouldResolveCompactNameAndAbbreviation()
    {
        await InsertAsync("elementosdetL", new { numero = 2, codigo = "HEM", nombre = "Hematología", compacto = "Hemato", sigla = "HE" });

        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await _service.GetNameAsync(TipoElemento.Seccion, "HEM", CampoLookup.Compacto), Is.EqualTo("Hemato"));
            Assert.That(await _service.GetNameAsync(TipoElemento.Seccion, "HEM", CampoLookup.Sigla), Is.EqualTo("HE"));
            Assert.That(await _service.GetCodeAsync(TipoElemento.Seccion, "Hemato", CampoLookup.Compacto), Is.EqualTo("HEM"));
            Assert.That(await _service.GetCodeAsync(TipoElemento.Seccion, "HE", CampoLookup.Sigla), Is.EqualTo("HEM"));
        });
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public async Task ShouldReturnEmptyForBlankInput(string? input)
    {
        await InsertElementAsync(2, "", "");
        await InsertUserAsync("", "");

        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await _service.GetNameAsync(TipoElemento.Seccion, input), Is.Empty);
            Assert.That(await _service.GetCodeAsync(TipoElemento.Seccion, input), Is.Empty);
            Assert.That(await _service.GetNameAsync(Catalogo.Examen, input), Is.Empty);
            Assert.That(await _service.GetCodeAsync(Catalogo.Examen, input), Is.Empty);
            Assert.That(await _service.GetUserNameAsync(input), Is.Empty);
            Assert.That(await _service.GetUserCodeAsync(input), Is.Empty);
            Assert.That(await _service.GetPatientNameAsync(input), Is.Empty);
        });
    }

    [Test]
    public async Task ShouldReturnEmptyWhenNotFound()
    {
        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await _service.GetNameAsync(TipoElemento.Medico, "99"), Is.Empty);
            Assert.That(await _service.GetCodeAsync(TipoElemento.Medico, "Nadie"), Is.Empty);
            Assert.That(await _service.GetNameAsync(Catalogo.Condicion, "99", CampoLookup.Descripcion), Is.Empty);
            Assert.That(await _service.GetElementLabelAsync(99), Is.Empty);
            Assert.That(await _service.GetUserCodeAsync("Nadie"), Is.Empty);
            Assert.That(await _service.GetPatientNameAsync("999"), Is.Empty);
        });
    }

    [Test]
    public async Task ShouldReturnEmptyWhenColumnIsNull()
    {
        await InsertAsync("elementosdetL", new { numero = 7, codigo = "01" });
        await InsertAsync("usuariosL", new { codigo = "U1", predeterminado = 0 });

        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await _service.GetNameAsync(TipoElemento.Medico, "01"), Is.Empty);
            Assert.That(await _service.GetUserNameAsync("U1"), Is.Empty);
        });
    }

    [Test]
    public async Task ShouldResolveExamFields()
    {
        await InsertExamAsync("EX1", "Examen sintético", "Ex. sint.", "EXS");

        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await _service.GetNameAsync(Catalogo.Examen, "EX1"), Is.EqualTo("Examen sintético"));
            Assert.That(await _service.GetNameAsync(Catalogo.Examen, "EX1", CampoLookup.Compacto), Is.EqualTo("Ex. sint."));
            Assert.That(await _service.GetNameAsync(Catalogo.Examen, "EX1", CampoLookup.Sigla), Is.EqualTo("EXS"));
            Assert.That(await _service.GetCodeAsync(Catalogo.Examen, "Ex. sint.", CampoLookup.Compacto), Is.EqualTo("EX1"));
        });
    }

    [TestCase(Catalogo.Elemento16, 16)]
    [TestCase(Catalogo.Muestra, 17)]
    [TestCase(Catalogo.Bacteria, 20)]
    [TestCase(Catalogo.Prestador, 21)]
    [TestCase(Catalogo.Forma, 22)]
    [TestCase(Catalogo.GrupoEtario, 45)]
    public async Task ShouldResolveCatalogsStoredAsElements(Catalogo catalog, int number)
    {
        await InsertElementAsync(number, "A1", "Sintético");

        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await _service.GetNameAsync(catalog, "A1"), Is.EqualTo("Sintético"));
            Assert.That(await _service.GetCodeAsync(catalog, "Sintético"), Is.EqualTo("A1"));
        });
    }

    [Test]
    public async Task ShouldFilterGroupCodeByTypeButNotGroupName()
    {
        await InsertAsync("examenesgruL", new { codigo = "G1", nombre = "Perfil", tipo = "G" });
        await InsertAsync("examenesgruL", new { codigo = "S1", nombre = "Perfil", tipo = "SG" });

        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await _service.GetCodeAsync(Catalogo.GrupoExamen, "Perfil"), Is.EqualTo("G1"));
            Assert.That(await _service.GetCodeAsync(Catalogo.SubGrupoExamen, "Perfil"), Is.EqualTo("S1"));
            Assert.That(await _service.GetNameAsync(Catalogo.GrupoExamen, "S1"), Is.EqualTo("Perfil"));
        });
    }

    [Test]
    public async Task ShouldResolveConditionByDescription()
    {
        await InsertAsync("condicionesL", new { codigo = "C1", descripcion = "Ayuno" });

        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await _service.GetNameAsync(Catalogo.Condicion, "C1", CampoLookup.Descripcion), Is.EqualTo("Ayuno"));
            Assert.That(await _service.GetCodeAsync(Catalogo.Condicion, "Ayuno", CampoLookup.Descripcion), Is.EqualTo("C1"));
        });
    }

    [Test]
    public async Task ShouldRejectFieldThatTheMasterDoesNotHave()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.GetNameAsync(Catalogo.Condicion, "C1"));
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetCodeAsync(Catalogo.GrupoExamen, "x", CampoLookup.Sigla));
        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.GetNameAsync(TipoElemento.Seccion, "01", CampoLookup.Descripcion));
    }

    [Test]
    public async Task ShouldRejectValuesOutsideTheEnums()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _service.GetNameAsync((TipoElemento)99, "01"));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _service.GetNameAsync((Catalogo)99, "01"));
        await Assert.ThrowsAsync<ArgumentException>(() => _service.GetNameAsync(TipoElemento.Seccion, "01", (CampoLookup)99));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _service.GetOrderNumberAsync((CorrelativoOrden)99, 1));
    }

    [Test]
    public async Task ShouldTreatInputAsDataAndNotAsSql()
    {
        await InsertElementAsync(2, "01", "O'Higgins");

        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await _service.GetCodeAsync(TipoElemento.Seccion, "O'Higgins"), Is.EqualTo("01"));
            Assert.That(await _service.GetCodeAsync(TipoElemento.Seccion, "' OR '1'='1"), Is.Empty);
            Assert.That(await _service.GetNameAsync(TipoElemento.Seccion, "' OR '1'='1"), Is.Empty);
        });
    }

    [Test]
    public async Task ShouldReturnElementLabel()
    {
        await InsertAsync("elementosdefL", new { numero = 1, nombre = "Sucursal" });

        Assert.That(await _service.GetElementLabelAsync(1), Is.EqualTo("Sucursal"));
    }

    [Test]
    public async Task ShouldReturnCheckDigitLabelFor320()
    {
        Assert.That(await _service.GetElementLabelAsync(320), Is.Empty);

        await InsertAsync("elementosdefL", new { numero = 32, nombre = "Documento" });

        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await _service.GetElementLabelAsync(320), Is.EqualTo("DV"));
            Assert.That(await _service.GetElementLabelAsync(32), Is.EqualTo("Documento"));
        });
    }

    [Test]
    public async Task ShouldResolveUserNameAndCode()
    {
        await InsertUserAsync("U1", "Usuario Sintético");

        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await _service.GetUserNameAsync("U1"), Is.EqualTo("Usuario Sintético"));
            Assert.That(await _service.GetUserCodeAsync("Usuario Sintético"), Is.EqualTo("U1"));
        });
    }

    [Test]
    public async Task ShouldReturnTheSameCodeForUnknownUser()
    {
        Assert.That(await _service.GetUserNameAsync("zz9"), Is.EqualTo("zz9"));
    }

    [Test]
    public async Task ShouldReturnPatientNameWithoutCachingIt()
    {
        await InsertAsync("pacientesL", new { id = "1", nombre = "Paciente Sintético", propio = "" });
        Assert.That(await _service.GetPatientNameAsync("1"), Is.EqualTo("Paciente Sintético"));

        await ExecuteAsync("UPDATE pacientesL SET nombre = N'Otro Sintético'");

        Assert.That(await _service.GetPatientNameAsync("1"), Is.EqualTo("Otro Sintético"));
    }

    [TestCase(CorrelativoOrden.Diario, 1)]
    [TestCase(CorrelativoOrden.Mensual, 2)]
    [TestCase(CorrelativoOrden.Anual, 3)]
    [TestCase(CorrelativoOrden.Unico, 100)]
    [TestCase(CorrelativoOrden.GDiario, 5)]
    [TestCase(CorrelativoOrden.GMensual, 6)]
    [TestCase(CorrelativoOrden.GAnual, 7)]
    [TestCase(CorrelativoOrden.GUnico, 8)]
    public async Task ShouldReturnOrderNumber(CorrelativoOrden number, long expected)
    {
        await InsertAsync(
            "ordenesL",
            new { unico = 100L, diario = 1L, mensual = 2L, anual = 3L, gdiario = 5L, gmensual = 6L, ganual = 7L, gunico = 8L });

        Assert.That(await _service.GetOrderNumberAsync(number, 100), Is.EqualTo(expected));
    }

    [Test]
    public async Task ShouldReturnZeroForMissingOrderOrNullNumber()
    {
        await InsertAsync("ordenesL", new { unico = 100L });

        await Assert.MultipleAsync(async () =>
        {
            Assert.That(await _service.GetOrderNumberAsync(CorrelativoOrden.Diario, 100), Is.Zero);
            Assert.That(await _service.GetOrderNumberAsync(CorrelativoOrden.Diario, 101), Is.Zero);
        });
    }

    [Test]
    public async Task ShouldServeFromCacheUntilInvalidated()
    {
        await InsertElementAsync(2, "ab", "Original");
        await InsertUserAsync("U1", "Antes");
        Assert.That(await _service.GetNameAsync(TipoElemento.Seccion, "ab"), Is.EqualTo("Original"));
        Assert.That(await _service.GetUserNameAsync("U1"), Is.EqualTo("Antes"));

        await ExecuteAsync("UPDATE elementosdetL SET nombre = N'Editado'");
        await ExecuteAsync("UPDATE usuariosL SET nombre = N'Después'");

        // La clave de caché no distingue mayúsculas ni espacios finales, como la base.
        Assert.That(await _service.GetNameAsync(TipoElemento.Seccion, "AB "), Is.EqualTo("Original"));
        Assert.That(await _service.GetUserNameAsync("u1"), Is.EqualTo("Antes"));

        _service.Invalidate();

        Assert.That(await _service.GetNameAsync(TipoElemento.Seccion, "ab"), Is.EqualTo("Editado"));
        Assert.That(await _service.GetUserNameAsync("U1"), Is.EqualTo("Después"));
    }

    [Test]
    public async Task ShouldNotCacheMissingValues()
    {
        Assert.That(await _service.GetNameAsync(TipoElemento.Convenio, "01"), Is.Empty);
        Assert.That(await _service.GetUserNameAsync("U1"), Is.EqualTo("U1"));

        await InsertElementAsync(10, "01", "Nuevo");
        await InsertUserAsync("U1", "Usuario Nuevo");

        Assert.That(await _service.GetNameAsync(TipoElemento.Convenio, "01"), Is.EqualTo("Nuevo"));
        Assert.That(await _service.GetUserNameAsync("U1"), Is.EqualTo("Usuario Nuevo"));
    }

    [Test]
    public async Task ShouldCacheEachTypeAndFieldSeparately()
    {
        await InsertAsync("elementosdetL", new { numero = 2, codigo = "01", nombre = "Sección", sigla = "SE" });
        await InsertElementAsync(8, "01", "Servicio");

        Assert.That(await _service.GetNameAsync(TipoElemento.Seccion, "01"), Is.EqualTo("Sección"));
        Assert.That(await _service.GetNameAsync(TipoElemento.Servicio, "01"), Is.EqualTo("Servicio"));
        Assert.That(await _service.GetNameAsync(TipoElemento.Seccion, "01", CampoLookup.Sigla), Is.EqualTo("SE"));
    }

    private static Task InsertElementAsync(int number, string code, string name)
    {
        return InsertAsync("elementosdetL", new { numero = number, codigo = code, nombre = name });
    }

    private static Task InsertUserAsync(string code, string name)
    {
        return InsertAsync("usuariosL", new { codigo = code, nombre = name, predeterminado = 0 });
    }

    private static Task InsertExamAsync(string code, string name, string compact, string abbreviation)
    {
        return InsertAsync(
            "examenesdefL",
            new
            {
                codigo = code,
                nombre = name,
                compacto = compact,
                sigla = abbreviation,
                estadistica = "",
                restringidosel = 0,
                restringidores = 0,
                restringidoimp = 0,
                restringidoest = 0,
                restringidoweb = 0,
                rango = "",
                integral = 0,
                seleccion = "",
            });
    }
}
