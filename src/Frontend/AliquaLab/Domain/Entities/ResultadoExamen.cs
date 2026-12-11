namespace AliquaLab.Domain.Entities;

/// <summary>
/// Una línea de resultado de una petición (columna <c>resultadoN</c>). El texto va tal como lo guarda el legacy; su
/// formato interno depende de la definición del examen.
/// </summary>
public sealed record ResultadoExamen
{
    /// <summary>Máximo de líneas de resultado (los meses antiguos solo tienen 50).</summary>
    public const int MaxNumero = 100;

    public ResultadoExamen(int numero, string texto)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(numero, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(numero, MaxNumero);
        ArgumentNullException.ThrowIfNull(texto);

        Numero = numero;
        Texto = texto;
    }

    /// <summary>Posición, de 1 a <see cref="MaxNumero"/>.</summary>
    public int Numero { get; }

    public string Texto { get; }
}
