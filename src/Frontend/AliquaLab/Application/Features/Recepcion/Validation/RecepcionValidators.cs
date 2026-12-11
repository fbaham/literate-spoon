using AliquaLab.Application.Features.Recepcion.Dtos;
using AliquaLab.Domain.ValueObjects;
using FluentValidation;

namespace AliquaLab.Application.Features.Recepcion.Validation;

public sealed class RecepcionInputValidator : AbstractValidator<RecepcionInput>
{
    public RecepcionInputValidator()
    {
        RuleFor(x => x.Tubos).NotEmpty().WithMessage("No hay muestras en proceso.");
        RuleForEach(x => x.Tubos).ChildRules(tube =>
        {
            tube.RuleFor(t => t.Unico).GreaterThan(0).WithMessage("Falta la orden de una muestra.");
            tube.RuleFor(t => t.CodigoBarras).NotEmpty().WithMessage("Falta el código de barras de una muestra.");
            tube.RuleFor(t => t.Condicion)
                .NotEmpty().WithMessage("Falta la condición de una muestra.")
                .MaximumLength(CondicionMuestra.LargoMaximo).WithMessage("La condición admite 50 caracteres.");
        });
        RuleFor(x => x.Tubos)
            .Must(tubes => tubes.Select(t => (t.Unico, t.CodigoBarras?.ToUpperInvariant())).Distinct().Count()
                == tubes.Count)
            .When(x => x.Tubos is { Count: > 0 })
            .WithMessage("Hay una muestra repetida en la lista.");
    }
}

public sealed class CondicionValidator : AbstractValidator<CondicionDto>
{
    public CondicionValidator()
    {
        RuleFor(x => x.Codigo)
            .NotEmpty().WithMessage("El código no puede quedar en blanco.")
            .MaximumLength(5).WithMessage("El código admite 5 caracteres.");
        RuleFor(x => x.Descripcion)
            .NotEmpty().WithMessage("La condición no puede quedar en blanco.")
            .MaximumLength(CondicionMuestra.LargoMaximo).WithMessage("La condición admite 50 caracteres.");
    }
}
