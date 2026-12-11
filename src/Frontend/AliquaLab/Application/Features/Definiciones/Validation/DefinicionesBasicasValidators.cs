using AliquaLab.Domain.Entities;
using FluentValidation;

namespace AliquaLab.Application.Features.Definiciones.Validation;

/// <summary>Largos de <c>elementos1L</c> y límites de <c>Menu61</c>.</summary>
public sealed class CentroValidator : AbstractValidator<Centro>
{
    public const int MaxCodeLength = 5;
    public const int MaxExams = 50;
    private const int MaxNumber = 99_999_999;

    public CentroValidator()
    {
        RuleFor(x => x.Codigo)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("Falta el código.")
            .Must(v => v.Trim().Length <= MaxCodeLength).WithMessage("El código admite hasta 5 caracteres.");
        RuleFor(x => x.Nombre)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("Falta el nombre.")
            .MaximumLength(50).WithMessage("El nombre admite hasta 50 caracteres.");
        RuleFor(x => x.Compacto).MaximumLength(25).WithMessage("La identificación admite hasta 25 caracteres.");

        RuleFor(x => x.CorrelativoBase)
            .InclusiveBetween(0, MaxNumber).WithMessage("El correlativo base debe estar entre 0 y 99999999.");
        RuleFor(x => x.Rango).InclusiveBetween(0, MaxNumber).WithMessage("El rango debe estar entre 0 y 99999999.");
        RuleFor(x => x.Salto).InclusiveBetween(0, MaxNumber).WithMessage("El salto debe estar entre 0 y 99999999.");
        RuleFor(x => x.Formato).InclusiveBetween(0, (int)short.MaxValue).WithMessage("El formato no es válido.");
        RuleFor(x => x.FormatoWeb).InclusiveBetween(0, (int)short.MaxValue).WithMessage("El formato web no es válido.");

        RuleFor(x => x.PendientesCopia1).IsInEnum().WithMessage("El modo de la copia 1 web no es válido.");
        RuleFor(x => x.PendientesCopia2).IsInEnum().WithMessage("El modo de la copia 2 web no es válido.");
        RuleFor(x => x.Alcance).IsInEnum().WithMessage("El alcance no es válido.");

        RuleFor(x => x.Examenes)
            .Must(v => v.Count <= MaxExams).WithMessage("Se pueden asociar hasta 50 prestaciones.")
            .Must(v => v.All(code => !string.IsNullOrWhiteSpace(code) && code.Length <= 15))
            .WithMessage("Hay un código de prestación no válido.");
    }
}

/// <summary>Largos de <c>elementosdefL</c>.</summary>
public sealed class DefinicionElementoValidator : AbstractValidator<DefinicionElemento>
{
    public DefinicionElementoValidator()
    {
        RuleFor(x => x.Nombre)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("El nombre no puede quedar en blanco.")
            .MaximumLength(50).WithMessage("El nombre admite hasta 50 caracteres.");
        RuleFor(x => x.Plural).MaximumLength(50).WithMessage("El plural admite hasta 50 caracteres.");
        RuleFor(x => x.Asociados).IsInEnum().WithMessage("El uso de las prestaciones asociadas no es válido.");
    }
}

/// <summary>Largos de <c>agrupacionesL</c>.</summary>
public sealed class AgrupacionCentrosValidator : AbstractValidator<AgrupacionCentros>
{
    /// <summary><c>contenido</c> tiene 150 caracteres y cada centro ocupa 5.</summary>
    public const int MaxCentros = 30;

    public AgrupacionCentrosValidator()
    {
        RuleFor(x => x.Nombre)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("El nombre no puede quedar en blanco.")
            .MaximumLength(50).WithMessage("El nombre admite hasta 50 caracteres.");
        RuleFor(x => x.Cupos).MaximumLength(3).WithMessage("Los cupos admiten hasta 3 caracteres.");
        RuleFor(x => x.Ubicacion).MaximumLength(15).WithMessage("La ubicación admite hasta 15 caracteres.");
        RuleFor(x => x.Centros)
            .Must(v => v.Count <= MaxCentros).WithMessage("Una agrupación admite hasta 30 centros.")
            .Must(v => v.All(code => !string.IsNullOrWhiteSpace(code) && code.Length <= CentroValidator.MaxCodeLength))
            .WithMessage("Hay un código de centro no válido.");
    }
}
