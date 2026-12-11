namespace AliquaLab.Application.Common.Interfaces;

/// <summary>Muestra documentos al usuario con el visor predeterminado del sistema.</summary>
public interface IDocumentViewer
{
    /// <summary>Abre un archivo <c>.pdf</c> existente; cualquier otro tipo de archivo se rechaza.</summary>
    /// <exception cref="Exceptions.ValidationException">La ruta no es de un archivo <c>.pdf</c>.</exception>
    /// <exception cref="Exceptions.NotFoundException">El archivo no existe.</exception>
    /// <exception cref="Exceptions.ConflictException">Windows no pudo abrirlo (p. ej. no hay un visor de PDF).</exception>
    void Open(string path);
}
