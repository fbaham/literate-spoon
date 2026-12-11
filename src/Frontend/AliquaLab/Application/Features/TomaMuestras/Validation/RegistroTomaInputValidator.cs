using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.TomaMuestras.Dtos;
using FluentValidation;

namespace AliquaLab.Application.Features.TomaMuestras.Validation;

public sealed class RegistroTomaInputValidator : AbstractValidator<RegistroTomaInput>
{
    public RegistroTomaInputValidator(TimeProvider timeProvider, ClinicalCalendar calendar)
    {
        RuleFor(x => x.Unico).GreaterThan(0).WithMessage("Falta la orden.");
        RuleFor(x => x.Tomada)
            .Cascade(CascadeMode.Stop)
            .Must(taken => taken.Year >= 2000).WithMessage("La fecha de la toma no es válida.")
            .Must(taken => DateOnly.FromDateTime(taken) <= calendar.Today(timeProvider))
            .WithMessage("La fecha de la toma no puede ser futura.");
    }
}
