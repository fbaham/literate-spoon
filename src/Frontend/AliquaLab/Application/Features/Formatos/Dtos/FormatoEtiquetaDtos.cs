namespace AliquaLab.Application.Features.Formatos.Dtos;

/// <summary>
/// Un elemento de un formato de etiquetas (<c>elementosinfL</c>, sección B). Cada formato tiene diez: el código de
/// barras (<c>Tipo</c> <c>C</c>) y nueve textos (<c>T</c>). Las posiciones son puntos de la impresora.
/// </summary>
public sealed record ElementoEtiqueta
{
    public const int ColumnaMaxima = 900;
    public const int FilaMaxima = 310;

    public int Elemento { get; init; }

    public string Tipo { get; init; } = string.Empty;

    public string Nombre { get; init; } = string.Empty;

    /// <summary>En un texto, el dato (<c>elementosdefL.numero</c>) que imprime; 0 ninguno.</summary>
    public int Dato { get; init; }

    public int PosicionX { get; init; }

    public int PosicionY { get; init; }

    public bool Visible { get; init; }

    /// <summary>En un texto: 0 horizontal, 1 vertical de arriba abajo, 3 vertical de abajo arriba.</summary>
    public int Orientacion { get; init; }

    /// <summary>Ancho de barra del código, o multiplicador horizontal del texto.</summary>
    public int GrosorX { get; init; } = 2;

    /// <summary>Multiplicador vertical del texto.</summary>
    public int GrosorY { get; init; } = 1;

    /// <summary>Largo máximo en caracteres.</summary>
    public int Largo { get; init; } = 20;

    /// <summary>Alto del código de barras.</summary>
    public int Altura { get; init; } = 80;

    /// <summary>El código de barras lleva el número escrito debajo.</summary>
    public bool Legible { get; init; } = true;

    public bool EsCodigo => Tipo == "C";
}

public sealed record OpcionesEtiquetas(IReadOnlyList<int> Formatos, IReadOnlyList<OrigenCampo> Datos);
