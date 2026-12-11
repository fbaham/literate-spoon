using AliquaLab.Application.Features.Authentication.Dtos;
using FluentValidation;

namespace AliquaLab.Application.Features.Authentication.Validation;

/// <summary>Los largos máximos son los de las columnas de <c>usuariosL</c> e <c>ingresosL</c>.</summary>
public sealed class SignInRequestValidator : AbstractValidator<SignInRequest>
{
    public SignInRequestValidator()
    {
        RuleFor(r => r.UserName)
            .NotEmpty().WithMessage("Debe indicar el usuario.")
            .MaximumLength(50).WithMessage("El usuario admite hasta 50 caracteres.");

        // Solo se rechaza la clave vacía: los espacios cuentan como caracteres.
        RuleFor(r => r.Password)
            .Must(p => !string.IsNullOrEmpty(p)).WithMessage("Debe indicar la clave.")
            .MaximumLength(10).WithMessage("La clave admite hasta 10 caracteres.");

        RuleFor(r => r.Station)
            .NotEmpty().WithMessage("Debe indicar la estación.")
            .MaximumLength(5).WithMessage("La estación admite hasta 5 caracteres.");
    }
}
