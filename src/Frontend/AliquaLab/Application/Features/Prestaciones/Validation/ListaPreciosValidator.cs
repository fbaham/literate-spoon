using AliquaLab.Domain.Entities;
using FluentValidation;

namespace AliquaLab.Application.Features.Prestaciones.Validation;

/// <summary>Límites de <c>listasL</c>. Que la lista base exista lo revisa el servicio.</summary>
public sealed class ListaPreciosValidator : AbstractValidator<ListaPrecios>
{
    public ListaPreciosValidator()
    {
        RuleFor(l => l.Numero)
            .InclusiveBetween(1, short.MaxValue).WithMessage("El número de lista debe estar entre 1 y 32767.");

        RuleFor(l => l.Nombre)
            .NotEmpty().WithMessage("El nombre de la lista no puede quedar en blanco.")
            .MaximumLength(50).WithMessage("El nombre admite hasta 50 caracteres.");

        RuleFor(l => l.Dependencia)
            .InclusiveBetween(0, short.MaxValue).WithMessage("La lista base no es válida.")
            .NotEqual(l => l.Numero).WithMessage("Una lista no puede depender de sí misma.");

        RuleFor(l => l.Primario)
            .MaximumLength(10).WithMessage("El primer porcentaje admite hasta 10 caracteres.")
            .Must(IsEmptyOrPercentage).WithMessage("El primer porcentaje no es un número válido.");

        RuleFor(l => l.Secundario)
            .MaximumLength(5).WithMessage("El segundo porcentaje admite hasta 5 caracteres.")
            .Must(IsEmptyOrPercentage).WithMessage("El segundo porcentaje no es un número válido.");

        RuleFor(l => l.Primario)
            .NotEmpty().When(l => l.Dependencia > 0)
            .WithMessage("Indique el porcentaje que se aplica sobre la lista base.");
    }

    private static bool IsEmptyOrPercentage(string text)
    {
        return text.Length == 0 || ListaPrecios.TryParsePorcentaje(text, out _);
    }
}
