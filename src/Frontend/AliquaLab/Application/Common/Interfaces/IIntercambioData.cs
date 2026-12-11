using AliquaLab.Application.Features.Intercambios.Dtos;

namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Definiciones que se exportan a archivos y altas desde planillas. Nunca borra ni reemplaza.</summary>
public interface IIntercambioData
{
    /// <summary>Archivos que forman la categoría, con sus filas. Un archivo sin datos no tiene filas.</summary>
    Task<IReadOnlyList<ArchivoDefiniciones>> ReadAsync(
        CategoriaExportacion category, CancellationToken cancellationToken = default);

    /// <summary>
    /// Crea la prestación con su formato básico de un resultado. <c>false</c> si el código ya existe.
    /// </summary>
    Task<bool> CreateExamAsync(string code, string name, CancellationToken cancellationToken = default);

    /// <summary><c>false</c> si el elemento ya tiene ese código.</summary>
    Task<bool> CreateElementAsync(int number, string code, string name, CancellationToken cancellationToken = default);
}
