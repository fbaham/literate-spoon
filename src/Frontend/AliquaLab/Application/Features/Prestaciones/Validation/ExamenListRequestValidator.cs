using AliquaLab.Application.Features.Prestaciones.Dtos;
using AliquaLab.Domain.Entities;
using FluentValidation;

namespace AliquaLab.Application.Features.Prestaciones.Validation;

public sealed class ExamenListRequestValidator : AbstractValidator<ExamenListRequest>
{
    public const int MaxPageSize = 500;

    public ExamenListRequestValidator()
    {
        RuleFor(r => r.Tipo)
            .Must(type => type is null || (Enum.IsDefined(type.Value) && type != TipoExamen.Desconocido))
            .WithMessage("El tipo de examen no es válido.");

        RuleFor(r => r.PageNumber)
            .InclusiveBetween(1, 100_000).WithMessage("El número de página no es válido.");

        RuleFor(r => r.PageSize)
            .InclusiveBetween(1, MaxPageSize).WithMessage("El tamaño de página debe estar entre 1 y 500.");
    }
}
