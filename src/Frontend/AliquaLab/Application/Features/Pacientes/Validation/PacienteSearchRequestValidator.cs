using AliquaLab.Application.Features.Pacientes.Dtos;
using FluentValidation;

namespace AliquaLab.Application.Features.Pacientes.Validation;

/// <summary>
/// La tabla tiene más de un millón de filas: se exige un criterio y que el nombre sea lo bastante específico.
/// </summary>
public sealed class PacienteSearchRequestValidator : AbstractValidator<PacienteSearchRequest>
{
    public const int MaxPageSize = 200;
    private const int MinNameCharacters = 3;
    private const int MinKnownDigits = 4;

    public PacienteSearchRequestValidator()
    {
        RuleFor(r => r)
            .Must(r => !string.IsNullOrWhiteSpace(r.Documento)
                || !string.IsNullOrWhiteSpace(r.Nombre)
                || !string.IsNullOrWhiteSpace(r.Pasaporte))
            .OverridePropertyName("Criterios")
            .WithMessage("Indique el RUT, el nombre o el pasaporte.");

        RuleFor(r => r.Nombre)
            .Must(name => string.IsNullOrWhiteSpace(name) || name.Count(c => !char.IsWhiteSpace(c)) >= MinNameCharacters)
            .WithMessage("Escriba al menos 3 letras del nombre.")
            .MaximumLength(50).WithMessage("El nombre admite hasta 50 caracteres.");

        RuleFor(r => r.Documento)
            .MaximumLength(15).WithMessage("El documento admite hasta 15 caracteres.")
            .Must(d => d is null || !d.Contains('?') || d.Count(char.IsAsciiDigit) >= MinKnownDigits)
            .WithMessage("Para buscar con '?' indique al menos 4 dígitos.");

        RuleFor(r => r.Pasaporte)
            .MaximumLength(15).WithMessage("El pasaporte admite hasta 15 caracteres.");

        RuleFor(r => r.PageNumber)
            .InclusiveBetween(1, 100_000).WithMessage("El número de página no es válido.");

        RuleFor(r => r.PageSize)
            .InclusiveBetween(1, MaxPageSize).WithMessage("El tamaño de página debe estar entre 1 y 200.");
    }
}
