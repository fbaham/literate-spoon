using AliquaLab.Application.Features.Soporte.Dtos;
using FluentValidation;

namespace AliquaLab.Application.Features.Soporte.Validation;

public sealed class ConexionPropuestaValidator : AbstractValidator<ConexionPropuesta>
{
    public ConexionPropuestaValidator()
    {
        RuleFor(x => x.Servidor).NotNull().Must(s => !string.IsNullOrWhiteSpace(s))
            .WithMessage("Indique el servidor.")
            .MaximumLength(128).WithMessage("El servidor admite hasta 128 caracteres.")
            .Must(NoSeparators).WithMessage("El servidor no admite punto y coma ni comillas.");
        RuleFor(x => x.BaseDatos).NotNull().Must(s => !string.IsNullOrWhiteSpace(s))
            .WithMessage("Indique la base de datos.")
            .MaximumLength(128).WithMessage("La base de datos admite hasta 128 caracteres.")
            .Must(NoSeparators).WithMessage("La base de datos no admite punto y coma ni comillas.");
        RuleFor(x => x.Usuario).NotNull().MaximumLength(128).WithMessage("El usuario admite hasta 128 caracteres.");
        RuleFor(x => x.Clave).NotNull().MaximumLength(128).WithMessage("La clave admite hasta 128 caracteres.");
        RuleFor(x => x.Usuario).Must(s => !string.IsNullOrWhiteSpace(s))
            .When(x => !x.SeguridadIntegrada).WithMessage("Indique el usuario.");
        RuleFor(x => x.Clave).NotEmpty()
            .When(x => !x.SeguridadIntegrada).WithMessage("Indique la clave.");
    }

    // Impide agregar opciones a la cadena de conexión (p. ej. otro servidor) por medio de un valor.
    private static bool NoSeparators(string? value) =>
        value is null || value.AsSpan().IndexOfAny(";'\"=\0") < 0;
}
