namespace AliquaLab.Application.Common.Exceptions;

/// <summary>Conflicto de estado o de concurrencia (equivale a IntegrationConflictException de la API).</summary>
public class ConflictException : Exception
{
    public ConflictException()
        : base("La operación entra en conflicto con el estado actual.")
    {
    }

    public ConflictException(string message)
        : base(message)
    {
    }

    public ConflictException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
