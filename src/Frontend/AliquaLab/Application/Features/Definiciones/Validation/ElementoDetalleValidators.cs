using AliquaLab.Domain.Entities;
using FluentValidation;

namespace AliquaLab.Application.Features.Definiciones.Validation;

public sealed record ElementoDetalleRequest(GrupoElemento Grupo, ElementoDetalle Elemento);

/// <summary>Largos de <c>elementosdetL</c> y límites de <c>Menu62</c> y <c>Menu63</c>.</summary>
public sealed class ElementoDetalleValidator : AbstractValidator<ElementoDetalleRequest>
{
    public const int MaxCodeLength = 5;

    /// <summary>El valor de una categoría se antepone o agrega al código de barras.</summary>
    public const int MaxCategoryCodeLength = 2;

    public const int MaxNameLength = 100;
    public const int MaxCompactLength = 50;
    public const int MaxSiglaLength = 5;
    public const int MaxAssociated = 50;
    public const int MaxLabels = 99;
    public const int MinDigits = 6;
    public const int MaxDigits = 10;

    public ElementoDetalleValidator()
    {
        RuleFor(x => x.Elemento.Codigo)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("Falta el código.")
            .Must(v => v.Trim().Length <= MaxCodeLength).WithMessage("El código admite hasta 5 caracteres.");
        RuleFor(x => x.Elemento.Nombre)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("Falta el nombre.")
            .MaximumLength(MaxNameLength).WithMessage("El nombre admite hasta 100 caracteres.");
        RuleFor(x => x.Elemento.Compacto)
            .MaximumLength(MaxCompactLength).WithMessage("La identificación admite hasta 50 caracteres.");
        RuleFor(x => x.Elemento.Sigla)
            .MaximumLength(MaxSiglaLength).WithMessage("La sigla admite hasta 5 caracteres.");
        RuleFor(x => x.Elemento.Formato).InclusiveBetween(0, (int)short.MaxValue).WithMessage("El formato no es válido.");

        RuleFor(x => x.Elemento.Asociados)
            .Must(v => v.Count <= MaxAssociated).WithMessage("Se pueden asociar hasta 50 registros.")
            .Must(v => v.All(code => !string.IsNullOrWhiteSpace(code) && code.Length <= 15))
            .WithMessage("Hay un código asociado no válido.");

        When(x => x.Grupo == GrupoElemento.Categoria, () =>
        {
            RuleFor(x => x.Elemento.Rotulacion.Etiquetas)
                .InclusiveBetween(0, MaxLabels).WithMessage("Las etiquetas deben estar entre 0 y 99.");
            RuleFor(x => x.Elemento.Rotulacion.Digitos)
                .InclusiveBetween(MinDigits, MaxDigits).WithMessage("Los dígitos deben estar entre 6 y 10.");
            RuleFor(x => x.Elemento.Rotulacion.Tamano).IsInEnum().WithMessage("El tamaño no es válido.");
            RuleFor(x => x.Elemento.Rotulacion.Posicion).IsInEnum().WithMessage("La posición no es válida.");
            RuleFor(x => x.Elemento.Rotulacion.Codificacion).IsInEnum().WithMessage("La codificación no es válida.");
            RuleFor(x => x.Elemento.Rotulacion.Especifico).IsInEnum().WithMessage("El contenido específico no es válido.");
            RuleFor(x => x.Elemento.Rotulacion.Tipo).IsInEnum().WithMessage("El tipo no es válido.");
        });
    }
}

/// <summary>Largos de <c>elementosdefL</c>.</summary>
public sealed class DefinicionAdicionalValidator : AbstractValidator<DefinicionAdicional>
{
    public DefinicionAdicionalValidator()
    {
        RuleFor(x => x.Nombre)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("El nombre no puede quedar en blanco.")
            .MaximumLength(50).WithMessage("El nombre admite hasta 50 caracteres.");
        RuleFor(x => x.Plural).MaximumLength(50).WithMessage("El plural admite hasta 50 caracteres.");
        RuleFor(x => x.Asociacion).IsInEnum().WithMessage("La asociación no es válida.");
    }
}
