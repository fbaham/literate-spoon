using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Prestaciones.Dtos;
using AliquaLab.Application.Features.Prestaciones.Services;
using AliquaLab.Application.Features.Prestaciones.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Tests.Infrastructure;

namespace AliquaLab.Tests.Features.Prestaciones;

/// <summary>Todos los exámenes y códigos son inventados.</summary>
[TestFixture]
public class PrestacionServiceTests : LabDatabaseFixture
{
    private CurrentSession _session = null!;
    private PrestacionService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        SignIn(Permission.PrestacionesDefinicion);

        var data = await WithServiceAsync((IPrestacionData d) => Task.FromResult(d));
        var lookups = await WithServiceAsync((ILookupService l) => Task.FromResult(l));
        lookups.Invalidate();

        _service = new PrestacionService(
            data, lookups, new AuthorizationService(_session), new ExamenListRequestValidator());
    }

    [Test]
    public async Task ShouldReadADefinitionWithTheNamesOfItsCodes()
    {
        await InsertAsync("elementosdetL", new { numero = 2, codigo = "S1", nombre = "Sección Ficticia" });
        await InsertAsync("elementosdetL", new { numero = 3, codigo = "SS1", nombre = "Subsección Ficticia" });
        await InsertAsync("elementosdetL", new { numero = 4, codigo = "C1", nombre = "Categoría Ficticia" });
        await InsertAsync("elementosdetL", new { numero = 17, codigo = "M1", nombre = "Muestra Ficticia" });
        await InsertAsync("examenesgruL", new { codigo = "G1", nombre = "Grupo Ficticio", tipo = "G" });
        await InsertExamAsync("ADJ", "Adjunto Ficticio");
        await InsertExamAsync("EX1", "Examen Ficticio");
        await ExecuteAsync(
            """
            UPDATE examenesdefL SET seccion = 'S1', subseccion = 'SS1', categoria = 'C1', muestra = 'M1',
                seleccion = 'G1', adjunto = 'ADJ', urgente = 1, externalizable = 1, costoadj = 0, planilla = 1,
                restringidoweb = 5, desglosable = 2, repetible = 1, comunicable = 9, informe = 6, entrega = -3,
                aviso = 2, prioridad = 7, estadistica = '2;ADJ;x;EX1;4'
            WHERE codigo = 'EX1'
            """);

        var exam = await _service.GetAsync("EX1");
        var definition = exam.Definicion;

        Assert.Multiple(() =>
        {
            Assert.That(definition.Nombre, Is.EqualTo("Examen Ficticio"));
            Assert.That(definition.Tipo, Is.EqualTo(TipoExamen.Prestacion));
            Assert.That(definition.Habilitado, Is.True);
            Assert.That(definition.Urgente, Is.True);
            Assert.That(definition.Derivable, Is.True);
            Assert.That(definition.SinCosto, Is.True);
            Assert.That(definition.Planilla, Is.True);
            Assert.That(definition.RestriccionesWeb, Is.EqualTo(RestriccionWeb.Web | RestriccionWeb.Correo));
            Assert.That(definition.Desglosable, Is.EqualTo(2));
            Assert.That(definition.Repetible, Is.EqualTo(1));
            Assert.That(definition.Comunicable, Is.EqualTo(9));
            Assert.That(definition.Informe, Is.EqualTo(6));
            Assert.That(definition.Entrega, Is.EqualTo(-3));
            Assert.That(definition.Aviso, Is.EqualTo(2));
            Assert.That(definition.Prioridad, Is.EqualTo(7));
            Assert.That(exam.SeccionNombre, Is.EqualTo("Sección Ficticia"));
            Assert.That(exam.SubSeccionNombre, Is.EqualTo("Subsección Ficticia"));
            Assert.That(exam.CategoriaNombre, Is.EqualTo("Categoría Ficticia"));
            Assert.That(exam.MuestraNombre, Is.EqualTo("Muestra Ficticia"));
            Assert.That(exam.GrupoNombre, Is.EqualTo("Grupo Ficticio"));
            Assert.That(exam.SubGrupoNombre, Is.Empty);
            Assert.That(exam.AdjuntoNombre, Is.EqualTo("Adjunto Ficticio"));
            Assert.That(exam.Estadistica, Is.EqualTo(new[]
            {
                new ExamenEstadisticaDto(2, "ADJ", "Adjunto Ficticio"),
                new ExamenEstadisticaDto(1, "EX1", "Examen Ficticio"),
            }));
        });
    }

    [Test]
    public async Task ShouldReadARowWithNullColumns()
    {
        // Solo las columnas que no admiten nulos.
        await InsertAsync("examenesdefL", new
        {
            codigo = "EX1",
            estadistica = string.Empty,
            restringidosel = 0,
            restringidores = 0,
            restringidoimp = 0,
            restringidoest = 0,
            restringidoweb = 0,
            rango = string.Empty,
            integral = 0,
            seleccion = string.Empty,
        });

        var exam = await _service.GetAsync("EX1");

        Assert.Multiple(() =>
        {
            Assert.That(exam.Definicion.Nombre, Is.Empty);
            Assert.That(exam.Definicion.Tipo, Is.EqualTo(TipoExamen.Desconocido));
            Assert.That(exam.Definicion.Habilitado, Is.False);
            Assert.That(exam.Definicion.SinCosto, Is.False);
            Assert.That(exam.Estadistica, Is.Empty);
        });
    }

    [TestCase("NOEXISTE")]
    [TestCase("")]
    [TestCase("EX1' OR '1'='1")]
    public async Task ShouldNotFindAnUnknownCode(string code)
    {
        await InsertExamAsync("EX1", "Examen Ficticio");

        Assert.That(await ThrowsAsync<NotFoundException>(() => _service.GetAsync(code)), Is.Not.Null);
    }

    [Test]
    public async Task ShouldListEnabledExamsByNameInPages()
    {
        await InsertExamAsync("E3", "Gamma");
        await InsertExamAsync("E1", "Alfa");
        await InsertExamAsync("E2", "Beta");
        await InsertExamAsync("E4", "Deshabilitado", enabled: 0);

        var first = await _service.ListAsync(new ExamenListRequest { PageSize = 2 });
        var second = await _service.ListAsync(new ExamenListRequest { PageNumber = 2, PageSize = 2 });
        var all = await _service.ListAsync(new ExamenListRequest { SoloHabilitados = false });

        Assert.Multiple(() =>
        {
            Assert.That(first.Items.Select(e => e.Codigo), Is.EqualTo(new[] { "E1", "E2" }));
            Assert.That(second.Items.Select(e => e.Codigo), Is.EqualTo(new[] { "E3" }));
            Assert.That(first.TotalCount, Is.EqualTo(3));
            Assert.That(all.TotalCount, Is.EqualTo(4));
        });
    }

    [Test]
    public async Task ShouldListOnlyTheRequestedType()
    {
        await InsertExamAsync("P1", "Prestación Ficticia");
        await InsertExamAsync("I1", "Insumo Ficticio", type: "I");

        var list = await _service.ListAsync(new ExamenListRequest { Tipo = TipoExamen.Insumo });

        Assert.Multiple(() =>
        {
            Assert.That(list.Items.Single().Codigo, Is.EqualTo("I1"));
            Assert.That(list.Items.Single().Tipo, Is.EqualTo(TipoExamen.Insumo));
        });
    }

    [TestCase(0, 50, null)]
    [TestCase(1, 0, null)]
    [TestCase(1, 501, null)]
    [TestCase(1, 50, TipoExamen.Desconocido)]
    public async Task ShouldRejectAnInvalidListRequest(int page, int size, TipoExamen? type)
    {
        var request = new ExamenListRequest { PageNumber = page, PageSize = size, Tipo = type };

        Assert.That(await ThrowsAsync<ValidationException>(() => _service.ListAsync(request)), Is.Not.Null);
    }

    [Test]
    public async Task ShouldAllowReadingFromAttention()
    {
        SignIn(Permission.OrdenesIngreso);
        await InsertExamAsync("EX1", "Examen Ficticio");

        Assert.That((await _service.GetAsync("EX1")).Definicion.Codigo, Is.EqualTo("EX1"));
    }

    [Test]
    public async Task ShouldDenyReadingWithoutARelatedModule()
    {
        SignIn(Permission.Pacientes);

        var get = await ThrowsAsync<ForbiddenAccessException>(() => _service.GetAsync("EX1"));
        var list = await ThrowsAsync<ForbiddenAccessException>(() => _service.ListAsync(new ExamenListRequest()));

        Assert.Multiple(() =>
        {
            Assert.That(get, Is.Not.Null);
            Assert.That(list, Is.Not.Null);
        });
    }

    private static Task InsertExamAsync(string code, string name, int enabled = 1, string type = "P")
    {
        return InsertAsync("examenesdefL", new
        {
            codigo = code,
            nombre = name,
            compacto = name,
            tipo = type,
            habilitado = enabled,
            estadistica = string.Empty,
            restringidosel = 0,
            restringidores = 0,
            restringidoimp = 0,
            restringidoest = 0,
            restringidoweb = 0,
            rango = string.Empty,
            integral = 0,
            seleccion = string.Empty,
        });
    }

    private static async Task<TException> ThrowsAsync<TException>(Func<Task> action)
        where TException : Exception
    {
        try
        {
            await action();
        }
        catch (TException exception)
        {
            return exception;
        }

        Assert.Fail($"Se esperaba {typeof(TException).Name}.");
        throw new InvalidOperationException();
    }

    private void SignIn(params Permission[] permissions)
    {
        var profile = new string('0', 100).ToCharArray();

        foreach (var permission in permissions)
        {
            profile[(int)permission - 1] = '1';
        }

        var user = new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", Perfil = new string(profile) };
        _session.Start(new SessionInfo(user, "02", 0, DateTimeOffset.UnixEpoch));
    }
}
