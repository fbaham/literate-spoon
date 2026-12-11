using AliquaLab.Domain.Entities;
using FluentValidation;

namespace AliquaLab.Application.Features.Definiciones.Validation;

/// <summary>Largos de <c>elementosdefL</c>.</summary>
public sealed class DefinicionComplementariaValidator : AbstractValidator<DefinicionComplementaria>
{
    public DefinicionComplementariaValidator()
    {
        RuleFor(x => x.Nombre)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("El nombre no puede quedar en blanco.")
            .MaximumLength(50).WithMessage("El nombre admite hasta 50 caracteres.");
        RuleFor(x => x.Plural).MaximumLength(50).WithMessage("El plural admite hasta 50 caracteres.");
        RuleFor(x => x.ExamenObligatorio).MaximumLength(15).WithMessage("El código del examen no es válido.");
    }
}
