using AliquaLab.Application.Features.Intercambios.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Exportación de definiciones e importación desde planillas (<c>Menu33_Intercambios</c>).</summary>
public interface IIntercambioService
{
    bool CanImport { get; }

    /// <summary>Escribe los archivos <c>.lab</c> en la carpeta y devuelve los nombres de los escritos.</summary>
    Task<IReadOnlyList<string>> ExportAsync(
        IReadOnlyCollection<CategoriaExportacion> categories,
        string folder,
        CancellationToken cancellationToken = default);

    /// <summary>Incorpora la hoja <c>Hoja1</c> de la planilla. Solo agrega lo que falta.</summary>
    Task<ResultadoImportacion> ImportAsync(
        CategoriaImportacion category, string path, CancellationToken cancellationToken = default);
}
