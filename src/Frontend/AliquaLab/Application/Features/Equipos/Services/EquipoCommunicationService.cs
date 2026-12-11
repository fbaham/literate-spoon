using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Equipos.Dtos;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Application.Features.Equipos.Services;

/// <summary>
/// Recepción en segundo plano. Cada trozo se guarda en la cola persistente apenas llega y luego se graba en la base,
/// reintentando mientras falle. La recepción es pasiva (no responde ni confirma nada al equipo) y solo comienza cuando
/// el usuario la inicia. Los datos nunca se escriben en la bitácora técnica.
/// </summary>
public sealed partial class EquipoCommunicationService : IEquipoCommunicationService, IDisposable, IAsyncDisposable
{
    /// <summary>Caracteres de la columna <c>registro</c>.</summary>
    public const int RowLength = 250;

    private static readonly TimeSpan RetryInterval = TimeSpan.FromSeconds(15);

    private readonly IEquipoCommunicationData _data;
    private readonly IEquipoConfigData _config;
    private readonly IEquipoInbox _inbox;
    private readonly IEquipoChannelProvider _channels;
    private readonly IAuthorizationService _authorization;
    private readonly ICurrentSession _session;
    private readonly ClinicalCalendar _calendar;
    private readonly TimeProvider _time;
    private readonly ILogger<EquipoCommunicationService> _logger;

    private readonly Lock _sync = new();
    private readonly Dictionary<int, Reception> _receptions = [];
    private readonly SemaphoreSlim _opening = new(1, 1);
    private readonly SemaphoreSlim _flushing = new(1, 1);
    private readonly SemaphoreSlim _signal = new(0);
    private readonly CancellationTokenSource _stopping = new();
    // Si la cola en disco falla, lo recibido espera en memoria.
    private readonly List<TramaPendiente> _unsaved = [];
    private Task? _worker;
    private int _lastSequence;
    private DateOnly _sequenceDay;
    private volatile string _queueError = string.Empty;
    private bool _disposed;

    public EquipoCommunicationService(
        IEquipoCommunicationData data,
        IEquipoConfigData config,
        IEquipoInbox inbox,
        IEquipoChannelProvider channels,
        IAuthorizationService authorization,
        ICurrentSession session,
        ClinicalCalendar calendar,
        TimeProvider time,
        ILogger<EquipoCommunicationService> logger)
    {
        _data = data;
        _config = config;
        _inbox = inbox;
        _channels = channels;
        _authorization = authorization;
        _session = session;
        _calendar = calendar;
        _time = time;
        _logger = logger;
    }

    public event EventHandler? Changed;

    public int PendingCount
    {
        get
        {
            lock (_sync)
            {
                return _inbox.Count + _unsaved.Count;
            }
        }
    }

    public string QueueError => _queueError;

    public async Task<IReadOnlyList<InstanciaResumen>> GetInstancesAsync(CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return await _config.GetInstancesAsync(cancellationToken);
    }

    public EstadoRecepcion GetState(int instance)
    {
        lock (_sync)
        {
            return _receptions.TryGetValue(instance, out var reception)
                ? new EstadoRecepcion(reception.Active, reception.Detail, reception.LastReceived)
                : new EstadoRecepcion(false, "Detenida.", null);
        }
    }

    public async Task StartAsync(int instance, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        ObjectDisposedException.ThrowIf(_disposed, this);

        await _opening.WaitAsync(cancellationToken);

        try
        {
            if (GetState(instance).Activa)
            {
                throw new ConflictException("La instancia ya está recibiendo.");
            }

            var definition = await _config.FindInstanceAsync(instance, cancellationToken)
                ?? throw new NotFoundException($"La instancia {InstanciaEquipo.NombreDe(instance)} ya no existe.");

            await CloseAsync(instance);

            IDeviceChannel channel;

            try
            {
                channel = _channels.Create(definition.Conexion);
            }
            catch (Exception ex) when (ex is NotSupportedException or ArgumentException)
            {
                throw new ValidationException(
                    [new ValidationError("Conexion", "La conexión configurada para este equipo no permite recibir.")]);
            }

            var reception = new Reception(channel) { Active = true, Detail = "Recibiendo." };
            channel.DataReceived += (_, e) => Receive(instance, reception, e.Data);
            channel.Disconnected += (_, _) => OnDisconnected(reception);

            lock (_sync)
            {
                _receptions[instance] = reception;
            }

            try
            {
                await channel.OpenAsync(cancellationToken);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                _logger.LogWarning("No se pudo abrir la conexión de la instancia {Instance} ({Error}).",
                    instance, ex.GetType().Name);
                await CloseAsync(instance);
                throw new ConflictException("No se pudo abrir la conexión del equipo. Revise el puerto o la dirección.");
            }

            _worker ??= Task.Run(() => RetryLoopAsync(_stopping.Token), CancellationToken.None);
            _signal.Release();
            _logger.LogInformation("Recepción de la instancia {Instance} iniciada por {User}.",
                instance, _session.Current?.User.Codigo);
        }
        finally
        {
            _opening.Release();
        }

        OnChanged();
    }

    public async Task StopAsync(int instance, CancellationToken cancellationToken = default)
    {
        EnsureAccess();
        await _opening.WaitAsync(cancellationToken);

        try
        {
            await CloseAsync(instance);
        }
        finally
        {
            _opening.Release();
        }

        _logger.LogInformation("Recepción de la instancia {Instance} detenida.", instance);
        OnChanged();
    }

    public async Task FlushAsync(CancellationToken cancellationToken = default)
    {
        await _flushing.WaitAsync(cancellationToken);
        var saved = 0;

        try
        {
            SaveUnsaved();
            List<TramaPendiente> pending;

            lock (_sync)
            {
                pending = [.. _inbox.GetPending(), .. _unsaved];
            }

            var error = string.Empty;

            foreach (var frame in pending)
            {
                try
                {
                    await _data.AppendLogAsync(frame, cancellationToken);
                }
                catch (NotFoundException ex)
                {
                    // Falta la tabla de ese mes: no impide grabar las de otros.
                    error = ex.Message;
                    continue;
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // Sin la excepción completa: el mensaje del motor puede incluir datos.
                    _logger.LogWarning("No se pudo grabar el registro de equipos ({Error}); se reintentará.",
                        ex.GetType().Name);
                    error = "No se pudo grabar en la base de datos; se reintentará.";
                    break;
                }

                lock (_sync)
                {
                    if (!_unsaved.Remove(frame))
                    {
                        _inbox.Remove(frame.Id);
                    }
                }

                saved++;
            }

            var changed = saved > 0 || error != _queueError;
            _queueError = error;

            if (changed)
            {
                OnChanged();
            }
        }
        finally
        {
            _flushing.Release();
        }
    }

    public async Task<IReadOnlyList<EntradaRegistro>> GetLogAsync(
        int instance, DateOnly date, CancellationToken cancellationToken = default)
    {
        EnsureAccess();

        return await _data.GetLogAsync(instance, date, cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        await _stopping.CancelAsync();

        foreach (var instance in ActiveInstances())
        {
            await CloseAsync(instance);
        }

        if (_worker is not null)
        {
            await _worker;
        }

        SaveUnsaved();
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _stopping.Cancel();

        foreach (var instance in ActiveInstances())
        {
            Reception? reception;

            lock (_sync)
            {
                _receptions.Remove(instance, out reception);
            }

            reception?.Channel.Dispose();
        }

        // No se espera al trabajador: lo pendiente ya está en la cola y se graba la próxima vez.
        SaveUnsaved();
    }

    private List<int> ActiveInstances()
    {
        lock (_sync)
        {
            return [.. _receptions.Keys];
        }
    }

    private async Task CloseAsync(int instance)
    {
        Reception? reception;

        lock (_sync)
        {
            _receptions.Remove(instance, out reception);
        }

        if (reception is not null)
        {
            await reception.Channel.CloseAsync();
            await reception.Channel.DisposeAsync();
        }
    }

    /// <summary>Corre en el hilo del canal: lo primero es dejar el dato en la cola.</summary>
    private void Receive(int instance, Reception reception, string data)
    {
        if (data.Length == 0)
        {
            return;
        }

        lock (_sync)
        {
            var now = _calendar.ToClinicalTime(_time.GetUtcNow());
            var frame = new TramaPendiente
            {
                Id = Guid.NewGuid(),
                Instancia = instance,
                Recibida = now.DateTime,
                Secuencia = NextSequence(now.DateTime, (data.Length + RowLength - 1) / RowLength),
                Datos = data,
            };
            reception.LastReceived = now;
            _unsaved.Add(frame);
            SaveUnsaved();
        }

        _signal.Release();
        OnChanged();
    }

    private void OnDisconnected(Reception reception)
    {
        // Un servidor sigue escuchando aunque un equipo se desconecte.
        if (reception.Channel.IsOpen)
        {
            return;
        }

        lock (_sync)
        {
            reception.Active = false;
            reception.Detail = "Se cortó la conexión con el equipo; inicie la recepción nuevamente.";
        }

        OnChanged();
    }

    /// <summary>Creciente dentro del día y basada en la hora, para que no se repita al reiniciar.</summary>
    private int NextSequence(DateTime now, int rows)
    {
        var day = DateOnly.FromDateTime(now);
        var byTime = (int)now.TimeOfDay.TotalMilliseconds * 20;
        var first = day == _sequenceDay ? Math.Max(byTime, _lastSequence + 1) : byTime;
        _sequenceDay = day;
        _lastSequence = first + rows - 1;
        return first;
    }

    private void SaveUnsaved()
    {
        lock (_sync)
        {
            while (_unsaved.Count > 0)
            {
                try
                {
                    _inbox.Add(_unsaved[0]);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                    or System.Security.Cryptography.CryptographicException)
                {
                    _logger.LogError("No se pudo guardar en la cola de equipos ({Error}).", ex.GetType().Name);
                    return;
                }

                _unsaved.RemoveAt(0);
            }
        }
    }

    private async Task RetryLoopAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await _signal.WaitAsync(RetryInterval, cancellationToken);

                if (PendingCount > 0)
                {
                    await FlushAsync(cancellationToken);

                    // Con la base caída, cada trama nueva no debe provocar un reintento inmediato.
                    if (_queueError.Length > 0)
                    {
                        await Task.Delay(RetryInterval, _time, cancellationToken);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception ex)
            {
                _logger.LogError("Falló el reintento de la cola de equipos ({Error}).", ex.GetType().Name);
            }
        }
    }

    private void OnChanged() => Changed?.Invoke(this, EventArgs.Empty);

    private void EnsureAccess() => _authorization.EnsureCanAccess(Modulo.ComunicacionEquipos);

    private sealed class Reception(IDeviceChannel channel)
    {
        public IDeviceChannel Channel { get; } = channel;

        public bool Active { get; set; }

        public string Detail { get; set; } = string.Empty;

        public DateTimeOffset? LastReceived { get; set; }
    }
}
