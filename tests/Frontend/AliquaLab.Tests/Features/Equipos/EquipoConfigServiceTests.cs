using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Equipos.Dtos;
using AliquaLab.Application.Features.Equipos.Services;
using AliquaLab.Application.Features.Equipos.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.Equipos;

/// <summary>Configuración de equipos, inventados sobre la base efímera.</summary>
[TestFixture]
public class EquipoConfigServiceTests : LabDatabaseFixture
{
    private const int User = 0;
    private const int Admin = 1;
    private const int Support = 2;

    private CurrentSession _session = null!;
    private EquipoConfigService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        SignIn(Support);

        var data = await WithServiceAsync((IEquipoConfigData d) => Task.FromResult(d));
        _service = new EquipoConfigService(
            data, new FixedPorts(), new AuthorizationService(_session), _session, new InstanciaEquipoValidator(),
            new AnalizadorValidator(), new EquivalenciaValidator(), NullLogger<EquipoConfigService>.Instance);

        await InsertAsync("analizadoresL", new { nombre = "Analizador Ficticio", sigla = "AF" });
        await InsertAsync("examenesdefL", Exam("HEMO", "Hemograma", "T1", 1));
        await InsertAsync("examenesdefL", Exam("GLU", "Glicemia", "T2", 0));
    }

    [Test]
    public async Task ShouldRequireAdministrator()
    {
        SignIn(User);

        await Assert.ThatAsync(() => _service.GetInstancesAsync(), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.GetInstanceAsync(2), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => _service.SaveInstanceAsync(Definition(), 2), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.DeleteInstanceAsync(2), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.GetEquivalencesAsync(), Throws.TypeOf<ForbiddenAccessException>());
        Assert.That(() => _service.GetSerialPorts(), Throws.TypeOf<ForbiddenAccessException>());
    }

    [Test]
    public async Task ShouldReserveCreationAndAnalyzersForSupport()
    {
        await _service.SaveInstanceAsync(Definition(), null);
        SignIn(Admin);

        Assert.That(_service.CanManageEquipment, Is.False);
        await Assert.ThatAsync(
            () => _service.SaveInstanceAsync(Definition() with { Instancia = 3 }, null),
            Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => _service.SaveAnalyzerAsync(new Analizador("Otro", ""), null),
            Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => _service.DeleteAnalyzerAsync("Analizador Ficticio"), Throws.TypeOf<ForbiddenAccessException>());

        await _service.SaveInstanceAsync(Definition() with { Numero = 4 }, 2);

        Assert.That((await _service.GetInstanceAsync(2)).Numero, Is.EqualTo(4));
    }

    [Test]
    public async Task ShouldSaveSerialDefinitionWithLegacyStrings()
    {
        await _service.SaveInstanceAsync(Definition(), null);

        Assert.That(
            await ScalarAsync<string>(
                """
                SELECT CONCAT(estacion, '/', conexion, '/', protocolo, '/', puerto, '/', parametros, '/', posicion, '/',
                    registro, '/', carga, '/', adicional, '/', perfil)
                FROM instanciasdefL WHERE instancia = 2
                """),
            Is.EqualTo("00/1309600e71/1/3/9600,e,7,1/1;10/5/1//"));
        Assert.That(
            await ScalarAsync<string>("SELECT codigo FROM instanciasdetL WHERE linea = 1"),
            Is.EqualTo("1|E|HEMO           |"));
        Assert.That(await ScalarAsync<string>("SELECT codigo FROM instanciasdetL WHERE linea = 2"), Is.Empty);
    }

    [Test]
    public async Task ShouldReadBackWhatWasSaved()
    {
        var definition = Definition();

        await _service.SaveInstanceAsync(definition, null);
        var stored = await _service.GetInstanceAsync(2);

        Assert.That(stored with { Parametros = [] }, Is.EqualTo(definition with { Parametros = [] }));
        Assert.That(stored.Parametros, Is.EqualTo(definition.Parametros));
        Assert.That(stored.Conexion.NombrePuertoSerie, Is.EqualTo("COM3"));
        Assert.That(
            await _service.GetInstancesAsync(),
            Is.EqualTo(new[] { new InstanciaResumen(2, "Analizador Ficticio", 1) }));
    }

    [Test]
    public async Task ShouldSaveTcpDefinition()
    {
        var link = new ConexionEquipo { Tipo = TipoConexion.Tcp, Puerto = 5100, Direccion = "192.0.2.10" };

        await _service.SaveInstanceAsync(Definition() with { Conexion = link }, null);

        Assert.That(
            await ScalarAsync<string>(
                "SELECT CONCAT(conexion, '/', protocolo, '/', puerto, '/', parametros, '/', ubicacion) FROM instanciasdefL"),
            Is.EqualTo("45100/4/5100//192.0.2.10"));
        Assert.That((await _service.GetInstanceAsync(2)).Conexion, Is.EqualTo(link));
    }

    [Test]
    public async Task ShouldReadIncompleteLegacyRows()
    {
        await InsertAsync(
            "instanciasdefL",
            new { instancia = 5, analizador = "Sin Lista", protocolo = 1, parametros = "19200", adicional = "", perfil = "" });
        await InsertAsync("instanciasdetL", new { instancia = 5, linea = 1 });

        var stored = await _service.GetInstanceAsync(5);

        Assert.That((stored.Conexion.Velocidad, stored.Conexion.BitsDatos), Is.EqualTo((19200, 8)));
        Assert.That((stored.InicioId, stored.DigitosId, stored.DigitosOrden), Is.EqualTo(("", "", 6)));
        Assert.That(stored.Parametros.Single().Habilitado, Is.True);
    }

    [Test]
    public async Task ShouldKeepColumnsItDoesNotEditAndMoveTheLinesWhenRenumbered()
    {
        await _service.SaveInstanceAsync(Definition(), null);
        await ExecuteAsync("UPDATE instanciasdefL SET perfil = 'P1', control4 = '44', lote1 = 'L-1'");

        var stored = await _service.GetInstanceAsync(2);
        await _service.SaveInstanceAsync(stored with { Instancia = 7 }, 2);

        Assert.That(
            await ScalarAsync<string>("SELECT CONCAT(instancia, '/', perfil, '/', control4, '/', lote1) FROM instanciasdefL"),
            Is.EqualTo("7/P1/44/L-1"));
        Assert.That(
            await ScalarAsync<int>("SELECT COUNT(*) FROM instanciasdetL WHERE instancia = 7"), Is.EqualTo(2));
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM instanciasdetL"), Is.EqualTo(2));
    }

    [Test]
    public async Task ShouldNotAssignTheSameInstanceTwice()
    {
        await _service.SaveInstanceAsync(Definition(), null);
        await _service.SaveInstanceAsync(Definition() with { Instancia = 3, Parametros = [] }, null);

        await Assert.ThatAsync(
            () => _service.SaveInstanceAsync(Definition(), null), Throws.TypeOf<ConflictException>());
        await Assert.ThatAsync(
            () => _service.SaveInstanceAsync(Definition(), 3), Throws.TypeOf<ConflictException>());
        await Assert.ThatAsync(
            () => _service.SaveInstanceAsync(Definition() with { Instancia = 9 }, 9),
            Throws.TypeOf<NotFoundException>());
        await Assert.ThatAsync(
            () => _service.SaveInstanceAsync(Definition() with { Instancia = 4, Analizador = "No Existe" }, null),
            Throws.TypeOf<NotFoundException>());
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM instanciasdefL"), Is.EqualTo(2));
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM instanciasdetL"), Is.EqualTo(2));
    }

    [Test]
    public async Task ShouldRejectInvalidDefinitions()
    {
        var valid = Definition();

        InstanciaEquipo[] invalid =
        [
            valid with { Instancia = 1 },
            valid with { Analizador = "" },
            valid with { Control1 = "12a" },
            valid with { InicioId = "12345", DigitosId = "12345" },
            valid with { Conexion = valid.Conexion with { Tipo = TipoConexion.SinDefinir } },
            valid with { Conexion = valid.Conexion with { Puerto = 0 } },
            valid with { Conexion = valid.Conexion with { BitsDatos = 9 } },
            valid with { Parametros = [new() { Linea = 1 }, new() { Linea = 1 }] },
            valid with { Parametros = [new() { Linea = 1, Salida = new string('x', 16) }] },
        ];

        foreach (var definition in invalid)
        {
            await Assert.ThatAsync(
                () => _service.SaveInstanceAsync(definition, null), Throws.TypeOf<ValidationException>());
        }

        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM instanciasdefL"), Is.Zero);
    }

    [Test]
    public async Task ShouldDeleteOnlyTheChosenInstance()
    {
        await _service.SaveInstanceAsync(Definition(), null);
        await _service.SaveInstanceAsync(Definition() with { Instancia = 3 }, null);

        await _service.DeleteInstanceAsync(2);

        Assert.That((await _service.GetInstancesAsync()).Select(i => i.Instancia), Is.EqualTo(new[] { 3 }));
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM instanciasdetL"), Is.EqualTo(2));
        await Assert.ThatAsync(() => _service.DeleteInstanceAsync(2), Throws.TypeOf<NotFoundException>());
        await Assert.ThatAsync(() => _service.GetInstanceAsync(2), Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task ShouldListOnlyCommunicableExams()
    {
        Assert.That(
            await _service.GetExamsAsync(), Is.EqualTo(new[] { new ExamenComunicable("HEMO", "Hemograma", "T1") }));
    }

    [Test]
    public async Task ShouldRenameAnalyzerInItsInstancesAndProtectItFromDeletion()
    {
        await _service.SaveInstanceAsync(Definition(), null);

        await _service.SaveAnalyzerAsync(new Analizador("Renombrado", "RN"), "Analizador Ficticio");

        Assert.That((await _service.GetInstanceAsync(2)).Analizador, Is.EqualTo("Renombrado"));
        await Assert.ThatAsync(() => _service.DeleteAnalyzerAsync("Renombrado"), Throws.TypeOf<ConflictException>());

        await _service.DeleteInstanceAsync(2);
        await _service.DeleteAnalyzerAsync("Renombrado");

        Assert.That(await _service.GetAnalyzersAsync(), Is.Empty);
    }

    [Test]
    public async Task ShouldRejectDuplicatedOrInvalidAnalyzers()
    {
        await Assert.ThatAsync(
            () => _service.SaveAnalyzerAsync(new Analizador("ANALIZADOR FICTICIO", ""), null),
            Throws.TypeOf<ConflictException>());
        await Assert.ThatAsync(
            () => _service.SaveAnalyzerAsync(new Analizador("  ", ""), null), Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(
            () => _service.SaveAnalyzerAsync(new Analizador(new string('a', 26), ""), null),
            Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(
            () => _service.SaveAnalyzerAsync(new Analizador("Nuevo", ""), "No Existe"),
            Throws.TypeOf<NotFoundException>());
        Assert.That(await _service.GetAnalyzersAsync(), Has.Count.EqualTo(1));
    }

    [Test]
    public async Task ShouldNumberEquivalenceLinesByCode()
    {
        Assert.That(await _service.SaveEquivalenceAsync(new Equivalencia("POS", 0, "+", "Positivo")), Is.EqualTo(1));
        Assert.That(await _service.SaveEquivalenceAsync(new Equivalencia("POS", 0, "P'", "Positivo")), Is.EqualTo(2));
        Assert.That(await _service.SaveEquivalenceAsync(new Equivalencia("NEG", 0, "-", "Negativo")), Is.EqualTo(1));

        await _service.SaveEquivalenceAsync(new Equivalencia("POS", 2, "pos", "Reactivo"));
        await _service.DeleteEquivalenceAsync("POS", 1);

        Assert.That(
            await _service.GetEquivalencesAsync(),
            Is.EqualTo(new[]
            {
                new Equivalencia("NEG", 1, "-", "Negativo"), new Equivalencia("POS", 2, "pos", "Reactivo"),
            }));
        await Assert.ThatAsync(
            () => _service.SaveEquivalenceAsync(new Equivalencia("POS", 9, "x", "y")),
            Throws.TypeOf<NotFoundException>());
        await Assert.ThatAsync(
            () => _service.SaveEquivalenceAsync(new Equivalencia("", 0, "x", "y")),
            Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(() => _service.DeleteEquivalenceAsync("POS", 1), Throws.TypeOf<NotFoundException>());
    }

    private static InstanciaEquipo Definition()
    {
        return new InstanciaEquipo
        {
            Instancia = 2,
            Analizador = "Analizador Ficticio",
            Conexion = new ConexionEquipo { Puerto = 3, Paridad = Paridad.Par, BitsDatos = 7 },
            Registro = NivelRegistro.LocalYGlobalParcial,
            Carga = ModoCarga.Automatica,
            InicioId = "1",
            DigitosId = "10",
            Control1 = "901",
            Parametros =
            [
                new()
                {
                    Linea = 1, Parametro = "WBC", Examen = "HEMO", Posicion = 4, Caracteres = 6, IdTecnica = "01",
                    Llegada = "WBC", Categoria = "T1", Subcategoria = "S1", Pertenencia = "A|B",
                },
                new() { Linea = 2, Parametro = "O'Neil", Habilitado = false, Validable = false },
            ],
        };
    }

    private static object Exam(string code, string name, string category, int communicable)
    {
        return new
        {
            codigo = code, compacto = name, categoria = category, comunicable = communicable, tipo = "E",
            estadistica = "", restringidosel = 0, restringidores = 0, restringidoimp = 0, restringidoest = 0,
            restringidoweb = 0, rango = "", integral = 0, seleccion = "",
        };
    }

    private void SignIn(int level)
    {
        var user = new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", NivelAdministrador = level };
        _session.Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }

    private sealed class FixedPorts : ISerialPortCatalog
    {
        public IReadOnlyList<string> GetPortNames() => ["COM3"];
    }
}
