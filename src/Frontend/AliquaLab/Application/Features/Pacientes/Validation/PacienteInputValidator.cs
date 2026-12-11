using AliquaLab.Application.Common.Time;
using AliquaLab.Application.Features.Pacientes.Dtos;
using AliquaLab.Domain.Entities;
using FluentValidation;

namespace AliquaLab.Application.Features.Pacientes.Validation;

/// <summary>
/// Reglas que no dependen del laboratorio. Los largos son los de las columnas de <c>pacientesL</c>. Los mensajes no
/// repiten el valor ingresado.
/// </summary>
public sealed class PacienteInputValidator : AbstractValidator<PacienteInput>
{
    public PacienteInputValidator(TimeProvider timeProvider, ClinicalCalendar calendar)
    {
        RuleFor(p => p.Nombre)
            .NotEmpty().WithMessage("Debe indicar el nombre.")
            .MaximumLength(50).WithMessage("El nombre admite hasta 50 caracteres.");

        RuleFor(p => p.Cedula)
            .MaximumLength(Paciente.LargoDocumento).WithMessage("El documento admite hasta 15 caracteres.");

        RuleFor(p => p.Pasaporte)
            .MaximumLength(Paciente.LargoDocumento).WithMessage("El pasaporte admite hasta 15 caracteres.");

        RuleFor(p => p.Sexo)
            .MaximumLength(10).WithMessage("El sexo admite hasta 10 caracteres.");

        RuleFor(p => p.Edad)
            .MaximumLength(20).WithMessage("La edad admite hasta 20 caracteres.");

        RuleFor(p => p.FechaNacimiento)
            .Must(date => date is null || date <= calendar.Today(timeProvider))
            .WithMessage("La fecha de nacimiento no puede ser posterior a la fecha actual.")
            .Must(date => date is null || date.Value.Year >= 1850)
            .WithMessage("La fecha de nacimiento debe tener el año completo.");

        RuleFor(p => p.Elemento11).MaximumLength(50).WithMessage("El campo adicional admite hasta 50 caracteres.");
        RuleFor(p => p.Elemento12).MaximumLength(50).WithMessage("El campo adicional admite hasta 50 caracteres.");
        RuleFor(p => p.Elemento13).MaximumLength(50).WithMessage("El campo adicional admite hasta 50 caracteres.");
        RuleFor(p => p.Elemento14).MaximumLength(50).WithMessage("El campo adicional admite hasta 50 caracteres.");
        RuleFor(p => p.Elemento15).MaximumLength(100).WithMessage("El campo adicional admite hasta 100 caracteres.");
    }
}
