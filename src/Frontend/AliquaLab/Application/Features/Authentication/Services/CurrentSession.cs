using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Authentication.Dtos;

namespace AliquaLab.Application.Features.Authentication.Services;

/// <summary>Estado en memoria de la sesión. Singleton: la aplicación de escritorio tiene un solo usuario a la vez.</summary>
public sealed class CurrentSession : ICurrentSession
{
    private volatile SessionInfo? _current;

    public SessionInfo? Current => _current;

    public void Start(SessionInfo session)
    {
        _current = session;
    }

    public void Clear()
    {
        _current = null;
    }
}
