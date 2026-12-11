using System.Linq.Expressions;
using AliquaLab.Application.Features.Formatos.Dtos;
using FluentValidation;

namespace AliquaLab.Application.Features.Formatos.Validation;

public sealed class ElementoInformeValidator : AbstractValidator<ElementoInforme>
{
    public ElementoInformeValidator()
    {
        RuleFor(x => x.PosicionX)
            .Must((e, x) => x >= 1 && x <= SeccionInforme.Grilla(e.Seccion).Columnas)
            .WithMessage(e => $"Elemento {e.Elemento}: la columna va de 1 a {SeccionInforme.Grilla(e.Seccion).Columnas}.");
        RuleFor(x => x.PosicionY)
            .Must((e, y) => y >= 1 && y <= SeccionInforme.Grilla(e.Seccion).Filas)
            .WithMessage(e => $"Elemento {e.Elemento}: la fila va de 1 a {SeccionInforme.Grilla(e.Seccion).Filas}.");
        RuleFor(x => x.AjusteX).InclusiveBetween(-20, 20).WithMessage("El ajuste horizontal va de -20 a 20.");
        RuleFor(x => x.AjusteY).InclusiveBetween(-20, 20).WithMessage("El ajuste vertical va de -20 a 20.");
        RuleFor(x => x.Habilitado).InclusiveBetween(0, 3).WithMessage("La visibilidad no es válida.");
        RuleFor(x => x.Contenido).MaximumLength(250).WithMessage("El texto admite hasta 250 caracteres.");
        RuleFor(x => x.Ubicacion).MaximumLength(50);
        RuleFor(x => x.Letra.Tamano).InclusiveBetween(0, 99).WithMessage("El tamaño de letra va de 0 a 99.");
        RuleFor(x => x.LetraValor.Tamano).InclusiveBetween(0, 99).WithMessage("El tamaño de letra va de 0 a 99.");
        RuleFor(x => x.Separacion).InclusiveBetween(0, 99).WithMessage("La separación va de 0 a 99.");
        RuleFor(x => x.MaxCaracteres).InclusiveBetween(0, 99).WithMessage("El máximo de caracteres va de 0 a 99.");
        RuleFor(x => x.Ancho).InclusiveBetween(0, 999).WithMessage("El ancho va de 0 a 999.");
        RuleFor(x => x.Alto).InclusiveBetween(0, 999).WithMessage("El alto va de 0 a 999.");
        RuleFor(x => x.Escala).InclusiveBetween(0, 100).WithMessage("El tamaño de la imagen va de 0 a 100 %.");
        RuleFor(x => x.Numero).InclusiveBetween(0, short.MaxValue);
    }
}

public sealed class DistribucionInformeValidator : AbstractValidator<DistribucionInforme>
{
    public DistribucionInformeValidator()
    {
        Position(x => x.PosicionEncabezado, "La posición del encabezado");
        Position(x => x.PosicionCuerpo, "La posición del cuerpo");
        Position(x => x.PosicionPie, "La posición del pie de página");
        Position(x => x.PosicionLineaMembrete, "La posición de la línea del membrete");
        Position(x => x.PosicionLineaEncabezado, "La posición de la línea del encabezado");
        Position(x => x.PosicionLineaPie, "La posición de la línea del pie");
        Position(x => x.PosicionLineaFirma, "La posición de la línea de firma");
        Position(x => x.AnchoLineaFirma, "El ancho de la línea de firma");
        RuleFor(x => x.SeparacionLineas).InclusiveBetween(0, 9).WithMessage("La separación entre líneas va de 0 a 9.");
        RuleFor(x => x.MaximoLineas).InclusiveBetween(0, 99).WithMessage("El máximo de líneas va de 0 a 99.");
        RuleFor(x => x.SeparacionExamenes)
            .InclusiveBetween(-9, 90).WithMessage("La separación entre exámenes va de -9 a 90.");
    }

    private void Position(Expression<Func<DistribucionInforme, int>> property, string name)
    {
        RuleFor(property).InclusiveBetween(0, 999).WithMessage($"{name} va de 0 a 999.");
    }
}
