using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Features.Cotizaciones.Dtos;
using FluentValidation;

namespace AliquaLab.Application.Features.Cotizaciones.Validation;

public sealed class CotizacionCalculoRequestValidator : AbstractValidator<CotizacionCalculoRequest>
{
    public CotizacionCalculoRequestValidator()
    {
        RuleFor(r => r.Examenes)
            .NotEmpty().WithMessage("Agregue al menos un examen.")
            .Must(e => e.Count <= PresupuestoRegistro.MaxLineas)
            .WithMessage($"Un presupuesto admite hasta {PresupuestoRegistro.MaxLineas} líneas.")
            .Must(e => e.Distinct(StringComparer.OrdinalIgnoreCase).Count() == e.Count)
            .WithMessage("Hay un examen repetido.");
        RuleForEach(r => r.Examenes)
            .NotEmpty().WithMessage("Hay un examen sin código.")
            .MaximumLength(15).WithMessage("Hay un código de examen demasiado largo.");
        RuleFor(r => r.Lista).GreaterThan(0).WithMessage("La lista de precios no es válida.");
        RuleFor(r => r.Condiciones)
            .Must(c => c.Select(v => v.Elemento).Distinct().Count() == c.Count)
            .WithMessage("Hay una condición repetida.");
        RuleForEach(r => r.Condiciones)
            .Must(c => PresupuestoRegistro.Elementos.Contains(c.Elemento) && c.Codigo is { Length: > 0 and <= 5 })
            .WithMessage("Hay una condición que no es válida.");
    }
}

public sealed class CotizacionInputValidator : AbstractValidator<CotizacionInput>
{
    public const int MaxObservation = 100;

    public CotizacionInputValidator(IValidator<CotizacionCalculoRequest> detail)
    {
        RuleFor(c => c.IdPaciente).NotEmpty().WithMessage("Elija el paciente.");
        RuleFor(c => c.Observacion)
            .MaximumLength(MaxObservation)
            .WithMessage($"La observación admite hasta {MaxObservation} caracteres.");
        RuleFor(c => c.Detalle).SetValidator(detail);
    }
}
