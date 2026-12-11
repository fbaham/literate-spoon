using System.Globalization;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Usuarios.Dtos;
using FluentValidation;

namespace AliquaLab.Application.Features.Usuarios.Validation;

/// <summary>Largos de las columnas de <c>usuariosL</c> y reglas de <c>Menu66_Usuarios</c>.</summary>
public sealed class UsuarioInputValidator : AbstractValidator<UsuarioInput>
{
    public const int MaxPasswordLength = 10;
    public const int MaxSignatureBytes = 2 * 1024 * 1024;

    /// <summary>Cargos que admite <c>usuariosL.funcion</c>.</summary>
    public static readonly IReadOnlyList<string> Funciones = ["", "A", "TM", "QF", "E", "DT", "CT", "S"];

    public UsuarioInputValidator()
    {
        RuleFor(x => x.Codigo)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("Falta el código.")
            .MaximumLength(5).WithMessage("El código admite hasta 5 caracteres.");
        RuleFor(x => x.Nombre)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("Falta el nombre.")
            .MaximumLength(50).WithMessage("El nombre admite hasta 50 caracteres.");

        // Los mensajes nunca incluyen el valor escrito.
        RuleFor(x => x.Clave)
            .MaximumLength(MaxPasswordLength).WithMessage("La clave admite hasta 10 caracteres.")
            .Must(v => v.Length == 0 || !string.IsNullOrWhiteSpace(v)).WithMessage("La clave no puede ser solo espacios.")
            .Must(v => !v.Any(char.IsControl)).WithMessage("La clave tiene caracteres no válidos.");
        RuleFor(x => x.ClaveCorreo).MaximumLength(25).WithMessage("La clave de correo admite hasta 25 caracteres.");

        RuleFor(x => x.Correo).MaximumLength(50).WithMessage("El correo admite hasta 50 caracteres.");
        RuleFor(x => x.Identificacion1).MaximumLength(50).WithMessage("La identificación 1 admite hasta 50 caracteres.");
        RuleFor(x => x.Identificacion2).MaximumLength(50).WithMessage("La identificación 2 admite hasta 50 caracteres.");
        RuleFor(x => x.Identificacion3).MaximumLength(50).WithMessage("La identificación 3 admite hasta 50 caracteres.");

        RuleFor(x => x.Funcion).Must(v => Funciones.Contains(v)).WithMessage("La función no es válida.");
        RuleFor(x => x.TamanoFirma)
            .Must(v => v.Length == 0
                || (int.TryParse(v, NumberStyles.None, CultureInfo.InvariantCulture, out var size) && size is > 0 and <= 100))
            .WithMessage("El tamaño de la firma debe estar entre 1 y 100.");
        RuleFor(x => x.FormatoSeleccion).IsInEnum().WithMessage("El formato de selección no es válido.");
        RuleFor(x => x.ModoIngreso).IsInEnum().WithMessage("El modo de ingreso no es válido.");
        RuleFor(x => x.IngresoPredeterminado)
            .Must(v => v is null || StartupModules.Contains(v.Value))
            .WithMessage("El ingreso predeterminado no es válido.");
        RuleForEach(x => x.Permisos).IsInEnum().WithMessage("El perfil tiene un atributo no válido.");

        RuleFor(x => x.NuevaFirma)
            .Must(v => v is null || v.Length <= MaxSignatureBytes).WithMessage("La imagen de la firma supera los 2 MB.")
            .Must(v => v is null || IsImage(v)).WithMessage("La firma debe ser una imagen JPG, PNG, GIF, BMP o TIFF.");
    }

    /// <summary>Módulos que se pueden abrir al ingresar, además del menú principal.</summary>
    public static IReadOnlyList<Modulo> StartupModules { get; } =
    [
        Modulo.Atencion,
        Modulo.Citaciones,
        Modulo.TomaMuestras,
        Modulo.RecepcionMuestras,
        Modulo.EstadisticaGeneral,
        Modulo.EstadisticaEspecifica,
        Modulo.EstadisticaValorizada,
        Modulo.ControlCalidad,
    ];

    private static bool IsImage(byte[] content)
    {
        ReadOnlySpan<byte> data = content;

        return data.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF])
            || data.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47])
            || data.StartsWith("GIF8"u8)
            || data.StartsWith("BM"u8)
            || data.StartsWith((ReadOnlySpan<byte>)[0x49, 0x49, 0x2A, 0x00])
            || data.StartsWith((ReadOnlySpan<byte>)[0x4D, 0x4D, 0x00, 0x2A]);
    }
}
