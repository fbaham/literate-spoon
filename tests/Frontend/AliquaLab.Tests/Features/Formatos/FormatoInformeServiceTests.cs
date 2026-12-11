using System.Drawing.Imaging;
using AliquaLab.Application.Common.Exceptions;
using AliquaLab.Application.Common.Interfaces;
using AliquaLab.Application.Common.Security;
using AliquaLab.Application.Features.Authentication.Dtos;
using AliquaLab.Application.Features.Authentication.Services;
using AliquaLab.Application.Features.Formatos.Dtos;
using AliquaLab.Application.Features.Formatos.Services;
using AliquaLab.Application.Features.Formatos.Validation;
using AliquaLab.Domain.Entities;
using AliquaLab.Tests.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;

namespace AliquaLab.Tests.Features.Formatos;

/// <summary>Formatos de informe inventados sobre la base efímera.</summary>
[TestFixture]
public class FormatoInformeServiceTests : LabDatabaseFixture
{
    private const string Layout = "130260660245112501255180017401509" + "5";

    private CurrentSession _session = null!;
    private CapturingPdf _pdf = null!;
    private FormatoInformeService _service = null!;

    [SetUp]
    public async Task CreateServiceAsync()
    {
        _session = new CurrentSession();
        SignIn(allowed: true);
        _pdf = new CapturingPdf();

        var data = await WithServiceAsync((IFormatoInformeData d) => Task.FromResult(d));
        _service = new FormatoInformeService(
            data, _pdf, new AuthorizationService(_session), _session, new ElementoInformeValidator(),
            new DistribucionInformeValidator(), NullLogger<FormatoInformeService>.Instance);
    }

    [Test]
    public async Task ShouldRequireModulePermission()
    {
        SignIn(allowed: false);

        await Assert.ThatAsync(() => _service.GetOptionsAsync(), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.CreateAsync(), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.DeleteAsync(1), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(
            () => _service.SaveLayoutAsync(null, new DistribucionInforme()), Throws.TypeOf<ForbiddenAccessException>());
        await Assert.ThatAsync(() => _service.CreatePreviewAsync(0, "I"), Throws.TypeOf<ForbiddenAccessException>());
        Assert.That(await CountAsync("formatosL"), Is.Zero);
    }

    [Test]
    public async Task ShouldCreateNumberedFormatsWithEveryElementHidden()
    {
        await InsertAsync("formatosL", new { numero = 0, tipo = "procedencias", distribucion = Layout[..33] });
        await InsertAsync("formatosL", new { numero = 9, tipo = "etiquetas" });
        await InsertAsync("elementosdefL", new { numero = 5, nombre = "Médico Ficticio", informe = 1 });
        await InsertAsync("elementosdefL", new { numero = 6, nombre = "Oculto", informe = 0 });

        var format = await _service.CreateAsync();

        Assert.That(format, Is.EqualTo(1));
        var options = await _service.GetOptionsAsync();
        Assert.That(options.Formatos, Is.EqualTo(new[] { 0, 1 }));
        Assert.That(options.Origenes, Is.EqualTo(new[] { new OrigenCampo(5, "Médico Ficticio") }));
        var letterhead = await _service.GetElementsAsync(1, "I");
        var header = await _service.GetElementsAsync(1, "E");
        var footer = await _service.GetElementsAsync(1, "P");
        Assert.That(
            new[] { letterhead.Count, header.Count, footer.Count }, Is.EqualTo(new[] { 10, 18, 11 }));
        Assert.That(letterhead.Concat(header).Concat(footer).Select(e => e.Habilitado), Is.All.Zero);
        Assert.That(header.Single(e => e.Elemento == 13).Numero, Is.EqualTo(5));
        Assert.That(await _service.GetLayoutAsync(1), Is.EqualTo(DistribucionInforme.Leer(Layout[..33])));
    }

    [Test]
    public async Task ShouldReadAndWriteLegacyElementFormats()
    {
        const string Text = "negrita   Arial     1210";
        const string Field = "normal    Verdana   100|cursiva   New Roman 091" + "1215";
        await InsertElementAsync(1, "E", 10, "T", Text, "Título");
        await InsertElementAsync(1, "E", 12, "R", Field, "Nombre:");
        await InsertElementAsync(1, "E", 28, "L", "300040", "");

        var elements = await _service.GetElementsAsync(1, "E");

        var title = elements[0];
        Assert.That(
            title.Letra,
            Is.EqualTo(new EstiloTexto { Estilo = "negrita", Fuente = "Arial", Tamano = 12, Centrado = true }));
        var field = elements[1];
        Assert.That(field.LetraValor.Fuente, Is.EqualTo("New Roman"));
        Assert.That(field.LetraValor.Subrayado, Is.True);
        Assert.That((field.Separacion, field.MaxCaracteres), Is.EqualTo((12, 15)));
        Assert.That((elements[2].Ancho, elements[2].Alto), Is.EqualTo((300, 40)));

        // Se cambia la posición de todos: cada formato debe volver a escribirse igual.
        await _service.SaveSectionAsync(Changes(1, "E", [.. elements.Select(e => e with { PosicionX = 2 })]));

        Assert.That(await FormatOfAsync(1, 10), Is.EqualTo(Text));
        Assert.That(await FormatOfAsync(1, 12), Is.EqualTo(Field));
        Assert.That(await FormatOfAsync(1, 28), Is.EqualTo("300040"));
    }

    [Test]
    public async Task ShouldSaveOnlyModifiedElements()
    {
        // Formato guardado en blanco y posición fuera de la grilla: si no se toca, queda igual.
        await InsertElementAsync(1, "I", 1, "T", "", "Sin tocar", column: 30);
        await InsertElementAsync(1, "I", 2, "T", "", "Antes");
        var elements = await _service.GetElementsAsync(1, "I");

        await _service.SaveSectionAsync(Changes(1, "I", elements[0], elements[1] with { Contenido = "Después" }));

        Assert.That(await FormatOfAsync(1, 1), Is.Empty);
        var saved = await _service.GetElementsAsync(1, "I");
        Assert.That(saved.Select(e => e.Contenido), Is.EqualTo(new[] { "Sin tocar", "Después" }));
        Assert.That(saved[0].PosicionX, Is.EqualTo(30));
    }

    [Test]
    public async Task ShouldRejectInvalidChangesWithoutSavingAny()
    {
        await InsertElementAsync(1, "I", 1, "T", "", "Uno");
        await InsertElementAsync(1, "I", 2, "T", "", "Dos");
        var elements = await _service.GetElementsAsync(1, "I");

        await Assert.ThatAsync(
            () => _service.SaveSectionAsync(Changes(
                1, "I", elements[0] with { Contenido = "Cambiado" }, elements[1] with { PosicionX = 6 })),
            Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(
            () => _service.SaveSectionAsync(Changes(1, "I", elements[0] with { Elemento = 99 })),
            Throws.TypeOf<NotFoundException>());
        await Assert.ThatAsync(
            () => _service.SaveSectionAsync(
                new CambiosSeccion(1, "I", elements, new Dictionary<int, byte[]> { [1] = Png() })),
            Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(() => _service.GetElementsAsync(1, "B"), Throws.TypeOf<ValidationException>());

        Assert.That(await _service.GetElementsAsync(1, "I"), Is.EqualTo(elements));
    }

    [Test]
    public async Task ShouldStoreEachImageAsNewRowWithItsOwnId()
    {
        await InsertAsync("correlativosL", new { tipo = "I", correlativo = 4L, dd = 0, mm = 0, aa = 0, elemento = "" });
        await InsertAsync("imagenesL", new { id = 5L, tipo = "formato", descripcion = "1-0", imagen = Png() });
        await InsertElementAsync(1, "I", 0, "I", "", "", location: "#5");
        var logo = (await _service.GetElementsAsync(1, "I")).Single();

        await Assert.ThatAsync(
            () => _service.SaveSectionAsync(
                new CambiosSeccion(1, "I", [logo], new Dictionary<int, byte[]> { [0] = [1, 2, 3] })),
            Throws.TypeOf<ValidationException>());
        await _service.SaveSectionAsync(
            new CambiosSeccion(1, "I", [logo with { Habilitado = 1 }], new Dictionary<int, byte[]> { [0] = Png() }));

        var saved = (await _service.GetElementsAsync(1, "I")).Single();
        Assert.That(saved.Ubicacion, Is.EqualTo("#6"));
        Assert.That(await _service.GetImageAsync(6), Is.EqualTo(Png()));
        // La anterior sigue ahí: otro formato puede estar usándola.
        Assert.That(await _service.GetImageAsync(5), Is.Not.Null);
        Assert.That(await ScalarAsync<long>("SELECT correlativo FROM correlativosL WHERE tipo = 'I'"), Is.EqualTo(6));
    }

    [Test]
    public async Task ShouldDeleteOnlyUnusedFormatsOtherThanZero()
    {
        foreach (var number in new[] { 0, 1, 2 })
        {
            await InsertAsync("formatosL", new { numero = number, tipo = "procedencias" });
            await InsertElementAsync(number, "I", 1, "T", "", "x");
        }

        await InsertElementAsync(2, "B", 10, "C", "", "etiqueta");
        await InsertAsync("elementos1L", new { codigo = "P1", nombre = "Procedencia Ficticia", formato = 1 });
        await InsertAsync("elementos1L", new { codigo = "P2", nombre = "Otra Ficticia", formatoweb = 1 });

        await Assert.ThatAsync(() => _service.DeleteAsync(0), Throws.TypeOf<ConflictException>());
        await Assert.ThatAsync(() => _service.DeleteAsync(1), Throws.TypeOf<ConflictException>());
        await Assert.ThatAsync(() => _service.DeleteAsync(7), Throws.TypeOf<NotFoundException>());
        Assert.That(
            await _service.GetUsageAsync(1),
            Is.EqualTo(new[] { "Otra Ficticia (web)", "Procedencia Ficticia" }));

        await _service.DeleteAsync(2);

        Assert.That((await _service.GetOptionsAsync()).Formatos, Is.EqualTo(new[] { 0, 1 }));
        // La etiqueta con el mismo número es de otra sección y se conserva.
        Assert.That(await ScalarAsync<string>("SELECT seccion FROM elementosinfL WHERE conjunto = 2"), Is.EqualTo("B"));
    }

    [Test]
    public async Task ShouldReplaceTargetWithCopyOfSource()
    {
        await InsertAsync("formatosL", new { numero = 1, tipo = "procedencias" });
        await InsertAsync("formatosL", new { numero = 2, tipo = "procedencias" });
        await InsertAsync("formatosL", new { numero = 3, tipo = "procedencias" });
        await InsertElementAsync(1, "I", 1, "T", "", "Origen", location: "#3");
        await InsertElementAsync(2, "I", 1, "T", "", "Destino");
        await InsertElementAsync(2, "P", 34, "T", "", "Se pierde");
        await InsertElementAsync(2, "B", 10, "C", "", "etiqueta");

        await _service.CopyAsync(1, 2);

        Assert.That((await _service.GetElementsAsync(2, "I")).Single().Contenido, Is.EqualTo("Origen"));
        Assert.That(await _service.GetElementsAsync(2, "P"), Is.Empty);
        Assert.That((await _service.GetElementsAsync(1, "I")).Single().Contenido, Is.EqualTo("Origen"));
        Assert.That(await ScalarAsync<int>("SELECT COUNT(*) FROM elementosinfL WHERE seccion = 'B'"), Is.EqualTo(1));

        // Un origen sin elementos no debe vaciar el destino.
        await Assert.ThatAsync(() => _service.CopyAsync(3, 2), Throws.TypeOf<NotFoundException>());
        await Assert.ThatAsync(() => _service.CopyAsync(1, 8), Throws.TypeOf<NotFoundException>());
        await Assert.ThatAsync(() => _service.CopyAsync(1, 1), Throws.TypeOf<ValidationException>());
        Assert.That(await _service.GetElementsAsync(2, "I"), Has.Count.EqualTo(1));
    }

    [Test]
    public void ShouldKeepLegacyLayoutString()
    {
        // Encabezado 120, cuerpo 252, pie 670, líneas 2, máximo 35, tres líneas, firmas 1 y 2, separación -3.
        const string Stored = "120252670235112012501800137401509" + "3";

        var layout = DistribucionInforme.Leer(Stored[..33]);

        Assert.That(layout.PosicionCuerpo, Is.EqualTo(252));
        Assert.That((layout.SeparacionLineas, layout.MaximoLineas), Is.EqualTo((2, 35)));
        Assert.That(layout.ATexto(), Is.EqualTo(Stored[..33]));
        Assert.That(layout.ATexto(), Has.Length.EqualTo(33));
        Assert.That((layout with { SeparacionExamenes = -3 }).ATexto()[31..], Is.EqualTo("93"));
        Assert.That(DistribucionInforme.Leer((layout with { SeparacionExamenes = -3 }).ATexto()).SeparacionExamenes,
            Is.EqualTo(-3));
        Assert.That(DistribucionInforme.Leer(""), Is.EqualTo(new DistribucionInforme()));
        Assert.That(DistribucionInforme.Leer(null), Is.EqualTo(new DistribucionInforme()));
    }

    [Test]
    public async Task ShouldSaveFormatAndGeneralLayouts()
    {
        await InsertAsync("formatosL", new { numero = 1, tipo = "procedencias" });
        await InsertGlobalAsync(string.Empty);

        await _service.SaveLayoutAsync(1, new DistribucionInforme { PosicionPie = 700 });
        await _service.SaveLayoutAsync(null, new DistribucionInforme { PosicionPie = 710, LineaPie = true });

        Assert.That((await _service.GetLayoutAsync(1)).PosicionPie, Is.EqualTo(700));
        Assert.That((await _service.GetLayoutAsync(null)).PosicionPie, Is.EqualTo(710));
        await Assert.ThatAsync(
            () => _service.SaveLayoutAsync(1, new DistribucionInforme { PosicionPie = 1000 }),
            Throws.TypeOf<ValidationException>());
        await Assert.ThatAsync(
            () => _service.SaveLayoutAsync(9, new DistribucionInforme()), Throws.TypeOf<NotFoundException>());
    }

    [Test]
    public async Task ShouldPlaceLetterheadElementsLikeLegacy()
    {
        await InsertAsync("formatosL", new { numero = 1, tipo = "procedencias", distribucion = "" });
        // Sin distribución propia se usa la general: línea del membrete en 125.
        await InsertGlobalAsync((new DistribucionInforme { LineaMembrete = true, PosicionLineaMembrete = 125 }).ATexto());
        await InsertAsync("imagenesL", new { id = 5L, tipo = "formato", descripcion = "1-0", imagen = Png() });
        await InsertElementAsync(1, "I", 0, "I", "50", "", location: "#5", visible: 1);
        await InsertElementAsync(1, "I", 1, "T", "negrita   New Roman 1400", "Laboratorio", column: 3, visible: 1);
        await InsertElementAsync(1, "I", 2, "T", "", "Oculto");

        await _service.CreatePreviewAsync(1, "I");

        var elements = _pdf.Document!.Pages.Single().Elements;
        Assert.That(_pdf.Document.PageSize, Is.EqualTo(PageSize.A4));
        Assert.That(elements, Has.Count.EqualTo(4));
        Assert.That(elements.OfType<ImageDataElement>().Single().ScalePercent, Is.EqualTo(50));
        Assert.That(
            elements.OfType<TextElement>().Single(),
            Is.EqualTo(new TextElement(216, 20, "Laboratorio", new TextFont("Times New Roman", 14, Bold: true))));
        Assert.That(elements.OfType<LineElement>().Select(l => l.Y1), Is.EqualTo(new[] { 125d, 128d }));
    }

    [Test]
    public async Task ShouldPlaceHeaderFieldsAndBoxes()
    {
        await InsertAsync("formatosL", new
        {
            numero = 1, tipo = "procedencias",
            distribucion = (new DistribucionInforme { LineaEncabezado = true }).ATexto(),
        });
        await InsertElementAsync(
            1, "E", 12, "R", "normal    Verdana   100|normal    Verdana   09012", "Nombre:", row: 3, visible: 3);
        await InsertElementAsync(1, "E", 28, "L", "300040", "", column: 2, row: 3, visible: 1);

        await _service.CreatePreviewAsync(1, "E");

        var elements = _pdf.Document!.Pages.Single().Elements;
        Assert.That(
            elements.OfType<TextElement>().Select(t => (t.X, t.Y, t.Text, t.Font.Size)),
            Is.EqualTo(new[] { (0d, 160d, "Nombre:", 10d), (120d, 160d, "???", 9d) }));
        Assert.That(elements.OfType<RectangleElement>().Single(), Is.EqualTo(new RectangleElement(108, 160, 300, 40)));
        Assert.That(elements.OfType<LineElement>().Single().Y1, Is.EqualTo(250));
    }

    [Test]
    public async Task ShouldUseTechnicalDirectorSignatureInFooter()
    {
        await InsertAsync("formatosL", new
        {
            numero = 1, tipo = "procedencias",
            distribucion = (new DistribucionInforme { LineaFirma1 = true, LineaPie = true }).ATexto(),
        });
        await InsertAsync("imagenesL", new { id = 8L, tipo = "usuario", descripcion = "DIR", imagen = Png() });
        await InsertAsync("usuariosL", new
        {
            codigo = "DIR", nombre = "Directora Ficticia", funcion = "DT", ubicacion = "#8", formato = "40",
            registro1 = "Registro Ficticio", predeterminado = 0,
        });
        await InsertElementAsync(1, "P", 40, "F", "", "", visible: 1);
        await InsertElementAsync(1, "P", 37, "D", "", "Texto base", visible: 1, number: 1);
        await InsertElementAsync(1, "P", 34, "T", "", "[Página #]", row: 5, visible: 1);

        await _service.CreatePreviewAsync(1, "P");

        var elements = _pdf.Document!.Pages.Single().Elements;
        Assert.That(elements.OfType<ImageDataElement>().Single().ScalePercent, Is.EqualTo(40));
        Assert.That(
            elements.OfType<TextElement>().Select(t => t.Text),
            Is.EquivalentTo(new[] { "Registro Ficticio", "Página 1 de 1" }));
        // Línea de firma (ancho 150) y línea de pie.
        Assert.That(
            elements.OfType<LineElement>().Select(l => (l.X1, l.Y1, l.X2)),
            Is.EquivalentTo(new[] { (0d, 740d, 150d), (18d, 800d, 585d) }));
    }

    /// <summary>PNG inventado de 40 x 20 píxeles.</summary>
    internal static byte[] Png()
    {
        using var bitmap = new Bitmap(40, 20);

        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.Clear(Color.SteelBlue);
        }

        using var stream = new MemoryStream();
        bitmap.Save(stream, ImageFormat.Png);

        return stream.ToArray();
    }

    private static CambiosSeccion Changes(int format, string section, params ElementoInforme[] elements)
    {
        return new CambiosSeccion(format, section, elements, new Dictionary<int, byte[]>());
    }

    private static Task InsertElementAsync(
        int format, string section, int element, string type, string style, string content,
        int column = 1, int row = 1, int visible = 0, string location = "", int number = 0)
    {
        return InsertAsync("elementosinfL", new
        {
            conjunto = format, seccion = section, elemento = element, tipo = type, formato = style,
            contenido = content, posicionx = column, posiciony = row, ajustex = 0, ajustey = 0,
            habilitado = visible, ubicacion = location, numero = number, nombre = "e" + element,
        });
    }

    private static Task InsertGlobalAsync(string layout)
    {
        return InsertAsync("parametrosgloL", new
        {
            laboratorio = "Laboratorio Ficticio", servidor = "01", serie = "", licencia = "X", acceso = 7, colinf = 3,
            encabezados = "", alcance = 2, critico = 0, id = "A", pendientes = 0, exclusiones = "", contenido = 0,
            resiguales = 0, eliminacion = 0, separados = 0, externo = 0, distribucion = layout,
        });
    }

    private static Task<int> CountAsync(string table)
    {
        return ScalarAsync<int>($"SELECT COUNT(*) FROM [{table}]");
    }

    private static async Task<string> FormatOfAsync(int format, int element)
    {
        return (await ScalarAsync<string>(
            "SELECT formato FROM elementosinfL WHERE conjunto = @format AND elemento = @element",
            new { format, element }))!;
    }

    private void SignIn(bool allowed)
    {
        var profile = new string('0', 100).ToCharArray();
        profile[(int)Permission.FormatosInformes - 1] = allowed ? '1' : '0';
        var user = new Usuario { Codigo = "U01", Nombre = "Usuario Prueba", Perfil = new string(profile) };
        _session.Start(new SessionInfo(user, "01", 0, DateTimeOffset.UnixEpoch));
    }

    private sealed class CapturingPdf : IPdfService
    {
        public PrintableDocument? Document { get; private set; }

        public Task<string> CreateAsync(PrintableDocument document, CancellationToken cancellationToken = default)
        {
            Document = document;
            return Task.FromResult("vista.pdf");
        }
    }
}
