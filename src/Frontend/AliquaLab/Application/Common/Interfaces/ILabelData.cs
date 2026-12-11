namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Configuración de etiquetas de una estación (<c>parametroslocL</c>).</summary>
/// <param name="Port">Puerto (<c>puerto</c>): <c>COMn</c>, <c>LPTn</c>, <c>USBn</c>, <c>\\equipo\impresora</c> o <c>R…</c> (cola).</param>
/// <param name="Format">Número de formato de etiquetas (<c>formato</c>).</param>
/// <param name="OffsetX">Desplazamiento horizontal (<c>margen1</c>).</param>
/// <param name="OffsetY">Desplazamiento vertical (<c>ancho</c>, pese a su nombre).</param>
public sealed record LabelStationSettings(string Port, int Format, int OffsetX, int OffsetY);

/// <summary>Fila de <c>elementosinfL</c> con <c>seccion = 'B'</c>.</summary>
public sealed record LabelElement(int Element, int Number, bool Enabled, string Type, string Format, int X, int Y);

/// <summary>Una etiqueta en la cola: sus comandos (<c>cmd1..cmd15</c>) y su correlativo (<c>n</c>).</summary>
public sealed record QueuedLabel(IReadOnlyList<string> Commands, long Number);

public interface ILabelData
{
    /// <summary>Configuración de la estación en red (<c>red = 1</c>), o <c>null</c>.</summary>
    Task<LabelStationSettings?> FindStationSettingsAsync(string station, CancellationToken cancellationToken = default);

    /// <summary>Elementos del formato de etiquetas, ordenados por <c>elemento</c>.</summary>
    Task<IReadOnlyList<LabelElement>> GetElementsAsync(int format, CancellationToken cancellationToken = default);

    /// <summary>Agrega las etiquetas a <c>etiquetasL</c> en una sola transacción.</summary>
    Task EnqueueAsync(
        IReadOnlyList<QueuedLabel> labels, string queueName, CancellationToken cancellationToken = default);
}
