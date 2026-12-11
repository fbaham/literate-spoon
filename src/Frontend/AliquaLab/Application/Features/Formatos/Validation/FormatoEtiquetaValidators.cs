using AliquaLab.Application.Features.Formatos.Dtos;
using FluentValidation;

namespace AliquaLab.Application.Features.Formatos.Validation;

/// <summary>Los límites son los que caben en la cadena <c>formato</c> y los que acepta la impresora.</summary>
public sealed class ElementoEtiquetaValidator : AbstractValidator<ElementoEtiqueta>
{
    public ElementoEtiquetaValidator()
    {
        RuleFor(x => x.GrosorX).InclusiveBetween(1, 9).WithMessage("El grosor va de 1 a 9.");
        RuleFor(x => x.Largo).InclusiveBetween(1, 99).WithMessage("El largo va de 1 a 99.");

        When(x => x.EsCodigo, () =>
        {
            RuleFor(x => x.Altura).InclusiveBetween(1, 999).WithMessage("La altura va de 1 a 999.");
        }).Otherwise(() =>
        {
            RuleFor(x => x.GrosorY).InclusiveBetween(1, 9).WithMessage("El grosor vertical va de 1 a 9.");
            RuleFor(x => x.Orientacion).Must(v => v is 0 or 1 or 3).WithMessage("La orientación no es válida.");
            RuleFor(x => x.Dato).InclusiveBetween(0, short.MaxValue).WithMessage("El dato elegido no es válido.");
        });
    }
}

/// <summary>La posición no se valida aquí: solo se revisa si cambió.</summary>
public sealed class ElementoComprobanteValidator : AbstractValidator<ElementoComprobante>
{
    public ElementoComprobanteValidator()
    {
        RuleFor(x => x.AjusteX).InclusiveBetween(0, 9).WithMessage("El ajuste horizontal va de 0 a 9.");
        RuleFor(x => x.AjusteY).InclusiveBetween(0, 9).WithMessage("El ajuste vertical va de 0 a 9.");
        RuleFor(x => x.Habilitado)
            .Must((e, v) => v >= 0 && v <= (e.EsDato ? 3 : 1)).WithMessage("La visibilidad no es válida.");
        RuleFor(x => x.Contenido.Length)
            .LessThanOrEqualTo(250).WithMessage("El texto admite hasta 250 caracteres.");
        RuleFor(x => x.Contenido.Length)
            .LessThanOrEqualTo(50).When(x => x.EsDato || x.EsImagen)
            .WithMessage("El rótulo admite hasta 50 caracteres.");
        RuleFor(x => x.Letra.Tamano).InclusiveBetween(0, 99).WithMessage("El tamaño de letra va de 0 a 99.");
        RuleFor(x => x.LetraValor.Tamano).InclusiveBetween(0, 99).WithMessage("El tamaño de letra va de 0 a 99.");
        RuleFor(x => x.Separacion).InclusiveBetween(0, 99).WithMessage("La separación va de 0 a 99.");
        RuleFor(x => x.UbicacionValor)
            .Must(v => v is "" or "H" or "V").WithMessage("La ubicación del valor no es válida.");
        RuleFor(x => x.Lineas).InclusiveBetween(0, 99).WithMessage("Las líneas por columna van de 0 a 99.");
        RuleFor(x => x.Numero).InclusiveBetween(0, short.MaxValue).WithMessage("El dato elegido no es válido.");
        RuleFor(x => x.Ancho).InclusiveBetween(0, 999).WithMessage("El ancho va de 0 a 999.");
        RuleFor(x => x.Grosor)
            .Must(v => v is "" or "0.5" or "1.0" or "1.5" or "2.0").WithMessage("El grosor de la línea no es válido.");
        RuleFor(x => x.Escala).InclusiveBetween(0, 255).WithMessage("El tamaño del logo va de 0 a 255 %.");
    }
}

public sealed class ConfiguracionComprobanteValidator : AbstractValidator<ConfiguracionComprobante>
{
    public ConfiguracionComprobanteValidator()
    {
        RuleFor(x => x.LineasPorPagina).InclusiveBetween(1, 999).WithMessage("Las líneas por página van de 1 a 999.");
        RuleFor(x => x.PosicionSegundaCopia)
            .InclusiveBetween(0, 999).WithMessage("La posición de la segunda copia va de 0 a 999.");
    }
}
