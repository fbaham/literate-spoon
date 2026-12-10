namespace AliquaLab.Application.Common.Exceptions;

public class ForbiddenAccessException : Exception
{
    public ForbiddenAccessException()
        : base("No tiene permiso para realizar esta acción.")
    {
    }

    public ForbiddenAccessException(string message)
        : base(message)
    {
    }
}
