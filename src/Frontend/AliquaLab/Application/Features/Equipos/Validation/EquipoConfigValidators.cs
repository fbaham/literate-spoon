using AliquaLab.Application.Features.Equipos.Dtos;
using FluentValidation;

namespace AliquaLab.Application.Features.Equipos.Validation;

/// <summary>Los largos son los de las columnas de <c>instanciasdefL</c> e <c>instanciasdetL</c>.</summary>
public sealed class InstanciaEquipoValidator : AbstractValidator<InstanciaEquipo>
{
    public InstanciaEquipoValidator()
    {
        RuleFor(x => x.Instancia).InclusiveBetween(InstanciaEquipo.Primera, InstanciaEquipo.Ultima)
            .WithMessage("Elija una instancia entre la segunda y la décimo sexta.");
        RuleFor(x => x.Analizador).NotEmpty().WithMessage("Elija el analizador.")
            .MaximumLength(25).WithMessage("El nombre del analizador admite 25 caracteres.");
        RuleFor(x => x.Numero).InclusiveBetween(1, 99).WithMessage("El número de equipo va de 1 a 99.");
        RuleFor(x => x.DigitosOrden).InclusiveBetween(1, 20).WithMessage("Los dígitos de la orden van de 1 a 20.");
        RuleFor(x => x.Registro).IsInEnum().WithMessage("El tipo de registro no es válido.");
        RuleFor(x => x.Carga).IsInEnum().WithMessage("El modo de carga no es válido.");
        RuleFor(x => x.InicioId).Must(IsNumber).WithMessage("El inicio de la identificación debe ser numérico.");
        RuleFor(x => x.DigitosId).Must(IsNumber).WithMessage("Los dígitos de la identificación deben ser numéricos.");
        // La columna posicion admite 10 caracteres, incluido el separador.
        RuleFor(x => x).Must(x => x.InicioId.Length + x.DigitosId.Length <= 9)
            .OverridePropertyName("Posicion")
            .WithMessage("El inicio y los dígitos de identificación son demasiado largos.");
        RuleFor(x => x.Control1).Must(IsControl).WithMessage("El control de nivel 1 admite hasta 10 dígitos.");
        RuleFor(x => x.Control2).Must(IsControl).WithMessage("El control de nivel 2 admite hasta 10 dígitos.");
        RuleFor(x => x.Control3).Must(IsControl).WithMessage("El control de nivel 3 admite hasta 10 dígitos.");
        RuleFor(x => x.Conexion).SetValidator(new ConexionEquipoValidator());
        RuleForEach(x => x.Parametros).SetValidator(new ParametroEquipoValidator());
        RuleFor(x => x.Parametros).Must(lines => lines.Select(l => l.Linea).Distinct().Count() == lines.Count)
            .WithMessage("Hay números de línea repetidos en los parámetros.");
    }

    private static bool IsNumber(string value)
    {
        return value.All(char.IsAsciiDigit);
    }

    private static bool IsControl(string value)
    {
        return value.Length <= 10 && IsNumber(value);
    }
}

public sealed class ConexionEquipoValidator : AbstractValidator<ConexionEquipo>
{
    public ConexionEquipoValidator()
    {
        RuleFor(x => x.Tipo).IsInEnum().NotEqual(TipoConexion.SinDefinir).WithMessage("Elija el tipo de conexión.");
        RuleFor(x => x.Direccion).MaximumLength(50).WithMessage("La dirección o ruta admite 50 caracteres.");

        When(x => x.Tipo == TipoConexion.Serie, () =>
        {
            RuleFor(x => x.Puerto).InclusiveBetween(1, 256).WithMessage("El puerto serie va de 1 a 256.");
            RuleFor(x => x.Velocidad).InclusiveBetween(110, 921600).WithMessage("La velocidad no es válida.");
            RuleFor(x => x.Paridad).IsInEnum().WithMessage("La paridad no es válida.");
            RuleFor(x => x.BitsDatos).InclusiveBetween(5, 8).WithMessage("Los bits de datos van de 5 a 8.");
            RuleFor(x => x.BitsParada).InclusiveBetween(1, 2).WithMessage("Los bits de parada son 1 o 2.");
        });

        When(x => x.Tipo == TipoConexion.Tcp, () =>
        {
            RuleFor(x => x.Puerto).InclusiveBetween(1, 65535).WithMessage("El puerto TCP va de 1 a 65535.");
        });
    }
}

public sealed class ParametroEquipoValidator : AbstractValidator<ParametroEquipo>
{
    public ParametroEquipoValidator()
    {
        RuleFor(x => x.Linea).InclusiveBetween(1, short.MaxValue).WithMessage("El número de línea no es válido.");
        RuleFor(x => x.Posicion).GreaterThanOrEqualTo(0).WithMessage("La posición no puede ser negativa.");
        RuleFor(x => x.Caracteres).InclusiveBetween(0, short.MaxValue)
            .WithMessage("La cantidad de dígitos no es válida.");
        RuleFor(x => x.Parametro).MaximumLength(25).WithMessage("El ítem admite 25 caracteres.");
        RuleFor(x => x.Examen).MaximumLength(15).WithMessage("El código de examen admite 15 caracteres.");
        RuleFor(x => x.IdTecnica).MaximumLength(15).WithMessage("La técnica admite 15 caracteres.");
        RuleFor(x => x.Salida).MaximumLength(15).WithMessage("La salida admite 15 caracteres.");
        RuleFor(x => x.Llegada).MaximumLength(15).WithMessage("La llegada admite 15 caracteres.");
        RuleFor(x => x.Formato).MaximumLength(15).WithMessage("El formato admite 15 caracteres.");
        RuleFor(x => x.Muestra).MaximumLength(15).WithMessage("La muestra admite 15 caracteres.");
        RuleFor(x => x.Categoria).MaximumLength(5).WithMessage("El identificador de tubo admite 5 caracteres.");
        RuleFor(x => x.Subcategoria).MaximumLength(5).WithMessage("La subcategoría admite 5 caracteres.");
        RuleFor(x => x.Pertenencia).MaximumLength(150).WithMessage("La pertenencia admite 150 caracteres.");
    }
}

public sealed class AnalizadorValidator : AbstractValidator<Analizador>
{
    public AnalizadorValidator()
    {
        // 25 y no 50: es lo que cabe en instanciasdefL.analizador.
        RuleFor(x => x.Nombre).NotEmpty().WithMessage("El nombre no puede quedar en blanco.")
            .MaximumLength(25).WithMessage("El nombre admite 25 caracteres.");
        RuleFor(x => x.Sigla).MaximumLength(5).WithMessage("La sigla admite 5 caracteres.");
    }
}

public sealed class EquivalenciaValidator : AbstractValidator<Equivalencia>
{
    public EquivalenciaValidator()
    {
        RuleFor(x => x.Codigo).NotEmpty().WithMessage("El código no puede quedar en blanco.")
            .MaximumLength(5).WithMessage("El código admite 5 caracteres.");
        RuleFor(x => x.Linea).InclusiveBetween(0, short.MaxValue).WithMessage("El número de línea no es válido.");
        RuleFor(x => x.Recepcion).MaximumLength(50).WithMessage("La recepción admite 50 caracteres.");
        RuleFor(x => x.Interpretacion).MaximumLength(50).WithMessage("La interpretación admite 50 caracteres.");
    }
}
