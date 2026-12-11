using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Validation;
using AliquaLab.Application.Features.Formatos.Dtos;
using FluentValidation;
using ValidationException = AliquaLab.Application.Common.Exceptions.ValidationException;

namespace AliquaLab.Application.Features.Formatos.Services;

/// <summary>Regla común de planillas y listados: qué elementos cambiaron y si se pueden grabar.</summary>
internal static class CambiosHoja
{
    public static async Task<IReadOnlyList<ElementoHoja>> GetModifiedAsync(
        IFormatoHojaData data, IValidator<ElementoHoja> validator, HojaImpresa sheet,
        IReadOnlyList<ElementoHoja> elements, CancellationToken cancellationToken)
    {
        var stored = (await data.GetElementsAsync(sheet, cancellationToken)).ToDictionary(e => e.Elemento);
        var modified = new List<ElementoHoja>();

        foreach (var element in elements)
        {
            if (!stored.TryGetValue(element.Elemento, out var current))
            {
                throw new NotFoundException($"El elemento {element.Elemento} ya no existe en el formato.");
            }

            if (element == current)
            {
                continue;
            }

            // La identidad del elemento sale de la base, no de lo que envía la pantalla.
            var value = element with { Tipo = current.Tipo, Nombre = current.Nombre };
            await validator.ValidateRequestAsync(value, cancellationToken);

            // Los elementos sin ubicar traen una posición fuera de su zona; solo se revisa al moverlos.
            if (value.PosicionX != current.PosicionX || value.PosicionY != current.PosicionY)
            {
                EnsureInZone(sheet, value);
            }

            modified.Add(value);
        }

        return modified;
    }

    private static void EnsureInZone(HojaImpresa sheet, ElementoHoja element)
    {
        var zone = ZonaHoja.De(sheet, element.Elemento);

        if (element.PosicionX < zone.ColumnaMinima || element.PosicionX > zone.ColumnaMaxima
            || element.PosicionY < zone.FilaMinima || element.PosicionY > zone.FilaMaxima)
        {
            throw new ValidationException([new ValidationError(
                "posicion",
                $"Elemento {element.Elemento}: la columna va de {zone.ColumnaMinima} a {zone.ColumnaMaxima} y la fila "
                + $"de {zone.FilaMinima} a {zone.FilaMaxima}.")]);
        }
    }
}
