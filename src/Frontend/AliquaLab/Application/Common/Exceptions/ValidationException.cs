using FluentValidation.Results;

namespace AliquaLab.Application.Common.Exceptions;

public class ValidationException : Exception
{
    public ValidationException()
        : base("Se produjeron uno o más errores de validación.")
    {
        Errors = [];
    }

    public ValidationException(IEnumerable<ValidationError> errors)
        : this()
    {
        Errors = errors.ToList();
    }

    public ValidationException(IEnumerable<ValidationFailure> failures)
        : this(failures.Select(f => new ValidationError(f.PropertyName, f.ErrorMessage)))
    {
    }

    public IReadOnlyList<ValidationError> Errors { get; }

    /// <summary>Errores agrupados por campo: campo -> mensajes.</summary>
    public IDictionary<string, string[]> ToDictionary()
    {
        return Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.Message).ToArray());
    }
}

public sealed record ValidationError(string PropertyName, string Message);
