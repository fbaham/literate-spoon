using AliquaLab.Application.Features.Formatos.Dtos;
using FluentValidation;

namespace AliquaLab.Application.Features.Formatos.Validation;

/// <summary>La posición no se valida aquí: depende de la hoja y solo se revisa si cambió.</summary>
public sealed class ElementoHojaValidator : AbstractValidator<ElementoHoja>
{
    public ElementoHojaValidator()
    {
        RuleFor(x => x.AjusteX).InclusiveBetween(0, 9).WithMessage("El ajuste horizontal va de 0 a 9.");
        RuleFor(x => x.AjusteY).InclusiveBetween(0, 9).WithMessage("El ajuste vertical va de 0 a 9.");
        RuleFor(x => x.Habilitado)
            .Must((e, v) => v >= 0 && v <= (e.EsDato ? 3 : 1)).WithMessage("La visibilidad no es válida.");
        RuleFor(x => x.Contenido.Length)
            .LessThanOrEqualTo(250).WithMessage("El texto admite hasta 250 caracteres.");
        RuleFor(x => x.Contenido.Length)
            .LessThanOrEqualTo(50).When(x => x.EsDato).WithMessage("El rótulo admite hasta 50 caracteres.");
        RuleFor(x => x.Letra.Tamano).InclusiveBetween(0, 99).WithMessage("El tamaño de letra va de 0 a 99.");
        RuleFor(x => x.LetraValor.Tamano).InclusiveBetween(0, 99).WithMessage("El tamaño de letra va de 0 a 99.");
        RuleFor(x => x.Separacion).InclusiveBetween(0, 99).WithMessage("La separación va de 0 a 99.");
        RuleFor(x => x.UbicacionValor)
            .Must(v => v is "" or "H" or "V").WithMessage("La ubicación del valor no es válida.");
        RuleFor(x => x.TipoLinea).MaximumLength(8).WithMessage("El tipo de línea no es válido.");
        RuleFor(x => x.Ancho).InclusiveBetween(0, 999).WithMessage("El ancho va de 0 a 999.");
        RuleFor(x => x.Alto).InclusiveBetween(0, 999).WithMessage("El alto va de 0 a 999.");
        RuleFor(x => x.Numero).InclusiveBetween(0, short.MaxValue).WithMessage("El dato elegido no es válido.");
    }
}

public sealed class ConfiguracionPlanillaValidator : AbstractValidator<ConfiguracionPlanilla>
{
    public ConfiguracionPlanillaValidator()
    {
        // La columna admite 10 caracteres.
        RuleFor(x => x.LineasPorPagina).InclusiveBetween(1, 999).WithMessage("Las líneas por página van de 1 a 999.");
        RuleFor(x => x.SeparacionOrdenes)
            .InclusiveBetween(0, 9).WithMessage("La separación entre órdenes va de 0 a 9.");
    }
}

public sealed class ConfiguracionListadoValidator : AbstractValidator<ConfiguracionListado>
{
    public ConfiguracionListadoValidator()
    {
        RuleFor(x => x.LineasPorPagina).InclusiveBetween(1, 999).WithMessage("Las líneas por página van de 1 a 999.");
        RuleFor(x => x.SeparacionPacientes)
            .InclusiveBetween(0, 9).WithMessage("La separación entre pacientes va de 0 a 9.");
        RuleFor(x => x.AltoLinea).InclusiveBetween(1, 99).WithMessage("El alto de línea va de 1 a 99.");
        RuleFor(x => x.Titulo)
            .MaximumLength(50).WithMessage("El título admite hasta 50 caracteres.")
            .Must(t => !t.Contains('|')).WithMessage("El título no puede contener el carácter |.");
    }
}
