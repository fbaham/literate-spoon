using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Equipos.Dtos;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Application.Features.Equipos.Services;

/// <summary>
/// Reglas de <c>Menu81_ConexionEquipos</c> y <c>Ventana_Equipos</c>: el módulo es para administradores; crear
/// instancias y administrar analizadores es solo de soporte. El intercambio de definiciones con el servidor web no se
/// migra.
/// </summary>
public sealed class EquipoConfigService : IEquipoConfigService
{
    private readonly IEquipoConfigData _data;
    private readonly ISerialPortCatalog _ports;
    private readonly IAuthorizationService _authorization;
    private readonly ICurrentSession _session;
    private readonly IValidator<InstanciaEquipo> _instanceValidator;
    private readonly IValidator<Analizador> _analyzerValidator;
    private readonly IValidator<Equivalencia> _equivalenceValidator;
    private readonly ILogger<EquipoConfigService> _logger;

    public EquipoConfigService(
        IEquipoConfigData data,
        ISerialPortCatalog ports,
        IAuthorizationService authorization,
        ICurrentSession session,
        IValidator<InstanciaEquipo> instanceValidator,
        IValidator<Analizador> analyzerValidator,
        IValidator<Equivalencia> equivalenceValidator,
        ILogger<EquipoConfigService> logger)
    {
        _data = data;
        _ports = ports;
        _authorization = authorization;
        _session = session;
        _instanceValidator = instanceValidator;
        _analyzerValidator = analyzerValidator;
        _equivalenceValidator = equivalenceValidator;
        _logger = logger;
    }

    public bool CanManageEquipment => _session.Current?.User.EsSoporte == true;

    private string? UserCode => _session.Current?.User.Codigo;

    public async Task<IReadOnlyList<InstanciaResumen>> GetInstancesAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return await _data.GetInstancesAsync(cancellationToken);
    }

    public async Task<InstanciaEquipo> GetInstanceAsync(int instance, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return await _data.FindInstanceAsync(instance, cancellationToken)
            ?? throw new NotFoundException($"La instancia {InstanciaEquipo.NombreDe(instance)} ya no existe.");
    }

    public async Task SaveInstanceAsync(
        InstanciaEquipo value, int? original, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (original is null)
        {
            EnsureSupport();
        }

        await _instanceValidator.ValidateRequestAsync(value, cancellationToken);
        await _data.SaveInstanceAsync(value, original, cancellationToken);
        _logger.LogInformation("Instancia de equipo {Instance} grabada por {User}.", value.Instancia, UserCode);
    }

    public async Task DeleteInstanceAsync(int instance, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (!await _data.DeleteInstanceAsync(instance, cancellationToken))
        {
            throw new NotFoundException($"La instancia {InstanciaEquipo.NombreDe(instance)} ya no existe.");
        }

        _logger.LogInformation("Instancia de equipo {Instance} eliminada por {User}.", instance, UserCode);
    }

    public async Task<IReadOnlyList<ExamenComunicable>> GetExamsAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return await _data.GetExamsAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Analizador>> GetAnalyzersAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return await _data.GetAnalyzersAsync(cancellationToken);
    }

    public async Task SaveAnalyzerAsync(
        Analizador value, string? originalName, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        EnsureSupport();

        var analyzer = new Analizador(value.Nombre.Trim(), value.Sigla.Trim());
        await _analyzerValidator.ValidateRequestAsync(analyzer, cancellationToken);
        await _data.SaveAnalyzerAsync(analyzer, originalName, cancellationToken);
        _logger.LogInformation("Analizador {Analyzer} grabado por {User}.", analyzer.Nombre, UserCode);
    }

    public async Task DeleteAnalyzerAsync(string name, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        EnsureSupport();

        if (!await _data.DeleteAnalyzerAsync(name, cancellationToken))
        {
            throw new NotFoundException("El analizador ya no existe.");
        }

        _logger.LogInformation("Analizador {Analyzer} eliminado por {User}.", name, UserCode);
    }

    public async Task<IReadOnlyList<Equivalencia>> GetEquivalencesAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return await _data.GetEquivalencesAsync(cancellationToken);
    }

    public async Task<int> SaveEquivalenceAsync(Equivalencia value, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _equivalenceValidator.ValidateRequestAsync(value, cancellationToken);
        var line = await _data.SaveEquivalenceAsync(value, cancellationToken);
        _logger.LogInformation("Equivalencia {Code}/{Line} grabada por {User}.", value.Codigo, line, UserCode);

        return line;
    }

    public async Task DeleteEquivalenceAsync(string code, int line, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        if (!await _data.DeleteEquivalenceAsync(code, line, cancellationToken))
        {
            throw new NotFoundException("La equivalencia ya no existe.");
        }

        _logger.LogInformation("Equivalencia {Code}/{Line} eliminada por {User}.", code, line, UserCode);
    }

    public IReadOnlyList<string> GetSerialPorts()
    {
        EnsureAccess();

        return _ports.GetPortNames();
    }

    private void EnsureAccess()
    {
        _authorization.EnsureCanAccess(Modulo.ConexionEquipos);
    }

    private void EnsureSupport()
    {
        if (!CanManageEquipment)
        {
            throw new ForbiddenAccessException("Solo soporte puede crear equipos.");
        }
    }
}
