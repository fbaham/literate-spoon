using System.Globalization;
using AliquaLab.Application.Common.Interfaces;

namespace AliquaLab.Application.Features.Usuarios.Services;

/// <summary>Listado de usuarios en PDF. Nunca incluye claves.</summary>
public sealed partial class UsuarioService
{
    private const int RowsPerPage = 48;

    public async Task<string> CreateListingAsync(CancellationToken cancellationToken = default)
    {
        var users = await ListAsync(cancellationToken);
        var date = _calendar.ToClinicalTime(_timeProvider.GetUtcNow())
            .ToString("dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture);
        var title = new TextFont("Arial", 14, Bold: true);
        var header = new TextFont("Arial", 9, Bold: true);
        var body = new TextFont("Arial", 9);
        var chunks = users.Chunk(RowsPerPage).DefaultIfEmpty([]).ToList();
        var pages = new List<DocumentPage>();

        foreach (var chunk in chunks)
        {
            var elements = new List<PageElement>
            {
                new TextElement(40, 36, "Listado de usuarios", title),
                new TextElement(555, 40, $"{date}   Página {pages.Count + 1} de {chunks.Count}", body, TextAlignment.Right),
                new TextElement(40, 70, "Código", header),
                new TextElement(90, 70, "Nombre", header),
                new TextElement(340, 70, "Función", header),
                new TextElement(400, 70, "Administrador", header),
                new TextElement(485, 70, "Habilitado", header),
                new LineElement(40, 84, 555, 84),
            };
            var y = 90.0;

            foreach (var user in chunk)
            {
                elements.Add(new TextElement(40, y, user.Codigo, body));
                elements.Add(new TextElement(90, y, user.Nombre, body));
                elements.Add(new TextElement(340, y, user.Funcion, body));
                elements.Add(new TextElement(400, y, user.EsAdministrador ? "Sí" : "No", body));
                elements.Add(new TextElement(485, y, user.Habilitado ? "Sí" : "No", body));
                y += 15;
            }

            pages.Add(new DocumentPage(elements));
        }

        return await _pdf.CreateAsync(new PrintableDocument("Listado de usuarios", PageSize.A4, pages), cancellationToken);
    }
}
