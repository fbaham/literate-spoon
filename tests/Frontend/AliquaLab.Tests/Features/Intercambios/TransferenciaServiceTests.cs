using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Intercambios.Dtos;
using AliquaLab.Application.Features.Intercambios.Services;
using AliquaLab.Domain.Entities;
using AliquaLab.Domain.ValueObjects;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.Intercambios;

/// <summary>Transferencia de órdenes por archivo, contra el esquema de referencia y con datos inventados.</summary>
[TestFixture]
public class TransferenciaServiceTests : LabDatabaseFixture
{
    private static readonly DateOnly Date = new(2026, 12, 15);
    private static readonly PeriodoMensual Period = new(2026, 12);

    private string _folder = string.Empty;

    [SetUp]
    public void CreateFolder()
    {
        _folder = Directory.CreateTempSubdirectory("aliqualab-transfer-").FullName;
    }

    [TearDown]
    public void DeleteFolder()
    {
        Directory.Delete(_folder, recursive: true);
    }

    [TestCase("diario")]
    [TestCase("gmensual")]
    [TestCase("unico")]
    public async Task ShouldExportAndImportAnOrderOnlyOnce(string numbering)
    {
        await ConfigureAsync(numbering);
        var created = await CreateOrderAsync("11.111.111-1", "PERSONA UNO");

        await WithServiceAsync(async (ITransferenciaData data) =>
        {
            var service = Service(data);
            var orders = await service.ListAsync(new TransferenciaFiltro(Date, Date));
            Assert.That(orders.Select(o => (o.Numero, o.Paciente, o.Examenes)),
                Is.EqualTo(new[] { (created.Numero, "PERSONA UNO", 2) }));
            Assert.That(await service.ExportAsync(orders, _folder), Is.EqualTo(1));
        });

        // Se simula la base de destino: sin las órdenes ni el paciente.
        await ExecuteAsync("DELETE FROM ordenesL; DELETE FROM ordenesL202612; DELETE FROM peticionesL202612; "
            + "DELETE FROM pacientesL; DELETE FROM correlativosL");

        var first = await ImportAsync();
        var imported = await ScalarAsync<long>("SELECT unico FROM ordenesL");
        var order = await WithServiceAsync((IOrdenData data) => data.GetAsync(Period, imported));

        Assert.Multiple(() =>
        {
            Assert.That(first.Importadas, Is.EqualTo(1));
            Assert.That(first.Rechazadas, Is.Empty);
            Assert.That(order!.Peticiones, Has.Count.EqualTo(2));
            Assert.That(order.Peticiones[0].Resultados[0].Texto, Is.EqualTo("12,5"));
            Assert.That(order.Peticiones[0].Estado, Is.EqualTo("Validado"));
            Assert.That(order.Peticiones[0].Etiquetas, Is.EqualTo("ET1"));
            Assert.That(order.Procedencia, Is.EqualTo("01"));
        });

        // Un cambio local no se pisa al repetir la importación.
        await ExecuteAsync("UPDATE peticionesL202612 SET resultado1 = N'13' WHERE linea = 1");
        var second = await ImportAsync();

        Assert.Multiple(async () =>
        {
            Assert.That((second.Importadas, second.Existentes), Is.EqualTo((0, 1)));
            Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM ordenesL"), Is.EqualTo(1));
            Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM peticionesL202612"), Is.EqualTo(2));
            Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM pacientesL"), Is.EqualTo(1));
            Assert.That(
                await ScalarAsync<string>("SELECT resultado1 FROM peticionesL202612 WHERE linea = 1"),
                Is.EqualTo("13"));
        });

        // El correlativo queda sobre lo importado: la orden siguiente no repite el número.
        var next = await CreateOrderAsync("22.222.222-2", "PERSONA DOS");
        Assert.That(next.Numero, Is.GreaterThan(created.Numero));
    }

    [Test]
    public async Task ShouldRejectAnOrderWhoseDocumentBelongsToAnotherName()
    {
        await ConfigureAsync("diario");
        await CreateOrderAsync("11.111.111-1", "PERSONA UNO");
        await ExportAllAsync();
        await ExecuteAsync("DELETE FROM ordenesL; DELETE FROM ordenesL202612; DELETE FROM peticionesL202612; "
            + "UPDATE pacientesL SET nombre = N'OTRA PERSONA'");

        var result = await ImportAsync();

        Assert.Multiple(async () =>
        {
            Assert.That(result.Importadas, Is.Zero);
            Assert.That(result.Rechazadas, Has.Count.EqualTo(1));
            Assert.That(result.Rechazadas[0], Does.Not.Contain("PERSONA").And.Not.Contain("11.111"));
            Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM ordenesL"), Is.Zero);
        });
    }

    [Test]
    public async Task ShouldImportNothingWhenTheFileIsDamaged()
    {
        await ConfigureAsync("diario");
        await CreateOrderAsync("11.111.111-1", "PERSONA UNO");
        await ExportAllAsync();
        await ExecuteAsync("DELETE FROM ordenesL; DELETE FROM ordenesL202612; DELETE FROM peticionesL202612");
        await File.AppendAllTextAsync(Path.Combine(_folder, "ordenes.txt"), "Pt:cortada");

        await Assert.ThrowsAsync<ValidationException>(ImportAsync);
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM ordenesL"), Is.Zero);
    }

    [Test]
    public async Task ShouldFilterByNumberAndCenter()
    {
        await ConfigureAsync("diario");
        await CreateOrderAsync("11.111.111-1", "PERSONA UNO");
        var second = await CreateOrderAsync("22.222.222-2", "PERSONA DOS");

        await WithServiceAsync(async (ITransferenciaData data) =>
        {
            var byNumber = await Service(data).ListAsync(new TransferenciaFiltro(Date, Date, second.Numero));
            var otherCenter = await Service(data).ListAsync(new TransferenciaFiltro(Date, Date, Centro: "99"));

            Assert.That(byNumber.Select(o => o.Unico), Is.EqualTo(new[] { second.Unico }));
            Assert.That(otherCenter, Is.Empty);
        });
    }

    [Test]
    public async Task ShouldRequireThePermission()
    {
        await WithServiceAsync(async (ITransferenciaData data) =>
        {
            var service = Service(data, Permission.Pacientes);
            await Assert.ThrowsAsync<ForbiddenAccessException>(
                () => service.ListAsync(new TransferenciaFiltro(Date, Date)));
            await Assert.ThrowsAsync<ForbiddenAccessException>(() => service.ImportAsync(_folder));
        });
    }

    [Test]
    public void ShouldReadAFileWrittenByNeolab()
    {
        // Sin los campos que agrega AliquaLab al final de "Os:".
        string[] lines =
        [
            "Ps:1~~PERSONA UNO~~~~~~~~~~",
            "Os:3~0~0~7~0~0~0~0~0~0~15~12~2026~1~202612~20261215~",
            "Ot:1~20261215~~15.12.2026~7~01~~~~~~~~~0~Validado~1~0~1~0~",
            "Pt:7~1~0000001~~~Validado~0~0~0~0~~~~~~0~1~12~ET~~",
        ];

        var order = TransferenciaArchivo.Read(lines).Single();

        Assert.Multiple(() =>
        {
            Assert.That(order.Indice["diario"], Is.EqualTo("3"));
            Assert.That(order.Indice["interno"], Is.EqualTo("0"));
            Assert.That(order.Peticiones.Single()["resultado1"], Is.EqualTo("12"));
            Assert.That(order.Peticiones.Single()["etiquetas"], Is.EqualTo("ET"));
        });
    }

    [Test]
    public void ShouldNotExportATextThatWouldBreakTheFile()
    {
        var empty = new Dictionary<string, string>();
        var order = new OrdenTransferida(
            new Dictionary<string, string> { ["nombre"] = "A~B" }, empty, empty, []);

        Assert.Throws<ConflictException>(() => TransferenciaArchivo.Write([order]));
    }

    private static TransferenciaService Service(
        ITransferenciaData data, Permission permission = Permission.Transferencias)
    {
        var session = SignedIn(permission);

        return new TransferenciaService(
            data,
            (IRecepcionData)data,
            Resolve<IPacienteData>(),
            new AuthorizationService(session),
            session,
            NullLogger<TransferenciaService>.Instance);
    }

    internal static CurrentSession SignedIn(params Permission[] permissions)
    {
        var profile = new string('0', 100).ToCharArray();

        foreach (var permission in permissions)
        {
            profile[(int)permission - 1] = '1';
        }

        var session = new CurrentSession();
        session.Start(new SessionInfo(
            new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", Perfil = new string(profile) },
            "01",
            0,
            DateTimeOffset.UnixEpoch));

        return session;
    }

    private static T Resolve<T>()
        where T : class
    {
        return (T)LabDatabase.Services.GetService(typeof(T))!;
    }

    private async Task ExportAllAsync()
    {
        await WithServiceAsync(async (ITransferenciaData data) =>
        {
            var service = Service(data);
            await service.ExportAsync(await service.ListAsync(new TransferenciaFiltro(Date, Date)), _folder);
        });
    }

    private Task<ResultadoTransferencia> ImportAsync()
    {
        return WithServiceAsync((ITransferenciaData data) => Service(data).ImportAsync(_folder));
    }

    private static async Task<Orden> CreateOrderAsync(string document, string name)
    {
        var ids = await WithServiceAsync((IPacienteData data) =>
            data.InsertAsync([new Paciente { Cedula = document, Nombre = name }], string.Empty));

        return await WithServiceAsync((IOrdenData data) => data.CreateAsync(
            new Orden
            {
                FechaAtencion = Date,
                IdPaciente = ids[0]!,
                Cedula = document,
                Elementos = new Dictionary<int, string> { [Orden.ElementoProcedencia] = "01" },
                Peticiones =
                [
                    new Peticion
                    {
                        Examen = "0000001", Estado = "Validado", Etiquetas = "ET1", Resultados = [new(1, "12,5")],
                    },
                    new Peticion { Examen = "0000002", Costo = 1500, Pago = 500 },
                ],
            },
            new SolicitudNumeracion()));
    }

    private static async Task ConfigureAsync(string numbering)
    {
        await InsertAsync("parametrosgloL", new
        {
            orden = numbering,
            tipobloqueo = 1,
            bloqueo = 0,
            origen = 0,
            compuesto = "",
            volumen = 0,
            // Columnas obligatorias sin valor por defecto.
            laboratorio = "",
            critico = 0,
            id = "",
            pendientes = 0,
            acceso = 0,
            exclusiones = "",
            contenido = 0,
            resiguales = 0,
            eliminacion = 0,
            colinf = 0,
            encabezados = "",
            alcance = 0,
            separados = 0,
            externo = 0,
        });
        await InsertAsync("elementos1L", new
        {
            codigo = "01", bloqueo = 0, inicial = 1, cupo = 0, pendientes = 0, comportamientoweb = "",
        });
    }
}
