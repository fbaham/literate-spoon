using AliquaLab.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;

namespace AliquaLab.Tests.Infrastructure;

internal sealed class FakeCredentialStore : IProtectedCredentialStore
{
    private readonly Dictionary<string, ProtectedCredential> _credentials = new(StringComparer.OrdinalIgnoreCase);

    public ProtectedCredential? ReadCredential(string name) => _credentials.GetValueOrDefault(name);

    public void SaveCredential(string name, ProtectedCredential credential) => _credentials[name] = credential;

    public void DeleteCredential(string name) => _credentials.Remove(name);
}

internal sealed class RecordingLogger<T> : ILogger<T>
{
    public List<string> Entries { get; } = [];

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull => null;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(
        LogLevel logLevel, EventId eventId, TState state, Exception? exception,
        Func<TState, Exception?, string> formatter) => Entries.Add(formatter(state, exception) + exception);
}
