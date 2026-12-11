using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Definiciones.Dtos;
using AliquaLab.Application.Features.Definiciones.Services;
using AliquaLab.Application.Features.Definiciones.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.Definiciones;

/// <summary>Registros inventados sobre la base efímera.</summary>
[TestFixture]
public class CostosServiceTests : LabDatabaseFixture
{
    private CurrentSession _session = null!;
    private CostosService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        SignIn(Permission.ElementosCostos);

        var data = await WithServiceAsync((IDefinicionesData d) => Task.FromResult(d));
        var lookups = await WithServiceAsync((ILookupService l) => Task.FromResult(l));
        lookups.Invalidate();
        _service = new CostosService(
            data,
            lookups,
            _session,
            new AuthorizationService(_session),
            new ElementoDetalleValidator(),
            NullLogger<CostosService>.Instance);
    }

    [Test]
    public async Task ShouldReadAndRenameTheThreeElements()
    {
        await InsertAsync("elementosdefL", new { numero = 21, tipo = "C", nombre = "Insumo" });
        await InsertAsync("elementosdefL", new { numero = 23, tipo = "C", nombre = "Reactivo" });

        await _service.RenameAsync(GrupoElemento.Costo21, " Material ");

        Assert.That(
            await _service.GetElementsAsync(),
            Is.EqualTo(new[]
            {
                new ElementoCostoDto(GrupoElemento.Costo21, "Material"),
                new ElementoCostoDto(GrupoElemento.Costo22, ""),
                new ElementoCostoDto(GrupoElemento.Costo23, "Reactivo"),
            }));
        await Assert.ThatAsync(
            () => _service.RenameAsync(GrupoElemento.Costo22, "Otro"), Throws.TypeOf<NotFoundException>());
        await Assert.ThatAsync(
            () => _service.RenameAsync(GrupoElemento.Costo21, " "), Throws.TypeOf<ValidationException>());
    }

    [Test]
    public async Task ShouldCreateUpdateAndDeleteUnderTheNumberOfEachElement()
    {
        await _service.CreateAsync(
            GrupoElemento.Costo23,
            new ElementoDetalle { Codigo = " R1 ", Nombre = "Reactivo Ficticio", Compacto = "RF", Habilitado = true });

        // El legacy grababa los del elemento 23 con el número 3.
        Assert.That(
            await ScalarAsync<string>("SELECT CONCAT(numero, '|', codigo, '|', sigla, '|', compacto, '|', habilitado, '|', selecto) FROM elementosdetL"),
            Is.EqualTo("23|R1||RF|1|0"));

        var element = await _service.GetAsync(GrupoElemento.Costo23, "R1");
        await _service.UpdateAsync(GrupoElemento.Costo23, element with { Nombre = "Otro", Selecto = true });
        Assert.That((await _service.ListAsync(GrupoElemento.Costo23)).Single().Nombre, Is.EqualTo("Otro"));

        await _service.DeleteAsync(GrupoElemento.Costo23, "R1");
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM elementosdetL"), Is.Zero);
    }

    [Test]
    public async Task ShouldRejectARepeatedCode()
    {
        await _service.CreateAsync(GrupoElemento.Costo21, new ElementoDetalle { Codigo = "A", Nombre = "Uno" });

        await Assert.ThatAsync(
            () => _service.CreateAsync(GrupoElemento.Costo21, new ElementoDetalle { Codigo = "A", Nombre = "Dos" }),
            Throws.TypeOf<ConflictException>());
    }

    [Test]
    public async Task ShouldRequirePermissionAndOnlyAcceptCostElements()
    {
        await Assert.ThatAsync(
            () => _service.ListAsync(GrupoElemento.Medico), Throws.TypeOf<ForbiddenAccessException>());

        SignIn(Permission.Elemento8);
        await Assert.ThatAsync(() => _service.GetElementsAsync(), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => _service.CreateAsync(GrupoElemento.Costo21, new ElementoDetalle { Codigo = "A", Nombre = "Uno" }),
            Throws.TypeOf<ForbiddenAccessException>());
    }

    private void SignIn(params Permission[] permissions)
    {
        var profile = new string('0', 100).ToCharArray();

        foreach (var permission in permissions)
        {
            profile[(int)permission - 1] = '1';
        }

        var user = new Usuario { Codigo = "U1", Nombre = "Usuario Prueba", Perfil = new string(profile) };
        _session.Clear();
        _session.Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }
}
