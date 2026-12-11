using System.Globalization;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Authentication.Dtos;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Application.Features.Authentication.Services;

/// <summary>
/// Reemplaza el ingreso de <c>Menu00_Base</c>. No porta las vías de acceso alternativas del legacy (claves derivadas
/// de la fecha, clave maestra ni ingreso automático sin clave): solo vale la clave guardada del usuario.
/// </summary>
public sealed class AuthenticationService : IAuthenticationService
{
    public const string InvalidCredentialsMessage = "Usuario o clave no válidos.";

    /// <summary>Formato de <c>ingresosL.fechahora</c>.</summary>
    private const string TimestampFormat = "yyMMddHHmm";

    /// <summary>Nivel de las cuentas de soporte, que en el legacy no usan la clave guardada.</summary>
    private const int SupportLevel = 2;

    /// <summary>Con menos caracteres, el legacy no aceptaba la clave guardada de un administrador.</summary>
    private const int AdministratorMinimumPasswordLength = 4;

    private static readonly string Version =
        typeof(AuthenticationService).Assembly.GetName().Version?.ToString(3) ?? string.Empty;

    private readonly IAuthenticationData _data;
    private readonly IPasswordHasher _passwordHasher;
    private readonly CurrentSession _session;
    private readonly IValidator<SignInRequest> _validator;
    private readonly TimeProvider _timeProvider;
    private readonly ClinicalCalendar _calendar;
    private readonly ILogger<AuthenticationService> _logger;

    public AuthenticationService(
        IAuthenticationData data,
        IPasswordHasher passwordHasher,
        CurrentSession session,
        IValidator<SignInRequest> validator,
        TimeProvider timeProvider,
        ClinicalCalendar calendar,
        ILogger<AuthenticationService> logger)
    {
        _data = data;
        _passwordHasher = passwordHasher;
        _session = session;
        _validator = validator;
        _timeProvider = timeProvider;
        _calendar = calendar;
        _logger = logger;
    }

    public async Task<SessionInfo> SignInAsync(SignInRequest request, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateRequestAsync(request, cancellationToken);

        if (_session.Current is not null)
        {
            throw new ConflictException("Ya hay una sesión iniciada.");
        }

        var credentials = await _data.FindUserByNameAsync(request.UserName, cancellationToken);
        var stored = credentials?.StoredPassword ?? string.Empty;
        var passwordMatches = _passwordHasher.Verify(request.Password, stored);

        if (credentials is null
            || !passwordMatches
            || !credentials.User.Habilitado
            || credentials.User.NivelAdministrador >= SupportLevel
            || (credentials.User.EsAdmin && stored.Length < AdministratorMinimumPasswordLength))
        {
            // Sin el nombre escrito: es frecuente que alguien teclee la clave en el campo del usuario.
            _logger.LogWarning("Intento de ingreso rechazado en la estación {Station}.", request.Station);
            throw new ForbiddenAccessException(InvalidCredentialsMessage);
        }

        var now = Now();
        var number = await _data.RegisterSignInAsync(
            now.ToString(TimestampFormat, CultureInfo.InvariantCulture),
            request.Station,
            credentials.User.Codigo,
            Version,
            cancellationToken);

        var session = new SessionInfo(credentials.User, request.Station, number, now);
        _session.Start(session);
        _logger.LogInformation(
            "Sesión {Session} iniciada por {UserCode} en la estación {Station}.",
            number, credentials.User.Codigo, request.Station);

        return session;
    }

    public async Task SignOutAsync(CancellationToken cancellationToken = default)
    {
        if (_session.Current is not { } session)
        {
            return;
        }

        await _data.CloseSessionAsync(session.Station, session.Number, cancellationToken);
        _session.Clear();
        _logger.LogInformation("Sesión {Session} cerrada en la estación {Station}.", session.Number, session.Station);
    }

    public Task<bool> IsClosureRequestedAsync(CancellationToken cancellationToken = default)
    {
        return _session.Current is { } session
            ? _data.IsClosureRequestedAsync(session.Station, session.Number, cancellationToken)
            : Task.FromResult(false);
    }

    public async Task<TimeSpan> GetTimeSinceLastSignInAsync(
        string station, string userName, CancellationToken cancellationToken = default)
    {
        // Como el legacy: si el nombre no existe, se busca el ingreso con el texto recibido como código.
        var userCode = await _data.FindUserCodeAsync(userName, cancellationToken) ?? userName;
        var timestamp = await _data.FindLastSignInAsync(station, userCode, cancellationToken);

        if (!DateTime.TryParseExact(
                timestamp, TimestampFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var signedInAt))
        {
            return TimeSpan.Zero;
        }

        // Ambas horas son de reloj clínico y sin segundos.
        var now = Now().DateTime;
        var elapsed = now.AddTicks(-(now.Ticks % TimeSpan.TicksPerMinute)) - signedInAt;

        return elapsed > TimeSpan.Zero ? elapsed : TimeSpan.Zero;
    }

    private DateTimeOffset Now()
    {
        return _calendar.ToClinicalTime(_timeProvider.GetUtcNow());
    }
}
