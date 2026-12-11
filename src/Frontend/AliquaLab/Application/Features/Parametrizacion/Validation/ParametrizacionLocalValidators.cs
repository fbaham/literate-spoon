using System.Text.RegularExpressions;
using AliquaLab.Application.Features.Parametrizacion.Dtos;
using FluentValidation;

namespace AliquaLab.Application.Features.Parametrizacion.Validation;

public sealed class NuevaEstacionValidator : AbstractValidator<NuevaEstacion>
{
    public NuevaEstacionValidator()
    {
        RuleFor(x => x.Codigo).NotNull().Matches(@"\A[0-9]{1,5}\z")
            .WithMessage("El número de estación admite de 1 a 5 dígitos.");
        RuleFor(x => x.Nombre).NotEmpty().WithMessage("Indique el nombre del equipo.").MaximumLength(50);
        RuleFor(x => x.Descripcion).NotNull().MaximumLength(50);
    }
}

public sealed class RegistroEstacionValidator : AbstractValidator<RegistroEstacion>
{
    public RegistroEstacionValidator()
    {
        RuleFor(x => x.Descripcion).NotNull().MaximumLength(50).WithMessage("La descripción admite hasta 50 caracteres.");
        RuleFor(x => x.Dedicado).NotNull().MaximumLength(5);
        RuleFor(x => x.Parcial).InclusiveBetween(0, 1);
        RuleFor(x => x.Propio).NotNull().MaximumLength(10);
    }
}

/// <summary>Los mismos puertos que acepta la impresión de etiquetas.</summary>
internal static partial class PortRules
{
    public static bool IsDevice(string port) => port.Length == 0 || (port.Length <= 50 && Device().IsMatch(port));

    public static bool IsDeviceOrQueue(string port) => IsDevice(port) || Queue().IsMatch(port);

    [GeneratedRegex(
        @"\A((?i:COM[1-9][0-9]{0,2}|LPT[1-9]|USB[0-9]*[1-9])|\\\\(?![.?]\\)[^\\/:*?""<>|\x00-\x1F]+\\(?!\.{1,2}\z)[^\\/:*?""<>|\x00-\x1F]+)\z",
        RegexOptions.CultureInvariant)]
    private static partial Regex Device();

    // La cola se reconoce por la R mayúscula; su nombre admite hasta 5 caracteres y puede ir vacío.
    [GeneratedRegex(@"\AR[A-Za-z0-9]{0,5}\z", RegexOptions.CultureInvariant)]
    private static partial Regex Queue();
}

public sealed class PuertoEtiquetasValidator : AbstractValidator<PuertoEtiquetas>
{
    public PuertoEtiquetasValidator()
    {
        RuleFor(x => x.Puerto).Must(p => p is not null && PortRules.IsDeviceOrQueue(p))
            .WithMessage(@"Puerto no válido. Use COM1, LPT1, USB1, \\equipo\impresora o R1 (en red).");
        RuleFor(x => x.Virtual).NotNull().MaximumLength(50);
        RuleFor(x => x.Formato).InclusiveBetween(0, short.MaxValue);
        RuleFor(x => x.Ancho).InclusiveBetween(0, 9999).WithMessage("El margen superior va de 0 a 9999.");
        RuleFor(x => x.Margen).InclusiveBetween(0, 9999).WithMessage("El margen izquierdo va de 0 a 9999.");
    }
}

public sealed class PuertoRecibosValidator : AbstractValidator<PuertoRecibos>
{
    public PuertoRecibosValidator()
    {
        RuleFor(x => x.Puerto).Must(p => p is not null && PortRules.IsDevice(p))
            .WithMessage(@"Puerto no válido. Use COM1, LPT1, USB1 o \\equipo\impresora.");
    }
}

public sealed class ComportamientoEstacionValidator : AbstractValidator<ComportamientoEstacion>
{
    public ComportamientoEstacionValidator()
    {
        RuleFor(x => x.ImpresoraEtiquetas).InclusiveBetween(0, short.MaxValue);
        RuleFor(x => x.SeleccionMultiple).InclusiveBetween(0, short.MaxValue);
        RuleFor(x => x.Recibo).InclusiveBetween(0, short.MaxValue);
        RuleFor(x => x.SiguientePaciente).InclusiveBetween(0, short.MaxValue);
        RuleFor(x => x.Ingreso).InclusiveBetween(0, short.MaxValue);
        RuleFor(x => x.Recepcion).InclusiveBetween(0, short.MaxValue);
        RuleFor(x => x.Historico).InclusiveBetween(0, short.MaxValue);
        RuleFor(x => x.Externo).NotNull().MaximumLength(50)
            .WithMessage("La ruta del medio externo admite hasta 50 caracteres.");
        RuleFor(x => x.Interaccion).NotNull().MaximumLength(50);

        // Las parejas que la pantalla del legacy no permitía marcar juntas.
        When(x => x.Interaccion is not null, () =>
        {
            Exclusive(x => x.Marca(2) && x.Marca(3), "Informes a web: elija Ftp 1 o SW 1.");
            Exclusive(x => x.Marca(4) && x.Marca(5), "Informes a web: elija Ftp 2 o SW 2.");
            Exclusive(x => x.Marca(12) && x.Marca(14), "Incorporar desde web: elija BD 1 o BD 2.");
            Exclusive(
                x => (x.Marca(22) || x.Marca(23)) && (x.Marca(24) || x.Marca(25)),
                "Enlace con sucursales: elija el destino 1 o el 2.");
        });
    }

    private void Exclusive(Func<ComportamientoEstacion, bool> conflict, string message)
    {
        RuleFor(x => x.Interaccion).Must((x, _) => !conflict(x)).WithMessage(message);
    }
}
