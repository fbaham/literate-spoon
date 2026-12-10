using FluentValidation;

namespace AliquaLab.Application.Common.Validation;

public static class ValidatorExtensions
{
    public static async Task ValidateRequestAsync<T>(this IValidator<T> validator, T request, CancellationToken cancellationToken = default)
    {
        var result = await validator.ValidateAsync(request, cancellationToken);
        if (!result.IsValid)
        {
            throw new Exceptions.ValidationException(result.Errors);
        }
    }
}
