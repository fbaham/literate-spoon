using System.Globalization;
using AliquaLab.Application.Features.Parametrizacion.Dtos;
using FluentValidation;

namespace AliquaLab.Application.Features.Parametrizacion.Validation;

public sealed class NumeracionOrdenesValidator : AbstractValidator<NumeracionOrdenes>
{
    private static readonly string[] Orders =
    [
        "diario", "semanal", "mensual", "anual", "unico",
        "gdiario", "gsemanal", "gmensual", "ganual", "gunico",
    ];

    public NumeracionOrdenesValidator()
    {
        RuleFor(x => x.Numeracion).Must(v => v is "sistema" or "manual").WithMessage("Indique el tipo de numeración.");
        RuleFor(x => x.Orden).Must(v => Orders.Contains(v)).WithMessage("Indique el período de numeración.");
        RuleFor(x => x.Inicial).NotNull().MaximumLength(10)
            .Matches("^[0-9]*$").WithMessage("El número inicial solo admite dígitos.");
        RuleFor(x => x.Bloqueo).IsInEnum().WithMessage("Tipo de bloqueo desconocido.");
    }
}

public sealed class OpcionesSistemaValidator : AbstractValidator<OpcionesSistema>
{
    private const int MarksLength = 25;

    public OpcionesSistemaValidator()
    {
        RuleFor(x => x.Generico).NotEmpty().WithMessage("Ref. de Prestación no puede quedar en blanco.").MaximumLength(15);
        RuleFor(x => x.Prestacion).NotEmpty().WithMessage("Def. de Prestación no puede quedar en blanco.").MaximumLength(15);
        RuleFor(x => x.DocPago).NotEmpty().WithMessage("Documento de Pago no puede quedar en blanco.").MaximumLength(15);
        RuleFor(x => x.DocIngreso).NotEmpty().WithMessage("Documento de Ingreso no puede quedar en blanco.").MaximumLength(15);
        RuleFor(x => x.Confirmado).NotNull().MaximumLength(50);
        RuleFor(x => x.Exclusiones).NotNull().MaximumLength(50);

        RuleFor(x => x.Digito).IsInEnum();
        RuleFor(x => x.Valor).IsInEnum();
        RuleFor(x => (int)x.Revision).InclusiveBetween(0, 3).OverridePropertyName(nameof(OpcionesSistema.Revision));
        RuleFor(x => (int)x.Iniciales).InclusiveBetween(0, 7).OverridePropertyName(nameof(OpcionesSistema.Iniciales));
        RuleFor(x => x.Alternativo).IsInEnum();
        RuleFor(x => x.Redundantes).IsInEnum();
        RuleFor(x => (int)x.Acumulativo).InclusiveBetween(0, 3).OverridePropertyName(nameof(OpcionesSistema.Acumulativo));
        RuleFor(x => (int)x.Posiciones).InclusiveBetween(0, 3).OverridePropertyName(nameof(OpcionesSistema.Posiciones));
        RuleFor(x => x.Contenido).IsInEnum();
        RuleFor(x => (int)x.Central).InclusiveBetween(0, 3).OverridePropertyName(nameof(OpcionesSistema.Central));
        RuleFor(x => x.Subcarpetas).IsInEnum();
        RuleFor(x => x.Incorporacion).IsInEnum();
        RuleFor(x => x.Vih).InclusiveBetween(0, 6);
        RuleFor(x => x.Pendientes).IsInEnum();

        RuleFor(x => x).Custom((options, context) =>
        {
            string?[] marks =
            [
                options.MarcaSeparador, options.MarcaPosicion, options.MarcaAlteradoInferior,
                options.MarcaAlteradoSuperior, options.MarcaCriticoInferior, options.MarcaCriticoSuperior,
            ];

            if (marks.Any(mark => mark is null || mark.Contains('|')))
            {
                context.AddFailure("Marcas", "Las marcas no pueden contener el carácter '|'.");
            }
            else if (string.Join('|', marks).Length > MarksLength)
            {
                context.AddFailure("Marcas", "Las marcas son demasiado largas.");
            }
        });
    }
}

public sealed class ConexionWebValidator : AbstractValidator<ConexionWeb>
{
    private static readonly int[] Integrations = [0, 1, 2, 3, 4, 5, 6, 7, 8, 11, 14];

    public ConexionWebValidator()
    {
        RuleFor(x => x.IdWeb).NotNull().MaximumLength(5);
        RuleFor(x => x.IdRed).InclusiveBetween(0, short.MaxValue);
        RuleFor(x => x.Id).NotNull().MaximumLength(1);
        RuleFor(x => x.Integracion).Must(v => Integrations.Contains(v)).WithMessage("Integración desconocida.");
        RuleFor(x => x.Multiple).InclusiveBetween(0, 3);
        RuleFor(x => x.Destino).InclusiveBetween(0, short.MaxValue);
    }
}

public sealed class ConfiguracionRemotaValidator : AbstractValidator<ConfiguracionRemotaInput>
{
    private const int FrequencyCount = 4;

    public ConfiguracionRemotaValidator()
    {
        RuleFor(x => x.Accesos)
            .NotNull()
            .Must(list => list.Select(a => (a.Tipo, a.Destino)).Distinct().Count() == list.Count)
            .WithMessage("Hay un acceso remoto repetido.");
        RuleForEach(x => x.Accesos).ChildRules(access =>
        {
            access.RuleFor(a => a.Tipo).IsInEnum();
            access.RuleFor(a => a.Destino).IsInEnum();
            access.RuleFor(a => a.Servidor).Must(IsSegment).WithMessage("El servidor no puede contener ';'.");
            access.RuleFor(a => a.Nombre).Must(IsSegment).WithMessage("El nombre no puede contener ';'.");
            access.RuleFor(a => a.Usuario).Must(IsSegment).WithMessage("El usuario no puede contener ';'.");
        });
        RuleFor(x => x.Frecuencias)
            .Must(list => list is { Count: FrequencyCount } && list.All(IsFrequency))
            .WithMessage("Cada frecuencia debe quedar vacía, en minutos (1 a 99999) o como hora HH:mm.");
    }

    private static bool IsSegment(string? value) => value is not null && !value.Contains(';');

    private static bool IsFrequency(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value is not null;
        }

        return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var minutes)
            ? minutes is > 0 and <= 99999
            : TimeOnly.TryParseExact(value, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
    }
}

public sealed class ConfiguracionEstacionValidator : AbstractValidator<ConfiguracionEstacion>
{
    public ConfiguracionEstacionValidator()
    {
        RuleFor(x => x.Dedicado).NotNull().MaximumLength(5);
        RuleFor(x => x.Puerto).NotNull().MaximumLength(50);
        RuleFor(x => x.ImpresoraEtiquetas).InclusiveBetween(0, short.MaxValue);
        RuleFor(x => x.Formato).InclusiveBetween(0, short.MaxValue);
        RuleFor(x => x.Ancho).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Margen).InclusiveBetween(short.MinValue, short.MaxValue);
        RuleFor(x => x.Separacion).InclusiveBetween(0, short.MaxValue);
        RuleFor(x => x.IngresoUnico).InclusiveBetween(0, short.MaxValue);
        RuleFor(x => x.Ingreso).InclusiveBetween(0, short.MaxValue);
    }
}
