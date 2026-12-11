using AliquaLab.Domain.ValueObjects;

namespace AliquaLab.Domain.Entities;

/// <summary>
/// Paciente (<c>pacientesL</c>). La identidad es <see cref="Id"/>; <see cref="Cedula"/> es el documento y no debe
/// repetirse entre pacientes. Las fechas se guardan como el texto del legacy (<c>dd.MM.aaaa</c>).
/// </summary>
public sealed class Paciente
{
    /// <summary>Largo de las columnas <c>cedula</c> y <c>pasaporte</c>.</summary>
    public const int LargoDocumento = 15;

    private const string SufijoPasaporte = "-P";

    /// <summary>Número correlativo guardado como texto (<c>id</c>). Vacío en un paciente que aún no se graba.</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>RUT <c>NN.NNN.NNN-D</c>, pasaporte terminado en <c>-P</c> o vacío.</summary>
    public string Cedula { get; init; } = string.Empty;

    public string Pasaporte { get; init; } = string.Empty;

    public string Nombre { get; init; } = string.Empty;

    public string Sexo { get; init; } = string.Empty;

    /// <summary>Texto guardado en <c>fnacimiento</c>; puede no ser una fecha válida en datos antiguos.</summary>
    public string FechaNacimiento { get; init; } = string.Empty;

    /// <summary>Edad descrita al momento de grabar (<c>edad</c>).</summary>
    public string Edad { get; init; } = string.Empty;

    /// <summary>Código del grupo etario (<c>getario</c>).</summary>
    public string GrupoEtario { get; init; } = string.Empty;

    /// <summary>Campo definido por cada laboratorio (<c>elemento11</c>).</summary>
    public string Elemento11 { get; init; } = string.Empty;

    public string Elemento12 { get; init; } = string.Empty;

    public string Elemento13 { get; init; } = string.Empty;

    public string Elemento14 { get; init; } = string.Empty;

    public string Elemento15 { get; init; } = string.Empty;

    /// <summary>Fecha de alta (<c>fingreso</c>).</summary>
    public string FechaIngreso { get; init; } = string.Empty;

    /// <summary>
    /// Deja un documento como lo guarda Neolab. Un texto terminado en 'P' es un pasaporte y queda terminado en
    /// <c>-P</c>. Si no, con <paramref name="validarRut"/> debe ser un RUT con dígito verificador correcto; sin él
    /// se guarda tal como se escribió (en mayúsculas). Vacío es válido (paciente sin documento).
    /// </summary>
    public static bool TryNormalizarDocumento(string? texto, bool validarRut, out string documento)
    {
        documento = (texto ?? string.Empty).Trim().ToUpperInvariant();

        if (documento.Length == 0)
        {
            return true;
        }

        if (documento.EndsWith('P'))
        {
            var numero = documento[..^1].TrimEnd('-');
            documento = numero + SufijoPasaporte;

            return numero.Length > 0 && documento.Length <= LargoDocumento;
        }

        if (!validarRut)
        {
            return documento.Length <= LargoDocumento;
        }

        if (!Rut.TryParse(documento, out var rut))
        {
            return false;
        }

        documento = rut.ToString();
        return true;
    }
}
