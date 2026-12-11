namespace AliquaLab.Application.Common.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException()
        : base("No se encontró el registro solicitado.")
    {
    }

    public NotFoundException(string message)
        : base(message)
    {
    }

    public NotFoundException(string name, object key)
        : base($"No se encontró la entidad \"{name}\" con clave ({key}).")
    {
    }
}
